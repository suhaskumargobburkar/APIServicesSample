using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;

namespace WebApplication1.Controllers
{
    [System.Web.Http.RoutePrefix("api/auth")]
    public class AuthController : Controller
    {
        // GET: Auth
        public ActionResult Index()
        {
            return View();
        }

        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("login")] // Final route: api/auth/login
        public string Login([FromBody] LoginModel model)
        {
            if (model.Username == "admin" && model.Password == "password")
            {
                var token = JwtManager.GenerateToken(model.Username);
                return token;
            }

            return "Failed";
        }


    }

    public class LoginModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}