using System.Threading.Tasks;

namespace HealthcareSystem.Infrastructure.ExternalServices;

public class SmsService
{
	public async Task SendAsync(string message)
	{
		// TODO: Integrate real SMS provider. For now log or simulate.
		await Task.Run(() => System.Console.WriteLine($"[SMS] {message}"));
	}
}

