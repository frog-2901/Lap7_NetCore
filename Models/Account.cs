using System;
using System.Collections.Generic;

namespace NetCoreMVCLap7.Models;

public partial class Account
{
    public string Accountid { get; set; } = null!;

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Fullname { get; set; }

    public string? Picture { get; set; }

    public string? Email { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public bool? Isadmin { get; set; }

    public bool? Active { get; set; }

    public virtual ICollection<Orderbook> Orderbooks { get; set; } = new List<Orderbook>();
}
