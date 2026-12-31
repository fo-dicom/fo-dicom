// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;
using Xunit;
using FellowOakDicom.TagsAccessors;

namespace FellowOakDicom.Tests
{

    [Collection(TestCollections.General)]
    public class DicomDatasetTypedGetTest
    {
        #region Unit tests
        [Fact]
        public void Get_ValueCount_Succeeds()
        {
            Assert.Equal(_stringTestData.Values.Length, _stringTestData.Dataset.SOPClassesSupported.Values.Length);
        }

        [Fact]
        public void GetElem_TagMissing_ShouldThrow()
        {
            var dataset = new DicomDataset();

            var e = Record.Exception(() => dataset.SOPClassesSupported.Values);
            Assert.IsType<NullReferenceException>(e);
        }


        [Fact]
        public void Get_Value_Succeeds()
        {
            Assert.Equal(_uLTestData.Values[1], _uLTestData.Dataset.SimpleFrameList.Values[1]);
        }

        [Fact]
        public void Get_Value_TagMissing_ShouldThrow()
        {
            var dataset = new DicomDataset();

            var e = Record.Exception(() => dataset.SimpleFrameList.Values[0]);
            Assert.IsType<NullReferenceException>(e);
            var ex = Record.Exception(() => dataset.SimpleFrameList.GetValues());
            Assert.IsType<NullReferenceException>(e);
        }

        [Fact]
        public void Get_Value_OutOfRange_ShouldThrow()
        {
            var e = Record.Exception(() => _uLTestData.Dataset.SimpleFrameList.Values[_uLTestData.Values.Length]);

            Assert.IsType<IndexOutOfRangeException>(e);
        }

        [Fact]
        public void Get_Value_NegativeIndex_OutOfRange_ShouldThrow()
        {
            var e = Record.Exception(() => _uLTestData.Dataset.SimpleFrameList.Values[-1]);

            Assert.IsType<IndexOutOfRangeException>(e);
        }

        [Fact]
        public void TryGet_Value_Success()
        {
            bool success = _uLTestData.Dataset.SimpleFrameList.TryGetValues(out var values);

            Assert.True(success);
            Assert.Equal(_uLTestData.Values[0], values[0]);
        }

        [Fact]
        public void Get_Values_Succeeds()
        {
            Assert.Equal(_uLTestData.Values, _uLTestData.Dataset.SimpleFrameList.Values);
        }

        [Fact]
        public void Get_Values_Throw()
        {
            var ds = new DicomDataset();

            var e = Record.Exception(() => ds.SimpleFrameList.Values);

            Assert.IsType<NullReferenceException>(e);
        }

        [Fact]
        public void Get_Values_EmptyArray_Success()
        {
            Assert.Equal(_emptyStringTestData.Dataset.SOPClassesSupported.Values, Array.Empty<DicomUID>());
        }

        [Fact]
        public void Try_Get_Values_TagMissing_Fails()
        {
            var dataset = new DicomDataset();
            bool success = dataset.SOPClassesSupported.TryGetValues(out var _);

            Assert.False(success);
        }

        [Fact]
        public void Try_Get_Values_TagEmpty_Success()
        {
            bool success = _emptyStringTestData.Dataset.SOPClassesSupported.TryGetValues(out var _);
            bool exists = _emptyStringTestData.Dataset.SOPClassesSupported.Exists;
            var values = _emptyStringTestData.Dataset.SOPClassesSupported.Values;

            Assert.True(exists);
            Assert.False(success);
            Assert.Equal(Array.Empty<DicomUID>(), values);
        }

        [Fact]
        public void Get_SingleValue_Success()
        {
            Assert.Equal(_singleValueTestData.Values[0], _singleValueTestData.Dataset.Modality.StringValue);
        }

        [Fact]
        public void TryGet_SingleValue_Success()
        {
            bool success = _singleValueTestData.Dataset.Modality.TryGetValue(out var value);

            Assert.True(success);
            Assert.Equal(_singleValueTestData.Values[0], value);
        }

