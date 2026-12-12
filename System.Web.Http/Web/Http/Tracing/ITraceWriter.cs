using System;
using System.Net.Http;

namespace System.Web.Http.Tracing
{
	/// <summary>Represents the trace writer.</summary>
	// Token: 0x02000153 RID: 339
	public interface ITraceWriter
	{
		/// <summary> Invokes the specified traceAction to allow setting values in a new <see cref="T:System.Web.Http.Tracing.TraceRecord" /> if and only if tracing is permitted at the given category and level. </summary>
		/// <param name="request">The current <see cref="T:System.Net.Http.HttpRequestMessage" />.   It may be null but doing so will prevent subsequent trace analysis  from correlating the trace to a particular request.</param>
		/// <param name="category">The logical category for the trace.  Users can define their own.</param>
		/// <param name="level">The <see cref="T:System.Web.Http.Tracing.TraceLevel" /> at which to write this trace.</param>
		/// <param name="traceAction">The action to invoke if tracing is enabled.  The caller is expected to fill in the fields of the given <see cref="T:System.Web.Http.Tracing.TraceRecord" /> in this action.</param>
		// Token: 0x06000872 RID: 2162
		void Trace(HttpRequestMessage request, string category, TraceLevel level, Action<TraceRecord> traceAction);
	}
}
