using System;
using System.ComponentModel;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines configuration settings to support the infrastructure for configuring and managing membership details. This class cannot be inherited.</summary>
	// Token: 0x02000716 RID: 1814
	public sealed class MembershipSection : ConfigurationSection
	{
		// Token: 0x06005755 RID: 22357 RVA: 0x00132024 File Offset: 0x00130224
		static MembershipSection()
		{
			MembershipSection._properties.Add(MembershipSection._propProviders);
			MembershipSection._properties.Add(MembershipSection._propDefaultProvider);
			MembershipSection._properties.Add(MembershipSection._propUserIsOnlineTimeWindow);
			MembershipSection._properties.Add(MembershipSection._propHashAlgorithmType);
		}

		// Token: 0x17001938 RID: 6456
		// (get) Token: 0x06005757 RID: 22359 RVA: 0x00132120 File Offset: 0x00130320
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return MembershipSection._properties;
			}
		}

		/// <summary>Gets a <see cref="T:System.Configuration.ProviderSettingsCollection" /> object of <see cref="T:System.Configuration.ProviderSettings" /> objects.</summary>
		/// <returns>A <see cref="T:System.Configuration.ProviderSettingsCollection" /> that contains the provider's settings, defined within the <see langword="providers" /> subsection of the <see langword="membership" /> section of the configuration file.</returns>
		// Token: 0x17001939 RID: 6457
		// (get) Token: 0x06005758 RID: 22360 RVA: 0x00132127 File Offset: 0x00130327
		[ConfigurationProperty("providers")]
		public ProviderSettingsCollection Providers
		{
			get
			{
				return (ProviderSettingsCollection)base[MembershipSection._propProviders];
			}
		}

		/// <summary>Gets or sets the name of the default provider that is used to manage roles. </summary>
		/// <returns>The name of a provider in <see cref="P:System.Web.Configuration.MembershipSection.Providers" />. The default is <see langword="AspNetSqlRoleProvider" />.</returns>
		// Token: 0x1700193A RID: 6458
		// (get) Token: 0x06005759 RID: 22361 RVA: 0x00132139 File Offset: 0x00130339
		// (set) Token: 0x0600575A RID: 22362 RVA: 0x0013214B File Offset: 0x0013034B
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

		/// <summary>Gets or sets the type of encryption that is used for sensitive membership information.</summary>
		/// <returns>The type of encryption used to encrypt sensitive membership information.</returns>
		// Token: 0x1700193B RID: 6459
		// (get) Token: 0x0600575B RID: 22363 RVA: 0x00132159 File Offset: 0x00130359
		// (set) Token: 0x0600575C RID: 22364 RVA: 0x0013216B File Offset: 0x0013036B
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

		// Token: 0x0600575D RID: 22365 RVA: 0x0013217C File Offset: 0x0013037C
		internal void ThrowHashAlgorithmException()
		{
			throw new ConfigurationErrorsException(SR.GetString("Invalid_hash_algorithm_type", new object[] { this.HashAlgorithmType }), base.ElementInformation.Properties["hashAlgorithmType"].Source, base.ElementInformation.Properties["hashAlgorithmType"].LineNumber);
		}

		/// <summary>Gets or sets the length of time, in minutes, before a user is no longer considered to be online.</summary>
		/// <returns>A length of time in minutes.</returns>
		// Token: 0x1700193C RID: 6460
		// (get) Token: 0x0600575E RID: 22366 RVA: 0x001321DB File Offset: 0x001303DB
		// (set) Token: 0x0600575F RID: 22367 RVA: 0x001321ED File Offset: 0x001303ED
		[ConfigurationProperty("userIsOnlineTimeWindow", DefaultValue = "00:15:00")]
		[TypeConverter(typeof(TimeSpanMinutesConverter))]
		[TimeSpanValidator(MinValueString = "00:01:00", MaxValueString = "10675199.02:48:05.4775807")]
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

		// Token: 0x04002E78 RID: 11896
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002E79 RID: 11897
		private static readonly ConfigurationProperty _propProviders = new ConfigurationProperty("providers", typeof(ProviderSettingsCollection), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002E7A RID: 11898
		private static readonly ConfigurationProperty _propDefaultProvider = new ConfigurationProperty("defaultProvider", typeof(string), "AspNetSqlMembershipProvider", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.None);

		// Token: 0x04002E7B RID: 11899
		private static readonly ConfigurationProperty _propUserIsOnlineTimeWindow = new ConfigurationProperty("userIsOnlineTimeWindow", typeof(TimeSpan), TimeSpan.FromMinutes(15.0), StdValidatorsAndConverters.TimeSpanMinutesConverter, new TimeSpanValidator(TimeSpan.FromMinutes(1.0), TimeSpan.MaxValue), ConfigurationPropertyOptions.None);

		// Token: 0x04002E7C RID: 11900
		private static readonly ConfigurationProperty _propHashAlgorithmType = new ConfigurationProperty("hashAlgorithmType", typeof(string), string.Empty, ConfigurationPropertyOptions.None);
	}
}
