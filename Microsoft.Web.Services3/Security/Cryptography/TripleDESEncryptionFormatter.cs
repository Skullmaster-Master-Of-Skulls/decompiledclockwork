using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200021D RID: 541
	public sealed class TripleDESEncryptionFormatter : SymmetricEncryptionFormatter
	{
		// Token: 0x06000F6D RID: 3949 RVA: 0x00043B8E File Offset: 0x00042B8E
		public TripleDESEncryptionFormatter()
		{
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00043B96 File Offset: 0x00042B96
		public TripleDESEncryptionFormatter(TripleDES key)
			: base(key)
		{
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x00043B9F File Offset: 0x00042B9F
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2001/04/xmlenc#tripledes-cbc";
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x00043BA6 File Offset: 0x00042BA6
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x00043BB0 File Offset: 0x00042BB0
		public override SymmetricAlgorithm Key
		{
			get
			{
				return base.Key;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("Key");
				}
				if (!(value is TripleDES))
				{
					throw new ArgumentNullException("key");
				}
				if (value.KeySize != 192)
				{
					throw new CryptographicException(SR.GetString("WSE2398"));
				}
				base.Key = value;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x00043C02 File Offset: 0x00042C02
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x00043C1C File Offset: 0x00042C1C
		public override byte[] KeyBytes
		{
			get
			{
				if (this.Key != null)
				{
					return this.Key.Key;
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("KeyBytes");
				}
				if (value.Length != 24)
				{
					throw new CryptographicException(SR.GetString("WSE2399"));
				}
				TripleDES tripleDES = TripleDES.Create();
				tripleDES.KeySize = 192;
				tripleDES.Key = value;
				tripleDES.Padding = PaddingMode.None;
				base.Key = tripleDES;
			}
		}
	}
}
