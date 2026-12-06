
global using __LOGLEVEL = System.Diagnostics.TraceEventType;
global using __LOGGER = System.IProgress<string>;

global using __STREAM = System.IO.Stream;

global using __STREAMFUNC = System.Func<System.IO.FileMode, System.IO.Stream>;

#if NET
global using __SIZEOFAPI = System.Runtime.CompilerServices.Unsafe;
#else
global using __SIZEOFAPI = System.Runtime.InteropServices.Marshal;
#endif