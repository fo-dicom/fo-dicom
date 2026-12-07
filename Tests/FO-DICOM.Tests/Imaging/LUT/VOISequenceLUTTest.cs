// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.Imaging;
using FellowOakDicom.Imaging.LUT;
using FellowOakDicom.Imaging.Render;
using FellowOakDicom.IO.Buffer;
using System;
using Xunit;

namespace FellowOakDicom.Tests.Imaging.LUT
{
    [Collection(TestCollections.General)]
    public class VOISequenceLUTTest
    {
        #region Unit tests

        [Fact]
        public void NonMonotonicVoiLutReturnsActualMinAndMaxOutputValues()
        {
            // Simulates Canon/Toshiba XA DSA VOI LUT: entry 0 is 0, then decreasing from 4095 down to 16
            var lutItem = CreateVoiLutItem(4096, 0, 16, i =>
                i == 0 ? (ushort)0 : (ushort)(4095 - (i - 1) * (4095 - 16) / 4094));

            var lut = new VOISequenceLUT(lutItem);

            Assert.Equal(0, lut.MinimumOutputValue);
            Assert.Equal(4095, lut.MaximumOutputValue);
        }

        [Fact]
        public void DecreasingVoiLutReturnsActualMinAndMaxOutputValues()
        {
            var lutItem = CreateVoiLutItem(4, 0, 16, i => (ushort)(4000 - i * 1000));

            var lut = new VOISequenceLUT(lutItem);

            Assert.Equal(1000, lut.MinimumOutputValue);
            Assert.Equal(4000, lut.MaximumOutputValue);
        }

        [Fact]
        public void GenericGrayscalePipelineWithNonMonotonicInvertedVoiLutDoesNotRenderAllWhite()
        {
            var lutData = new ushort[4096];
            lutData[0] = 0;
            for (int i = 1; i < 4096; i++)
            {
                lutData[i] = (ushort)Math.Round(4095.0 - (i - 1) * (4095.0 - 16.0) / 4094.0);
            }

            var dataset = new DicomDataset
            {
                { DicomTag.PhotometricInterpretation, "MONOCHROME2" },
                { DicomTag.Rows, (ushort)1 },
                { DicomTag.Columns, (ushort)4 },
                { DicomTag.BitsAllocated, (ushort)16 },
                { DicomTag.BitsStored, (ushort)12 },
                { DicomTag.HighBit, (ushort)11 },
                { DicomTag.PixelRepresentation, (ushort)0 },
                new DicomSequence(DicomTag.VOILUTSequence,
                    CreateVoiLutItem(4096, 0, 16, i => lutData[i]))
            };

            var options = GrayscaleRenderOptions.FromBitRange(dataset);
            options.UseVOILUT = true;
            var pipeline = new GenericGrayscalePipeline(options);
            var lut = pipeline.LUT;
            lut.Recalculate();

            // Pixel 0 -> LUT[0]=0 -> dark (0)
            // Pixel 1 -> LUT[1]=4095 -> white (255)
            // Pixel 2048 -> LUT[2048]~2055 -> mid-gray (~128)
            // Pixel 4095 -> LUT[4095]=16 -> near-black (~1)
            byte p0 = (byte)((int)lut[0] & 0xFF);
            byte p1 = (byte)((int)lut[1] & 0xFF);
            byte p2048 = (byte)((int)lut[2048] & 0xFF);
            byte p4095 = (byte)((int)lut[4095] & 0xFF);

            Assert.Equal(0, p0);
            Assert.Equal(255, p1);
            Assert.InRange(p2048, 120, 136);
            Assert.InRange(p4095, 0, 5);
        }

        private static DicomDataset CreateVoiLutItem(ushort entries, ushort firstMapped, ushort bitsPerEntry, Func<int, ushort> generator)
        {
            var data = new ushort[entries];
            for (int i = 0; i < entries; i++)
            {
                data[i] = generator(i);
            }

            var bytes = new byte[data.Length * sizeof(ushort)];
            Buffer.BlockCopy(data, 0, bytes, 0, bytes.Length);

            return new DicomDataset
            {
                new DicomUnsignedShort(DicomTag.LUTDescriptor, entries, firstMapped, bitsPerEntry),
                new DicomOtherWord(DicomTag.LUTData, new MemoryByteBuffer(bytes))
            };
        }

        #endregion
    }
}
