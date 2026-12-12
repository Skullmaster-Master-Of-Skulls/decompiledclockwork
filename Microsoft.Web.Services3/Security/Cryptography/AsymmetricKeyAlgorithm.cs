using System;
using System.Security.Cryptography;
using Microsoft.Web.Services3.Configuration;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000212 RID: 530
	public abstract class AsymmetricKeyAlgorithm : KeyAlgorithm
	{
		// Token: 0x06000F28 RID: 3880 RVA: 0x00042C19 File Offset: 0x00041C19
		protected AsymmetricKeyAlgorithm()
		{
		}

		// Token: 0x06000F29 RID: 3881 RVA: 0x00042C2C File Offset: 0x00041C2C
		protected AsymmetricKeyAlgorithm(AsymmetricAlgorithm key)
		{
			this.Key = key;
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x00042C46 File Offset: 0x00041C46
		// (set) Token: 0x06000F2B RID: 3883 RVA: 0x00042C50 File Offset: 0x00041C50
		public string DefaultSessionKeyAlgorithm
		{
			get
			{
				return this._defaultSessionKeyAlgorithm;
			}
			set
			{
				if (value == null || value.Length == 0)
				{
					throw new ArgumentNullException("DefaultSessionKeyAlgorithm");
				}
				if (!WebServicesConfiguration.SecurityConfiguration.Cryptography.KeyAlgorithms.Contains(value))
				{
					throw new ArgumentException(SR.GetString("WSE2375", new object[] { value }));
				}
				this._defaultSessionKeyAlgorithm = value;
			}
		}

		// Token: 0x06000F2C RID: 3884 RVA: 0x00042CB0 File Offset: 0x00041CB0
		public virtual SymmetricKeyAlgorithm GenerateSessionKey()
		{
			SymmetricKeyAlgorithm symmetricKeyAlgorithm = KeyAlgorithm.Create(this.DefaultSessionKeyAlgorithm) as SymmetricKeyAlgorithm;
			if (symmetricKeyAlgorithm == null)
			{
				throw new ArgumentException(SR.GetString("WSE2376", new object[] { this.DefaultSessionKeyAlgorithm }));
			}
			symmetricKeyAlgorithm.GenerateKey();
			return symmetricKeyAlgorithm;
		}

		// Token: 0x06000F2D RID: 3885 RVA: 0x00042CFC File Offset: 0x00041CFC
		public virtual SymmetricKeyAlgorithm GenerateSessionKey(byte[] keyBytes)
		{
			SymmetricKeyAlgorithm symmetricKeyAlgorithm = KeyAlgorithm.Create(this.DefaultSessionKeyAlgorithm) as SymmetricKeyAlgorithm;
			if (symmetricKeyAlgorithm == null)
			{
				throw new ArgumentException(SR.GetString("WSE2377", new object[] { this.DefaultSessionKeyAlgorithm }));
			}
			symmetricKeyAlgorithm.KeyBytes = keyBytes;
			return symmetricKeyAlgorithm;
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000F2E RID: 3886
		// (set) Token: 0x06000F2F RID: 3887
		public abstract AsymmetricAlgorithm Key { get; set; }

		// Token: 0x04000928 RID: 2344
		private string _defaultSessionKeyAlgorithm = "AES128";
	}
}
