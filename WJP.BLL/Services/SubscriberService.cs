using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.IServices;
using WJP.Common.Consts;
using WJP.Common.ViewModels;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;

namespace WJP.BLL.Services
{
    public class SubscriberService : ISubscriberService
    {
        private ISubscriberRepository _subscriberRepository;

        public SubscriberService(ISubscriberRepository subscriberRepository)
        {
            _subscriberRepository = subscriberRepository;
        }

        public SaveSubscriberResultViewModel SaveSubscriber(SaveSubscriberViewModel vm)
        {
            try
            {
                DateTime utcNow = DateTime.UtcNow;
                DateTime localNow;
                if (!DateTime.TryParse(vm.CreateDate, out localNow))
                    localNow = utcNow;

                if (IsAlreadySubsribe(vm.Email))
                    return new SaveSubscriberResultViewModel()
                    {
                        Status = false,
                        ErrorMessage = ValidationMessage.SUBSCRIBER_EXIST
                    };

                WJPSubscriberDto subscriber = new WJPSubscriberDto()
                {
                    Email = vm.Email,
                    CreateDateUTC = utcNow,
                    CreateDate = localNow
                };

                _subscriberRepository.Add(subscriber);
                return new SaveSubscriberResultViewModel()
                {
                    Status = true
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public bool IsAlreadySubsribe(string email)
        {
            try
            {
                var subscriber = _subscriberRepository.Get(email);
                return subscriber != null;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
