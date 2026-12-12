using System;
using System.ComponentModel;
using System.Web;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb
{
	/// <summary>
	/// Registers the OWIN request processing module at application startup.
	/// </summary>
	// Token: 0x02000031 RID: 49
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class PreApplicationStart
	{
		/// <summary>
		/// Registers the OWIN request processing module.
		/// </summary>
		// Token: 0x06000212 RID: 530 RVA: 0x0000BED0 File Offset: 0x0000A0D0
		public static void Initialize()
		{
			try
			{
				if (OwinBuilder.IsAutomaticAppStartupEnabled)
				{
					HttpApplication.RegisterModule(typeof(OwinHttpModule));
				}
			}
			catch (Exception ex)
			{
				ITrace trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.PreApplicationStart");
				trace.WriteError(Resources.Trace_RegisterModuleException, ex);
				throw;
			}
		}

		// Token: 0x040000DA RID: 218
		private const string TraceName = "Microsoft.Owin.Host.SystemWeb.PreApplicationStart";
	}
}
