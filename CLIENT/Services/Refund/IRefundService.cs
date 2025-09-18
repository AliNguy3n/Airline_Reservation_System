using CLIENT.Models;

namespace CLIENT.Services.Refund
{
    public interface IRefundService
    {
        Task<TransactionModel?> GetTransaction(int ticketid);
        Task<bool?> Refund(int ticketid, string paymentstatus, float total, string email, decimal refundAmount);
    }
}
