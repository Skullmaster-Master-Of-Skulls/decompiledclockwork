using System;
using System.Configuration;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Web.Configuration;
using System.Web.Hosting;
using System.Xml;

namespace System.Web.Services.Configuration
{
	/// <summary>Represents <see langword="WsdlHelpGenerator" /> element in the configuration file that specifies the XML Web service Help page (an .aspx file) that is displayed to a browser when the browser navigates directly to an ASMX XML Web services page.</summary>
	// Token: 0x02000020 RID: 32
	public sealed class WsdlHelpGeneratorElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Services.Configuration.WsdlHelpGeneratorElement" /> class.</summary>
		// Token: 0x060000D0 RID: 208 RVA: 0x0000467D File Offset: 0x0000287D
		public WsdlHelpGeneratorElement()
		{
			this.properties.Add(this.href);
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000046BD File Offset: 0x000028BD
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		private string GetConfigurationDirectory()
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			return HttpRuntime.MachineConfigurationDirectory;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x000046C9 File Offset: 0x000028C9
		internal string HelpGeneratorVirtualPath
		{
			get
			{
				return this.virtualPath + this.Href;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000046DC File Offset: 0x000028DC
		internal string HelpGeneratorPath
		{
			get
			{
				return Path.Combine(this.actualPath, this.Href);
			}
		}

		/// <summary>Gets or sets the file path to the Help page.</summary>
		/// <returns>A <see cref="T:System.String" /> that contains the file path to the Help page.</returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000046EF File Offset: 0x000028EF
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x00004702 File Offset: 0x00002902
		[ConfigurationProperty("href", IsRequired = true)]
		public string Href
		{
			get
			{
				return (string)base[this.href];
			}
			set
			{
				if (value == null)
				{
					value = string.Empty;
				}
				if (this.needToValidateHref && value.Length > 0)
				{
					WsdlHelpGeneratorElement.CheckIOReadPermission(this.actualPath, value);
				}
				base[this.href] = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004738 File Offset: 0x00002938
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004740 File Offset: 0x00002940
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			base.DeserializeElement(reader, serializeCollectionKey);
			ContextInformation evaluationContext = base.EvaluationContext;
			WebContext webContext = evaluationContext.HostingContext as WebContext;
			if (webContext == null)
			{
				return;
			}
			if (this.Href.Length == 0)
			{
				return;
			}
			string text = webContext.Path;
			string text2;
			if (text == null)
			{
				text = HostingEnvironment.ApplicationVirtualPath;
				if (text == null)
				{
					text = "";
				}
				text2 = this.GetConfigurationDirectory();
			}
			else
			{
				text2 = HostingEnvironment.MapPath(text);
			}
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			WsdlHelpGeneratorElement.CheckIOReadPermission(text2, this.Href);
			this.actualPath = text2;
			this.virtualPath = text;
			this.needToValidateHref = true;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000047E8 File Offset: 0x000029E8
		protected override void Reset(ConfigurationElement parentElement)
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			WsdlHelpGeneratorElement wsdlHelpGeneratorElement = (WsdlHelpGeneratorElement)parentElement;
			ContextInformation evaluationContext = base.EvaluationContext;
			WebContext webContext = evaluationContext.HostingContext as WebContext;
			if (webContext != null)
			{
				string text = webContext.Path;
				bool flag = text == null;
				this.actualPath = wsdlHelpGeneratorElement.actualPath;
				if (flag)
				{
					text = HostingEnvironment.ApplicationVirtualPath;
				}
				if (text != null && !text.EndsWith("/", StringComparison.Ordinal))
				{
					text += "/";
				}
				if (text == null && parentElement != null)
				{
					this.virtualPath = wsdlHelpGeneratorElement.virtualPath;
				}
				else if (text != null)
				{
					this.virtualPath = text;
				}
			}
			base.Reset(parentElement);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0000487C File Offset: 0x00002A7C
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal void SetDefaults()
		{
			PartialTrustHelpers.FailIfInPartialTrustOutsideAspNet();
			HttpContext httpContext = HttpContext.Current;
			if (httpContext != null)
			{
				this.virtualPath = HostingEnvironment.ApplicationVirtualPath;
			}
			this.actualPath = this.GetConfigurationDirectory();
			if (this.virtualPath != null && !this.virtualPath.EndsWith("/", StringComparison.Ordinal))
			{
				this.virtualPath += "/";
			}
			if (this.actualPath != null && !this.actualPath.EndsWith("\\", StringComparison.Ordinal))
			{
				this.actualPath += "\\";
			}
			this.Href = "DefaultWsdlHelpGenerator.aspx";
			WsdlHelpGeneratorElement.CheckIOReadPermission(this.actualPath, this.Href);
			this.needToValidateHref = true;
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004934 File Offset: 0x00002B34
		private static void CheckIOReadPermission(string path, string file)
		{
			if (path == null)
			{
				return;
			}
			string fullPath = Path.GetFullPath(Path.Combine(path, file));
			new FileIOPermission(FileIOPermissionAccess.Read, fullPath).Demand();
		}

		// Token: 0x04000227 RID: 551
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04000228 RID: 552
		private readonly ConfigurationProperty href = new ConfigurationProperty("href", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

		// Token: 0x04000229 RID: 553
		private string virtualPath;

		// Token: 0x0400022A RID: 554
		private string actualPath;

		// Token: 0x0400022B RID: 555
		private bool needToValidateHref;
	}
}
