using System;
using System.Collections.Generic;

namespace NetCoreMVCLap7.Models;

public partial class Orderdetail
{
    public int Orderdetailid { get; set; }

    public string? Orderid { get; set; }

    public string? Bookid { get; set; }

    public int? Quantity { get; set; }

    public int? Price { get; set; }

    public int? Totalmoney { get; set; }

    public virtual Book? Book { get; set; }

    public virtual Orderbook? Order { get; set; }
}
