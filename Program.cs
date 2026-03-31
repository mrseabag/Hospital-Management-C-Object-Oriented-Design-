using System.Collections.Generic;
using System;
using System.Linq;

class Program
{
    static List<Patient> patients = new List<Patient>();
    static List<FloorManager> floorManagers = new List<FloorManager>();
    static List<Surgeon> surgeons = new List<Surgeon>();

    static void Main(string[] args)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("Welcome to Gardens Point Hospital");
        Console.WriteLine("=================================\n");
        ShowMainMenu();
    }

    static void ShowMainMenu()
    {
        Console.WriteLine("Please choose from the menu below:");
        Console.WriteLine("1. Login as a registered user");
        Console.WriteLine("2. Register as a new user");
        Console.WriteLine("3. Exit");
        Console.Write("Please enter a choice between 1 and 3: \n");
        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                ShowLoginMenu();
                break;
            case "2":
                ShowRegisterMenu();
                break;
            case "3":
                Console.WriteLine("\nGoodbye. Please stay safe.");
                Environment.Exit(0);
                break;
            default:
                Console.WriteLine("#####\n#Error - Invalid Menu Option, please try again.\n#####");
                ShowMainMenu();
                break;
        }
    }

    static void ShowRegisterMenu()
    {
        Console.WriteLine("\nRegister as which type of user:");
        Console.WriteLine("1. Patient");
        Console.WriteLine("2. Staff");
        Console.WriteLine("3. Return to the first menu");
        Console.Write("Please enter a choice between 1 and 3: \n");
        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                Console.WriteLine("Registering as a patient.");
                RegisterPatient();
                break;
            case "2":
                ShowStaffRegisterMenu();
                break;
            case "3":
                ShowMainMenu();
                return;
            default:
                Console.WriteLine("#####\n#Error - Invalid Menu Option, please try again.\n#####");
                ShowMainMenu();
                break;
        }
    }

    static void RegisterPatient()
    {
        string name;
        while (true)
        {
            Console.Write("Please enter in your name: \n");
            name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name) &&
                System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
                break;
            Console.WriteLine("#####\n#Error - Supplied name is invalid, please try again.\n#####");
            RegisterPatient();
        }

        string age;
        while (true)
        {
            Console.Write("Please enter in your age: \n");
            age = Console.ReadLine();
            if (int.TryParse(age, out int ageValue))
            {
                if (ageValue >= 0 && ageValue <= 100)
                    break;
                else
                    Console.WriteLine("#####\n#Error - Supplied age is invalid, please try again.\n#####");
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is not an integer, please try again.\n#####");
            }
        }

        string mobile;
        while (true)
        {
            Console.Write("Please enter in your mobile number: \n");
            mobile = Console.ReadLine();
            if (System.Text.RegularExpressions.Regex.IsMatch(mobile, @"^0\d{9}$"))
                break;
            Console.WriteLine("#####\n#Error - Supplied mobile number is invalid, please try again.\n#####");
        }

        string email;
        while (true)
        {
            Console.Write("Please enter in your email: \n");
            email = Console.ReadLine();
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Console.WriteLine("#####\n#Error - Supplied email is invalid, please try again.\n#####");
            }

            else if (patients.Any(p => p.Email == email))
            {
                Console.WriteLine("#####\n#Error - Email is already registered, please try again.\n#####");
            }
            else
            {
                break;
            }
        }


        string password;
        while (true)
        {
            Console.Write("Please enter in your password: \n");
            password = Console.ReadLine();
            if (password.Length >= 8 &&
                System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]") &&
                System.Text.RegularExpressions.Regex.IsMatch(password, @"[a-z]") &&
                System.Text.RegularExpressions.Regex.IsMatch(password, @"[0-9]"))
                break;
            Console.WriteLine("#####\n#Error - Supplied password is invalid, please try again.\n#####");
        }

        patients.Add(new Patient(name, age, mobile, email, password));
        Console.WriteLine($"{name} is registered as a patient.\n");
        ShowMainMenu();
    }




    static void ShowStaffRegisterMenu()
    {
        Console.WriteLine("\nRegister as which type of staff:");
        Console.WriteLine("1. Floor manager");
        Console.WriteLine("2. Surgeon");
        Console.WriteLine("3. Return to the first menu");
        Console.Write("Please enter a choice between 1 and 3: \n");
        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                RegisterFloorManager();
                break;
            case "2":
                RegisterSurgeon();
                break;
            case "3":
                ShowMainMenu();
                return;
            default:
                Console.WriteLine("Invalid input. Please enter a choice between 1 and 3.\n");
                ShowStaffRegisterMenu();
                break;
        }
    }

    static void RegisterFloorManager()
    {
        var occupiedFloors = floorManagers.Select(m => m.FloorNumber).Distinct().ToList();
        if (occupiedFloors.Count >= 6)
        {
            Console.WriteLine("#####\n#Error - All floors are assigned.\n#####");
            ShowMainMenu();
            return;
        }

        Console.WriteLine("Registering as a floor manager.");

        string name;
        while (true)
        {
            Console.Write("Please enter in your name: \n");
            name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name) &&
                System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
                break;
            Console.WriteLine("#####\n#Error - Supplied name is invalid, please try again.\n#####");
        }

        string age;
        while (true)
        {
            Console.Write("Please enter in your age: \n");
            age = Console.ReadLine();

            if (int.TryParse(age, out int ageValue))
            {
                if (ageValue >= 21 && ageValue <= 70)
                    break;
                else
                    Console.WriteLine("#####\n#Error - Supplied age is invalid, please try again.\n#####");
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is not a valid integer, please try again.\n#####");
            }
        }

        string mobile;
        while (true)
        {
            Console.Write("Please enter in your mobile number: \n");
            mobile = Console.ReadLine();
            if (System.Text.RegularExpressions.Regex.IsMatch(mobile, @"^0\d{9}$"))
                break;
            Console.WriteLine("#####\n#Error - Supplied mobile number is invalid, please try again.\n#####");
        }

        string email;
        while (true)
        {
            Console.Write("Please enter in your email: \n");
            email = Console.ReadLine();
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Console.WriteLine("#####\n#Error - Supplied email is invalid, please try again.\n#####");
            }
            else if (patients.Any(p => p.Email == email) || floorManagers.Any(m => m.Email == email))
            {
                Console.WriteLine("#####\n#Error - Email is already registered, please try again.\n#####");
            }
            else
            {
                break;
            }
        }

        Console.Write("Please enter in your password: \n");
        string password = Console.ReadLine();

        string staffId;
        while (true)
        {
            Console.Write("Please enter in your staff ID: \n");
            staffId = Console.ReadLine();
            if (int.TryParse(staffId, out int IDValue) && IDValue >= 100 && IDValue <= 999)
            {
                if (surgeons.Any(s => s.SurgeonId == staffId) || floorManagers.Any(m => m.ManagerId == staffId))
                {
                    Console.WriteLine("#####\n#Error - Staff ID is already registered, please try again.\n#####");
                }
                else
                {
                    break;
                }
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied staff identification number is invalid, please try again.\n#####");
            }
        }

        string floorNumber;
        while (true)
        {
            Console.Write("Please enter in your floor number: \n");
            floorNumber = Console.ReadLine();

            if (int.TryParse(floorNumber, out int floorValue) && floorValue >= 1 && floorValue <= 6)
            {
                if (floorManagers.Any(m => m.FloorNumber == floorNumber))
                {
                    Console.WriteLine("#####\n#Error - Floor has been assigned to another floor manager, please try again.\n#####");
                }
                else
                {
                    break;
                }
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied floor is invalid, please try again.\n#####");
            }
        }

        floorManagers.Add(new FloorManager(name, age, mobile, email, password, staffId, floorNumber));
        Console.WriteLine($"{name} is registered as a floor manager.\n");
        ShowMainMenu();
    }


    static void RegisterSurgeon()
    {
        Console.WriteLine("Registering as a surgeon.\n");

        string name;
        while (true)
        {
            Console.Write("Please enter in your name: \n");
            name = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(name) &&
                System.Text.RegularExpressions.Regex.IsMatch(name, @"^[a-zA-Z\s]+$"))
                break;
            Console.WriteLine("#####\n#Error - Supplied name is invalid, please try again.\n#####");
        }

        string age;
        while (true)
        {
            Console.Write("Please enter in your age: \n");
            age = Console.ReadLine();

            if (int.TryParse(age, out int ageValue))
            {
                if (ageValue >= 30 && ageValue <= 75)
                    break;
                else
                    Console.WriteLine("#####\n#Error - Supplied age is invalid, please try again.\n#####");
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is not a valid integer, please try again.\n#####");
            }
        }

        string mobile;
        while (true)
        {
            Console.Write("Please enter in your mobile number: \n");
            mobile = Console.ReadLine();
            if (System.Text.RegularExpressions.Regex.IsMatch(mobile, @"^0\d{9}$"))
                break;
            Console.WriteLine("#####\n#Error - Supplied mobile number is invalid, please try again.\n#####");
        }

        string email;
        while (true)
        {
            Console.Write("Please enter in your email: \n");
            email = Console.ReadLine();
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Console.WriteLine("#####\n#Error - Supplied email is invalid, please try again.\n#####");
            }
            else if (patients.Any(p => p.Email == email) || surgeons.Any(s => s.Email == email))
            {
                Console.WriteLine("#####\n#Error - Email is already registered, please try again.\n#####");
            }
            else
            {
                break;
            }
        }

        string password;
        while (true)
        {
            Console.Write("Please enter in your password: \n");
            password = Console.ReadLine();
            if (password.Length >= 8 &&
                System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]") &&
                System.Text.RegularExpressions.Regex.IsMatch(password, @"[a-z]") &&
                System.Text.RegularExpressions.Regex.IsMatch(password, @"[0-9]"))
                break;
            Console.WriteLine("#####\n#Error - Supplied password is invalid, please try again.\n#####");
        }

        string staffId;
        while (true)
        {
            Console.Write("Please enter in your staff ID: \n");
            staffId = Console.ReadLine();
            if (int.TryParse(staffId, out int IDValue) && IDValue >= 100 && IDValue <= 999)
            {
                if (surgeons.Any(s => s.SurgeonId == staffId) || floorManagers.Any(m => m.ManagerId == staffId))
                {
                    Console.WriteLine("#####\n#Error - Staff ID is already registered, please try again.\n#####");
                }
                else
                {
                    break;
                }
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied staff identification number is invalid, please try again.\n#####");
            }
        }

        string specialtyChoice;
        string specialty;

        while (true)
        {
            Console.Write("Please choose your speciality:\n");
            Console.WriteLine("1. General Surgeon\n2. Orthopaedic Surgeon\n3. Cardiothoracic Surgeon\n4. Neurosurgeon");
            Console.Write("Please enter a choice between 1 and 4: \n");
            specialtyChoice = Console.ReadLine();

            if (specialtyChoice == "1" || specialtyChoice == "2" || specialtyChoice == "3" || specialtyChoice == "4")
            {
                specialty = specialtyChoice switch
                {
                    "1" => "General Surgeon",
                    "2" => "Orthopaedic Surgeon",
                    "3" => "Cardiothoracic Surgeon",
                    "4" => "Neurosurgeon",
                };
                break;
            }
            else
            {
                Console.WriteLine("#####\n#Error - Non-valid speciality type, please try again.\n#####");
            }
        }

        surgeons.Add(new Surgeon(name, age, mobile, email, password, staffId, specialty));
        Console.WriteLine($"{name} is registered as a surgeon.\n");
        ShowMainMenu();
    }



    static void ShowLoginMenu()
    {
        if (patients.Count == 0 && floorManagers.Count == 0 && surgeons.Count == 0)
        {
            Console.WriteLine("Login Menu.");
            Console.WriteLine("#####\n#Error - There are no people registered.\n#####");
            ShowMainMenu();
            return;
        }

        Console.WriteLine("Login Menu.");
        Console.Write("Please enter in your email: \n");
        string email = Console.ReadLine();

        bool emailFound = false;

        foreach (var patient in patients)
        {
            if (patient.Email == email)
            {
                emailFound = true;
                Console.Write("Please enter in your password: \n");
                string password = Console.ReadLine();

                if (patient.Password == password)
                {
                    Console.WriteLine($"Hello {patient.FullName} welcome back.\n");
                    ShowPatientMenu(patient);
                    return;
                }
                else
                {
                    Console.WriteLine("#####\n#Error - Wrong Password.\n#####");
                    ShowMainMenu();
                    return;
                }
            }
        }

        foreach (var manager in floorManagers)
        {
            if (manager.Email == email)
            {
                emailFound = true;
                Console.Write("Please enter in your password: \n");
                string password = Console.ReadLine();

                if (manager.Password == password)
                {
                    Console.WriteLine($"Hello {manager.FullName} welcome back.\n");
                    ShowFloorManagerMenu(manager);
                    return;
                }
                else
                {
                    Console.WriteLine("#####\n#Error - Incorrect password.\n#####");
                    ShowMainMenu();
                    return;
                }
            }
        }

        foreach (var surgeon in surgeons)
        {
            if (surgeon.Email == email)
            {
                emailFound = true;
                Console.Write("Please enter in your password: \n");
                string password = Console.ReadLine();

                if (surgeon.Password == password)
                {
                    Console.WriteLine($"Hello {surgeon.FullName} welcome back.\n");
                    ShowSurgeonMenu(surgeon);
                    return;
                }
                else
                {
                    Console.WriteLine("#####\n#Error - Incorrect password.\n#####");
                    ShowMainMenu();
                    return;
                }
            }
        }

        if (!emailFound)
        {
            Console.WriteLine("#####\n#Error - Email is not registered.\n#####");
            ShowMainMenu();
        }
    }


    static void SeeSurgeon(Patient patient)
    {
        if (patient.SurgeonAssigned != null)
        {
            Console.WriteLine($"Your surgeon is {patient.SurgeonAssigned.FullName}.");
        }
        else
        {
            Console.WriteLine("You do not have an assigned surgeon.");
        }
    }

    static void ShowPatientMenu(Patient patient)
    {
        Console.WriteLine("Patient Menu.");
        Console.WriteLine("Please choose from the menu below:");
        Console.WriteLine("1. Display my details");
        Console.WriteLine("2. Change password");
        if (!patient.IsCheckedIn)
        {
            Console.WriteLine("3. Check in");
        }
        else
        {
            Console.WriteLine("3. Check out");
        }
        Console.WriteLine("4. See room");
        Console.WriteLine("5. See surgeon");
        Console.WriteLine("6. See surgery date and time");
        Console.WriteLine("7. Log out");
        Console.Write("Please enter a choice between 1 and 7: \n");
        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                Console.WriteLine($"Your details.\n Name: {patient.FullName}\n Age: {patient.UserAge}\n Mobile phone: {patient.Mobile}\n Email: {patient.Email}");
                ShowPatientMenu(patient);
                break;
            case "2":
                Console.Write("Enter new password: \n");
                string newPassword = Console.ReadLine();
                patient.ChangePassword(newPassword);
                Console.WriteLine("Password has been changed.");
                ShowPatientMenu(patient);
                break;
            case "3":
                if (!patient.IsCheckedIn)
                {
                    if (!patient.SurgeryPerformed)
                    {
                        patient.CheckIn();
                        Console.WriteLine($"Patient {patient.FullName} has been checked in.");
                    }
                    else
                    {
                        Console.WriteLine("You are unable to checkin at this time.");
                    }
                }
                else
                {
                    if (patient.SurgeryPerformed)
                    {
                        patient.CheckOut();
                        Console.WriteLine($"Patient {patient.FullName} has been checked out.");
                    }
                    else
                    {
                        Console.WriteLine("You are unable to checkout at this time.");
                    }
                }
                ShowPatientMenu(patient);
                break;
            case "4":
                if (!string.IsNullOrEmpty(patient.RoomNumber))
                {
                    Console.WriteLine($"Your room is number {patient.RoomNumber} on floor {patient.FloorNumber}.");
                }
                else
                {
                    Console.WriteLine("You do not have an assigned room.");
                }
                ShowPatientMenu(patient);
                break;
            case "5":
                SeeSurgeon(patient);
                ShowPatientMenu(patient);
                break;
            case "6":
                if (!string.IsNullOrEmpty(patient.SurgeryDateTime))
                {
                    Console.WriteLine($"Your surgery time is {patient.SurgeryDateTime}.");
                }
                else
                {
                    Console.WriteLine("You do not have assigned surgery.");
                }
                ShowPatientMenu(patient);
                break;
            case "7":
                Console.WriteLine($"Patient {patient.FullName} has logged out.\n");
                ShowMainMenu();
                break;
            default:
                Console.WriteLine("Invalid input. Please enter a choice between 1 and 7.\n");
                ShowPatientMenu(patient);
                break;
        }
    }


    static void AssignSurgery(FloorManager manager)
    {
        if (patients.Count == 0)
        {
            Console.WriteLine("There are no registered patients.");
            ShowFloorManagerMenu(manager);
            return;
        }

        List<Patient> checkedInPatients = patients.Where(p => p.IsCheckedIn).ToList();

        if (checkedInPatients.Count == 0)
        {
            Console.WriteLine("There are no patients ready for surgery.");
            ShowFloorManagerMenu(manager);
            return;
        }

        List<Patient> patientsReadyForSurgery = checkedInPatients.Where(p => !string.IsNullOrEmpty(p.RoomNumber) && p.SurgeonAssigned == null).ToList();

        Console.WriteLine("Please select your patient:");
        for (int i = 0; i < patientsReadyForSurgery.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {patientsReadyForSurgery[i].FullName}");
        }

        int selectedPatientIndex = -1;
        while (true)
        {
            Console.Write($"Please enter a choice between 1 and {patientsReadyForSurgery.Count}: \n");
            string patientIndex = Console.ReadLine();

            if (int.TryParse(patientIndex, out selectedPatientIndex) && selectedPatientIndex >= 1 && selectedPatientIndex <= patientsReadyForSurgery.Count)
            {
                break;
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is out of range, please try again.\n#####");
            }
        }

        Patient patient = patientsReadyForSurgery[selectedPatientIndex - 1];

        Console.WriteLine("Please select your surgeon:");
        for (int i = 0; i < surgeons.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {surgeons[i].FullName}");
        }

        int selectedSurgeonIndex = -1;
        while (true)
        {
            Console.Write($"Please enter a choice between 1 and {surgeons.Count}: \n");
            string surgeonIndex = Console.ReadLine();

            if (int.TryParse(surgeonIndex, out selectedSurgeonIndex) && selectedSurgeonIndex >= 1 && selectedSurgeonIndex <= surgeons.Count)
            {
                break;
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is out of range, please try again.\n#####");
            }
        }

        Surgeon surgeon = surgeons[selectedSurgeonIndex - 1];

        string surgeryDateTime = string.Empty;
        while (true)
        {
            Console.Write("Please enter a date and time (e.g. 14:30 31/01/2024). \n");
            surgeryDateTime = Console.ReadLine();

            if (DateTime.TryParseExact(surgeryDateTime, "HH:mm dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
            {
                break;
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is not a valid DateTime.\n#####");
            }
        }

        Console.WriteLine($"Surgeon {surgeon.FullName} has been assigned to patient {patient.FullName}.");
        Console.WriteLine($"Surgery will take place on {surgeryDateTime}.\n");

        patient.SurgeonAssigned = surgeon;
        patient.SurgeryDateTime = surgeryDateTime;
    }









    static void SeePatients(Surgeon surgeon)
    {
        Console.WriteLine("Your Patients.");
        bool hasPatients = false;

        foreach (var patient in patients)
        {
            if (patient.SurgeonAssigned == surgeon)
            {
                hasPatients = true;
                Console.WriteLine($"{patients.IndexOf(patient) + 1}. {patient.FullName}");
            }
        }

        if (!hasPatients)
        {
            Console.WriteLine("You do not have any patients assigned.");
        }

    }

    static void PerformSurgery(Surgeon surgeon)
    {
        Console.WriteLine("Please select your patient:");
        List<Patient> assignedPatients = patients.Where(p => p.SurgeonAssigned == surgeon && !string.IsNullOrEmpty(p.SurgeryDateTime) && !p.SurgeryPerformed).ToList();

        if (assignedPatients.Count == 0)
        {
            Console.WriteLine("You have no patients with scheduled surgeries.");
            ShowSurgeonMenu(surgeon);
            return;
        }

        for (int i = 0; i < assignedPatients.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {assignedPatients[i].FullName}");
        }

        int choice = -1;
        while (true)
        {
            Console.Write($"Please enter a choice between 1 and {assignedPatients.Count}: \n");
            string input = Console.ReadLine();

            if (int.TryParse(input, out choice) && choice >= 1 && choice <= assignedPatients.Count)
            {
                break;
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is out of range, please try again.\n#####");
            }
        }

        Patient selectedPatient = assignedPatients[choice - 1];
        Console.WriteLine($"Surgery performed on {selectedPatient.FullName} by {surgeon.FullName}.\n");

        selectedPatient.SurgeryPerformed = true;

        ShowSurgeonMenu(surgeon);
    }




    static void SeeSchedule(Surgeon surgeon)
    {
        Console.WriteLine("Your schedule.");
        bool hasSchedule = false;

        var scheduledPatients = patients
            .Where(p => p.SurgeonAssigned == surgeon && !string.IsNullOrEmpty(p.SurgeryDateTime))
            .OrderBy(p => DateTime.ParseExact(p.SurgeryDateTime, "HH:mm dd/MM/yyyy", null))
            .ToList();

        foreach (var patient in scheduledPatients)
        {
            Console.WriteLine($"Performing surgery on patient {patient.FullName} on {patient.SurgeryDateTime}");
            hasSchedule = true;
        }

        if (!hasSchedule)
        {
            Console.WriteLine("You do not have any patients assigned.");
        }
        ShowSurgeonMenu(surgeon);
    }

    static void UnassignRoom(FloorManager manager)
    {
        List<Patient> patientsWithRooms = patients.Where(p => !string.IsNullOrEmpty(p.RoomNumber)).ToList();
        List<Patient> patientsReadyToUnassign = patientsWithRooms.Where(p => string.IsNullOrEmpty(p.SurgeryDateTime)).ToList();

        if (patientsReadyToUnassign.Count == 0)
        {
            Console.WriteLine("There are no patients ready to have their rooms unassigned.");
            ShowFloorManagerMenu(manager);
            return;
        }

        Console.WriteLine("Please select your patient:");
        for (int i = 0; i < patientsReadyToUnassign.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {patientsReadyToUnassign[i].FullName}");
        }

        Console.Write("Please enter a choice between 1 and {0}: \n", patientsReadyToUnassign.Count);
        string patientIndex = Console.ReadLine();

        if (int.TryParse(patientIndex, out int selectedPatientIndex) && selectedPatientIndex >= 1 && selectedPatientIndex <= patientsReadyToUnassign.Count)
        {
            Patient patient = patientsReadyToUnassign[selectedPatientIndex - 1];
            Console.WriteLine($"Room number {patient.RoomNumber} on floor {manager.FloorNumber} has been unassigned.");
            patient.RoomNumber = null;
        }
        else
        {
            Console.WriteLine("Invalid patient selection.");
        }
        ShowFloorManagerMenu(manager);
    }


    static void AssignRoomToPatient(FloorManager manager)
    {
        if (patients.Count == 0)
        {
            Console.WriteLine("There are no registered patients.");
            return;
        }

        List<Patient> patientsWithoutRooms = patients.FindAll(p => string.IsNullOrEmpty(p.RoomNumber));
        List<Patient> checkedInPatients = patientsWithoutRooms.FindAll(p => p.IsCheckedIn);

        if (checkedInPatients.Count == 0)
        {
            Console.WriteLine("There are no checked in patients.");
            ShowFloorManagerMenu(manager);
            return;
        }

        if (AllRoomsFilled(manager))
        {
            Console.WriteLine("#####\n#Error - All rooms on this floor are assigned.\n#####");
            ShowFloorManagerMenu(manager);
            return;
        }

        Console.WriteLine("Please select your patient:");
        for (int i = 0; i < checkedInPatients.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {checkedInPatients[i].FullName}");
        }

        int selectedPatientIndex = -1;
        while (true)
        {
            Console.Write($"Please enter a choice between 1 and {checkedInPatients.Count}: \n");
            string patientIndex = Console.ReadLine();

            if (int.TryParse(patientIndex, out selectedPatientIndex) && selectedPatientIndex >= 1 && selectedPatientIndex <= checkedInPatients.Count)
            {
                break;
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is out of range, please try again.\n#####");
            }
        }

        Patient patient = checkedInPatients[selectedPatientIndex - 1];

        while (true)
        {
            Console.WriteLine("Please enter your room (1-10):");
            string roomNumber = Console.ReadLine();

            if (int.TryParse(roomNumber, out int roomNum) && roomNum >= 1 && roomNum <= 10)
            {
                if (!IsRoomOccupied(manager, roomNum))
                {
                    patient.RoomNumber = roomNumber;
                    patient.FloorNumber = manager.FloorNumber;

                    Console.WriteLine($"Patient {patient.FullName} has been assigned to room number {roomNumber} on floor {manager.FloorNumber}.");
                    break;
                }
                else
                {
                    Console.WriteLine("#####\n#Error - Room has been assigned to another patient, please try again.\n#####");
                }
            }
            else
            {
                Console.WriteLine("#####\n#Error - Supplied value is out of range, please try again.\n#####");
            }
        }
    }


    static bool AllRoomsFilled(FloorManager manager)
    {
        for (int i = 1; i <= 10; i++)
        {
            if (!IsRoomOccupied(manager, i))
            {
                return false;
            }
        }
        return true;
    }







    static bool IsRoomOccupied(FloorManager manager, int roomNumber)
    {
        foreach (Patient patient in patients)
        {
            if (patient.RoomNumber == roomNumber.ToString() && patient.IsCheckedIn)
            {
                return true;
            }
        }
        return false;
    }

    static void ShowFloorManagerMenu(FloorManager manager)
    {
        Console.WriteLine("Floor Manager Menu.");
        Console.WriteLine("Please choose from the menu below:");
        Console.WriteLine("1. Display my details");
        Console.WriteLine("2. Change password");
        Console.WriteLine("3. Assign room to patient");
        Console.WriteLine("4. Assign surgery");
        Console.WriteLine("5. Unassign room");
        Console.WriteLine("6. Log out");
        Console.Write("Please enter a choice between 1 and 6: \n");
        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                Console.WriteLine($"Your details.\n Name: {manager.FullName}\n Age: {manager.UserAge}\n Mobile phone: {manager.Mobile}\n Email: {manager.Email}\n Staff ID: {manager.ManagerId}\n Floor: {manager.FloorNumber}.");
                ShowFloorManagerMenu(manager);
                break;
            case "2":
                Console.Write("Enter new password: \n");
                string newPassword = Console.ReadLine();
                manager.ChangePassword(newPassword);
                Console.WriteLine("Password has been changed.");
                ShowFloorManagerMenu(manager);
                break;
            case "3":
                AssignRoomToPatient(manager);
                ShowFloorManagerMenu(manager);
                break;
            case "4":
                AssignSurgery(manager);
                ShowFloorManagerMenu(manager);
                break;
            case "5":
                UnassignRoom(manager);
                break;
            case "6":
                Console.WriteLine($"Floor manager {manager.FullName} has logged out.\n");
                ShowMainMenu();
                break;
            default:
                Console.WriteLine("Invalid input. Please enter a choice between 1 and 6.\n");
                ShowFloorManagerMenu(manager);
                break;
        }
    }


    static void ShowSurgeonMenu(Surgeon surgeon)
    {
        Console.WriteLine("Surgeon Menu.");
        Console.WriteLine("Please choose from the menu below:");
        Console.WriteLine("1. Display my details");
        Console.WriteLine("2. Change password");
        Console.WriteLine("3. See your list of patients");
        Console.WriteLine("4. See your schedule");
        Console.WriteLine("5. Perform surgery");
        Console.WriteLine("6. Log out");
        Console.Write("Please enter a choice between 1 and 6: \n");
        string input = Console.ReadLine();

        switch (input)
        {
            case "1":
                Console.WriteLine($"Your details.\n Name: {surgeon.FullName}\n Age: {surgeon.UserAge}\n Mobile phone: {surgeon.Mobile}\n Email: {surgeon.Email}\n Staff ID: {surgeon.SurgeonId}\n Speciality: {surgeon.Specialty}");
                ShowSurgeonMenu(surgeon);
                break;
            case "2":
                Console.Write("Enter new password: \n");
                string newPassword = Console.ReadLine();
                surgeon.ChangePassword(newPassword);
                Console.WriteLine("Password has been changed.");
                ShowSurgeonMenu(surgeon);
                break;
            case "3":
                SeePatients(surgeon);
                ShowSurgeonMenu(surgeon);
                break;
            case "4":
                SeeSchedule(surgeon);
                break;

            case "5":
                PerformSurgery(surgeon); // Call the new function here
                break;
            case "6":
                Console.WriteLine($"Surgeon {surgeon.FullName} has logged out.\n");
                ShowMainMenu();
                break;
            default:
                Console.WriteLine("Invalid input. Please enter a choice between 1 and 6.\n");
                ShowSurgeonMenu(surgeon);
                break;
        }
    }
}
