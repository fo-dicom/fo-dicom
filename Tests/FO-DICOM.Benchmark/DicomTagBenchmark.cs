// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using BenchmarkDotNet.Attributes;
using FellowOakDicom.TagsAccessors;
using System;
using System.IO;
using System.Reflection;

namespace FellowOakDicom.Benchmark
{
    [MemoryDiagnoser]
    public class DicomTagBenchmark
    {
        private readonly string _rootPath;
        private DicomDataset _dataset;

        public DicomTagBenchmark()
        {
            _rootPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        }

        [GlobalSetup]
        public void Setup()
        {
            _dataset = DicomFile.Open(Path.Combine(_rootPath, "Data\\ct.dcm")).Dataset;
            // access at least one item in order to trigger loading of the dictionaries
            _dataset.GetSingleValue<string>(DicomTag.StudyDescription);
        }

        [Benchmark]
        public string AccessStringOld()
        {
            var studydesc = _dataset.GetSingleValue<string>(DicomTag.StudyDescription);
            return studydesc;
        }

        [Benchmark]
        public string AccessStringNew()
        {
            var studydesc = _dataset.StudyDescription.Value;
            return studydesc;
        }

        [Benchmark]
        public void SetStringOld()
        {
            _dataset.AddOrUpdate(DicomTag.StudyDescription, "new study description");
        }


        [Benchmark]
        public void SetStringNew()
        {
            _dataset.SetStudyDescription("new study description");
        }

        [Benchmark]
        public DateTime AccessDateTimeOld()
        {
            var studydesc = _dataset.GetSingleValue<DateTime>(DicomTag.StudyDate);
            return studydesc;
        }

        [Benchmark]
        public DateTime AccessDateTimeNew()
        {
            var studydesc = _dataset.StudyDate.Value;
            return studydesc;
        }

        [Benchmark]
        public string AccessDateTimeStringOld()
        {
            var studydesc = _dataset.GetSingleValue<string>(DicomTag.StudyDate);
            return studydesc;
        }

        [Benchmark]
        public string AccessDateTimeStringNew()
        {
            var studydesc = _dataset.StudyDate.StringValue;
            return studydesc;
        }

        [Benchmark]
        public void SetDateTimeOld()
        {
            _dataset.AddOrUpdate(DicomTag.StudyDate, DateTime.Now);
        }

        [Benchmark]
        public void SetDateTimeNew()
        {
            _dataset.SetStudyDate(DateTime.Now);
        }

    }
}
