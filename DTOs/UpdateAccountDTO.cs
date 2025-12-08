namespace Bank_Api.DTOs
{
    public class UpdateAccountDto
    {
        public string OldUsername { get; set; }
        public string NewUsername { get; set; }
        public string NewPassword { get; set; }
    }
}
