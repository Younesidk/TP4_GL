namespace TP4_GL_Association.Models;

public class Repair
{
    public Repair(DateTime repairDate, int hoursCount, string workDescription)
    {
        RepairDate = repairDate;
        HoursCount = hoursCount;
        WorkDescription = workDescription;
        Parts = [];
    }

    public Repair(
        DateTime repairDate,
        int hoursCount,
        string workDescription,
        List<Part> parts)
        : this(repairDate, hoursCount, workDescription)
    {
        ArgumentNullException.ThrowIfNull(parts);
        Parts.AddRange(parts);
    }

    public Repair(
        DateTime repairDate,
        int hoursCount,
        string workDescription,
        List<Part> parts,
        Equipment equipment,
        Technician technician)
        : this(repairDate, hoursCount, workDescription, parts)
    {
        ArgumentNullException.ThrowIfNull(equipment);
        ArgumentNullException.ThrowIfNull(technician);
        Equipment = equipment;
        Technician = technician;
    }

    public DateTime RepairDate { get; set; }
    public int HoursCount { get; set; }
    public string WorkDescription { get; set; }
    public List<Part> Parts { get; }
    public Equipment? Equipment { get; set; }
    public Technician? Technician { get; set; }

    public double CalculateRepairCost() =>
        Parts.Sum(part => part.Price * part.Quantity);

    public bool IsWriteOff()
    {
        if (Equipment is null)
        {
            throw new InvalidOperationException(
                "An equipment must be assigned before determining whether it is a write-off.");
        }

        return CalculateRepairCost() > Equipment.Price;
    }

    public void AddPart(int refId, string name, int quantity, double price) =>
        AddPart(new Part(refId, name, quantity, price));

    public void AddPart(Part p)
    {
        ArgumentNullException.ThrowIfNull(p);
        Parts.Add(p);
    }

    public void ModifyPart(int refId, string name, int quantity, double price)
    {
        var part = Parts.FirstOrDefault(candidate => candidate.Ref == refId);
        if (part is not null)
        {
            part.Name = name;
            part.Quantity = quantity;
            part.Price = price;
        }
    }

    public void ModifyPart(Part p)
    {
        ArgumentNullException.ThrowIfNull(p);
        ModifyPart(p.Ref, p.Name, p.Quantity, p.Price);
    }

    public void RemovePart(int refId)
    {
        var part = Parts.FirstOrDefault(candidate => candidate.Ref == refId);
        if (part is not null)
        {
            Parts.Remove(part);
        }
    }

    public void RemovePart(Part p)
    {
        ArgumentNullException.ThrowIfNull(p);
        RemovePart(p.Ref);
    }

    public void DisplayPartsList()
    {
        if (Parts.Count == 0)
        {
            Console.WriteLine("No parts used.");
            return;
        }

        foreach (var part in Parts)
        {
            Console.WriteLine(part);
        }
    }

    public void DisplayRepairList() => DisplayPartsList();
}
