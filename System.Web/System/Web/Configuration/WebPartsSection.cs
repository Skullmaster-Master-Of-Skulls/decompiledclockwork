using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Provides programmatic access to the <see langword="webParts" /> configuration file section. This class cannot be inherited.</summary>
	// Token: 0x0200077B RID: 1915
	public sealed class WebPartsSection : ConfigurationSection
	{
		// Token: 0x06005C23 RID: 23587 RVA: 0x0013EEC0 File Offset: 0x0013D0C0
		static WebPartsSection()
		{
			WebPartsSection._properties.Add(WebPartsSection._propEnableExport);
			WebPartsSection._properties.Add(WebPartsSection._propPersonalization);
			WebPartsSection._properties.Add(WebPartsSection._propTransformers);
		}

		/// <summary>Gets or sets a value indicating whether to enable the export of control data to an XML description file.</summary>
		/// <returns>
		///     <see langword="true" /> to enable the export of control data to an XML description file; otherwise, <see langword="false" />.</returns>
		// Token: 0x17001AF9 RID: 6905
		// (get) Token: 0x06005C25 RID: 23589 RVA: 0x0013EF5A File Offset: 0x0013D15A
		// (set) Token: 0x06005C26 RID: 23590 RVA: 0x0013EF6C File Offset: 0x0013D16C
		[ConfigurationProperty("enableExport", DefaultValue = false)]
		public bool EnableExport
		{
			get
			{
				return (bool)base[WebPartsSection._propEnableExport];
			}
			set
			{
				base[WebPartsSection._propEnableExport] = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.Web.Configuration.WebPartsPersonalization" /> object that allows you to specify the Web Parts personalization provider and set Web Parts personalization authorizations.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.WebPartsPersonalization" /> object that allows you to specify the personalization provider and set personalization authorizations.</returns>
		// Token: 0x17001AFA RID: 6906
		// (get) Token: 0x06005C27 RID: 23591 RVA: 0x0013EF7F File Offset: 0x0013D17F
		[ConfigurationProperty("personalization")]
		public WebPartsPersonalization Personalization
		{
			get
			{
				return (WebPartsPersonalization)base[WebPartsSection._propPersonalization];
			}
		}

		// Token: 0x17001AFB RID: 6907
		// (get) Token: 0x06005C28 RID: 23592 RVA: 0x0013EF91 File Offset: 0x0013D191
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebPartsSection._properties;
			}
		}

		/// <summary>Gets a collection of <see cref="T:System.Web.Configuration.TransformerInfo" /> objects.</summary>
		/// <returns>A <see cref="T:System.Web.Configuration.TransformerInfoCollection" /> collection of <see cref="T:System.Web.Configuration.TransformerInfo" /> objects.</returns>
		// Token: 0x17001AFC RID: 6908
		// (get) Token: 0x06005C29 RID: 23593 RVA: 0x0013EF98 File Offset: 0x0013D198
		[ConfigurationProperty("transformers")]
		public TransformerInfoCollection Transformers
		{
			get
			{
				return (TransformerInfoCollection)base[WebPartsSection._propTransformers];
			}
		}

		// Token: 0x06005C2A RID: 23594 RVA: 0x0013EFAA File Offset: 0x0013D1AA
		protected override object GetRuntimeObject()
		{
			this.Personalization.ValidateAuthorization();
			return base.GetRuntimeObject();
		}

		// Token: 0x04003076 RID: 12406
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04003077 RID: 12407
		private static readonly ConfigurationProperty _propEnableExport = new ConfigurationProperty("enableExport", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04003078 RID: 12408
		private static readonly ConfigurationProperty _propPersonalization = new ConfigurationProperty("personalization", typeof(WebPartsPersonalization), null, ConfigurationPropertyOptions.None);

		// Token: 0x04003079 RID: 12409
		private static readonly ConfigurationProperty _propTransformers = new ConfigurationProperty("transformers", typeof(TransformerInfoCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);
	}
}
