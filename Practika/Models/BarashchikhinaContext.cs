using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Practika.Models;

public partial class BarashchikhinaContext : DbContext
{
    public BarashchikhinaContext()
    {
    }

    public BarashchikhinaContext(DbContextOptions<BarashchikhinaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<City> Cities { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Convenience> Conveniences { get; set; }

    public virtual DbSet<Hotel> Hotels { get; set; }

    public virtual DbSet<Tour> Tours { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=79.174.88.58;Port=16639;Database=Barashchikhina;Username=Barashchikhina;Password=Barashchikhina123.");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("en_US.UTF-8");

        modelBuilder.Entity<City>(entity =>
        {
            entity.HasKey(e => e.CityId).HasName("city_pkey");

            entity.ToTable("city", "2.09.25");

            entity.Property(e => e.CityId)
                .ValueGeneratedNever()
                .HasColumnName("city_id");
            entity.Property(e => e.CityName).HasColumnName("city_name");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.ClientsId).HasName("clients_pkey");

            entity.ToTable("clients", "2.09.25");

            entity.Property(e => e.ClientsId)
                .ValueGeneratedNever()
                .HasColumnName("clients_id");
            entity.Property(e => e.ClientsFio).HasColumnName("clients_fio");
            entity.Property(e => e.ClientsPhone).HasColumnName("clients_phone");

            entity.HasMany(d => d.BookingTours).WithMany(p => p.BookingClients)
                .UsingEntity<Dictionary<string, object>>(
                    "Booking",
                    r => r.HasOne<Tour>().WithMany()
                        .HasForeignKey("BookingTourId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("booking_booking_tour_id_fkey"),
                    l => l.HasOne<Client>().WithMany()
                        .HasForeignKey("BookingClientsId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("booking_booking_clients_id_fkey"),
                    j =>
                    {
                        j.HasKey("BookingClientsId", "BookingTourId").HasName("booking_clients_tour");
                        j.ToTable("booking", "2.09.25");
                        j.IndexerProperty<int>("BookingClientsId").HasColumnName("booking_clients_id");
                        j.IndexerProperty<int>("BookingTourId").HasColumnName("booking_tour_id");
                    });
        });

        modelBuilder.Entity<Convenience>(entity =>
        {
            entity.HasKey(e => e.ConvenienceId).HasName("convenience_pkey");

            entity.ToTable("convenience", "2.09.25");

            entity.Property(e => e.ConvenienceId)
                .ValueGeneratedNever()
                .HasColumnName("convenience_id");
            entity.Property(e => e.ConvenienceType).HasColumnName("convenience_type");
        });

        modelBuilder.Entity<Hotel>(entity =>
        {
            entity.HasKey(e => e.HotelId).HasName("hotel_pkey");

            entity.ToTable("hotel", "2.09.25");

            entity.Property(e => e.HotelId)
                .ValueGeneratedNever()
                .HasColumnName("hotel_id");
            entity.Property(e => e.HotelName).HasColumnName("hotel_name");
            entity.Property(e => e.HotelStars).HasColumnName("hotel_stars");

            entity.HasMany(d => d.HotelFacilitiesConveniences).WithMany(p => p.HotelFacilitiesHotels)
                .UsingEntity<Dictionary<string, object>>(
                    "HotelFacility",
                    r => r.HasOne<Convenience>().WithMany()
                        .HasForeignKey("HotelFacilitiesConvenienceId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("hotel_facilities_hotel_facilities_convenience_id_fkey"),
                    l => l.HasOne<Hotel>().WithMany()
                        .HasForeignKey("HotelFacilitiesHotelId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("hotel_facilities_hotel_facilities_hotel_id_fkey"),
                    j =>
                    {
                        j.HasKey("HotelFacilitiesHotelId", "HotelFacilitiesConvenienceId").HasName("hotel_facilities_hotcon");
                        j.ToTable("hotel_facilities", "2.09.25");
                        j.IndexerProperty<int>("HotelFacilitiesHotelId").HasColumnName("hotel_facilities_hotel_id");
                        j.IndexerProperty<int>("HotelFacilitiesConvenienceId").HasColumnName("hotel_facilities_convenience_id");
                    });
        });

        modelBuilder.Entity<Tour>(entity =>
        {
            entity.HasKey(e => e.TourId).HasName("tour_pkey");

            entity.ToTable("tour", "2.09.25");

            entity.Property(e => e.TourId)
                .ValueGeneratedNever()
                .HasColumnName("tour_id");
            entity.Property(e => e.TourCityId).HasColumnName("tour_city_id");
            entity.Property(e => e.TourDescription).HasColumnName("tour_description");
            entity.Property(e => e.TourFinish).HasColumnName("tour_finish");
            entity.Property(e => e.TourHotel).HasColumnName("tour_hotel");
            entity.Property(e => e.TourPrice).HasColumnName("tour_price");
            entity.Property(e => e.TourStart).HasColumnName("tour_start");

            entity.HasOne(d => d.TourCity).WithMany(p => p.Tours)
                .HasForeignKey(d => d.TourCityId)
                .HasConstraintName("tour_tour_city_id_fkey");

            entity.HasOne(d => d.TourHotelNavigation).WithMany(p => p.Tours)
                .HasForeignKey(d => d.TourHotel)
                .HasConstraintName("tour_tour_hotel_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
