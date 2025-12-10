using HCafe.Data.Entities.Base;

namespace HCafe.Data.Entities;

public class Menu : BaseEntity
{
    public string Name { get; set; }

    public List<Category> Categories { get; set; }
    public List<Product> Products { get; set; }
}