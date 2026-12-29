// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;
using Xunit;

namespace FellowOakDicom.Tests.Bugs
{

    /// <summary>
    /// Regression tests for GitHub issue #2233: GetSingleValueOrDefault with a nullable DateTime
    /// returned null even though the DA, DT or TM value was present in the dataset.
    /// </summary>
    public class GH2233
    {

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
        public void GetSingleValueOrDefault_NullableDateTime_MissingTag_ReturnsDefault()
        {
            var ds = new DicomDataset();

            Assert.Null(ds.GetSingleValueOrDefault<DateTime?>(DicomTag.PatientBirthDate, null));
            Assert.False(ds.TryGetSingleValue<DateTime?>(DicomTag.PatientBirthDate, out var actual));
            Assert.Null(actual);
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

    }
}
