using System;
using System.Collections.Generic;

namespace NetCoreMVCLap7.Models;

public partial class Publisher
{
    public int Publisherid { get; set; }

    public string? Publishername { get; set; }

    public string? Phone { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Book> Books { get; set; } = new List<Book>();
}
