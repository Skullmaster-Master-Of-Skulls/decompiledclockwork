using System;
using Org.BouncyCastle.Crypto.Digests;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Crypto.Signers;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000491 RID: 1169
	public abstract class TlsDsaSigner : AbstractTlsSigner
	{
		// Token: 0x06001F29 RID: 7977 RVA: 0x000A3CF8 File Offset: 0x000A2CF8
		public override byte[] GenerateRawSignature(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey, byte[] hash)
		{
			ISigner signer = this.MakeSigner(algorithm, true, true, new ParametersWithRandom(privateKey, this.mContext.SecureRandom));
			if (algorithm == null)
			{
				signer.BlockUpdate(hash, 16, 20);
			}
			else
			{
				signer.BlockUpdate(hash, 0, hash.Length);
			}
			return signer.GenerateSignature();
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x000A3D44 File Offset: 0x000A2D44
		public override bool VerifyRawSignature(SignatureAndHashAlgorithm algorithm, byte[] sigBytes, AsymmetricKeyParameter publicKey, byte[] hash)
		{
			ISigner signer = this.MakeSigner(algorithm, true, false, publicKey);
			if (algorithm == null)
			{
				signer.BlockUpdate(hash, 16, 20);
			}
			else
			{
				signer.BlockUpdate(hash, 0, hash.Length);
			}
			return signer.VerifySignature(sigBytes);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x000A3D84 File Offset: 0x000A2D84
		public override ISigner CreateSigner(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter privateKey)
		{
			return this.MakeSigner(algorithm, false, true, privateKey);
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x000A3D9C File Offset: 0x000A2D9C
		public override ISigner CreateVerifyer(SignatureAndHashAlgorithm algorithm, AsymmetricKeyParameter publicKey)
		{
			return this.MakeSigner(algorithm, false, false, publicKey);
		}

		// Token: 0x06001F2D RID: 7981 RVA: 0x000A3DB4 File Offset: 0x000A2DB4
		protected virtual ICipherParameters MakeInitParameters(bool forSigning, ICipherParameters cp)
		{
			return cp;
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x000A3DC4 File Offset: 0x000A2DC4
		protected virtual ISigner MakeSigner(SignatureAndHashAlgorithm algorithm, bool raw, bool forSigning, ICipherParameters cp)
		{
			if (algorithm != null != TlsUtilities.IsTlsV12(this.mContext))
			{
				throw new InvalidOperationException();
			}
			if (algorithm != null && algorithm.Signature != this.SignatureAlgorithm)
			{
				throw new InvalidOperationException();
			}
			byte b = ((algorithm == null) ? 2 : algorithm.Hash);
			IDigest digest = (raw ? new NullDigest() : TlsUtilities.CreateHash(b));
			ISigner signer = new DsaDigestSigner(this.CreateDsaImpl(b), digest);
			signer.Init(forSigning, this.MakeInitParameters(forSigning, cp));
			return signer;
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06001F2F RID: 7983
		protected abstract byte SignatureAlgorithm { get; }

		// Token: 0x06001F30 RID: 7984
		protected abstract IDsa CreateDsaImpl(byte hashAlgorithm);
	}
}
