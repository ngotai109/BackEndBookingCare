namespace BackEndBookingCare.DTOs
{
    public class AuthenticatedResponseDto
    {
        public string? Token { set; get; }
        public string? RefreshToken { set; get;}
    }
}
