using System;
using System.Configuration;
using System.Security.Permissions;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Configures an <see cref="T:System.Web.Configuration.HttpHandlersSection" /> configuration section. This class cannot be inherited.</summary>
	// Token: 0x020006F8 RID: 1784
	public sealed class HttpHandlerAction : ConfigurationElement
	{
		// Token: 0x0600561C RID: 22044 RVA: 0x0012DD14 File Offset: 0x0012BF14
		static HttpHandlerAction()
		{
			HttpHandlerAction._properties.Add(HttpHandlerAction._propPath);
			HttpHandlerAction._properties.Add(HttpHandlerAction._propVerb);
			HttpHandlerAction._properties.Add(HttpHandlerAction._propType);
			HttpHandlerAction._properties.Add(HttpHandlerAction._propValidate);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.HttpHandlerAction" /> class using the passed parameters. </summary>
		/// <param name="path">The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> URL path.</param>
		/// <param name="type">A comma-separated class/assembly combination consisting of version, culture, and public-key tokens.</param>
		/// <param name="verb">A comma-separated list of HTTP verbs (for example, "GET, PUT, POST").</param>
		// Token: 0x0600561D RID: 22045 RVA: 0x0012DDEB File Offset: 0x0012BFEB
		public HttpHandlerAction(string path, string type, string verb)
			: this(path, type, verb, true)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Configuration.HttpHandlerAction" /> class using the passed parameters.</summary>
		/// <param name="path">The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> URL path.</param>
		/// <param name="type">A comma-separated class/assembly combination consisting of version, culture, and public-key tokens.</param>
		/// <param name="verb">A comma-separated list of HTTP verbs (for example, "GET, PUT, POST").</param>
		/// <param name="validate">
		///       <see langword="true" /> to allow validation; otherwise, <see langword="false" />. If <see langword="false" />, ASP.NET will not attempt to load the class until the actual matching request comes, potentially delaying the error but improving the startup time.</param>
		// Token: 0x0600561E RID: 22046 RVA: 0x0012DDF7 File Offset: 0x0012BFF7
		public HttpHandlerAction(string path, string type, string verb, bool validate)
		{
			this.Path = path;
			this.Type = type;
			this.Verb = verb;
			this.Validate = validate;
		}

		// Token: 0x0600561F RID: 22047 RVA: 0x00117A5A File Offset: 0x00115C5A
		internal HttpHandlerAction()
		{
		}

		// Token: 0x170018DB RID: 6363
		// (get) Token: 0x06005620 RID: 22048 RVA: 0x0012DE1C File Offset: 0x0012C01C
		internal string Key
		{
			get
			{
				return "verb=" + this.Verb + " | path=" + this.Path;
			}
		}

		// Token: 0x170018DC RID: 6364
		// (get) Token: 0x06005621 RID: 22049 RVA: 0x0012DE39 File Offset: 0x0012C039
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpHandlerAction._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.HttpHandlerAction" /> path. </summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> URL path. </returns>
		// Token: 0x170018DD RID: 6365
		// (get) Token: 0x06005622 RID: 22050 RVA: 0x0012DE40 File Offset: 0x0012C040
		// (set) Token: 0x06005623 RID: 22051 RVA: 0x0012DE52 File Offset: 0x0012C052
		[ConfigurationProperty("path", IsRequired = true, IsKey = true)]
		public string Path
		{
			get
			{
				return (string)base[HttpHandlerAction._propPath];
			}
			set
			{
				base[HttpHandlerAction._propPath] = value;
			}
		}

		/// <summary>Gets or sets the verb allowed by the <see cref="T:System.Web.Configuration.HttpHandlerAction" /> object.</summary>
		/// <returns>The verb allowed by the object.</returns>
		// Token: 0x170018DE RID: 6366
		// (get) Token: 0x06005624 RID: 22052 RVA: 0x0012DE60 File Offset: 0x0012C060
		// (set) Token: 0x06005625 RID: 22053 RVA: 0x0012DE72 File Offset: 0x0012C072
		[ConfigurationProperty("verb", IsRequired = true, IsKey = true)]
		public string Verb
		{
			get
			{
				return (string)base[HttpHandlerAction._propVerb];
			}
			set
			{
				base[HttpHandlerAction._propVerb] = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.HttpHandlerAction" /> type.</summary>
		/// <returns>The <see cref="T:System.Web.Configuration.HttpHandlerAction" /> type.</returns>
		// Token: 0x170018DF RID: 6367
		// (get) Token: 0x06005626 RID: 22054 RVA: 0x0012DE80 File Offset: 0x0012C080
		// (set) Token: 0x06005627 RID: 22055 RVA: 0x0012DEA6 File Offset: 0x0012C0A6
		[ConfigurationProperty("type", IsRequired = true)]
		public string Type
		{
			get
			{
				if (this.typeCache == null)
				{
					this.typeCache = (string)base[HttpHandlerAction._propType];
				}
				return this.typeCache;
			}
			set
			{
				base[HttpHandlerAction._propType] = value;
				this.typeCache = value;
			}
		}

		// Token: 0x170018E0 RID: 6368
		// (get) Token: 0x06005628 RID: 22056 RVA: 0x0012DEBB File Offset: 0x0012C0BB
		internal Type TypeInternal
		{
			get
			{
				return this._type;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Web.Configuration.HttpHandlerAction" /> validation.</summary>
		/// <returns>
		///     <see langword="true" /> if the validation is allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170018E1 RID: 6369
		// (get) Token: 0x06005629 RID: 22057 RVA: 0x0012DEC3 File Offset: 0x0012C0C3
		// (set) Token: 0x0600562A RID: 22058 RVA: 0x0012DED5 File Offset: 0x0012C0D5
		[ConfigurationProperty("validate", DefaultValue = true)]
		public bool Validate
		{
			get
			{
				return (bool)base[HttpHandlerAction._propValidate];
			}
			set
			{
				base[HttpHandlerAction._propValidate] = value;
			}
		}

		// Token: 0x0600562B RID: 22059 RVA: 0x0012DEE8 File Offset: 0x0012C0E8
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery)]
		internal void InitValidateInternal()
		{
			string text = this.Verb;
			text = text.Replace(" ", string.Empty);
			this._requestType = new Wildcard(text, false);
			this._path = new WildcardUrl(this.Path, true);
			if (!this.Validate)
			{
				this._type = null;
				return;
			}
			this._type = ConfigUtil.GetType(this.Type, "type", this);
			if (!ConfigUtil.IsTypeHandlerOrFactory(this._type))
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_not_factory_or_handler", new object[] { this.Type }), base.ElementInformation.Source, base.ElementInformation.LineNumber);
			}
		}

		// Token: 0x0600562C RID: 22060 RVA: 0x0012DF95 File Offset: 0x0012C195
		internal bool IsMatch(string verb, VirtualPath path)
		{
			return this._path.IsSuffix(path.VirtualPathString) && this._requestType.IsMatch(verb);
		}

		// Token: 0x0600562D RID: 22061 RVA: 0x0012DFB8 File Offset: 0x0012C1B8
		internal object Create()
		{
			if (this._type == null)
			{
				Type type = ConfigUtil.GetType(this.Type, "type", this);
				if (!ConfigUtil.IsTypeHandlerOrFactory(type))
				{
					throw new ConfigurationErrorsException(SR.GetString("Type_not_factory_or_handler", new object[] { this.Type }), base.ElementInformation.Source, base.ElementInformation.LineNumber);
				}
				this._type = type;
			}
			return HttpRuntime.CreateNonPublicInstanceByWebObjectActivator(this._type);
		}

		// Token: 0x04002DC4 RID: 11716
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002DC5 RID: 11717
		private static readonly ConfigurationProperty _propPath = new ConfigurationProperty("path", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002DC6 RID: 11718
		private static readonly ConfigurationProperty _propVerb = new ConfigurationProperty("verb", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04002DC7 RID: 11719
		private static readonly ConfigurationProperty _propType = new ConfigurationProperty("type", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsTypeStringTransformationRequired);

		// Token: 0x04002DC8 RID: 11720
		private static readonly ConfigurationProperty _propValidate = new ConfigurationProperty("validate", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x04002DC9 RID: 11721
		private Wildcard _requestType;

		// Token: 0x04002DCA RID: 11722
		private WildcardUrl _path;

		// Token: 0x04002DCB RID: 11723
		private Type _type;

		// Token: 0x04002DCC RID: 11724
		private string typeCache;
	}
}
