using System;

namespace Renci.SshNet
{
	/// <summary>
	/// Supports port forwarding functionality.
	/// </summary>
	// Token: 0x02000012 RID: 18
	public interface IForwardedPort
	{
		/// <summary>
		/// The <see cref="E:Renci.SshNet.IForwardedPort.Closing" /> event occurs as the forwarded port is being stopped.
		/// </summary>
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000C4 RID: 196
		// (remove) Token: 0x060000C5 RID: 197
		event EventHandler Closing;
	}
}
