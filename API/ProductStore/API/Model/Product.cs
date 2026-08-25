using System;
using System.Collections.Generic;

namespace API.Model;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public string MainImageUrl { get; set; } = null!;

    public string HoverImageUrl { get; set; } = null!;

    public int? CategoryId { get; set; }

    public virtual Category? Category { get; set; }
}
