// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.TagsAccessors;
using Xunit;

namespace FellowOakDicom.Tests.Bugs
{
    public class GH1296
    {

        [Fact]
        public void OpenFileWithDSNumbersEncodedInCulture()
        {
            // Arrange
            var inputFile = DicomFile.Open(TestData.Resolve("GH1296.dcm"));

            var expectedWindowCenter = 20958m;
            var actualWindowCenter = inputFile.Dataset.WindowCenter.Values[0];

            Assert.Equal(expectedWindowCenter, actualWindowCenter, 3);
        }

    }
}
