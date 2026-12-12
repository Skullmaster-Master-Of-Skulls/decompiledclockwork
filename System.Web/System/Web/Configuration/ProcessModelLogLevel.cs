using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the event types to be logged to the event log.</summary>
	// Token: 0x0200072D RID: 1837
	public enum ProcessModelLogLevel
	{
		/// <summary>Specifies that no events are logged. This field is constant.</summary>
		// Token: 0x04002F03 RID: 12035
		None,
		/// <summary>Specifies that all process events are logged. This field is constant.</summary>
		// Token: 0x04002F04 RID: 12036
		All,
		/// <summary>Specifies that only unexpected shutdowns, memory-limit shutdowns, and deadlock shutdowns are logged. This field is constant.</summary>
		// Token: 0x04002F05 RID: 12037
		Errors
	}
}
