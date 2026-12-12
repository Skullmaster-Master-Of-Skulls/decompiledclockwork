using System;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x020001FB RID: 507
	public abstract class AES : SymmetricKeyAlgorithm
	{
		// Token: 0x06000EA0 RID: 3744 RVA: 0x00041924 File Offset: 0x00040924
		protected AES()
		{
		}

		// Token: 0x06000EA1 RID: 3745 RVA: 0x0004192C File Offset: 0x0004092C
		protected AES(Rijndael key)
			: base(key)
		{
		}

		// Token: 0x06000EA2 RID: 3746 RVA: 0x00041935 File Offset: 0x00040935
		protected AES(byte[] keyBytes)
			: base(keyBytes)
		{
		}

		// Token: 0x06000EA3 RID: 3747 RVA: 0x00041940 File Offset: 0x00040940
		public override void GenerateKey()
		{
			Rijndael rijndael = Rijndael.Create();
			rijndael.KeySize = this.KeySize;
			rijndael.Padding = PaddingMode.None;
			rijndael.GenerateKey();
			this._key = rijndael;
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000EA4 RID: 3748 RVA: 0x00041973 File Offset: 0x00040973
		// (set) Token: 0x06000EA5 RID: 3749 RVA: 0x0004197C File Offset: 0x0004097C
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
				if (!(value is Rijndael))
				{
					throw new ArgumentException(SR.GetString("WSE2350"));
				}
				if (value.KeySize != this.KeySize)
				{
					throw new ArgumentException(SR.GetString("WSE2349"));
				}
				this._key = (Rijndael)value;
				this._key.Padding = PaddingMode.None;
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x000419E5 File Offset: 0x000409E5
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x00041A0C File Offset: 0x00040A0C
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
					throw new ArgumentException(SR.GetString("WSE2351", new object[] { this.KeySize >> 3 }));
				}
				if (this._key == null)
				{
					this._key = Rijndael.Create();
					this._key.KeySize = this.KeySize;
					this._key.Padding = PaddingMode.None;
				}
				this._key.Key = value.Clone() as byte[];
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x00041AA4 File Offset: 0x00040AA4
		public override SignatureFormatter SignatureFormatter
		{
			get
			{
				if (this.Key == null)
				{
					this.GenerateKey();
				}
				KeyedHashSignatureFormatter keyedHashSignatureFormatter = KeyAlgorithm.CreateSignatureFormatter("http://www.w3.org/2000/09/xmldsig#hmac-sha1") as KeyedHashSignatureFormatter;
				if (keyedHashSignatureFormatter == null)
				{
					throw new CryptographicException(SR.GetString("WSE2352", new object[] { "http://www.w3.org/2000/09/xmldsig#hmac-sha1" }));
				}
				keyedHashSignatureFormatter.Key = this._key.Key;
				return keyedHashSignatureFormatter;
			}
		}

		// Token: 0x04000921 RID: 2337
		private Rijndael _key;
	}
}
