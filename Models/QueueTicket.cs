namespace HospitalQueueSystem.Models;

public class QueueTicket
{
    public int Id { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty; // New field
    public string TokenNumber { get; set; } = string.Empty;
    public string Status { get; set; } = "Waiting";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

