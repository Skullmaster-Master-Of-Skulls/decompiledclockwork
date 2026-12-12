using System;

namespace System.Net.Sockets
{
	/// <summary>Specifies socket send and receive behaviors.</summary>
	// Token: 0x0200037E RID: 894
	[Flags]
	public enum SocketFlags
	{
		/// <summary>Use no flags for this call.</summary>
		// Token: 0x04001ED7 RID: 7895
		None = 0,
		/// <summary>Process out-of-band data.</summary>
		// Token: 0x04001ED8 RID: 7896
		OutOfBand = 1,
		/// <summary>Peek at the incoming message.</summary>
		// Token: 0x04001ED9 RID: 7897
		Peek = 2,
		/// <summary>Send without using routing tables.</summary>
		// Token: 0x04001EDA RID: 7898
		DontRoute = 4,
		/// <summary>Provides a standard value for the number of WSABUF structures that are used to send and receive data. This value is not used or supported on .NET Framework 4.5.</summary>
		// Token: 0x04001EDB RID: 7899
		MaxIOVectorLength = 16,
		/// <summary>The message was too large to fit into the specified buffer and was truncated.</summary>
		// Token: 0x04001EDC RID: 7900
		Truncated = 256,
		/// <summary>Indicates that the control data did not fit into an internal 64-KB buffer and was truncated.</summary>
		// Token: 0x04001EDD RID: 7901
		ControlDataTruncated = 512,
		/// <summary>Indicates a broadcast packet.</summary>
		// Token: 0x04001EDE RID: 7902
		Broadcast = 1024,
		/// <summary>Indicates a multicast packet.</summary>
		// Token: 0x04001EDF RID: 7903
		Multicast = 2048,
		/// <summary>Partial send or receive for message.</summary>
		// Token: 0x04001EE0 RID: 7904
		Partial = 32768
	}
}
