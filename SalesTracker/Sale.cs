using System;
using System.Collections.Generic;

public class Sale
{
    List<Sale> sales = new List<Sale>();
    public string ItemName { get; set; }
    public double Price { get; set; }
    public int Quantity { get; set; }
    public DateTime Date { get; set; }

    public double Total => Price * Quantity;
}