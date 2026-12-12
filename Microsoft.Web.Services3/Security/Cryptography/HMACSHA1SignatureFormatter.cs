using System;
using System.IO;
using System.Security.Cryptography;

namespace Microsoft.Web.Services3.Security.Cryptography
{
	// Token: 0x02000211 RID: 529
	public sealed class HMACSHA1SignatureFormatter : KeyedHashSignatureFormatter
	{
		// Token: 0x06000F1F RID: 3871 RVA: 0x00042A74 File Offset: 0x00041A74
		public HMACSHA1SignatureFormatter()
		{
		}

		// Token: 0x06000F20 RID: 3872 RVA: 0x00042A7C File Offset: 0x00041A7C
		public HMACSHA1SignatureFormatter(byte[] key)
		{
			this.Key = key;
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000F21 RID: 3873 RVA: 0x00042A8B File Offset: 0x00041A8B
		public override string AlgorithmURI
		{
			get
			{
				return "http://www.w3.org/2000/09/xmldsig#hmac-sha1";
			}
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00042A94 File Offset: 0x00041A94
		public override byte[] Sign(byte[] data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			HMACSHA1 hmacsha = new HMACSHA1(this._key);
			return hmacsha.ComputeHash(data);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00042AC4 File Offset: 0x00041AC4
		public override byte[] Sign(Stream data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			HMACSHA1 hmacsha = new HMACSHA1(this._key);
			return hmacsha.ComputeHash(data);
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x00042AF2 File Offset: 0x00041AF2
		// (set) Token: 0x06000F25 RID: 3877 RVA: 0x00042B0E File Offset: 0x00041B0E
		public override byte[] Key
		{
			get
			{
				if (this._key != null)
				{
					return (byte[])this._key.Clone();
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				this._key = (byte[])value.Clone();
			}
		}

		// Token: 0x06000F26 RID: 3878 RVA: 0x00042B2C File Offset: 0x00041B2C
		public override bool Verify(byte[] signature, byte[] data)
		{
			if (signature == null || signature.Length == 0)
			{
				throw new ArgumentNullException("signature");
			}
			if (data == null || data.Length == 0)
			{
				throw new ArgumentNullException("data");
			}
			HMACSHA1 hmacsha = new HMACSHA1(this._key);
			hmacsha.ComputeHash(data);
			if (hmacsha.Hash.Length != signature.Length)
			{
				return false;
			}
			for (int i = 0; i < signature.Length; i++)
			{
				if (hmacsha.Hash[i] != signature[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000F27 RID: 3879 RVA: 0x00042BA0 File Offset: 0x00041BA0
		public override bool Verify(byte[] signature, Stream data)
		{
			if (signature == null || signature.Length == 0)
			{
				throw new ArgumentNullException("signature");
			}
			if (data == null || data.Length == 0L)
			{
				throw new ArgumentNullException("data");
			}
			HMACSHA1 hmacsha = new HMACSHA1(this._key);
			hmacsha.ComputeHash(data);
			if (hmacsha.Hash.Length != signature.Length)
			{
				return false;
			}
			for (int i = 0; i < signature.Length; i++)
			{
				if (hmacsha.Hash[i] != signature[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x04000927 RID: 2343
		private byte[] _key;
	}
}
