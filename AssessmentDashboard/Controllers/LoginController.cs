using Microsoft.AspNetCore.Mvc;
using AssessmentDashboard.Models;
//using TestTaskWebApp.Services;

namespace AssessmentDashboard.Controllers
{
    public class LoginController : Controller
    {
       // private readonly UserApiController _userApi;
        public LoginController(/*UserApiController userApi*/)
        {
           // _userApi = userApi;
        }
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]

        public async Task<IActionResult> Login(LoginModel model, string returnUrl = null)
        {
          
            try
            {
                //string users = await _userApi.Login(model);

                //TempData["AccessToken"] = users;
                //TempData["UserName"] = model.UserEmail;


                //TempData["AccessToken"] = model.SchoolName;
                HttpContext.Session.SetString("UserName", model.SchoolName);
                TempData["UserName"] = "Password";

                if (model.Password == "12345##")
                {
                    TempData["Sucess"] = "Admin Login Sucessfully";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    TempData["error"] = "Invalid username or password";
                    return View();
                }
            }
            catch (Exception ex)
            {
                TempData["error"] = "Invalid username or password";
                return View();
                
            }
               
           

        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
