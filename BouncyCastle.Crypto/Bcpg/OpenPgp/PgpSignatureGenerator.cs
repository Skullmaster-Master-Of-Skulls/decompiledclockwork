using System;
using System.IO;
using Org.BouncyCastle.Bcpg.Sig;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005AC RID: 1452
	public class PgpSignatureGenerator
	{
		// Token: 0x06002DAC RID: 11692 RVA: 0x000F13F0 File Offset: 0x000F03F0
		public PgpSignatureGenerator(PublicKeyAlgorithmTag keyAlgorithm, HashAlgorithmTag hashAlgorithm)
		{
			this.keyAlgorithm = keyAlgorithm;
			this.hashAlgorithm = hashAlgorithm;
			this.dig = DigestUtilities.GetDigest(PgpUtilities.GetDigestName(hashAlgorithm));
			this.sig = SignerUtilities.GetSigner(PgpUtilities.GetSignatureName(keyAlgorithm, hashAlgorithm));
		}

		// Token: 0x06002DAD RID: 11693 RVA: 0x000F144C File Offset: 0x000F044C
		public void InitSign(int sigType, PgpPrivateKey key)
		{
			this.InitSign(sigType, key, null);
		}

		// Token: 0x06002DAE RID: 11694 RVA: 0x000F1464 File Offset: 0x000F0464
		public void InitSign(int sigType, PgpPrivateKey key, SecureRandom random)
		{
			this.privKey = key;
			this.signatureType = sigType;
			try
			{
				ICipherParameters cipherParameters = key.Key;
				if (random != null)
				{
					cipherParameters = new ParametersWithRandom(key.Key, random);
				}
				this.sig.Init(true, cipherParameters);
			}
			catch (InvalidKeyException ex)
			{
				throw new PgpException("invalid key.", ex);
			}
			this.dig.Reset();
			this.lastb = 0;
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x000F14E0 File Offset: 0x000F04E0
		public void Update(byte b)
		{
			if (this.signatureType == 1)
			{
				this.doCanonicalUpdateByte(b);
				return;
			}
			this.doUpdateByte(b);
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x000F1508 File Offset: 0x000F0508
		private void doCanonicalUpdateByte(byte b)
		{
			if (b == 13)
			{
				this.doUpdateCRLF();
			}
			else if (b == 10)
			{
				if (this.lastb != 13)
				{
					this.doUpdateCRLF();
				}
			}
			else
			{
				this.doUpdateByte(b);
			}
			this.lastb = b;
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x000F1548 File Offset: 0x000F0548
		private void doUpdateCRLF()
		{
			this.doUpdateByte(13);
			this.doUpdateByte(10);
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000F1568 File Offset: 0x000F0568
		private void doUpdateByte(byte b)
		{
			this.sig.Update(b);
			this.dig.Update(b);
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x000F1590 File Offset: 0x000F0590
		public void Update(params byte[] b)
		{
			this.Update(b, 0, b.Length);
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x000F15A8 File Offset: 0x000F05A8
		public void Update(byte[] b, int off, int len)
		{
			if (this.signatureType == 1)
			{
				int num = off + len;
				for (int num2 = off; num2 != num; num2++)
				{
					this.doCanonicalUpdateByte(b[num2]);
				}
				return;
			}
			this.sig.BlockUpdate(b, off, len);
			this.dig.BlockUpdate(b, off, len);
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x000F15F4 File Offset: 0x000F05F4
		public void SetHashedSubpackets(PgpSignatureSubpacketVector hashedPackets)
		{
			this.hashed = ((hashedPackets == null) ? PgpSignatureGenerator.EmptySignatureSubpackets : hashedPackets.ToSubpacketArray());
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000F1618 File Offset: 0x000F0618
		public void SetUnhashedSubpackets(PgpSignatureSubpacketVector unhashedPackets)
		{
			this.unhashed = ((unhashedPackets == null) ? PgpSignatureGenerator.EmptySignatureSubpackets : unhashedPackets.ToSubpacketArray());
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000F163C File Offset: 0x000F063C
		public PgpOnePassSignature GenerateOnePassVersion(bool isNested)
		{
			return new PgpOnePassSignature(new OnePassSignaturePacket(this.signatureType, this.hashAlgorithm, this.keyAlgorithm, this.privKey.KeyId, isNested));
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000F1674 File Offset: 0x000F0674
		public PgpSignature Generate()
		{
			SignatureSubpacket[] array = this.hashed;
			SignatureSubpacket[] array2 = this.unhashed;
			if (!this.packetPresent(this.hashed, SignatureSubpacketTag.CreationTime))
			{
				array = this.insertSubpacket(array, new SignatureCreationTime(false, DateTime.UtcNow));
			}
			if (!this.packetPresent(this.hashed, SignatureSubpacketTag.IssuerKeyId) && !this.packetPresent(this.unhashed, SignatureSubpacketTag.IssuerKeyId))
			{
				array2 = this.insertSubpacket(array2, new IssuerKeyId(false, this.privKey.KeyId));
			}
			int num = 4;
			byte[] array4;
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				for (int num2 = 0; num2 != array.Length; num2++)
				{
					array[num2].Encode(memoryStream);
				}
				byte[] array3 = memoryStream.ToArray();
				MemoryStream memoryStream2 = new MemoryStream(array3.Length + 6);
				memoryStream2.WriteByte((byte)num);
				memoryStream2.WriteByte((byte)this.signatureType);
				memoryStream2.WriteByte((byte)this.keyAlgorithm);
				memoryStream2.WriteByte((byte)this.hashAlgorithm);
				memoryStream2.WriteByte((byte)(array3.Length >> 8));
				memoryStream2.WriteByte((byte)array3.Length);
				memoryStream2.Write(array3, 0, array3.Length);
				array4 = memoryStream2.ToArray();
			}
			catch (IOException ex)
			{
				throw new PgpException("exception encoding hashed data.", ex);
			}
			this.sig.BlockUpdate(array4, 0, array4.Length);
			this.dig.BlockUpdate(array4, 0, array4.Length);
			array4 = new byte[]
			{
				(byte)num,
				byte.MaxValue,
				(byte)(array4.Length >> 24),
				(byte)(array4.Length >> 16),
				(byte)(array4.Length >> 8),
				(byte)array4.Length
			};
			this.sig.BlockUpdate(array4, 0, array4.Length);
			this.dig.BlockUpdate(array4, 0, array4.Length);
			byte[] array5 = this.sig.GenerateSignature();
			byte[] array6 = DigestUtilities.DoFinal(this.dig);
			byte[] array7 = new byte[]
			{
				array6[0],
				array6[1]
			};
			MPInteger[] array8 = ((this.keyAlgorithm == PublicKeyAlgorithmTag.RsaSign || this.keyAlgorithm == PublicKeyAlgorithmTag.RsaGeneral) ? PgpUtilities.RsaSigToMpi(array5) : PgpUtilities.DsaSigToMpi(array5));
			return new PgpSignature(new SignaturePacket(this.signatureType, this.privKey.KeyId, this.keyAlgorithm, this.hashAlgorithm, array, array2, array7, array8));
		}

		// Token: 0x06002DB9 RID: 11705 RVA: 0x000F18C8 File Offset: 0x000F08C8
		public PgpSignature GenerateCertification(string id, PgpPublicKey pubKey)
		{
			this.UpdateWithPublicKey(pubKey);
			this.UpdateWithIdData(180, Strings.ToUtf8ByteArray(id));
			return this.Generate();
		}

		// Token: 0x06002DBA RID: 11706 RVA: 0x000F18F4 File Offset: 0x000F08F4
		public PgpSignature GenerateCertification(PgpUserAttributeSubpacketVector userAttributes, PgpPublicKey pubKey)
		{
			this.UpdateWithPublicKey(pubKey);
			try
			{
				MemoryStream memoryStream = new MemoryStream();
				foreach (UserAttributeSubpacket userAttributeSubpacket in userAttributes.ToSubpacketArray())
				{
					userAttributeSubpacket.Encode(memoryStream);
				}
				this.UpdateWithIdData(209, memoryStream.ToArray());
			}
			catch (IOException ex)
			{
				throw new PgpException("cannot encode subpacket array", ex);
			}
			return this.Generate();
		}

		// Token: 0x06002DBB RID: 11707 RVA: 0x000F1978 File Offset: 0x000F0978
		public PgpSignature GenerateCertification(PgpPublicKey masterKey, PgpPublicKey pubKey)
		{
			this.UpdateWithPublicKey(masterKey);
			this.UpdateWithPublicKey(pubKey);
			return this.Generate();
		}

		// Token: 0x06002DBC RID: 11708 RVA: 0x000F199C File Offset: 0x000F099C
		public PgpSignature GenerateCertification(PgpPublicKey pubKey)
		{
			this.UpdateWithPublicKey(pubKey);
			return this.Generate();
		}

		// Token: 0x06002DBD RID: 11709 RVA: 0x000F19B8 File Offset: 0x000F09B8
		private byte[] GetEncodedPublicKey(PgpPublicKey pubKey)
		{
			byte[] encodedContents;
			try
			{
				encodedContents = pubKey.publicPk.GetEncodedContents();
			}
			catch (IOException ex)
			{
				throw new PgpException("exception preparing key.", ex);
			}
			return encodedContents;
		}

		// Token: 0x06002DBE RID: 11710 RVA: 0x000F1A00 File Offset: 0x000F0A00
		private bool packetPresent(SignatureSubpacket[] packets, SignatureSubpacketTag type)
		{
			for (int num = 0; num != packets.Length; num++)
			{
				if (packets[num].SubpacketType == type)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002DBF RID: 11711 RVA: 0x000F1A2C File Offset: 0x000F0A2C
		private SignatureSubpacket[] insertSubpacket(SignatureSubpacket[] packets, SignatureSubpacket subpacket)
		{
			SignatureSubpacket[] array = new SignatureSubpacket[packets.Length + 1];
			array[0] = subpacket;
			packets.CopyTo(array, 1);
			return array;
		}

		// Token: 0x06002DC0 RID: 11712 RVA: 0x000F1A54 File Offset: 0x000F0A54
		private void UpdateWithIdData(int header, byte[] idBytes)
		{
			this.Update(new byte[]
			{
				(byte)header,
				(byte)(idBytes.Length >> 24),
				(byte)(idBytes.Length >> 16),
				(byte)(idBytes.Length >> 8),
				(byte)idBytes.Length
			});
			this.Update(idBytes);
		}

		// Token: 0x06002DC1 RID: 11713 RVA: 0x000F1AA0 File Offset: 0x000F0AA0
		private void UpdateWithPublicKey(PgpPublicKey key)
		{
			byte[] encodedPublicKey = this.GetEncodedPublicKey(key);
			this.Update(new byte[]
			{
				153,
				(byte)(encodedPublicKey.Length >> 8),
				(byte)encodedPublicKey.Length
			});
			this.Update(encodedPublicKey);
		}

		// Token: 0x040016C1 RID: 5825
		private static readonly SignatureSubpacket[] EmptySignatureSubpackets = new SignatureSubpacket[0];

		// Token: 0x040016C2 RID: 5826
		private PublicKeyAlgorithmTag keyAlgorithm;

		// Token: 0x040016C3 RID: 5827
		private HashAlgorithmTag hashAlgorithm;

		// Token: 0x040016C4 RID: 5828
		private PgpPrivateKey privKey;

		// Token: 0x040016C5 RID: 5829
		private ISigner sig;

		// Token: 0x040016C6 RID: 5830
		private IDigest dig;

		// Token: 0x040016C7 RID: 5831
		private int signatureType;

		// Token: 0x040016C8 RID: 5832
		private byte lastb;

		// Token: 0x040016C9 RID: 5833
		private SignatureSubpacket[] unhashed = PgpSignatureGenerator.EmptySignatureSubpackets;

		// Token: 0x040016CA RID: 5834
		private SignatureSubpacket[] hashed = PgpSignatureGenerator.EmptySignatureSubpackets;
	}
}
