using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WJP.Common.ViewModels
{
    public class SaveSubscriberViewModel
    {
        [Required(ErrorMessage = "Proszę podać Email")]
        [MaxLength(100, ErrorMessage = "Pole Email nie może być dłuższe niż 100 znaków")]
        public string Email { get; set; }

        public string CreateDate { get; set; }
    }
}
