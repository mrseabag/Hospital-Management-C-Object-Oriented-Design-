// Class representing a general user with common properties
class User
{
    public string FullName { get; set; }  // Changed from Name to FullName for clarity
    public string UserAge { get; set; }  // Changed from Age to UserAge
    public string Mobile { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }

    // Constructor to initialize user details
    public User(string fullName, string userAge, string mobile, string email, string password)
    {
        FullName = fullName;
        UserAge = userAge;
        Mobile = mobile;
        Email = email;
        Password = password;
    }

    // Method to allow users to change their password
    public void ChangePassword(string newPassword)
    {
        Password = newPassword;
    }
}
