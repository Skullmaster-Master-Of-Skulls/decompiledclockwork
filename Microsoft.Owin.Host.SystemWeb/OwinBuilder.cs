using System;
using System.Collections.Generic;
using System.Configuration;
using System.Threading.Tasks;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;
using Owin;
using Owin.Loader;

namespace Microsoft.Owin.Host.SystemWeb
{
	// Token: 0x02000029 RID: 41
	internal static class OwinBuilder
	{
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000B1E0 File Offset: 0x000093E0
		internal static bool IsAutomaticAppStartupEnabled
		{
			get
			{
				string text = ConfigurationManager.AppSettings["owin:AutomaticAppStartup"];
				return string.IsNullOrWhiteSpace(text) || string.Equals("true", text, StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000B214 File Offset: 0x00009414
		internal static Action<IAppBuilder> GetAppStartup()
		{
			string text = ConfigurationManager.AppSettings["owin:AppStartup"];
			DefaultLoader defaultLoader = new DefaultLoader(new ReferencedAssembliesWrapper());
			IList<string> list = new List<string>();
			Action<IAppBuilder> action = defaultLoader.Load(text ?? string.Empty, list);
			if (action == null)
			{
				throw new EntryPointNotFoundException(string.Concat(new string[]
				{
					Resources.Exception_AppLoderFailure,
					Environment.NewLine,
					" - ",
					string.Join(Environment.NewLine + " - ", list),
					OwinBuilder.IsAutomaticAppStartupEnabled ? (Environment.NewLine + Resources.Exception_HowToDisableAutoAppStartup) : string.Empty,
					Environment.NewLine,
					Resources.Exception_HowToSpecifyAppStartup
				}));
			}
			return action;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000B2D4 File Offset: 0x000094D4
		internal static OwinAppContext Build()
		{
			Action<IAppBuilder> appStartup = OwinBuilder.GetAppStartup();
			return OwinBuilder.Build(appStartup);
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000B318 File Offset: 0x00009518
		internal static OwinAppContext Build(Func<IDictionary<string, object>, Task> app)
		{
			return OwinBuilder.Build(delegate(IAppBuilder builder)
			{
				builder.Use(new Func<object, object>((object _) => app), new object[0]);
			});
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000B344 File Offset: 0x00009544
		internal static OwinAppContext Build(Action<IAppBuilder> startup)
		{
			if (startup == null)
			{
				throw new ArgumentNullException("startup");
			}
			OwinAppContext owinAppContext = new OwinAppContext();
			owinAppContext.Initialize(startup);
			return owinAppContext;
		}
	}
}
