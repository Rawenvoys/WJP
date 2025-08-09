using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.Helpers
{
    public static class NLogManager
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        #region Trace
        public static void Trace(string className, string methodName, string message)
        {
            var trace = string.Format("[{0}][{1}]: {2}", className, methodName, message);
            logger.Trace(trace);
        }

        public static void Trace(string message)
        {
            logger.Trace(message);
        }
        #endregion

        #region Warn
        public static void Warn(string className, string methodName, string message)
        {
            var warn = string.Format("[{0}][{1}]: {2}", className, methodName, message);
            logger.Warn(warn);
        }
        #endregion

        #region Error
        public static void Error(Exception ex, string message)
        {
            logger.Error(ex, message);
        }

        public static void Error(Exception ex) => logger.ErrorException(ex.Message, ex);
        #endregion
    }
}
