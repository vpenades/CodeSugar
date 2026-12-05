

global using __LOGLEVEL = System.Diagnostics.TraceEventType;
global using __LOGGER = System.IProgress<string>;

global using __PATHCASING = System.IO.MatchCasing;

global using __FINFO = System.IO.FileInfo;
global using __DINFO = System.IO.DirectoryInfo;
global using __SINFO = System.IO.FileSystemInfo;

global using __STREAM = System.IO.Stream;
global using __STREAMFUNC = System.Func<System.IO.FileMode, System.IO.Stream>;
global using __STREAMTASK = System.Func<System.IO.FileMode, System.Threading.CancellationToken, System.Threading.Tasks.Task<System.IO.Stream>>;

#if __REFERENCES_MICROSOFTEXTENSIONSFILEPROVIDERSABSTRACTIONS
global using __XPROVIDER = Microsoft.Extensions.FileProviders.IFileProvider;
global using __XINFO = Microsoft.Extensions.FileProviders.IFileInfo;
global using __XDIRECTORY = Microsoft.Extensions.FileProviders.IDirectoryContents;
#endif

