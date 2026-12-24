#nullable disable
using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PoultryMonitoringSystem.Infrastructure.Models;

public partial class PoultryMonitoringDBContext : DbContext
{
    public PoultryMonitoringDBContext(DbContextOptions<PoultryMonitoringDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Aimodel> Aimodels { get; set; }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<AlertAcknowledgement> AlertAcknowledgements { get; set; }

    public virtual DbSet<AlertThresholdConfiguration> AlertThresholdConfigurations { get; set; }

    public virtual DbSet<Camera> Cameras { get; set; }

    public virtual DbSet<Chicken> Chickens { get; set; }

    public virtual DbSet<ChickenObservation> ChickenObservations { get; set; }

    public virtual DbSet<Device> Devices { get; set; }

    public virtual DbSet<DeviceStatus> DeviceStatuses { get; set; }

    public virtual DbSet<Farm> Farms { get; set; }

    public virtual DbSet<FarmUser> FarmUsers { get; set; }

    public virtual DbSet<FlockAggregate> FlockAggregates { get; set; }

    public virtual DbSet<House> Houses { get; set; }

    public virtual DbSet<RiskAssessment> RiskAssessments { get; set; }

    public virtual DbSet<SensorDatum> SensorData { get; set; }

    public virtual DbSet<Sensor> Sensors { get; set; }

    public virtual DbSet<ThermalAnalysisResult> ThermalAnalysisResults { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Aimodel>(entity =>
        {
            entity.HasKey(e => e.AimodelId).HasName("PK__AIModels__93889CC6561AEC5C");

            entity.ToTable("AIModels");

            entity.HasIndex(e => new { e.ModelName, e.ModelVersion }, "UQ_AIModels_Name_Version").IsUnique();

            entity.Property(e => e.AimodelId).HasColumnName("AIModelId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ModelName)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.ModelType)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.ModelVersion)
                .IsRequired()
                .HasMaxLength(50);
        });

        modelBuilder.Entity<Sensor>(entity =>
        {
            entity.ToTable("Sensors");
            entity.HasKey(e => e.SensorId);
            entity.Property(e => e.SensorCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.SensorType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LocationDescription).HasMaxLength(250);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

            entity.HasOne(e => e.Device).WithMany()
                .HasForeignKey(e => e.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(e => e.AlertId).HasName("PK__Alerts__EBB16A8D45569E0A");

            entity.HasIndex(e => new { e.HouseId, e.Status, e.CreatedAt }, "IX_Alerts_House_Status_CreatedAt").IsDescending(false, false, true);

            entity.Property(e => e.AlertType)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Message)
                .IsRequired()
                .HasMaxLength(1000);
            entity.Property(e => e.ResolvedAt).HasPrecision(3);
            entity.Property(e => e.Severity)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("new");

            entity.HasOne(d => d.Risk).WithMany(p => p.Alerts)
                .HasForeignKey(d => d.RiskId)
                .HasConstraintName("FK_Alerts_RiskAssessments");

            entity.HasOne(d => d.House).WithMany(p => p.Alerts)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Alerts_Houses");
        });

        modelBuilder.Entity<AlertAcknowledgement>(entity =>
        {
            entity.HasKey(e => e.AckId).HasName("PK__AlertAck__93C8437009DFD1EC");

            entity.HasIndex(e => e.AlertId, "IX_AlertAcknowledgements_AlertId");

            entity.Property(e => e.AcknowledgedAt).HasPrecision(3);
            entity.Property(e => e.Notes).HasMaxLength(1000);
            entity.Property(e => e.ResolvedAt).HasPrecision(3);
            entity.Property(e => e.UserId)
                .IsRequired()
                .HasMaxLength(450);

            entity.HasOne(d => d.Alert).WithMany(p => p.AlertAcknowledgements)
                .HasForeignKey(d => d.AlertId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_AlertAcknowledgements_Alerts");
        });

        modelBuilder.Entity<AlertThresholdConfiguration>(entity =>
        {
            entity.HasKey(e => e.ThresholdId).HasName("PK__AlertThr__8E87A7D0F616E838");

            entity.HasIndex(e => new { e.FarmId, e.HouseId, e.ParameterName }, "IX_Thresholds_Farm_House_Parameter");

            entity.Property(e => e.CriticalValue).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.IsEnabled).HasDefaultValue(true);
            entity.Property(e => e.LastUpdatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ParameterName)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.Unit)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.UpdatedBy).HasMaxLength(450);
            entity.Property(e => e.Version).HasDefaultValue(1);
            entity.Property(e => e.Direction).IsRequired().HasMaxLength(10);
            entity.Property(e => e.WarningValue).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.Farm).WithMany(p => p.AlertThresholdConfigurations)
                .HasForeignKey(d => d.FarmId)
                .HasConstraintName("FK_Thresholds_Farms");

            entity.HasOne(d => d.House).WithMany(p => p.AlertThresholdConfigurations)
                .HasForeignKey(d => d.HouseId)
                .HasConstraintName("FK_Thresholds_Houses");
        });

