using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x02000240 RID: 576
	public class SignaturePacket : ContainedPacket
	{
		// Token: 0x06000E2D RID: 3629 RVA: 0x0003766C File Offset: 0x0003666C
		internal SignaturePacket(BcpgInputStream bcpgIn)
		{
			this.version = bcpgIn.ReadByte();
			if (this.version == 3 || this.version == 2)
			{
				bcpgIn.ReadByte();
				this.signatureType = bcpgIn.ReadByte();
				this.creationTime = (((long)bcpgIn.ReadByte() << 24) | ((long)bcpgIn.ReadByte() << 16) | ((long)bcpgIn.ReadByte() << 8) | (long)((ulong)bcpgIn.ReadByte())) * 1000L;
				this.keyId |= (long)bcpgIn.ReadByte() << 56;
				this.keyId |= (long)bcpgIn.ReadByte() << 48;
				this.keyId |= (long)bcpgIn.ReadByte() << 40;
				this.keyId |= (long)bcpgIn.ReadByte() << 32;
				this.keyId |= (long)bcpgIn.ReadByte() << 24;
				this.keyId |= (long)bcpgIn.ReadByte() << 16;
				this.keyId |= (long)bcpgIn.ReadByte() << 8;
				this.keyId |= (long)((ulong)bcpgIn.ReadByte());
				this.keyAlgorithm = (PublicKeyAlgorithmTag)bcpgIn.ReadByte();
				this.hashAlgorithm = (HashAlgorithmTag)bcpgIn.ReadByte();
			}
			else
			{
				if (this.version != 4)
				{
					throw new Exception("unsupported version: " + this.version);
				}
				this.signatureType = bcpgIn.ReadByte();
				this.keyAlgorithm = (PublicKeyAlgorithmTag)bcpgIn.ReadByte();
				this.hashAlgorithm = (HashAlgorithmTag)bcpgIn.ReadByte();
				int num = (bcpgIn.ReadByte() << 8) | bcpgIn.ReadByte();
				byte[] array = new byte[num];
				bcpgIn.ReadFully(array);
				SignatureSubpacketsParser signatureSubpacketsParser = new SignatureSubpacketsParser(new MemoryStream(array, false));
				IList list = Platform.CreateArrayList();
				SignatureSubpacket signatureSubpacket;
				while ((signatureSubpacket = signatureSubpacketsParser.ReadPacket()) != null)
				{
					list.Add(signatureSubpacket);
				}
				this.hashedData = new SignatureSubpacket[list.Count];
				for (int num2 = 0; num2 != this.hashedData.Length; num2++)
				{
					SignatureSubpacket signatureSubpacket2 = (SignatureSubpacket)list[num2];
					if (signatureSubpacket2 is IssuerKeyId)
					{
						this.keyId = ((IssuerKeyId)signatureSubpacket2).KeyId;
					}
					else if (signatureSubpacket2 is SignatureCreationTime)
					{
						this.creationTime = DateTimeUtilities.DateTimeToUnixMs(((SignatureCreationTime)signatureSubpacket2).GetTime());
					}
					this.hashedData[num2] = signatureSubpacket2;
				}
				int num3 = (bcpgIn.ReadByte() << 8) | bcpgIn.ReadByte();
				byte[] array2 = new byte[num3];
				bcpgIn.ReadFully(array2);
				signatureSubpacketsParser = new SignatureSubpacketsParser(new MemoryStream(array2, false));
				list.Clear();
				while ((signatureSubpacket = signatureSubpacketsParser.ReadPacket()) != null)
				{
					list.Add(signatureSubpacket);
				}
				this.unhashedData = new SignatureSubpacket[list.Count];
				for (int num4 = 0; num4 != this.unhashedData.Length; num4++)
				{
					SignatureSubpacket signatureSubpacket3 = (SignatureSubpacket)list[num4];
					if (signatureSubpacket3 is IssuerKeyId)
					{
						this.keyId = ((IssuerKeyId)signatureSubpacket3).KeyId;
					}
					this.unhashedData[num4] = signatureSubpacket3;
				}
			}
			this.fingerprint = new byte[2];
			bcpgIn.ReadFully(this.fingerprint);
			PublicKeyAlgorithmTag publicKeyAlgorithmTag = this.keyAlgorithm;
			switch (publicKeyAlgorithmTag)
			{
			case PublicKeyAlgorithmTag.RsaGeneral:
			case PublicKeyAlgorithmTag.RsaSign:
			{
				MPInteger mpinteger = new MPInteger(bcpgIn);
				this.signature = new MPInteger[] { mpinteger };
				return;
			}
			case PublicKeyAlgorithmTag.RsaEncrypt:
				break;
			default:
				switch (publicKeyAlgorithmTag)
				{
				case PublicKeyAlgorithmTag.ElGamalEncrypt:
				case PublicKeyAlgorithmTag.ElGamalGeneral:
				{
					MPInteger mpinteger2 = new MPInteger(bcpgIn);
					MPInteger mpinteger3 = new MPInteger(bcpgIn);
					MPInteger mpinteger4 = new MPInteger(bcpgIn);
					this.signature = new MPInteger[] { mpinteger2, mpinteger3, mpinteger4 };
					return;
				}
				case PublicKeyAlgorithmTag.Dsa:
				{
					MPInteger mpinteger5 = new MPInteger(bcpgIn);
					MPInteger mpinteger6 = new MPInteger(bcpgIn);
					this.signature = new MPInteger[] { mpinteger5, mpinteger6 };
					return;
				}
				case PublicKeyAlgorithmTag.ECDsa:
				{
					MPInteger mpinteger7 = new MPInteger(bcpgIn);
					MPInteger mpinteger8 = new MPInteger(bcpgIn);
					this.signature = new MPInteger[] { mpinteger7, mpinteger8 };
					return;
				}
				}
				break;
			}
			if (this.keyAlgorithm >= PublicKeyAlgorithmTag.Experimental_1 && this.keyAlgorithm <= PublicKeyAlgorithmTag.Experimental_11)
			{
				this.signature = null;
				MemoryStream memoryStream = new MemoryStream();
				int num5;
				while ((num5 = bcpgIn.ReadByte()) >= 0)
				{
					memoryStream.WriteByte((byte)num5);
				}
				this.signatureEncoding = memoryStream.ToArray();
				return;
			}
			throw new IOException("unknown signature key algorithm: " + this.keyAlgorithm);
		}

		// Token: 0x06000E2E RID: 3630 RVA: 0x00037AE4 File Offset: 0x00036AE4
		public SignaturePacket(int signatureType, long keyId, PublicKeyAlgorithmTag keyAlgorithm, HashAlgorithmTag hashAlgorithm, SignatureSubpacket[] hashedData, SignatureSubpacket[] unhashedData, byte[] fingerprint, MPInteger[] signature)
			: this(4, signatureType, keyId, keyAlgorithm, hashAlgorithm, hashedData, unhashedData, fingerprint, signature)
		{
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x00037B08 File Offset: 0x00036B08
		public SignaturePacket(int version, int signatureType, long keyId, PublicKeyAlgorithmTag keyAlgorithm, HashAlgorithmTag hashAlgorithm, long creationTime, byte[] fingerprint, MPInteger[] signature)
			: this(version, signatureType, keyId, keyAlgorithm, hashAlgorithm, null, null, fingerprint, signature)
		{
			this.creationTime = creationTime;
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00037B30 File Offset: 0x00036B30
		public SignaturePacket(int version, int signatureType, long keyId, PublicKeyAlgorithmTag keyAlgorithm, HashAlgorithmTag hashAlgorithm, SignatureSubpacket[] hashedData, SignatureSubpacket[] unhashedData, byte[] fingerprint, MPInteger[] signature)
		{
			this.version = version;
			this.signatureType = signatureType;
			this.keyId = keyId;
			this.keyAlgorithm = keyAlgorithm;
			this.hashAlgorithm = hashAlgorithm;
			this.hashedData = hashedData;
			this.unhashedData = unhashedData;
			this.fingerprint = fingerprint;
			this.signature = signature;
			if (hashedData != null)
			{
				this.setCreationTime();
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x00037B94 File Offset: 0x00036B94
		public int Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x00037BA8 File Offset: 0x00036BA8
		public int SignatureType
		{
			get
			{
				return this.signatureType;
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x00037BBC File Offset: 0x00036BBC
		public long KeyId
		{
			get
			{
				return this.keyId;
			}
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00037BD0 File Offset: 0x00036BD0
		public byte[] GetSignatureTrailer()
		{
			byte[] array;
			if (this.version == 3)
			{
				array = new byte[5];
				long num = this.creationTime / 1000L;
				array[0] = (byte)this.signatureType;
				array[1] = (byte)(num >> 24);
				array[2] = (byte)(num >> 16);
				array[3] = (byte)(num >> 8);
				array[4] = (byte)num;
			}
			else
			{
				MemoryStream memoryStream = new MemoryStream();
				memoryStream.WriteByte((byte)this.Version);
				memoryStream.WriteByte((byte)this.SignatureType);
				memoryStream.WriteByte((byte)this.KeyAlgorithm);
				memoryStream.WriteByte((byte)this.HashAlgorithm);
				MemoryStream memoryStream2 = new MemoryStream();
				SignatureSubpacket[] hashedSubPackets = this.GetHashedSubPackets();
				for (int num2 = 0; num2 != hashedSubPackets.Length; num2++)
				{
					hashedSubPackets[num2].Encode(memoryStream2);
				}
				byte[] array2 = memoryStream2.ToArray();
				memoryStream.WriteByte((byte)(array2.Length >> 8));
				memoryStream.WriteByte((byte)array2.Length);
				memoryStream.Write(array2, 0, array2.Length);
				byte[] array3 = memoryStream.ToArray();
				memoryStream.WriteByte((byte)this.Version);
				memoryStream.WriteByte(byte.MaxValue);
				memoryStream.WriteByte((byte)(array3.Length >> 24));
				memoryStream.WriteByte((byte)(array3.Length >> 16));
				memoryStream.WriteByte((byte)(array3.Length >> 8));
				memoryStream.WriteByte((byte)array3.Length);
				array = memoryStream.ToArray();
			}
			return array;
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x00037D18 File Offset: 0x00036D18
		public PublicKeyAlgorithmTag KeyAlgorithm
		{
			get
			{
				return this.keyAlgorithm;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00037D2C File Offset: 0x00036D2C
		public HashAlgorithmTag HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x06000E37 RID: 3639 RVA: 0x00037D40 File Offset: 0x00036D40
		public MPInteger[] GetSignature()
		{
			return this.signature;
		}

		// Token: 0x06000E38 RID: 3640 RVA: 0x00037D54 File Offset: 0x00036D54
		public byte[] GetSignatureBytes()
		{
			if (this.signatureEncoding != null)
			{
				return (byte[])this.signatureEncoding.Clone();
			}
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			foreach (MPInteger mpinteger in this.signature)
			{
				try
				{
					bcpgOutputStream.WriteObject(mpinteger);
				}
				catch (IOException ex)
				{
					throw new Exception("internal error: " + ex);
				}
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06000E39 RID: 3641 RVA: 0x00037DE8 File Offset: 0x00036DE8
		public SignatureSubpacket[] GetHashedSubPackets()
		{
			return this.hashedData;
		}

		// Token: 0x06000E3A RID: 3642 RVA: 0x00037DFC File Offset: 0x00036DFC
		public SignatureSubpacket[] GetUnhashedSubPackets()
		{
			return this.unhashedData;
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00037E10 File Offset: 0x00036E10
		public long CreationTime
		{
			get
			{
				return this.creationTime;
			}
		}

		// Token: 0x06000E3C RID: 3644 RVA: 0x00037E24 File Offset: 0x00036E24
		public override void Encode(BcpgOutputStream bcpgOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			BcpgOutputStream bcpgOutputStream = new BcpgOutputStream(memoryStream);
			bcpgOutputStream.WriteByte((byte)this.version);
			if (this.version == 3 || this.version == 2)
			{
				bcpgOutputStream.Write(new byte[]
				{
					5,
					(byte)this.signatureType
				});
				bcpgOutputStream.WriteInt((int)(this.creationTime / 1000L));
				bcpgOutputStream.WriteLong(this.keyId);
				bcpgOutputStream.Write(new byte[]
				{
					(byte)this.keyAlgorithm,
					(byte)this.hashAlgorithm
				});
			}
			else
			{
				if (this.version != 4)
				{
					throw new IOException("unknown version: " + this.version);
				}
				bcpgOutputStream.Write(new byte[]
				{
					(byte)this.signatureType,
					(byte)this.keyAlgorithm,
					(byte)this.hashAlgorithm
				});
				SignaturePacket.EncodeLengthAndData(bcpgOutputStream, SignaturePacket.GetEncodedSubpackets(this.hashedData));
				SignaturePacket.EncodeLengthAndData(bcpgOutputStream, SignaturePacket.GetEncodedSubpackets(this.unhashedData));
			}
			bcpgOutputStream.Write(this.fingerprint);
			if (this.signature != null)
			{
				bcpgOutputStream.WriteObjects(this.signature);
			}
			else
			{
				bcpgOutputStream.Write(this.signatureEncoding);
			}
			bcpgOut.WritePacket(PacketTag.Signature, memoryStream.ToArray(), true);
		}

		// Token: 0x06000E3D RID: 3645 RVA: 0x00037F70 File Offset: 0x00036F70
		private static void EncodeLengthAndData(BcpgOutputStream pOut, byte[] data)
		{
			pOut.WriteShort((short)data.Length);
			pOut.Write(data);
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x00037F90 File Offset: 0x00036F90
		private static byte[] GetEncodedSubpackets(SignatureSubpacket[] ps)
		{
			MemoryStream memoryStream = new MemoryStream();
			foreach (SignatureSubpacket signatureSubpacket in ps)
			{
				signatureSubpacket.Encode(memoryStream);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x06000E3F RID: 3647 RVA: 0x00037FC4 File Offset: 0x00036FC4
		private void setCreationTime()
		{
			foreach (SignatureSubpacket signatureSubpacket in this.hashedData)
			{
				if (signatureSubpacket is SignatureCreationTime)
				{
					this.creationTime = DateTimeUtilities.DateTimeToUnixMs(((SignatureCreationTime)signatureSubpacket).GetTime());
					return;
				}
			}
		}

		// Token: 0x040008B6 RID: 2230
		private int version;

		// Token: 0x040008B7 RID: 2231
		private int signatureType;

		// Token: 0x040008B8 RID: 2232
		private long creationTime;

		// Token: 0x040008B9 RID: 2233
		private long keyId;

		// Token: 0x040008BA RID: 2234
		private PublicKeyAlgorithmTag keyAlgorithm;

		// Token: 0x040008BB RID: 2235
		private HashAlgorithmTag hashAlgorithm;

		// Token: 0x040008BC RID: 2236
		private MPInteger[] signature;

		// Token: 0x040008BD RID: 2237
		private byte[] fingerprint;

		// Token: 0x040008BE RID: 2238
		private SignatureSubpacket[] hashedData;

		// Token: 0x040008BF RID: 2239
		private SignatureSubpacket[] unhashedData;

		// Token: 0x040008C0 RID: 2240
		private byte[] signatureEncoding;
	}
}
