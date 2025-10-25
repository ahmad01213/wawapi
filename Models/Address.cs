public class Address
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string UserId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public bool DefaultAddress { get; set; }=false;
    public DateTime CreatedAt { get; set; }=DateTime.Now;
}