using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Xml.XmlConfiguration
{
	/// <summary>Represents an XSLT configuration section.</summary>
	// Token: 0x020002F5 RID: 757
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XsltConfigSection : ConfigurationSection
	{
		/// <summary>Gets or sets a string that represents the XSLT prohibit default resolver.</summary>
		/// <returns>A string that represents the XSLT prohibit default resolver.</returns>
		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06002D67 RID: 11623 RVA: 0x000EC8D0 File Offset: 0x000EAAD0
		// (set) Token: 0x06002D68 RID: 11624 RVA: 0x000EC8E2 File Offset: 0x000EAAE2
		[ConfigurationProperty("prohibitDefaultResolver", DefaultValue = "false")]
		public string ProhibitDefaultResolverString
		{
			get
			{
				return (string)base["prohibitDefaultResolver"];
			}
			set
			{
				base["prohibitDefaultResolver"] = value;
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06002D69 RID: 11625 RVA: 0x000EC8F0 File Offset: 0x000EAAF0
		private bool _ProhibitDefaultResolver
		{
			get
			{
				string prohibitDefaultResolverString = this.ProhibitDefaultResolverString;
				bool flag;
				XmlConvert.TryToBoolean(prohibitDefaultResolverString, out flag);
				return flag;
			}
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06002D6A RID: 11626 RVA: 0x000EC910 File Offset: 0x000EAB10
		private static bool s_ProhibitDefaultUrlResolver
		{
			get
			{
				XsltConfigSection xsltConfigSection = ConfigurationManager.GetSection(XmlConfigurationString.XsltSectionPath) as XsltConfigSection;
				return xsltConfigSection != null && xsltConfigSection._ProhibitDefaultResolver;
			}
		}

		// Token: 0x06002D6B RID: 11627 RVA: 0x000EC938 File Offset: 0x000EAB38
		internal static XmlResolver CreateDefaultResolver()
		{
			if (XsltConfigSection.s_ProhibitDefaultUrlResolver)
			{
				return XmlNullResolver.Singleton;
			}
			return new XmlUrlResolver();
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002D6C RID: 11628 RVA: 0x000EC94C File Offset: 0x000EAB4C
		// (set) Token: 0x06002D6D RID: 11629 RVA: 0x000EC95E File Offset: 0x000EAB5E
		[ConfigurationProperty("limitXPathComplexity", DefaultValue = "true")]
		internal string LimitXPathComplexityString
		{
			get
			{
				return (string)base["limitXPathComplexity"];
			}
			set
			{
				base["limitXPathComplexity"] = value;
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002D6E RID: 11630 RVA: 0x000EC96C File Offset: 0x000EAB6C
		private bool _LimitXPathComplexity
		{
			get
			{
				string limitXPathComplexityString = this.LimitXPathComplexityString;
				bool flag = true;
				XmlConvert.TryToBoolean(limitXPathComplexityString, out flag);
				return flag;
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x000EC98C File Offset: 0x000EAB8C
		internal static bool LimitXPathComplexity
		{
			get
			{
				XsltConfigSection xsltConfigSection = ConfigurationManager.GetSection(XmlConfigurationString.XsltSectionPath) as XsltConfigSection;
				return xsltConfigSection == null || xsltConfigSection._LimitXPathComplexity;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002D70 RID: 11632 RVA: 0x000EC9B4 File Offset: 0x000EABB4
		// (set) Token: 0x06002D71 RID: 11633 RVA: 0x000EC9C6 File Offset: 0x000EABC6
		[ConfigurationProperty("enableMemberAccessForXslCompiledTransform", DefaultValue = "False")]
		internal string EnableMemberAccessForXslCompiledTransformString
		{
			get
			{
				return (string)base["enableMemberAccessForXslCompiledTransform"];
			}
			set
			{
				base["enableMemberAccessForXslCompiledTransform"] = value;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002D72 RID: 11634 RVA: 0x000EC9D4 File Offset: 0x000EABD4
		private bool _EnableMemberAccessForXslCompiledTransform
		{
			get
			{
				string enableMemberAccessForXslCompiledTransformString = this.EnableMemberAccessForXslCompiledTransformString;
				bool flag = false;
				XmlConvert.TryToBoolean(enableMemberAccessForXslCompiledTransformString, out flag);
				return flag;
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002D73 RID: 11635 RVA: 0x000EC9F4 File Offset: 0x000EABF4
		internal static bool EnableMemberAccessForXslCompiledTransform
		{
			get
			{
				XsltConfigSection xsltConfigSection = ConfigurationManager.GetSection(XmlConfigurationString.XsltSectionPath) as XsltConfigSection;
				return xsltConfigSection != null && xsltConfigSection._EnableMemberAccessForXslCompiledTransform;
			}
		}
	}
}
