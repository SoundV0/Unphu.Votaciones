using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Unphu.Votaciones.Models;

namespace Unphu.Votaciones.Data;

public partial class VotingDbContext : DbContext
{
    public VotingDbContext() { }

    public VotingDbContext(DbContextOptions<VotingDbContext> options)
        : base(options) { }

    public virtual DbSet<CargosPlancha> CargosPlanchas { get; set; }
    public virtual DbSet<Carrera> Carreras { get; set; }
    public virtual DbSet<Eleccione> Elecciones { get; set; }
    public virtual DbSet<Estudiante> Estudiantes { get; set; }
    public virtual DbSet<Facultade> Facultades { get; set; }
    public virtual DbSet<Log> Logs { get; set; }
    public virtual DbSet<Login> Logins { get; set; }
    public virtual DbSet<MiembrosPlancha> MiembrosPlanchas { get; set; }
    public virtual DbSet<OutboxCorreo> OutboxCorreos { get; set; }
    public virtual DbSet<Plancha> Planchas { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<SobreVoto> SobreVotos { get; set; }
    public virtual DbSet<UrnaSeleccionPlancha> UrnaSeleccionPlanchas { get; set; }
    public virtual DbSet<UrnaVoto> UrnaVotos { get; set; }
    public virtual DbSet<VoteOtp> VoteOtps { get; set; }
    public virtual DbSet<v_ConteoPlancha> v_ConteoPlanchas { get; set; }
    public virtual DbSet<v_Participacion> v_Participacions { get; set; }
    public virtual DbSet<v_TopPlancha> v_TopPlanchas { get; set; }
    public virtual DbSet<PropuestaPlancha> PropuestasPlanchas { get; set; }
    public virtual DbSet<VotoPlanchaAnon> VotosPlanchasAnon { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=JG-VICTUS\\SQLEXPRESS;Database=UNPHU_VOTACIONES;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CargosPlancha>(entity =>
        {
            entity.HasKey(e => e.CargoId).HasName("PK__CargosPl__B4E665CD40988F78");
        });

        modelBuilder.Entity<Carrera>(entity =>
        {
            entity.HasKey(e => e.CareerId).HasName("PK__Carreras__A4D2D7F7C4C58437");

            entity.HasOne(d => d.Faculty).WithMany(p => p.Carreras)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Carreras__Facult__4D94879B");
        });

        modelBuilder.Entity<VotoPlanchaAnon>(entity =>
        {
            entity.ToTable("VotosPlanchasAnon", "voting");  

            entity.HasKey(e => e.VotoAnonId)
                  .HasName("PK_VotosPlanchasAnon");

            entity.Property(e => e.CreadoUtc)
                  .HasDefaultValueSql("(sysutcdatetime())");
        });


        modelBuilder.Entity<Eleccione>(entity =>
        {
            entity.HasKey(e => e.ElectionId).HasName("PK__Eleccion__C626C42643C7DBC4");

            entity.Property(e => e.CreadoUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Estado).HasDefaultValue("BORRADOR");

            entity.HasMany(d => d.Careers).WithMany(p => p.Elections)
                .UsingEntity<Dictionary<string, object>>(
                    "ElectionCarrera",
                    r => r.HasOne<Carrera>().WithMany()
                        .HasForeignKey("CareerId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ElectionC__Caree__656C112C"),
                    l => l.HasOne<Eleccione>().WithMany()
                        .HasForeignKey("ElectionId")
                        .HasConstraintName("FK__ElectionC__Elect__6477ECF3"),
                    j =>
                    {
                        j.HasKey("ElectionId", "CareerId");
                        j.ToTable("ElectionCarreras", "elections");
                    });
        });

        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasKey(e => e.Matricula).HasName("PK__Estudian__0FB9FB4E8C2F22A1");

            entity.Property(e => e.Activo).HasDefaultValue(true);

            entity.HasOne(d => d.Career).WithMany(p => p.Estudiantes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Estudiant__Caree__52593CB8");

            entity.HasMany(d => d.Roles).WithMany(p => p.Matriculas)
                .UsingEntity<Dictionary<string, object>>(
                    "EstudianteRole",
                    r => r.HasOne<Role>().WithMany()
                        .HasForeignKey("RoleId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Estudiant__RoleI__5BE2A6F2"),
                    l => l.HasOne<Estudiante>().WithMany()
                        .HasForeignKey("Matricula")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Estudiant__Matri__5AEE82B9"),
                    j =>
                    {
                        j.HasKey("Matricula", "RoleId");
                        j.ToTable("EstudianteRoles", "auth");
                        j.IndexerProperty<string>("Matricula")
                            .HasMaxLength(20)
                            .IsUnicode(false);
                    });
        });

        modelBuilder.Entity<Facultade>(entity =>
        {
            entity.HasKey(e => e.FacultyId).HasName("PK__Facultad__306F630E0F95C2BA");
        });

        modelBuilder.Entity<Log>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__Logs__5E5486480E5149CC");

            entity.Property(e => e.EventoUtc).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.ActorMatriculaNavigation).WithMany(p => p.Logs).HasConstraintName("FK__Logs__ActorMatri__1332DBDC");

