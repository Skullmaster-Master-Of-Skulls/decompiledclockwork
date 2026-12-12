using System;
using System.Configuration;

namespace System.Web.Configuration
{
	/// <summary>Defines a configuration setting that is typically used on a production server to override application-level settings that are appropriate only on development computers. </summary>
	// Token: 0x020006D2 RID: 1746
	public sealed class DeploymentSection : ConfigurationSection
	{
		// Token: 0x06005407 RID: 21511 RVA: 0x00126BCF File Offset: 0x00124DCF
		static DeploymentSection()
		{
			DeploymentSection._properties.Add(DeploymentSection._propRetail);
		}

		// Token: 0x170017F5 RID: 6133
		// (get) Token: 0x06005409 RID: 21513 RVA: 0x00126C0A File Offset: 0x00124E0A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return DeploymentSection._properties;
			}
		}

		/// <summary>Gets or sets a value that specifies whether Web applications on the computer are deployed in <see langword="retail" /> mode.</summary>
		/// <returns>
		///     <see langword="true" /> if Web applications are deployed in <see langword="retail" /> mode; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170017F6 RID: 6134
		// (get) Token: 0x0600540A RID: 21514 RVA: 0x00126C11 File Offset: 0x00124E11
		// (set) Token: 0x0600540B RID: 21515 RVA: 0x00126C23 File Offset: 0x00124E23
		[ConfigurationProperty("retail", DefaultValue = false)]
		public bool Retail
		{
			get
			{
				return (bool)base[DeploymentSection._propRetail];
			}
			set
			{
				base[DeploymentSection._propRetail] = value;
			}
		}

		// Token: 0x170017F7 RID: 6135
		// (get) Token: 0x0600540C RID: 21516 RVA: 0x00126C36 File Offset: 0x00124E36
		internal static bool RetailInternal
		{
			get
			{
				if (!DeploymentSection.s_hasCachedData)
				{
					DeploymentSection.s_retail = RuntimeConfig.GetAppConfig().Deployment.Retail;
					DeploymentSection.s_hasCachedData = true;
				}
				return DeploymentSection.s_retail;
			}
		}

		// Token: 0x04002C35 RID: 11317
		private static ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();

		// Token: 0x04002C36 RID: 11318
		private static readonly ConfigurationProperty _propRetail = new ConfigurationProperty("retail", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C37 RID: 11319
		private static bool s_hasCachedData;

		// Token: 0x04002C38 RID: 11320
		private static bool s_retail;
	}
}
