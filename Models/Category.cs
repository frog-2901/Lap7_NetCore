using System;
using System.Collections.Generic;

namespace NetCoreMVCLap7.Models;

public partial class Category
{
    public int Categoryid { get; set; }

    public string? Categoryname { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