        [Fact]
        public void TryGet_SingleValue_Fail()
        {
            var ds = new DicomDataset();
            bool success = ds.Modality.TryGetValue(out var _);

            Assert.False(success);
        }

        [Fact]
        public void Get_String_Success()
        {
            string testValue = _stringTestData.Dataset.GetString(_stringTestData.Tag);

            Assert.Equal(string.Join("\\", _stringTestData.Values), testValue);
        }

        [Fact]
        public void Get_String_NonStringTag_ShouldThrow()
        {
            var e = Record.Exception(() => _uLTestData.Dataset.GetString(_stringTestData.Tag));

            Assert.IsType<DicomDataException>(e);
        }

        [Fact]
        public void TryGet_String_EmptyTag_Success()
        {
            bool success = _emptyStringTestData.Dataset.TryGetString(_emptyStringTestData.Tag, out string testValue);

            Assert.True(success);
            Assert.Equal(string.Empty, testValue);
        }

        [Fact]
        public void TryGet_String_TagMissing_Fail()
        {
            var ds = new DicomDataset();
            bool success = ds.TryGetString(DicomTag.Modality, out _);

            Assert.False(success);
        }

        /// <summary>
        /// issue #720
        /// </summary>
        /// <param name="element"></param>
        /// <param name="expected"></param>
        [Theory]
        [MemberData(nameof(ValueElementsWithNoValues))]
        [MemberData(nameof(ValueElementsWithSingleValue))]
        [MemberData(nameof(ValueElementsWithTwoValues))]
        public void Get_Values_ObjectArray_Success(DicomElement element, object[] expected)
        {
            var ds = new DicomDataset(new[] { element }, false); // skip validation, since the intention of this test is retrieving various numbers of objects, even if they are violating VR constraints

            object[] objects = ds.GetValues<object>(element.Tag);

            Assert.Equal(expected, objects);
        }

        [Fact]
        public void TryGetStringMayNeverThrow()
        {
            var ds = new DicomDataset
            {
                // add some empty values
                { DicomTag.PregnancyStatus, "" }
            };

            foreach (var item in ds)
            {
                Assert.Null(Record.Exception(() => Assert.True(ds.TryGetString(item.Tag, out var _))));
            }
        }

        [Fact]
        public void TagAccessor_Getter_MissingAndPresentValues()
        {
            var dataset = new DicomDataset();

            Assert.False(dataset.StudyDescription.Exists);
            Assert.False(dataset.StudyDescription.ExistsWithValue);
            Assert.False(dataset.StudyDescription.TryGetValue(out _));

            dataset.Add(DicomTag.StudyDescription, "A study");

            Assert.True(dataset.StudyDescription.Exists);
            Assert.True(dataset.StudyDescription.ExistsWithValue);
            Assert.True(dataset.StudyDescription.TryGetValue(out var value));
            Assert.Equal("A study", value);
        }

        [Fact]
        public void TagAccessor_SetSingleStringValue_CreatesAndUpdatesItem()
        {
            var dataset = new DicomDataset();

            dataset.SetStudyDescription("First description");
            dataset.SetStudyDescription("Updated description");

            var item = dataset.GetDicomItem<DicomLongString>(DicomTag.StudyDescription);
            Assert.NotNull(item);
            Assert.Equal(DicomVR.LO, item.ValueRepresentation);
            Assert.Equal("Updated description", item.GetString());
            Assert.Equal("Updated description", dataset.StudyDescription.GetValue());
        }

        [Fact]
        public void TagAccessor_SetMultipleStringValues_CreatesMultiValueItem()
        {
            var dataset = new DicomDataset();
            string[] expected = ["ORIGINAL", "PRIMARY"];

            dataset.SetImageType(expected);

            var item = dataset.GetDicomItem<DicomCodeString>(DicomTag.ImageType);
            Assert.NotNull(item);
            Assert.Equal(DicomVR.CS, item.ValueRepresentation);
            Assert.Equal(string.Join("\\", expected), item.GetString());
            Assert.Equal(expected, dataset.ImageType.GetValues());
        }

