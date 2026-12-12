using System;
using System.IO;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200059F RID: 1439
	public class PgpOnePassSignature
	{
		// Token: 0x06002CC0 RID: 11456 RVA: 0x000EC094 File Offset: 0x000EB094
		internal PgpOnePassSignature(BcpgInputStream bcpgInput)
			: this((OnePassSignaturePacket)bcpgInput.ReadPacket())
		{
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000EC0B4 File Offset: 0x000EB0B4
		internal PgpOnePassSignature(OnePassSignaturePacket sigPack)
		{
			this.sigPack = sigPack;
			this.signatureType = sigPack.SignatureType;
		}

		// Token: 0x06002CC2 RID: 11458 RVA: 0x000EC0DC File Offset: 0x000EB0DC
		public void InitVerify(PgpPublicKey pubKey)
		{
			this.lastb = 0;
			try
			{
				this.sig = SignerUtilities.GetSigner(PgpUtilities.GetSignatureName(this.sigPack.KeyAlgorithm, this.sigPack.HashAlgorithm));
			}
			catch (Exception ex)
			{
				throw new PgpException("can't set up signature object.", ex);
			}
			try
			{
				this.sig.Init(false, pubKey.GetKey());
			}
			catch (InvalidKeyException ex2)
			{
				throw new PgpException("invalid key.", ex2);
			}
		}

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000EC17C File Offset: 0x000EB17C
		public void Update(byte b)
		{
			if (this.signatureType == 1)
			{
				this.doCanonicalUpdateByte(b);
				return;
			}
			this.sig.Update(b);
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000EC1A8 File Offset: 0x000EB1A8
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

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000EC1EC File Offset: 0x000EB1EC
		private void doUpdateCRLF()
		{
			this.sig.Update(13);
			this.sig.Update(10);
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000EC214 File Offset: 0x000EB214
		public void Update(byte[] bytes)
		{
			if (this.signatureType == 1)
			{
				for (int num = 0; num != bytes.Length; num++)
				{
					this.doCanonicalUpdateByte(bytes[num]);
				}
				return;
			}
			this.sig.BlockUpdate(bytes, 0, bytes.Length);
		}

		// Token: 0x06002CC7 RID: 11463 RVA: 0x000EC254 File Offset: 0x000EB254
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

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000EC294 File Offset: 0x000EB294
		public bool Verify(PgpSignature pgpSig)
		{
			byte[] signatureTrailer = pgpSig.GetSignatureTrailer();
			this.sig.BlockUpdate(signatureTrailer, 0, signatureTrailer.Length);
			return this.sig.VerifySignature(pgpSig.GetSignature());
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06002CC9 RID: 11465 RVA: 0x000EC2CC File Offset: 0x000EB2CC
		public long KeyId
		{
			get
			{
				return this.sigPack.KeyId;
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06002CCA RID: 11466 RVA: 0x000EC2E4 File Offset: 0x000EB2E4
		public int SignatureType
		{
			get
			{
				return this.sigPack.SignatureType;
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06002CCB RID: 11467 RVA: 0x000EC2FC File Offset: 0x000EB2FC
		public HashAlgorithmTag HashAlgorithm
		{
			get
			{
				return this.sigPack.HashAlgorithm;
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06002CCC RID: 11468 RVA: 0x000EC314 File Offset: 0x000EB314
		public PublicKeyAlgorithmTag KeyAlgorithm
		{
			get
			{
				return this.sigPack.KeyAlgorithm;
			}
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000EC32C File Offset: 0x000EB32C
		public byte[] GetEncoded()
		{
			MemoryStream memoryStream = new MemoryStream();
			this.Encode(memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000EC34C File Offset: 0x000EB34C
		public void Encode(Stream outStr)
		{
			BcpgOutputStream.Wrap(outStr).WritePacket(this.sigPack);
		}

		// Token: 0x04001690 RID: 5776
		private OnePassSignaturePacket sigPack;

		// Token: 0x04001691 RID: 5777
		private int signatureType;

		// Token: 0x04001692 RID: 5778
		private ISigner sig;

		// Token: 0x04001693 RID: 5779
		private byte lastb;
	}
}
