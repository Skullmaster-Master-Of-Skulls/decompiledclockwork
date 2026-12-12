using System;
using System.IO;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Security;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003F3 RID: 1011
	public class DsaDigestSigner : ISigner
	{
		// Token: 0x06001AE6 RID: 6886 RVA: 0x00092858 File Offset: 0x00091858
		public DsaDigestSigner(IDsa signer, IDigest digest)
		{
			this.digest = digest;
			this.dsaSigner = signer;
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001AE7 RID: 6887 RVA: 0x0009287C File Offset: 0x0009187C
		public virtual string AlgorithmName
		{
			get
			{
				return this.digest.AlgorithmName + "with" + this.dsaSigner.AlgorithmName;
			}
		}

		// Token: 0x06001AE8 RID: 6888 RVA: 0x000928AC File Offset: 0x000918AC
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

		// Token: 0x06001AE9 RID: 6889 RVA: 0x00092924 File Offset: 0x00091924
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x06001AEA RID: 6890 RVA: 0x00092940 File Offset: 0x00091940
		public virtual void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.digest.BlockUpdate(input, inOff, length);
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x0009295C File Offset: 0x0009195C
		public virtual byte[] GenerateSignature()
		{
			if (!this.forSigning)
			{
				throw new InvalidOperationException("DSADigestSigner not initialised for signature generation.");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			BigInteger[] array2 = this.dsaSigner.GenerateSignature(array);
			return this.DerEncode(array2[0], array2[1]);
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x000929B4 File Offset: 0x000919B4
		public virtual bool VerifySignature(byte[] signature)
		{
			if (this.forSigning)
			{
				throw new InvalidOperationException("DSADigestSigner not initialised for verification");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			bool flag;
			try
			{
				BigInteger[] array2 = this.DerDecode(signature);
				flag = this.dsaSigner.VerifySignature(array, array2[0], array2[1]);
			}
			catch (IOException)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x00092A34 File Offset: 0x00091A34
		public virtual void Reset()
		{
			this.digest.Reset();
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x00092A4C File Offset: 0x00091A4C
		private byte[] DerEncode(BigInteger r, BigInteger s)
		{
			return new DerSequence(new Asn1Encodable[]
			{
				new DerInteger(r),
				new DerInteger(s)
			}).GetDerEncoded();
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x00092A80 File Offset: 0x00091A80
		private BigInteger[] DerDecode(byte[] encoding)
		{
			Asn1Sequence asn1Sequence = (Asn1Sequence)Asn1Object.FromByteArray(encoding);
			return new BigInteger[]
			{
				((DerInteger)asn1Sequence[0]).Value,
				((DerInteger)asn1Sequence[1]).Value
			};
		}

		// Token: 0x04001053 RID: 4179
		private readonly IDigest digest;

		// Token: 0x04001054 RID: 4180
		private readonly IDsa dsaSigner;

		// Token: 0x04001055 RID: 4181
		private bool forSigning;
	}
}
