using System;
using System.ComponentModel;
using System.Web.WebPages;
using System.Web.WebPages.Razor;
using System.Web.WebPages.Scope;

namespace System.Web.Mvc
{
	/// <summary>Provides a registration point for ASP.NET Razor pre-application start code.</summary>
	// Token: 0x020000D2 RID: 210
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class PreApplicationStartCode
	{
		/// <summary>Registers Razor pre-application start code.</summary>
		// Token: 0x06000567 RID: 1383 RVA: 0x0000F1F6 File Offset: 0x0000D3F6
		public static void Start()
		{
			if (global::System.Web.Mvc.PreApplicationStartCode._startWasCalled)
			{
				return;
			}
			global::System.Web.Mvc.PreApplicationStartCode._startWasCalled = true;
			global::System.Web.WebPages.Razor.PreApplicationStartCode.Start();
			global::System.Web.WebPages.PreApplicationStartCode.Start();
			ViewContext.GlobalScopeThunk = () => ScopeStorage.CurrentScope;
		}

		// Token: 0x0400017F RID: 383
		private static bool _startWasCalled;
	}
}
