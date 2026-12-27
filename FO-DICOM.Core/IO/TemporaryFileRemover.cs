// Copyright (c) 2012-2026 fo-dicom contributors.
// Licensed under the Microsoft Public License (MS-PL).
#nullable disable

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace FellowOakDicom.IO
{

    /// <summary>
    /// Support class for removing temporary files, with repeated attempts if required.
    /// </summary>
    public class TemporaryFileRemover : IDisposable
    {
        #region FIELDS

        /// <summary>
        /// Singleton instance of the temporary file remover.
        /// </summary>
        private static readonly TemporaryFileRemover _instance = new TemporaryFileRemover();

        private readonly object _locker = new object();

        private readonly List<IFileReference> _files = new List<IFileReference>();

        /// <summary>
        /// The temporary files that were created by this process and that have not been garbage collected yet.
        /// The table holds the files weakly, so it does not delay their finalization.
        /// </summary>
        private readonly ConditionalWeakTable<IFileReference, object> _trackedFiles = new ConditionalWeakTable<IFileReference, object>();

        private Task _running;

        #endregion

        #region CONSTRUCTORS

        /// <summary>
        /// Initializes an instance of the <see cref="TemporaryFileRemover"/> class.
        /// </summary>
        /// <remarks>Private constructor since only a singleton instance of the class is required.</remarks>
        private TemporaryFileRemover()
        {
        }

        /// <summary>
        /// Destructor.
        /// </summary>
        ~TemporaryFileRemover()
        {
            DeleteAllRemainingFiles();
        }

        #endregion

        #region METHODS

        /// <summary>
        /// Delete the specified temporary file.
        /// </summary>
        /// <param name="file"></param>
        public static void Delete(IFileReference file)
        {
            if (!file.IsTempFile)
            {
                throw new DicomIoException("Only temporary files should be removed through this operation.");
            }
            _instance.DeletePrivate(file);
        }

        /// <summary>
        /// Delete all temporary files that were created by this process through <see cref="TemporaryFile.Create"/> and
        /// that still exist, without waiting for the garbage collector to finalize the objects that use them.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Temporary files are normally deleted when the objects using them are finalized, which is not guaranteed to
        /// happen before the process exits. Call this method right before the application exits to delete the files
        /// that are left.
        /// </para>
        /// <para>
        /// Files that are still in use are deleted as well. Do not access DICOM files, datasets or images that may be
        /// backed by a temporary file after calling this method, and do not call it while DICOM files are being received.
        /// Files that have been moved to a permanent location are not affected.
        /// </para>
        /// <para>
        /// A file that cannot be deleted, for example because it is locked, does not cause an exception. Its removal is
        /// attempted again in the background for as long as the process is running.
        /// </para>
        /// </remarks>
        public static void DeleteAll() => _instance.DeleteAllPrivate();

        /// <summary>
        /// Keep track of the specified temporary file, so that it can be deleted by <see cref="DeleteAll"/>.
        /// </summary>
        /// <param name="file">Temporary file.</param>
        internal static void Track(IFileReference file) => _instance._trackedFiles.AddOrUpdate(file, null);

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            DeleteAllRemainingFiles();
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Final attempt to delete all remaining files.
        /// </summary>
        private void DeleteAllRemainingFiles()
        {
            foreach (var file in _files)
            {
                try
                {
                    file.Delete();
                }
                catch
                {
                    // Deletion failed, do nothing.
                }
            }
        }

        /// <summary>
        /// Delete all tracked files that are still temporary. Files that were queued earlier because their removal failed
        /// are attempted once more.
        /// </summary>
        private void DeleteAllPrivate()
        {
            foreach (var trackedFile in _trackedFiles)
            {
                // moving a file to its permanent location resets this flag
                if (trackedFile.Key.IsTempFile)
                {
                    DeletePrivate(trackedFile.Key);
                }
            }

            lock (_locker)
            {
                DeleteAllRemainingFiles();
            }
        }

        /// <summary>
        /// Delete single file. If removal fails, place the file on queue for re-attempted removal.
        /// </summary>
        /// <param name="file">File name.</param>
        private void DeletePrivate(IFileReference file)
        {
            try
            {
                if (file.Exists) file.Delete();
            }
            catch
            {
                if (file.Exists)
                {
                    lock (_locker)
                    {
                        _files.Add(file);
                        if (_running == null || _running.IsCompleted)
                        { 
                            _running = DeleteAllAsync();
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Event handler for repeated file removal attempts.
        /// </summary>
        private async Task DeleteAllAsync()
        {
            while (true)
            {
                lock (_locker)
                {
                    foreach (var file in _files)
                    {
                        try
                        {
                            file.Delete();
                        }
                        catch
                        {
                            // Just ignore if deletion fails.
                        }
                    }
                    _files.RemoveAll(file => !file.Exists);

                    if (_files.Count == 0)
                    {
                        break;
                    }
                }

                await Task.Delay(1000).ConfigureAwait(false);
            }
        }

        #endregion
    }
}
