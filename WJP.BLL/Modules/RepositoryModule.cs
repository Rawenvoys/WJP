using Autofac;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.DAL.IRepository;
using WJP.DAL.Repository;

namespace WJP.BLL.Modules
{
    public class RepositoryModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.RegisterType<PostRepository>().As<IPostRepository>();
            builder.RegisterType<UserRepository>().As<IUserRepository>();
            builder.RegisterType<MessageRepository>().As<IMessageRepository>();
            builder.RegisterType<SubscriberRepository>().As<ISubscriberRepository>();
            builder.RegisterType<PageEntryRepository>().As<IPageEntryRepository>();
            base.Load(builder);

        }
    }
}
