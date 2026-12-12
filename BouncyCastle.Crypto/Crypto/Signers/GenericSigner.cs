using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Signers
{
	// Token: 0x020003F9 RID: 1017
	public class GenericSigner : ISigner
	{
		// Token: 0x06001B12 RID: 6930 RVA: 0x00093738 File Offset: 0x00092738
		public GenericSigner(IAsymmetricBlockCipher engine, IDigest digest)
		{
			this.engine = engine;
			this.digest = digest;
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x0009375C File Offset: 0x0009275C
		public virtual string AlgorithmName
		{
			get
			{
				return string.Concat(new string[]
				{
					"Generic(",
					this.engine.AlgorithmName,
					"/",
					this.digest.AlgorithmName,
					")"
				});
			}
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x000937AC File Offset: 0x000927AC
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
			this.engine.Init(forSigning, parameters);
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x00093824 File Offset: 0x00092824
		public virtual void Update(byte input)
		{
			this.digest.Update(input);
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x00093840 File Offset: 0x00092840
		public virtual void BlockUpdate(byte[] input, int inOff, int length)
		{
			this.digest.BlockUpdate(input, inOff, length);
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x0009385C File Offset: 0x0009285C
		public virtual byte[] GenerateSignature()
		{
			if (!this.forSigning)
			{
				throw new InvalidOperationException("GenericSigner not initialised for signature generation.");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			return this.engine.ProcessBlock(array, 0, array.Length);
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x000938AC File Offset: 0x000928AC
		public virtual bool VerifySignature(byte[] signature)
		{
			if (this.forSigning)
			{
				throw new InvalidOperationException("GenericSigner not initialised for verification");
			}
			byte[] array = new byte[this.digest.GetDigestSize()];
			this.digest.DoFinal(array, 0);
			bool flag;
			try
			{
				byte[] array2 = this.engine.ProcessBlock(signature, 0, signature.Length);
				if (array2.Length < array.Length)
				{
					byte[] array3 = new byte[array.Length];
					Array.Copy(array2, 0, array3, array3.Length - array2.Length, array2.Length);
					array2 = array3;
				}
				flag = Arrays.ConstantTimeAreEqual(array2, array);
			}
			catch (Exception)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00093950 File Offset: 0x00092950
		public virtual void Reset()
		{
			this.digest.Reset();
		}

		// Token: 0x04001062 RID: 4194
		private readonly IAsymmetricBlockCipher engine;

		// Token: 0x04001063 RID: 4195
		private readonly IDigest digest;

		// Token: 0x04001064 RID: 4196
		private bool forSigning;
	}
}
