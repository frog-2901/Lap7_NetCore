using System;
using System.Collections.Generic;

namespace NetCoreMVCLap7.Models;

public partial class Book
{
    public string Bookid { get; set; } = null!;

    public string? Title { get; set; }

    public string? Author { get; set; }

    public int? Release { get; set; }

    public double? Price { get; set; }

    public string? Description { get; set; }

    public string? Picture { get; set; }

    public int? Publisherid { get; set; }

    public int? Categoryid { get; set; }

    public virtual Category? Category { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();

    public virtual Publisher? Publisher { get; set; }
}
