namespace TP4_GL_Association.Models;

public class Equipment
{
    public Equipment(
        int serialNumber,
        string designation,
        double price,
        EquipmentType typeEquip)
    {
        SerialNumber = serialNumber;
        Designation = designation;
        Price = price;
        TypeEquip = typeEquip;
        Components = null;
    }

    public Equipment(
        int serialNumber,
        string designation,
        double price,
        EquipmentType typeEquip,
        List<Component> components)
        : this(serialNumber, designation, price, typeEquip)
    {
        ArgumentNullException.ThrowIfNull(components);
        Components = components;
    }

    public int SerialNumber { get; set; }
    public string Designation { get; set; }
    public double Price { get; set; }
    public EquipmentType TypeEquip { get; set; }
    public List<Component>? Components { get; private set; }
    public Workshop? AssignedWorkshop { get; set; }
    public Supplier? Supplier { get; private set; }

    public void AddComponent(Component c)
    {
        ArgumentNullException.ThrowIfNull(c);
        Components ??= [];
        Components.Add(c);
    }

    public void RemoveComponent(Component c)
    {
        ArgumentNullException.ThrowIfNull(c);
        Components?.Remove(c);
    }

    public void DisplayComponents()
    {
        if (Components is null || Components.Count == 0)
        {
            Console.WriteLine("No components assigned.");
            return;
        }

        foreach (var component in Components)
        {
            Console.WriteLine(component);
        }
    }

    public void AddSupplier(Supplier f)
    {
        ArgumentNullException.ThrowIfNull(f);

        if (ReferenceEquals(Supplier, f))
        {
            f.AddEquipmentFromAssociation(this);
            return;
        }

        Supplier?.RemoveEquipmentFromAssociation(this);
        Supplier = f;
        f.AddEquipmentFromAssociation(this);
    }

    public void RemoveSupplier(Supplier f)
    {
        ArgumentNullException.ThrowIfNull(f);
        f.RemoveEquipmentFromAssociation(this);

        if (ReferenceEquals(Supplier, f))
        {
            Supplier = null;
        }
    }

    internal void SetSupplierFromAssociation(Supplier? supplier) => Supplier = supplier;
}
