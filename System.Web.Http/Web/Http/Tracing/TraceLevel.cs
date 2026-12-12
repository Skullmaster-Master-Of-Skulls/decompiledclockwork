using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Specifies an enumeration of tracing level.</summary>
	// Token: 0x02000158 RID: 344
	public enum TraceLevel
	{
		/// <summary>Tracing is disabled.</summary>
		// Token: 0x0400027B RID: 635
		Off,
		/// <summary>Trace level for debugging traces.</summary>
		// Token: 0x0400027C RID: 636
		Debug,
		/// <summary>Trace level for informational traces.</summary>
		// Token: 0x0400027D RID: 637
		Info,
		/// <summary>Trace level for warning traces.</summary>
		// Token: 0x0400027E RID: 638
		Warn,
		/// <summary>Trace level for error traces.</summary>
		// Token: 0x0400027F RID: 639
		Error,
		/// <summary>Trace level for fatal traces.</summary>
		// Token: 0x04000280 RID: 640
		Fatal
	}
}