        modelBuilder.Entity<Camera>(entity =>
        {
            entity.HasKey(e => e.CameraId).HasName("PK__Cameras__F971E0C8FA46E082");

            entity.HasIndex(e => e.DeviceId, "UQ__Cameras__49E123108CE3DCD6").IsUnique();

            entity.Property(e => e.CameraType)
                .IsRequired()
                .HasMaxLength(20);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.IsEnabled).HasDefaultValue(true);
            entity.Property(e => e.Resolution).HasMaxLength(50);
            entity.Property(e => e.StreamUrl).HasMaxLength(1000);

            entity.HasOne(d => d.Device).WithOne(p => p.Camera)
                .HasForeignKey<Camera>(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Cameras_Devices");
        });

        modelBuilder.Entity<Chicken>(entity =>
        {
            entity.HasKey(e => e.ChickenId).HasName("PK__Chickens__CF5EA2805BD68888");

            entity.HasIndex(e => e.HouseId, "IX_Chickens_HouseId");

            entity.HasIndex(e => new { e.HouseId, e.ChickenCode }, "UQ_Chickens_House_Code").IsUnique();

            entity.Property(e => e.Breed).HasMaxLength(100);
            entity.Property(e => e.ChickenCode)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Gender).HasMaxLength(20);
            entity.Property(e => e.InitialWeight).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.House).WithMany(p => p.Chickens)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Chickens_Houses");
        });

        modelBuilder.Entity<ChickenObservation>(entity =>
        {
            entity.HasKey(e => e.ObservationId).HasName("PK__ChickenO__420EA5E7E9984E8F");

            entity.HasIndex(e => new { e.ChickenId, e.Timestamp }, "IX_ChickenObservations_Chicken_Timestamp").IsDescending(false, true);

            entity.HasIndex(e => new { e.HouseId, e.Timestamp }, "IX_ChickenObservations_House_Timestamp").IsDescending(false, true);

            entity.HasIndex(e => new { e.TrackId, e.Timestamp }, "IX_ChickenObservations_TrackId").IsDescending(false, true);

            entity.Property(e => e.ActivityIndex).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.AimodelId).HasColumnName("AIModelId");
            entity.Property(e => e.Behavior).HasMaxLength(100);
            entity.Property(e => e.Confidence).HasColumnType("decimal(5, 4)");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Humidity).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.ImagePath).HasMaxLength(1000);
            entity.Property(e => e.Temperature).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.Timestamp).HasPrecision(3);
            entity.Property(e => e.TrackId)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasOne(d => d.Aimodel).WithMany(p => p.ChickenObservations)
                .HasForeignKey(d => d.AimodelId)
                .HasConstraintName("FK_ChickenObservations_AIModels");

            entity.HasOne(d => d.Chicken).WithMany(p => p.ChickenObservations)
                .HasForeignKey(d => d.ChickenId)
                .HasConstraintName("FK_ChickenObservations_Chickens");

            entity.HasOne(d => d.Device).WithMany(p => p.ChickenObservations)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("FK_ChickenObservations_Devices");

            entity.HasOne(d => d.House).WithMany(p => p.ChickenObservations)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ChickenObservations_Houses");
        });

        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(e => e.DeviceId).HasName("PK__Devices__49E123117BDBDB6D");

            entity.HasIndex(e => e.HouseId, "IX_Devices_HouseId");

            entity.Property(e => e.DeviceCode).HasMaxLength(20);
            entity.Property(e => e.ApiKeyHash).HasMaxLength(64);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.DeviceName)
                .IsRequired()
                .HasMaxLength(150);
            entity.Property(e => e.DeviceType)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(250);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("offline");

            entity.HasOne(d => d.House).WithMany(p => p.Devices)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Devices_Houses");
        });

        modelBuilder.Entity<DeviceStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PK__DeviceSt__C8EE2063EF4E0691");

            entity.ToTable("DeviceStatus");

            entity.HasIndex(e => new { e.DeviceId, e.RecordedAt }, "IX_DeviceStatus_Device_RecordedAt").IsDescending(false, true);

            entity.Property(e => e.BatteryLevel).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.DiagnosticInfo).HasMaxLength(1000);
            entity.Property(e => e.FirmwareVersion).HasMaxLength(50);
            entity.Property(e => e.LastSeenAt).HasPrecision(3);
            entity.Property(e => e.RecordedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasOne(d => d.Device).WithMany(p => p.DeviceStatuses)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeviceStatus_Devices");
        });

        modelBuilder.Entity<Farm>(entity =>
        {
            entity.HasKey(e => e.FarmId).HasName("PK__Farms__ED7BBAB9760E516C");

            entity.HasIndex(e => e.FarmCode, "UQ__Farms__5B34DE7EB49E9F94").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(300);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.FarmCode)
                .IsRequired()
                .HasMaxLength(50);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(250);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(150);
        });

        modelBuilder.Entity<FarmUser>(entity =>
        {
            entity.HasKey(e => e.FarmUserId).HasName("PK__FarmUser__3FB14E1F1453EB08");

            entity.HasIndex(e => e.UserId, "IX_FarmUsers_UserId");

            entity.HasIndex(e => new { e.FarmId, e.UserId }, "UQ_FarmUsers_Farm_User").IsUnique();

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FarmRole)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Farmer");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.UserId).IsRequired();

            entity.HasOne(d => d.Farm).WithMany(p => p.FarmUsers)
                .HasForeignKey(d => d.FarmId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FarmUsers_Farms");
        });

        modelBuilder.Entity<FlockAggregate>(entity =>
        {
            entity.HasKey(e => e.AggregateId).HasName("PK__FlockAgg__A7798F2BF1E235E3");

            entity.HasIndex(e => new { e.HouseId, e.StartTime }, "IX_FlockAggregates_House_StartTime").IsDescending(false, true);

            entity.Property(e => e.AimodelId).HasColumnName("AIModelId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.EndTime).HasPrecision(3);
            entity.Property(e => e.InactiveDuration).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.MeanActivityIndex).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.MeanConfidence).HasColumnType("decimal(5, 4)");
            entity.Property(e => e.StartTime).HasPrecision(3);

            entity.HasOne(d => d.Aimodel).WithMany(p => p.FlockAggregates)
                .HasForeignKey(d => d.AimodelId)
                .HasConstraintName("FK_FlockAggregates_AIModels");

            entity.HasOne(d => d.House).WithMany(p => p.FlockAggregates)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FlockAggregates_Houses");
        });

        modelBuilder.Entity<House>(entity =>
        {
            entity.HasKey(e => e.HouseId).HasName("PK__Houses__085D128F4FD10FE4");

            entity.HasIndex(e => e.FarmId, "IX_Houses_FarmId");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Location).HasMaxLength(250);
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasOne(d => d.Farm).WithMany(p => p.Houses)
                .HasForeignKey(d => d.FarmId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Houses_Farms");
        });

        modelBuilder.Entity<RiskAssessment>(entity =>
        {
            entity.HasKey(e => e.RiskId).HasName("PK__RiskAsse__435363F6F94CF922");

            entity.HasIndex(e => new { e.HouseId, e.Timestamp }, "IX_RiskAssessments_House_Timestamp").IsDescending(false, true);

            entity.Property(e => e.AimodelId).HasColumnName("AIModelId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.RiskCategory)
                .IsRequired()
                .HasMaxLength(100);
            entity.Property(e => e.RiskLevel)
                .IsRequired()
                .HasMaxLength(30);
            entity.Property(e => e.RiskScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Timestamp).HasPrecision(3);

            entity.HasOne(d => d.Aimodel).WithMany(p => p.RiskAssessments)
                .HasForeignKey(d => d.AimodelId)
                .HasConstraintName("FK_RiskAssessments_AIModels");

            entity.HasOne(d => d.Chicken).WithMany(p => p.RiskAssessments)
                .HasForeignKey(d => d.ChickenId)
                .HasConstraintName("FK_RiskAssessments_Chickens");

            entity.HasOne(d => d.House).WithMany(p => p.RiskAssessments)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RiskAssessments_Houses");
        });

        modelBuilder.Entity<SensorDatum>(entity =>
        {
            entity.HasKey(e => e.SensorDataId).HasName("PK__SensorDa__14C8841073979D06");

            entity.HasIndex(e => new { e.DeviceId, e.RecordedAt }, "IX_SensorData_Device_RecordedAt").IsDescending(false, true);

            entity.Property(e => e.AirVelocity).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.Ammonia).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.CarbonDioxide).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.DataQuality)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("good");
            entity.Property(e => e.Humidity).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.MessageId).HasMaxLength(150);
            entity.Property(e => e.ReceivedAt)
                .HasPrecision(3)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.RecordedAt).HasPrecision(3);
            entity.Property(e => e.Temperature).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.Unit).HasMaxLength(50);

            entity.HasOne(d => d.Device).WithMany(p => p.SensorData)
                .HasForeignKey(d => d.DeviceId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SensorData_Devices");
        });

        modelBuilder.Entity<ThermalAnalysisResult>(entity =>
        {
            entity.HasKey(e => e.ThermalId).HasName("PK__ThermalA__DF751B75ABD80990");

            entity.HasIndex(e => new { e.HouseId, e.Timestamp }, "IX_ThermalResults_House_Timestamp").IsDescending(false, true);

            entity.Property(e => e.AimodelId).HasColumnName("AIModelId");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ImagePath).HasMaxLength(1000);
            entity.Property(e => e.MaxTemperature).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.MeanTemperature).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.P90temperature)
                .HasColumnType("decimal(10, 3)")
                .HasColumnName("P90Temperature");
            entity.Property(e => e.TemperatureSpread).HasColumnType("decimal(10, 3)");
            entity.Property(e => e.Timestamp).HasPrecision(3);

            entity.HasOne(d => d.Aimodel).WithMany(p => p.ThermalAnalysisResults)
                .HasForeignKey(d => d.AimodelId)
                .HasConstraintName("FK_ThermalResults_AIModels");

            entity.HasOne(d => d.Device).WithMany(p => p.ThermalAnalysisResults)
                .HasForeignKey(d => d.DeviceId)
                .HasConstraintName("FK_ThermalResults_Devices");

            entity.HasOne(d => d.House).WithMany(p => p.ThermalAnalysisResults)
                .HasForeignKey(d => d.HouseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ThermalResults_Houses");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}