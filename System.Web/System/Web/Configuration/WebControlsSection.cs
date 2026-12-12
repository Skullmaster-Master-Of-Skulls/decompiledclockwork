using System;
using System.Collections;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the <see langword="webControls" /> section. This class cannot be inherited. </summary>
	// Token: 0x02000777 RID: 1911
	public sealed class WebControlsSection : ConfigurationSection
	{
		// Token: 0x06005C11 RID: 23569 RVA: 0x0013EB3C File Offset: 0x0013CD3C
		static WebControlsSection()
		{
			WebControlsSection._properties.Add(WebControlsSection._propClientScriptsLocation);
		}

		// Token: 0x17001AF1 RID: 6897
		// (get) Token: 0x06005C12 RID: 23570 RVA: 0x0013EB7C File Offset: 0x0013CD7C
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebControlsSection._properties;
			}
		}

		// Token: 0x06005C13 RID: 23571 RVA: 0x0013EB84 File Offset: 0x0013CD84
		protected override object GetRuntimeObject()
		{
			Hashtable hashtable = new Hashtable();
			foreach (object obj in this.Properties)
			{
				ConfigurationProperty configurationProperty = (ConfigurationProperty)obj;
				hashtable[configurationProperty.Name] = base[configurationProperty];
			}
			return hashtable;
		}

		/// <summary>Gets the client scripts location.</summary>
		/// <returns>The location of the client scripts.</returns>
		// Token: 0x17001AF2 RID: 6898
		// (get) Token: 0x06005C14 RID: 23572 RVA: 0x0013EBF0 File Offset: 0x0013CDF0
		[ConfigurationProperty("clientScriptsLocation", IsRequired = true, DefaultValue = "/aspnet_client/{0}/{1}/")]
		[StringValidator(MinLength = 1)]
		public string ClientScriptsLocation
		{
			get
			{
				return (string)base[WebControlsSection._propClientScriptsLocation];
			}
		}

		// Token: 0x0400306B RID: 12395
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400306C RID: 12396
		private static readonly ConfigurationProperty _propClientScriptsLocation = new ConfigurationProperty("clientScriptsLocation", typeof(string), "/aspnet_client/{0}/{1}/", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
