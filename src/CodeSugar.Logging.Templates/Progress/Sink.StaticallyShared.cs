using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text;

#nullable disable

namespace __CODESUGAR_ROOTNAMESPACE__
{

    using __LOGPROGRESSFACTORY = Func<string, __LOGPROGRESS4>;

    partial class CodeSugarLoggingExtensions
    {
        /// <summary>
        /// This is the key used in <see cref="AppContext.GetData(string)"/>
        /// </summary>
        private const string _AppDataKey = "__ProgressLogging_26DD212C-F194-429C-903E-3D3340141371";

        

        public static void SetConsoleSharedLogger(this AppDomain appDomain, __LOGLEVEL infoLevel = _DefaultLogLevel, __LOGLEVEL? errorLevel = null)
        {
            SetSharedLogger(appDomain, name => new _PlainTextConsoleProgressSink(name, infoLevel, errorLevel));
        }

        public static void SetSharedLogger(this AppDomain appDomain, __LOGPROGRESSFACTORY logManager)
        {
            #if NET7_0_OR_GREATER
            System.AppContext.SetData(_AppDataKey, logManager);
            #else
            // under the hood, it points to System.AppContext.SetData
            appDomain.SetData(_AppDataKey, logManager); 
            #endif            
        }

        internal static bool TryGetSharedLogger(this AppDomain appDomain, out __LOGPROGRESSFACTORY logManager)
        {
            #if NET7_0_OR_GREATER
            logManager = System.AppContext.GetData(_AppDataKey) as __LOGPROGRESSFACTORY;            
            #else
            // under the hood, it points to System.AppContext.GetData
            logManager = appDomain.GetData(_AppDataKey) as __LOGPROGRESSFACTORY;            
            #endif
            
            return logManager != null;
        }
        

        [return: NotNull]
        public static __LOGPROGRESS1 GetSharedOrTraceLogger(this Type targetType)
        {
            if (targetType == null) return _NullProgressSink<string>.Instance;

            return TryGetSharedLogger(System.AppDomain.CurrentDomain, out var logMgr) && logMgr != null
                ? _ProgressToShared.CastToBasicProgress(logMgr.Invoke(targetType.Name))
                : GetProgressToTraceLogger(targetType);
        }

        [return: NotNull]
        public static __LOGPROGRESS1 GetSharedLogger(this Type targetType, __LOGPROGRESS1 deflogger = null)
        {
            if (targetType == null) return _NullProgressSink<string>.Instance;

            return TryGetSharedLogger(System.AppDomain.CurrentDomain, out var logMgr) && logMgr != null
                ? _ProgressToShared.CastToBasicProgress(logMgr.Invoke(targetType.Name))
                : deflogger ?? _NullProgressSink<string>.Instance;
        }

        [System.Diagnostics.DebuggerDisplay("Logging for {_type.Name}")]
        private sealed class _ProgressToShared : __LOGPROGRESS0, __LOGPROGRESS1, __LOGPROGRESS2, __LOGPROGRESS3, __LOGPROGRESS4, __LOGPROGRESSEX, IServiceProvider
        {
            #region lifecycle

            public static __LOGPROGRESS1 CastToBasicProgress(__LOGPROGRESS4 sink)
            {
                if (sink is __LOGPROGRESS1 log1) return log1;
                return new _ProgressToShared(sink);
            }
                

            private _ProgressToShared(__LOGPROGRESS4 sink)
            {
                System.Diagnostics.Debug.Assert(sink != null);
                _sink = sink;
            }

            #endregion

            #region data            
            private readonly __LOGPROGRESS4 _sink;

            #endregion

            #region API

            public void Report((__LOGLEVEL level, Exception ex, string msg, object[] args) value)
            {
                _sink.ReportLog(value.level, value.ex, value.msg, value.args);
            }

            public void Report((__LOGLEVEL level, Exception ex, string msg) value)
            {
                _sink.ReportLog(value.level, value.ex, value.msg);
            }

            public void Report(Exception ex)
            {
                _sink.ReportLog(__LOGLEVEL.Error, ex, ex.Message);
            }

            public void Report((__LOGLEVEL level, string msg) value)
            {
                _sink.ReportLog(value.level, null, value.msg);
            }

            public void Report(int value)
            {
                _sink.ReportLog(__LOGLEVEL.Verbose, value.ToString());
            }

            public void Report(string value)
            {
                _sink.ReportLog(__LOGLEVEL.Verbose, value);
            }

            public object GetService(Type serviceType)
            {
                return serviceType == _sink.GetType() ? _sink : (object)null;
            }

            #endregion
        }
    }
}
