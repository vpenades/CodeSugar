// GENERATOR_REQUIRES: Avalonia Microsoft.Extensions.FileProviders.Abstractions

#if NET8_0_OR_GREATER

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Avalonia.Platform.Storage;

#nullable disable

using __AVALONIASTORAGEITEM = Avalonia.Platform.Storage.IStorageItem;
using __AVALONIASTORAGEFILE = Avalonia.Platform.Storage.IStorageFile;
using __AVALONIASTORAGEFOLDER = Avalonia.Platform.Storage.IStorageFolder;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarExtensions
    {
        public static __XINFO ToIFileInfo(this __AVALONIASTORAGEITEM storage)
        {
            switch (storage)
            {
                case null: return new Microsoft.Extensions.FileProviders.NotFoundFileInfo("?");

                case __AVALONIASTORAGEFILE file:
                    return TryGetFileInfo(file, out var finfo)
                        ? finfo.ToIFileInfo()
                        : new _IStorageFileAsIFileInfo(file);

                case __AVALONIASTORAGEFOLDER folder:
                    return TryGetDirectoryInfo(folder, out var dinfo)
                        ? dinfo.ToIFileInfo()
                        : new _IStorageFolderAsIFileInfo(folder);

                default: throw new NotImplementedException(storage.GetType().Name);
            }
        }


        [System.Diagnostics.DebuggerDisplay("_FileInfo {Name}")]
        internal class _IStorageFileAsIFileInfo : __XINFO
        {
            #region lifecycle
            public _IStorageFileAsIFileInfo(__AVALONIASTORAGEFILE file)
            {
                _File = file;
                LastModified = DateTime.Now; // it may be possible to retrieve datetime and legth from _File.GetBasicPropertiesAsync
            }

            #endregion

            #region data

            private readonly __AVALONIASTORAGEFILE _File;

            #endregion

            #region properties

            public bool IsDirectory => false;

            public bool Exists => _File != null;

            public long Length => 0;

            public string PhysicalPath => _File.TryGetLocalPath();

            public string Name => _File.Name;

            public DateTimeOffset LastModified { get; }

            #endregion

            #region API

            public Stream CreateReadStream()
            {
                return Task.Run(async () => await _File.OpenReadAsync()).Result;
            }

            #endregion
        }

        [System.Diagnostics.DebuggerDisplay("_FolderInfo {Name}")]
        internal class _IStorageFolderAsIFileInfo
            : __XINFO
            , __XDIRECTORY
        {
            #region lifecycle
            public _IStorageFolderAsIFileInfo(__AVALONIASTORAGEFOLDER folder)
            {
                _Folder = folder;
                _Contents = new Lazy<List<__XINFO>>(_ReadContentsBlocking);
                LastModified = DateTime.Now;
            }

            private List<__XINFO> _ReadContentsBlocking()
            {
                async Task<List<__XINFO>> _enumerate()
                {
                    var items = new List<__XINFO>();

                    await foreach (var item in _Folder.GetItemsAsync())
                    {
                        var finfo = ToIFileInfo(item);
                        items.Add(finfo);
                    }

                    return items;
                }

                return Task.Run(async () => await _enumerate()).Result;
            }

            #endregion

            #region data

            private readonly __AVALONIASTORAGEFOLDER _Folder;
            private readonly Lazy<List<__XINFO>> _Contents;

            #endregion

            #region properties

            public bool IsDirectory => true;

            public bool Exists => _Folder != null;

            public long Length => 0;

            public string PhysicalPath => _Folder.TryGetLocalPath();

            public string Name => _Folder.Name;

            public DateTimeOffset LastModified { get; }

            #endregion

            #region API

            public __STREAM CreateReadStream()
            {
                throw new NotSupportedException();
            }

            public IEnumerator<__XINFO> GetEnumerator()
            {
                return _Contents.Value.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

            #endregion
        }
    }
}

#endif