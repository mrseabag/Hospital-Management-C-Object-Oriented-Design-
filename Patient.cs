// Patient class that inherits from User and adds patient-specific details
class Patient : User
{
    public bool IsCheckedIn { get; set; } = false;  // Track patient check-in status
    public string RoomNumber { get; set; }  // Room assigned to patient
    public string FloorNumber { get; set; }  // Floor where the patient's room is located

    public Surgeon SurgeonAssigned { get; set; }  // Surgeon assigned to the patient
    public string SurgeryDateTime { get; set; }  // Scheduled surgery date and time
    public bool SurgeryPerformed { get; set; } = false;  // Status of surgery

    // Constructor to initialize patient details
    public Patient(string fullName, string userAge, string mobile, string email, string password)
        : base(fullName, userAge, mobile, email, password) { }

    // Method to check in a patient
    public void CheckIn()
    {
        IsCheckedIn = true;
    }

    // Method to check out a patient and reset surgery details
    public void CheckOut()
    {
        IsCheckedIn = false;
        SurgeonAssigned = null;
        SurgeryDateTime = null;
    }
}
