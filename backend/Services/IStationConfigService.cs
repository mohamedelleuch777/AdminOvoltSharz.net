using AdminPanel.Models;

namespace AdminPanel.Services;

public interface IStationConfigService
{
    Task<StationConfiguration> GetStationConfigurationAsync(string stationId);
    Task<StationConfiguration> UpdateStationConfigurationAsync(string stationId, StationConfigurationUpdateRequest request);
    Task<List<ConfigurationTemplate>> GetConfigurationTemplatesAsync();
    Task<StationConfiguration> ApplyConfigurationTemplateAsync(string stationId, string templateId);
    Task<bool> ValidateConfigurationAsync(StationConfiguration config);
    Task<List<StationConfiguration>> BulkUpdateConfigurationAsync(List<string> stationIds, StationConfigurationUpdateRequest request);
    Task<ConfigurationBackup> CreateConfigurationBackupAsync(string stationId);
    Task<StationConfiguration> RestoreConfigurationFromBackupAsync(string stationId, string backupId);
    Task<List<ConfigurationDiff>> CompareConfigurationsAsync(string stationId1, string stationId2);
}

public class StationConfiguration
{
    public string StationId { get; set; } = string.Empty;
    public string StationName { get; set; } = string.Empty;
    public OperationalConfig Operational { get; set; } = new();
    public ChargingConfig Charging { get; set; } = new();
    public SecurityConfig Security { get; set; } = new();
    public NetworkConfig Network { get; set; } = new();
    public AlertConfig Alerts { get; set; } = new();
    public MaintenanceConfig Maintenance { get; set; } = new();
    public PaymentConfig Payment { get; set; } = new();
    public DisplayConfig Display { get; set; } = new();
    public Dictionary<string, object> CustomSettings { get; set; } = new();
    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    public string LastUpdatedBy { get; set; } = string.Empty;
    public int ConfigVersion { get; set; } = 1;
}

public class OperationalConfig
{
    public string TimeZone { get; set; } = "UTC";
    public Dictionary<string, OperatingHours> OperatingHours { get; set; } = new();
    public bool AutoStartCharging { get; set; } = true;
    public int MaxSessionDuration { get; set; } = 480; // minutes
    public int IdleTimeoutMinutes { get; set; } = 10;
    public bool AllowReservations { get; set; } = true;
    public int MaxReservationDuration { get; set; } = 30; // minutes
    public List<string> AllowedBrands { get; set; } = new();
}

public class OperatingHours
{
    public TimeOnly OpenTime { get; set; } = new(0, 0);
    public TimeOnly CloseTime { get; set; } = new(23, 59);
    public bool Is24Hours { get; set; } = true;
    public bool IsClosed { get; set; } = false;
}

public class ChargingConfig
{
    public Dictionary<string, ChargerConfig> ChargerConfigs { get; set; } = new();
    public bool DynamicPowerAllocation { get; set; } = true;
    public int MaxStationPowerKW { get; set; } = 150;
    public bool LoadBalancing { get; set; } = true;
    public PricingConfig Pricing { get; set; } = new();
}

public class ChargerConfig
{
    public string ChargerId { get; set; } = string.Empty;
    public int MaxPowerKW { get; set; } = 50;
    public int MinPowerKW { get; set; } = 3;
    public bool IsEnabled { get; set; } = true;
    public List<string> SupportedConnectors { get; set; } = new();
    public Dictionary<string, object> VendorSpecificSettings { get; set; } = new();
}

public class PricingConfig
{
    public string Currency { get; set; } = "USD";
    public decimal EnergyPricePerKWh { get; set; } = 0.35m;
    public decimal TimePricePerMinute { get; set; } = 0.05m;
    public decimal SessionFee { get; set; } = 1.00m;
    public bool UseDynamicPricing { get; set; } = false;
    public List<TimeBasedPricing> TimeBasedPricing { get; set; } = new();
}

public class TimeBasedPricing
{
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public List<DayOfWeek> DaysOfWeek { get; set; } = new();
    public decimal EnergyPricePerKWh { get; set; }
    public decimal TimePricePerMinute { get; set; }
}

public class SecurityConfig
{
    public AuthenticationConfig Authentication { get; set; } = new();
    public EncryptionConfig Encryption { get; set; } = new();
    public AccessControlConfig AccessControl { get; set; } = new();
    public bool LogSecurityEvents { get; set; } = true;
    public int MaxFailedAttempts { get; set; } = 5;
    public int LockoutDurationMinutes { get; set; } = 15;
}

public class AuthenticationConfig
{
    public List<string> AllowedMethods { get; set; } = new() { "rfid", "app", "credit_card" };
    public bool RequireAuthentication { get; set; } = true;
    public bool AllowAnonymousCharging { get; set; } = false;
    public int SessionTokenExpiryMinutes { get; set; } = 60;
}

public class EncryptionConfig
{
    public string EncryptionStandard { get; set; } = "AES-256";
    public bool EncryptDataAtRest { get; set; } = true;
    public bool EncryptDataInTransit { get; set; } = true;
    public int CertificateValidityDays { get; set; } = 365;
}

public class AccessControlConfig
{
    public bool RestrictByUserGroup { get; set; } = false;
    public List<string> AllowedUserGroups { get; set; } = new();
    public bool RestrictByTimeOfDay { get; set; } = false;
    public bool AllowRemoteAccess { get; set; } = true;
    public List<string> WhitelistedIpRanges { get; set; } = new();
}

