using Microsoft.EntityFrameworkCore;
using AdminPanel.Data;
using AdminPanel.Models;
using System.Text.Json;

namespace AdminPanel.Services;

public class StationConfigService : IStationConfigService
{
    private readonly AdminPanelDbContext _context;
    private readonly ILogger<StationConfigService> _logger;

    public StationConfigService(AdminPanelDbContext context, ILogger<StationConfigService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<StationConfiguration> GetStationConfigurationAsync(string stationId)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
        if (station == null)
        {
            throw new ArgumentException($"Station with ID {stationId} not found");
        }

        // In a real implementation, configurations would be stored in a separate table
        // For now, we'll generate a default configuration based on station data
        return GenerateDefaultConfiguration(station);
    }

    public async Task<StationConfiguration> UpdateStationConfigurationAsync(string stationId, StationConfigurationUpdateRequest request)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
        if (station == null)
        {
            throw new ArgumentException($"Station with ID {stationId} not found");
        }

        var currentConfig = GenerateDefaultConfiguration(station);

        // Update configuration with provided values
        if (request.Operational != null)
            currentConfig.Operational = request.Operational;
        
        if (request.Charging != null)
            currentConfig.Charging = request.Charging;
        
        if (request.Security != null)
            currentConfig.Security = request.Security;
        
        if (request.Network != null)
            currentConfig.Network = request.Network;
        
        if (request.Alerts != null)
            currentConfig.Alerts = request.Alerts;
        
        if (request.Maintenance != null)
            currentConfig.Maintenance = request.Maintenance;
        
        if (request.Payment != null)
            currentConfig.Payment = request.Payment;
        
        if (request.Display != null)
            currentConfig.Display = request.Display;
        
        if (request.CustomSettings != null)
            currentConfig.CustomSettings = request.CustomSettings;

        currentConfig.LastUpdated = DateTime.UtcNow;
        currentConfig.ConfigVersion += 1;

        // In a real implementation, save to configuration table
        station.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Configuration updated for station {StationId}, version {Version}", stationId, currentConfig.ConfigVersion);
        
