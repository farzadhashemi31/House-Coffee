using System.ComponentModel.DataAnnotations.Schema;
using HCafe.Data.Entities.Base;

namespace HCafe.Data.Entities;

public class ArtificialAdditive : BaseEntity
{
    public string Name { get; set; }
    public decimal Price { get; set; }

    [ForeignKey("product")]
    public int ProductId { get; set; }

    #region relations

    public Product Product { get; set; }

    #endregion
}