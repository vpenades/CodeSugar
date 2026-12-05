// GENERATOR_REQUIRES: Avalonia

#if NET8_0_OR_GREATER

using System;
using System.Diagnostics.CodeAnalysis;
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
        public static bool TryGetFileSystemInfo(this __AVALONIASTORAGEITEM storage, [NotNullWhen(true)] out __SINFO sinfo)
        {
            switch (storage)
            {
                case null: sinfo = null; return false;
                case __AVALONIASTORAGEFILE file when TryGetFileInfo(file, out var finfo): sinfo = finfo; return true;
                case __AVALONIASTORAGEFOLDER folder when TryGetDirectoryInfo(folder, out var dinfo): sinfo = dinfo; return true;
                default: throw new NotImplementedException(storage.GetType().Name);
            }
        }

        public static bool TryGetDirectoryInfo(this __AVALONIASTORAGEFOLDER folder, out __DINFO dinfo)
        {
            dinfo = null;
            if (folder == null) return false;
            var path = folder.TryGetLocalPath();
            if (string.IsNullOrWhiteSpace(path)) return false;
            dinfo = new System.IO.DirectoryInfo(path);
            return true;
        }

        public static bool TryGetFileInfo(this __AVALONIASTORAGEFILE file, out __FINFO finfo)
        {
            finfo = null;
            if (file == null) return false;
            var path = file.TryGetLocalPath();
            if (string.IsNullOrWhiteSpace(path)) return false;
            finfo = new __FINFO(path);
            return true;
        }

        public static __STREAMTASK GetStreamTask(this __AVALONIASTORAGEFILE file)
        {
            ArgumentNullException.ThrowIfNull(file);

            async Task<__STREAM> rsf(System.IO.FileMode mode, System.Threading.CancellationToken token)
            {
                switch (mode)
                {
                    case FileMode.Open: return await file.OpenReadAsync();
                    case FileMode.Create: return await file.OpenWriteAsync();
                    default: throw new NotSupportedException();
                }
            }

            return rsf;
        }        
    }
}

#endif