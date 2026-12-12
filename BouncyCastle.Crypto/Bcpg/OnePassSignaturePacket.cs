using System;
using System.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000234 RID: 564
	public class OnePassSignaturePacket : ContainedPacket
	{
		// Token: 0x06000DE3 RID: 3555 RVA: 0x000365DC File Offset: 0x000355DC
		internal OnePassSignaturePacket(BcpgInputStream bcpgIn)
		{
			this.version = bcpgIn.ReadByte();
			this.sigType = bcpgIn.ReadByte();
			this.hashAlgorithm = (HashAlgorithmTag)bcpgIn.ReadByte();
			this.keyAlgorithm = (PublicKeyAlgorithmTag)bcpgIn.ReadByte();
			this.keyId |= (long)bcpgIn.ReadByte() << 56;
			this.keyId |= (long)bcpgIn.ReadByte() << 48;
			this.keyId |= (long)bcpgIn.ReadByte() << 40;
			this.keyId |= (long)bcpgIn.ReadByte() << 32;
			this.keyId |= (long)bcpgIn.ReadByte() << 24;
			this.keyId |= (long)bcpgIn.ReadByte() << 16;
			this.keyId |= (long)bcpgIn.ReadByte() << 8;
			this.keyId |= (long)((ulong)bcpgIn.ReadByte());
			this.nested = bcpgIn.ReadByte();
		}

		// Token: 0x06000DE4 RID: 3556 RVA: 0x000366E0 File Offset: 0x000356E0
		public OnePassSignaturePacket(int sigType, HashAlgorithmTag hashAlgorithm, PublicKeyAlgorithmTag keyAlgorithm, long keyId, bool isNested)
		{
			this.version = 3;
			this.sigType = sigType;
			this.hashAlgorithm = hashAlgorithm;
			this.keyAlgorithm = keyAlgorithm;
			this.keyId = keyId;
			this.nested = (isNested ? 0 : 1);
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x00036728 File Offset: 0x00035728
		public int SignatureType
		{
			get
			{
				return this.sigType;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x0003673C File Offset: 0x0003573C
		public PublicKeyAlgorithmTag KeyAlgorithm
		{
			get
			{
				return this.keyAlgorithm;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00036750 File Offset: 0x00035750
		public HashAlgorithmTag HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00036764 File Offset: 0x00035764
		public long KeyId
		{
			get
			{
				return this.keyId;
			}
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x00036778 File Offset: 0x00035778
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.Write(new byte[]
			{
				(byte)this.version,
				(byte)this.sigType,
				(byte)this.hashAlgorithm,
				(byte)this.keyAlgorithm
			});
			bcpgOutputStream.WriteLong(this.keyId);
			bcpgOutputStream.WriteByte((byte)this.nested);
			bcpgOut.WritePacket(PacketTag.OnePassSignature, memoryStream.ToArray(), true);
		}

		// Token: 0x0400085B RID: 2139
		private int version;

		// Token: 0x0400085C RID: 2140
		private int sigType;

		// Token: 0x0400085D RID: 2141
		private HashAlgorithmTag hashAlgorithm;

		// Token: 0x0400085E RID: 2142
		private PublicKeyAlgorithmTag keyAlgorithm;

		// Token: 0x0400085F RID: 2143
		private long keyId;

		// Token: 0x04000860 RID: 2144
		private int nested;
	}
}
