using System;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005B3 RID: 1459
	public class PgpV3SignatureGenerator
	{
		// Token: 0x06002E13 RID: 11795 RVA: 0x000F2D60 File Offset: 0x000F1D60
		public PgpV3SignatureGenerator(PublicKeyAlgorithmTag keyAlgorithm, HashAlgorithmTag hashAlgorithm)
		{
			this.keyAlgorithm = keyAlgorithm;
			this.hashAlgorithm = hashAlgorithm;
			this.dig = DigestUtilities.GetDigest(PgpUtilities.GetDigestName(hashAlgorithm));
			this.sig = SignerUtilities.GetSigner(PgpUtilities.GetSignatureName(keyAlgorithm, hashAlgorithm));
		}

		// Token: 0x06002E14 RID: 11796 RVA: 0x000F2DA4 File Offset: 0x000F1DA4
		public void InitSign(int sigType, PgpPrivateKey key)
		{
			this.InitSign(sigType, key, null);
		}

		// Token: 0x06002E15 RID: 11797 RVA: 0x000F2DBC File Offset: 0x000F1DBC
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

		// Token: 0x06002E16 RID: 11798 RVA: 0x000F2E38 File Offset: 0x000F1E38
		public void Update(byte b)
		{
			if (this.signatureType == 1)
			{
				this.doCanonicalUpdateByte(b);
				return;
			}
			this.doUpdateByte(b);
		}

		// Token: 0x06002E17 RID: 11799 RVA: 0x000F2E60 File Offset: 0x000F1E60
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

		// Token: 0x06002E18 RID: 11800 RVA: 0x000F2EA0 File Offset: 0x000F1EA0
		private void doUpdateCRLF()
		{
			this.doUpdateByte(13);
			this.doUpdateByte(10);
		}

		// Token: 0x06002E19 RID: 11801 RVA: 0x000F2EC0 File Offset: 0x000F1EC0
		private void doUpdateByte(byte b)
		{
			this.sig.Update(b);
			this.dig.Update(b);
		}

		// Token: 0x06002E1A RID: 11802 RVA: 0x000F2EE8 File Offset: 0x000F1EE8
		public void Update(byte[] b)
		{
			if (this.signatureType == 1)
			{
				for (int num = 0; num != b.Length; num++)
				{
					this.doCanonicalUpdateByte(b[num]);
				}
				return;
			}
			this.sig.BlockUpdate(b, 0, b.Length);
			this.dig.BlockUpdate(b, 0, b.Length);
		}

		// Token: 0x06002E1B RID: 11803 RVA: 0x000F2F38 File Offset: 0x000F1F38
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

		// Token: 0x06002E1C RID: 11804 RVA: 0x000F2F84 File Offset: 0x000F1F84
		public PgpOnePassSignature GenerateOnePassVersion(bool isNested)
		{
			return new PgpOnePassSignature(new OnePassSignaturePacket(this.signatureType, this.hashAlgorithm, this.keyAlgorithm, this.privKey.KeyId, isNested));
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x000F2FBC File Offset: 0x000F1FBC
		public PgpSignature Generate()
		{
			long num = DateTimeUtilities.CurrentUnixMs() / 1000L;
			byte[] array = new byte[]
			{
				(byte)this.signatureType,
				(byte)(num >> 24),
				(byte)(num >> 16),
				(byte)(num >> 8),
				(byte)num
			};
			this.sig.BlockUpdate(array, 0, array.Length);
			this.dig.BlockUpdate(array, 0, array.Length);
			byte[] array2 = this.sig.GenerateSignature();
			byte[] array3 = DigestUtilities.DoFinal(this.dig);
			byte[] array4 = new byte[]
			{
				array3[0],
				array3[1]
			};
			MPInteger[] array5 = ((this.keyAlgorithm == PublicKeyAlgorithmTag.RsaSign || this.keyAlgorithm == PublicKeyAlgorithmTag.RsaGeneral) ? PgpUtilities.RsaSigToMpi(array2) : PgpUtilities.DsaSigToMpi(array2));
			return new PgpSignature(new SignaturePacket(3, this.signatureType, this.privKey.KeyId, this.keyAlgorithm, this.hashAlgorithm, num * 1000L, array4, array5));
		}

		// Token: 0x040016D1 RID: 5841
		private PublicKeyAlgorithmTag keyAlgorithm;

		// Token: 0x040016D2 RID: 5842
		private HashAlgorithmTag hashAlgorithm;

		// Token: 0x040016D3 RID: 5843
		private PgpPrivateKey privKey;

		// Token: 0x040016D4 RID: 5844
		private ISigner sig;

		// Token: 0x040016D5 RID: 5845
		private IDigest dig;

		// Token: 0x040016D6 RID: 5846
		private int signatureType;

		// Token: 0x040016D7 RID: 5847
		private byte lastb;
	}
}
