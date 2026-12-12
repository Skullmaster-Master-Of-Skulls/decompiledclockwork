using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// ITraceListener handles message tracing.
	/// </summary>
	// Token: 0x0200026C RID: 620
	public interface ITraceListener
	{
		/// <summary>
		/// Handles a trace message
		/// </summary>
		/// <param name="traceType">Type of trace message.</param>
		/// <param name="traceMessage">The trace message.</param>
		// Token: 0x060015D9 RID: 5593
		void Trace(string traceType, string traceMessage);
	}
}
