using Autofac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.IServices;
using WJP.BLL.Services;

namespace WJP.BLL.Modules
{
    public class ServiceModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<PostService>().As<IPostService>(); 
            builder.RegisterType<UserService>().As<IUserService>();
            builder.RegisterType<MessageService>().As<IMessageService>();
            builder.RegisterType<SubscriberService>().As<ISubscriberService>();
            builder.RegisterType<PageEntryService>().As<IPageEntryService>();

            base.Load(builder);
        }
    }
}
