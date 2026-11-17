using System;
using System.Data.Entity;
using System.Reflection;
using System.Linq;
using System.Collections.Generic;
using F1Gest.Entities;

namespace F1Gest.Persistence
{
    public class F1GestDbContext : DbContextISW
    {
        public DbSet<F1Championship> F1Championships { get; set; }
        public DbSet<Race> Races { get; set; }
        public DbSet<Circuit> Circuits { get; set; }
        public DbSet<Participation> Participations { get; set; }
        public DbSet<Team> Teams { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Noted> Noteds { get; set; }
        public DbSet<Penalty> Penaltys { get; set; }

        public F1GestDbContext() : base("Name=F1GestDbConnection")
        {
            Configuration.ProxyCreationEnabled = true;
            Configuration.LazyLoadingEnabled = true;
        }

        static F1GestDbContext()
        {
            Database.SetInitializer<F1GestDbContext>(
                new DropCreateDatabaseIfModelChanges<F1GestDbContext>());
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Evitar múltiples caminos de borrado en cascada en SQL Server.
            modelBuilder.Entity<Participation>()
                .HasRequired(p => p.Race)
                .WithMany(r => r.Participations)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Event>()
                .HasRequired(e => e.Race)
                .WithMany(r => r.Events)
                .WillCascadeOnDelete(false);

            // Relación muchos a muchos entre Event y Participation.
            modelBuilder.Entity<Event>()
                .HasMany(e => e.InvolvedParticipants)
                .WithMany(p => p.Events)
                .Map(m =>
                {
                    m.ToTable("ParticipationEvents");
                    m.MapLeftKey("Event_Id");
                    m.MapRightKey("Participation_Id");
                });
        }

        public override void RemoveAllData()
        {
            clearSomeRelationships();
            base.RemoveAllData();
        }

        private void clearSomeRelationships()
        {
            // SaveChanges();
        }
    }
}