using System;
using System.Configuration;
using System.Web.Security;

namespace System.Web.Configuration
{
	/// <summary>Configures an HTTP module for a Web application. This class cannot be inherited.</summary>
	// Token: 0x020006FD RID: 1789
	public sealed class HttpModulesSection : ConfigurationSection
	{
		// Token: 0x06005661 RID: 22113 RVA: 0x0012E576 File Offset: 0x0012C776
		static HttpModulesSection()
		{
			HttpModulesSection._properties.Add(HttpModulesSection._propHttpModules);
		}

		// Token: 0x170018F2 RID: 6386
		// (get) Token: 0x06005663 RID: 22115 RVA: 0x0012E5A8 File Offset: 0x0012C7A8
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpModulesSection._properties;
			}
		}

		/// <summary>Gets the <see cref="T:System.Web.Configuration.HttpModuleActionCollection" /> of <see cref="T:System.Web.Configuration.HttpModuleAction" /> modules contained by the <see cref="T:System.Web.Configuration.HttpModulesSection" />.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.HttpModuleActionCollection" /> that contains the <see cref="T:System.Web.Configuration.HttpModuleAction" /> objects, or modules, defined by the <see cref="T:System.Web.Configuration.HttpModulesSection" />. </returns>
		// Token: 0x170018F3 RID: 6387
		// (get) Token: 0x06005664 RID: 22116 RVA: 0x0012E5AF File Offset: 0x0012C7AF
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public HttpModuleActionCollection Modules
		{
			get
			{
				return (HttpModuleActionCollection)base[HttpModulesSection._propHttpModules];
			}
		}

		// Token: 0x06005665 RID: 22117 RVA: 0x0012E5C4 File Offset: 0x0012C7C4
		internal HttpModuleCollection CreateModules()
		{
			HttpModuleCollection httpModuleCollection = new HttpModuleCollection();
			foreach (object obj in this.Modules)
			{
				HttpModuleAction httpModuleAction = (HttpModuleAction)obj;
				httpModuleCollection.AddModule(httpModuleAction.Entry.ModuleName, httpModuleAction.Entry.Create());
			}
			httpModuleCollection.AddModule("DefaultAuthentication", DefaultAuthenticationModule.CreateDefaultAuthenticationModuleWithAssert());
			return httpModuleCollection;
		}

		// Token: 0x04002DD7 RID: 11735
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002DD8 RID: 11736
		private static readonly ConfigurationProperty _propHttpModules = new ConfigurationProperty(null, typeof(HttpModuleActionCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
