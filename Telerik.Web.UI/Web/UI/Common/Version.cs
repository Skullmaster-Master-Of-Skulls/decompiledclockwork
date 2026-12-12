using System;
using System.Reflection;

namespace Telerik.Web.UI.Common
{
	/// <summary>
	/// Contains information about the version of Telerik.Web.UI
	/// </summary>
	// Token: 0x020001D4 RID: 468
	public static class Version
	{
		/// <summary>
		/// Provides information on which is the current version of Telerik.Web.UI
		/// </summary>
		/// <returns>Returns the current version as a string - e.g. 2013.3.1015</returns>
		// Token: 0x060010ED RID: 4333 RVA: 0x0003E589 File Offset: 0x0003C789
		public static string GetVersion()
		{
			return Version.version;
		}

		// Token: 0x040004D2 RID: 1234
		private static readonly string version = Assembly.GetAssembly(typeof(RadWebControl)).GetName().Version.ToString();
	}
}
