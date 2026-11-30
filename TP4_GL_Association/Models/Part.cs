namespace TP4_GL_Association.Models;

public class Part(int @ref, string name, int quantity, double price)
{
    public int Ref { get; set; } = @ref;
    public string Name { get; set; } = name;
    public int Quantity { get; set; } = quantity;
    public double Price { get; set; } = price;

    public override string ToString() =>
        $"Part {Ref}: {Name}, quantity {Quantity}, unit price {Price:C}";
}
