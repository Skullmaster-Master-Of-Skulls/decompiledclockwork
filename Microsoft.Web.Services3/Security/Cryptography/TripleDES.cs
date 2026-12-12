using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x0200021C RID: 540
	public sealed class TripleDES : SymmetricKeyAlgorithm
	{
		// Token: 0x06000F61 RID: 3937 RVA: 0x000438F3 File Offset: 0x000428F3
		public TripleDES()
		{
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x000438FB File Offset: 0x000428FB
		public TripleDES(SymmetricAlgorithm key)
			: base(key)
		{
		}

		// Token: 0x06000F63 RID: 3939 RVA: 0x00043904 File Offset: 0x00042904
		public TripleDES(byte[] keyBytes)
			: base(keyBytes)
		{
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000F64 RID: 3940 RVA: 0x00043910 File Offset: 0x00042910
		public override EncryptionFormatter EncryptionFormatter
		{
			get
			{
				if (this._key == null)
				{
					this.GenerateKey();
				}
				SymmetricEncryptionFormatter symmetricEncryptionFormatter = KeyAlgorithm.CreateEncryptionFormatter("http://www.w3.org/2001/04/xmlenc#tripledes-cbc") as SymmetricEncryptionFormatter;
				if (symmetricEncryptionFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2391", new object[] { "http://www.w3.org/2001/04/xmlenc#tripledes-cbc" }));
				}
				symmetricEncryptionFormatter.Key = this._key;
				return symmetricEncryptionFormatter;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0004396C File Offset: 0x0004296C
		public override KeyExchangeFormatter KeyExchangeFormatter
		{
			get
			{
				if (this._key == null)
				{
					this.GenerateKey();
				}
				SymmetricKeyExchangeFormatter symmetricKeyExchangeFormatter = KeyAlgorithm.CreateKeyExchangeFormatter("http://www.w3.org/2001/04/xmlenc#kw-tripledes") as SymmetricKeyExchangeFormatter;
				if (symmetricKeyExchangeFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2396") + "http://www.w3.org/2001/04/xmlenc#kw-tripledes");
				}
				symmetricKeyExchangeFormatter.Key = this._key;
				return symmetricKeyExchangeFormatter;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x000439C4 File Offset: 0x000429C4
		public override SignatureFormatter SignatureFormatter
		{
			get
			{
				if (this._key == null)
				{
					this.GenerateKey();
				}
				KeyedHashSignatureFormatter keyedHashSignatureFormatter = KeyAlgorithm.CreateSignatureFormatter("http://www.w3.org/2000/09/xmldsig#hmac-sha1") as KeyedHashSignatureFormatter;
				if (keyedHashSignatureFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2397", new object[] { "http://www.w3.org/2000/09/xmldsig#hmac-sha1" }));
				}
				keyedHashSignatureFormatter.Key = this._key.Key;
				return keyedHashSignatureFormatter;
			}
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x00043A24 File Offset: 0x00042A24
		public override void GenerateKey()
		{
			TripleDES tripleDES = TripleDES.Create();
			tripleDES.Padding = PaddingMode.None;
			tripleDES.KeySize = this.KeySize;
			tripleDES.GenerateKey();
			this._key = tripleDES;
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x00043A57 File Offset: 0x00042A57
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x00043A60 File Offset: 0x00042A60
		public override SymmetricAlgorithm Key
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
				if (!(value is TripleDES))
				{
					throw new ArgumentException(SR.GetString("WSE2393"));
				}
				if (value.KeySize != this.KeySize)
				{
					throw new ArgumentException(SR.GetString("WSE2392"));
				}
				this._key = (TripleDES)value;
				this._key.Padding = PaddingMode.None;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00043AC9 File Offset: 0x00042AC9
		public override int KeySize
		{
			get
			{
				return 192;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x00043AD0 File Offset: 0x00042AD0
		// (set) Token: 0x06000F6C RID: 3948 RVA: 0x00043AF8 File Offset: 0x00042AF8
		public override byte[] KeyBytes
		{
			get
			{
				if (this._key == null)
				{
					this.GenerateKey();
				}
				return this._key.Key.Clone() as byte[];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("KeyBytes");
				}
				if (value.Length != this.KeySize >> 3)
				{
					throw new ArgumentException(SR.GetString("WSE2394"));
				}
				if (TripleDES.IsWeakKey(value))
				{
					throw new ArgumentException(SR.GetString("WSE2395"));
				}
				if (this._key == null)
				{
					this._key = TripleDES.Create();
					this._key.Padding = PaddingMode.None;
					this._key.KeySize = this.KeySize;
				}
				this._key.Key = value.Clone() as byte[];
			}
		}

		// Token: 0x04000938 RID: 2360
		private TripleDES _key;
	}
}
