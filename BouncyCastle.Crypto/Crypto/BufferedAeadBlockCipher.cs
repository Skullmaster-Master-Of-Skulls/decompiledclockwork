using System;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto
{
	// Token: 0x020004B3 RID: 1203
	public class BufferedAeadBlockCipher : BufferedCipherBase
	{
		// Token: 0x060020D8 RID: 8408 RVA: 0x000ABB08 File Offset: 0x000AAB08
		public BufferedAeadBlockCipher(IAeadBlockCipher cipher)
		{
			if (cipher == null)
			{
				throw new ArgumentNullException("cipher");
			}
			this.cipher = cipher;
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x000ABB30 File Offset: 0x000AAB30
		public override string AlgorithmName
		{
			get
			{
				return this.cipher.AlgorithmName;
			}
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x000ABB48 File Offset: 0x000AAB48
		public override void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (parameters is ParametersWithRandom)
			{
				parameters = ((ParametersWithRandom)parameters).Parameters;
			}
			this.cipher.Init(forEncryption, parameters);
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x000ABB78 File Offset: 0x000AAB78
		public override int GetBlockSize()
		{
			return this.cipher.GetBlockSize();
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x000ABB90 File Offset: 0x000AAB90
		public override int GetUpdateOutputSize(int length)
		{
			return this.cipher.GetUpdateOutputSize(length);
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000ABBAC File Offset: 0x000AABAC
		public override int GetOutputSize(int length)
		{
			return this.cipher.GetOutputSize(length);
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x000ABBC8 File Offset: 0x000AABC8
		public override int ProcessByte(byte input, byte[] output, int outOff)
		{
			return this.cipher.ProcessByte(input, output, outOff);
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x000ABBE4 File Offset: 0x000AABE4
		public override byte[] ProcessByte(byte input)
		{
			int updateOutputSize = this.GetUpdateOutputSize(1);
			byte[] array = ((updateOutputSize > 0) ? new byte[updateOutputSize] : null);
			int num = this.ProcessByte(input, array, 0);
			if (updateOutputSize > 0 && num < updateOutputSize)
			{
				byte[] array2 = new byte[num];
				Array.Copy(array, 0, array2, 0, num);
				array = array2;
			}
			return array;
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x000ABC30 File Offset: 0x000AAC30
		public override byte[] ProcessBytes(byte[] input, int inOff, int length)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (length < 1)
			{
				return null;
			}
			int updateOutputSize = this.GetUpdateOutputSize(length);
			byte[] array = ((updateOutputSize > 0) ? new byte[updateOutputSize] : null);
			int num = this.ProcessBytes(input, inOff, length, array, 0);
			if (updateOutputSize > 0 && num < updateOutputSize)
			{
				byte[] array2 = new byte[num];
				Array.Copy(array, 0, array2, 0, num);
				array = array2;
			}
			return array;
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x000ABC90 File Offset: 0x000AAC90
		public override int ProcessBytes(byte[] input, int inOff, int length, byte[] output, int outOff)
		{
			return this.cipher.ProcessBytes(input, inOff, length, output, outOff);
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x000ABCB0 File Offset: 0x000AACB0
		public override byte[] DoFinal()
		{
			byte[] array = new byte[this.GetOutputSize(0)];
			int num = this.DoFinal(array, 0);
			if (num < array.Length)
			{
				byte[] array2 = new byte[num];
				Array.Copy(array, 0, array2, 0, num);
				array = array2;
			}
			return array;
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x000ABCF0 File Offset: 0x000AACF0
		public override byte[] DoFinal(byte[] input, int inOff, int inLen)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			byte[] array = new byte[this.GetOutputSize(inLen)];
			int num = ((inLen > 0) ? this.ProcessBytes(input, inOff, inLen, array, 0) : 0);
			num += this.DoFinal(array, num);
			if (num < array.Length)
			{
				byte[] array2 = new byte[num];
				Array.Copy(array, 0, array2, 0, num);
				array = array2;
			}
			return array;
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x000ABD50 File Offset: 0x000AAD50
		public override int DoFinal(byte[] output, int outOff)
		{
			return this.cipher.DoFinal(output, outOff);
		}

		// Token: 0x060020E5 RID: 8421 RVA: 0x000ABD6C File Offset: 0x000AAD6C
		public override void Reset()
		{
			this.cipher.Reset();
		}

		// Token: 0x04001490 RID: 5264
		private readonly IAeadBlockCipher cipher;
	}
}
