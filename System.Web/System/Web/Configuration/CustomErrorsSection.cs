using System;
using System.Configuration;
using System.Globalization;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	/// <summary>Configures the ASP.NET custom errors. This class cannot be inherited.</summary>
	// Token: 0x020006CF RID: 1743
	public sealed class CustomErrorsSection : ConfigurationSection
	{
		// Token: 0x060053EE RID: 21486 RVA: 0x001267EC File Offset: 0x001249EC
		static CustomErrorsSection()
		{
			CustomErrorsSection._properties.Add(CustomErrorsSection._propAllowNestedErrors);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propDefaultRedirect);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propRedirectMode);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propMode);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propErrors);
		}

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x060053F0 RID: 21488 RVA: 0x001268E6 File Offset: 0x00124AE6
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CustomErrorsSection._properties;
			}
		}

		/// <summary>Gets or sets a value that indicates whether ASP.NET should display a generic error message when the custom error page cannot be displayed.</summary>
		/// <returns>
		///     <see langword="true" /> if a generic error message should be displayed when the custom error page cannot be displayed; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x060053F1 RID: 21489 RVA: 0x001268ED File Offset: 0x00124AED
		// (set) Token: 0x060053F2 RID: 21490 RVA: 0x001268FF File Offset: 0x00124AFF
		[ConfigurationProperty("allowNestedErrors", DefaultValue = false)]
		public bool AllowNestedErrors
		{
			get
			{
				return (bool)base[CustomErrorsSection._propAllowNestedErrors];
			}
			set
			{
				base[CustomErrorsSection._propAllowNestedErrors] = value;
			}
		}

		/// <summary>Gets or sets the default URL for redirection.</summary>
		/// <returns>The default URL to which the application is redirected when an error occurs.</returns>
		/// <exception cref="T:System.NullReferenceException">The <see cref="P:System.Web.Configuration.CustomErrorsSection.DefaultRedirect" /> property is <see langword="null" />. This is the default.</exception>
		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x060053F3 RID: 21491 RVA: 0x00126912 File Offset: 0x00124B12
		// (set) Token: 0x060053F4 RID: 21492 RVA: 0x00126924 File Offset: 0x00124B24
		[ConfigurationProperty("defaultRedirect")]
		public string DefaultRedirect
		{
			get
			{
				return (string)base[CustomErrorsSection._propDefaultRedirect];
			}
			set
			{
				base[CustomErrorsSection._propDefaultRedirect] = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the URL of the request should be changed when the user is redirected to a custom error page.</summary>
		/// <returns>A value that indicates whether the URL is changed when the user is redirected to the custom error page. The default value is <see cref="F:System.Web.Configuration.CustomErrorsRedirectMode.ResponseRedirect" />.</returns>
		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x060053F5 RID: 21493 RVA: 0x00126932 File Offset: 0x00124B32
		// (set) Token: 0x060053F6 RID: 21494 RVA: 0x00126944 File Offset: 0x00124B44
		[ConfigurationProperty("redirectMode", DefaultValue = CustomErrorsRedirectMode.ResponseRedirect)]
		public CustomErrorsRedirectMode RedirectMode
		{
			get
			{
				return (CustomErrorsRedirectMode)base[CustomErrorsSection._propRedirectMode];
			}
			set
			{
				base[CustomErrorsSection._propRedirectMode] = value;
			}
		}

		/// <summary>Gets or sets the error display modality.</summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.CustomErrorsMode" /> values. The default is <see cref="F:System.Web.Configuration.CustomErrorsMode.RemoteOnly" />.</returns>
		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x060053F7 RID: 21495 RVA: 0x00126957 File Offset: 0x00124B57
		// (set) Token: 0x060053F8 RID: 21496 RVA: 0x00126969 File Offset: 0x00124B69
		[ConfigurationProperty("mode", DefaultValue = CustomErrorsMode.RemoteOnly)]
		public CustomErrorsMode Mode
		{
			get
			{
				return (CustomErrorsMode)base[CustomErrorsSection._propMode];
			}
			set
			{
				base[CustomErrorsSection._propMode] = value;
			}
		}

		/// <summary>Gets the collection of the <see cref="T:System.Web.Configuration.CustomError" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.CustomErrorCollection" /> that contains the custom errors.</returns>
		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x060053F9 RID: 21497 RVA: 0x0012697C File Offset: 0x00124B7C
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public CustomErrorCollection Errors
		{
			get
			{
				return (CustomErrorCollection)base[CustomErrorsSection._propErrors];
			}
		}

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x060053FA RID: 21498 RVA: 0x0012698E File Offset: 0x00124B8E
		internal string DefaultAbsolutePath
		{
			get
			{
				if (this._DefaultAbsolutePath == null)
				{
					this._DefaultAbsolutePath = CustomErrorsSection.GetAbsoluteRedirect(this.DefaultRedirect, this.basepath);
				}
				return this._DefaultAbsolutePath;
			}
		}

		// Token: 0x060053FB RID: 21499 RVA: 0x001269B8 File Offset: 0x00124BB8
		internal string GetRedirectString(int code)
		{
			string text = null;
			if (this.Errors != null)
			{
				CustomError customError = this.Errors[code.ToString(CultureInfo.InvariantCulture)];
				if (customError != null)
				{
					text = CustomErrorsSection.GetAbsoluteRedirect(customError.Redirect, this.basepath);
				}
			}
			if (text == null)
			{
				text = this.DefaultAbsolutePath;
			}
			return text;
		}

		// Token: 0x060053FC RID: 21500 RVA: 0x00126A08 File Offset: 0x00124C08
		protected override void Reset(ConfigurationElement parentElement)
		{
			base.Reset(parentElement);
			CustomErrorsSection customErrorsSection = parentElement as CustomErrorsSection;
			if (customErrorsSection != null)
			{
				this.basepath = customErrorsSection.basepath;
			}
		}

		// Token: 0x060053FD RID: 21501 RVA: 0x00126A34 File Offset: 0x00124C34
		protected override void DeserializeSection(XmlReader reader)
		{
			base.DeserializeSection(reader);
			WebContext webContext = base.EvaluationContext.HostingContext as WebContext;
			if (webContext != null)
			{
				this.basepath = UrlPath.AppendSlashToPathIfNeeded(webContext.Path);
			}
		}

		// Token: 0x060053FE RID: 21502 RVA: 0x00126A6D File Offset: 0x00124C6D
		internal static string GetAbsoluteRedirect(string path, string basePath)
		{
			if (path != null && UrlPath.IsRelativeUrl(path))
			{
				if (string.IsNullOrEmpty(basePath))
				{
					basePath = "/";
				}
				path = UrlPath.Combine(basePath, path);
			}
			return path;
		}

		// Token: 0x060053FF RID: 21503 RVA: 0x00126A93 File Offset: 0x00124C93
		internal static CustomErrorsSection GetSettings(HttpContext context)
		{
			return CustomErrorsSection.GetSettings(context, false);
		}

		// Token: 0x06005400 RID: 21504 RVA: 0x00126A9C File Offset: 0x00124C9C
		internal static CustomErrorsSection GetSettings(HttpContext context, bool canThrow)
		{
			CustomErrorsSection customErrorsSection = null;
			if (canThrow)
			{
				RuntimeConfig runtimeConfig = RuntimeConfig.GetConfig(context);
				if (runtimeConfig != null)
				{
					customErrorsSection = runtimeConfig.CustomErrors;
				}
			}
			else
			{
				RuntimeConfig runtimeConfig = RuntimeConfig.GetLKGConfig(context);
				if (runtimeConfig != null)
				{
					customErrorsSection = runtimeConfig.CustomErrors;
				}
				if (customErrorsSection == null)
				{
					if (CustomErrorsSection._default == null)
					{
						CustomErrorsSection._default = new CustomErrorsSection();
					}
					customErrorsSection = CustomErrorsSection._default;
				}
			}
			return customErrorsSection;
		}

		// Token: 0x06005401 RID: 21505 RVA: 0x00126AF0 File Offset: 0x00124CF0
		internal bool CustomErrorsEnabled(HttpRequest request)
		{
			try
			{
				if (DeploymentSection.RetailInternal)
				{
					return true;
				}
			}
			catch
			{
			}
			switch (this.Mode)
			{
			case CustomErrorsMode.RemoteOnly:
				return !request.IsLocal;
			case CustomErrorsMode.On:
				return true;
			case CustomErrorsMode.Off:
				return false;
			default:
				return false;
			}
			bool flag;
			return flag;
		}

		// Token: 0x04002C28 RID: 11304
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C29 RID: 11305
		private static readonly ConfigurationProperty _propAllowNestedErrors = new ConfigurationProperty("allowNestedErrors", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2A RID: 11306
		private static readonly ConfigurationProperty _propDefaultRedirect = new ConfigurationProperty("defaultRedirect", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2B RID: 11307
		private static readonly ConfigurationProperty _propRedirectMode = new ConfigurationProperty("redirectMode", typeof(CustomErrorsRedirectMode), CustomErrorsRedirectMode.ResponseRedirect, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2C RID: 11308
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("mode", typeof(CustomErrorsMode), CustomErrorsMode.RemoteOnly, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2D RID: 11309
		private static readonly ConfigurationProperty _propErrors = new ConfigurationProperty(null, typeof(CustomErrorCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002C2E RID: 11310
		private string basepath;

		// Token: 0x04002C2F RID: 11311
		private string _DefaultAbsolutePath;

		// Token: 0x04002C30 RID: 11312
		private static CustomErrorsSection _default = null;
	}
}
