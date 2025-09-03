using ApiAssessmentDotNet.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiAssessmentDotNet.Data
{
    public class AppDbcontext : DbContext
    {
        public AppDbcontext(DbContextOptions<AppDbcontext> options) : base(options) { }

        public DbSet<SessionParticipants> SessionParticipants {  get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Event> Events { get; set; }
        protected  override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<SessionParticipants>()
                .HasKey(sp => new { sp.SessionId, sp.ParticipantId });

            modelBuilder.Entity<SessionParticipants>()
                .HasOne(sp => sp.Session)
                .WithMany(s => s.SessionParticipants)
                .HasForeignKey(sp => sp.SessionId)
                .OnDelete(DeleteBehavior.Cascade);
            

            modelBuilder.Entity<SessionParticipants>()
                .HasOne(sp => sp.Participant)
                .WithMany(p => p.SessionParticipants)
                .HasForeignKey(sp => sp.ParticipantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Session>()
                .HasOne(s => s.Event)
                .WithMany(e => e.sessions)
                .HasForeignKey(s => s.EventId)
                .OnDelete(DeleteBehavior.Cascade);

        }





    }
}
