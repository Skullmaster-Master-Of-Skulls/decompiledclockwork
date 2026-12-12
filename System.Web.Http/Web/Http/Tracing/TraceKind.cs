using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Specifies the kind of tracing operation.</summary>
	// Token: 0x02000157 RID: 343
	public enum TraceKind
	{
		/// <summary>Single trace, not part of a Begin/End trace pair.</summary>
		// Token: 0x04000277 RID: 631
		Trace,
		/// <summary>Trace marking the beginning of some operation.</summary>
		// Token: 0x04000278 RID: 632
		Begin,
		/// <summary>Trace marking the end of some operation.</summary>
		// Token: 0x04000279 RID: 633
		End
	}
}
