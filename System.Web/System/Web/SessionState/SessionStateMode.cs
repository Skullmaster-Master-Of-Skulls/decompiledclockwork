using System;

namespace System.Web.SessionState
{
	/// <summary>Specifies the session-state mode.</summary>
	// Token: 0x0200012A RID: 298
	public enum SessionStateMode
	{
		/// <summary>Session state is disabled.</summary>
		// Token: 0x04001417 RID: 5143
		Off,
		/// <summary>Session state is in process with an ASP.NET worker process.</summary>
		// Token: 0x04001418 RID: 5144
		InProc,
		/// <summary>Session state is using the out-of-process ASP.NET State Service to store state information.</summary>
		// Token: 0x04001419 RID: 5145
		StateServer,
		/// <summary>Session state is using an out-of-process SQL Server database to store state information.</summary>
		// Token: 0x0400141A RID: 5146
		SQLServer,
		/// <summary>Session state is using a custom data store to store session-state information.</summary>
		// Token: 0x0400141B RID: 5147
		Custom
	}
}
