using System;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Web.Util;

namespace System.Web.Management
{
	/// <summary>Implements an event provider that sends ASP.NET health-monitoring events as trace messages.</summary>
	// Token: 0x020001A2 RID: 418
	public sealed class TraceWebEventProvider : WebEventProvider, IInternalWebEventProvider
	{
		// Token: 0x060015FA RID: 5626 RVA: 0x0003C6B1 File Offset: 0x0003A8B1
		internal TraceWebEventProvider()
		{
		}

		/// <summary>Sets the initial values for this object.</summary>
		/// <param name="name">The name used in the configuration file to identify this provider.</param>
		/// <param name="config">A <see cref="T:System.Collections.Specialized.NameValueCollection" /> that specifies the attributes assigned for this provider in the configuration file.</param>
		// Token: 0x060015FB RID: 5627 RVA: 0x0003CECC File Offset: 0x0003B0CC
		public override void Initialize(string name, NameValueCollection config)
		{
			base.Initialize(name, config);
			ProviderUtil.CheckUnrecognizedAttributes(config, name);
		}

		/// <summary>Processes the event passed to the provider.</summary>
		/// <param name="eventRaised">The <see cref="T:System.Web.Management.WebBaseEvent" /> object to process.</param>
		// Token: 0x060015FC RID: 5628 RVA: 0x00043C0C File Offset: 0x00041E0C
		public override void ProcessEvent(WebBaseEvent eventRaised)
		{
			if (eventRaised is WebBaseErrorEvent)
			{
				Trace.TraceError(eventRaised.ToString());
				return;
			}
			Trace.TraceInformation(eventRaised.ToString());
		}

		/// <summary>Removes all events from the provider's buffer.</summary>
		// Token: 0x060015FD RID: 5629 RVA: 0x00006164 File Offset: 0x00004364
		public override void Flush()
		{
		}

		/// <summary>Performs tasks associated with shutting down the provider.</summary>
		// Token: 0x060015FE RID: 5630 RVA: 0x00006164 File Offset: 0x00004364
		public override void Shutdown()
		{
		}
	}
}
