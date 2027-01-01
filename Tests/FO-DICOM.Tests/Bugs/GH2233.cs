// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;
using Xunit;

namespace FellowOakDicom.Tests.Bugs
{

    /// <summary>
    /// Regression tests for GitHub issue #2233: nullable value types in DicomDataset and
    /// DicomElement Get/TryGet APIs. Present values convert through the underlying type.
    /// TryGet succeeds with null when a nullable value is missing or empty, while
    /// Get*OrDefault still returns the caller-supplied default.
    /// </summary>
    public class GH2233
    {

        private enum SampleEnum
        {
            ZERO = 0,
            ONE = 1,
            TWO = 2
        }

        [Fact]
        public void GetSingleValueOrDefault_NullableDateTime_ReturnsPatientBirthDate()
        {
            var expected = new DateTime(1974, 12, 29);
            var ds = new DicomDataset();
            ds.Add(DicomTag.PatientBirthDate, expected);

            Assert.Equal(expected, ds.GetSingleValue<DateTime>(DicomTag.PatientBirthDate));
            Assert.Equal(expected, ds.GetSingleValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, null));
        }

        [Theory]
        [InlineData("DA")]
        [InlineData("TM")]
        [InlineData("DT")]
        public void GetSingleValueOrDefault_NullableDateTime_ReturnsValueForDateAndTimeVrs(string vr)
        {
            DicomTag tag;
            DateTime expected;
            switch (vr)
            {
                case "DA":
                    tag = DicomTag.PatientBirthDate;
                    expected = new DateTime(1974, 12, 29);
                    break;
                case "TM":
                    tag = DicomTag.StudyTime;
                    expected = new DateTime(1, 1, 1, 15, 19, 45);
                    break;
                default:
                    tag = DicomTag.AcquisitionDateTime;
                    expected = new DateTime(2016, 4, 20, 10, 20, 30);
                    break;
            }

            var ds = new DicomDataset { { tag, expected } };

            Assert.Equal(expected, ds.GetSingleValue<DateTime?>(tag));
            Assert.Equal(expected, ds.GetSingleValueOrDefault<DateTime?>(tag, null));
            Assert.True(ds.TryGetSingleValue<DateTime?>(tag, out var actual));
            Assert.Equal(expected, actual);
            Assert.Equal(expected, ds.GetDicomItem<DicomElement>(tag).Get<DateTime?>());
        }