public class NetworkConfig
{
    public string ConnectionType { get; set; } = "ethernet"; // ethernet, wifi, cellular
    public WiFiConfig? WiFi { get; set; }
    public CellularConfig? Cellular { get; set; }
    public string BackendUrl { get; set; } = string.Empty;
    public int HeartbeatIntervalSeconds { get; set; } = 30;
    public int TimeoutSeconds { get; set; } = 30;
    public bool UseProxy { get; set; } = false;
    public ProxyConfig? Proxy { get; set; }
}

public class WiFiConfig
{
    public string SSID { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string SecurityType { get; set; } = "WPA2";
    public bool Hidden { get; set; } = false;
}

public class CellularConfig
{
    public string APN { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string NetworkType { get; set; } = "4G";
}

public class ProxyConfig
{
    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 8080;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class AlertConfig
{
    public bool EnableAlerts { get; set; } = true;
    public List<AlertRule> AlertRules { get; set; } = new();
    public NotificationConfig Notifications { get; set; } = new();
    public int AlertCooldownMinutes { get; set; } = 15;
}

public class AlertRule
{
    public string RuleId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Condition { get; set; } = string.Empty; // JSON condition
    public string Severity { get; set; } = "medium"; // low, medium, high, critical
    public bool IsEnabled { get; set; } = true;
    public List<string> NotificationChannels { get; set; } = new();
}

public class NotificationConfig
{
    public EmailConfig? Email { get; set; }
    public SmsConfig? SMS { get; set; }
    public WebhookConfig? Webhook { get; set; }
    public bool NotifyOnOffline { get; set; } = true;
    public bool NotifyOnMaintenance { get; set; } = true;
    public bool NotifyOnError { get; set; } = true;
}

public class EmailConfig
{
    public string SmtpServer { get; set; } = string.Empty;
    public int SmtpPort { get; set; } = 587;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public List<string> Recipients { get; set; } = new();
}

public class SmsConfig
{
    public string Provider { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
    public List<string> PhoneNumbers { get; set; } = new();
}

public class WebhookConfig
{
    public string Url { get; set; } = string.Empty;
    public string Secret { get; set; } = string.Empty;
    public Dictionary<string, string> Headers { get; set; } = new();
}

public class MaintenanceConfig
{
    public bool AutoScheduleMaintenance { get; set; } = true;
    public int MaintenanceIntervalDays { get; set; } = 90;
    public TimeOnly PreferredMaintenanceTime { get; set; } = new(2, 0);
    public List<DayOfWeek> MaintenanceDays { get; set; } = new() { DayOfWeek.Sunday };
    public bool NotifyBeforeMaintenance { get; set; } = true;
    public int NotificationHours { get; set; } = 24;
    public Dictionary<string, MaintenanceTask> ScheduledTasks { get; set; } = new();
}

public class MaintenanceTask
{
    public string TaskId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int IntervalDays { get; set; } = 30;
    public DateTime? LastPerformed { get; set; }
    public DateTime? NextDue { get; set; }
    public bool IsEnabled { get; set; } = true;
}

public class PaymentConfig
{
    public List<string> AcceptedPaymentMethods { get; set; } = new() { "credit_card", "debit_card" };
    public bool RequirePaymentAuthorization { get; set; } = true;
    public decimal MaxTransactionAmount { get; set; } = 200.00m;
    public string PaymentProcessor { get; set; } = string.Empty;
    public Dictionary<string, string> ProcessorSettings { get; set; } = new();
}

public class DisplayConfig
{
    public string Language { get; set; } = "en";
    public List<string> SupportedLanguages { get; set; } = new() { "en", "es", "fr" };
    public string Theme { get; set; } = "default";
    public int ScreenBrightnessPercent { get; set; } = 80;
    public int ScreenTimeoutMinutes { get; set; } = 5;
    public bool ShowPricing { get; set; } = true;
    public bool ShowWaitTimes { get; set; } = true;
    public Dictionary<string, string> CustomMessages { get; set; } = new();
}

public class StationConfigurationUpdateRequest
{
    public OperationalConfig? Operational { get; set; }
    public ChargingConfig? Charging { get; set; }
    public SecurityConfig? Security { get; set; }
    public NetworkConfig? Network { get; set; }
    public AlertConfig? Alerts { get; set; }
    public MaintenanceConfig? Maintenance { get; set; }
    public PaymentConfig? Payment { get; set; }
    public DisplayConfig? Display { get; set; }
    public Dictionary<string, object>? CustomSettings { get; set; }
}

public class ConfigurationTemplate
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty; // basic, advanced, custom
    public StationConfiguration Configuration { get; set; } = new();
    public List<string> ApplicableStationTypes { get; set; } = new();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
}

public class ConfigurationBackup
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string StationId { get; set; } = string.Empty;
    public StationConfiguration Configuration { get; set; } = new();
    public string BackupName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedBy { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class ConfigurationDiff
{
    public string PropertyPath { get; set; } = string.Empty;
    public object? Station1Value { get; set; }
    public object? Station2Value { get; set; }
    public string DifferenceType { get; set; } = string.Empty; // added, removed, modified
}