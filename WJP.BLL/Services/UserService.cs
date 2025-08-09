using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.BLL.IServices;
using WJP.Common.Consts;
using WJP.Common.Helpers;
using WJP.Common.ViewModels;
using WJP.DAL.IRepository;

namespace WJP.BLL.Services
{
    public class UserService : IUserService
    {
        private IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }


        public LoginResultViewModel Login(LoginViewModel viewModel)
        {
            LoginResultViewModel result = new LoginResultViewModel();
            var userDto = _userRepository.GetUser(viewModel.Email);
            if (userDto == null)
            {
                result.Status = false;
                result.ErrorMessage = ValidationMessage.LOGIN_FAILED;
                return result;
            }

            bool status = Md5Manager.IsHashCorrect(viewModel.Password, userDto.Password);
            if (!status)
            {
                result.Status = false;
                result.ErrorMessage = ValidationMessage.LOGIN_FAILED;
                return result;
            }

            result.Status = true;
            result.Id = userDto.Id;
            result.Email = userDto.Email;
            result.Role = userDto.Role;
            return result;
        }
    }
}
