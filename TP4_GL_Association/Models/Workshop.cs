namespace TP4_GL_Association.Models;

public class Workshop
{
    public Workshop(int workshopId, DateTime entryDate)
    {
        WorkshopId = workshopId;
        EntryDate = entryDate;
    }

    public Workshop(int workshopId, DateTime entryDate, DateTime exitDate)
        : this(workshopId, entryDate)
    {
        ExitDate = exitDate;
    }

    public int WorkshopId { get; set; }
    public DateTime EntryDate { get; set; }
    public DateTime? ExitDate { get; set; }
}
