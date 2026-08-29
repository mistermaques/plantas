using Microsoft.EntityFrameworkCore;
using PlantCare.Api.Entities;

namespace PlantCare.Api.Data;

public class PlantCareDbContext : DbContext
{
    public PlantCareDbContext(DbContextOptions<PlantCareDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Dispositivo> Dispositivos { get; set; }

    public DbSet<PlantaBase> PlantasBase { get; set; }

    public DbSet<Leitura> Leituras { get; set; }
    public DbSet<PlantaMonitorada> PlantasMonitoradas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurarPlantaBase(modelBuilder);
        ConfigurarUsuario(modelBuilder);
        ConfigurarDispositivo(modelBuilder);
        ConfigurarLeitura(modelBuilder);
        ConfigurarPlantaMonitorada(modelBuilder);
        
    }

    private static void ConfigurarDispositivo(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dispositivo>(entity =>
        {
            entity.ToTable("dispositivos");

            entity.HasKey(d => d.Id)
                .HasName("dispositivos_pkey");

            entity.Property(d => d.Id)
                .HasColumnName("id");

            entity.Property(d => d.DeviceId)
                .HasColumnName("device_id")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(d => d.UsuarioId)
                .HasColumnName("usuario_id");

            entity.Property(d => d.PlantaMonitoradaId)
                .HasColumnName("planta_monitorada_id");

            entity.Property(d => d.Status)
                .HasColumnName("status")
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(d => d.DataCadastro)
                .HasColumnName("data_cadastro")
                .IsRequired();

            entity.Property(d => d.UltimaComunicacao)
                .HasColumnName("ultima_comunicacao");

            entity.HasIndex(d => d.DeviceId)
                .IsUnique()
                .HasDatabaseName("uq_dispositivos_device_id");

            entity.HasMany(d => d.Leituras)
                .WithOne(l => l.Dispositivo)
                .HasForeignKey(l => l.DispositivoId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }

    private static void ConfigurarUsuario(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");

            entity.HasKey(u => u.Id)
                .HasName("usuarios_pkey");

            entity.Property(u => u.Id)
            .HasColumnName("id");

        entity.Property(u => u.Nome)
            .HasColumnName("nome")
            .HasMaxLength(150)
            .IsRequired();

        entity.Property(u => u.Email)
            .HasColumnName("email")
            .HasMaxLength(255)
            .IsRequired();

        entity.Property(u => u.SenhaHash)
            .HasColumnName("senha_hash")
            .IsRequired();

        entity.Property(u => u.Ativo)
            .HasColumnName("ativo")
            .IsRequired();

        entity.Property(u => u.DataCadastro)
            .HasColumnName("data_cadastro")
            .IsRequired();

        entity.HasIndex(u => u.Email)
            .IsUnique()
            .HasDatabaseName("uq_usuarios_email");
    });
}

    private static void ConfigurarPlantaBase(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<PlantaBase>(entity =>
    {
        entity.ToTable("plantas_base");

        entity.HasKey(p => p.Id)
            .HasName("plantas_base_pkey");

        entity.Property(p => p.Id)
            .HasColumnName("id");

        entity.Property(p => p.NomePopular)
            .HasColumnName("nome_popular")
            .HasMaxLength(150)
            .IsRequired();

        entity.Property(p => p.TemperaturaMinima)
            .HasColumnName("temperatura_minima")
            .HasPrecision(5, 2)
            .IsRequired();

        entity.Property(p => p.TemperaturaMaxima)
            .HasColumnName("temperatura_maxima")
            .HasPrecision(5, 2)
            .IsRequired();

        entity.Property(p => p.UmidadeSoloMinima)
            .HasColumnName("umidade_solo_minima")
            .HasPrecision(5, 2)
            .IsRequired();

        entity.Property(p => p.UmidadeSoloMaxima)
            .HasColumnName("umidade_solo_maxima")
            .HasPrecision(5, 2)
            .IsRequired();

        entity.Property(p => p.IntervaloIrrigacaoHoras)
            .HasColumnName("intervalo_irrigacao_horas");

        entity.Property(p => p.Descricao)
            .HasColumnName("descricao");

        entity.Property(p => p.CuidadosAdicionais)
            .HasColumnName("cuidados_adicionais");

        entity.Property(p => p.Observacoes)
            .HasColumnName("observacoes");

        entity.Property(p => p.Ativo)
            .HasColumnName("ativo")
            .IsRequired();

        entity.Property(p => p.DataCadastro)
            .HasColumnName("data_cadastro")
            .IsRequired();
    });
}
    private static void ConfigurarLeitura(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Leitura>(entity =>
    {
        entity.ToTable("leituras");

        entity.HasKey(l => l.Id)
            .HasName("leituras_pkey");

        entity.Property(l => l.Id)
            .HasColumnName("id");

        entity.Property(l => l.DispositivoId)
            .HasColumnName("dispositivo_id");

        entity.Property(l => l.Temperatura)
            .HasColumnName("temperatura")
            .HasPrecision(5, 2);

        entity.Property(l => l.UmidadeSolo)
            .HasColumnName("umidade_solo")
            .HasPrecision(5, 2);

        entity.Property(l => l.ReservatorioComAgua)
            .HasColumnName("reservatorio_com_agua");

        entity.Property(l => l.StatusTemperatura)
            .HasColumnName("status_temperatura")
            .HasMaxLength(20);

        entity.Property(l => l.StatusUmidadeSolo)
            .HasColumnName("status_umidade_solo")
            .HasMaxLength(20);

        entity.Property(l => l.StatusGeral)
            .HasColumnName("status_geral")
            .HasMaxLength(20);

        entity.Property(l => l.DataHoraLeitura)
            .HasColumnName("data_hora_leitura");

        entity.Property(l => l.DataRecebimento)
            .HasColumnName("data_recebimento");
    });
}

    private static void ConfigurarPlantaMonitorada(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<PlantaMonitorada>(entity =>
    {
        entity.ToTable("plantas_monitoradas");

        entity.HasKey(p => p.Id)
            .HasName("plantas_monitoradas_pkey");

        entity.Property(p => p.Id)
            .HasColumnName("id");

        entity.Property(p => p.UsuarioId)
            .HasColumnName("usuario_id")
            .IsRequired();

        entity.Property(p => p.PlantaBaseId)
            .HasColumnName("planta_base_id")
            .IsRequired();

        entity.Property(p => p.NomePersonalizado)
            .HasColumnName("nome_personalizado")
            .HasMaxLength(150)
            .IsRequired();

        entity.Property(p => p.Localizacao)
            .HasColumnName("localizacao")
            .HasMaxLength(150);

        entity.Property(p => p.Observacoes)
            .HasColumnName("observacoes");

        entity.Property(p => p.Ativa)
            .HasColumnName("ativa")
            .IsRequired();

        entity.Property(p => p.DataCadastro)
            .HasColumnName("data_cadastro")
            .IsRequired();

        entity.HasOne(p => p.Usuario)
            .WithMany()
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        entity.HasOne(p => p.PlantaBase)
            .WithMany()
            .HasForeignKey(p => p.PlantaBaseId)
            .OnDelete(DeleteBehavior.Restrict);
    });
}









}