        [Fact]
        public void NullableDateTime_MissingTag_TryGetSucceedsWithNull_GetOrDefaultReturnsDefault()
        {
            var ds = new DicomDataset();
            var fallback = new DateTime(2000, 1, 2);

            Assert.True(ds.TryGetSingleValue<DateTime?>(DicomTag.PatientBirthDate, out var tryValue));
            Assert.Null(tryValue);
            Assert.True(ds.TryGetValue<DateTime?>(DicomTag.PatientBirthDate, 0, out var indexedValue));
            Assert.Null(indexedValue);

            Assert.Null(ds.GetSingleValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, null));
            Assert.Equal(fallback, ds.GetSingleValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, fallback));
            Assert.Equal(fallback, ds.GetValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, 0, fallback));

            Assert.False(ds.TryGetSingleValue<DateTime>(DicomTag.PatientBirthDate, out var nonNullable));
            Assert.Equal(default, nonNullable);
        }

        [Fact]
        public void GetSingleValueOrDefault_NullableDouble_StillReturnsValue()
        {
            var ds = new DicomDataset { { DicomTag.PatientWeight, 72.5 } };

            Assert.Equal(72.5, ds.GetSingleValueOrDefault<double?>(DicomTag.PatientWeight, null));
        }

        [Theory]
        [InlineData("DA")]
        [InlineData("TM")]
        [InlineData("DT")]
        public void GetSingleValueOrDefault_DateRange_ReturnsRange(string vr)
        {
            DicomTag tag;
            DicomDateRange expected;
            switch (vr)
            {
                case "DA":
                    tag = DicomTag.StudyDate;
                    expected = new DicomDateRange(new DateTime(2016, 4, 20), new DateTime(2016, 4, 21));
                    break;
                case "TM":
                    tag = DicomTag.StudyTime;
                    expected = new DicomDateRange(new DateTime(1, 1, 1, 5, 10, 5), new DateTime(1, 1, 1, 19, 0, 20));
                    break;
                default:
                    tag = DicomTag.AcquisitionDateTime;
                    expected = new DicomDateRange(new DateTime(2016, 4, 20, 10, 20, 30), new DateTime(2016, 4, 21, 8, 50, 5));
                    break;
            }

            var ds = new DicomDataset();
            ds.Add(tag, expected);

            var actual = ds.GetSingleValueOrDefault<DicomDateRange>(tag, null);
            Assert.NotNull(actual);
            Assert.Equal(expected.Minimum, actual.Minimum);
            Assert.Equal(expected.Maximum, actual.Maximum);
        }

        [Fact]
        public void NullableInt_PresentEmptyAndMissing()
        {
            var present = new DicomDataset { { DicomTag.SeriesNumber, 7 } };
            Assert.Equal(7, present.GetSingleValue<int?>(DicomTag.SeriesNumber));
            Assert.Equal(7, present.GetValue<int?>(DicomTag.SeriesNumber, 0));
            Assert.True(present.TryGetSingleValue<int?>(DicomTag.SeriesNumber, out var presentValue));
            Assert.Equal(7, presentValue);
            Assert.Equal(7, present.GetSingleValueOrDefault<int?>(DicomTag.SeriesNumber, 99));
            Assert.Equal(new int?[] { 7 }, present.GetValues<int?>(DicomTag.SeriesNumber));

            var empty = new DicomDataset { { DicomTag.SeriesNumber, Array.Empty<string>() } };
            Assert.True(empty.TryGetSingleValue<int?>(DicomTag.SeriesNumber, out var emptyValue));
            Assert.Null(emptyValue);
            Assert.True(empty.TryGetValue<int?>(DicomTag.SeriesNumber, 0, out var emptyIndexed));
            Assert.Null(emptyIndexed);
            Assert.Equal(99, empty.GetSingleValueOrDefault<int?>(DicomTag.SeriesNumber, 99));
            Assert.Null(empty.GetSingleValueOrDefault<int?>(DicomTag.SeriesNumber, null));
            Assert.False(empty.TryGetSingleValue<int>(DicomTag.SeriesNumber, out _));

            var missing = new DicomDataset();
            Assert.True(missing.TryGetSingleValue<int?>(DicomTag.SeriesNumber, out var missingValue));
            Assert.Null(missingValue);
            Assert.Equal(99, missing.GetSingleValueOrDefault<int?>(DicomTag.SeriesNumber, 99));
            Assert.False(missing.TryGetSingleValue<int>(DicomTag.SeriesNumber, out _));
            Assert.Equal(99, missing.GetSingleValueOrDefault(DicomTag.SeriesNumber, 99));
        }

        [Fact]
        public void NullableDouble_PresentEmptyAndMissing()
        {
            var present = new DicomDataset { { DicomTag.PatientWeight, 72.5 } };
            Assert.Equal(72.5, present.GetSingleValue<double?>(DicomTag.PatientWeight));
            Assert.True(present.TryGetSingleValue<double?>(DicomTag.PatientWeight, out var presentValue));
            Assert.Equal(72.5, presentValue);
            Assert.Equal(72.5, present.GetSingleValueOrDefault<double?>(DicomTag.PatientWeight, 1.5));
            Assert.Equal(72.5, present.GetDicomItem<DicomElement>(DicomTag.PatientWeight).Get<double?>());

            var empty = new DicomDataset { { DicomTag.PatientWeight, string.Empty } };
            Assert.True(empty.TryGetSingleValue<double?>(DicomTag.PatientWeight, out var emptyValue));
            Assert.Null(emptyValue);
            Assert.Equal(1.5, empty.GetSingleValueOrDefault<double?>(DicomTag.PatientWeight, 1.5));
            Assert.False(empty.TryGetSingleValue<double>(DicomTag.PatientWeight, out _));

            var missing = new DicomDataset();
            Assert.True(missing.TryGetSingleValue<double?>(DicomTag.PatientWeight, out var missingValue));
            Assert.Null(missingValue);
            Assert.Equal(1.5, missing.GetSingleValueOrDefault<double?>(DicomTag.PatientWeight, 1.5));
            Assert.Null(missing.GetSingleValueOrDefault<double?>(DicomTag.PatientWeight, null));
            Assert.False(missing.TryGetSingleValue<double>(DicomTag.PatientWeight, out _));
        }

        [Fact]
        public void NullableUnsignedShort_PresentEmptyAndMissing()
        {
            var present = new DicomDataset { { DicomTag.Rows, (ushort)512 } };
            Assert.Equal((ushort)512, present.GetSingleValue<ushort?>(DicomTag.Rows));
            Assert.True(present.TryGetValue<ushort?>(DicomTag.Rows, 0, out var presentValue));
            Assert.Equal((ushort)512, presentValue);
            Assert.Equal((ushort)512, present.GetValueOrDefault<ushort?>(DicomTag.Rows, 0, (ushort)1));
            Assert.Equal(new ushort?[] { 512 }, present.GetValues<ushort?>(DicomTag.Rows));

            var empty = new DicomDataset { { DicomTag.Rows, Array.Empty<ushort>() } };
            Assert.True(empty.TryGetSingleValue<ushort?>(DicomTag.Rows, out var emptyValue));
            Assert.Null(emptyValue);
            Assert.Equal((ushort)1, empty.GetSingleValueOrDefault<ushort?>(DicomTag.Rows, (ushort)1));
            Assert.False(empty.TryGetSingleValue<ushort>(DicomTag.Rows, out _));

            var missing = new DicomDataset();
            Assert.True(missing.TryGetSingleValue<ushort?>(DicomTag.Rows, out var missingValue));
            Assert.Null(missingValue);
            Assert.Equal((ushort)1, missing.GetValueOrDefault<ushort?>(DicomTag.Rows, 0, (ushort)1));
            Assert.False(missing.TryGetSingleValue<ushort>(DicomTag.Rows, out _));
        }

        [Fact]
        public void NullableEnum_PresentEmptyAndMissing()
        {
            var present = new DicomDataset { { DicomTag.PixelRepresentation, (ushort)SampleEnum.TWO } };
            Assert.Equal(SampleEnum.TWO, present.GetSingleValue<SampleEnum?>(DicomTag.PixelRepresentation));
            Assert.True(present.TryGetSingleValue<SampleEnum?>(DicomTag.PixelRepresentation, out var presentValue));
            Assert.Equal(SampleEnum.TWO, presentValue);
            Assert.Equal(SampleEnum.TWO, present.GetSingleValueOrDefault<SampleEnum?>(DicomTag.PixelRepresentation, SampleEnum.ZERO));
            Assert.Equal(SampleEnum.TWO, present.GetDicomItem<DicomElement>(DicomTag.PixelRepresentation).Get<SampleEnum?>());

            var empty = new DicomDataset { { DicomTag.PixelRepresentation, Array.Empty<ushort>() } };
            Assert.True(empty.TryGetSingleValue<SampleEnum?>(DicomTag.PixelRepresentation, out var emptyValue));
            Assert.Null(emptyValue);
            Assert.Equal(SampleEnum.ONE, empty.GetSingleValueOrDefault<SampleEnum?>(DicomTag.PixelRepresentation, SampleEnum.ONE));
            Assert.False(empty.TryGetSingleValue<SampleEnum>(DicomTag.PixelRepresentation, out _));

            var missing = new DicomDataset();
            Assert.True(missing.TryGetSingleValue<SampleEnum?>(DicomTag.PixelRepresentation, out var missingValue));
            Assert.Null(missingValue);
            Assert.Equal(SampleEnum.ONE, missing.GetSingleValueOrDefault<SampleEnum?>(DicomTag.PixelRepresentation, SampleEnum.ONE));
            Assert.False(missing.TryGetSingleValue<SampleEnum>(DicomTag.PixelRepresentation, out _));
        }

        [Fact]
        public void NullableEnum_FromCodeString_PresentValue()
        {
            var ds = new DicomDataset { { DicomTag.PatientSex, SampleEnum.ONE.ToString() } };

            Assert.Equal(SampleEnum.ONE, ds.GetSingleValue<SampleEnum?>(DicomTag.PatientSex));
            Assert.True(ds.TryGetSingleValue<SampleEnum?>(DicomTag.PatientSex, out var actual));
            Assert.Equal(SampleEnum.ONE, actual);
            Assert.Equal(SampleEnum.ONE, ds.GetSingleValueOrDefault<SampleEnum?>(DicomTag.PatientSex, SampleEnum.ZERO));
        }

        [Fact]
        public void NullableEnum_FromLongString_PresentValue()
        {
            var ds = new DicomDataset { { DicomTag.Manufacturer, SampleEnum.TWO.ToString() } };

            Assert.Equal(SampleEnum.TWO, ds.GetSingleValue<SampleEnum>(DicomTag.Manufacturer));
            Assert.Equal(SampleEnum.TWO, ds.GetSingleValue<SampleEnum?>(DicomTag.Manufacturer));
            Assert.Equal(SampleEnum.TWO, ds.GetDicomItem<DicomElement>(DicomTag.Manufacturer).Get<SampleEnum?>());
        }

        [Fact]
        public void NullableDateTime_EmptyElement_TryGetSucceedsWithNull_GetOrDefaultReturnsDefault()
        {
            var ds = new DicomDataset { { DicomTag.PatientBirthDate, string.Empty } };
            var fallback = new DateTime(1980, 5, 6);

            Assert.True(ds.TryGetSingleValue<DateTime?>(DicomTag.PatientBirthDate, out var actual));
            Assert.Null(actual);
            Assert.Equal(fallback, ds.GetSingleValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, fallback));
            Assert.Null(ds.GetSingleValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, null));
            Assert.False(ds.TryGetSingleValue<DateTime>(DicomTag.PatientBirthDate, out _));
            Assert.Equal(new DateTime?[] { }, ds.GetValues<DateTime?>(DicomTag.PatientBirthDate));
        }

        [Fact]
        public void NullableConversionFailure_TryGetReturnsFalse_GetOrDefaultReturnsDefault()
        {
            var ds = new DicomDataset { { DicomTag.Modality, "CT" } };

            Assert.False(ds.TryGetSingleValue<double?>(DicomTag.Modality, out var actual));
            Assert.Null(actual);
            Assert.Equal(3.5, ds.GetSingleValueOrDefault<double?>(DicomTag.Modality, 3.5));
        }

        [Fact]
        public void NullableMultiValued_TryGetSingleValueReturnsFalse()
        {
            var ds = new DicomDataset { { DicomTag.SelectorISValue, 1, 2 } };

            Assert.False(ds.TryGetSingleValue<int?>(DicomTag.SelectorISValue, out var actual));
            Assert.Null(actual);
            Assert.Equal(9, ds.GetSingleValueOrDefault<int?>(DicomTag.SelectorISValue, 9));
            Assert.True(ds.TryGetValue<int?>(DicomTag.SelectorISValue, 1, out var second));
            Assert.Equal(2, second);
        }

    }
}
