using System;
using Org.BouncyCastle.Crypto.Parameters;

namespace Org.BouncyCastle.Crypto.Engines
{
	/// A class that provides Twofish encryption operations.
	///
	/// This Java implementation is based on the Java reference
	/// implementation provided by Bruce Schneier and developed
	/// by Raif S. Naffah.
	// Token: 0x020002F9 RID: 761
	public sealed class TwofishEngine : IBlockCipher
	{
		// Token: 0x06001BE6 RID: 7142 RVA: 0x000A6E7C File Offset: 0x000A5E7C
		public TwofishEngine()
		{
			int[] array = new int[2];
			int[] array2 = new int[2];
			int[] array3 = new int[2];
			for (int i = 0; i < 256; i++)
			{
				int num = (int)(TwofishEngine.P[0, i] & byte.MaxValue);
				array[0] = num;
				array2[0] = this.Mx_X(num) & 255;
				array3[0] = this.Mx_Y(num) & 255;
				num = (int)(TwofishEngine.P[1, i] & byte.MaxValue);
				array[1] = num;
				array2[1] = this.Mx_X(num) & 255;
				array3[1] = this.Mx_Y(num) & 255;
				this.gMDS0[i] = array[1] | (array2[1] << 8) | (array3[1] << 16) | (array3[1] << 24);
				this.gMDS1[i] = array3[0] | (array3[0] << 8) | (array2[0] << 16) | (array[0] << 24);
				this.gMDS2[i] = array2[1] | (array3[1] << 8) | (array[1] << 16) | (array3[1] << 24);
				this.gMDS3[i] = array2[0] | (array[0] << 8) | (array3[0] << 16) | (array2[0] << 24);
			}
		}

		/// initialise a Twofish cipher.
		///
		/// @param forEncryption whether or not we are for encryption.
		/// @param parameters the parameters required to set up the cipher.
		/// @exception ArgumentException if the parameters argument is
		/// inappropriate.
		// Token: 0x06001BE7 RID: 7143 RVA: 0x000A6FF0 File Offset: 0x000A5FF0
		public void Init(bool forEncryption, ICipherParameters parameters)
		{
			if (!(parameters is KeyParameter))
			{
				throw new ArgumentException("invalid parameter passed to Twofish init - " + parameters.GetType().ToString());
			}
			this.encrypting = forEncryption;
			this.workingKey = ((KeyParameter)parameters).GetKey();
			this.k64Cnt = this.workingKey.Length / 8;
			this.SetKey(this.workingKey);
		}

		// Token: 0x170004EC RID: 1260
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x000A7054 File Offset: 0x000A6054
		public string AlgorithmName
		{
			get
			{
				return "Twofish";
			}
		}

		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x06001BE9 RID: 7145 RVA: 0x000A705B File Offset: 0x000A605B
		public bool IsPartialBlockOkay
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001BEA RID: 7146 RVA: 0x000A7060 File Offset: 0x000A6060
		public int ProcessBlock(byte[] input, int inOff, byte[] output, int outOff)
		{
			if (this.workingKey == null)
			{
				throw new InvalidOperationException("Twofish not initialised");
			}
			if (inOff + 16 > input.Length)
			{
				throw new DataLengthException("input buffer too short");
			}
			if (outOff + 16 > output.Length)
			{
				throw new DataLengthException("output buffer too short");
			}
			if (this.encrypting)
			{
				this.EncryptBlock(input, inOff, output, outOff);
			}
			else
			{
				this.DecryptBlock(input, inOff, output, outOff);
			}
			return 16;
		}

		// Token: 0x06001BEB RID: 7147 RVA: 0x000A70CB File Offset: 0x000A60CB
		public void Reset()
		{
			if (this.workingKey != null)
			{
				this.SetKey(this.workingKey);
			}
		}

