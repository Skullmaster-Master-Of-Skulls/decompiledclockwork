using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Represents a performance tracing class to log method entry/exit and duration.</summary>
	// Token: 0x02000152 RID: 338
	public interface ITraceManager
	{
		/// <summary>Initializes the <see cref="T:System.Web.Http.Tracing.ITraceManager" /> class with a specified configuration.</summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x06000871 RID: 2161
		void Initialize(HttpConfiguration configuration);
	}
}
