using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {

        }

        // 定义数据表
        public DbSet<Batch_materials> batch_materials { get; set; }
        public DbSet<BirthProcessInfo> birthProcessInfo { get; set; }
        public DbSet<Bom_info> bom_info { get; set; }
        public DbSet<Cell_data> cell_data { get; set; }
        public DbSet<Individual_materials> individual_materials { get; set; }
        public DbSet<Module_data> module_data { get; set; }
        public DbSet<Pack_data> pack_data { get; set; }
        public DbSet<Pallet_binding> pallet_binding { get; set; }
        public DbSet<Process_flow> process_flow { get; set; }
        public DbSet<Process_info> process_info { get; set; }
        public DbSet<Recipe> recipe { get; set; }
        public DbSet<Work_order_info> work_order_info { get; set; }
        public DbSet<Equipment_alarm> equipment_alarm { get; set; }
        public DbSet<Equipment_status> equipment_status { get; set; }
        public DbSet<Loginfo> loginfo { get; set; }

        public DbSet<User> user { get; set; }

        public DbSet<Stopover_data_table> stopover_data_table { get; set; }

        public DbSet<Subordinate> subordinate { get; set; }
        public DbSet<Subordinate2> subordinate2 { get; set; }
        public DbSet<Subordinate3> subordinate3 { get; set; }
        public DbSet<Rule_management> rule_management { get; set; }
        public DbSet<Firstpieceof_data> firstpieceof_data { get; set; }
        public DbSet<First_piece> first_piece { get; set; }
        public DbSet<Barcode_management> barcode_management { get; set; }
        public DbSet<Feeding_tray_record> feeding_tray_record { get; set; }

        public DbSet<Cell_factory_data> cell_factory_data { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Batch_materials>().ToTable("batch_materials");
            modelBuilder.Entity<BirthProcessInfo>().ToTable("birth_process_info");
            modelBuilder.Entity<Cell_data>().ToTable("cell_data");
            modelBuilder.Entity<Individual_materials>().ToTable("individual_materials");
            modelBuilder.Entity<Module_data>().ToTable("module_data");
            modelBuilder.Entity<Pack_data>().ToTable("pack_data");
            modelBuilder.Entity<Pallet_binding>().ToTable("pallet_binding");
            modelBuilder.Entity<Process_info>().ToTable("process_info");
            modelBuilder.Entity<Process_flow>().ToTable("process_flow");
            modelBuilder.Entity<Recipe>().ToTable("recipe");
            modelBuilder.Entity<Work_order_info>().ToTable("work_order_info");
            modelBuilder.Entity<Bom_info>().ToTable("bom_info");
            modelBuilder.Entity<Equipment_alarm>().ToTable("equipment_alarm");
            modelBuilder.Entity<Equipment_status>().ToTable("equipment_status");
            modelBuilder.Entity<User>().ToTable("user");
            modelBuilder.Entity<Stopover_data_table>().ToTable("stopover_data_table");
            modelBuilder.Entity<Loginfo>().ToTable("loginfo");
            modelBuilder.Entity<Subordinate>().ToTable("subordinate");
            modelBuilder.Entity<Subordinate2>().ToTable("subordinate2");
            modelBuilder.Entity<Subordinate3>().ToTable("subordinate3");
            modelBuilder.Entity<Rule_management>().ToTable("rule_management");
            modelBuilder.Entity<Firstpieceof_data>().ToTable("firstpieceof_data");
            modelBuilder.Entity<First_piece>().ToTable("first_piece");
            modelBuilder.Entity<Barcode_management>().ToTable("barcode_management");
            modelBuilder.Entity<Feeding_tray_record>().ToTable("feeding_tray_record");
            modelBuilder.Entity<Cell_factory_data>().ToTable("cell_factory_data");
            base.OnModelCreating(modelBuilder);
        }
    }
}