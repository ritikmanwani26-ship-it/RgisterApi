public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public string Password { get; set; } = "";
    public string Role { get; set; } = "User";

    public DateTime DateOfJoining { get; set; } = DateTime.Now;

    public bool IsEmailVerified { get; set; } = false;
    public string EmailOtp { get; set; } = "";

    public bool IsPhoneVerified { get; set; } = false;
    public string PhoneOtp { get; set; } = "";
}