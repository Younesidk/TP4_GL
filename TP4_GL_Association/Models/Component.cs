namespace TP4_GL_Association.Models;

public class Component(int id, string name)
{
    public int Id { get; set; } = id;
    public string Name { get; set; } = name;

    public override string ToString() => $"Component {Id}: {Name}";
}