        [Fact]
        public void TagAccessor_SetOverloadedValues_UsesExpectedRepresentation()
        {
            var dataset = new DicomDataset();
            var studyDate = new DateTime(2026, 12, 29);

            dataset.SetStudyDate(studyDate);
            Assert.Equal("20261229", dataset.GetString(DicomTag.StudyDate));
            Assert.Equal(DicomVR.DA, dataset.GetDicomItem<DicomDate>(DicomTag.StudyDate).ValueRepresentation);

            dataset.SetStudyDate("20261230");
            Assert.Equal("20261230", dataset.GetString(DicomTag.StudyDate));

            dataset.SetSOPClassUID(DicomUID.CTImageStorage);
            Assert.Equal(DicomUID.CTImageStorage.UID, dataset.GetString(DicomTag.SOPClassUID));
            Assert.Equal(DicomVR.UI, dataset.GetDicomItem<DicomUniqueIdentifier>(DicomTag.SOPClassUID).ValueRepresentation);

            dataset.SetSOPClassUID(DicomUID.CTImageStorage.UID);
            Assert.Equal(DicomUID.CTImageStorage.UID, dataset.GetString(DicomTag.SOPClassUID));
        }

        [Fact]
        public void TagAccessor_SetSequenceValue_CreatesSequenceWithItems()
        {
            var dataset = new DicomDataset();
            var sequenceItem = new DicomDataset
            {
                { DicomTag.PatientID, "12345" }
            };

            dataset.SetDirectoryRecordSequence(sequenceItem);

            var sequence = dataset.GetDicomItem<DicomSequence>(DicomTag.DirectoryRecordSequence);
            Assert.NotNull(sequence);
            Assert.Single(sequence.Items);
            Assert.Equal("12345", sequence.Items[0].GetString(DicomTag.PatientID));
            Assert.True(dataset.DirectoryRecordSequence.ExistsWithValue);
        }

        [Fact]
        public void TagAccessor_SetPixelDataOverloads_CreatesExpectedElementTypes()
        {
            var dataset = new DicomDataset();

            dataset.SetPixelData((byte)1, (byte)2);
            var bytePixelData = dataset.GetDicomItem<DicomOtherByte>(DicomTag.PixelData);
            Assert.NotNull(bytePixelData);
            Assert.Equal(new byte[] { 1, 2 }, bytePixelData.Buffer.Data);

            dataset.SetPixelData((ushort)3, (ushort)4);
            var wordPixelData = dataset.GetDicomItem<DicomOtherWord>(DicomTag.PixelData);
            Assert.NotNull(wordPixelData);
            Assert.Equal((ushort)3, wordPixelData.Get<ushort>(0));
            Assert.Equal((ushort)4, wordPixelData.Get<ushort>(1));
        }

        #endregion

        #region Support data
        private readonly DatasetTestData<uint> _uLTestData = new(DicomTag.SimpleFrameList, [1, 2, 3]);
        private readonly DatasetTestData<string> _stringTestData = new(DicomTag.SOPClassesSupported, ["1.2.3", "4.5.6", "7.8.8.9"]);
        private readonly DatasetTestData<string> _emptyStringTestData = new(DicomTag.SOPClassesSupported, []);
        private readonly DatasetTestData<string> _singleValueTestData = new(DicomTag.Modality, ["CT"]);

        private class DatasetTestData<T>
        {
            public DatasetTestData(DicomTag tag, T[] values)
            {
                Dataset = [];
                Tag = tag;
                Values = values;

                Dataset.Add(tag, values);
            }

            public DicomTag Tag { get; private set; }
            public DicomDataset Dataset { get; private set; }
            public T[] Values { get; private set; }
        }

