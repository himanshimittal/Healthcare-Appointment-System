using System;
using System.Threading.Tasks;

namespace HealthcareSystem.Application.Interfaces;

public interface INotificationService
{
	Task SendAppointmentConfirmation(Guid appointmentId);
	Task SendAppointmentReminder(Guid appointmentId);
}

