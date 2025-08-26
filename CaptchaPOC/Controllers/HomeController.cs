using System.Web.Mvc;
using CaptchaPOC.Models;

namespace CaptchaPOC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Message = "";
            ViewBag.IsValid = false;
            return View(new CaptchaTestModel());
        }

        [CaptchaMvc.Attributes.CaptchaVerify("Texto da imagem incorreto")]
        [HttpPost]
        public ActionResult Index(CaptchaTestModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Message = "Formulário enviado com sucesso! Captcha validado.";
                ViewBag.IsValid = true;
                return View(new CaptchaTestModel());
            }
            else
            {
                ViewBag.Message = "Erro na validação. Verifique os campos.";
                ViewBag.IsValid = false;
            }

            return View(model);
        }
    }
}
