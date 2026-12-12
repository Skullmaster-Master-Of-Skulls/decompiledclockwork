using System;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Macs
{
	// Token: 0x02000362 RID: 866
	public class GMac : IMac
	{
		// Token: 0x0600172A RID: 5930 RVA: 0x00083A84 File Offset: 0x00082A84
		public GMac(GcmBlockCipher cipher)
			: this(cipher, 128)
		{
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x00083AA0 File Offset: 0x00082AA0
		public GMac(GcmBlockCipher cipher, int macSizeBits)
		{
			this.cipher = cipher;
			this.macSizeBits = macSizeBits;
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00083AC4 File Offset: 0x00082AC4
		public void Init(ICipherParameters parameters)
		{
			if (parameters is ParametersWithIV)
			{
				ParametersWithIV parametersWithIV = (ParametersWithIV)parameters;
				byte[] iv = parametersWithIV.GetIV();
				KeyParameter keyParameter = (KeyParameter)parametersWithIV.Parameters;
				this.cipher.Init(true, new AeadParameters(keyParameter, this.macSizeBits, iv));
				return;
			}
			throw new ArgumentException("GMAC requires ParametersWithIV");
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x0600172D RID: 5933 RVA: 0x00083B18 File Offset: 0x00082B18
		public string AlgorithmName
		{
			get
			{
				return this.cipher.GetUnderlyingCipher().AlgorithmName + "-GMAC";
			}
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00083B40 File Offset: 0x00082B40
		public int GetMacSize()
		{
			return this.macSizeBits / 8;
		}

		// Token: 0x0600172F RID: 5935 RVA: 0x00083B58 File Offset: 0x00082B58
		public void Update(byte input)
		{
			this.cipher.ProcessAadByte(input);
		}

		// Token: 0x06001730 RID: 5936 RVA: 0x00083B74 File Offset: 0x00082B74
		public void BlockUpdate(byte[] input, int inOff, int len)
		{
			this.cipher.ProcessAadBytes(input, inOff, len);
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00083B90 File Offset: 0x00082B90
		public int DoFinal(byte[] output, int outOff)
		{
			int num;
			try
			{
				num = this.cipher.DoFinal(output, outOff);
			}
			catch (InvalidCipherTextException ex)
			{
				throw new InvalidOperationException(ex.ToString());
			}
			return num;
		}

		// Token: 0x06001732 RID: 5938 RVA: 0x00083BD8 File Offset: 0x00082BD8
		public void Reset()
		{
			this.cipher.Reset();
		}

		// Token: 0x04000E86 RID: 3718
		private readonly GcmBlockCipher cipher;

		// Token: 0x04000E87 RID: 3719
		private readonly int macSizeBits;
	}
}
