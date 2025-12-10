using HCafe.Data.Entities.Base;

namespace HCafe.Data.Entities;

public class CoffeeRoast : BaseEntity
{
    public string ImagePath { get; set; }
    public string Describe { get; set; }
    public int ProductId { get; set; }

    #region relations

    public Product Product { get; set; }

    #endregion
    
}