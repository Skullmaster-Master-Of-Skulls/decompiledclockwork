using System;

namespace System.Data
{
	/// <summary>Describes the current state of the connection to a data source.</summary>
	// Token: 0x0200009C RID: 156
	[Flags]
	public enum ConnectionState
	{
		/// <summary>The connection is closed.</summary>
		// Token: 0x040002D7 RID: 727
		Closed = 0,
		/// <summary>The connection is open.</summary>
		// Token: 0x040002D8 RID: 728
		Open = 1,
		/// <summary>The connection object is connecting to the data source.</summary>
		// Token: 0x040002D9 RID: 729
		Connecting = 2,
		/// <summary>The connection object is executing a command. (This value is reserved for future versions of the product.)</summary>
		// Token: 0x040002DA RID: 730
		Executing = 4,
		/// <summary>The connection object is retrieving data. (This value is reserved for future versions of the product.)</summary>
		// Token: 0x040002DB RID: 731
		Fetching = 8,
		/// <summary>The connection to the data source is broken. This can occur only after the connection has been opened. A connection in this state may be closed and then re-opened. (This value is reserved for future versions of the product.)</summary>
		// Token: 0x040002DC RID: 732
		Broken = 16
	}
}
