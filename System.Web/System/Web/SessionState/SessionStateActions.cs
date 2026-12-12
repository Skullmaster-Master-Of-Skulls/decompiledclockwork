using System;

namespace System.Web.SessionState
{
	/// <summary>Identifies whether a session item from a data store is for a session that requires initialization.</summary>
	// Token: 0x02000122 RID: 290
	[Flags]
	public enum SessionStateActions
	{
		/// <summary>No initialization actions need to be performed by the calling code.</summary>
		// Token: 0x040013EA RID: 5098
		None = 0,
		/// <summary>The session item from the data store is for a session that requires initialization.</summary>
		// Token: 0x040013EB RID: 5099
		InitializeItem = 1
	}
}
