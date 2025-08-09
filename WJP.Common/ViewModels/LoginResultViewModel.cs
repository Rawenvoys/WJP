using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WJP.Common.Enums;

namespace WJP.Common.ViewModels
{
    public class LoginResultViewModel
    {
        public long Id { get; set; }
        public string Email { get; set; }
        public Role Role { get; set; }

        public bool Status { get; set; }
        public string ErrorMessage { get; set; }

        public LoginResultViewModel()
        {

        }
    }

}
