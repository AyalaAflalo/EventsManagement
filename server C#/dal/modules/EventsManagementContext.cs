using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace dal.modules;

public partial class EventsManagementContext : DbContext
{
    public EventsManagementContext()
    {
    }

    public EventsManagementContext(DbContextOptions<EventsManagementContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Association> Associations { get; set; }

    public virtual DbSet<BusinessOwner> BusinessOwners { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<SettingEvent> SettingEvents { get; set; }

    public virtual DbSet<TypeEvent> TypeEvents { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer(" Server= DESKTOP-E0FAPSB\\SQLEXPRESS; Database= events_management;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Association>(entity =>
        {
            entity.ToTable("association");

            entity.Property(e => e.AssociationId).HasColumnName("association_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.EventId).HasColumnName("event_id");

            entity.HasOne(d => d.Business).WithMany(p => p.Associations)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_association_business_owner");

            entity.HasOne(d => d.Event).WithMany(p => p.Associations)
                .HasForeignKey(d => d.EventId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_association_type_event");
        });

        modelBuilder.Entity<BusinessOwner>(entity =>
        {
            entity.HasKey(e => e.BusinessId);

            entity.ToTable("business_owner");

            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.BusinessLogo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("business_logo");
            entity.Property(e => e.BusinessMail)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("business_mail");
            entity.Property(e => e.BusinessName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("business_name");
            entity.Property(e => e.BusinessPhone)
                .HasMaxLength(20)
                .HasColumnName("business_phone");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CityName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("city_name");
            entity.Property(e => e.ManagerId).HasColumnName("manager_id");
            entity.Property(e => e.NumHouse).HasColumnName("num_house");
            entity.Property(e => e.StreetName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("street_name");

            entity.HasOne(d => d.Category).WithMany(p => p.BusinessOwners)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_category_id");

            entity.HasOne(d => d.Manager).WithMany(p => p.BusinessOwners)
                .HasForeignKey(d => d.ManagerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_business_owner_users");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("category_name");
        });

        modelBuilder.Entity<SettingEvent>(entity =>
        {
            entity.HasKey(e => e.SettingId);

            entity.ToTable("setting_event");

            entity.Property(e => e.SettingId).HasColumnName("setting_id");
            entity.Property(e => e.BusinessId).HasColumnName("business_id");
            entity.Property(e => e.SettingAllDay).HasColumnName("setting_allDay");
            entity.Property(e => e.SettingDate)
                .HasColumnType("date")
                .HasColumnName("setting_date");
            entity.Property(e => e.SettingHour)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("setting_hour");
            entity.Property(e => e.SettingHourEnd)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("setting_hour_end");
            entity.Property(e => e.SettingStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("setting_status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Business).WithMany(p => p.SettingEvents)
                .HasForeignKey(d => d.BusinessId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_setting_event_business_owner");

            entity.HasOne(d => d.User).WithMany(p => p.SettingEvents)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_setting_event_users");
        });

        modelBuilder.Entity<TypeEvent>(entity =>
        {
            entity.HasKey(e => e.EventId);

            entity.ToTable("type_event");

            entity.Property(e => e.EventId).HasColumnName("event_id");
            entity.Property(e => e.EventName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("event_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");

            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.UserFirstName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("user_firstName");
            entity.Property(e => e.UserLastName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("user_lastName");
            entity.Property(e => e.UserMail)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("user_mail");
            entity.Property(e => e.UserPhone)
                .HasMaxLength(20)
                .HasColumnName("user_phone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
