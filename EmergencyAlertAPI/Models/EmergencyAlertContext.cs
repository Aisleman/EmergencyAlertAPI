using Microsoft.EntityFrameworkCore;

namespace EmergencyAlertAPI.Models;

public class EmergencyAlertContext (DbContextOptions<EmergencyAlertContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; } = null!;
    
    public DbSet<EmergencyAlert> EmergencyAlerts { get; set; } = null!;
    
    public DbSet<TrustedContact> TrustedContacts { get; set; } = null!;
    
    public DbSet<AlertConfiguration> AlertConfigurations { get; set; } = null!;
    
    public DbSet<NotificationLog> NotificationLogs { get; set; } = null!;
}