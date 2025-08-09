using System.ComponentModel.DataAnnotations;

namespace WJP.Common.ViewModels
{
    public class SaveMessageViewModel
    {
        [Required(ErrorMessage = "Proszę podać Imię")]
        [MaxLength(50, ErrorMessage = "Pole Imię nie może być dłuższe niż 50 znaków")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Proszę podać Email")]
        [MaxLength(100, ErrorMessage = "Pole Email nie może być dłuższe niż 100 znaków")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Proszę podać treść wiadomości")]
        [MaxLength(4000, ErrorMessage = "Pole Wiadomość nie może być dłuższe niż 4000 znaków")]
        public string Content { get; set; }

        public string CreateDate { get; set; }
    }
}
