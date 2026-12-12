using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005AB RID: 1451
	public class PgpSignature
	{
		// Token: 0x06002D8B RID: 11659 RVA: 0x000F0D24 File Offset: 0x000EFD24
		internal PgpSignature(BcpgInputStream bcpgInput)
			: this((SignaturePacket)bcpgInput.ReadPacket())
		{
		}

		// Token: 0x06002D8C RID: 11660 RVA: 0x000F0D44 File Offset: 0x000EFD44
		internal PgpSignature(SignaturePacket sigPacket)
			: this(sigPacket, null)
		{
		}

		// Token: 0x06002D8D RID: 11661 RVA: 0x000F0D5C File Offset: 0x000EFD5C
		internal PgpSignature(SignaturePacket sigPacket, TrustPacket trustPacket)
		{
			if (sigPacket == null)
			{
				throw new ArgumentNullException("sigPacket");
			}
			this.sigPck = sigPacket;
			this.signatureType = this.sigPck.SignatureType;
			this.trustPck = trustPacket;
		}

		// Token: 0x06002D8E RID: 11662 RVA: 0x000F0D9C File Offset: 0x000EFD9C
		private void GetSig()
		{
			this.sig = SignerUtilities.GetSigner(PgpUtilities.GetSignatureName(this.sigPck.KeyAlgorithm, this.sigPck.HashAlgorithm));
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06002D8F RID: 11663 RVA: 0x000F0DD0 File Offset: 0x000EFDD0
		public int Version
		{
			get
			{
				return this.sigPck.Version;
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06002D90 RID: 11664 RVA: 0x000F0DE8 File Offset: 0x000EFDE8
		public PublicKeyAlgorithmTag KeyAlgorithm
		{
			get
			{
				return this.sigPck.KeyAlgorithm;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06002D91 RID: 11665 RVA: 0x000F0E00 File Offset: 0x000EFE00
		public HashAlgorithmTag HashAlgorithm
		{
			get
			{
				return this.sigPck.HashAlgorithm;
			}
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000F0E18 File Offset: 0x000EFE18
		public void InitVerify(PgpPublicKey pubKey)
		{
			this.lastb = 0;
			if (this.sig == null)
			{
				this.GetSig();
			}
			try
			{
				this.sig.Init(false, pubKey.GetKey());
			}
			catch (InvalidKeyException ex)
			{
				throw new PgpException("invalid key.", ex);
			}
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000F0E78 File Offset: 0x000EFE78
		public void Update(byte b)
		{
			if (this.signatureType == 1)
			{
				this.doCanonicalUpdateByte(b);
				return;
			}
			this.sig.Update(b);
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000F0EA4 File Offset: 0x000EFEA4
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
				this.sig.Update(b);
			}
			this.lastb = b;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000F0EE8 File Offset: 0x000EFEE8
		private void doUpdateCRLF()
		{
			this.sig.Update(13);
			this.sig.Update(10);
		}

		// Token: 0x06002D96 RID: 11670 RVA: 0x000F0F10 File Offset: 0x000EFF10
		public void Update(params byte[] bytes)
		{
			this.Update(bytes, 0, bytes.Length);
		}

		// Token: 0x06002D97 RID: 11671 RVA: 0x000F0F28 File Offset: 0x000EFF28
		public void Update(byte[] bytes, int off, int length)
		{
			if (this.signatureType == 1)
			{
				int num = off + length;
				for (int num2 = off; num2 != num; num2++)
				{
					this.doCanonicalUpdateByte(bytes[num2]);
				}
				return;
			}
			this.sig.BlockUpdate(bytes, off, length);
		}

		// Token: 0x06002D98 RID: 11672 RVA: 0x000F0F68 File Offset: 0x000EFF68
		public bool Verify()
		{
			byte[] signatureTrailer = this.GetSignatureTrailer();
			this.sig.BlockUpdate(signatureTrailer, 0, signatureTrailer.Length);
			return this.sig.VerifySignature(this.GetSignature());
		}

		// Token: 0x06002D99 RID: 11673 RVA: 0x000F0FA0 File Offset: 0x000EFFA0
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

		// Token: 0x06002D9A RID: 11674 RVA: 0x000F0FEC File Offset: 0x000EFFEC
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

		// Token: 0x06002D9B RID: 11675 RVA: 0x000F1030 File Offset: 0x000F0030
		public bool VerifyCertification(PgpUserAttributeSubpacketVector userAttributes, PgpPublicKey key)
		{
			this.UpdateWithPublicKey(key);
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
			this.Update(this.sigPck.GetSignatureTrailer());
			return this.sig.VerifySignature(this.GetSignature());
		}

		// Token: 0x06002D9C RID: 11676 RVA: 0x000F10D0 File Offset: 0x000F00D0
		public bool VerifyCertification(string id, PgpPublicKey key)
		{
			this.UpdateWithPublicKey(key);
			this.UpdateWithIdData(180, Strings.ToUtf8ByteArray(id));
			this.Update(this.sigPck.GetSignatureTrailer());
			return this.sig.VerifySignature(this.GetSignature());
		}

		// Token: 0x06002D9D RID: 11677 RVA: 0x000F1118 File Offset: 0x000F0118
		public bool VerifyCertification(PgpPublicKey masterKey, PgpPublicKey pubKey)
		{
			this.UpdateWithPublicKey(masterKey);
			this.UpdateWithPublicKey(pubKey);
			this.Update(this.sigPck.GetSignatureTrailer());
			return this.sig.VerifySignature(this.GetSignature());
		}

		// Token: 0x06002D9E RID: 11678 RVA: 0x000F1158 File Offset: 0x000F0158
		public bool VerifyCertification(PgpPublicKey pubKey)
		{
			if (this.SignatureType != 32 && this.SignatureType != 40)
			{
				throw new InvalidOperationException("signature is not a key signature");
			}
			this.UpdateWithPublicKey(pubKey);
			this.Update(this.sigPck.GetSignatureTrailer());
			return this.sig.VerifySignature(this.GetSignature());
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06002D9F RID: 11679 RVA: 0x000F11B0 File Offset: 0x000F01B0
		public int SignatureType
		{
			get
			{
				return this.sigPck.SignatureType;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06002DA0 RID: 11680 RVA: 0x000F11C8 File Offset: 0x000F01C8
		public long KeyId
		{
			get
			{
				return this.sigPck.KeyId;
			}
		}

		// Token: 0x06002DA1 RID: 11681 RVA: 0x000F11E0 File Offset: 0x000F01E0
		[Obsolete("Use 'CreationTime' property instead")]
		public DateTime GetCreationTime()
		{
			return this.CreationTime;
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x000F11F4 File Offset: 0x000F01F4
		public DateTime CreationTime
		{
			get
			{
				return DateTimeUtilities.UnixMsToDateTime(this.sigPck.CreationTime);
			}
		}

		// Token: 0x06002DA3 RID: 11683 RVA: 0x000F1214 File Offset: 0x000F0214
		public byte[] GetSignatureTrailer()
		{
			return this.sigPck.GetSignatureTrailer();
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x000F122C File Offset: 0x000F022C
		public bool HasSubpackets
		{
			get
			{
				return this.sigPck.GetHashedSubPackets() != null || this.sigPck.GetUnhashedSubPackets() != null;
			}
		}

		// Token: 0x06002DA5 RID: 11685 RVA: 0x000F125C File Offset: 0x000F025C
		public PgpSignatureSubpacketVector GetHashedSubPackets()
		{
			return this.createSubpacketVector(this.sigPck.GetHashedSubPackets());
		}

		// Token: 0x06002DA6 RID: 11686 RVA: 0x000F127C File Offset: 0x000F027C
		public PgpSignatureSubpacketVector GetUnhashedSubPackets()
		{
			return this.createSubpacketVector(this.sigPck.GetUnhashedSubPackets());
		}

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000F129C File Offset: 0x000F029C
		private PgpSignatureSubpacketVector createSubpacketVector(SignatureSubpacket[] pcks)
		{
			if (pcks != null)
			{
				return new PgpSignatureSubpacketVector(pcks);
			}
			return null;
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000F12B4 File Offset: 0x000F02B4
		public byte[] GetSignature()
		{
			MPInteger[] signature = this.sigPck.GetSignature();
			if (signature != null)
			{
				if (signature.Length == 1)
				{
					return signature[0].Value.ToByteArrayUnsigned();
				}
				try
				{
					return new DerSequence(new Asn1Encodable[]
					{
						new DerInteger(signature[0].Value),
						new DerInteger(signature[1].Value)
					}).GetEncoded();
				}
				catch (IOException ex)
				{
					throw new PgpException("exception encoding DSA sig.", ex);
				}
			}
			return this.sigPck.GetSignatureBytes();
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000F1354 File Offset: 0x000F0354
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000F1374 File Offset: 0x000F0374
		public void Encode(Stream outStream)
		{
			BcpgOutputStream bcpgOutputStream = BcpgOutputStream.Wrap(outStream);
			bcpgOutputStream.WritePacket(this.sigPck);
			if (this.trustPck != null)
			{
				bcpgOutputStream.WritePacket(this.trustPck);
			}
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000F13A8 File Offset: 0x000F03A8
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

		// Token: 0x040016AE RID: 5806
		public const int BinaryDocument = 0;

		// Token: 0x040016AF RID: 5807
		public const int CanonicalTextDocument = 1;

		// Token: 0x040016B0 RID: 5808
		public const int StandAlone = 2;

		// Token: 0x040016B1 RID: 5809
		public const int DefaultCertification = 16;

		// Token: 0x040016B2 RID: 5810
		public const int NoCertification = 17;

		// Token: 0x040016B3 RID: 5811
		public const int CasualCertification = 18;

		// Token: 0x040016B4 RID: 5812
		public const int PositiveCertification = 19;

		// Token: 0x040016B5 RID: 5813
		public const int SubkeyBinding = 24;

		// Token: 0x040016B6 RID: 5814
		public const int PrimaryKeyBinding = 25;

		// Token: 0x040016B7 RID: 5815
		public const int DirectKey = 31;

		// Token: 0x040016B8 RID: 5816
		public const int KeyRevocation = 32;

		// Token: 0x040016B9 RID: 5817
		public const int SubkeyRevocation = 40;

		// Token: 0x040016BA RID: 5818
		public const int CertificationRevocation = 48;

		// Token: 0x040016BB RID: 5819
		public const int Timestamp = 64;

		// Token: 0x040016BC RID: 5820
		private readonly SignaturePacket sigPck;

		// Token: 0x040016BD RID: 5821
		private readonly int signatureType;

		// Token: 0x040016BE RID: 5822
		private readonly TrustPacket trustPck;

		// Token: 0x040016BF RID: 5823
		private ISigner sig;

		// Token: 0x040016C0 RID: 5824
		private byte lastb;
	}
}
