using System.ComponentModel.DataAnnotations.Schema;
using HCafe.Data.Entities.Base;

namespace HCafe.Data.Entities;

public class Product : BaseEntity
{
    public string PersianName { get; set; }
    public string EnglishName { get; set; }
    public decimal Price { get; set; }
    public string ImagePath { get; set; }
    public int CategoryId { get; set; }
    #region relations
    
    public Category Category { get; set; }
    public List<NaturalAdditive>? NaturalAdditives { get; set; }
    public List<ArtificialAdditive>? ArtificialAdditives { get; set; }
    public List<CoffeeRoast>? CoffeeRoasts { get; set; }
    public List<ProductDetail>? ProductDetails{ get; set; }

    #endregion
    
}