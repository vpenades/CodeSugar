

global using __LOGLEVEL = System.Diagnostics.TraceEventType;
global using __LOGGER = System.IProgress<string>;

global using __LOGPROGRESS4 = System.IProgress<(System.Diagnostics.TraceEventType level, System.Exception ex, string msg, object[] args)>;
global using __LOGPROGRESS3 = System.IProgress<(System.Diagnostics.TraceEventType level, System.Exception ex, string msg)>;
global using __LOGPROGRESS2 = System.IProgress<(System.Diagnostics.TraceEventType level, string msg)>;
global using __LOGPROGRESS1 = System.IProgress<string>;
global using __LOGPROGRESS0 = System.IProgress<int>;
global using __LOGPROGRESSEX = System.IProgress<System.Exception>;