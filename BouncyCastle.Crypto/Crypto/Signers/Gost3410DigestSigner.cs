using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003FA RID: 1018
	public class Gost3410DigestSigner : ISigner
	{
		// Token: 0x06001B1A RID: 6938 RVA: 0x00093968 File Offset: 0x00092968
		public Gost3410DigestSigner(IDsa signer, IDigest digest)
		{
			this.dsaSigner = signer;
			this.digest = digest;
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001B1B RID: 6939 RVA: 0x0009398C File Offset: 0x0009298C
		public virtual string AlgorithmName
		{
			get
			{
				return this.digest.AlgorithmName + "with" + this.dsaSigner.AlgorithmName;
			}
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x000939BC File Offset: 0x000929BC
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
				throw new InvalidKeyException("Signing Requires Private Key.");
			}
			if (!forSigning && asymmetricKeyParameter.IsPrivate)
			{
				throw new InvalidKeyException("Verification Requires Public Key.");
			}
			this.Reset();
			this.dsaSigner.Init(forSigning, parameters);
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x00093A34 File Offset: 0x00092A34
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x00093A50 File Offset: 0x00092A50
		public virtual void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.digest.BlockUpdate(input, inOff, length);
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x00093A6C File Offset: 0x00092A6C
		public virtual byte[] GenerateSignature()
		{
			if (!this.forSigning)
			{
				throw new InvalidOperationException("GOST3410DigestSigner not initialised for signature generation.");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			byte[] array6;
			try
			{
				BigInteger[] array2 = this.dsaSigner.GenerateSignature(array);
				byte[] array3 = new byte[64];
				byte[] array4 = array2[0].ToByteArrayUnsigned();
				byte[] array5 = array2[1].ToByteArrayUnsigned();
				array5.CopyTo(array3, 32 - array5.Length);
				array4.CopyTo(array3, 64 - array4.Length);
				array6 = array3;
			}
			catch (Exception ex)
			{
				throw new SignatureException(ex.Message, ex);
			}
			return array6;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x00093B24 File Offset: 0x00092B24
		public virtual bool VerifySignature(byte[] signature)
		{
			if (this.forSigning)
			{
				throw new InvalidOperationException("DSADigestSigner not initialised for verification");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			BigInteger bigInteger;
			BigInteger bigInteger2;
			try
			{
				bigInteger = new BigInteger(1, signature, 32, 32);
				bigInteger2 = new BigInteger(1, signature, 0, 32);
			}
			catch (Exception ex)
			{
				throw new SignatureException("error decoding signature bytes.", ex);
			}
			return this.dsaSigner.VerifySignature(array, bigInteger, bigInteger2);
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x00093BB4 File Offset: 0x00092BB4
		public virtual void Reset()
		{
			this.digest.Reset();
		}

		// Token: 0x04001065 RID: 4197
		private readonly IDigest digest;

		// Token: 0x04001066 RID: 4198
		private readonly IDsa dsaSigner;

		// Token: 0x04001067 RID: 4199
		private bool forSigning;
	}
}
