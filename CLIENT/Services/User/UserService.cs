using CLIENT.DTO.User;
using CLIENT.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using System.Net.Http.Headers;


namespace CLIENT.Services.User
{
    public class UserService : IUserService
    {
        private readonly string BASE_URL;
        readonly HttpClient client;

        public UserService(HttpClient client, IConfiguration config)
        {
            this.client = client;
            BASE_URL = config.GetValue<string>("ApiBaseUrls:UserService");
        }


        /* ------------------------------------------- Get Accounts --------------------------------------- */

        public async Task<List<AccountModel>?> getAccounts()
        {
            var url = $"{BASE_URL}";
            var accountJson = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<List<AccountModel>?>(accountJson);
        }

        /* ------------------------------------------- User Login --------------------------------------- */

        public async Task<AccountWithPassengerDTO?> loginForm(AccountDTO dto)
        {
            var url = $"{BASE_URL}/login";
            var payload = new
            {
                email = dto.Email,
                password = dto.Password
            }; // Khi nào dữ liệu quá nhiều mà chỉ muốn lấy một số trường thì dùng 

            var jsonPayload = JsonConvert.SerializeObject(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AccountWithPassengerDTO?>(responseJson);
            }
            return null;
        }

        public async Task<RegisterDTO?> regiserForm(AccountDTO account, PassengerDTO passenger)
        {
            var url = $"{BASE_URL}/register";
            var payload = new
            {
                account,
                passenger
            };
            var jsonPayload = JsonConvert.SerializeObject(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine(responseJson);
                return JsonConvert.DeserializeObject<RegisterDTO?>(responseJson);
            }
            return null;
        }

        public async Task<List<RegisterDTO?>?> checkEmail(string email)
        {
            var url = string.IsNullOrEmpty(email) ? $"{BASE_URL}" : $"{BASE_URL}/{email}";
            var response = await client.GetAsync(url);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            response.EnsureSuccessStatusCode();

            var emailJson = await response.Content.ReadAsStringAsync();
            return emailJson.StartsWith("[")
                ? JsonConvert.DeserializeObject<List<RegisterDTO?>?>(emailJson)
                : new List<RegisterDTO?> { JsonConvert.DeserializeObject<RegisterDTO?>(emailJson) };

        }


        /* ------------------------------------------- New Password --------------------------------------- */

        public async Task<int?> getAccountId(string email)
        {
            var url = $"{BASE_URL}/account-id/{email}";
            var accountId = await client.GetStringAsync(url);
            return JsonConvert.DeserializeObject<int?>(accountId);

        }
        public async Task<AccountDTO?> checkEmailNewPassword(string email, int id)
        {
            var url = $"{BASE_URL}/account-newpassword/{id}/{email}";
            var content = new StringContent(email, Encoding.UTF8, "text/plain");
            Console.WriteLine($"Calling API: {url} with payload: {email}");
            var response = await client.PutAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<AccountDTO?>(responseJson);
            }
            return null;
        }

        public async Task<int?> getAccountPassword(string token)
        {
            var url = $"{BASE_URL}/token-email/{token}";
            var accountId = await client.GetStringAsync(url);
            Console.WriteLine(accountId);
            return JsonConvert.DeserializeObject<int?>(accountId);
        }
        public async Task<bool?> newPassword(NewPasswordDTO dto, int id)
        {
            var url = $"{BASE_URL}/newpassword/{id}";
            var passwordJson = JsonConvert.SerializeObject(dto);
            var content = new StringContent(passwordJson, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            return response.IsSuccessStatusCode;
        }



        /* ------------------------------------- Information User ----------------------------------------- */
        public async Task<PassengerInformationDTO?> getInformation(int id)
        {
            var url = $"{BASE_URL}/account-details/{id}";
            var passengerJson = await client.GetStringAsync(url);
            Console.WriteLine(passengerJson);
            return JsonConvert.DeserializeObject<PassengerInformationDTO?>(passengerJson);
        }


        public async Task<PassengerInformationDTO?> putInformation(PassengerInformationDTO dto, int id)
        {
            var url = $"{BASE_URL}/information/update/{id}";


            var passengerJson = JsonConvert.SerializeObject(dto);
            Console.WriteLine($"Call API: {url} with payload: {passengerJson}");

            var content = new StringContent(passengerJson, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Data Information: {responseJson}");
                return JsonConvert.DeserializeObject<PassengerInformationDTO?>(responseJson);

            }
            return null;
        }


        public async Task<PassengerInformationDTO?> putSecurity(PassengerInformationDTO dto, int id)
        {
            var url = $"{BASE_URL}/security/update/{id}";


            var passengerJson = JsonConvert.SerializeObject(dto);
            Console.WriteLine($"Call API: {url} with payload: {passengerJson}");

            var content = new StringContent(passengerJson, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(url, content);
            if (response.IsSuccessStatusCode)
            {
                var responseJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Data Information: {responseJson}");
                return JsonConvert.DeserializeObject<PassengerInformationDTO?>(responseJson);

            }
            return null;
        }

        /* ------------------------------------- Passenger Checkin ----------------------------------------- */

        public async Task<List<CheckinModel>?> getCheckins()
        {
            var url = $"{BASE_URL}/checkin";
            var checkinJson = await client.GetStringAsync(url);
            Console.WriteLine($"Call API: {url} with payload: {checkinJson}");
            return JsonConvert.DeserializeObject<List<CheckinModel>?>(checkinJson);
        }

        public async Task<bool?> postCheckin(PostCheckinDTO dto)
        {
            var url = $"{BASE_URL}/checkin/post";
            using(var content = new MultipartFormDataContent())
            {
                content.Add(new StringContent(dto.Location), "Location");
                content.Add(new StringContent(dto.Title), "Title");
                content.Add(new StringContent(dto.Description), "Description");
                if (dto.Image != null)
                {
                    var fileContent = new StreamContent(dto.Image.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(dto.Image.ContentType);
                    content.Add(fileContent, "Image", dto.Image.FileName);
                }
                content.Add(new StringContent(dto.Emotion), "Emotion");
                content.Add(new StringContent(dto.AccountId.ToString()), "AccountId");
                Console.WriteLine($"Call API: {url} with payload: {content}");
                var response = await client.PostAsync(url, content);
                return response.IsSuccessStatusCode;
            }
        }
    }
}
