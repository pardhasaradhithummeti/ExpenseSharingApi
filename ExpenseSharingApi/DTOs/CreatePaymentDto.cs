namespace ExpenseSharingApi.Models.Dtos
{
    public class CreatePaymentDto
    {
        public decimal Amount { get; set; }
        public int FromUserId { get; set; }
        public int ToUserId { get; set; }
        public int GroupId { get; set; }
    }
}
