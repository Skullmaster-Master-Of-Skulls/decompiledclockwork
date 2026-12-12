using System;
using System.Configuration;
using System.Security.Cryptography.X509Certificates;
using Microsoft.Web.Services3.Security.X509;

namespace Microsoft.Web.Services3.Security.Configuration
{
	// Token: 0x020001F4 RID: 500
	public class X509Configuration : ConfigurationElement
	{
		// Token: 0x06000E79 RID: 3705 RVA: 0x000412D8 File Offset: 0x000402D8
		public X509Configuration()
		{
			this._properties.Add(this._storeLocation);
			this._properties.Add(this._verifyTrust);
			this._properties.Add(this._allowTestRoot);
			this._properties.Add(this._revocationMode);
			this._properties.Add(this._verificationMode);
			this._properties.Add(this._skiMode);
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00041436 File Offset: 0x00040436
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return this._properties;
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00041440 File Offset: 0x00040440
		internal StoreLocation StoreLocation
		{
			get
			{
				string text;
				if ((text = base[this._storeLocation] as string) != null)
				{
					if (text == "CurrentUser")
					{
						return StoreLocation.CurrentUser;
					}
					if (text == "LocalMachine")
					{
						return StoreLocation.LocalMachine;
					}
				}
				throw new ConfigurationErrorsException(SR.GetString("WSE2348"));
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x00041491 File Offset: 0x00040491
		internal bool VerifyTrust
		{
			get
			{
				return (bool)base[this._verifyTrust];
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000414A4 File Offset: 0x000404A4
		internal bool AllowTestRoot
		{
			get
			{
				return (bool)base[this._allowTestRoot];
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x000414B8 File Offset: 0x000404B8
		internal X509RevocationMode RevocationMode
		{
			get
			{
				string text;
				if ((text = base[this._revocationMode] as string) != null)
				{
					if (text == "NoCheck")
					{
						return X509RevocationMode.NoCheck;
					}
					if (text == "Offline")
					{
						return X509RevocationMode.Offline;
					}
				}
				return X509RevocationMode.Online;
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000414FC File Offset: 0x000404FC
		internal VerificationMode VerificationMode
		{
			get
			{
				string text;
				if ((text = base[this._verificationMode] as string) != null)
				{
					if (text == "ChainOnly")
					{
						return VerificationMode.ChainOnly;
					}
					if (text == "TrustedPeopleOnly")
					{
						return VerificationMode.TrustedPeopleOnly;
					}
				}
				return VerificationMode.TrustedPeopleOrChain;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00041540 File Offset: 0x00040540
		internal X509CertificateSkiMode SkiMode
		{
			get
			{
				string text;
				if ((text = base[this._skiMode] as string) != null)
				{
					if (text == "RFC3280")
					{
						return X509CertificateSkiMode.RFC3280;
					}
					if (text == "CAPI")
					{
						return X509CertificateSkiMode.CAPI;
					}
					if (text == "IssuerSerial")
					{
						return X509CertificateSkiMode.IssuerSerial;
					}
				}
				return X509CertificateSkiMode.ThumbprintSHA1;
			}
		}

		// Token: 0x0400091A RID: 2330
		private ConfigurationProperty _storeLocation = new ConfigurationProperty("storeLocation", typeof(string), "LocalMachine", null, new StoreLocationValidation(), ConfigurationPropertyOptions.None);

		// Token: 0x0400091B RID: 2331
		private ConfigurationProperty _verifyTrust = new ConfigurationProperty("verifyTrust", typeof(bool), true, ConfigurationPropertyOptions.None);

		// Token: 0x0400091C RID: 2332
		private ConfigurationProperty _allowTestRoot = new ConfigurationProperty("allowTestRoot", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x0400091D RID: 2333
		private ConfigurationProperty _revocationMode = new ConfigurationProperty("revocationMode", typeof(string), "Online", null, new RevocationModeValidation(), ConfigurationPropertyOptions.None);

		// Token: 0x0400091E RID: 2334
		private ConfigurationProperty _verificationMode = new ConfigurationProperty("verificationMode", typeof(string), "TrustedPeopleOrChain", null, new VerificationModeValidation(), ConfigurationPropertyOptions.None);

		// Token: 0x0400091F RID: 2335
		private ConfigurationProperty _skiMode = new ConfigurationProperty("skiMode", typeof(string), "ThumbprintSHA1", null, new SkiModeValidation(), ConfigurationPropertyOptions.None);

		// Token: 0x04000920 RID: 2336
		private ConfigurationPropertyCollection _properties = new ConfigurationPropertyCollection();
	}
}
