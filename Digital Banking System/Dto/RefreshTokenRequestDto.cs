namespace Digital_Banking_System.Dto
{
    public class RefreshTokenRequestDto
    {
        public int UsersId { get; set; }
        public required string RefreshToken { get; set; }
    }
}
