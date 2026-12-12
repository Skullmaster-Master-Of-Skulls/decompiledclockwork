using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x020001BC RID: 444
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class ClientTarget : ConfigurationElement
	{
		// Token: 0x06001980 RID: 6528 RVA: 0x000790E4 File Offset: 0x000780E4
		static ClientTarget()
		{
			ClientTarget._properties.Add(ClientTarget._propAlias);
			ClientTarget._properties.Add(ClientTarget._propUserAgent);
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x0007915B File Offset: 0x0007815B
		internal ClientTarget()
		{
		}

		// Token: 0x06001982 RID: 6530 RVA: 0x00079163 File Offset: 0x00078163
		public ClientTarget(string alias, string userAgent)
		{
			base[ClientTarget._propAlias] = alias;
			base[ClientTarget._propUserAgent] = userAgent;
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06001983 RID: 6531 RVA: 0x00079183 File Offset: 0x00078183
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ClientTarget._properties;
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06001984 RID: 6532 RVA: 0x0007918A File Offset: 0x0007818A
		[StringValidator(MinLength = 1)]
		[ConfigurationProperty("alias", IsRequired = true, IsKey = true)]
		public string Alias
		{
			get
			{
				return (string)base[ClientTarget._propAlias];
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06001985 RID: 6533 RVA: 0x0007919C File Offset: 0x0007819C
		[ConfigurationProperty("userAgent", IsRequired = true)]
		[StringValidator(MinLength = 1)]
		public string UserAgent
		{
			get
			{
				return (string)base[ClientTarget._propUserAgent];
			}
		}

		// Token: 0x04001749 RID: 5961
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x0400174A RID: 5962
		private static readonly ConfigurationProperty _propAlias = new ConfigurationProperty("alias", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x0400174B RID: 5963
		private static readonly ConfigurationProperty _propUserAgent = new ConfigurationProperty("userAgent", typeof(string), null, null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired);
	}
}
