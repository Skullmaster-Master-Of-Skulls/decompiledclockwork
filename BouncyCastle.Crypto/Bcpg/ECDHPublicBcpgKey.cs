using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Math.EC;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000229 RID: 553
	public class ECDHPublicBcpgKey : ECPublicBcpgKey
	{
		// Token: 0x06000DB0 RID: 3504 RVA: 0x00035DFC File Offset: 0x00034DFC
		public ECDHPublicBcpgKey(BcpgInputStream bcpgIn)
			: base(bcpgIn)
		{
			int num = bcpgIn.ReadByte();
			byte[] array = new byte[num];
			if (array.Length != 3)
			{
				throw new InvalidOperationException("kdf parameters size of 3 expected.");
			}
			bcpgIn.ReadFully(array);
			this.reserved = array[0];
			this.hashFunctionId = (HashAlgorithmTag)array[1];
			this.symAlgorithmId = (SymmetricKeyAlgorithmTag)array[2];
			this.VerifyHashAlgorithm();
			this.VerifySymmetricKeyAlgorithm();
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x00035E60 File Offset: 0x00034E60
		public ECDHPublicBcpgKey(DerObjectIdentifier oid, ECPoint point, HashAlgorithmTag hashAlgorithm, SymmetricKeyAlgorithmTag symmetricKeyAlgorithm)
			: base(oid, point)
		{
			this.reserved = 1;
			this.hashFunctionId = hashAlgorithm;
			this.symAlgorithmId = symmetricKeyAlgorithm;
			this.VerifyHashAlgorithm();
			this.VerifySymmetricKeyAlgorithm();
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00035E98 File Offset: 0x00034E98
		public virtual byte Reserved
		{
			get
			{
				return this.reserved;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00035EAC File Offset: 0x00034EAC
		public virtual HashAlgorithmTag HashAlgorithm
		{
			get
			{
				return this.hashFunctionId;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x00035EC0 File Offset: 0x00034EC0
		public virtual SymmetricKeyAlgorithmTag SymmetricKeyAlgorithm
		{
			get
			{
				return this.symAlgorithmId;
			}
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x00035ED4 File Offset: 0x00034ED4
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			base.Encode(bcpgOut);
			bcpgOut.WriteByte(3);
			bcpgOut.WriteByte(this.reserved);
			bcpgOut.WriteByte((byte)this.hashFunctionId);
			bcpgOut.WriteByte((byte)this.symAlgorithmId);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x00035F18 File Offset: 0x00034F18
		private void VerifyHashAlgorithm()
		{
			switch (this.hashFunctionId)
			{
			case HashAlgorithmTag.Sha256:
			case HashAlgorithmTag.Sha384:
			case HashAlgorithmTag.Sha512:
				return;
			default:
				throw new InvalidOperationException("Hash algorithm must be SHA-256 or stronger.");
			}
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00035F4C File Offset: 0x00034F4C
		private void VerifySymmetricKeyAlgorithm()
		{
			switch (this.symAlgorithmId)
			{
			case SymmetricKeyAlgorithmTag.Aes128:
			case SymmetricKeyAlgorithmTag.Aes192:
			case SymmetricKeyAlgorithmTag.Aes256:
				return;
			default:
				throw new InvalidOperationException("Symmetric key algorithm must be AES-128 or stronger.");
			}
		}

		// Token: 0x0400083F RID: 2111
		private byte reserved;

		// Token: 0x04000840 RID: 2112
		private HashAlgorithmTag hashFunctionId;

		// Token: 0x04000841 RID: 2113
		private SymmetricKeyAlgorithmTag symAlgorithmId;
	}
}
