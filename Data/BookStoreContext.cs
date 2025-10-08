using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using NetCoreMVCLap7.Models;

namespace NetCoreMVCLap7.Data;

public partial class BookStoreContext : DbContext
{
    public BookStoreContext()
    {
    }

    public BookStoreContext(DbContextOptions<BookStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Account> Accounts { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Orderbook> Orderbooks { get; set; }

    public virtual DbSet<Orderdetail> Orderdetails { get; set; }

    public virtual DbSet<Publisher> Publishers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=BookDb;Username=postgres;Password=Frog@2901");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(e => e.Accountid).HasName("account_pkey");

            entity.ToTable("account");

            entity.Property(e => e.Accountid)
                .HasMaxLength(36)
                .HasColumnName("accountid");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.Address)
                .HasMaxLength(512)
                .HasColumnName("address");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Fullname)
                .HasMaxLength(100)
                .HasColumnName("fullname");
            entity.Property(e => e.Isadmin).HasColumnName("isadmin");
            entity.Property(e => e.Password)
                .HasMaxLength(100)
                .HasColumnName("password");
            entity.Property(e => e.Phone)
                .HasMaxLength(64)
                .HasColumnName("phone");
            entity.Property(e => e.Picture)
                .HasMaxLength(200)
                .HasColumnName("picture");
            entity.Property(e => e.Username)
                .HasMaxLength(36)
                .HasColumnName("username");
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Bookid).HasName("book_pkey");

            entity.ToTable("book");

            entity.Property(e => e.Bookid)
                .HasMaxLength(10)
                .HasColumnName("bookid");
            entity.Property(e => e.Author)
                .HasMaxLength(100)
                .HasColumnName("author");
            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Picture)
                .HasMaxLength(100)
                .HasColumnName("picture");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Publisherid).HasColumnName("publisherid");
            entity.Property(e => e.Release).HasColumnName("release");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");

            entity.HasOne(d => d.Category).WithMany(p => p.Books)
                .HasForeignKey(d => d.Categoryid)
                .HasConstraintName("book_categoryid_fkey");

            entity.HasOne(d => d.Publisher).WithMany(p => p.Books)
                .HasForeignKey(d => d.Publisherid)
                .HasConstraintName("book_publisherid_fkey");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Categoryid).HasName("category_pkey");

            entity.ToTable("category");

            entity.Property(e => e.Categoryid)
                .ValueGeneratedNever()
                .HasColumnName("categoryid");
            entity.Property(e => e.Categoryname)
                .HasMaxLength(100)
                .HasColumnName("categoryname");
        });

        modelBuilder.Entity<Orderbook>(entity =>
        {
            entity.HasKey(e => e.Orderid).HasName("orderbook_pkey");

            entity.ToTable("orderbook");

            entity.Property(e => e.Orderid)
                .HasMaxLength(16)
                .HasColumnName("orderid");
            entity.Property(e => e.Accountid)
                .HasMaxLength(36)
                .HasColumnName("accountid");
            entity.Property(e => e.Note)
                .HasMaxLength(512)
                .HasColumnName("note");
            entity.Property(e => e.Orderdate)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("orderdate");
            entity.Property(e => e.Orderreceive)
                .HasColumnType("timestamp without time zone")
                .HasColumnName("orderreceive");
            entity.Property(e => e.Receiveaddress)
                .HasMaxLength(512)
                .HasColumnName("receiveaddress");
            entity.Property(e => e.Receivephone)
                .HasMaxLength(64)
                .HasColumnName("receivephone");
            entity.Property(e => e.Status)
                .HasMaxLength(16)
                .HasColumnName("status");

            entity.HasOne(d => d.Account).WithMany(p => p.Orderbooks)
                .HasForeignKey(d => d.Accountid)
                .HasConstraintName("orderbook_accountid_fkey");
        });

        modelBuilder.Entity<Orderdetail>(entity =>
        {
            entity.HasKey(e => e.Orderdetailid).HasName("orderdetail_pkey");

            entity.ToTable("orderdetail");

            entity.Property(e => e.Orderdetailid)
                .ValueGeneratedNever()
                .HasColumnName("orderdetailid");
            entity.Property(e => e.Bookid)
                .HasMaxLength(10)
                .HasColumnName("bookid");
            entity.Property(e => e.Orderid)
                .HasMaxLength(16)
                .HasColumnName("orderid");
            entity.Property(e => e.Price).HasColumnName("price");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Totalmoney).HasColumnName("totalmoney");

            entity.HasOne(d => d.Book).WithMany(p => p.Orderdetails)
                .HasForeignKey(d => d.Bookid)
                .HasConstraintName("orderdetail_bookid_fkey");

            entity.HasOne(d => d.Order).WithMany(p => p.Orderdetails)
                .HasForeignKey(d => d.Orderid)
                .HasConstraintName("orderdetail_orderid_fkey");
        });

        modelBuilder.Entity<Publisher>(entity =>
        {
            entity.HasKey(e => e.Publisherid).HasName("publisher_pkey");

            entity.ToTable("publisher");

            entity.Property(e => e.Publisherid)
                .ValueGeneratedNever()
                .HasColumnName("publisherid");
            entity.Property(e => e.Address)
                .HasMaxLength(200)
                .HasColumnName("address");
            entity.Property(e => e.Phone)
                .HasMaxLength(30)
                .HasColumnName("phone");
            entity.Property(e => e.Publishername)
                .HasMaxLength(200)
                .HasColumnName("publishername");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
