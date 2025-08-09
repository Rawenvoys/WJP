using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.Services;

namespace WJP.WebScheduler
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            AppDomain.CurrentDomain.FirstChanceException += FirstChanceHandler;
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new MailerService_WJP()
            };
            ServiceBase.Run(ServicesToRun);
        }


        private static void FirstChanceHandler(object sender, FirstChanceExceptionEventArgs e)
        {
            new MonitoringService().SendMailOnError(e.Exception);
        }
    }
}
