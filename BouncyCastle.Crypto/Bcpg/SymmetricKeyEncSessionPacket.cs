using System;
using System.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000246 RID: 582
	public class SymmetricKeyEncSessionPacket : ContainedPacket
	{
		// Token: 0x06000E45 RID: 3653 RVA: 0x00038310 File Offset: 0x00037310
		public SymmetricKeyEncSessionPacket(BcpgInputStream bcpgIn)
		{
			this.version = bcpgIn.ReadByte();
			this.encAlgorithm = (SymmetricKeyAlgorithmTag)bcpgIn.ReadByte();
			this.s2k = new S2k(bcpgIn);
			this.secKeyData = bcpgIn.ReadAll();
		}

		// Token: 0x06000E46 RID: 3654 RVA: 0x00038354 File Offset: 0x00037354
		public SymmetricKeyEncSessionPacket(SymmetricKeyAlgorithmTag encAlgorithm, S2k s2k, byte[] secKeyData)
		{
			this.version = 4;
			this.encAlgorithm = encAlgorithm;
			this.s2k = s2k;
			this.secKeyData = secKeyData;
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00038384 File Offset: 0x00037384
		public SymmetricKeyAlgorithmTag EncAlgorithm
		{
			get
			{
				return this.encAlgorithm;
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x00038398 File Offset: 0x00037398
		public S2k S2k
		{
			get
			{
				return this.s2k;
			}
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000383AC File Offset: 0x000373AC
		public byte[] GetSecKeyData()
		{
			return this.secKeyData;
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x000383C0 File Offset: 0x000373C0
		public int Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x06000E4B RID: 3659 RVA: 0x000383D4 File Offset: 0x000373D4
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.Write(new byte[]
			{
				(byte)this.version,
				(byte)this.encAlgorithm
			});
			bcpgOutputStream.WriteObject(this.s2k);
			if (this.secKeyData != null && this.secKeyData.Length > 0)
			{
				bcpgOutputStream.Write(this.secKeyData);
			}
			bcpgOut.WritePacket(PacketTag.SymmetricKeyEncryptedSessionKey, memoryStream.ToArray(), true);
		}

		// Token: 0x040008EB RID: 2283
		private int version;

		// Token: 0x040008EC RID: 2284
		private SymmetricKeyAlgorithmTag encAlgorithm;

		// Token: 0x040008ED RID: 2285
		private S2k s2k;

		// Token: 0x040008EE RID: 2286
		private readonly byte[] secKeyData;
	}
}
