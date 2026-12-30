using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using HospitalQueueSystem.Models;
using HospitalQueueSystem.Hubs;

namespace HospitalQueueSystem.Pages;

public class DoctorModel : PageModel
{
    private readonly QueueDbContext _context;
    private readonly IHubContext<QueueHub> _hubContext;

    public DoctorModel(QueueDbContext context, IHubContext<QueueHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [BindProperty(SupportsGet = true)]
    public string? Doctor { get; set; }

    public List<QueueTicket> Tickets { get; set; } = new();

    public async Task OnGetAsync()
    {
        var query = _context.QueueTickets
            .Where(t => t.Status != "Completed");

        if (!string.IsNullOrEmpty(Doctor))
        {
            query = query.Where(t => t.DoctorName == Doctor);
        }

        Tickets = await query.OrderBy(t => t.CreatedAt).ToListAsync();
    }

    public async Task<IActionResult> OnPostCallAsync(int id)
    {
        var ticket = await _context.QueueTickets.FindAsync(id);
        if (ticket != null)
        {
            ticket.Status = "Called";
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("PatientCalled", ticket.TokenNumber, ticket.Department, ticket.DoctorName);
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostCompleteAsync(int id)
    {
        var ticket = await _context.QueueTickets.FindAsync(id);
        if (ticket != null)
        {
            ticket.Status = "Completed";
            await _context.SaveChangesAsync();
        }
        return RedirectToPage();
    }
}
