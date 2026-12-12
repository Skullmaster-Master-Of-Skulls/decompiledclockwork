using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000478 RID: 1144
	public class SignatureAndHashAlgorithm
	{
		// Token: 0x06001E4D RID: 7757 RVA: 0x0009F310 File Offset: 0x0009E310
		public SignatureAndHashAlgorithm(byte hash, byte signature)
		{
			if (!TlsUtilities.IsValidUint8((int)hash))
			{
				throw new ArgumentException("should be a uint8", "hash");
			}
			if (!TlsUtilities.IsValidUint8((int)signature))
			{
				throw new ArgumentException("should be a uint8", "signature");
			}
			if (signature == 0)
			{
				throw new ArgumentException("MUST NOT be \"anonymous\"", "signature");
			}
			this.mHash = hash;
			this.mSignature = signature;
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x06001E4E RID: 7758 RVA: 0x0009F374 File Offset: 0x0009E374
		public virtual byte Hash
		{
			get
			{
				return this.mHash;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001E4F RID: 7759 RVA: 0x0009F388 File Offset: 0x0009E388
		public virtual byte Signature
		{
			get
			{
				return this.mSignature;
			}
		}

		// Token: 0x06001E50 RID: 7760 RVA: 0x0009F39C File Offset: 0x0009E39C
		public override bool Equals(object obj)
		{
			if (!(obj is SignatureAndHashAlgorithm))
			{
				return false;
			}
			SignatureAndHashAlgorithm signatureAndHashAlgorithm = (SignatureAndHashAlgorithm)obj;
			return signatureAndHashAlgorithm.Hash == this.Hash && signatureAndHashAlgorithm.Signature == this.Signature;
		}

		// Token: 0x06001E51 RID: 7761 RVA: 0x0009F3D8 File Offset: 0x0009E3D8
		public override int GetHashCode()
		{
			return ((int)this.Hash << 16) | (int)this.Signature;
		}

		// Token: 0x06001E52 RID: 7762 RVA: 0x0009F3F8 File Offset: 0x0009E3F8
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint8(this.Hash, output);
			TlsUtilities.WriteUint8(this.Signature, output);
		}

		// Token: 0x06001E53 RID: 7763 RVA: 0x0009F420 File Offset: 0x0009E420
		public static SignatureAndHashAlgorithm Parse(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			byte b2 = TlsUtilities.ReadUint8(input);
			return new SignatureAndHashAlgorithm(b, b2);
		}

		// Token: 0x040013BB RID: 5051
		protected readonly byte mHash;

		// Token: 0x040013BC RID: 5052
		protected readonly byte mSignature;
	}
}
