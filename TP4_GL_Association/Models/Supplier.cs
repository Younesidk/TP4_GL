namespace TP4_GL_Association.Models;

public class Supplier
{
    public Supplier(
        int numRC,
        string companyName,
        string address,
        double capital,
        List<Equipment> equipments)
    {
        NumRC = numRC;
        CompanyName = companyName;
        Address = address;
        Capital = capital;
        ArgumentNullException.ThrowIfNull(equipments);

        foreach (var equipment in equipments.ToList())
        {
            AddEquipment(equipment);
        }
    }

    public int NumRC { get; set; }
    public string CompanyName { get; set; }
    public string Address { get; set; }
    public double Capital { get; set; }
    public List<Equipment> Equipments { get; } = [];

    public void AddEquipment(Equipment e)
    {
        ArgumentNullException.ThrowIfNull(e);
        e.AddSupplier(this);
    }

    public void RemoveEquipment(Equipment e)
    {
        ArgumentNullException.ThrowIfNull(e);
        Equipments.Remove(e);

        if (ReferenceEquals(e.Supplier, this))
        {
            e.SetSupplierFromAssociation(null);
        }
    }

    internal void AddEquipmentFromAssociation(Equipment equipment)
    {
        if (!Equipments.Contains(equipment))
        {
            Equipments.Add(equipment);
        }
    }

    internal void RemoveEquipmentFromAssociation(Equipment equipment) =>
        Equipments.Remove(equipment);

}
