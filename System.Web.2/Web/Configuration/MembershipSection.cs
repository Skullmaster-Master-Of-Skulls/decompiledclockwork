using System;
using System.ComponentModel;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x02000211 RID: 529
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class MembershipSection : ConfigurationSection
	{
		// Token: 0x06001C6C RID: 7276 RVA: 0x00082764 File Offset: 0x00081764
		static MembershipSection()
		{
			MembershipSection._properties.Add(MembershipSection._propProviders);
			MembershipSection._properties.Add(MembershipSection._propDefaultProvider);
			MembershipSection._properties.Add(MembershipSection._propUserIsOnlineTimeWindow);
			MembershipSection._properties.Add(MembershipSection._propHashAlgorithmType);
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x00082868 File Offset: 0x00081868
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return MembershipSection._properties;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06001C6F RID: 7279 RVA: 0x0008286F File Offset: 0x0008186F
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[MembershipSection._propProviders];
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06001C70 RID: 7280 RVA: 0x00082881 File Offset: 0x00081881
		// (set) Token: 0x06001C71 RID: 7281 RVA: 0x00082893 File Offset: 0x00081893
		[ConfigurationProperty("defaultProvider", DefaultValue = "AspNetSqlMembershipProvider")]
		[StringValidator(MinLength = 1)]
		public string DefaultProvider
		{
			get
			{
				return (string)base[MembershipSection._propDefaultProvider];
			}
			set
			{
				base[MembershipSection._propDefaultProvider] = value;
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001C72 RID: 7282 RVA: 0x000828A1 File Offset: 0x000818A1
		// (set) Token: 0x06001C73 RID: 7283 RVA: 0x000828B3 File Offset: 0x000818B3
		[ConfigurationProperty("hashAlgorithmType", DefaultValue = "")]
		public string HashAlgorithmType
		{
			get
			{
				return (string)base[MembershipSection._propHashAlgorithmType];
			}
			set
			{
				base[MembershipSection._propHashAlgorithmType] = value;
			}
		}

		// Token: 0x06001C74 RID: 7284 RVA: 0x000828C4 File Offset: 0x000818C4
		internal void ThrowHashAlgorithmException()
		{
			throw new ConfigurationErrorsException(SR.GetString("Invalid_hash_algorithm_type", new object[] { this.HashAlgorithmType }), base.ElementInformation.Properties["hashAlgorithmType"].Source, base.ElementInformation.Properties["hashAlgorithmType"].LineNumber);
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001C75 RID: 7285 RVA: 0x00082925 File Offset: 0x00081925
		// (set) Token: 0x06001C76 RID: 7286 RVA: 0x00082937 File Offset: 0x00081937
		[TimeSpanValidator(MinValueString = "00:01:00", MaxValueString = "10675199.02:48:05.4775807")]
		[TypeConverter(typeof(TimeSpanMinutesConverter))]
		[ConfigurationProperty("userIsOnlineTimeWindow", DefaultValue = "00:15:00")]
		public TimeSpan UserIsOnlineTimeWindow
		{
			get
			{
				return (TimeSpan)base[MembershipSection._propUserIsOnlineTimeWindow];
			}
			set
			{
				base[MembershipSection._propUserIsOnlineTimeWindow] = value;
			}
		}

		// Token: 0x040018E3 RID: 6371
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x040018E4 RID: 6372
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x040018E5 RID: 6373
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlMembershipProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x040018E6 RID: 6374
		private static readonly ConfigurationProperty _propUserIsOnlineTimeWindow = new ConfigurationProperty("userIsOnlineTimeWindow", typeof(TimeSpan), TimeSpan.FromMinutes(15.0), StdValidatorsAndConverters.TimeSpanMinutesConverter, new TimeSpanValidator(TimeSpan.FromMinutes(1.0), TimeSpan.MaxValue), ConfigurationPropertyOptions.None);

		// Token: 0x040018E7 RID: 6375
		private static readonly ConfigurationProperty _propHashAlgorithmType = new ConfigurationProperty("hashAlgorithmType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
