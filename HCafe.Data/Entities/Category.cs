using System.ComponentModel.DataAnnotations.Schema;
using System.Reflection.Metadata.Ecma335;
using HCafe.Data.Entities.Base;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace HCafe.Data.Entities;

public class Category : BaseEntity
{
   public string Name { get; set; }
   [ForeignKey("MenuId")]
   public int MenuId { get; set; }
   
   
   #region relations

   public List<Product>? Products{ get; set; }
   public Menu Menu { get; set; }

   #endregion
}