using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	/// <summary>Identifies the type of event that has caused the trace.</summary>
	// Token: 0x020004AD RID: 1197
	public enum TraceEventType
	{
		/// <summary>Fatal error or application crash.</summary>
		// Token: 0x040026B7 RID: 9911
		Critical = 1,
		/// <summary>Recoverable error.</summary>
		// Token: 0x040026B8 RID: 9912
		Error,
		/// <summary>Noncritical problem.</summary>
		// Token: 0x040026B9 RID: 9913
		Warning = 4,
		/// <summary>Informational message.</summary>
		// Token: 0x040026BA RID: 9914
		Information = 8,
		/// <summary>Debugging trace.</summary>
		// Token: 0x040026BB RID: 9915
		Verbose = 16,
		/// <summary>Starting of a logical operation.</summary>
		// Token: 0x040026BC RID: 9916
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Start = 256,
		/// <summary>Stopping of a logical operation.</summary>
		// Token: 0x040026BD RID: 9917
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Stop = 512,
		/// <summary>Suspension of a logical operation.</summary>
		// Token: 0x040026BE RID: 9918
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Suspend = 1024,
		/// <summary>Resumption of a logical operation.</summary>
		// Token: 0x040026BF RID: 9919
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Resume = 2048,
		/// <summary>Changing of correlation identity.</summary>
		// Token: 0x040026C0 RID: 9920
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		Transfer = 4096
	}
}
