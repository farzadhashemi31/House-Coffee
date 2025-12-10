using HCafe.Data.Entities.Base;

namespace HCafe.Data.Entities;

public class NaturalAdditive :BaseEntity
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int ProductId { get; set; }

    #region relations

    public Product Product { get; set; }

    #endregion

}