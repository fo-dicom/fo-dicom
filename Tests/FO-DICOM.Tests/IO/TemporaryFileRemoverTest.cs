// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using FellowOakDicom.IO;
using FellowOakDicom.IO.Buffer;
using System;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
using Xunit;

namespace FellowOakDicom.Tests.IO
{

    [Collection(TestCollections.General)]
    public class TemporaryFileRemoverTest : IDisposable
    {
        private readonly string _path = TestData.Resolve("Temporary Path " + Guid.NewGuid());

        public TemporaryFileRemoverTest()
        {
            TemporaryFile.StoragePath = _path;
        }

        public void Dispose()
        {
            TemporaryFile.StoragePath = null;
            Directory.Delete(_path, true);
        }

        [Fact]
        public void DeleteAll_FilesStillReferenced_AreDeleted()
        {
            var file = TemporaryFile.Create();
            var buffer = new TempFileBuffer(new byte[] { 1, 2, 3 });
            Assert.Equal(2, Directory.GetFiles(_path).Length);

            TemporaryFileRemover.DeleteAll();

            Assert.Empty(Directory.GetFiles(_path));
            GC.KeepAlive(file);
            GC.KeepAlive(buffer);
        }

        [Fact]
        public void DeleteAll_FileMovedToPermanentLocation_IsKept()
        {
            var file = TemporaryFile.Create();
            var destination = Path.Combine(_path, "permanent.dcm");
            file.Move(destination);

            TemporaryFileRemover.DeleteAll();

            Assert.True(File.Exists(destination));
            GC.KeepAlive(file);
        }

        [Fact]
        public void DeleteAll_FileAlreadyDeleted_DoesNotThrow()
        {
            var file = TemporaryFile.Create();
            TemporaryFileRemover.Delete(file);

            TemporaryFileRemover.DeleteAll();
            TemporaryFileRemover.DeleteAll();

            Assert.False(file.Exists);
        }

        [Fact]
        public void DeleteAll_DeletionFails_IsRetried()
        {
            var file = new LockedFileReference(Path.Combine(_path, "locked"));
            TemporaryFileRemover.Track(file);

            TemporaryFileRemover.DeleteAll();
            Assert.True(file.Exists);

            file.IsLocked = false;
            Assert.True(SpinWait.SpinUntil(() => !file.Exists, TimeSpan.FromSeconds(10)));
        }

        [Fact]
        public void Create_FileNotReferencedAnymore_IsStillDeletedByFinalizer()
        {
            CreateUnreferencedFile();
            Assert.Single(Directory.GetFiles(_path));

            GC.Collect();
            GC.WaitForPendingFinalizers();

            Assert.True(SpinWait.SpinUntil(() => Directory.GetFiles(_path).Length == 0, TimeSpan.FromSeconds(10)));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void CreateUnreferencedFile() => TemporaryFile.Create();

        /// <summary>
        /// Behaves like a file that cannot be deleted while it is locked by another process.
        /// </summary>
        private sealed class LockedFileReference : IFileReference
        {
            private readonly FileReference _file;

            public LockedFileReference(string fileName)
            {
                _file = new FileReference(fileName);
                _file.Create().Dispose();
            }

            public volatile bool IsLocked = true;

            public string Name => _file.Name;

            public bool Exists => _file.Exists;

            public bool IsTempFile { get; set; } = true;

            public IDirectoryReference Directory => _file.Directory;

            public Stream Create() => _file.Create();

            public Stream Open() => _file.Open();

            public Stream OpenRead() => _file.OpenRead();

            public Stream OpenWrite() => _file.OpenWrite();

            public void Delete()
            {
                if (IsLocked)
                {
                    throw new IOException("The file is locked.");
                }
                _file.Delete();
            }

            public void Move(string dstFileName, bool overwrite = false) => _file.Move(dstFileName, overwrite);

            public byte[] GetByteRange(long offset, int count) => _file.GetByteRange(offset, count);

            public void GetByteRange(long offset, int count, byte[] output) => _file.GetByteRange(offset, count, output);
        }
    }
}
