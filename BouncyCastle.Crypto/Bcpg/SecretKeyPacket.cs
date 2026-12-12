using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200023E RID: 574
	public class SecretKeyPacket : ContainedPacket
	{
		// Token: 0x06000E1E RID: 3614 RVA: 0x00037340 File Offset: 0x00036340
		internal SecretKeyPacket(BcpgInputStream bcpgIn)
		{
			if (this is SecretSubkeyPacket)
			{
				this.pubKeyPacket = new PublicSubkeyPacket(bcpgIn);
			}
			else
			{
				this.pubKeyPacket = new PublicKeyPacket(bcpgIn);
			}
			this.s2kUsage = bcpgIn.ReadByte();
			if (this.s2kUsage == 255 || this.s2kUsage == 254)
			{
				this.encAlgorithm = (SymmetricKeyAlgorithmTag)bcpgIn.ReadByte();
				this.s2k = new S2k(bcpgIn);
			}
			else
			{
				this.encAlgorithm = (SymmetricKeyAlgorithmTag)this.s2kUsage;
			}
			if ((this.s2k == null || this.s2k.Type != 101 || this.s2k.ProtectionMode != 1) && this.s2kUsage != 0)
			{
				if (this.encAlgorithm < SymmetricKeyAlgorithmTag.Aes128)
				{
					this.iv = new byte[8];
				}
				else
				{
					this.iv = new byte[16];
				}
				bcpgIn.ReadFully(this.iv);
			}
			this.secKeyData = bcpgIn.ReadAll();
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x0003742C File Offset: 0x0003642C
		public SecretKeyPacket(PublicKeyPacket pubKeyPacket, SymmetricKeyAlgorithmTag encAlgorithm, S2k s2k, byte[] iv, byte[] secKeyData)
		{
			this.pubKeyPacket = pubKeyPacket;
			this.encAlgorithm = encAlgorithm;
			if (encAlgorithm != SymmetricKeyAlgorithmTag.Null)
			{
				this.s2kUsage = 255;
			}
			else
			{
				this.s2kUsage = 0;
			}
			this.s2k = s2k;
			this.iv = Arrays.Clone(iv);
			this.secKeyData = secKeyData;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00037480 File Offset: 0x00036480
		public SecretKeyPacket(PublicKeyPacket pubKeyPacket, SymmetricKeyAlgorithmTag encAlgorithm, int s2kUsage, S2k s2k, byte[] iv, byte[] secKeyData)
		{
			this.pubKeyPacket = pubKeyPacket;
			this.encAlgorithm = encAlgorithm;
			this.s2kUsage = s2kUsage;
			this.s2k = s2k;
			this.iv = Arrays.Clone(iv);
			this.secKeyData = secKeyData;
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000E21 RID: 3617 RVA: 0x000374C8 File Offset: 0x000364C8
		public SymmetricKeyAlgorithmTag EncAlgorithm
		{
			get
			{
				return this.encAlgorithm;
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x000374DC File Offset: 0x000364DC
		public int S2kUsage
		{
			get
			{
				return this.s2kUsage;
			}
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x000374F0 File Offset: 0x000364F0
		public byte[] GetIV()
		{
			return Arrays.Clone(this.iv);
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x00037508 File Offset: 0x00036508
		public S2k S2k
		{
			get
			{
				return this.s2k;
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0003751C File Offset: 0x0003651C
		public PublicKeyPacket PublicKeyPacket
		{
			get
			{
				return this.pubKeyPacket;
			}
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x00037530 File Offset: 0x00036530
		public byte[] GetSecretKeyData()
		{
			return this.secKeyData;
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00037544 File Offset: 0x00036544
		public byte[] GetEncodedContents()
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.Write(this.pubKeyPacket.GetEncodedContents());
			bcpgOutputStream.WriteByte((byte)this.s2kUsage);
			if (this.s2kUsage == 255 || this.s2kUsage == 254)
			{
				bcpgOutputStream.WriteByte((byte)this.encAlgorithm);
				bcpgOutputStream.WriteObject(this.s2k);
			}
			if (this.iv != null)
			{
				bcpgOutputStream.Write(this.iv);
			}
			if (this.secKeyData != null && this.secKeyData.Length > 0)
			{
				bcpgOutputStream.Write(this.secKeyData);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x000375E8 File Offset: 0x000365E8
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.SecretKey, this.GetEncodedContents(), true);
		}

		// Token: 0x040008AD RID: 2221
		public const int UsageNone = 0;

		// Token: 0x040008AE RID: 2222
		public const int UsageChecksum = 255;

		// Token: 0x040008AF RID: 2223
		public const int UsageSha1 = 254;

		// Token: 0x040008B0 RID: 2224
		private PublicKeyPacket pubKeyPacket;

		// Token: 0x040008B1 RID: 2225
		private readonly byte[] secKeyData;

		// Token: 0x040008B2 RID: 2226
		private int s2kUsage;

		// Token: 0x040008B3 RID: 2227
		private SymmetricKeyAlgorithmTag encAlgorithm;

		// Token: 0x040008B4 RID: 2228
		private S2k s2k;

		// Token: 0x040008B5 RID: 2229
		private byte[] iv;
	}
}
