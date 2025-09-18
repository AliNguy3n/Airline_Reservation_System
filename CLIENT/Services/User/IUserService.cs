using CLIENT.DTO.User;
using CLIENT.Models;
using Microsoft.AspNetCore.Mvc;

namespace CLIENT.Services.User
{
    public interface IUserService
    {

        /* ------------------------------------------- Get Accounts --------------------------------------- */
        Task<List<AccountModel>?> getAccounts();
        /* ------------------------------------------- User Login --------------------------------------- */
        Task<AccountWithPassengerDTO?> loginForm(AccountDTO dto);
        Task<RegisterDTO?> regiserForm(AccountDTO account, PassengerDTO passenger);
        Task<List<RegisterDTO?>?> checkEmail(string email);

        /* ------------------------------------- Information User ----------------------------------------- */
        Task<PassengerInformationDTO?> getInformation(int id);
        Task<PassengerInformationDTO?> putInformation(PassengerInformationDTO dto, int id);
        Task<PassengerInformationDTO?> putSecurity(PassengerInformationDTO dto, int id);

        /* ------------------------------------------- New Password --------------------------------------- */
        Task<int?> getAccountId(string email);
        Task<AccountDTO?> checkEmailNewPassword(string email, int id);

        Task<int?> getAccountPassword(string token);
        Task<bool?> newPassword(NewPasswordDTO dto, int id);

        /* ------------------------------------- Passenger Checkin ----------------------------------------- */
        Task<List<CheckinModel>?> getCheckins();
        Task<bool?> postCheckin(PostCheckinDTO dto);
    }
}
