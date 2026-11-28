using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CSI402.Model;

public partial class Csi402dbContext : DbContext
{
    public Csi402dbContext()
    {
    }

    public Csi402dbContext(DbContextOptions<Csi402dbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bill> Bills { get; set; }

    public virtual DbSet<Buffet> Buffets { get; set; }

    public virtual DbSet<BuffetText> BuffetTexts { get; set; }

    public virtual DbSet<CallStaff> CallStaffs { get; set; }

    public virtual DbSet<Food> Foods { get; set; }

    public virtual DbSet<Labstudent> Labstudents { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<OpenTable> OpenTables { get; set; }

    public virtual DbSet<OrderFood> OrderFoods { get; set; }

    public virtual DbSet<Pay> Pays { get; set; }

    public virtual DbSet<Promo> Promos { get; set; }

    public virtual DbSet<Queue> Queues { get; set; }

    public virtual DbSet<Setting> Settings { get; set; }

    public virtual DbSet<ShopTable> ShopTables { get; set; }

    public virtual DbSet<Staff> Staff { get; set; }

    public virtual DbSet<ToKitchen> ToKitchens { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Bill>(entity =>
        {
            entity.HasKey(e => e.OpenId).HasName("PRIMARY");

            entity.ToTable("bill");

            entity.Property(e => e.OpenId)
                .ValueGeneratedOnAdd()
                .HasColumnName("open_id");
            entity.Property(e => e.Adults).HasColumnName("adults");
            entity.Property(e => e.BillType)
                .HasMaxLength(40)
                .HasColumnName("bill_type");
            entity.Property(e => e.CancelBy)
                .HasMaxLength(120)
                .HasColumnName("cancel_by");
            entity.Property(e => e.CancelOn)
                .HasColumnType("datetime")
                .HasColumnName("cancel_on");
            entity.Property(e => e.CancelWhy)
                .HasMaxLength(200)
                .HasColumnName("cancel_why");
            entity.Property(e => e.Children).HasColumnName("children");
            entity.Property(e => e.ClosedOn)
                .HasColumnType("datetime")
                .HasColumnName("closed_on");
            entity.Property(e => e.ClosedBy)
                .HasMaxLength(120)
                .HasColumnName("closed_by");
            entity.Property(e => e.IsCancel).HasColumnName("is_cancel");
            entity.Property(e => e.TableId).HasColumnName("table_id");
            entity.Property(e => e.TaxName)
                .HasMaxLength(120)
                .HasColumnName("tax_name");
            entity.Property(e => e.Total)
                .HasPrecision(10, 2)
                .HasColumnName("total");

            entity.HasOne(d => d.Open).WithOne(p => p.Bill)
                .HasForeignKey<Bill>(d => d.OpenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("bill_ibfk_1");
        });

        modelBuilder.Entity<Buffet>(entity =>
        {
            entity.HasKey(e => e.Price).HasName("PRIMARY");

            entity.ToTable("buffet");

            entity.Property(e => e.Price)
                .ValueGeneratedNever()
                .HasColumnName("price");
            entity.Property(e => e.Code)
                .HasMaxLength(20)
                .HasColumnName("code");
            entity.Property(e => e.HeadlineTh)
                .HasMaxLength(200)
                .HasColumnName("headline_th");
            entity.Property(e => e.NameEn)
                .HasMaxLength(80)
                .HasColumnName("name_en");
            entity.Property(e => e.NameTh)
                .HasMaxLength(80)
                .HasColumnName("name_th");
        });

        modelBuilder.Entity<BuffetText>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("buffet_text");

            entity.HasIndex(e => e.TierPrice, "tier_price");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.PerkTh)
                .HasMaxLength(200)
                .HasColumnName("perk_th");
            entity.Property(e => e.SortNo).HasColumnName("sort_no");
            entity.Property(e => e.TierPrice).HasColumnName("tier_price");

            entity.HasOne(d => d.TierPriceNavigation).WithMany(p => p.BuffetTexts)
                .HasForeignKey(d => d.TierPrice)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("buffet_text_ibfk_1");
        });

        modelBuilder.Entity<CallStaff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("call_staff");

            entity.HasIndex(e => e.TableId, "table_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CalledOn)
                .HasColumnType("datetime")
                .HasColumnName("called_on");
            entity.Property(e => e.Done).HasColumnName("done");
            entity.Property(e => e.MessageTh)
                .HasMaxLength(200)
                .HasColumnName("message_th");
            entity.Property(e => e.TableId).HasColumnName("table_id");

            entity.HasOne(d => d.Table).WithMany(p => p.CallStaffs)
                .HasForeignKey(d => d.TableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("call_staff_ibfk_1");
        });

        modelBuilder.Entity<Food>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("food");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BuffetFrom).HasColumnName("buffet_from");
            entity.Property(e => e.Category)
                .HasMaxLength(40)
                .HasColumnName("category");
            entity.Property(e => e.DescriptionTh)
                .HasMaxLength(300)
                .HasColumnName("description_th");
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(300)
                .HasColumnName("image_url");
            entity.Property(e => e.IsA5Wagyu).HasColumnName("is_a5_wagyu");
            entity.Property(e => e.IsDrink).HasColumnName("is_drink");
            entity.Property(e => e.IsEmpty).HasColumnName("is_empty");
            entity.Property(e => e.IsFree).HasColumnName("is_free");
            entity.Property(e => e.IsStop).HasColumnName("is_stop");
            entity.Property(e => e.NameEn)
                .HasMaxLength(120)
                .HasColumnName("name_en");
            entity.Property(e => e.NameTh)
                .HasMaxLength(120)
                .HasColumnName("name_th");
            entity.Property(e => e.SinglePrice)
                .HasPrecision(10, 2)
                .HasColumnName("single_price");
        });

        modelBuilder.Entity<Labstudent>(entity =>
        {
            entity.HasKey(e => e.StdId).HasName("PRIMARY");

            entity.ToTable("labstudent");

            entity.Property(e => e.StdId).HasMaxLength(10);
            entity.Property(e => e.StdLastname).HasMaxLength(100);
            entity.Property(e => e.StdName).HasMaxLength(50);
            entity.Property(e => e.StdPassword).HasMaxLength(30);
        });

        modelBuilder.Entity<Member>(entity =>
        {
            entity.HasKey(e => e.Code).HasName("PRIMARY");

            entity.ToTable("member");

            entity.HasIndex(e => e.Contact, "contact").IsUnique();

            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .HasColumnName("code");
            entity.Property(e => e.Agree).HasColumnName("agree");
            entity.Property(e => e.BirthMonth).HasColumnName("birth_month");
            entity.Property(e => e.Contact)
                .HasMaxLength(120)
                .HasColumnName("contact");
            entity.Property(e => e.CreatedOn)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.Gender)
                .HasMaxLength(20)
                .HasColumnName("gender");
            entity.Property(e => e.NameTh)
                .HasMaxLength(120)
                .HasColumnName("name_th");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
        });

        modelBuilder.Entity<OpenTable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("open_table");

            entity.HasIndex(e => e.BuffetPrice, "buffet_price");

            entity.HasIndex(e => e.MemberCode, "member_code");

            entity.HasIndex(e => e.TableId, "table_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adults).HasColumnName("adults");
            entity.Property(e => e.AskBill).HasColumnName("ask_bill");
            entity.Property(e => e.BirthdayDiscount).HasColumnName("birthday_discount");
            entity.Property(e => e.BuffetPrice).HasColumnName("buffet_price");
            entity.Property(e => e.Children).HasColumnName("children");
            entity.Property(e => e.MemberCode)
                .HasMaxLength(10)
                .HasColumnName("member_code");
            entity.Property(e => e.MoreMinutes).HasColumnName("more_minutes");
            entity.Property(e => e.QrCode)
                .HasMaxLength(64)
                .HasColumnName("qr_code");
            entity.Property(e => e.Run5kmDiscount).HasColumnName("run5km_discount");
            entity.Property(e => e.SitMinutes).HasColumnName("sit_minutes");
            entity.Property(e => e.SitType)
                .HasColumnType("enum('AlaCarte','Buffet')")
                .HasColumnName("sit_type");
            entity.Property(e => e.StartedAt)
                .HasColumnType("datetime")
                .HasColumnName("started_at");
            entity.Property(e => e.StopOrderAt).HasColumnName("stop_order_at");
            entity.Property(e => e.TableId).HasColumnName("table_id");

            entity.HasOne(d => d.BuffetPriceNavigation).WithMany(p => p.OpenTables)
                .HasForeignKey(d => d.BuffetPrice)
                .HasConstraintName("open_table_ibfk_2");

            entity.HasOne(d => d.MemberCodeNavigation).WithMany(p => p.OpenTables)
                .HasForeignKey(d => d.MemberCode)
                .HasConstraintName("open_table_ibfk_3");

            entity.HasOne(d => d.Table).WithMany(p => p.OpenTables)
                .HasForeignKey(d => d.TableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("open_table_ibfk_1");
        });

        modelBuilder.Entity<OrderFood>(entity =>
        {
            entity.HasKey(e => e.LineId).HasName("PRIMARY");

            entity.ToTable("order_food");

            entity.HasIndex(e => e.FoodId, "food_id");

            entity.HasIndex(e => e.KitchenId, "kitchen_id");

            entity.HasIndex(e => e.OpenId, "open_id");

            entity.Property(e => e.LineId).HasColumnName("line_id");
            entity.Property(e => e.BonusNoteTh)
                .HasMaxLength(200)
                .HasColumnName("bonus_note_th");
            entity.Property(e => e.FoodId).HasColumnName("food_id");
            entity.Property(e => e.FoodStatus)
                .HasColumnType("enum('Pending','Cooking','Ready','Served','Cancelled')")
                .HasColumnName("food_status");
            entity.Property(e => e.IsDrink).HasColumnName("is_drink");
            entity.Property(e => e.IsFree).HasColumnName("is_free");
            entity.Property(e => e.KitchenId).HasColumnName("kitchen_id");
            entity.Property(e => e.NameTh)
                .HasMaxLength(120)
                .HasColumnName("name_th");
            entity.Property(e => e.Note)
                .HasMaxLength(200)
                .HasColumnName("note");
            entity.Property(e => e.OpenId).HasColumnName("open_id");
            entity.Property(e => e.PriceEach)
                .HasPrecision(10, 2)
                .HasColumnName("price_each");
            entity.Property(e => e.Quantity).HasColumnName("quantity");
            entity.Property(e => e.Station)
                .HasMaxLength(20)
                .HasColumnName("station");

            entity.HasOne(d => d.Food).WithMany(p => p.OrderFoods)
                .HasForeignKey(d => d.FoodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("order_food_ibfk_3");

            entity.HasOne(d => d.Kitchen).WithMany(p => p.OrderFoods)
                .HasForeignKey(d => d.KitchenId)
                .HasConstraintName("order_food_ibfk_2");

            entity.HasOne(d => d.Open).WithMany(p => p.OrderFoods)
                .HasForeignKey(d => d.OpenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("order_food_ibfk_1");
        });

        modelBuilder.Entity<Pay>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("pay");

            entity.HasIndex(e => e.OpenId, "open_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount)
                .HasPrecision(10, 2)
                .HasColumnName("amount");
            entity.Property(e => e.Method)
                .HasColumnType("enum('Cash','CreditCard','PromptPay','Transfer')")
                .HasColumnName("method");
            entity.Property(e => e.OpenId).HasColumnName("open_id");

            entity.HasOne(d => d.Open).WithMany(p => p.Pays)
                .HasForeignKey(d => d.OpenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("pay_ibfk_1");
        });

        modelBuilder.Entity<Promo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("promo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("active");
            entity.Property(e => e.BadgeTh)
                .HasMaxLength(40)
                .HasColumnName("badge_th");
            entity.Property(e => e.ConditionTh)
                .HasMaxLength(300)
                .HasColumnName("condition_th");
            entity.Property(e => e.Icon)
                .HasMaxLength(40)
                .HasColumnName("icon");
            entity.Property(e => e.TitleTh)
                .HasMaxLength(120)
                .HasColumnName("title_th");
        });

        modelBuilder.Entity<Queue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("queue");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Adults).HasColumnName("adults");
            entity.Property(e => e.Children).HasColumnName("children");
            entity.Property(e => e.JoinedOn)
                .HasColumnType("datetime")
                .HasColumnName("joined_on");
            entity.Property(e => e.NameTh)
                .HasMaxLength(120)
                .HasColumnName("name_th");
        });

        modelBuilder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("setting");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.BossCode)
                .HasMaxLength(10)
                .HasColumnName("boss_code");
            entity.Property(e => e.ServiceFee)
                .HasPrecision(5, 2)
                .HasColumnName("service_fee");
            entity.Property(e => e.SitMinutes).HasColumnName("sit_minutes");
            entity.Property(e => e.StopOrderAt).HasColumnName("stop_order_at");
            entity.Property(e => e.Vat)
                .HasPrecision(5, 2)
                .HasColumnName("vat");
        });

        modelBuilder.Entity<ShopTable>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("shop_table");

            entity.HasIndex(e => e.OpenId, "open_id");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.OpenId).HasColumnName("open_id");

            entity.HasOne(d => d.Open).WithMany(p => p.ShopTables)
                .HasForeignKey(d => d.OpenId)
                .HasConstraintName("shop_table_ibfk_1");
        });

        modelBuilder.Entity<Staff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("staff");

            entity.HasIndex(e => e.Username, "username").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Active)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("active");
            entity.Property(e => e.Department)
                .HasMaxLength(60)
                .HasColumnName("department");
            entity.Property(e => e.Email)
                .HasMaxLength(120)
                .HasColumnName("email");
            entity.Property(e => e.NameTh)
                .HasMaxLength(120)
                .HasColumnName("name_th");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Role)
                .HasColumnType("enum('Staff','Cashier','Kitchen','Manager','Admin','Accountant')")
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(60)
                .HasColumnName("username");
        });

        modelBuilder.Entity<ToKitchen>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("to_kitchen");

            entity.HasIndex(e => e.OpenId, "open_id");

            entity.HasIndex(e => e.TableId, "table_id");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedOn)
                .HasColumnType("datetime")
                .HasColumnName("created_on");
            entity.Property(e => e.OpenId).HasColumnName("open_id");
            entity.Property(e => e.StartCook)
                .HasColumnType("datetime")
                .HasColumnName("start_cook");
            entity.Property(e => e.Status)
                .HasColumnType("enum('Pending','Cooking','Ready','Served','Cancelled')")
                .HasColumnName("status");
            entity.Property(e => e.TableId).HasColumnName("table_id");

            entity.HasOne(d => d.Open).WithMany(p => p.ToKitchens)
                .HasForeignKey(d => d.OpenId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("to_kitchen_ibfk_2");

            entity.HasOne(d => d.Table).WithMany(p => p.ToKitchens)
                .HasForeignKey(d => d.TableId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("to_kitchen_ibfk_1");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
