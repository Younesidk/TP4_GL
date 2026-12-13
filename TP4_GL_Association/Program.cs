using TP4_GL_Association.Models;


// ============================================================
//  Workshop & Equipment
// ============================================================

var workshop = new Workshop(101, DateTime.Today.AddDays(-2));

var equipment = new Equipment(5001, "Office printer", 750, EquipmentType.Printer)
{
    AssignedWorkshop = workshop
};

equipment.AddComponent(new Component(1, "Paper tray"));
equipment.AddComponent(new Component(2, "Toner unit"));


// ============================================================
//  Supplier
// ============================================================

var supplier = new Supplier(9001, "Reliable Equipment", "12 Main Street", 250_000, []);

supplier.AddEquipment(equipment);


// ============================================================
//  Vehicle & Technicians
// ============================================================

var vehicle = new Vehicle(12345, "Service van");

var leader = new Technician(
    "Martin", "Alex", "alex@example.com", "amartin", "password",
    100, Specialty.Mechanics,
    vehicle, null, null);

var previousLeader = new Technician(
    "Brown", "Casey", "casey@example.com", "cbrown", "password",
    102, Specialty.ComputerScience,
    null, null, null);

var technician = new Technician(
    "Lee", "Jordan", "jordan@example.com", "jlee", "password",
    101, Specialty.Electronics,
    null, previousLeader, null);

// Hand the team over from the previous leader to the new one
previousLeader.DesignateTeamLeader(leader);


// ============================================================
//  Repair
// ============================================================

var repair = new Repair(
    DateTime.Today,
    3,
    "Replaced worn printer parts.",
    [],
    equipment,
    technician);

// Add parts
repair.AddPart(1, "Feed roller", 2, 45.50);
repair.AddPart(new Part(2, "Transfer belt", 1, 120));

// Modify parts
repair.ModifyPart(1, "Feed roller", 3, 45.50);
repair.ModifyPart(new Part(2, "Transfer belt", 1, 115));

// Remove and re-add a part
repair.RemovePart(2);
repair.AddPart(2, "Transfer belt", 1, 115);


// ============================================================
//  Output
// ============================================================

Console.WriteLine("--- Equipment & Supplier ---");
Console.WriteLine($"Equipment workshop       : {equipment.AssignedWorkshop.WorkshopId}");
Console.WriteLine($"Supplier link            : {ReferenceEquals(equipment.Supplier, supplier)}");
Console.WriteLine($"Supplier equipment count : {supplier.Equipments.Count}");
Console.WriteLine();

Console.WriteLine("--- Vehicle & Team ---");
Console.WriteLine($"Vehicle driver           : {vehicle.Driver?.FirstName} {vehicle.Driver?.LastName}");
Console.WriteLine($"Technician vehicle link  : {ReferenceEquals(leader.Vehicle, vehicle)}");
Console.WriteLine($"Team member leader link  : {ReferenceEquals(technician.TeamLeader, leader)}");
Console.WriteLine($"Leader member count      : {leader.Members.Count}");
Console.WriteLine();

Console.WriteLine("--- Equipment components ---");
equipment.DisplayComponents();
Console.WriteLine();

Console.WriteLine("--- Repair parts ---");
repair.DisplayPartsList();
Console.WriteLine();

Console.WriteLine("--- Repair summary ---");
Console.WriteLine($"Repair cost              : {repair.CalculateRepairCost():C}");
Console.WriteLine($"Write-off                : {repair.IsWriteOff()}");
