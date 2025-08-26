using System.ComponentModel.DataAnnotations;

namespace CaptchaPOC.Models
{
    public class CaptchaTestModel
    {
        public string Nome { get; set; }
        public string Email { get; set; }

        // Removido ValidateCaptcha - validação será feita via CaptchaVerify no controller
        public string CaptchaCode { get; set; }
    }
}
