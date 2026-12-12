using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Configures the <see langword="xhtmlConformance" /> section. This class cannot be inherited. </summary>
	// Token: 0x0200077D RID: 1917
	public sealed class XhtmlConformanceSection : ConfigurationSection
	{
		// Token: 0x06005C2B RID: 23595 RVA: 0x0013EFBD File Offset: 0x0013D1BD
		static XhtmlConformanceSection()
		{
			XhtmlConformanceSection._properties.Add(XhtmlConformanceSection._propMode);
		}

		// Token: 0x17001AFD RID: 6909
		// (get) Token: 0x06005C2C RID: 23596 RVA: 0x0013EFF8 File Offset: 0x0013D1F8
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return XhtmlConformanceSection._properties;
			}
		}

		/// <summary>Gets or sets the <see cref="P:System.Web.Configuration.XhtmlConformanceSection.Mode" /> property. </summary>
		/// <returns>One of the <see cref="T:System.Web.Configuration.XhtmlConformanceMode" /> values. The default is <see cref="F:System.Web.Configuration.XhtmlConformanceMode.Transitional" />.</returns>
		// Token: 0x17001AFE RID: 6910
		// (get) Token: 0x06005C2D RID: 23597 RVA: 0x0013EFFF File Offset: 0x0013D1FF
		// (set) Token: 0x06005C2E RID: 23598 RVA: 0x0013F011 File Offset: 0x0013D211
		[ConfigurationProperty("mode", DefaultValue = XhtmlConformanceMode.Transitional)]
		public XhtmlConformanceMode Mode
		{
			get
			{
				return (XhtmlConformanceMode)base[XhtmlConformanceSection._propMode];
			}
			set
			{
				base[XhtmlConformanceSection._propMode] = value;
			}
		}

		// Token: 0x0400307E RID: 12414
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400307F RID: 12415
		internal const XhtmlConformanceMode DefaultMode = XhtmlConformanceMode.Transitional;

		// Token: 0x04003080 RID: 12416
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("mode", typeof(XhtmlConformanceMode), XhtmlConformanceMode.Transitional, ConfigurationPropertyOptions.None);
	}
}
