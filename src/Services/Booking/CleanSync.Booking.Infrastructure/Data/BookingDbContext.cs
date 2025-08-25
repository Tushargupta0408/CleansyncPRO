using CleanSync.Booking.Domain.Entities;
using CleanSync.Booking.Domain.Enums;
using CleanSync.Booking.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CleanSync.Booking.Infrastructure.Data
{
    public class BookingDbContext : DbContext
    {
        public BookingDbContext(DbContextOptions<BookingDbContext> options)
            : base(options) { }

        // Core booking tables with nullable annotations
        public DbSet<Domain.Entities.Booking> Bookings { get; set; } = null!;
        public DbSet<Service> Services { get; set; } = null!;
        public DbSet<Schedule> Schedules { get; set; } = null!;
        public DbSet<WorkerAvailabilityOverride> WorkerAvailabilityOverrides { get; set; } = null!;
        public DbSet<BookingLog> BookingLogs { get; set; } = null!;
        public DbSet<PricingRule> PricingRules { get; set; } = null!;
        public DbSet<WaitlistEntry> WaitlistEntries { get; set; } = null!;
        public DbSet<BookingConflict> BookingConflicts { get; set; } = null!;
        public DbSet<ServiceCategory> ServiceCategories { get; set; } = null!;
        public DbSet<LoyaltyProgram> LoyaltyPrograms { get; set; } = null!;
        public DbSet<SLA> SLAs { get; set; } = null!;
        public DbSet<CancellationPolicy> CancellationPolicies { get; set; } = null!;
        public DbSet<SpecialEvent> SpecialEvents { get; set; } = null!;
        public DbSet<RouteOptimizationJob> RouteOptimizationJobs { get; set; } = null!;
        public DbSet<CapacitySlot> CapacitySlots { get; set; } = null!;
        public DbSet<JobChain> JobChains { get; set; } = null!;
        public DbSet<EnterpriseContract> EnterpriseContracts { get; set; } = null!;
        public DbSet<BookingFeedback> BookingFeedbacks { get; set; } = null!;
        public DbSet<ResourceInventory> ResourceInventories { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {

            if (!optionsBuilder.IsConfigured)
            {
                // Fallback logic here if needed (e.g., for local dev or testing)
                optionsBuilder.UseSqlServer("your fallback connection string here");
            }
            optionsBuilder.EnableDetailedErrors();
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);



            // Configure Booking entity
            modelBuilder.Entity<Domain.Entities.Booking>(booking =>
            {
                booking.HasKey(b => b.Id);
                
                booking.Property(b => b.CustomerId).IsRequired();
                booking.Property(b => b.ServiceId).IsRequired();
                booking.Property(b => b.ScheduleId).IsRequired();
                booking.Property(b => b.Status)
                    .HasConversion<string>()
                    .HasMaxLength(50)
                    .IsRequired();

                // Configure Money value object
                booking.OwnsOne(b => b.TotalPrice, money =>
                {
                    money.Property(m => m.Amount)
                         .HasColumnName("TotalPriceAmount")
                         .HasColumnType("decimal(18,2)")
                         .IsRequired();

                    money.Property(m => m.Currency)
                         .HasColumnName("TotalPriceCurrency")
                         .HasMaxLength(3)
                         .IsRequired();
                });

                // Add performance indexes
                booking.HasIndex(b => new { b.ServiceId, b.ScheduledStartTime });
                booking.HasIndex(b => b.Status);
                booking.HasIndex(b => b.CustomerId);

                // Add concurrency token
                booking.Property(b => b.UpdatedAt)
                    .IsConcurrencyToken();

                // Configure relationships
                booking.HasOne(b => b.Service)
                    .WithMany()
                    .HasForeignKey(b => b.ServiceId)
                    .OnDelete(DeleteBehavior.Restrict);

                booking.HasOne(b => b.Schedule)
                    .WithOne()
                    .HasForeignKey<Schedule>(s => s.BookingId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure Schedule entity
            modelBuilder.Entity<Schedule>(schedule =>
            {
                schedule.HasKey(s => s.Id);

                // Configure TimeSlot value object (struct): use .Property
                schedule.Property(typeof(DateTime), "TimeSlotStart");
                schedule.Property(typeof(DateTime), "TimeSlotEnd");

                // Add performance index
                schedule.HasIndex(s => new { s.BookingId, s.WorkerId });
            });
            modelBuilder.Entity<BufferTime>().HasNoKey();
            modelBuilder.Entity<Schedule>().Ignore(s => s.BufferAfter);
            modelBuilder.Entity<Schedule>().Ignore(s => s.BufferBefore);

            // The property name must match where BufferTime is used

            // Configure CapacitySlot entity
            modelBuilder.Entity<CapacitySlot>(slot =>
            {
                slot.HasKey(s => s.Id);

                slot.Property(s => s.ServiceId).IsRequired();
                slot.Property(s => s.MaxCapacity).IsRequired();
                slot.Property(s => s.CurrentBookings).IsRequired();
                slot.Property(s => s.OverflowAllowed).IsRequired();
                slot.Property(s => s.CreatedAt).IsRequired();

                // Correctly configure TimeSlot as an owned value object
                slot.OwnsOne(s => s.TimeSlot, ts =>
                {
                    ts.Property(p => p.Start)
                      .HasColumnName("TimeSlotStart")
                      .HasColumnType("datetime2")
                      .IsRequired();

                    ts.Property(p => p.End)
                      .HasColumnName("TimeSlotEnd")
                      .HasColumnType("datetime2")
                      .IsRequired();
                });


                // Indexes
                slot.HasIndex(s => s.ServiceId);
                slot.HasIndex("TimeSlotStart");
                slot.HasIndex("TimeSlotEnd");
            });



            // Configure Service entity
            modelBuilder.Entity<Service>(service =>
            {
                service.HasKey(s => s.Id);
                
                service.Property(s => s.Name)
                    .HasMaxLength(200)
                    .IsRequired();

                // Configure Money value object
                service.OwnsOne(s => s.BasePrice, money =>
                {
                    money.Property(m => m.Amount)
                         .HasColumnName("BasePriceAmount")
                         .HasColumnType("decimal(18,2)")
                         .IsRequired();

                    money.Property(m => m.Currency)
                         .HasColumnName("BasePriceCurrency")
                         .HasMaxLength(3)
                         .IsRequired();
                });

                service.HasIndex(s => s.CategoryId);
            });

            // Configure ResourceInventory entity
            modelBuilder.Entity<ResourceInventory>(resource =>
            {
                resource.HasKey(r => r.Id);

                resource.Property(r => r.ResourceType)
                    .HasConversion<string>()
                    .HasMaxLength(50)
                    .IsRequired();

                // For structs, use .Property, not .OwnsOne
             
         
            });
        }
    }
}