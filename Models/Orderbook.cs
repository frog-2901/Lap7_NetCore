using System;
using System.Collections.Generic;

namespace NetCoreMVCLap7.Models;

public partial class Orderbook
{
    public string Orderid { get; set; } = null!;

    public DateTime? Orderdate { get; set; }

    public string? Accountid { get; set; }

    public string? Receiveaddress { get; set; }

    public string? Receivephone { get; set; }

    public DateTime? Orderreceive { get; set; }

    public string? Note { get; set; }

    public string? Status { get; set; }

    public virtual Account? Account { get; set; }

    public virtual ICollection<Orderdetail> Orderdetails { get; set; } = new List<Orderdetail>();
}