            entity.HasOne(d => d.Election).WithMany(p => p.Logs).HasConstraintName("FK__Logs__ElectionId__14270015");
        });

        modelBuilder.Entity<Login>(entity =>
        {
            entity.HasKey(e => e.Matricula).HasName("PK__Login__0FB9FB4E235BD73C");

            entity.HasOne(d => d.MatriculaNavigation).WithOne(p => p.Login)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Login__Matricula__5535A963");
        });

        modelBuilder.Entity<MiembrosPlancha>(entity =>
        {
            entity.HasKey(e => e.MiembroPlanchaId).HasName("PK__Miembros__C7A76DE6AA9EE138");

            entity.HasOne(d => d.Cargo).WithMany(p => p.MiembrosPlanchas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__MiembrosP__Cargo__73BA3083");

            entity.HasOne(d => d.MatriculaNavigation).WithMany(p => p.MiembrosPlanchas).HasConstraintName("FK__MiembrosP__Matri__74AE54BC");

            entity.HasOne(d => d.Plancha).WithMany(p => p.MiembrosPlanchas).HasConstraintName("FK__MiembrosP__Planc__72C60C4A");
        });

        modelBuilder.Entity<OutboxCorreo>(entity =>
        {
            entity.HasKey(e => e.NotificacionId).HasName("PK__OutboxCo__BCC12024CD4A915E");

            entity.Property(e => e.CreadoUtc).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Estado).HasDefaultValue("PENDIENTE");

            entity.HasOne(d => d.MatriculaNavigation).WithMany(p => p.OutboxCorreos)
                .HasConstraintName("FK__OutboxCor__Matri__0E6E26BF");

            entity.HasOne(d => d.RelacionadoElection).WithMany(p => p.OutboxCorreos)
                .HasConstraintName("FK__OutboxCor__Relac__0D7A0286");
        });

        modelBuilder.Entity<Plancha>(entity =>
        {
            entity.HasKey(e => e.PlanchaId).HasName("PK__Planchas__EA289AE9245353AD");

            entity.Property(e => e.Estado).HasDefaultValue("REGISTRADA");

            entity.HasOne(d => d.Career).WithMany(p => p.Planchas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Planchas__Career__6D0D32F4");

            entity.HasOne(d => d.Election).WithMany(p => p.Planchas)
                .HasConstraintName("FK__Planchas__Electi__6C190EBB");
        });

        modelBuilder.Entity<PropuestaPlancha>(entity =>
        {
            entity.HasKey(e => e.PropuestaId);

            entity.ToTable("PropuestasPlanchas", "slates");

            entity.Property(e => e.PropuestaId).HasColumnName("PropuestaId");
            entity.Property(e => e.PlanchaId).HasColumnName("PlanchaId");
            entity.Property(e => e.Orden).HasColumnName("Orden");

            entity.Property(e => e.Titulo)
                .HasMaxLength(200)
                .IsUnicode(false);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.Plancha)
                .WithMany(p => p.PropuestasPlanchas)
                .HasForeignKey(d => d.PlanchaId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1ACE33F5D8");
        });

        modelBuilder.Entity<SobreVoto>(entity =>
        {
            entity.HasKey(e => e.SobreId).HasName("PK__SobreVot__D28DA01A9C7A62C8");

            entity.Property(e => e.SobreId).HasDefaultValueSql("(newid())");
            entity.Property(e => e.EmitidoUtc).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Election).WithMany(p => p.SobreVotos)
                .HasConstraintName("FK__SobreVoto__Elect__787EE5A0");

            entity.HasOne(d => d.MatriculaNavigation).WithMany(p => p.SobreVotos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SobreVoto__Matri__797309D9");
        });

        modelBuilder.Entity<UrnaSeleccionPlancha>(entity =>
        {
            entity.HasKey(e => e.VotoId).HasName("PK__UrnaSele__5D77CA92D602CC62");

            entity.Property(e => e.VotoId).ValueGeneratedOnAdd();
            entity.Property(e => e.Fecha).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Plancha)
                .WithMany(p => p.UrnaSeleccionPlanchas)
                .HasForeignKey(d => d.PlanchaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UrnaSelec__Planc__03F0984C");

            entity.HasOne(d => d.Estudiante)
                .WithMany(e => e.UrnaSeleccionPlanchas) 
                .HasForeignKey(d => d.Matricula)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UrnaSelec__Matri__04E4BC85");
        });

        modelBuilder.Entity<UrnaVoto>(entity =>
        {
            entity.HasKey(e => e.VotoId).HasName("PK__UrnaVoto__5D77CA9222A4EBCD");

            entity.Property(e => e.CreadoUtc).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Election).WithMany(p => p.UrnaVotos)
                .HasConstraintName("FK__UrnaVotos__Elect__7E37BEF6");

            entity.HasOne(d => d.Sobre).WithOne(p => p.UrnaVoto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__UrnaVotos__Sobre__7F2BE32F");
        });

        modelBuilder.Entity<VoteOtp>(entity =>
        {
            entity.HasKey(e => e.OtpId).HasName("PK__VoteOtp__3143C4A39302360D");

            entity.HasIndex(e => new { e.Matricula, e.ElectionId, e.ExpiraUtc }, "IX_VoteOtp_Activo")
                .HasFilter("([ConsumidoUtc] IS NULL)");

            entity.Property(e => e.EmitidoUtc).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(d => d.Election).WithMany(p => p.VoteOtps)
                .HasConstraintName("FK__VoteOtp__Electio__06CD04F7");

            entity.HasOne(d => d.MatriculaNavigation).WithMany(p => p.VoteOtps)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__VoteOtp__Matricu__07C12930");
        });

        modelBuilder.Entity<v_ConteoPlancha>(entity =>
        {
            entity.ToView("v_ConteoPlancha", "voting");
        });

        modelBuilder.Entity<v_Participacion>(entity =>
        {
            entity.ToView("v_Participacion", "voting");
        });

        modelBuilder.Entity<v_TopPlancha>(entity =>
        {
            entity.ToView("v_TopPlanchas", "voting");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);


}



