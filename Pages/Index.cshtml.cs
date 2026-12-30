using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.SignalR;
using HospitalQueueSystem.Models;
using HospitalQueueSystem.Hubs;

namespace HospitalQueueSystem.Pages;

public class IndexModel : PageModel
{
    private readonly QueueDbContext _context;
    private readonly IHubContext<QueueHub> _hubContext;

    public IndexModel(QueueDbContext context, IHubContext<QueueHub> hubContext)
    {
        _context = context;
        _hubContext = hubContext;
    }

    [BindProperty]
    public string PatientName { get; set; } = string.Empty;

    [BindProperty]
    public string Department { get; set; } = string.Empty;

    [BindProperty]
    public string DoctorName { get; set; } = string.Empty;

    public string? GeneratedToken { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(PatientName) || 
            string.IsNullOrWhiteSpace(Department) || 
            string.IsNullOrWhiteSpace(DoctorName))
        {
            return Page();
        }

        var countToday = _context.QueueTickets
            .Count(t => t.Department == Department && t.CreatedAt.Date == DateTime.Now.Date);

        var token = $"{Department.Substring(0, 1).ToUpper()}-{(countToday + 1):D3}";

        var ticket = new QueueTicket
        {
            PatientName = PatientName,
            Department = Department,
            DoctorName = DoctorName,
            TokenNumber = token,
            Status = "Waiting",
            CreatedAt = DateTime.Now
        };

        _context.QueueTickets.Add(ticket);
        await _context.SaveChangesAsync();

        GeneratedToken = token;

        await _hubContext.Clients.All.SendAsync("TicketAdded", token, Department, DoctorName);

        return Page();
    }
}
