using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using HCafe.Data.Entities.Base;

namespace HCafe.Data.Entities;

public class ProductDetail : BaseEntity
{
    public string Name { get; set; }
    public string? Description{ get; set; }
    public string? ImagePath { get; set; }
    public decimal Price { get; set; }
    public int? PercentageOfSale { get; set; }
    public decimal? PriceAfterSale { get; set; }
    [ForeignKey("ProductId")]
    public int ProductId { get; set; }

    #region relations

    public Product Product { get; set; }

    #endregion
}