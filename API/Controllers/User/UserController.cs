using API.Data;
using API.DTO;
using API.DTO.User;
using API.Models;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace API.Controllers.User
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly ARSDBContext ctx;
        private readonly IEmailSender _emailSender;
        readonly IWebHostEnvironment env;
        public UserController(ARSDBContext ctx, IEmailSender emailSender, IWebHostEnvironment env)
        {
            this.ctx = ctx;
            _emailSender = emailSender;
            this.env = env;
        }


        /* ------------------------------------------- User Login ------------------------------------ */

        // DONE
        [HttpPost]
        [Route("login")]
        public async Task<ActionResult<AccountWithPassengerDTO>?> loginForm([FromBody] AccountDTO dto)
        {
            var existingAccount = await ctx.Accounts.SingleOrDefaultAsync(a => a.Email == dto.Email);
            if (existingAccount != null && existingAccount.Status == true)
            {
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, existingAccount.Password);
                if (isPasswordValid)
                {
                    var passenger = await ctx.Passengers.SingleOrDefaultAsync(p => p.PassengerId == existingAccount.PassengerId);

                    var responseDTO = new AccountWithPassengerDTO
                    {
                        Account = existingAccount,
                        Passenger = passenger
                    };
                    return Ok(responseDTO);
                }
                else
                {
                    return Unauthorized("Invalid password");
                }
            }
            else
            {
                return NotFound(new { message = "Email not registered" });
            }
        }


        // DONE
        [HttpPost]
        [Route("register")]
        public async Task<ActionResult> registerForm([FromBody] RegisterDTO dto)
        {
            if (dto == null || dto.Account == null || dto.Passenger == null)
            {
                return BadRequest("Account and Passenger information must be provided.");
            }

            var isEmailExist = await ctx.Accounts.SingleOrDefaultAsync(a => a.Email == dto.Account.Email);
            if (isEmailExist != null)
            {
                return BadRequest("Email already exists. Please use a different email.");
            }

            // Token Verify
            var verifyToken = Guid.NewGuid().ToString();
            var verifyLink = $"https://ars-api-dnaacdgydmbpa3fc.koreasouth-01.azurewebsites.net/api/user/verify?token={verifyToken}";
            //var verifyExpireDate = DateTime.Now.AddMinutes(1);

            // Varibale
            var account = dto.Account;
            var passenger = dto.Passenger;

            // Hash password
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(account.Password);

            // Tạo đối tượng mới cho Account


            // Tạo đối tượng mới cho Passenger
            var newPassenger = new Passenger
            {
                FirstName = passenger.FirstName,
                LastName = passenger.LastName,
                Address = passenger.Address,
                Phone = passenger.Phone,
                Gender = passenger.Gender,
                Age = passenger.Age,
                CreditCardNumber = passenger.CreditCardNumber,
                SkyMiles = 0
            };
            ctx.Passengers.Add(newPassenger);
            await ctx.SaveChangesAsync();

            var newUser = new Account
            {
                Email = account.Email,
                Password = hashedPassword,
                Verifylink = verifyToken,
                //VerifylinkExpireDate = verifyExpireDate,
                Role = "User",
                Status = false,
                PassengerId = newPassenger.PassengerId
            };

            // Thêm vào database
            ctx.Accounts.Add(newUser);

            // Lưu thay đổi
            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                var subject = "Please Verify Your Email";
                var body = $"<p>Dear {newPassenger.FirstName},</p>" +
           $"<p>Thank you for registering with us! We're excited to have you on board. To complete your registration and start using our services, please verify your email address by clicking the link below:</p>" +
           $"<p><a href='{verifyLink}' style='color: #007BFF; text-decoration: none;'>Verify Email</a></p>" +
           $"<p>By verifying your email, you'll gain full access to your account and all its features, including:</p>" +
           $"<ul>" +
           $"<li>Managing your bookings with ease.</li>" +
           $"<li>Receiving important notifications and updates.</li>" +
           $"<li>Enjoying personalized recommendations and offers.</li>" +
           $"</ul>" +
           $"<p>If you did not create an account with us, please ignore this email or contact our support team at <a href='mailto:support@yourdomain.com'>support@yourdomain.com</a>.</p>" +
           $"<p>For your security, this verification link will expire in 24 hours. Please verify your email before then.</p>" +
           $"<p>We look forward to serving you!</p>" +
           $"<p>Best regards,</p>" +
           $"<p>Airline Reservation</p>" +
           $"<p style='font-size: 12px; color: gray;'>Note: This is an automated message. Please do not reply to this email.</p>";

                try
                {
                    await _emailSender.SendEmailAsync(account.Email, subject, body);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                    return BadRequest($"Registration successful, but failed to send verification email: {ex.Message}");
                }
                return Ok(new
                {
                    message = "Registration successful!",
                    Account = newUser,
                    Passenger = newPassenger
                });
            }
            else
            {
                return BadRequest("Failed to register. Please try again.");
            }
        }


        // DONE
        [HttpGet]
        [Route("verify")]
        public async Task<ActionResult> Verify(string token)
        {
            var existingAccount = await ctx.Accounts.SingleOrDefaultAsync(a => a.Verifylink == token);
            if (existingAccount == null)
            {
                return BadRequest("Invalid or expired verification link.");
            }
            //if (existingAccount.VerifylinkExpireDate.HasValue && existingAccount.VerifylinkExpireDate.Value < DateTime.Now)
            //{
            //    return BadRequest("Verification link has expired.");
            //}

            if (existingAccount.Status == false)
            {
                existingAccount.Status = true;
                existingAccount.Verifylink = "";
                //existingAccount.VerifylinkExpireDate = ""; // Xóa thời gian hết hạn

                await ctx.SaveChangesAsync();
            }
            return Redirect("https://ars-client-drgfdee8htbfbeb4.koreasouth-01.azurewebsites.net/User/Verify");


        }

        /* ---------------------------------- New Password --------------------------------------------- */
        // DONE
        [HttpGet]
        [Route("verify-password")]
        public async Task<ActionResult> VerifyPasword(string token)
        {
            var existingAccount = await ctx.Accounts.SingleOrDefaultAsync(a => a.Verifylink == token);
            if (existingAccount == null)
            {
                return BadRequest("Invalid or expired verification link.");
            }

            return Redirect($"https://ars-client-drgfdee8htbfbeb4.koreasouth-01.azurewebsites.net/User/NewPassword?token={token}");

        }


        // DONE
        [HttpGet]
        [Route("{email}")]
        public async Task<ActionResult<RegisterDTO?>> checkEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("Email is required");
            }
            var emailExists = await ctx.Accounts.SingleOrDefaultAsync(a => a.Email == email);
            if (emailExists != null)
            {
                return Ok(emailExists);
            }
            return NotFound("Email not found");

        }

        // DONE
        [HttpGet]
        [Route("account-id/{email}")]
        public async Task<ActionResult<int?>> getAccountId(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("Email is required");
            }
            Console.WriteLine($"Email received: {email}");

            var emailExists = await ctx.Accounts.SingleOrDefaultAsync(a => a.Email == email);
            if (emailExists != null)
            {
                return Ok(emailExists.Id);
            }
            return NotFound("Email not found");

        }


        // DONE
        [HttpPut]
        [Route("account-newpassword/{id}/{email}")]
        public async Task<ActionResult<AccountDTO?>> checkEmailNewPassword(string email, int id)
        {
            var verifyToken = Guid.NewGuid().ToString();
            var verifyLink = $"https://ars-api-dnaacdgydmbpa3fc.koreasouth-01.azurewebsites.net/api/user/verify-password?token={verifyToken}";

            var emailExists = await ctx.Accounts.SingleOrDefaultAsync(a => a.Id == id);
            if (emailExists != null)
            {

                emailExists.Verifylink = verifyToken;
                ctx.Entry(emailExists).State = EntityState.Modified;
                var result = await ctx.SaveChangesAsync();
                if (result > 0)
                {
                    var subject = "Password Reset Request";
                    var body = $"<p>We received a request to reset your password for your account. If you made this request, please click the link below to set a new password:</p>" +
                               $"<p><a href='{verifyLink}' style='color: #007BFF; text-decoration: none;'>Reset Password</a></p>" +
                               $"<p>If you did not request a password reset, please ignore this email or contact our support team at <a href='mailto:support@yourdomain.com'>support@yourdomain.com</a>.</p>" +
                               $"<p>For your security, this password reset link will expire in 24 hours. Please reset your password before then to ensure the safety of your account.</p>" +
                               $"<p>If you have any questions, feel free to reach out to our support team.</p>" +
                               $"<p>Best regards,</p>" +
                               $"<p>Your Company Support Team</p>" +
                               $"<p style='font-size: 12px; color: gray;'>Note: This is an automated message. Please do not reply to this email.</p>";

                    try
                    {
                        await _emailSender.SendEmailAsync(emailExists.Email, subject, body);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error: {ex.Message}");
                        return BadRequest($"Registration successful, but failed to send verification email: {ex.Message}");
                    }
                }
                return Ok(emailExists);
            }
            return NotFound("Email not found");
        }

        [HttpGet]
        [Route("token-email/{token}")]
        public async Task<ActionResult<int?>> getAccountPassword(string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("Email is required");
            }
            Console.WriteLine($"Token received: {token}");
            var tokenExists = await ctx.Accounts.SingleOrDefaultAsync(a => a.Verifylink == token);
            if (tokenExists != null)
            {
                return Ok(tokenExists.Id);
            }
            return NotFound("Email not found");
        }


        // DONE
        [HttpPut]
        [Route("newpassword/{id}")]
        public async Task<ActionResult<AccountDTO?>> newPassword([FromBody] NewPasswordDTO dto, int id)
        {
            var emailExists = await ctx.Accounts.SingleOrDefaultAsync(a => a.Id == id);
            var hashedNewPassword = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            if (emailExists != null)
            {
                emailExists.Password = hashedNewPassword;
                if (dto.NewPassword == dto.ConfirmPassword)
                {
                    ctx.Entry(emailExists).State = EntityState.Modified;
                    var result = await ctx.SaveChangesAsync();
                    if (result > 0)
                    {
                        emailExists.Verifylink = "";
                        await ctx.SaveChangesAsync();
                        return Ok("Updated Successfully");
                    }
                    return BadRequest();
                }
            }
            return NotFound("Email not found");
        }


        /* ---------------------------------- Information User --------------------------------------------- */
        // DONE
        [HttpGet]
        [Route("")]
        public async Task<ActionResult<List<Account?>>> getAccounts()
        {
            return Ok(await ctx.Accounts.ToListAsync());
        }


        // DONE
        [HttpGet]
        [Route("account-details/{id}")]
        public async Task<ActionResult<PassengerInformationDTO>> getInformation(int id)
        {
            var accountId = await ctx.Accounts.SingleOrDefaultAsync(a => a.Id == id);
            if (accountId == null)
            {
                return NotFound("Account not found");
            }
            else
            {
                var passengerId = await ctx.Passengers.SingleOrDefaultAsync(p => p.PassengerId == accountId.PassengerId);
                var responseDTO = new PassengerInformationDTO
                {
                    FirstName = passengerId.FirstName,
                    LastName = passengerId.LastName,
                    Address = passengerId.Address,
                    Phone = passengerId.Phone,
                    Gender = passengerId.Gender,
                    Age = passengerId.Age,
                    CreditCardNumber = passengerId.CreditCardNumber,
                    Email = accountId.Email,
                    Password = accountId.Password,
                    SkyMiles = passengerId.SkyMiles
                };
                return Ok(responseDTO);
            }
        }


        // DONE
        [HttpPut]
        [Route("information/update/{id}")]
        public async Task<ActionResult> Information([FromBody] InformationDTO dto, int id)
        {
            if (dto == null)
            {
                return BadRequest("Invalid payload");
            }

            var account = await ctx.Accounts
                .Include(a => a.Passenger)
                .SingleOrDefaultAsync(a => a.Id == id);
            if (account == null)
            {
                return NotFound("Account not found");
            }
            var passenger = await ctx.Passengers.SingleOrDefaultAsync(p => p.PassengerId == account.PassengerId);
            if (passenger == null)
            {
                return NotFound("Passenger not found");
            }
            passenger.FirstName = dto.FirstName;
            passenger.LastName = dto.LastName;
            passenger.Address = dto.Address;
            passenger.Phone = dto.Phone;
            passenger.Gender = dto.Gender;
            passenger.Age = dto.Age;
            passenger.CreditCardNumber = dto.CreditCardNumber;

            ctx.Entry(passenger).State = EntityState.Modified;

            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok(new { Account = account, Passenger = passenger });
            }

            return BadRequest("Update failed");
        }

        // DONE
        [HttpPut]
        [Route("security/update/{id}")]
        public async Task<ActionResult> Security([FromBody] SecurityDTO dto, int id)
        {
            if (dto == null)
            {
                return BadRequest("Invalid payload");
            }

            var account = await ctx.Accounts
                .Include(a => a.Passenger)
                .SingleOrDefaultAsync(a => a.Id == id);
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            if (account == null)
            {
                return NotFound("Account not found");
            }
            var passenger = await ctx.Passengers.SingleOrDefaultAsync(p => p.PassengerId == account.PassengerId);

            if (passenger == null)
            {
                return NotFound("Passenger not found");
            }
            account.Password = hashedPassword;
            account.Email = dto.Email;

            ctx.Entry(account).State = EntityState.Modified;

            var result = await ctx.SaveChangesAsync();
            if (result > 0)
            {
                return Ok(new { Account = account, Passenger = passenger });
            }

            return BadRequest("Update failed");
        }


        /* ---------------------------------- Post Checkin --------------------------------------------- */
        [HttpGet]
        [Route("checkin")]
        public async Task<ActionResult<List<Checkin>>?> GetCheckins()
        {

            return (await ctx.Checkins.ToListAsync());
        }

        [HttpPost]
        [Route("checkin/post")]
        public async Task<ActionResult> PostCheckin([FromForm] CheckinDTO dto)
        {
            if (dto == null || dto.Image == null)
            {
                return BadRequest("All fields are required, including an image.");
            }

            // Kết nối tới Azure Blob Storage
            var blobContainerClient = new BlobContainerClient(
                "DefaultEndpointsProtocol=https;AccountName=imagestorage00;AccountKey=UdqOR2oHYT5Y/Ljb7mGbIxHSO2DB13ZJztAxXRdGAQ/sR98Ct5P4eYPZKDxbwHCnim4/K4yh4czq+AStbqD1Jg==;EndpointSuffix=core.windows.net;",
                "storageimage"
            );

            // Tạo blob client cho ảnh
            var uniqueFileName = $"{Guid.NewGuid()}_{dto.Image.FileName}";
            var blobClient = blobContainerClient.GetBlobClient(uniqueFileName);

            // Upload ảnh lên Blob Storage
            using (var stream = dto.Image.OpenReadStream())
            {
                await blobClient.UploadAsync(stream, overwrite: true);
            }

            // Lấy URL của ảnh sau khi upload
            var imageUrl = blobClient.Uri.ToString();

            // Tạo đối tượng Checkin
            var checkin = new Checkin
            {
                Location = dto.Location?.ToUpper(),
                Title = dto.Title,
                Description = dto.Description,
                Image = imageUrl,
                Emotion = dto.Emotion,
                AccountId = dto.AccountId
            };

            ctx.Checkins.Add(checkin);
            var result = await ctx.SaveChangesAsync();

            if (result > 0)
            {
                return Ok(checkin);
            }
            return BadRequest("Failed to save checkin.");
        }
    }
}
