using System.ComponentModel.DataAnnotations;

namespace TraversalCoreProject.Models
{
    public class UserRegisterViewModel     // LoginControllerdaki SignUp için oluşturulan model
    {
        [Required(ErrorMessage = "Lütfen adınızı giriniz")]     // Required : verilerin girilmesini zorunlu kılar
        public string Name { get; set; }

        [Required(ErrorMessage = "Lütfen soyadınızı giriniz")]
        public string Surname { get; set; }

        [Required(ErrorMessage = "Lütfen kullanıcı adını giriniz")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Lütfen mail adresini giriniz")]
        [EmailAddress(ErrorMessage = "Lütfen geçerli bir email adresi giriniz")]
        public string Mail { get; set; }

        [Required(ErrorMessage = "Lütfen şifrenizi giriniz")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Lütfen şifrenizi tekrar giriniz")]
        [Compare("Password", ErrorMessage = "Şifreler uyumlu değil")]        // Compare : şifreleri karşılaştırarak aynı olup olmadığını kotrol eder.
        public string ConfirmPassword { get; set; }
    }
}
