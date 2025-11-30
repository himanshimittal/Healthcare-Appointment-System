using System;
using System.Threading.Tasks;
using HealthcareSystem.Application.Interfaces;
using HealthcareSystem.Infrastructure.ExternalServices;

namespace HealthcareSystem.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly EmailService _email;
    private readonly SmsService _sms;

    public NotificationService(EmailService email, SmsService sms)
    {
        _email = email;
        _sms = sms;
    }

    public async Task SendAppointmentConfirmation(Guid appointmentId)
    {
        // TODO: fetch appointment details and send via email/sms
        await _email.SendAsync($"Appointment {appointmentId} confirmed");
        await _sms.SendAsync($"Appointment {appointmentId} confirmed");
    }

    public async Task SendAppointmentReminder(Guid appointmentId)
    {
        await _email.SendAsync($"Reminder for appointment {appointmentId}");
        await _sms.SendAsync($"Reminder for appointment {appointmentId}");
    }
}
