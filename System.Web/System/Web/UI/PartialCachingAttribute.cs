using System;

namespace System.Web.UI
{
	/// <summary>Defines the metadata attribute that Web Forms user controls (.ascx files) use to indicate if and how their output is cached. This class cannot be inherited.</summary>
	// Token: 0x020002E6 RID: 742
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class PartialCachingAttribute : Attribute
	{
		/// <summary>Gets the amount of time, in seconds, that cached items should remain in the output cache.</summary>
		/// <returns>The amount of time, in seconds, a user control should remain in the output cache.</returns>
		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06002289 RID: 8841 RVA: 0x0007091C File Offset: 0x0006EB1C
		// (set) Token: 0x0600228A RID: 8842 RVA: 0x00070924 File Offset: 0x0006EB24
		public int Duration
		{
			get
			{
				return this._duration;
			}
			set
			{
				this._duration = value;
			}
		}

		/// <summary>Gets a list of query string or form <see langword="POST" /> parameters that the output cache will use to vary the user control.</summary>
		/// <returns>The list of query string or form <see langword="POST" /> parameters.</returns>
		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x0600228B RID: 8843 RVA: 0x0007092D File Offset: 0x0006EB2D
		// (set) Token: 0x0600228C RID: 8844 RVA: 0x00070935 File Offset: 0x0006EB35
		public string VaryByParams
		{
			get
			{
				return this._varyByParams;
			}
			set
			{
				this._varyByParams = value;
			}
		}

		/// <summary>Gets a list of user control properties that the output cache uses to vary the user control.</summary>
		/// <returns>The list of user control properties.</returns>
		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x0600228D RID: 8845 RVA: 0x0007093E File Offset: 0x0006EB3E
		// (set) Token: 0x0600228E RID: 8846 RVA: 0x00070946 File Offset: 0x0006EB46
		public string VaryByControls
		{
			get
			{
				return this._varyByControls;
			}
			set
			{
				this._varyByControls = value;
			}
		}

		/// <summary>Gets a list of custom strings that the output cache will use to vary the user control.</summary>
		/// <returns>The list of custom strings.</returns>
		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x0600228F RID: 8847 RVA: 0x0007094F File Offset: 0x0006EB4F
		// (set) Token: 0x06002290 RID: 8848 RVA: 0x00070957 File Offset: 0x0006EB57
		public string VaryByCustom
		{
			get
			{
				return this._varyByCustom;
			}
			set
			{
				this._varyByCustom = value;
			}
		}

		/// <summary>Gets a delimited string that identifies one or more database and table name pairs that the cached user control is dependent on.</summary>
		/// <returns>A delimited string that identifies a set of database and table names that the user control cache entry is dependent on.</returns>
		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06002291 RID: 8849 RVA: 0x00070960 File Offset: 0x0006EB60
		// (set) Token: 0x06002292 RID: 8850 RVA: 0x00070968 File Offset: 0x0006EB68
		public string SqlDependency
		{
			get
			{
				return this._sqlDependency;
			}
			set
			{
				this._sqlDependency = value;
			}
		}

		/// <summary>Gets a value indicating whether user control output can be shared with multiple pages.</summary>
		/// <returns>
		///     <see langword="true" /> if user control output can be shared between multiple pages; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06002293 RID: 8851 RVA: 0x00070971 File Offset: 0x0006EB71
		// (set) Token: 0x06002294 RID: 8852 RVA: 0x00070979 File Offset: 0x0006EB79
		public bool Shared
		{
			get
			{
				return this._shared;
			}
			set
			{
				this._shared = value;
			}
		}

		/// <summary>Gets or sets the name of the provider that is used to store the output-cached data for the associated control.</summary>
		/// <returns>The name of the provider.</returns>
		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06002295 RID: 8853 RVA: 0x00070982 File Offset: 0x0006EB82
		// (set) Token: 0x06002296 RID: 8854 RVA: 0x00070998 File Offset: 0x0006EB98
		public string ProviderName
		{
			get
			{
				if (this._providerName == null)
				{
					return "AspNetInternalProvider";
				}
				return this._providerName;
			}
			set
			{
				if (value == "AspNetInternalProvider")
				{
					value = null;
				}
				this._providerName = value;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PartialCachingAttribute" /> class with the specified duration assigned to the user control to be cached.</summary>
		/// <param name="duration">The amount of time, in seconds, a user control should remain in the output cache. </param>
		// Token: 0x06002297 RID: 8855 RVA: 0x000709B1 File Offset: 0x0006EBB1
		public PartialCachingAttribute(int duration)
		{
			this._duration = duration;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PartialCachingAttribute" /> class, specifying the caching duration, any GET and POST values, control names, and custom output caching requirements used to vary the cache.</summary>
		/// <param name="duration">The amount of time, in seconds, that the user control is cached. </param>
		/// <param name="varyByParams">A semicolon-separated list of strings used to vary the output cache. By default, these strings correspond to a query string value sent with GET method attributes or to a parameter sent using the POST method. When this attribute is set to multiple parameters, the output cache contains a different version of the requested document for each specified parameter. Possible values include "none", "*", and any valid query string or POST parameter name. </param>
		/// <param name="varyByControls">A semicolon-separated list of strings used to vary the output cache. These strings represent fully qualified names of properties on a user control. When this parameter is used for a user control, the user control output is varied to the cache for each specified user control property. </param>
		/// <param name="varyByCustom">Any text that represents custom output caching requirements. If this parameter is given a value of "browser", the cache is varied by browser name and major version information. If a custom string is entered, you must override the <see cref="M:System.Web.HttpApplication.GetVaryByCustomString(System.Web.HttpContext,System.String)" /> method in your application's Global.asax file. </param>
		// Token: 0x06002298 RID: 8856 RVA: 0x000709C0 File Offset: 0x0006EBC0
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom)
			: this(duration, varyByParams, varyByControls, varyByCustom, null, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PartialCachingAttribute" /> class, specifying the caching duration, any <see langword="GET" /> and <see langword="POST" /> values, control names, custom output caching requirements used to vary the cache, and whether the user control output can be shared with multiple pages.</summary>
		/// <param name="duration">The amount of time, in seconds, that the user control is cached.</param>
		/// <param name="varyByParams">A semicolon-separated list of strings used to vary the output cache. By default, these strings correspond to a query string value sent with <see langword="GET" /> method attributes, or a parameter sent using the <see langword="POST" /> method. When this attribute is set to multiple parameters, the output cache contains a different version of the requested document for each specified parameter. Possible values include "none", "*", and any valid query string or <see langword="POST" /> parameter name.</param>
		/// <param name="varyByControls">A semicolon-separated list of strings used to vary the output cache. These strings represent fully qualified names of properties on a user control. When this parameter is used for a user control, the user control output is varied to the cache for each specified user control property.</param>
		/// <param name="varyByCustom">Any text that represents custom output caching requirements. If this parameter is given a value of "browser", the cache is varied by browser name and major version information. If a custom string is entered, you must override the <see cref="M:System.Web.HttpApplication.GetVaryByCustomString(System.Web.HttpContext,System.String)" /> method in your application's Global.asax file.</param>
		/// <param name="shared">
		///       <see langword="true" /> to indicate that the user control output can be shared with multiple pages; otherwise, <see langword="false" />. </param>
		// Token: 0x06002299 RID: 8857 RVA: 0x000709CF File Offset: 0x0006EBCF
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom, bool shared)
			: this(duration, varyByParams, varyByControls, varyByCustom, null, shared)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.PartialCachingAttribute" /> class, specifying the caching duration, any <see langword="GET" /> and <see langword="POST" /> values, control names, custom output caching requirements used to vary the cache, the database dependencies, and whether the user control output can be shared with multiple pages. </summary>
		/// <param name="duration">The amount of time, in seconds, that the user control is cached.</param>
		/// <param name="varyByParams">A semicolon-separated list of strings used to vary the output cache. By default, these strings correspond to a query string value sent with <see langword="GET" /> method attributes, or a parameter sent using the <see langword="POST" /> method. When this attribute is set to multiple parameters, the output cache contains a different version of the requested document for each specified parameter. Possible values include "none", "*", and any valid query string or <see langword="POST" /> parameter name.</param>
		/// <param name="varyByControls">A semicolon-separated list of strings used to vary the output cache. These strings represent fully qualified names of properties on a user control. When this parameter is used for a user control, the user control output is varied to the cache for each specified user control property.</param>
		/// <param name="varyByCustom">Any text that represents custom output caching requirements. If this parameter is given a value of "browser", the cache is varied by browser name and major version information. If a custom string is entered, you must override the <see cref="M:System.Web.HttpApplication.GetVaryByCustomString(System.Web.HttpContext,System.String)" /> method in your application's Global.asax file.</param>
		/// <param name="sqlDependency">A delimited list of database names and table names that, when changed, explicitly expire a cache entry in the ASP.NET cache. These database names match those SQL Server cache dependencies identified in your Web configuration section.</param>
		/// <param name="shared">
		///       <see langword="true" /> to indicate that the user control output can be shared with multiple pages; otherwise, <see langword="false" />.</param>
		// Token: 0x0600229A RID: 8858 RVA: 0x000709DF File Offset: 0x0006EBDF
		public PartialCachingAttribute(int duration, string varyByParams, string varyByControls, string varyByCustom, string sqlDependency, bool shared)
		{
			this._duration = duration;
			this._varyByParams = varyByParams;
			this._varyByControls = varyByControls;
			this._varyByCustom = varyByCustom;
			this._shared = shared;
			this._sqlDependency = sqlDependency;
		}

		// Token: 0x04001C43 RID: 7235
		private int _duration;

		// Token: 0x04001C44 RID: 7236
		private string _varyByParams;

		// Token: 0x04001C45 RID: 7237
		private string _varyByControls;

		// Token: 0x04001C46 RID: 7238
		private string _varyByCustom;

		// Token: 0x04001C47 RID: 7239
		private string _sqlDependency;

		// Token: 0x04001C48 RID: 7240
		private bool _shared;

		// Token: 0x04001C49 RID: 7241
		private string _providerName;
	}
}
