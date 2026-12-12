using System;
using System.IO;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000239 RID: 569
	public class PublicKeyPacket : ContainedPacket
	{
		// Token: 0x06000DF4 RID: 3572 RVA: 0x00036AB8 File Offset: 0x00035AB8
		internal PublicKeyPacket(BcpgInputStream bcpgIn)
		{
			this.version = bcpgIn.ReadByte();
			this.time = (long)((ulong)((bcpgIn.ReadByte() << 24) | (bcpgIn.ReadByte() << 16) | (bcpgIn.ReadByte() << 8) | bcpgIn.ReadByte()));
			if (this.version <= 3)
			{
				this.validDays = (bcpgIn.ReadByte() << 8) | bcpgIn.ReadByte();
			}
			this.algorithm = (PublicKeyAlgorithmTag)bcpgIn.ReadByte();
			PublicKeyAlgorithmTag publicKeyAlgorithmTag = this.algorithm;
			switch (publicKeyAlgorithmTag)
			{
			case PublicKeyAlgorithmTag.RsaGeneral:
			case PublicKeyAlgorithmTag.RsaEncrypt:
			case PublicKeyAlgorithmTag.RsaSign:
				this.key = new RsaPublicBcpgKey(bcpgIn);
				return;
			default:
				switch (publicKeyAlgorithmTag)
				{
				case PublicKeyAlgorithmTag.ElGamalEncrypt:
				case PublicKeyAlgorithmTag.ElGamalGeneral:
					this.key = new ElGamalPublicBcpgKey(bcpgIn);
					return;
				case PublicKeyAlgorithmTag.Dsa:
					this.key = new DsaPublicBcpgKey(bcpgIn);
					return;
				case PublicKeyAlgorithmTag.EC:
					this.key = new ECDHPublicBcpgKey(bcpgIn);
					return;
				case PublicKeyAlgorithmTag.ECDsa:
					this.key = new ECDsaPublicBcpgKey(bcpgIn);
					return;
				default:
					throw new IOException("unknown PGP public key algorithm encountered");
				}
				break;
			}
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x00036BB0 File Offset: 0x00035BB0
		public PublicKeyPacket(PublicKeyAlgorithmTag algorithm, DateTime time, IBcpgKey key)
		{
			this.version = 4;
			this.time = DateTimeUtilities.DateTimeToUnixMs(time) / 1000L;
			this.algorithm = algorithm;
			this.key = key;
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00036BEC File Offset: 0x00035BEC
		public virtual int Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x00036C00 File Offset: 0x00035C00
		public virtual PublicKeyAlgorithmTag Algorithm
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x00036C14 File Offset: 0x00035C14
		public virtual int ValidDays
		{
			get
			{
				return this.validDays;
			}
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x00036C28 File Offset: 0x00035C28
		public virtual DateTime GetTime()
		{
			return DateTimeUtilities.UnixMsToDateTime(this.time * 1000L);
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x00036C48 File Offset: 0x00035C48
		public virtual IBcpgKey Key
		{
			get
			{
				return this.key;
			}
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x00036C5C File Offset: 0x00035C5C
		public virtual byte[] GetEncodedContents()
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.WriteByte((byte)this.version);
			bcpgOutputStream.WriteInt((int)this.time);
			if (this.version <= 3)
			{
				bcpgOutputStream.WriteShort((short)this.validDays);
			}
			bcpgOutputStream.WriteByte((byte)this.algorithm);
			bcpgOutputStream.WriteObject((BcpgObject)this.key);
			return memoryStream.ToArray();
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x00036CCC File Offset: 0x00035CCC
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			bcpgOut.WritePacket(PacketTag.PublicKey, this.GetEncodedContents(), true);
		}

		// Token: 0x04000893 RID: 2195
		private int version;

		// Token: 0x04000894 RID: 2196
		private long time;

		// Token: 0x04000895 RID: 2197
		private int validDays;

		// Token: 0x04000896 RID: 2198
		private PublicKeyAlgorithmTag algorithm;

		// Token: 0x04000897 RID: 2199
		private IBcpgKey key;
	}
}
