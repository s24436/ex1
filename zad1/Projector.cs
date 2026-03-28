namespace zad1;

public class Projector: IEquipment
{
    public string Name { get; set; }
    public int Id { get; }
    public bool IsWireless { get; set; }
    public bool is4K { get; set; }
}