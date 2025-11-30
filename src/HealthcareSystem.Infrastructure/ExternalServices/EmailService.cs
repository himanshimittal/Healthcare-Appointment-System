using System.Threading.Tasks;

namespace HealthcareSystem.Infrastructure.ExternalServices;

public class EmailService
{
	public async Task SendAsync(string message)
	{
		// TODO: Integrate real email provider. For now log or simulate.
		await Task.Run(() => System.Console.WriteLine($"[Email] {message}"));
	}
}