        /// <summary>
        /// instances of DicomValueElement-derived classes with no values
        /// </summary>
        public static readonly object[][] ValueElementsWithNoValues = [
            [new DicomFloatingPointDouble(DicomTag.SelectorFDValue), Array.Empty<object>()],
            [new DicomFloatingPointSingle(DicomTag.SelectorFLValue), Array.Empty<object>()],
            [new DicomOtherByte(DicomTag.SelectorOBValue), Array.Empty<object>()],
            [new DicomOtherDouble(DicomTag.SelectorODValue), Array.Empty<object>()],
            [new DicomOtherFloat(DicomTag.SelectorOFValue), Array.Empty<object>()],
            [new DicomOtherLong(DicomTag.SelectorOLValue), Array.Empty<object>()],
            [new DicomOtherWord(DicomTag.SelectorOWValue), Array.Empty<object>()],
            [new DicomSignedLong(DicomTag.SelectorSLValue), Array.Empty<object>()],
            [new DicomSignedShort(DicomTag.SelectorSSValue), Array.Empty<object>()],
            [new DicomUnsignedLong(DicomTag.SelectorULValue), Array.Empty<object>()],
            [new DicomUnsignedShort(DicomTag.SelectorUSValue), Array.Empty<object>()],
        ];

        /// <summary>
        /// instances of DicomValueElement-derived classes with single value
        /// </summary>
        public static readonly object[][] ValueElementsWithSingleValue = [
            [new DicomFloatingPointDouble(DicomTag.SelectorFDValue, 1), new object[] { 1D }],
            [new DicomFloatingPointSingle(DicomTag.SelectorFLValue, 1), new object[] { 1F }],
            [new DicomOtherByte(DicomTag.SelectorOBValue, 1), new object[] { (byte)1, }],
            [new DicomOtherDouble(DicomTag.SelectorODValue, 1), new object[] { 1D }],
            [new DicomOtherFloat(DicomTag.SelectorOFValue, 1), new object[] { 1F }],
            [new DicomOtherLong(DicomTag.SelectorOLValue, 1), new object[] { 1U }],
            [new DicomOtherWord(DicomTag.SelectorOWValue, 1), new object[] { (ushort)1 }],
            [new DicomSignedLong(DicomTag.SelectorSLValue, 1), new object[] { 1 }],
            [new DicomSignedShort(DicomTag.SelectorSSValue, 1), new object[] { (short)1 }],
            [new DicomUnsignedLong(DicomTag.SelectorULValue, 1), new object[] { 1U }],
            [new DicomUnsignedShort(DicomTag.SelectorUSValue, 1), new object[] { (ushort)1 }],
        ];

        /// <summary>
        /// instances of DicomValueElement-derived classes with 2 values
        /// </summary>
        public static readonly object[][] ValueElementsWithTwoValues = [
            [new DicomFloatingPointDouble(DicomTag.SelectorFDValue, 1, 2), new object[] { 1D, 2D }],
            [new DicomFloatingPointSingle(DicomTag.SelectorFLValue, 1, 2), new object[] { 1F, 2F }],
            [new DicomOtherByte(DicomTag.SelectorOBValue, 1, 2), new object[] { (byte)1, (byte)2 }],
            [new DicomOtherDouble(DicomTag.SelectorODValue, 1, 2), new object[] { 1D, 2D }],
            [new DicomOtherFloat(DicomTag.SelectorOFValue, 1, 2), new object[] { 1F, 2F }],
            [new DicomOtherLong(DicomTag.SelectorOLValue, 1, 2), new object[] { 1U, 2U }],
            [new DicomOtherWord(DicomTag.SelectorOWValue, 1, 2), new object[] { (ushort)1, (ushort)2 }],
            [new DicomSignedLong(DicomTag.SelectorSLValue, 1, 2), new object[] { 1, 2 }],
            [new DicomSignedShort(DicomTag.SelectorSSValue, 1, 2), new object[] { (short)1, (short)2 }],
            [new DicomUnsignedLong(DicomTag.SelectorULValue, 1, 2), new object[] { 1U, 2U }],
            [new DicomUnsignedShort(DicomTag.SelectorUSValue, 1, 2), new object[] { (ushort)1, (ushort)2 }],
        ];

        #endregion
    }
}
