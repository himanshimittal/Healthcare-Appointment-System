using System;
using System.Threading.Tasks;
using HealthcareSystem.Application.Interfaces;

namespace HealthcareSystem.Infrastructure.BackgroundJobs;

public class NotificationJob
{
    private readonly INotificationService _notificationService;

    public NotificationJob(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task SendAppointmentConfirmation(Guid appointmentId)
    {
        await _notificationService.SendAppointmentConfirmation(appointmentId);
    }

    public async Task SendAppointmentReminder(Guid appointmentId)
    {
        await _notificationService.SendAppointmentReminder(appointmentId);
    }
}