		// Token: 0x06001BEC RID: 7148 RVA: 0x000A70E1 File Offset: 0x000A60E1
		public int GetBlockSize()
		{
			return 16;
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x000A70E8 File Offset: 0x000A60E8
		private void SetKey(byte[] key)
		{
			int[] array = new int[4];
			int[] array2 = new int[4];
			int[] array3 = new int[4];
			this.gSubKeys = new int[40];
			if (this.k64Cnt < 1)
			{
				throw new ArgumentException("Key size less than 64 bits");
			}
			if (this.k64Cnt > 4)
			{
				throw new ArgumentException("Key size larger than 256 bits");
			}
			for (int i = 0; i < this.k64Cnt; i++)
			{
				int num = i * 8;
				array[i] = this.BytesTo32Bits(key, num);
				array2[i] = this.BytesTo32Bits(key, num + 4);
				array3[this.k64Cnt - 1 - i] = this.RS_MDS_Encode(array[i], array2[i]);
			}
			for (int j = 0; j < 20; j++)
			{
				int num2 = j * 33686018;
				int num3 = this.F32(num2, array);
				int num4 = this.F32(num2 + 16843009, array2);
				num4 = (num4 << 8) | (int)((uint)num4 >> 24);
				num3 += num4;
				this.gSubKeys[j * 2] = num3;
				num3 += num4;
				this.gSubKeys[j * 2 + 1] = (num3 << 9) | (int)((uint)num3 >> 23);
			}
			int num5 = array3[0];
			int num6 = array3[1];
			int num7 = array3[2];
			int num8 = array3[3];
			this.gSBox = new int[1024];
			int k = 0;
			while (k < 256)
			{
				int num12;
				int num11;
				int num10;
				int num9 = (num10 = (num11 = (num12 = k)));
				switch (this.k64Cnt & 3)
				{
				case 0:
					num10 = (int)(TwofishEngine.P[1, num10] & byte.MaxValue) ^ this.M_b0(num8);
					num9 = (int)(TwofishEngine.P[0, num9] & byte.MaxValue) ^ this.M_b1(num8);
					num11 = (int)(TwofishEngine.P[0, num11] & byte.MaxValue) ^ this.M_b2(num8);
					num12 = (int)(TwofishEngine.P[1, num12] & byte.MaxValue) ^ this.M_b3(num8);
					goto IL_02AD;
				case 1:
					this.gSBox[k * 2] = this.gMDS0[(int)(TwofishEngine.P[0, num10] & byte.MaxValue) ^ this.M_b0(num5)];
					this.gSBox[k * 2 + 1] = this.gMDS1[(int)(TwofishEngine.P[0, num9] & byte.MaxValue) ^ this.M_b1(num5)];
					this.gSBox[k * 2 + 512] = this.gMDS2[(int)(TwofishEngine.P[1, num11] & byte.MaxValue) ^ this.M_b2(num5)];
					this.gSBox[k * 2 + 513] = this.gMDS3[(int)(TwofishEngine.P[1, num12] & byte.MaxValue) ^ this.M_b3(num5)];
					break;
				case 2:
					goto IL_0325;
				case 3:
					goto IL_02AD;
				}
				IL_0453:
				k++;
				continue;
				IL_0325:
				this.gSBox[k * 2] = this.gMDS0[(int)(TwofishEngine.P[0, (int)(TwofishEngine.P[0, num10] & byte.MaxValue) ^ this.M_b0(num6)] & byte.MaxValue) ^ this.M_b0(num5)];
				this.gSBox[k * 2 + 1] = this.gMDS1[(int)(TwofishEngine.P[0, (int)(TwofishEngine.P[1, num9] & byte.MaxValue) ^ this.M_b1(num6)] & byte.MaxValue) ^ this.M_b1(num5)];
				this.gSBox[k * 2 + 512] = this.gMDS2[(int)(TwofishEngine.P[1, (int)(TwofishEngine.P[0, num11] & byte.MaxValue) ^ this.M_b2(num6)] & byte.MaxValue) ^ this.M_b2(num5)];
				this.gSBox[k * 2 + 513] = this.gMDS3[(int)(TwofishEngine.P[1, (int)(TwofishEngine.P[1, num12] & byte.MaxValue) ^ this.M_b3(num6)] & byte.MaxValue) ^ this.M_b3(num5)];
				goto IL_0453;
				IL_02AD:
				num10 = (int)(TwofishEngine.P[1, num10] & byte.MaxValue) ^ this.M_b0(num7);
				num9 = (int)(TwofishEngine.P[1, num9] & byte.MaxValue) ^ this.M_b1(num7);
				num11 = (int)(TwofishEngine.P[0, num11] & byte.MaxValue) ^ this.M_b2(num7);
				num12 = (int)(TwofishEngine.P[0, num12] & byte.MaxValue) ^ this.M_b3(num7);
				goto IL_0325;
			}
		}

		/// Encrypt the given input starting at the given offset and place
		/// the result in the provided buffer starting at the given offset.
		/// The input will be an exact multiple of our blocksize.
		///
		/// encryptBlock uses the pre-calculated gSBox[] and subKey[]
		/// arrays.
		// Token: 0x06001BEE RID: 7150 RVA: 0x000A755C File Offset: 0x000A655C
		private void EncryptBlock(byte[] src, int srcIndex, byte[] dst, int dstIndex)
		{
			int num = this.BytesTo32Bits(src, srcIndex) ^ this.gSubKeys[0];
			int num2 = this.BytesTo32Bits(src, srcIndex + 4) ^ this.gSubKeys[1];
			int num3 = this.BytesTo32Bits(src, srcIndex + 8) ^ this.gSubKeys[2];
			int num4 = this.BytesTo32Bits(src, srcIndex + 12) ^ this.gSubKeys[3];
			int num5 = 8;
			for (int i = 0; i < 16; i += 2)
			{
				int num6 = this.Fe32_0(num);
				int num7 = this.Fe32_3(num2);
				num3 ^= num6 + num7 + this.gSubKeys[num5++];
				num3 = (int)(((uint)num3 >> 1) | (uint)((uint)num3 << 31));
				num4 = ((num4 << 1) | (int)((uint)num4 >> 31)) ^ (num6 + 2 * num7 + this.gSubKeys[num5++]);
				num6 = this.Fe32_0(num3);
				num7 = this.Fe32_3(num4);
				num ^= num6 + num7 + this.gSubKeys[num5++];
				num = (int)(((uint)num >> 1) | (uint)((uint)num << 31));
				num2 = ((num2 << 1) | (int)((uint)num2 >> 31)) ^ (num6 + 2 * num7 + this.gSubKeys[num5++]);
			}
			this.Bits32ToBytes(num3 ^ this.gSubKeys[4], dst, dstIndex);
			this.Bits32ToBytes(num4 ^ this.gSubKeys[5], dst, dstIndex + 4);
			this.Bits32ToBytes(num ^ this.gSubKeys[6], dst, dstIndex + 8);
			this.Bits32ToBytes(num2 ^ this.gSubKeys[7], dst, dstIndex + 12);
		}

		/// Decrypt the given input starting at the given offset and place
		/// the result in the provided buffer starting at the given offset.
		/// The input will be an exact multiple of our blocksize.
		// Token: 0x06001BEF RID: 7151 RVA: 0x000A76CC File Offset: 0x000A66CC
		private void DecryptBlock(byte[] src, int srcIndex, byte[] dst, int dstIndex)
		{
			int num = this.BytesTo32Bits(src, srcIndex) ^ this.gSubKeys[4];
			int num2 = this.BytesTo32Bits(src, srcIndex + 4) ^ this.gSubKeys[5];
			int num3 = this.BytesTo32Bits(src, srcIndex + 8) ^ this.gSubKeys[6];
			int num4 = this.BytesTo32Bits(src, srcIndex + 12) ^ this.gSubKeys[7];
			int num5 = 39;
			for (int i = 0; i < 16; i += 2)
			{
				int num6 = this.Fe32_0(num);
				int num7 = this.Fe32_3(num2);
				num4 ^= num6 + 2 * num7 + this.gSubKeys[num5--];
				num3 = ((num3 << 1) | (int)((uint)num3 >> 31)) ^ (num6 + num7 + this.gSubKeys[num5--]);
				num4 = (int)(((uint)num4 >> 1) | (uint)((uint)num4 << 31));
				num6 = this.Fe32_0(num3);
				num7 = this.Fe32_3(num4);
				num2 ^= num6 + 2 * num7 + this.gSubKeys[num5--];
				num = ((num << 1) | (int)((uint)num >> 31)) ^ (num6 + num7 + this.gSubKeys[num5--]);
				num2 = (int)(((uint)num2 >> 1) | (uint)((uint)num2 << 31));
			}
			this.Bits32ToBytes(num3 ^ this.gSubKeys[0], dst, dstIndex);
			this.Bits32ToBytes(num4 ^ this.gSubKeys[1], dst, dstIndex + 4);
			this.Bits32ToBytes(num ^ this.gSubKeys[2], dst, dstIndex + 8);
			this.Bits32ToBytes(num2 ^ this.gSubKeys[3], dst, dstIndex + 12);
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x000A783C File Offset: 0x000A683C
		private int F32(int x, int[] k32)
		{
			int num = this.M_b0(x);
			int num2 = this.M_b1(x);
			int num3 = this.M_b2(x);
			int num4 = this.M_b3(x);
			int num5 = k32[0];
			int num6 = k32[1];
			int num7 = k32[2];
			int num8 = k32[3];
			int num9 = 0;
			switch (this.k64Cnt & 3)
			{
			case 0:
				num = (int)(TwofishEngine.P[1, num] & byte.MaxValue) ^ this.M_b0(num8);
				num2 = (int)(TwofishEngine.P[0, num2] & byte.MaxValue) ^ this.M_b1(num8);
				num3 = (int)(TwofishEngine.P[0, num3] & byte.MaxValue) ^ this.M_b2(num8);
				num4 = (int)(TwofishEngine.P[1, num4] & byte.MaxValue) ^ this.M_b3(num8);
				break;
			case 1:
				return this.gMDS0[(int)(TwofishEngine.P[0, num] & byte.MaxValue) ^ this.M_b0(num5)] ^ this.gMDS1[(int)(TwofishEngine.P[0, num2] & byte.MaxValue) ^ this.M_b1(num5)] ^ this.gMDS2[(int)(TwofishEngine.P[1, num3] & byte.MaxValue) ^ this.M_b2(num5)] ^ this.gMDS3[(int)(TwofishEngine.P[1, num4] & byte.MaxValue) ^ this.M_b3(num5)];
			case 2:
				goto IL_01CF;
			case 3:
				break;
			default:
				return num9;
			}
			num = (int)(TwofishEngine.P[1, num] & byte.MaxValue) ^ this.M_b0(num7);
			num2 = (int)(TwofishEngine.P[1, num2] & byte.MaxValue) ^ this.M_b1(num7);
			num3 = (int)(TwofishEngine.P[0, num3] & byte.MaxValue) ^ this.M_b2(num7);
			num4 = (int)(TwofishEngine.P[0, num4] & byte.MaxValue) ^ this.M_b3(num7);
			IL_01CF:
			num9 = this.gMDS0[(int)(TwofishEngine.P[0, (int)(TwofishEngine.P[0, num] & byte.MaxValue) ^ this.M_b0(num6)] & byte.MaxValue) ^ this.M_b0(num5)] ^ this.gMDS1[(int)(TwofishEngine.P[0, (int)(TwofishEngine.P[1, num2] & byte.MaxValue) ^ this.M_b1(num6)] & byte.MaxValue) ^ this.M_b1(num5)] ^ this.gMDS2[(int)(TwofishEngine.P[1, (int)(TwofishEngine.P[0, num3] & byte.MaxValue) ^ this.M_b2(num6)] & byte.MaxValue) ^ this.M_b2(num5)] ^ this.gMDS3[(int)(TwofishEngine.P[1, (int)(TwofishEngine.P[1, num4] & byte.MaxValue) ^ this.M_b3(num6)] & byte.MaxValue) ^ this.M_b3(num5)];
			return num9;
		}

		/// Use (12, 8) Reed-Solomon code over GF(256) to produce
		/// a key S-box 32-bit entity from 2 key material 32-bit
		/// entities.
		///
		/// @param    k0 first 32-bit entity
		/// @param    k1 second 32-bit entity
		/// @return     Remainder polynomial Generated using RS code
		// Token: 0x06001BF1 RID: 7153 RVA: 0x000A7B10 File Offset: 0x000A6B10
		private int RS_MDS_Encode(int k0, int k1)
		{
			int num = k1;
			for (int i = 0; i < 4; i++)
			{
				num = this.RS_rem(num);
			}
			num ^= k0;
			for (int j = 0; j < 4; j++)
			{
				num = this.RS_rem(num);
			}
			return num;
		}

		/// * Reed-Solomon code parameters: (12,8) reversible code:
		///             		* <p>
		/// * <pre>
		/// * G(x) = x^4 + (a+1/a)x^3 + ax^2 + (a+1/a)x + 1
		/// * </pre>
		/// * where a = primitive root of field generator 0x14D
		///             		* </p>
		// Token: 0x06001BF2 RID: 7154 RVA: 0x000A7B4C File Offset: 0x000A6B4C
		private int RS_rem(int x)
		{
			int num = (int)(((uint)x >> 24) & 255U);
			int num2 = ((num << 1) ^ (((num & 128) != 0) ? 333 : 0)) & 255;
			int num3 = (int)(((uint)num >> 1) ^ (((num & 1) != 0) ? 166U : 0U) ^ (uint)num2);
			return (x << 8) ^ (num3 << 24) ^ (num2 << 16) ^ (num3 << 8) ^ num;
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x000A7BA7 File Offset: 0x000A6BA7
		private int LFSR1(int x)
		{
			return (x >> 1) ^ (((x & 1) != 0) ? 180 : 0);
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x000A7BBA File Offset: 0x000A6BBA
		private int LFSR2(int x)
		{
			return (x >> 2) ^ (((x & 2) != 0) ? 180 : 0) ^ (((x & 1) != 0) ? 90 : 0);
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x000A7BD8 File Offset: 0x000A6BD8
		private int Mx_X(int x)
		{
			return x ^ this.LFSR2(x);
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x000A7BE3 File Offset: 0x000A6BE3
		private int Mx_Y(int x)
		{
			return x ^ this.LFSR1(x) ^ this.LFSR2(x);
		}

		// Token: 0x06001BF7 RID: 7159 RVA: 0x000A7BF6 File Offset: 0x000A6BF6
		private int M_b0(int x)
		{
			return x & 255;
		}

		// Token: 0x06001BF8 RID: 7160 RVA: 0x000A7BFF File Offset: 0x000A6BFF
		private int M_b1(int x)
		{
			return (int)(((uint)x >> 8) & 255U);
		}

		// Token: 0x06001BF9 RID: 7161 RVA: 0x000A7C0A File Offset: 0x000A6C0A
		private int M_b2(int x)
		{
			return (int)(((uint)x >> 16) & 255U);
		}

		// Token: 0x06001BFA RID: 7162 RVA: 0x000A7C16 File Offset: 0x000A6C16
		private int M_b3(int x)
		{
			return (int)(((uint)x >> 24) & 255U);
		}

		// Token: 0x06001BFB RID: 7163 RVA: 0x000A7C24 File Offset: 0x000A6C24
		private int Fe32_0(int x)
		{
			return this.gSBox[2 * (x & 255)] ^ this.gSBox[(int)(1U + 2U * (((uint)x >> 8) & 255U))] ^ this.gSBox[(int)(512U + 2U * (((uint)x >> 16) & 255U))] ^ this.gSBox[(int)(513U + 2U * (((uint)x >> 24) & 255U))];
		}

		// Token: 0x06001BFC RID: 7164 RVA: 0x000A7C8C File Offset: 0x000A6C8C
		private int Fe32_3(int x)
		{
			return this.gSBox[(int)(2U * (((uint)x >> 24) & 255U))] ^ this.gSBox[1 + 2 * (x & 255)] ^ this.gSBox[(int)(512U + 2U * (((uint)x >> 8) & 255U))] ^ this.gSBox[(int)(513U + 2U * (((uint)x >> 16) & 255U))];
		}

		// Token: 0x06001BFD RID: 7165 RVA: 0x000A7CF2 File Offset: 0x000A6CF2
		private int BytesTo32Bits(byte[] b, int p)
		{
			return (int)(b[p] & byte.MaxValue) | ((int)(b[p + 1] & byte.MaxValue) << 8) | ((int)(b[p + 2] & byte.MaxValue) << 16) | ((int)(b[p + 3] & byte.MaxValue) << 24);
		}

		// Token: 0x06001BFE RID: 7166 RVA: 0x000A7D29 File Offset: 0x000A6D29
		private void Bits32ToBytes(int inData, byte[] b, int offset)
		{
			b[offset] = (byte)inData;
			b[offset + 1] = (byte)(inData >> 8);
			b[offset + 2] = (byte)(inData >> 16);
			b[offset + 3] = (byte)(inData >> 24);
		}

		/// Define the fixed p0/p1 permutations used in keyed S-box lookup.
		/// By changing the following constant definitions, the S-boxes will
		/// automatically Get changed in the Twofish engine.
		// Token: 0x04001311 RID: 4881
		private const int P_00 = 1;

		// Token: 0x04001312 RID: 4882
		private const int P_01 = 0;

		// Token: 0x04001313 RID: 4883
		private const int P_02 = 0;

		// Token: 0x04001314 RID: 4884
		private const int P_03 = 1;

		// Token: 0x04001315 RID: 4885
		private const int P_04 = 1;

		// Token: 0x04001316 RID: 4886
		private const int P_10 = 0;

		// Token: 0x04001317 RID: 4887
		private const int P_11 = 0;

		// Token: 0x04001318 RID: 4888
		private const int P_12 = 1;

		// Token: 0x04001319 RID: 4889
		private const int P_13 = 1;

		// Token: 0x0400131A RID: 4890
		private const int P_14 = 0;

		// Token: 0x0400131B RID: 4891
		private const int P_20 = 1;

		// Token: 0x0400131C RID: 4892
		private const int P_21 = 1;

		// Token: 0x0400131D RID: 4893
		private const int P_22 = 0;

		// Token: 0x0400131E RID: 4894
		private const int P_23 = 0;

		// Token: 0x0400131F RID: 4895
		private const int P_24 = 0;

		// Token: 0x04001320 RID: 4896
		private const int P_30 = 0;

		// Token: 0x04001321 RID: 4897
		private const int P_31 = 1;

		// Token: 0x04001322 RID: 4898
		private const int P_32 = 1;

		// Token: 0x04001323 RID: 4899
		private const int P_33 = 0;

		// Token: 0x04001324 RID: 4900
		private const int P_34 = 1;

		// Token: 0x04001325 RID: 4901
		private const int GF256_FDBK = 361;

		// Token: 0x04001326 RID: 4902
		private const int GF256_FDBK_2 = 180;

		// Token: 0x04001327 RID: 4903
		private const int GF256_FDBK_4 = 90;

		// Token: 0x04001328 RID: 4904
		private const int RS_GF_FDBK = 333;

		// Token: 0x04001329 RID: 4905
		private const int ROUNDS = 16;

		// Token: 0x0400132A RID: 4906
		private const int MAX_ROUNDS = 16;

		// Token: 0x0400132B RID: 4907
		private const int BLOCK_SIZE = 16;

		// Token: 0x0400132C RID: 4908
		private const int MAX_KEY_BITS = 256;

		// Token: 0x0400132D RID: 4909
		private const int INPUT_WHITEN = 0;

		// Token: 0x0400132E RID: 4910
		private const int OUTPUT_WHITEN = 4;

		// Token: 0x0400132F RID: 4911
		private const int ROUND_SUBKEYS = 8;

		// Token: 0x04001330 RID: 4912
		private const int TOTAL_SUBKEYS = 40;

		// Token: 0x04001331 RID: 4913
		private const int SK_STEP = 33686018;

		// Token: 0x04001332 RID: 4914
		private const int SK_BUMP = 16843009;

		// Token: 0x04001333 RID: 4915
		private const int SK_ROTL = 9;

		// Token: 0x04001334 RID: 4916
		private static readonly byte[,] P = new byte[,]
		{
			{
				169, 103, 179, 232, 4, 253, 163, 118, 154, 146,
				128, 120, 228, 221, 209, 56, 13, 198, 53, 152,
				24, 247, 236, 108, 67, 117, 55, 38, 250, 19,
				148, 72, 242, 208, 139, 48, 132, 84, 223, 35,
				25, 91, 61, 89, 243, 174, 162, 130, 99, 1,
				131, 46, 217, 81, 155, 124, 166, 235, 165, 190,
				22, 12, 227, 97, 192, 140, 58, 245, 115, 44,
				37, 11, 187, 78, 137, 107, 83, 106, 180, 241,
				225, 230, 189, 69, 226, 244, 182, 102, 204, 149,
				3, 86, 212, 28, 30, 215, 251, 195, 142, 181,
				233, 207, 191, 186, 234, 119, 57, 175, 51, 201,
				98, 113, 129, 121, 9, 173, 36, 205, 249, 216,
				229, 197, 185, 77, 68, 8, 134, 231, 161, 29,
				170, 237, 6, 112, 178, 210, 65, 123, 160, 17,
				49, 194, 39, 144, 32, 246, 96, byte.MaxValue, 150, 92,
				177, 171, 158, 156, 82, 27, 95, 147, 10, 239,
				145, 133, 73, 238, 45, 79, 143, 59, 71, 135,
				109, 70, 214, 62, 105, 100, 42, 206, 203, 47,
				252, 151, 5, 122, 172, 127, 213, 26, 75, 14,
				167, 90, 40, 20, 63, 41, 136, 60, 76, 2,
				184, 218, 176, 23, 85, 31, 138, 125, 87, 199,
				141, 116, 183, 196, 159, 114, 126, 21, 34, 18,
				88, 7, 153, 52, 110, 80, 222, 104, 101, 188,
				219, 248, 200, 168, 43, 64, 220, 254, 50, 164,
				202, 16, 33, 240, 211, 93, 15, 0, 111, 157,
				54, 66, 74, 94, 193, 224
			},
			{
				117, 243, 198, 244, 219, 123, 251, 200, 74, 211,
				230, 107, 69, 125, 232, 75, 214, 50, 216, 253,
				55, 113, 241, 225, 48, 15, 248, 27, 135, 250,
				6, 63, 94, 186, 174, 91, 138, 0, 188, 157,
				109, 193, 177, 14, 128, 93, 210, 213, 160, 132,
				7, 20, 181, 144, 44, 163, 178, 115, 76, 84,
				146, 116, 54, 81, 56, 176, 189, 90, 252, 96,
				98, 150, 108, 66, 247, 16, 124, 40, 39, 140,
				19, 149, 156, 199, 36, 70, 59, 112, 202, 227,
				133, 203, 17, 208, 147, 184, 166, 131, 32, byte.MaxValue,
				159, 119, 195, 204, 3, 111, 8, 191, 64, 231,
				43, 226, 121, 12, 170, 130, 65, 58, 234, 185,
				228, 154, 164, 151, 126, 218, 122, 23, 102, 148,
				161, 29, 61, 240, 222, 179, 11, 114, 167, 28,
				239, 209, 83, 62, 143, 51, 38, 95, 236, 118,
				42, 73, 129, 136, 238, 33, 196, 26, 235, 217,
				197, 57, 153, 205, 173, 49, 139, 1, 24, 35,
				221, 31, 78, 45, 249, 72, 79, 242, 101, 142,
				120, 92, 88, 25, 141, 229, 152, 87, 103, 127,
				5, 100, 175, 99, 182, 254, 245, 183, 60, 165,
				206, 233, 104, 68, 224, 77, 67, 105, 41, 46,
				172, 21, 89, 168, 10, 158, 110, 71, 223, 52,
				53, 106, 207, 220, 34, 201, 192, 155, 137, 212,
				237, 171, 18, 162, 13, 82, 187, 2, 47, 169,
				215, 97, 30, 180, 80, 4, 246, 194, 22, 37,
				134, 86, 85, 9, 190, 145
			}
		};

		// Token: 0x04001335 RID: 4917
		private bool encrypting;

		// Token: 0x04001336 RID: 4918
		private int[] gMDS0 = new int[256];

		// Token: 0x04001337 RID: 4919
		private int[] gMDS1 = new int[256];

		// Token: 0x04001338 RID: 4920
		private int[] gMDS2 = new int[256];

		// Token: 0x04001339 RID: 4921
		private int[] gMDS3 = new int[256];

		/// gSubKeys[] and gSBox[] are eventually used in the
		/// encryption and decryption methods.
		// Token: 0x0400133A RID: 4922
		private int[] gSubKeys;

		// Token: 0x0400133B RID: 4923
		private int[] gSBox;

		// Token: 0x0400133C RID: 4924
		private int k64Cnt;

		// Token: 0x0400133D RID: 4925
		private byte[] workingKey;
	}
}
