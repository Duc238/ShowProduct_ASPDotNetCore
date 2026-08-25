using System;
using System.Collections.Generic;

namespace API.Model;

public partial class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int? MenuId { get; set; }

    public virtual Menu? Menu { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
