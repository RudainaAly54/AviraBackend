using System.ComponentModel.DataAnnotations;

namespace PoultryMonitoringSystem.Core.DTOs.Management;

public record StatusRequest([Required] bool? IsActive);

public record CreateFarmerRequest(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress] string Email,
    [Required] string Password,
    [Required, MinLength(1)] int[] FarmIds);

public record UpdateFarmerRequest(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress] string Email,
    [Required, MinLength(1)] int[] FarmIds);

public record FarmerDto(string Id, string FullName, string Email, bool IsActive, int[] FarmIds);

public record FarmRequest(
    [Required, MaxLength(50)] string FarmCode,
    [Required, MaxLength(150)] string Name,
    [MaxLength(300)] string? Address,
    [MaxLength(250)] string? Location,
    [MaxLength(500)] string? Description);  

public record FarmDto(int FarmId, string FarmCode, string Name, string? Address,
    string? Location, string? Description, bool IsActive);

public record NodeRequest(
    [Required, MaxLength(150)] string Name,
    [MaxLength(250)] string? Location,
    [MaxLength(500)] string? Description);

public record HouseDto(int HouseId, int FarmId, string Name, string? Location,
    string? Description, bool IsActive);


public record CreateDeviceRequest(
    [Required, MaxLength(150)] string DeviceName,
    [Required] string DeviceType,
    [Range(1, int.MaxValue)] int HouseId,
    [MaxLength(250)] string? Location);

public record UpdateDeviceRequest(
    [Required, MaxLength(150)] string DeviceName,
    [Range(1, int.MaxValue)] int HouseId,
    [MaxLength(250)] string? Location);

public record DeviceFilter(int? FarmId, int? HouseId, string? DeviceType, bool? IsActive);

public record DeviceDto(int DeviceId, string? DeviceCode, string DeviceName, string DeviceType,
    int HouseId, int FarmId,string? Location, bool IsActive, bool HasApiKey);

public record DeviceProvisionedDto(DeviceDto Device, string? ApiKey);

public record CreateSensorRequest(
    [Required] string SensorType,
    [MaxLength(250)] string? LocationDescription);

public record SensorReadingRequest(
    [Range(1, int.MaxValue)] int SensorId,
    [Required, MaxLength(150)] string MessageId,
    [Range(-40, 80)] decimal? Temperature,
    [Range(0, 100)] decimal? Humidity);

public record UpdateSensorRequest([MaxLength(250)] string? LocationDescription);

public record SensorDto(int SensorId, int DeviceId, string SensorCode, string SensorType,
    string? LocationDescription, bool IsActive);

public record ReadingFilter(int? FarmId, int? SensorId,
    DateTimeOffset? From, DateTimeOffset? To, int? Page, int? PageSize);

public record ReadingDto(long ReadingId, int SensorId, int FarmId, int HouseId, string SensorType,
    DateTime Timestamp, string Parameter, decimal Value, string Unit, string Status);

public record ReadingPageDto(int Page, int PageSize, int TotalReadings, List<ReadingDto> Items);