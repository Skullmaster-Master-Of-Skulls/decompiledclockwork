using System;

namespace System.Configuration.Internal
{
	/// <summary>Represents a method for hosts to call when a monitored stream has changed.</summary>
	/// <param name="streamName">The name of the <see cref="T:System.IO.Stream" /> object performing I/O tasks on the configuration file.</param>
	// Token: 0x020000BF RID: 191
	// (Invoke) Token: 0x060007A2 RID: 1954
	public delegate void StreamChangeCallback(string streamName);
}
