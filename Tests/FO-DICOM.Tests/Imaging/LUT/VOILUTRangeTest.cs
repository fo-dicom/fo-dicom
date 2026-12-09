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
    public class VOILUTRangeTest
    {
        [Fact]
        public void VOISequenceLUT_NonMonotonicLut_RangeCoversAllEntries()
        {
            // Inverted DSA LUT as sent by some X-ray angiography systems: [0] = 0, then 4095 down to 16
            var lut = new VOISequenceLUT(LutItem(4096, 0, i => i == 0 ? 0 : Math.Max(16, 4095 - i)));

            Assert.Equal(0, lut.MinimumOutputValue);
            Assert.Equal(4094, lut.MaximumOutputValue);
        }

        [Fact]
        public void ModalitySequenceLUT_DecreasingLut_RangeCoversAllEntries()
        {
            var lut = new ModalitySequenceLUT(LutItem(4096, 0, i => 4095 - i), false);

            Assert.Equal(0, lut.MinimumOutputValue);
            Assert.Equal(4095, lut.MaximumOutputValue);
        }

        [Fact]
        public void File_SyntheticDsaWithInvertedVoiLut_RendersVesselsDarkOnGrayBackground()
        {
            // Synthetic XA without Window Center/Width; VOI LUT Sequence: [0] = 0, then decreasing from 4095 to 16.
            var dataset = DicomFile.Open(TestData.Resolve("GH2218.dcm")).Dataset;
            var pixels = PixelDataFactory.Create(DicomPixelData.CreateFromDataset(dataset), 0);

            var lut = Gray(new GenericGrayscalePipeline(GrayscaleRenderOptions.FromDataset(dataset, 0)));

            var background = lut(pixels.GetPixel(10, 240));
            var vessel = lut(pixels.GetPixel(127, 20));

            Assert.InRange(background, 120, 220);
            Assert.InRange(vessel, 0, 80);
            Assert.True(background - vessel > 100);
        }


        [Fact]
        public void File_SyntheticDsaWithInvertedVoiLut_RendersVesselsDarkOnGrayBackground()
        {
            // Synthetic XA without Window Center/Width; VOI LUT Sequence: [0] = 0, then decreasing from 4095 to 16.
            var dataset = DicomFile.Open(TestData.Resolve("GH2218.dcm")).Dataset;
            var pixels = PixelDataFactory.Create(DicomPixelData.CreateFromDataset(dataset), 0);

            var lut = Gray(new GenericGrayscalePipeline(GrayscaleRenderOptions.FromDataset(dataset, 0)));

            var background = lut(pixels.GetPixel(10, 240));
            var vessel = lut(pixels.GetPixel(127, 20));

            Assert.InRange(background, 120, 220);
            Assert.InRange(vessel, 0, 80);
            Assert.True(background - vessel > 100);
        }

        [Fact]
        public void File_SyntheticDsaWithInvertedVoiLut_RendersVesselsDarkOnGrayBackground()
        {
            // Synthetic XA without Window Center/Width; VOI LUT Sequence: [0] = 0, then decreasing from 4095 to 16.
            var dataset = DicomFile.Open(TestData.Resolve("GH2218.dcm")).Dataset;
            var pixels = PixelDataFactory.Create(DicomPixelData.CreateFromDataset(dataset), 0);

            var lut = Gray(new GenericGrayscalePipeline(GrayscaleRenderOptions.FromDataset(dataset, 0)));

            var background = lut(pixels.GetPixel(10, 240));
            var vessel = lut(pixels.GetPixel(127, 20));

            Assert.InRange(background, 120, 220);
            Assert.InRange(vessel, 0, 80);
            Assert.True(background - vessel > 100);
        }

        [Fact]
        public void VOISequenceLUT_SignedInput_FirstMappedValueEncodedAsUS_IsNegative()
        {
            var lut = new VOISequenceLUT(LutItem(4096, 0xF800, i => i), signedInput: true);

            Assert.Equal(0, lut[-2048]);
            Assert.Equal(2048, lut[0]);
            Assert.Equal(4095, lut[2047]);
        }

        [Fact]
        public void Pipeline_InvertedNonMonotonicVoiLut_IsNotSaturated()
        {
            var dataset = Ramp(DicomUID.XRayAngiographicImageStorage, signed: false);
            dataset.Add(new DicomSequence(DicomTag.VOILUTSequence, LutItem(4096, 0, i => i == 0 ? 0 : Math.Max(16, 4095 - i))));

            var lut = Gray(new GenericGrayscalePipeline(GrayscaleRenderOptions.FromDataset(dataset, 0)));

            Assert.Equal(255, lut(1));
            Assert.InRange(lut(2048), 100, 160);
            Assert.InRange(lut(4095), 0, 5);
        }

        [Fact]
        public void Pipeline_SignedInputVoiLut_MapsNegativeValues()
        {
            var dataset = Ramp(DicomUID.SecondaryCaptureImageStorage, signed: true);
            dataset.Add(new DicomSequence(DicomTag.VOILUTSequence, LutItem(4096, 0xF800, i => i)));

            var lut = Gray(new GenericGrayscalePipeline(GrayscaleRenderOptions.FromDataset(dataset, 0)));

            Assert.InRange(lut(-2048), 0, 5);
            Assert.InRange(lut(2047), 250, 255);
        }

        [Fact]
        public void Pipeline_UseVOILUTDisabled_WindowAppliesToModalityOutput()
        {
            var dataset = Ramp(DicomUID.SecondaryCaptureImageStorage, signed: false);
            dataset.Add(new DicomSequence(DicomTag.VOILUTSequence, LutItem(4096, 0, _ => 4095)));
            dataset.AddOrUpdate(DicomTag.WindowCenter, "2048");
            dataset.AddOrUpdate(DicomTag.WindowWidth, "4096");

            var lut = Gray(new GenericGrayscalePipeline(GrayscaleRenderOptions.FromDataset(dataset, 0)) { UseVOILUT = false });

            Assert.InRange(lut(0), 0, 5);
            Assert.InRange(lut(4095), 250, 255);
        }

        [Fact]
        public void FromDataset_XAWithModalityLut_WindowDerivedFromStoredValues()
        {
            var dataset = Ramp(DicomUID.XRayAngiographicImageStorage, signed: false);
            dataset.Add(new DicomSequence(DicomTag.ModalityLUTSequence, LutItem(4096, 0, i => i * 16)));

            var options = GrayscaleRenderOptions.FromDataset(dataset, 0);

            Assert.Null(options.ModalityLUT);
            Assert.InRange(options.WindowWidth, 4000, 4096);
            Assert.InRange(options.WindowCenter, 2000, 2100);
        }

        // Output LUT yields ARGB grayscale values; the low byte is the gray level.
        private static Func<double, int> Gray(GenericGrayscalePipeline pipeline)
        {
            var lut = pipeline.LUT;
            lut.Recalculate();
            return v => (int)lut[v] & 0xFF;
        }

        private static DicomDataset LutItem(int entries, int firstMapped, Func<int, int> value)
        {
            var data = new ushort[entries];
            for (int i = 0; i < entries; i++)
            {
                data[i] = (ushort)value(i);
            }
            return new DicomDataset
            {
                new DicomUnsignedShort(DicomTag.LUTDescriptor, (ushort)entries, (ushort)firstMapped, (ushort)16),
                new DicomUnsignedShort(DicomTag.LUTData, data)
            };
        }

        // 12 bit horizontal ramp: 0..4095 (or -2048..2047 when signed)
        private static DicomDataset Ramp(DicomUID sopClass, bool signed)
        {
            const int width = 256, height = 2;
            var dataset = new DicomDataset(DicomTransferSyntax.ExplicitVRLittleEndian)
            {
                { DicomTag.SOPClassUID, sopClass },
                { DicomTag.SOPInstanceUID, "1.2.3.4.5.6.7" },
                { DicomTag.Rows, (ushort)height },
                { DicomTag.Columns, (ushort)width },
                { DicomTag.BitsAllocated, (ushort)16 },
                { DicomTag.BitsStored, (ushort)12 },
                { DicomTag.HighBit, (ushort)11 },
                { DicomTag.PixelRepresentation, (ushort)(signed ? 1 : 0) },
                { DicomTag.SamplesPerPixel, (ushort)1 },
                { DicomTag.PhotometricInterpretation, PhotometricInterpretation.Monochrome2.Value },
            };
            var pixels = new byte[width * height * 2];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int v = x * 16 + 15 + (signed ? -2048 : 0);
                    BitConverter.GetBytes((ushort)(v & 0x0FFF)).CopyTo(pixels, (y * width + x) * 2);
                }
            }
            DicomPixelData.CreateNew(dataset).AddFrame(new MemoryByteBuffer(pixels));
            return dataset;
        }
    }
}
