using System;
using System.Collections.Generic;

namespace API.Model;

public partial class Menu
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
