using EmployeCRUD.DAO;
using EmployeCRUD.Helpers;
using EmployeCRUD.DAO;

using Microsoft.AspNetCore.Mvc;
using EmployeCRUD.Models;

namespace EmployeeCrudApp.Controllers
{
    public class AuthController : Controller
    {
        private readonly EmployeeDao _db;
        private readonly JwtTokenHelper _jwt;

        public AuthController(EmployeeDao db, JwtTokenHelper jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool isValid = _db.ValidateUser(model.Username, model.Password);

            if (!isValid)
            {
                ViewBag.Error = "Invalid username or password";
                return View(model);
            }

            // Generate JWT Token
            string token = _jwt.GenerateToken(model.Username);

            // Save in cookie
            Response.Cookies.Append("jwt", token, new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict
            });

            return RedirectToAction("Index", "Employees");
        }
        public IActionResult Logout()
        {
            // Delete JWT Cookie
            Response.Cookies.Delete("jwt");

            // Redirect to Login
            return RedirectToAction("Login", "Auth");
        }

    }
}
