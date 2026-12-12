using System;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Encodings
{
	// Token: 0x02000300 RID: 768
	public class Pkcs1Encoding : IAsymmetricBlockCipher
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x00059B54 File Offset: 0x00058B54
		// (set) Token: 0x06001388 RID: 5000 RVA: 0x00059B68 File Offset: 0x00058B68
		public static bool StrictLengthEnabled
		{
			get
			{
				return Pkcs1Encoding.strictLengthEnabled[0];
			}
			set
			{
				Pkcs1Encoding.strictLengthEnabled[0] = value;
			}
		}

		// Token: 0x06001389 RID: 5001 RVA: 0x00059B80 File Offset: 0x00058B80
		static Pkcs1Encoding()
		{
			string environmentVariable = Platform.GetEnvironmentVariable("Org.BouncyCastle.Pkcs1.Strict");
			Pkcs1Encoding.strictLengthEnabled = new bool[] { environmentVariable == null || environmentVariable.Equals("true") };
		}

		// Token: 0x0600138A RID: 5002 RVA: 0x00059BBC File Offset: 0x00058BBC
		public Pkcs1Encoding(IAsymmetricBlockCipher cipher)
		{
			this.engine = cipher;
			this.useStrictLength = Pkcs1Encoding.StrictLengthEnabled;
		}

		// Token: 0x0600138B RID: 5003 RVA: 0x00059BF0 File Offset: 0x00058BF0
		public Pkcs1Encoding(IAsymmetricBlockCipher cipher, int pLen)
		{
			this.engine = cipher;
			this.useStrictLength = Pkcs1Encoding.StrictLengthEnabled;
			this.pLen = pLen;
		}

		// Token: 0x0600138C RID: 5004 RVA: 0x00059C2C File Offset: 0x00058C2C
		public Pkcs1Encoding(IAsymmetricBlockCipher cipher, byte[] fallback)
		{
			this.engine = cipher;
			this.useStrictLength = Pkcs1Encoding.StrictLengthEnabled;
			this.fallback = fallback;
			this.pLen = fallback.Length;
		}

		// Token: 0x0600138D RID: 5005 RVA: 0x00059C70 File Offset: 0x00058C70
		public IAsymmetricBlockCipher GetUnderlyingCipher()
		{
			return this.engine;
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x0600138E RID: 5006 RVA: 0x00059C84 File Offset: 0x00058C84
		public string AlgorithmName
		{
			get
			{
				return this.engine.AlgorithmName + "/PKCS1Padding";
			}
		}

		// Token: 0x0600138F RID: 5007 RVA: 0x00059CA8 File Offset: 0x00058CA8
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			AsymmetricKeyParameter asymmetricKeyParameter;
			if (parameters is ParametersWithRandom)
			{
				ParametersWithRandom parametersWithRandom = (ParametersWithRandom)parameters;
				this.random = parametersWithRandom.Random;
				asymmetricKeyParameter = (AsymmetricKeyParameter)parametersWithRandom.Parameters;
			}
			else
			{
				this.random = new SecureRandom();
				asymmetricKeyParameter = (AsymmetricKeyParameter)parameters;
			}
			this.engine.Init(forEncryption, parameters);
			this.forPrivateKey = asymmetricKeyParameter.IsPrivate;
			this.forEncryption = forEncryption;
		}

		// Token: 0x06001390 RID: 5008 RVA: 0x00059D10 File Offset: 0x00058D10
		public int GetInputBlockSize()
		{
			int inputBlockSize = this.engine.GetInputBlockSize();
			if (!this.forEncryption)
			{
				return inputBlockSize;
			}
			return inputBlockSize - 10;
		}

		// Token: 0x06001391 RID: 5009 RVA: 0x00059D38 File Offset: 0x00058D38
		public int GetOutputBlockSize()
		{
			int outputBlockSize = this.engine.GetOutputBlockSize();
			if (!this.forEncryption)
			{
				return outputBlockSize - 10;
			}
			return outputBlockSize;
		}

		// Token: 0x06001392 RID: 5010 RVA: 0x00059D60 File Offset: 0x00058D60
		public byte[] ProcessBlock(byte[] input, int inOff, int length)
		{
			if (!this.forEncryption)
			{
				return this.DecodeBlock(input, inOff, length);
			}
			return this.EncodeBlock(input, inOff, length);
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x00059D88 File Offset: 0x00058D88
		private byte[] EncodeBlock(byte[] input, int inOff, int inLen)
		{
			if (inLen > this.GetInputBlockSize())
			{
				throw new ArgumentException("input data too large", "inLen");
			}
			byte[] array = new byte[this.engine.GetInputBlockSize()];
			if (this.forPrivateKey)
			{
				array[0] = 1;
				for (int num = 1; num != array.Length - inLen - 1; num++)
				{
					array[num] = byte.MaxValue;
				}
			}
			else
			{
				this.random.NextBytes(array);
				array[0] = 2;
				for (int num2 = 1; num2 != array.Length - inLen - 1; num2++)
				{
					while (array[num2] == 0)
					{
						array[num2] = (byte)this.random.NextInt();
					}
				}
			}
			array[array.Length - inLen - 1] = 0;
			Array.Copy(input, inOff, array, array.Length - inLen, inLen);
			return this.engine.ProcessBlock(array, 0, array.Length);
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x00059E48 File Offset: 0x00058E48
		private static int CheckPkcs1Encoding(byte[] encoded, int pLen)
		{
			int num = 0;
			num |= (int)(encoded[0] ^ 2);
			int num2 = encoded.Length - (pLen + 1);
			for (int i = 1; i < num2; i++)
			{
				int num3 = (int)encoded[i];
				num3 |= num3 >> 1;
				num3 |= num3 >> 2;
				num3 |= num3 >> 4;
				num |= (num3 & 1) - 1;
			}
			num |= (int)encoded[encoded.Length - (pLen + 1)];
			num |= num >> 1;
			num |= num >> 2;
			num |= num >> 4;
			return ~((num & 1) - 1);
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x00059EB8 File Offset: 0x00058EB8
		private byte[] DecodeBlockOrRandom(byte[] input, int inOff, int inLen)
		{
			if (!this.forPrivateKey)
			{
				throw new InvalidCipherTextException("sorry, this method is only for decryption, not for signing");
			}
			byte[] array = this.engine.ProcessBlock(input, inOff, inLen);
			byte[] array2;
			if (this.fallback == null)
			{
				array2 = new byte[this.pLen];
				this.random.NextBytes(array2);
			}
			else
			{
				array2 = this.fallback;
			}
			if (array.Length < this.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block truncated");
			}
			if (this.useStrictLength && array.Length != this.engine.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block incorrect size");
			}
			int num = Pkcs1Encoding.CheckPkcs1Encoding(array, this.pLen);
			byte[] array3 = new byte[this.pLen];
			for (int i = 0; i < this.pLen; i++)
			{
				array3[i] = (byte)(((int)array[i + (array.Length - this.pLen)] & ~num) | ((int)array2[i] & num));
			}
			return array3;
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x00059F98 File Offset: 0x00058F98
		private byte[] DecodeBlock(byte[] input, int inOff, int inLen)
		{
			if (this.pLen != -1)
			{
				return this.DecodeBlockOrRandom(input, inOff, inLen);
			}
			byte[] array = this.engine.ProcessBlock(input, inOff, inLen);
			if (array.Length < this.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block truncated");
			}
			byte b = array[0];
			if (b != 1 && b != 2)
			{
				throw new InvalidCipherTextException("unknown block type");
			}
			if (this.useStrictLength && array.Length != this.engine.GetOutputBlockSize())
			{
				throw new InvalidCipherTextException("block incorrect size");
			}
			int num;
			for (num = 1; num != array.Length; num++)
			{
				byte b2 = array[num];
				if (b2 == 0)
				{
					break;
				}
				if (b == 1 && b2 != 255)
				{
					throw new InvalidCipherTextException("block padding incorrect");
				}
			}
			num++;
			if (num > array.Length || num < 10)
			{
				throw new InvalidCipherTextException("no data in block");
			}
			byte[] array2 = new byte[array.Length - num];
			Array.Copy(array, num, array2, 0, array2.Length);
			return array2;
		}

		// Token: 0x04000BF9 RID: 3065
		public const string StrictLengthEnabledProperty = "Org.BouncyCastle.Pkcs1.Strict";

		// Token: 0x04000BFA RID: 3066
		private const int HeaderLength = 10;

		// Token: 0x04000BFB RID: 3067
		private static readonly bool[] strictLengthEnabled;

		// Token: 0x04000BFC RID: 3068
		private SecureRandom random;

		// Token: 0x04000BFD RID: 3069
		private IAsymmetricBlockCipher engine;

		// Token: 0x04000BFE RID: 3070
		private bool forEncryption;

		// Token: 0x04000BFF RID: 3071
		private bool forPrivateKey;

		// Token: 0x04000C00 RID: 3072
		private bool useStrictLength;

		// Token: 0x04000C01 RID: 3073
		private int pLen = -1;

		// Token: 0x04000C02 RID: 3074
		private byte[] fallback = null;
	}
}
