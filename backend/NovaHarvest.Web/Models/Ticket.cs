namespace NovaHarvest.Web.Models;

public class Ticket
{
    public required string Product { get; set; }
    public int Kg { get; set; }
    public required string Place { get; set; }
}