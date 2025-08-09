using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Helpers;

namespace WJP.BLL.Services
{
    public class MailService
    {
		public void SendMails()
		{
			try
			{
				NLogManager.Trace(typeof(MailService).Name, MethodBase.GetCurrentMethod().Name, "Sended successfully");
			}
			catch (Exception ex)
			{
				NLogManager.Error(ex);
			}
		}

		public void ClearMails()
		{
			try
			{
				NLogManager.Trace(typeof(MailService).Name, MethodBase.GetCurrentMethod().Name, "Cleared successfully");
			}
			catch (Exception ex)
			{
				NLogManager.Error(ex);
			}
		}
	}
}
