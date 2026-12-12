using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Xml.XmlConfiguration
{
	/// <summary>Represents an XML reader section.</summary>
	// Token: 0x020002F4 RID: 756
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class XmlReaderSection : ConfigurationSection
	{
		/// <summary>Gets or sets the string that represents the prohibit default resolver.</summary>
		/// <returns>A <see cref="T:System.String" /> that represents the prohibit default resolver.</returns>
		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002D5D RID: 11613 RVA: 0x000EC7E5 File Offset: 0x000EA9E5
		// (set) Token: 0x06002D5E RID: 11614 RVA: 0x000EC7F7 File Offset: 0x000EA9F7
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

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06002D5F RID: 11615 RVA: 0x000EC808 File Offset: 0x000EAA08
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

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x000EC828 File Offset: 0x000EAA28
		internal static bool ProhibitDefaultUrlResolver
		{
			get
			{
				XmlReaderSection xmlReaderSection = ConfigurationManager.GetSection(XmlConfigurationString.XmlReaderSectionPath) as XmlReaderSection;
				return xmlReaderSection != null && xmlReaderSection._ProhibitDefaultResolver;
			}
		}

		// Token: 0x06002D61 RID: 11617 RVA: 0x000EC850 File Offset: 0x000EAA50
		internal static XmlResolver CreateDefaultResolver()
		{
			if (XmlReaderSection.ProhibitDefaultUrlResolver)
			{
				return null;
			}
			return new XmlUrlResolver();
		}

		/// <summary>Gets or sets the string that represents a boolean value indicating whether white spaces are collapsed into empty strings. The default value is "false".</summary>
		/// <returns>A string that represents a boolean value indicating whether white spaces are collapsed into empty strings.</returns>
		// Token: 0x17000A02 RID: 2562
		// (get) Token: 0x06002D62 RID: 11618 RVA: 0x000EC860 File Offset: 0x000EAA60
		// (set) Token: 0x06002D63 RID: 11619 RVA: 0x000EC872 File Offset: 0x000EAA72
		[ConfigurationProperty("CollapseWhiteSpaceIntoEmptyString", DefaultValue = "false")]
		public string CollapseWhiteSpaceIntoEmptyStringString
		{
			get
			{
				return (string)base["CollapseWhiteSpaceIntoEmptyString"];
			}
			set
			{
				base["CollapseWhiteSpaceIntoEmptyString"] = value;
			}
		}

		// Token: 0x17000A03 RID: 2563
		// (get) Token: 0x06002D64 RID: 11620 RVA: 0x000EC880 File Offset: 0x000EAA80
		private bool _CollapseWhiteSpaceIntoEmptyString
		{
			get
			{
				string collapseWhiteSpaceIntoEmptyStringString = this.CollapseWhiteSpaceIntoEmptyStringString;
				bool flag;
				XmlConvert.TryToBoolean(collapseWhiteSpaceIntoEmptyStringString, out flag);
				return flag;
			}
		}

		// Token: 0x17000A04 RID: 2564
		// (get) Token: 0x06002D65 RID: 11621 RVA: 0x000EC8A0 File Offset: 0x000EAAA0
		internal static bool CollapseWhiteSpaceIntoEmptyString
		{
			get
			{
				XmlReaderSection xmlReaderSection = ConfigurationManager.GetSection(XmlConfigurationString.XmlReaderSectionPath) as XmlReaderSection;
				return xmlReaderSection != null && xmlReaderSection._CollapseWhiteSpaceIntoEmptyString;
			}
		}
	}
}
