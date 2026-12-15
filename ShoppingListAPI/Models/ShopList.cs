using System.ComponentModel.DataAnnotations;

namespace ShoppingListAPI.Models;

public class ShopList
{
    public int ID { get; set; }
    [Required, StringLength(250)]
    public string Description { get; set; } = "";
    public DateTime Date { get; set; }
    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true)]
    public decimal? Budget { get; set; }
}
