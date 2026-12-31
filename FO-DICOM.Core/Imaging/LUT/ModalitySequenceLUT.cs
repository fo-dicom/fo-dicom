// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.IO;
using System;

namespace FellowOakDicom.Imaging.LUT
{

    /// <summary>
    /// Modality Sequence LUT implementation of <see cref="IModalityLUT"/> and <see cref="ILUT"/>
    /// </summary>
    public class ModalitySequenceLUT : IModalityLUT
    {
        #region Private Members

        private readonly DicomDataset _modalityLUTItem;

        private int _nrOfEntries;

        private int _firstInputValue;

        private int _nrOfBitsPerEntry;

        private int[] _LUTDataArray;

        private bool _signed;

        #endregion

        #region Public Constructors

        /// <summary>
        /// Initialize new instance of <see cref="ModalitySequenceLUT"/> using the specified Modality LUT Descriptor and Data
        /// </summary>
        /// <param name="modalityLUTSequenceItem">One item of the ModalityLUTSequence</param>
        public ModalitySequenceLUT(DicomDataset modalityLUTSequenceItem, bool signed)
        {
            _signed = signed;
            _modalityLUTItem = modalityLUTSequenceItem;
            Recalculate();
        }

        #endregion

        #region Public Properties

        public bool IsValid => false; //always recalculate

        public decimal MinimumOutputValue { get; private set; }

        public decimal MaximumOutputValue { get; private set; }

        public decimal this[decimal value]
        {
            get
            {
                unchecked
                {
                    if (value < _firstInputValue)
                    {
                        return _LUTDataArray[0];
                    }
                    else if (value > (_firstInputValue + _nrOfEntries - 1))
                    {
                        return _LUTDataArray[_nrOfEntries - 1];
                    }
                    else
                    {
                        return _LUTDataArray[unchecked((int)(value - _firstInputValue))];
                    }
                }
            }

        }

        #endregion

        #region Public Methods

        public void Recalculate()
        {
            GetLUTDescriptor();

            var LUTDataElement = _modalityLUTItem.GetDicomItem<DicomElement>(DicomTag.LUTData);
            switch (LUTDataElement.ValueRepresentation.Code)
            {
                case "OW":
                    {
                        var LUTData = LUTDataElement as DicomOtherWord;
                        _LUTDataArray = ConvertAll(ByteConverter.ToArray<ushort>(LUTData.Buffer), x => (int)x);
                        break;
                    }
                case "US":
                    {
                        var LUTData = LUTDataElement as DicomUnsignedShort;
                        _LUTDataArray = ConvertAll(ByteConverter.ToArray<ushort>(LUTData.Buffer), x => (int)x);
                        break;
                    }
                case "SS":
                    {
                        var LUTData = LUTDataElement as DicomSignedShort;
                        _LUTDataArray = ConvertAll(ByteConverter.ToArray<short>(LUTData.Buffer), x => (int)x);
                        break;
                    }
            }

            // LUT Data need not be monotonically increasing, so the output range spans all entries rather than the first and last.
            if (_LUTDataArray is { Length: > 0 })
            {
                (MinimumOutputValue, MaximumOutputValue) = LutDataRange.Of(_LUTDataArray, 0, _nrOfEntries);
            }
        }

        /// <summary>
        /// Gets the smallest and largest output values for stored values between <paramref name="from"/> and
        /// <paramref name="to"/>, inclusive, in either order.
        /// </summary>
        internal (decimal Minimum, decimal Maximum) GetOutputRange(decimal from, decimal to)
        {
            var last = Math.Min(_nrOfEntries, _LUTDataArray.Length) - 1;
            var start = Math.Clamp((int)Math.Floor(Math.Min(from, to)) - _firstInputValue, 0, last);
            var end = Math.Clamp((int)Math.Ceiling(Math.Max(from, to)) - _firstInputValue, 0, last);
            return LutDataRange.Of(_LUTDataArray, start, end - start + 1);
        }

        #endregion

        #region Private Methods

        private void GetLUTDescriptor()
        {
            var lutDescriptorElement = _modalityLUTItem.GetDicomItem<DicomElement>(DicomTag.LUTDescriptor);
            if (_signed)
            {
                var signedLutDescriptor = new DicomSignedShort(lutDescriptorElement.Tag, lutDescriptorElement.Buffer);
                _nrOfEntries = Math.Abs(signedLutDescriptor.Get<int>(0)); //Sometimes negative number is defined and this makes no sense
                _firstInputValue = signedLutDescriptor.Get<int>(1);
                _nrOfBitsPerEntry = signedLutDescriptor.Get<int>(2);
            }
            else
            {
                var unsignedLutDescriptor = new DicomUnsignedShort(lutDescriptorElement.Tag, lutDescriptorElement.Buffer);
                _nrOfEntries = unsignedLutDescriptor.Get<int>(0);
                _firstInputValue = unsignedLutDescriptor.Get<int>(1);
                _nrOfBitsPerEntry = unsignedLutDescriptor.Get<int>(2);
            }
        }

        //Implementation of Array.ConvertAll()
        //Since .NET Core doesn't know Array.ConvertAll
        private TOutput[] ConvertAll<TInput, TOutput>(TInput[] array, Func<TInput, TOutput> converter)
        {
            array = array ?? throw new ArgumentNullException(nameof(array));
            converter = converter ?? throw new ArgumentNullException(nameof(converter));

            var outputArray = new TOutput[array.Length];
            for (int index = 0; index < array.Length; ++index)
            {
                outputArray[index] = converter(array[index]);
            }

            return outputArray;
        }

        #endregion
    }
}
