using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.ViewModels;

namespace WJP.BLL.IServices
{
    public interface IUserService
    {
        LoginResultViewModel Login(LoginViewModel viewModel);
    }
}
