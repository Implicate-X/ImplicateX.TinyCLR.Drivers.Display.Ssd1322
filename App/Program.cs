using ImplicateX.TinyCLR.Drivers.Display;
using System.Threading;

internal class Program
{
	private static void Main()
	{
		_ = new Board();

		Thread.Sleep( Timeout.Infinite );
	}
}
