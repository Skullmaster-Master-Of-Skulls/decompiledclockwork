using System;
using System.Collections.Specialized;
using System.Web.Hosting;
using System.Web.Util;

namespace System.Web.Management
{
	/// <summary>Represents an event provider that routes ASP.NET tracing events to the IIS 7.0 infrastructure.</summary>
	// Token: 0x02000170 RID: 368
	public sealed class IisTraceWebEventProvider : WebEventProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.IisTraceWebEventProvider" /> class.</summary>
		// Token: 0x06001473 RID: 5235 RVA: 0x0003CE8C File Offset: 0x0003B08C
		public IisTraceWebEventProvider()
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null && !HttpRuntime.UseIntegratedPipeline && !(httpContext.WorkerRequest is ISAPIWorkerRequestInProcForIIS7))
			{
				throw new PlatformNotSupportedException(SR.GetString("Requires_Iis_7"));
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Management.IisTraceWebEventProvider" /> with the data that is necessary to process events.</summary>
		/// <param name="name">The name of the provider as specified in the configuration system.</param>
		/// <param name="config">A collection that contains the initialization values that are specified in the configuration system.</param>
		// Token: 0x06001474 RID: 5236 RVA: 0x0003CECC File Offset: 0x0003B0CC
		public override void Initialize(string name, NameValueCollection config)
		{
			base.Initialize(name, config);
			ProviderUtil.CheckUnrecognizedAttributes(config, name);
		}

		/// <summary>Processes the event that was passed to the provider.</summary>
		/// <param name="eventRaised">The object to process.</param>
		// Token: 0x06001475 RID: 5237 RVA: 0x0003CEE0 File Offset: 0x0003B0E0
		public override void ProcessEvent(WebBaseEvent eventRaised)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				httpContext.WorkerRequest.RaiseTraceEvent(eventRaised);
			}
		}

		/// <summary>Moves the events from the provider's buffer into the event log.</summary>
		// Token: 0x06001476 RID: 5238 RVA: 0x00006164 File Offset: 0x00004364
		public override void Flush()
		{
		}

		/// <summary>Performs tasks that are associated with shutting down the provider.</summary>
		// Token: 0x06001477 RID: 5239 RVA: 0x00006164 File Offset: 0x00004364
		public override void Shutdown()
		{
		}
	}
}
