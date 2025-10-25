using System;

public class CartItem
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string UserId { get; set; }
    public string Status { get; set; }="pending";
    public string? DriverId { get; set; }
    public string? StoreId { get; set; }
    public double? Price { get; set; }
    public int? OrderId { get; set; }
    public int Quantity{ get; set; }
    public DateTime CreatedAt { get; set; }=DateTime.Now;
}