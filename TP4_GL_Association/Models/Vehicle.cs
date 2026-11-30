namespace TP4_GL_Association.Models;

public class Vehicle(int registrationNumber, string brand)
{
    public int RegistrationNumber { get; set; } = registrationNumber;
    public string Brand { get; set; } = brand;
    public Technician? Driver { get; private set; }

    public void AddTechnician(Technician t)
    {
        ArgumentNullException.ThrowIfNull(t);
        t.AddVehicle(this);
    }

    internal void SetDriverFromAssociation(Technician? technician) => Driver = technician;
}
