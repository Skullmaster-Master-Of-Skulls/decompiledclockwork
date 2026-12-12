using System;

namespace System.Net.WebSockets
{
	/// <summary>Indicates the message type.</summary>
	// Token: 0x02000239 RID: 569
	public enum WebSocketMessageType
	{
		/// <summary>The message is clear text.</summary>
		// Token: 0x040016AF RID: 5807
		Text,
		/// <summary>The message is in binary format.</summary>
		// Token: 0x040016B0 RID: 5808
		Binary,
		/// <summary>A receive has completed because a close message was received.</summary>
		// Token: 0x040016B1 RID: 5809
		Close
	}
}
