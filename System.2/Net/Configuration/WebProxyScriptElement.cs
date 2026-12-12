using System;
using System.Configuration;

namespace System.Net.Configuration
{
	/// <summary>Represents information used to configure Web proxy scripts. This class cannot be inherited.</summary>
	// Token: 0x02000349 RID: 841
	public sealed class WebProxyScriptElement : ConfigurationElement
	{
		/// <summary>Initializes an instance of the <see cref="T:System.Net.Configuration.WebProxyScriptElement" /> class.</summary>
		// Token: 0x06001E1C RID: 7708 RVA: 0x0008D5B0 File Offset: 0x0008B7B0
		public WebProxyScriptElement()
		{
			this.properties.Add(this.autoConfigUrlRetryInterval);
			this.properties.Add(this.downloadTimeout);
		}

		// Token: 0x06001E1D RID: 7709 RVA: 0x0008D660 File Offset: 0x0008B860
		protected override void PostDeserialize()
		{
			if (base.EvaluationContext.IsMachineLevel)
			{
				return;
			}
			try
			{
				ExceptionHelper.WebPermissionUnrestricted.Demand();
			}
			catch (Exception ex)
			{
				throw new ConfigurationErrorsException(SR.GetString("net_config_element_permission", new object[] { "webProxyScript" }), ex);
			}
		}

		/// <summary>Gets or sets a value that defines the frequency (in seconds) that the WinHttpAutoProxySvc service attempts to retry the download of an AutoConfigUrl script.</summary>
		/// <returns>the frequency (in seconds) that the WinHttpAutoProxySvc service attempts to retry the download of an AutoConfigUrl script.</returns>
		// Token: 0x170007C8 RID: 1992
		// (get) Token: 0x06001E1E RID: 7710 RVA: 0x0008D6B8 File Offset: 0x0008B8B8
		// (set) Token: 0x06001E1F RID: 7711 RVA: 0x0008D6CB File Offset: 0x0008B8CB
		[ConfigurationProperty("autoConfigUrlRetryInterval", DefaultValue = 600)]
		public int AutoConfigUrlRetryInterval
		{
			get
			{
				return (int)base[this.autoConfigUrlRetryInterval];
			}
			set
			{
				base[this.autoConfigUrlRetryInterval] = value;
			}
		}

		/// <summary>Gets or sets the Web proxy script download timeout using the format hours:minutes:seconds.</summary>
		/// <returns>A <see cref="T:System.TimeSpan" /> object that contains the timeout value. The default download timeout is one minute.</returns>
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x0008D6DF File Offset: 0x0008B8DF
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x0008D6F2 File Offset: 0x0008B8F2
		[ConfigurationProperty("downloadTimeout", DefaultValue = "00:01:00")]
		public TimeSpan DownloadTimeout
		{
			get
			{
				return (TimeSpan)base[this.downloadTimeout];
			}
			set
			{
				base[this.downloadTimeout] = value;
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x0008D706 File Offset: 0x0008B906
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x04001C9D RID: 7325
		private ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04001C9E RID: 7326
		private readonly ConfigurationProperty autoConfigUrlRetryInterval = new ConfigurationProperty("autoConfigUrlRetryInterval", typeof(int), 600, null, new WebProxyScriptElement.RetryIntervalValidator(), ConfigurationPropertyOptions.None);

		// Token: 0x04001C9F RID: 7327
		private readonly ConfigurationProperty downloadTimeout = new ConfigurationProperty("downloadTimeout", typeof(TimeSpan), TimeSpan.FromMinutes(1.0), null, new TimeSpanValidator(new TimeSpan(0, 0, 0), TimeSpan.MaxValue, false), ConfigurationPropertyOptions.None);

		// Token: 0x020007C5 RID: 1989
		private class RetryIntervalValidator : ConfigurationValidatorBase
		{
			// Token: 0x06004365 RID: 17253 RVA: 0x0011C16E File Offset: 0x0011A36E
			public override bool CanValidate(Type type)
			{
				return type == typeof(int);
			}

			// Token: 0x06004366 RID: 17254 RVA: 0x0011C180 File Offset: 0x0011A380
			public override void Validate(object value)
			{
				int num = (int)value;
				if (num < 0)
				{
					throw new ArgumentOutOfRangeException("value", num, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[] { 0, int.MaxValue }));
				}
			}
		}
	}
}
