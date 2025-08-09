using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.IServices;
using WJP.Common.ViewModels;
using WJP.DAL.ADO;
using WJP.DAL.IRepository;

namespace WJP.BLL.Services
{
    public class MessageService : IMessageService
    {
        private IMessageRepository _messageRepository;

        public MessageService(IMessageRepository messageRepository)
        {
            _messageRepository = messageRepository;
        }


        public bool SaveMessage(SaveMessageViewModel vm)
        {
            try
            {
                DateTime utcNow = DateTime.UtcNow;
                DateTime localNow;
                if (!DateTime.TryParse(vm.CreateDate, out localNow))
                    localNow = utcNow;

                WJPMessageDto message = new WJPMessageDto()
                {
                    Name = vm.Name,
                    Email = vm.Email,
                    Content = vm.Content,
                    CreateDateUTC = utcNow,
                    CreateDate = localNow
                };

                _messageRepository.Add(message);
                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public MessageListViewModel GetMessages()
        {
            try
            {
                var messages = _messageRepository.GetAll();
                MessageListViewModel result = new MessageListViewModel();
                var messagesViewModel = messages.Select(m => new MessageViewModel()
                {
                    Id = m.Id,
                    Name = m.Name,
                    Email = m.Email,
                    CreateDate = m.CreateDate.ToString("yyyy-MM-dd HH:mm")
                }).ToList();
                result.Messages = messagesViewModel;
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public MessageViewModel GetMessage(long id)
        {
            try
            {
                var message = _messageRepository.Get(id);
                if (message == null)
                    return null;

                return new MessageViewModel()
                {
                    Id = message.Id,
                    Name = message.Name,
                    Email = message.Email,
                    CreateDate = message.CreateDate.ToString("yyyy-MM-dd HH:mm"),
                    Content = message.Content
                };
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool DeleteMessage(long id)
        {
            try
            {
                int rowsAffected = _messageRepository.Delete(id);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
