// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.IO;
using System;
using System.Linq;

namespace FellowOakDicom.Imaging.LUT
{

    public class VOISequenceLUT : ILUT
    {
        private readonly DicomDataset _voiLUTItem;

        private int _nrOfEntries;

        private int _firstInputValue;

        private int _nrOfBitsPerEntry;

        private int[] _LUTDataArray;

        private bool _signedInput;

        private int _minimumOutputValue;

        private int _maximumOutputValue;

        #region Public Constructors

        /// <summary>
        /// Initialize new instance of <see cref="VOISequenceLUT"/> using the specified VOI LUT Descriptor and Data
        /// </summary>
        /// <param name="options">Render options</param>
        public VOISequenceLUT(DicomDataset voiLUTSequenceItem)
            : this(voiLUTSequenceItem, false)
        {
        }

        /// <summary>
        /// Initialize new instance of <see cref="VOISequenceLUT"/> using the specified VOI LUT Descriptor and Data
        /// </summary>
        /// <param name="voiLUTSequenceItem">VOI LUT Sequence item</param>
        /// <param name="signedInput">True if the input of the VOI LUT (output of the modality transform) can be negative</param>
        public VOISequenceLUT(DicomDataset voiLUTSequenceItem, bool signedInput)
        {
            _voiLUTItem = voiLUTSequenceItem;
            _signedInput = signedInput;
            Recalculate();
        }

        #endregion

        #region Public Properties

        public bool IsValid => false; //always recalculate

        // LUT Data need not be monotonically increasing, so the output range spans all entries rather than the first and last.
        public double MinimumOutputValue => _LUTDataArray.Take(_nrOfEntries).Min();

        public double MaximumOutputValue => _LUTDataArray.Take(_nrOfEntries).Max();

        public int NumberOfBitsPerEntry => _nrOfBitsPerEntry;

        public int NumberOfEntries => _nrOfEntries;

        public double this[double value]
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
                        return _LUTDataArray[(int)(value - _firstInputValue)];
                    }
                }
            }
        }

        #endregion

        #region Public Methods

        public void Recalculate()
        {
            GetLUTDescriptor();

            var lutDataElement = _voiLUTItem.GetDicomItem<DicomElement>(DicomTag.LUTData);
            switch (lutDataElement.ValueRepresentation.Code)
            {
                case "OW":
                {
                    var LUTData = lutDataElement as DicomOtherWord;
                    _LUTDataArray = ConvertAll(ByteConverter.ToArray<ushort>(LUTData.Buffer), x => (int)x);
                    break;
                }
                case "US":
                {
                    var LUTData = lutDataElement as DicomUnsignedShort;
                    _LUTDataArray = ConvertAll(ByteConverter.ToArray<ushort>(LUTData.Buffer), x => (int)x);
                    break;
                }
                case "SS":
                {
                    var LUTData = lutDataElement as DicomSignedShort;
                    _LUTDataArray = ConvertAll(ByteConverter.ToArray<short>(LUTData.Buffer), x => (int)x);
                    break;
                }
            }
            if (_LUTDataArray.Length < _nrOfEntries)
            {
                throw new DicomImagingException($"Number of entries in VOI LUT Sequence do not match");
            }

            _minimumOutputValue = int.MaxValue;
            _maximumOutputValue = int.MinValue;
            for (int i = 0; i < _nrOfEntries; i++)
            {
                _minimumOutputValue = Math.Min(_minimumOutputValue, _LUTDataArray[i]);
                _maximumOutputValue = Math.Max(_maximumOutputValue, _LUTDataArray[i]);
            }
        }

        #endregion

        #region Private Methods

        private void GetLUTDescriptor()
        {
            var lutDescriptorElement = _voiLUTItem.GetDicomItem<DicomElement>(DicomTag.LUTDescriptor);
            if (lutDescriptorElement.ValueRepresentation.Code == "SS")
            {
                var LUTDescriptor = lutDescriptorElement as DicomSignedShort;
                _nrOfEntries = Math.Abs(LUTDescriptor.Get<int>(0)); //Sometimes negative number is defined and this makes no sense
                _firstInputValue = LUTDescriptor.Get<int>(1);
                _nrOfBitsPerEntry = LUTDescriptor.Get<int>(2);
            }
            else
            {
                var LUTDescriptor = lutDescriptorElement as DicomUnsignedShort;
                _nrOfEntries = LUTDescriptor.Get<int>(0);
                _firstInputValue = LUTDescriptor.Get<int>(1);
                _nrOfBitsPerEntry = LUTDescriptor.Get<int>(2);
                // PS3.3 C.11.2.1.1: if the LUT input is signed, the first mapped value is SS even when encoded as US (e.g. 0xF800 = -2048).
                if (_signedInput && _firstInputValue > short.MaxValue)
                {
                    _firstInputValue -= 1 << 16;
                }
            }
            // according to DICOM Standard Section C.11.2.1.1
            if (_nrOfEntries == 0)
            {
                _nrOfEntries = 1 << 16;
            }
        }

        //Implementation of Array.ConvertAll()
        //Since .NET Core doesn't know Array.ConvertAll
        private TOutput[] ConvertAll<TInput, TOutput>(TInput[] array, Func<TInput, TOutput> converter)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof (array));
            }

            if (converter == null)
            {
                throw new ArgumentNullException(nameof (converter));
            }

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
