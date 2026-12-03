// GENERATOR_REQUIRES: log4net

using System;

using System.Globalization;

using log4net;
using log4net.Core;
using log4net.Util;

#nullable disable

using __LOG4NETLEVEL = log4net.Core.Level;

namespace __CODESUGAR_ROOTNAMESPACE__
{
    partial class CodeSugarLoggingExtensions
    {
        /// <summary>
        /// Sets log4net as the default shared logging sink
        /// </summary>
        /// <param name="appDomain"></param>
        public static void SetLog4netSharedLogger(this AppDomain appDomain)
        {
            SetSharedLogger(appDomain, _Getlog4netLogger);
        }

        private static __LOGPROGRESS4 _Getlog4netLogger(string name)
        {
            var log = log4net.LogManager.GetLogger(name);

            return log == null
                ? _NullProgressSink<(__LOGLEVEL level, System.Exception ex, string msg, object[] args)>.Instance
                : new _Log4NetToProgressAdapter(log);
        }


        /// <summary>
        /// Casts <see cref="log4net.ILog"/> to <see cref="__LOGPROGRESS1"/> which can be cased up to <see cref="__LOGPROGRESS4"/>
        /// </summary>
        /// <param name="log"></param>
        /// <returns></returns>
        public static __LOGPROGRESS1 ToProgressLog(this log4net.ILog log)
        {
            return log == null
                ? _NullProgressSink<string>.Instance
                : new _Log4NetToProgressAdapter(log);
        }

        public static __LOG4NETLEVEL ToLog4NetLevel(this __LOGLEVEL level)
        {
            switch (level)
            {
                case __LOGLEVEL.Verbose: return __LOG4NETLEVEL.Verbose;
                case __LOGLEVEL.Information: return __LOG4NETLEVEL.Info;
                case __LOGLEVEL.Warning: return __LOG4NETLEVEL.Warn;
                case __LOGLEVEL.Error: return __LOG4NETLEVEL.Error;
                case __LOGLEVEL.Critical: return __LOG4NETLEVEL.Critical;
                default: return __LOG4NETLEVEL.Verbose;
            }
        }

        [System.Diagnostics.DebuggerDisplay("log4net.ILog adapter")]
        private sealed class _Log4NetToProgressAdapter : __LOGPROGRESS0, __LOGPROGRESS1, __LOGPROGRESS2, __LOGPROGRESS3, __LOGPROGRESS4, __LOGPROGRESSEX, IServiceProvider
        {
            #region API

            public _Log4NetToProgressAdapter(ILog log)
            {
                _Log = log;
            }

            #endregion

            #region  data
            private readonly log4net.ILog _Log;

            private static readonly Type _thisDeclaringType = typeof(_Log4NetToProgressAdapter);            

            #endregion

            #region API            

            public void Report((__LOGLEVEL level, Exception ex, string msg, object[] args) value)
            {
                var level = ToLog4NetLevel(value.level);
                if (!_Log.Logger.IsEnabledFor(level)) return;

                var msg = new SystemStringFormat(CultureInfo.InvariantCulture, value.msg, value.args ?? Array.Empty<object>());

                _Log.Logger.Log(_thisDeclaringType, level, msg, value.ex);
            }

            public void Report((__LOGLEVEL level, Exception ex, string msg) value)
            {
                var level = ToLog4NetLevel(value.level);
                if (!_Log.Logger.IsEnabledFor(level)) return;                

                _Log.Logger.Log(_thisDeclaringType, level, value.msg, value.ex);
            }

            public void Report(Exception ex)
            {                
                if (!_Log.Logger.IsEnabledFor(__LOG4NETLEVEL.Error)) return;                

                _Log.Logger.Log(_thisDeclaringType, __LOG4NETLEVEL.Error, ex.Message, ex);
            }

            public void Report((__LOGLEVEL level, string msg) value)
            {
                var level = ToLog4NetLevel(value.level);
                if (!_Log.Logger.IsEnabledFor(level)) return;

                _Log.Logger.Log(_thisDeclaringType, level, value.msg, null);
            }

            public void Report(int value)
            {
                var level = ToLog4NetLevel(__LOGLEVEL.Verbose);
                if (!_Log.Logger.IsEnabledFor(level)) return;                

                _Log.Logger.Log(_thisDeclaringType, level, value.ToString(), null);                
            }

            public void Report(string value)
            {
                var level = ToLog4NetLevel(__LOGLEVEL.Verbose);
                if (!_Log.Logger.IsEnabledFor(level)) return;

                _Log.Logger.Log(_thisDeclaringType, level, value, null);
            }

            public object GetService(Type serviceType)
            {
                return serviceType == _Log.GetType() ? _Log : (object)null;
            }

            #endregion
        }
    }
}