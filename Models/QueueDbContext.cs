using Microsoft.EntityFrameworkCore;

namespace HospitalQueueSystem.Models;

public class QueueDbContext : DbContext
{
    public QueueDbContext(DbContextOptions<QueueDbContext> options) : base(options) { }

    public DbSet<QueueTicket> QueueTickets => Set<QueueTicket>();
}
