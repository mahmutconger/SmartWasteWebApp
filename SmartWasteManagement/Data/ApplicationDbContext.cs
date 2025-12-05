using Microsoft.EntityFrameworkCore;
using SmartWasteManagement.Models;

namespace SmartWasteManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // --- MEVCUT TABLOLARIN ---
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<WasteLog> WasteLogs { get; set; }
        public DbSet<Prediction> Predictions { get; set; }

        // --- YENİ EKLENECEK VIEW SETLERİ ---
        public DbSet<CriticalStockViewModel> CriticalStocks { get; set; }
        public DbSet<SalesSummaryViewModel> SalesSummaries { get; set; }
        public DbSet<WasteAnalysisViewModel> WasteAnalyses { get; set; }

        // --- BU KISIM ÇOK ÖNEMLİ (View Konfigürasyonu) ---
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. Kritik Stok View Tanımı
            modelBuilder.Entity<CriticalStockViewModel>()
                .HasNoKey() // View'lerin Primary Key'i yoktur
                .ToView("v_CriticalStock"); // SQL'deki View adıyla eşleşmeli

            // 2. Satış Özeti View Tanımı
            modelBuilder.Entity<SalesSummaryViewModel>()
                .HasNoKey()
                .ToView("v_SalesSummary");

            // 3. Atık Analizi View Tanımı
            modelBuilder.Entity<WasteAnalysisViewModel>()
                .HasNoKey()
                .ToView("v_WasteAnalysis");
        }
    }
}