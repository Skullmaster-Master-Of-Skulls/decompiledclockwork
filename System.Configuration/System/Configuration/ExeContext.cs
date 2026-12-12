using System;

namespace System.Configuration
{
	/// <summary>Manages the path context for the current application. This class cannot be inherited.</summary>
	// Token: 0x0200005D RID: 93
	public sealed class ExeContext
	{
		// Token: 0x0600039A RID: 922 RVA: 0x0001386A File Offset: 0x00011A6A
		internal ExeContext(ConfigurationUserLevel userContext, string exePath)
		{
			this._userContext = userContext;
			this._exePath = exePath;
		}

		/// <summary>Gets an object representing the path level of the current application.</summary>
		/// <returns>A <see cref="T:System.Configuration.ConfigurationUserLevel" /> object representing the path level of the current application.</returns>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600039B RID: 923 RVA: 0x00013880 File Offset: 0x00011A80
		public ConfigurationUserLevel UserLevel
		{
			get
			{
				return this._userContext;
			}
		}

		/// <summary>Gets the current path for the application.</summary>
		/// <returns>A string value containing the current path.</returns>
		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00013888 File Offset: 0x00011A88
		public string ExePath
		{
			get
			{
				return this._exePath;
			}
		}

		// Token: 0x04000264 RID: 612
		private ConfigurationUserLevel _userContext;

		// Token: 0x04000265 RID: 613
		private string _exePath;
	}
}
