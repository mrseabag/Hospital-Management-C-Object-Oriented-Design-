// FloorManager class that inherits from User and adds floor manager-specific details
class FloorManager : User
{
    internal static object roomNumber;  // Placeholder for future implementation (if needed)

    public string ManagerId { get; set; }  // Changed from StaffId to ManagerId
    public string FloorNumber { get; set; }  // Floor assigned to the manager

    // Constructor to initialize floor manager details
    public FloorManager(string fullName, string userAge, string mobile, string email, string password, string managerId, string floorNumber)
        : base(fullName, userAge, mobile, email, password)
    {
        ManagerId = managerId;
        FloorNumber = floorNumber;
    }
}
