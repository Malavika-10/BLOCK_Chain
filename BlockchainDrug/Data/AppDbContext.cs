using BlockchainDrug.Models;
using Microsoft.EntityFrameworkCore;

namespace BlockchainDrug.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Drug> Drugs { get; set; }
        public DbSet<DrugBatch> DrugBatches { get; set; }
        public DbSet<OwnershipTransfer> OwnershipTransfers { get; set; }
        public DbSet<Distribution> Distributions { get; set; }
        public DbSet<PharmacyInventory> PharmacyInventories { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<DrugVerification> DrugVerifications { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 🔹 USE ONE SCHEMA FOR ALL TABLES
            modelBuilder.HasDefaultSchema("BlockchainDrug");

            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Drug>().ToTable("Drugs");
            modelBuilder.Entity<DrugBatch>().ToTable("DrugBatches");
            modelBuilder.Entity<OwnershipTransfer>().ToTable("OwnershipTransfers");
            modelBuilder.Entity<Distribution>().ToTable("Distributions");
            modelBuilder.Entity<PharmacyInventory>().ToTable("PharmacyInventory");
            modelBuilder.Entity<Sale>().ToTable("Sales");
            modelBuilder.Entity<DrugVerification>().ToTable("DrugVerifications");
            modelBuilder.Entity<ActivityLog>().ToTable("ActivityLogs");

            // UNIQUE BatchCode
            modelBuilder.Entity<DrugBatch>()
                .HasIndex(b => b.BatchCode)
                .IsUnique();

            // RELATIONSHIPS
            //modelBuilder.Entity<DrugBatch>()
            //    .HasOne(b => b.Drug)
            //    .WithMany()
            //    .HasForeignKey(b => b.DrugId);

            //modelBuilder.Entity<PharmacyInventory>()
            //    .HasOne(p => p.DrugBatch)
            //    .WithMany()
            //    .HasForeignKey(p => p.BatchId);

            //modelBuilder.Entity<Distribution>()
            //    .HasOne(d => d.DrugBatch)
            //    .WithMany()
            //    .HasForeignKey(d => d.BatchId);

            //modelBuilder.Entity<DrugVerification>()
            //    .HasOne(v => v.DrugBatch)
            //    .WithMany()
            //    .HasForeignKey(v => v.BatchId);


            // =======================
            // DrugBatch
            // =======================
            modelBuilder.Entity<DrugBatch>()
                .HasOne(d => d.Drug)
                .WithMany()
                .HasForeignKey(d => d.DrugId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DrugBatch>()
                .HasOne(d => d.Manufacturer)
                .WithMany()
                //.HasForeignKey(d => d.ManufacturerId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // OwnershipTransfer
            // =======================
            modelBuilder.Entity<OwnershipTransfer>()
                .HasOne(o => o.DrugBatch)
                .WithMany()
                //.HasForeignKey(o => o.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OwnershipTransfer>()
                .HasOne(o => o.FromUser)
                .WithMany()
                //.HasForeignKey(o => o.FromUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<OwnershipTransfer>()
                .HasOne(o => o.ToUser)
                .WithMany()
                //.HasForeignKey(o => o.ToUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // Distribution
            // =======================
            modelBuilder.Entity<Distribution>()
                .HasOne(d => d.DrugBatch)
                .WithMany()
                //.HasForeignKey(d => d.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Distribution>()
                .HasOne(d => d.Distributor)
                .WithMany()
                //.HasForeignKey(d => d.DistributorId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // PharmacyInventory
            // =======================
            modelBuilder.Entity<PharmacyInventory>()
                .HasOne(p => p.DrugBatch)
                .WithMany()
                //.HasForeignKey(p => p.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PharmacyInventory>()
                .HasOne(p => p.Pharmacy)
                .WithMany()
                //.HasForeignKey(p => p.PharmacyId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // Sale
            // =======================
            modelBuilder.Entity<Sale>()
                .HasOne(s => s.DrugBatch)
                .WithMany()
                //.HasForeignKey(s => s.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sale>()
                .HasOne(s => s.Pharmacy)
                .WithMany()
                //.HasForeignKey(s => s.PharmacyId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // DrugVerification
            // =======================
            modelBuilder.Entity<DrugVerification>()
                .HasOne(v => v.DrugBatch)
                .WithMany()
                //.HasForeignKey(v => v.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            // =======================
            // ActivityLog (AUDIT TABLE)
            // =======================
            modelBuilder.Entity<ActivityLog>()
                .HasOne(a => a.DrugBatch)
                .WithMany()
                //.HasForeignKey(a => a.BatchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActivityLog>()
                .HasOne(a => a.User)
                .WithMany()
                //.HasForeignKey(a => a.PerformedBy)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }

}


