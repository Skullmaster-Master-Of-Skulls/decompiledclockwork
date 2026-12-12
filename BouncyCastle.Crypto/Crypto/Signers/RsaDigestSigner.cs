using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Nist;
using Org.BouncyCastle.Asn1.Pkcs;
using Org.BouncyCastle.Asn1.TeleTrust;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto.Encodings;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x02000404 RID: 1028
	public class RsaDigestSigner : ISigner
	{
		// Token: 0x06001B72 RID: 7026 RVA: 0x00096130 File Offset: 0x00095130
		static RsaDigestSigner()
		{
			RsaDigestSigner.oidMap["RIPEMD128"] = TeleTrusTObjectIdentifiers.RipeMD128;
			RsaDigestSigner.oidMap["RIPEMD160"] = TeleTrusTObjectIdentifiers.RipeMD160;
			RsaDigestSigner.oidMap["RIPEMD256"] = TeleTrusTObjectIdentifiers.RipeMD256;
			RsaDigestSigner.oidMap["SHA-1"] = X509ObjectIdentifiers.IdSha1;
			RsaDigestSigner.oidMap["SHA-224"] = NistObjectIdentifiers.IdSha224;
			RsaDigestSigner.oidMap["SHA-256"] = NistObjectIdentifiers.IdSha256;
			RsaDigestSigner.oidMap["SHA-384"] = NistObjectIdentifiers.IdSha384;
			RsaDigestSigner.oidMap["SHA-512"] = NistObjectIdentifiers.IdSha512;
			RsaDigestSigner.oidMap["MD2"] = PkcsObjectIdentifiers.MD2;
			RsaDigestSigner.oidMap["MD4"] = PkcsObjectIdentifiers.MD4;
			RsaDigestSigner.oidMap["MD5"] = PkcsObjectIdentifiers.MD5;
		}

		// Token: 0x06001B73 RID: 7027 RVA: 0x00096224 File Offset: 0x00095224
		public RsaDigestSigner(IDigest digest)
			: this(digest, (DerObjectIdentifier)RsaDigestSigner.oidMap[digest.AlgorithmName])
		{
		}

		// Token: 0x06001B74 RID: 7028 RVA: 0x00096250 File Offset: 0x00095250
		public RsaDigestSigner(IDigest digest, DerObjectIdentifier digestOid)
			: this(digest, new AlgorithmIdentifier(digestOid, DerNull.Instance))
		{
		}

		// Token: 0x06001B75 RID: 7029 RVA: 0x00096270 File Offset: 0x00095270
		public RsaDigestSigner(IDigest digest, AlgorithmIdentifier algId)
		{
			this.digest = digest;
			this.algId = algId;
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x000962A4 File Offset: 0x000952A4
		public virtual string AlgorithmName
		{
			get
			{
				return this.digest.AlgorithmName + "withRSA";
			}
		}

		// Token: 0x06001B77 RID: 7031 RVA: 0x000962C8 File Offset: 0x000952C8
		public virtual void Init(bool forSigning, ICipherParameters parameters)
		{
			this.forSigning = forSigning;
			AsymmetricKeyParameter asymmetricKeyParameter;
			if (parameters is ParametersWithRandom)
			{
				asymmetricKeyParameter = (AsymmetricKeyParameter)((ParametersWithRandom)parameters).Parameters;
			}
			else
			{
				asymmetricKeyParameter = (AsymmetricKeyParameter)parameters;
			}
			if (forSigning && !asymmetricKeyParameter.IsPrivate)
			{
				throw new InvalidKeyException("Signing requires private key.");
			}
			if (!forSigning && asymmetricKeyParameter.IsPrivate)
			{
				throw new InvalidKeyException("Verification requires public key.");
			}
			this.Reset();
			this.rsaEngine.Init(forSigning, parameters);
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x00096340 File Offset: 0x00095340
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x0009635C File Offset: 0x0009535C
		public virtual void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.digest.BlockUpdate(input, inOff, length);
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00096378 File Offset: 0x00095378
		public virtual byte[] GenerateSignature()
		{
			if (!this.forSigning)
			{
				throw new InvalidOperationException("RsaDigestSigner not initialised for signature generation.");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			byte[] array2 = this.DerEncode(array);
			return this.rsaEngine.ProcessBlock(array2, 0, array2.Length);
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x000963D0 File Offset: 0x000953D0
		public virtual bool VerifySignature(byte[] signature)
		{
			if (this.forSigning)
			{
				throw new InvalidOperationException("RsaDigestSigner not initialised for verification");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			byte[] array2;
			byte[] array3;
			try
			{
				array2 = this.rsaEngine.ProcessBlock(signature, 0, signature.Length);
				array3 = this.DerEncode(array);
			}
			catch (Exception)
			{
				return false;
			}
			if (array2.Length == array3.Length)
			{
				return Arrays.ConstantTimeAreEqual(array2, array3);
			}
			if (array2.Length == array3.Length - 2)
			{
				int num = array2.Length - array.Length - 2;
				int num2 = array3.Length - array.Length - 2;
				byte[] array4;
				(array4 = array3)[1] = array4[1] - 2;
				(array4 = array3)[3] = array4[3] - 2;
				int num3 = 0;
				for (int i = 0; i < array.Length; i++)
				{
					num3 |= (int)(array2[num + i] ^ array3[num2 + i]);
				}
				for (int j = 0; j < num; j++)
				{
					num3 |= (int)(array2[j] ^ array3[j]);
				}
				return num3 == 0;
			}
			return false;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x000964E8 File Offset: 0x000954E8
		public virtual void Reset()
		{
			this.digest.Reset();
		}

		// Token: 0x06001B7D RID: 7037 RVA: 0x00096500 File Offset: 0x00095500
		private byte[] DerEncode(byte[] hash)
		{
			if (this.algId == null)
			{
				return hash;
			}
			DigestInfo digestInfo = new DigestInfo(this.algId, hash);
			return digestInfo.GetDerEncoded();
		}

		// Token: 0x040010B7 RID: 4279
		private readonly IAsymmetricBlockCipher rsaEngine = new Pkcs1Encoding(new RsaBlindedEngine());

		// Token: 0x040010B8 RID: 4280
		private readonly AlgorithmIdentifier algId;

		// Token: 0x040010B9 RID: 4281
		private readonly IDigest digest;

		// Token: 0x040010BA RID: 4282
		private bool forSigning;

		// Token: 0x040010BB RID: 4283
		private static readonly IDictionary oidMap = Platform.CreateHashtable();
	}
}
