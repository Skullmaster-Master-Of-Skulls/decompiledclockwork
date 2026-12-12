using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000215 RID: 533
	public abstract class RSA : AsymmetricKeyAlgorithm
	{
		// Token: 0x06000F36 RID: 3894 RVA: 0x00042FDF File Offset: 0x00041FDF
		protected RSA()
		{
		}

		// Token: 0x06000F37 RID: 3895 RVA: 0x00042FE7 File Offset: 0x00041FE7
		protected RSA(RSA key)
			: base(key)
		{
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x00042FF0 File Offset: 0x00041FF0
		public override EncryptionFormatter EncryptionFormatter
		{
			get
			{
				AsymmetricEncryptionFormatter asymmetricEncryptionFormatter = KeyAlgorithm.CreateEncryptionFormatter("http://www.w3.org/2001/04/xmlenc#rsa-1_5") as AsymmetricEncryptionFormatter;
				if (asymmetricEncryptionFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2381", new object[] { "http://www.w3.org/2001/04/xmlenc#rsa-1_5" }));
				}
				asymmetricEncryptionFormatter.SetKey(this.Key);
				return asymmetricEncryptionFormatter;
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x0004303D File Offset: 0x0004203D
		public override SignatureFormatter SignatureFormatter
		{
			get
			{
				return new RSASHA1SignatureFormatter(this._key);
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x0004304A File Offset: 0x0004204A
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x00043052 File Offset: 0x00042052
		public override AsymmetricAlgorithm Key
		{
			get
			{
				return this._key;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Key");
				}
				if (!(value is RSA))
				{
					throw new ArgumentException(SR.GetString("WSE2382"));
				}
				this._key = (RSA)value;
			}
		}

		// Token: 0x04000931 RID: 2353
		private RSA _key;
	}
}
