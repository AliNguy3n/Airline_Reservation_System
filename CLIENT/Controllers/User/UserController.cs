using CLIENT.DTO.User;
using CLIENT.Models;
using CLIENT.Services.User;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using System.Security.Claims;

namespace CLIENT.Controllers.User
{
    public class UserController : Controller
    {
        readonly IUserService service;
        public UserController(IUserService service)
        {
            this.service = service;
        }


        /* ------------------------------ Login ---------------------------------------- */
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(AccountDTO dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var checkEmail = await service.checkEmail(dto.Email);

            if (checkEmail == null)
            {
                ModelState.AddModelError(string.Empty, "Email not registered");
                return View(dto);
            }
            var response = await service.loginForm(dto);
            if (!ModelState.IsValid)
            {
                return View(response);
            }

            if (response != null)
            {

                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Role, response.Account.Role)
        };

                if (!string.IsNullOrEmpty(response.Passenger?.FirstName))
                {
                    claims.Add(new Claim(ClaimTypes.Name, response.Passenger.FirstName));
                }
                else
                {
                    claims.Add(new Claim(ClaimTypes.Name, "Admin"));
                }

                if (string.Equals(response.Account.Role, "Admin", StringComparison.OrdinalIgnoreCase))
                {
                    var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
                    };

                    await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(claimsIdentity), authProperties);
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    claims.Add(new Claim("PassengerId", response.Passenger.PassengerId.ToString()));
                    claims.Add(new Claim("AccountId", response.Account.Id.ToString()));
                    Console.WriteLine($"Email Claim: {response.Account.Email}");
                    claims.Add(new Claim(ClaimTypes.Email, response.Account.Email));

                    var claimsIdentity = new ClaimsIdentity(claims, "MyCookieAuth");
                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddDays(14)
                    };

                    await HttpContext.SignInAsync("MyCookieAuth", new ClaimsPrincipal(claimsIdentity), authProperties);

                    return RedirectToAction("Index", "AirlineHome");
                }
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email or password is incorrect");
                return View(response);
            }
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(AccountDTO account, PassengerDTO passenger)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            var emailExists = await service.checkEmail(account.Email);
            if (emailExists != null)
            {
                ModelState.AddModelError("Account.Email", "Email already exists");
                return View();
            }
            var response = await service.regiserForm(account, passenger);
            if (response != null)
            {
                return RedirectToAction("VerifyEmail");
            }
            else
            {
                return View();
            }
        }

        public IActionResult VerifyEmail()
        {
            return View();
        }

        public IActionResult Verify()
        {
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("MyCookieAuth");
            return RedirectToAction("Login", "User");
        }

        /* ------------------------------ Profile ---------------------------------------- */

        public async Task<IActionResult> Profile()
        {
            var accountIdClaim = User.Claims.FirstOrDefault(a => a.Type == "AccountId");
            if (accountIdClaim == null)
            {
                return Unauthorized();
            }
            /* ------------------ Passenger -------------------------------- */
            int accountId = int.Parse(accountIdClaim.Value);
            TempData["AccountId"] = accountId;

            var response = await service.getInformation(accountId);
            if (response != null)
            {
                return View("Profile", response);
            }
            else
            {
                return NotFound("No passenger information found for the given accountId.");
            }

        }

        public async Task<IActionResult> Information()
        {
            if (TempData["AccountId"] != null)
            {
                int id = (int)TempData["AccountId"];
                TempData.Keep("AccountId");
                var response = await service.getInformation(id);
                if (response != null)
                {

                    return View(response);
                }
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Information(PassengerInformationDTO dto, int id)
        {
            if (TempData["AccountId"] != null)
            {
                id = (int)TempData["AccountId"];
                TempData.Keep("AccountId");
                var response = await service.putInformation(dto, id);
                if (response != null)
                {
                    return RedirectToAction("Logout", "User");
                }
            }
            return View();
        }

        public async Task<IActionResult> Security()
        {
            if (TempData["AccountId"] != null)
            {
                int id = (int)TempData["AccountId"];
                TempData.Keep("AccountId");
                var response = await service.getInformation(id);
                if (response != null)
                {
                    return View(response);
                }
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Security(PassengerInformationDTO dto, int id)
        {
            if (TempData["AccountId"] != null)
            {
                id = (int)TempData["AccountId"];
                TempData.Keep("AccountId");
                Console.WriteLine($"Temp Data: {id}");
                var response = await service.putSecurity(dto, id);
                if (response != null)
                {
                    return RedirectToAction("Logout", "User");
                }
            }
            return View();
        }




        /* ------------------------------ New Password ----------------------------------------*/
        public IActionResult CheckEmail()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CheckEmail(string email, int id)
        {
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("Email", "Email is required");
                return View();
            }

            var checkEmail = await service.checkEmail(email);

            if (checkEmail != null)
            {
                var getAccountId = await service.getAccountId(email);
                id = (int)getAccountId;
                var sendLinkResetPassword = await service.checkEmailNewPassword(email, id);

                if (sendLinkResetPassword != null)
                {
                    return RedirectToAction("ChangePassword", "User");
                }
            }

            return NotFound("Email does not exist");
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        public IActionResult NewPassword()
        {
            string token = Request.Query["token"];
            TempData["Token"] = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> NewPassword(NewPasswordDTO dto, string token)
        {

            if (dto.NewPassword != dto.ConfirmPassword)
            {
                ModelState.AddModelError(string.Empty, "New password and confirm password do not match.");
                return View();
            }

            token = TempData["Token"]?.ToString();
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("Token is missing.");
            }
            var accountId = await service.getAccountPassword(token);
            var response = await service.newPassword(dto, accountId.Value);
            Console.WriteLine($"DTO: {dto}");
            Console.WriteLine($"Account ID: {accountId}");

            if (response != null)
            {
                return RedirectToAction("Login", "User");
            }
            return NotFound();
        }
        /* ------------------------------ Checkin ---------------------------------------- */
        public async Task<IActionResult> GetCheckin()
        {
            var response = await service.getCheckins();
            if(response == null)
            {
                return NotFound();
            }
            return View(response);
        }

        [Authorize(Roles = "User")]
        public IActionResult PostCheckin()
        {
            var accountIdClaim = User.FindFirst("AccountId");
            if (accountIdClaim != null)
            {
                int id = int.Parse(accountIdClaim.Value);
                var checkinDTO = new PostCheckinDTO
                {
                    AccountId = id
                };
                ViewBag.AccountId = id;
                return View(checkinDTO);
            }
            return NotFound();
        }
        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> PostCheckin(PostCheckinDTO dto)
        {
            var response = await service.postCheckin(dto);
            if(response == null)
            {
                return BadRequest("All field is not blank");
            }
            return RedirectToAction("Checkin","AirlineHome");
        }

    }
}