        return currentConfig;
    }

    public async Task<List<ConfigurationTemplate>> GetConfigurationTemplatesAsync()
    {
        // In a real implementation, these would be stored in the database
        return await Task.FromResult(GetBuiltInTemplates());
    }

    public async Task<StationConfiguration> ApplyConfigurationTemplateAsync(string stationId, string templateId)
    {
        var station = await _context.Stations.FirstOrDefaultAsync(s => s.Id == stationId);
        if (station == null)
        {
            throw new ArgumentException($"Station with ID {stationId} not found");
        }

        var templates = await GetConfigurationTemplatesAsync();
        var template = templates.FirstOrDefault(t => t.Id == templateId);
        if (template == null)
        {
            throw new ArgumentException($"Template with ID {templateId} not found");
        }

        var config = template.Configuration;
        config.StationId = stationId;
        config.StationName = station.Name;
        config.LastUpdated = DateTime.UtcNow;
        config.ConfigVersion += 1;

        // Apply template configuration
        station.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Template {TemplateId} applied to station {StationId}", templateId, stationId);
        
        return config;
    }

    public async Task<bool> ValidateConfigurationAsync(StationConfiguration config)
    {
        return await Task.Run(() =>
        {
            var validationErrors = new List<string>();

            // Validate operational config
            if (config.Operational.MaxSessionDuration <= 0)
                validationErrors.Add("Max session duration must be greater than 0");

            if (config.Operational.IdleTimeoutMinutes <= 0)
                validationErrors.Add("Idle timeout must be greater than 0");

            // Validate charging config
            if (config.Charging.MaxStationPowerKW <= 0)
                validationErrors.Add("Max station power must be greater than 0");

            foreach (var chargerConfig in config.Charging.ChargerConfigs.Values)
            {
                if (chargerConfig.MaxPowerKW < chargerConfig.MinPowerKW)
                    validationErrors.Add($"Charger {chargerConfig.ChargerId}: Max power must be >= min power");
            }

            // Validate pricing
            if (config.Charging.Pricing.EnergyPricePerKWh < 0)
                validationErrors.Add("Energy price cannot be negative");

            // Validate network config
            if (string.IsNullOrEmpty(config.Network.BackendUrl))
                validationErrors.Add("Backend URL is required");

            if (config.Network.HeartbeatIntervalSeconds <= 0)
                validationErrors.Add("Heartbeat interval must be greater than 0");

            // Validate security config
            if (config.Security.MaxFailedAttempts <= 0)
                validationErrors.Add("Max failed attempts must be greater than 0");

            if (validationErrors.Any())
            {
                _logger.LogWarning("Configuration validation failed: {Errors}", string.Join(", ", validationErrors));
                return false;
            }

            return true;
        });
    }

    public async Task<List<StationConfiguration>> BulkUpdateConfigurationAsync(List<string> stationIds, StationConfigurationUpdateRequest request)
    {
        var configurations = new List<StationConfiguration>();
        
        foreach (var stationId in stationIds)
        {
            try
            {
                var config = await UpdateStationConfigurationAsync(stationId, request);
                configurations.Add(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating configuration for station {StationId}", stationId);
            }
        }

        _logger.LogInformation("Bulk configuration update completed for {Count} stations", configurations.Count);
        return configurations;
    }

    public async Task<ConfigurationBackup> CreateConfigurationBackupAsync(string stationId)
    {
        var config = await GetStationConfigurationAsync(stationId);
        
        var backup = new ConfigurationBackup
        {
            StationId = stationId,
            Configuration = config,
            BackupName = $"Auto-backup {DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}",
            CreatedAt = DateTime.UtcNow
        };

        // In a real implementation, save backup to database
        _logger.LogInformation("Configuration backup created for station {StationId}, backup ID {BackupId}", stationId, backup.Id);
        
        return backup;
    }

    public async Task<StationConfiguration> RestoreConfigurationFromBackupAsync(string stationId, string backupId)
    {
        // In a real implementation, load backup from database
        // For now, return current configuration
        var config = await GetStationConfigurationAsync(stationId);
        config.LastUpdated = DateTime.UtcNow;
        config.ConfigVersion += 1;

        _logger.LogInformation("Configuration restored from backup {BackupId} for station {StationId}", backupId, stationId);
        
        return config;
    }

    public async Task<List<ConfigurationDiff>> CompareConfigurationsAsync(string stationId1, string stationId2)
    {
        var config1 = await GetStationConfigurationAsync(stationId1);
        var config2 = await GetStationConfigurationAsync(stationId2);

        var diffs = new List<ConfigurationDiff>();

        // Compare operational settings
        if (config1.Operational.TimeZone != config2.Operational.TimeZone)
        {
            diffs.Add(new ConfigurationDiff
            {
                PropertyPath = "Operational.TimeZone",
                Station1Value = config1.Operational.TimeZone,
                Station2Value = config2.Operational.TimeZone,
                DifferenceType = "modified"
            });
        }

        if (config1.Operational.MaxSessionDuration != config2.Operational.MaxSessionDuration)
        {
            diffs.Add(new ConfigurationDiff
            {
                PropertyPath = "Operational.MaxSessionDuration",
                Station1Value = config1.Operational.MaxSessionDuration,
                Station2Value = config2.Operational.MaxSessionDuration,
                DifferenceType = "modified"
            });
        }

        // Compare charging settings
        if (config1.Charging.MaxStationPowerKW != config2.Charging.MaxStationPowerKW)
        {
            diffs.Add(new ConfigurationDiff
            {
                PropertyPath = "Charging.MaxStationPowerKW",
                Station1Value = config1.Charging.MaxStationPowerKW,
                Station2Value = config2.Charging.MaxStationPowerKW,
                DifferenceType = "modified"
            });
        }

        // Compare pricing
        if (config1.Charging.Pricing.EnergyPricePerKWh != config2.Charging.Pricing.EnergyPricePerKWh)
        {
            diffs.Add(new ConfigurationDiff
            {
                PropertyPath = "Charging.Pricing.EnergyPricePerKWh",
                Station1Value = config1.Charging.Pricing.EnergyPricePerKWh,
                Station2Value = config2.Charging.Pricing.EnergyPricePerKWh,
                DifferenceType = "modified"
            });
        }

        _logger.LogInformation("Configuration comparison completed between stations {Station1} and {Station2}, found {DiffCount} differences", 
            stationId1, stationId2, diffs.Count);

        return diffs;
    }

    #region Private Helper Methods

    private static StationConfiguration GenerateDefaultConfiguration(Station station)
    {
        var config = new StationConfiguration
        {
            StationId = station.Id,
            StationName = station.Name,
            LastUpdated = DateTime.UtcNow
        };

        // Set up default operational config
        config.Operational.OperatingHours = station.Hours.ToDictionary(
            h => h.Key,
            h => new OperatingHours { Is24Hours = true }
        );

        // Set up default charging config based on station chargers
        config.Charging.ChargerConfigs = station.Chargers.ToDictionary(
            c => c.Id,
            c => new ChargerConfig
            {
                ChargerId = c.Id,
                MaxPowerKW = c.PowerKW,
                MinPowerKW = Math.Max(3, c.PowerKW / 10),
                IsEnabled = c.Status != "offline",
                SupportedConnectors = new List<string> { c.ConnectorType }
            }
        );

        config.Charging.MaxStationPowerKW = station.Chargers.Sum(c => c.PowerKW);

        // Set up default network config
        config.Network.BackendUrl = "https://api.ovolt.com";
        
        // Set up default maintenance config based on charger maintenance
        config.Maintenance.ScheduledTasks = station.Chargers.ToDictionary(
            c => c.Id,
            c => new MaintenanceTask
            {
                TaskId = $"maintenance-{c.Id}",
                Name = $"Charger {c.Id} Maintenance",
                Description = "Regular charger maintenance and inspection",
                IntervalDays = 90,
                LastPerformed = c.LastMaintenance,
                NextDue = c.LastMaintenance?.AddDays(90)
            }
        );

        return config;
    }

    private static List<ConfigurationTemplate> GetBuiltInTemplates()
    {
        return new List<ConfigurationTemplate>
        {
            new ConfigurationTemplate
            {
                Id = "basic-public",
                Name = "Basic Public Station",
                Description = "Standard configuration for public charging stations",
                Category = "basic",
                Configuration = new StationConfiguration
                {
                    Operational = new OperationalConfig
                    {
                        AutoStartCharging = true,
                        MaxSessionDuration = 240,
                        IdleTimeoutMinutes = 10,
                        AllowReservations = true,
                        MaxReservationDuration = 15
                    },
                    Charging = new ChargingConfig
                    {
                        DynamicPowerAllocation = true,
                        LoadBalancing = true,
                        Pricing = new PricingConfig
                        {
                            EnergyPricePerKWh = 0.35m,
                            TimePricePerMinute = 0.05m,
                            SessionFee = 1.00m
                        }
                    },
                    Security = new SecurityConfig
                    {
                        Authentication = new AuthenticationConfig
                        {
                            AllowedMethods = new List<string> { "rfid", "app", "credit_card" },
                            RequireAuthentication = true,
                            AllowAnonymousCharging = false
                        }
                    },
                    Payment = new PaymentConfig
                    {
                        AcceptedPaymentMethods = new List<string> { "credit_card", "debit_card" },
                        RequirePaymentAuthorization = true,
                        MaxTransactionAmount = 100.00m
                    }
                }
            },
            new ConfigurationTemplate
            {
                Id = "fleet-private",
                Name = "Private Fleet Station",
                Description = "Configuration for private fleet charging stations",
                Category = "advanced",
                Configuration = new StationConfiguration
                {
                    Operational = new OperationalConfig
                    {
                        AutoStartCharging = true,
                        MaxSessionDuration = 480,
                        IdleTimeoutMinutes = 30,
                        AllowReservations = true,
                        MaxReservationDuration = 60
                    },
                    Charging = new ChargingConfig
                    {
                        DynamicPowerAllocation = true,
                        LoadBalancing = true,
                        Pricing = new PricingConfig
                        {
                            EnergyPricePerKWh = 0.25m,
                            TimePricePerMinute = 0.0m,
                            SessionFee = 0.0m
                        }
                    },
                    Security = new SecurityConfig
                    {
                        Authentication = new AuthenticationConfig
                        {
                            AllowedMethods = new List<string> { "rfid", "app" },
                            RequireAuthentication = true,
                            AllowAnonymousCharging = false
                        },
                        AccessControl = new AccessControlConfig
                        {
                            RestrictByUserGroup = true,
                            AllowedUserGroups = new List<string> { "fleet_drivers", "maintenance" }
                        }
                    }
                }
            },
            new ConfigurationTemplate
            {
                Id = "highway-fast",
                Name = "Highway Fast Charging",
                Description = "High-power configuration for highway stations",
                Category = "advanced",
                Configuration = new StationConfiguration
                {
                    Operational = new OperationalConfig
                    {
                        AutoStartCharging = true,
                        MaxSessionDuration = 60,
                        IdleTimeoutMinutes = 5,
                        AllowReservations = false
                    },
                    Charging = new ChargingConfig
                    {
                        DynamicPowerAllocation = true,
                        LoadBalancing = true,
                        Pricing = new PricingConfig
                        {
                            EnergyPricePerKWh = 0.45m,
                            TimePricePerMinute = 0.10m,
                            SessionFee = 2.00m,
                            UseDynamicPricing = true
                        }
                    },
                    Payment = new PaymentConfig
                    {
                        AcceptedPaymentMethods = new List<string> { "credit_card", "debit_card", "contactless" },
                        RequirePaymentAuthorization = true,
                        MaxTransactionAmount = 200.00m
                    }
                }
            }
        };
    }

    #endregion
}