// Surgeon class that inherits from User and adds specific properties
class Surgeon : User
{
    public string SurgeonId { get; set; }  // Changed from StaffId to SurgeonId
    public string Specialty { get; set; }

    // Constructor to initialize surgeon-specific details
    public Surgeon(string fullName, string userAge, string mobile, string email, string password, string surgeonId, string specialty)
        : base(fullName, userAge, mobile, email, password)
    {
        SurgeonId = surgeonId;
        Specialty = specialty;
    }
}
