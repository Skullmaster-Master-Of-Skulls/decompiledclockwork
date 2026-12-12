using System;
using System.Configuration;
using System.Net.Cache;
using System.Xml;

namespace System.Net.Configuration
{
	/// <summary>Represents the default FTP cache policy for network resources. This class cannot be inherited.</summary>
	// Token: 0x02000335 RID: 821
	public sealed class FtpCachePolicyElement : ConfigurationElement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.Configuration.FtpCachePolicyElement" /> class.</summary>
		// Token: 0x06001D57 RID: 7511 RVA: 0x0008B930 File Offset: 0x00089B30
		public FtpCachePolicyElement()
		{
			this.properties.Add(this.policyLevel);
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x0008B980 File Offset: 0x00089B80
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		/// <summary>Gets or sets FTP caching behavior for the local machine.</summary>
		/// <returns>A <see cref="T:System.Net.Cache.RequestCacheLevel" /> value that specifies the cache behavior.</returns>
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x0008B988 File Offset: 0x00089B88
		// (set) Token: 0x06001D5A RID: 7514 RVA: 0x0008B99B File Offset: 0x00089B9B
		[ConfigurationProperty("policyLevel", DefaultValue = RequestCacheLevel.Default)]
		public RequestCacheLevel PolicyLevel
		{
			get
			{
				return (RequestCacheLevel)base[this.policyLevel];
			}
			set
			{
				base[this.policyLevel] = value;
			}
		}

		// Token: 0x06001D5B RID: 7515 RVA: 0x0008B9AF File Offset: 0x00089BAF
		protected override void DeserializeElement(XmlReader reader, bool serializeCollectionKey)
		{
			this.wasReadFromConfig = true;
			base.DeserializeElement(reader, serializeCollectionKey);
		}

		// Token: 0x06001D5C RID: 7516 RVA: 0x0008B9C0 File Offset: 0x00089BC0
		protected override void Reset(ConfigurationElement parentElement)
		{
			if (parentElement != null)
			{
				FtpCachePolicyElement ftpCachePolicyElement = (FtpCachePolicyElement)parentElement;
				this.wasReadFromConfig = ftpCachePolicyElement.wasReadFromConfig;
			}
			base.Reset(parentElement);
		}

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06001D5D RID: 7517 RVA: 0x0008B9EA File Offset: 0x00089BEA
		internal bool WasReadFromConfig
		{
			get
			{
				return this.wasReadFromConfig;
			}
		}

		// Token: 0x04001C2F RID: 7215
		private bool wasReadFromConfig;

		// Token: 0x04001C30 RID: 7216
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C31 RID: 7217
		private readonly ConfigurationProperty policyLevel = new ConfigurationProperty("policyLevel", typeof(RequestCacheLevel), RequestCacheLevel.Default, ConfigurationPropertyOptions.None);
	}
}
