using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000238 RID: 568
	public class PublicKeyEncSessionPacket : ContainedPacket
	{
		// Token: 0x06000DED RID: 3565 RVA: 0x00036818 File Offset: 0x00035818
		internal PublicKeyEncSessionPacket(BcpgInputStream bcpgIn)
		{
			this.version = bcpgIn.ReadByte();
			this.keyId |= (long)bcpgIn.ReadByte() << 56;
			this.keyId |= (long)bcpgIn.ReadByte() << 48;
			this.keyId |= (long)bcpgIn.ReadByte() << 40;
			this.keyId |= (long)bcpgIn.ReadByte() << 32;
			this.keyId |= (long)bcpgIn.ReadByte() << 24;
			this.keyId |= (long)bcpgIn.ReadByte() << 16;
			this.keyId |= (long)bcpgIn.ReadByte() << 8;
			this.keyId |= (long)((ulong)bcpgIn.ReadByte());
			this.algorithm = (PublicKeyAlgorithmTag)bcpgIn.ReadByte();
			PublicKeyAlgorithmTag publicKeyAlgorithmTag = this.algorithm;
			switch (publicKeyAlgorithmTag)
			{
			case PublicKeyAlgorithmTag.RsaGeneral:
			case PublicKeyAlgorithmTag.RsaEncrypt:
				this.data = new byte[][] { new MPInteger(bcpgIn).GetEncoded() };
				return;
			default:
				switch (publicKeyAlgorithmTag)
				{
				case PublicKeyAlgorithmTag.ElGamalEncrypt:
				case PublicKeyAlgorithmTag.ElGamalGeneral:
				{
					MPInteger mpinteger = new MPInteger(bcpgIn);
					MPInteger mpinteger2 = new MPInteger(bcpgIn);
					this.data = new byte[][]
					{
						mpinteger.GetEncoded(),
						mpinteger2.GetEncoded()
					};
					return;
				}
				case PublicKeyAlgorithmTag.EC:
					this.data = new byte[][] { Streams.ReadAll(bcpgIn) };
					return;
				}
				throw new IOException("unknown PGP public key algorithm encountered");
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0003699C File Offset: 0x0003599C
		public PublicKeyEncSessionPacket(long keyId, PublicKeyAlgorithmTag algorithm, byte[][] data)
		{
			this.version = 3;
			this.keyId = keyId;
			this.algorithm = algorithm;
			this.data = new byte[data.Length][];
			for (int i = 0; i < data.Length; i++)
			{
				this.data[i] = Arrays.Clone(data[i]);
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x000369F0 File Offset: 0x000359F0
		public int Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00036A04 File Offset: 0x00035A04
		public long KeyId
		{
			get
			{
				return this.keyId;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x00036A18 File Offset: 0x00035A18
		public PublicKeyAlgorithmTag Algorithm
		{
			get
			{
				return this.algorithm;
			}
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x00036A2C File Offset: 0x00035A2C
		public byte[][] GetEncSessionKey()
		{
			return this.data;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x00036A40 File Offset: 0x00035A40
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.WriteByte((byte)this.version);
			bcpgOutputStream.WriteLong(this.keyId);
			bcpgOutputStream.WriteByte((byte)this.algorithm);
			for (int i = 0; i < this.data.Length; i++)
			{
				bcpgOutputStream.Write(this.data[i]);
			}
			Platform.Dispose(bcpgOutputStream);
			bcpgOut.WritePacket(PacketTag.PublicKeyEncryptedSession, memoryStream.ToArray(), true);
		}

		// Token: 0x0400088F RID: 2191
		private int version;

		// Token: 0x04000890 RID: 2192
		private long keyId;

		// Token: 0x04000891 RID: 2193
		private PublicKeyAlgorithmTag algorithm;

		// Token: 0x04000892 RID: 2194
		private byte[][] data;
	}
}
