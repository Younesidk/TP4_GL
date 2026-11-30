namespace TP4_GL_Association.Models;

public class Technician : Person
{
    public Technician(
        string lastName,
        string firstName,
        string email,
        string login,
        string password,
        int matricule,
        Specialty specialty,
        Vehicle? vehicle,
        Technician? teamLeader,
        List<Technician>? members)
        : base(lastName, firstName, email, login, password)
    {
        Matricule = matricule;
        Specialty = specialty;
        Members = [];

        if (vehicle is not null)
        {
            AddVehicle(vehicle);
        }

        if (teamLeader is not null)
        {
            teamLeader.AddMember(this);
        }

        if (members is not null)
        {
            foreach (var member in members.ToList())
            {
                AddMember(member);
            }
        }
    }

    public int Matricule { get; set; }
    public Specialty Specialty { get; set; }
    public Vehicle? Vehicle { get; private set; }
    public Technician? TeamLeader { get; private set; }
    public List<Technician> Members { get; } = [];

    public void DesignateTeamLeader(Technician newLeader)
    {
        ArgumentNullException.ThrowIfNull(newLeader);

        foreach (var member in Members.ToList())
        {
            newLeader.AddMember(member);
        }
    }

    public void AddVehicle(Vehicle v)
    {
        ArgumentNullException.ThrowIfNull(v);

        if (ReferenceEquals(Vehicle, v))
        {
            v.SetDriverFromAssociation(this);
            return;
        }

        Vehicle?.SetDriverFromAssociation(null);

        if (v.Driver is not null && !ReferenceEquals(v.Driver, this))
        {
            v.Driver.SetVehicleFromAssociation(null);
        }

        Vehicle = v;
        v.SetDriverFromAssociation(this);
    }

    public void AddMember(Technician member)
    {
        ArgumentNullException.ThrowIfNull(member);
        if (ReferenceEquals(member, this))
        {
            throw new ArgumentException("A technician cannot be their own team member.", nameof(member));
        }

        if (ReferenceEquals(member.TeamLeader, this))
        {
            if (!Members.Contains(member))
            {
                Members.Add(member);
            }

            return;
        }

        member.TeamLeader?.RemoveMemberFromAssociation(member);
        Members.Add(member);
        member.SetTeamLeaderFromAssociation(this);
    }

    internal void SetVehicleFromAssociation(Vehicle? vehicle) => Vehicle = vehicle;

    internal void SetTeamLeaderFromAssociation(Technician? teamLeader) =>
        TeamLeader = teamLeader;

    internal void RemoveMemberFromAssociation(Technician member) =>
        Members.Remove(member);
}
