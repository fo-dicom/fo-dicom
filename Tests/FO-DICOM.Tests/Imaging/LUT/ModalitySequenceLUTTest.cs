// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.Imaging;
using FellowOakDicom.Imaging.LUT;
using FellowOakDicom.IO.Buffer;
using System;
using Xunit;

namespace FellowOakDicom.Tests.Imaging.LUT
{

    [Collection(TestCollections.General)]
    public class ModalitySequenceLUTTest
    {
        #region Unit tests

        [Fact]
        public void ModalitySequenceLutReturnsCorrectMinimumValue()
        {
            var file = DicomFile.Open(TestData.Resolve("CR-ModalitySequenceLUT.dcm"));
            var options = GrayscaleRenderOptions.FromDataset(file.Dataset, 0);
            Assert.NotNull(options.ModalityLUT);
            Assert.Equal(0, options.ModalityLUT.MinimumOutputValue);
        }

        [Fact]
        public void ModalitySequenceLutReturnsCorrectMaximumValue()
        {
            var file = DicomFile.Open(TestData.Resolve("CR-ModalitySequenceLUT.dcm"));
            var options = GrayscaleRenderOptions.FromDataset(file.Dataset, 0);
            Assert.NotNull(options.ModalityLUT);
            Assert.Equal(1023, options.ModalityLUT.MaximumOutputValue);
        }

        [Fact]
        public void NonMonotonicModalitySequenceLutReturnsActualMinAndMaxOutputValues()
        {
            var data = new ushort[] { 0, 4095, 2000, 16 };
            var bytes = new byte[data.Length * sizeof(ushort)];
            Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);

            var lutItem = new DicomDataset
            {
                new DicomUnsignedShort(DicomTag.LUTDescriptor, (ushort)4, (ushort)0, (ushort)16),
                new DicomOtherWord(DicomTag.LUTData, new MemoryByteBuffer(bytes))
            };

            var lut = new ModalitySequenceLUT(lutItem, signed: false);

            Assert.Equal(0, lut.MinimumOutputValue);
            Assert.Equal(4095, lut.MaximumOutputValue);
        }

        #endregion
    }
}
