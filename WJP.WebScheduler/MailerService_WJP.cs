using System;
using System.Reflection;
using System.ServiceProcess;
using System.Timers;
using WJP.BLL.Services;
using WJP.Common.Helpers;

namespace WJP.WebScheduler
{
    public partial class MailerService_WJP : ServiceBase
    {
        public MailerService_WJP()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            RegisterSendMails(1000); //1s
            RegisterClearMails(5000); //5s
        }

        private void RegisterSendMails(int time)
        {
            Timer sendMailsTimer = new Timer();
            sendMailsTimer.Interval = time;
            sendMailsTimer.Elapsed += new ElapsedEventHandler(this.SendMailsEvent);
            sendMailsTimer.Start();
        }

        private void RegisterClearMails(int time)
        {
            Timer clearMailsTimer = new Timer();
            clearMailsTimer.Interval = time;
            clearMailsTimer.Elapsed += new ElapsedEventHandler(this.ClearMailsEvent);
            clearMailsTimer.Start();
        }

        public void SendMailsEvent(object sender, ElapsedEventArgs e)
        {
            try
            {
                new MailService().SendMails();
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
            }
        }

        public void ClearMailsEvent(object sender, ElapsedEventArgs e)
        {
            try
            {
                new MailService().ClearMails();
            }
            catch (Exception ex)
            {
                NLogManager.Error(ex);
            }
        }

        protected override void OnStop()
        {

        }
    }
}
