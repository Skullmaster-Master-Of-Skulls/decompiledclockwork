using System;

namespace System.Web.Configuration
{
	/// <summary>Supplies current context information to configuration-section handlers in ASP.NET applications.</summary>
	// Token: 0x020006F5 RID: 1781
	public class HttpConfigurationContext
	{
		/// <summary>Gets the virtual path to the Web.config configuration file.</summary>
		/// <returns>The virtual path to the Web.config file. <see langword="Null" /> when evaluating Machine.config; an empty string ("") when evaluating the root Web.config file for the site.</returns>
		// Token: 0x170018CE RID: 6350
		// (get) Token: 0x060055F9 RID: 22009 RVA: 0x0012D804 File Offset: 0x0012BA04
		public string VirtualPath
		{
			get
			{
				return this.vpath;
			}
		}

		// Token: 0x060055FA RID: 22010 RVA: 0x0012D80C File Offset: 0x0012BA0C
		internal HttpConfigurationContext(string vpath)
		{
			this.vpath = vpath;
		}

		// Token: 0x04002DA8 RID: 11688
		private string vpath;
	}
}
