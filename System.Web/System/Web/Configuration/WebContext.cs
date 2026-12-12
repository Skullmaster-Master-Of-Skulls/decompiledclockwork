using System;

namespace System.Web.Configuration
{
	/// <summary>Manages the path context for the current Web application. This class cannot be inherited.</summary>
	// Token: 0x02000776 RID: 1910
	public sealed class WebContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.WebContext" /> class.</summary>
		/// <param name="pathLevel">A <see cref="T:System.Web.Configuration.WebApplicationLevel" /> object.</param>
		/// <param name="site">The name of the Web site.</param>
		/// <param name="applicationPath">The virtual path of the root level of the current Web application.</param>
		/// <param name="path">The virtual path of the Web.config file that the current configuration object represents.</param>
		/// <param name="locationSubPath">The path value of the <see langword="location" /> element that is currently being edited.</param>
		/// <param name="appConfigPath">The current Web application's configuration path.</param>
		// Token: 0x06005C0A RID: 23562 RVA: 0x0013EAD7 File Offset: 0x0013CCD7
		public WebContext(WebApplicationLevel pathLevel, string site, string applicationPath, string path, string locationSubPath, string appConfigPath)
		{
			this._pathLevel = pathLevel;
			this._site = site;
			this._applicationPath = applicationPath;
			this._path = path;
			this._locationSubPath = locationSubPath;
			this._appConfigPath = appConfigPath;
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.WebApplicationLevel" /> object that represents the path level of the current Web application.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.WebApplicationLevel" /> object.</returns>
		// Token: 0x17001AEC RID: 6892
		// (get) Token: 0x06005C0B RID: 23563 RVA: 0x0013EB0C File Offset: 0x0013CD0C
		public WebApplicationLevel ApplicationLevel
		{
			get
			{
				return this._pathLevel;
			}
		}

		/// <summary>Gets the name of the current Web application.</summary>
		/// <returns>The name of the current Web application.</returns>
		// Token: 0x17001AED RID: 6893
		// (get) Token: 0x06005C0C RID: 23564 RVA: 0x0013EB14 File Offset: 0x0013CD14
		public string Site
		{
			get
			{
				return this._site;
			}
		}

		/// <summary>Gets the application path of the current Web application.</summary>
		/// <returns>The application path of the current Web application.</returns>
		// Token: 0x17001AEE RID: 6894
		// (get) Token: 0x06005C0D RID: 23565 RVA: 0x0013EB1C File Offset: 0x0013CD1C
		public string ApplicationPath
		{
			get
			{
				return this._applicationPath;
			}
		}

		/// <summary>Gets the current virtual path of the Web application.</summary>
		/// <returns>The current virtual path of the Web application.</returns>
		// Token: 0x17001AEF RID: 6895
		// (get) Token: 0x06005C0E RID: 23566 RVA: 0x0013EB24 File Offset: 0x0013CD24
		public string Path
		{
			get
			{
				return this._path;
			}
		}

		/// <summary>Gets the location subpath of the Web application.</summary>
		/// <returns>The location subpath of the current Web application.</returns>
		// Token: 0x17001AF0 RID: 6896
		// (get) Token: 0x06005C0F RID: 23567 RVA: 0x0013EB2C File Offset: 0x0013CD2C
		public string LocationSubPath
		{
			get
			{
				return this._locationSubPath;
			}
		}

		/// <summary>Returns a string that represents the application's configuration path.</summary>
		/// <returns>The application's configuration path.</returns>
		// Token: 0x06005C10 RID: 23568 RVA: 0x0013EB34 File Offset: 0x0013CD34
		public override string ToString()
		{
			return this._appConfigPath;
		}

		// Token: 0x04003065 RID: 12389
		private WebApplicationLevel _pathLevel;

		// Token: 0x04003066 RID: 12390
		private string _site;

		// Token: 0x04003067 RID: 12391
		private string _applicationPath;

		// Token: 0x04003068 RID: 12392
		private string _path;

		// Token: 0x04003069 RID: 12393
		private string _locationSubPath;

		// Token: 0x0400306A RID: 12394
		private string _appConfigPath;
	}
}
