using System;
using Org.BouncyCastle.Crypto.Utilities;

namespace Org.BouncyCastle.Crypto.Engines
{
	// Token: 0x0200030D RID: 781
	public sealed class Cast6Engine : Cast5Engine
	{
		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600142D RID: 5165 RVA: 0x00069208 File Offset: 0x00068208
		public override string AlgorithmName
		{
			get
			{
				return "CAST6";
			}
		}

		// Token: 0x0600142E RID: 5166 RVA: 0x0006921C File Offset: 0x0006821C
		public override void Reset()
		{
		}

		// Token: 0x0600142F RID: 5167 RVA: 0x0006922C File Offset: 0x0006822C
		public override int GetBlockSize()
		{
			return 16;
		}

		// Token: 0x06001430 RID: 5168 RVA: 0x0006923C File Offset: 0x0006823C
		internal override void SetKey(byte[] key)
		{
			uint num = 1518500249U;
			uint num2 = 1859775393U;
			int num3 = 19;
			int num4 = 17;
			for (int i = 0; i < 24; i++)
			{
				for (int j = 0; j < 8; j++)
				{
					this._Tm[i * 8 + j] = num;
					num += num2;
					this._Tr[i * 8 + j] = num3;
					num3 = (num3 + num4) & 31;
				}
			}
			byte[] array = new byte[64];
			key.CopyTo(array, 0);
			for (int k = 0; k < 8; k++)
			{
				this._workingKey[k] = Pack.BE_To_UInt32(array, k * 4);
			}
			for (int l = 0; l < 12; l++)
			{
				int num5 = l * 2 * 8;
				uint[] array2;
				(array2 = this._workingKey)[6] = array2[6] ^ Cast5Engine.F1(this._workingKey[7], this._Tm[num5], this._Tr[num5]);
				(array2 = this._workingKey)[5] = array2[5] ^ Cast5Engine.F2(this._workingKey[6], this._Tm[num5 + 1], this._Tr[num5 + 1]);
				(array2 = this._workingKey)[4] = array2[4] ^ Cast5Engine.F3(this._workingKey[5], this._Tm[num5 + 2], this._Tr[num5 + 2]);
				(array2 = this._workingKey)[3] = array2[3] ^ Cast5Engine.F1(this._workingKey[4], this._Tm[num5 + 3], this._Tr[num5 + 3]);
				(array2 = this._workingKey)[2] = array2[2] ^ Cast5Engine.F2(this._workingKey[3], this._Tm[num5 + 4], this._Tr[num5 + 4]);
				(array2 = this._workingKey)[1] = array2[1] ^ Cast5Engine.F3(this._workingKey[2], this._Tm[num5 + 5], this._Tr[num5 + 5]);
				(array2 = this._workingKey)[0] = array2[0] ^ Cast5Engine.F1(this._workingKey[1], this._Tm[num5 + 6], this._Tr[num5 + 6]);
				(array2 = this._workingKey)[7] = array2[7] ^ Cast5Engine.F2(this._workingKey[0], this._Tm[num5 + 7], this._Tr[num5 + 7]);
				num5 = (l * 2 + 1) * 8;
				(array2 = this._workingKey)[6] = array2[6] ^ Cast5Engine.F1(this._workingKey[7], this._Tm[num5], this._Tr[num5]);
				(array2 = this._workingKey)[5] = array2[5] ^ Cast5Engine.F2(this._workingKey[6], this._Tm[num5 + 1], this._Tr[num5 + 1]);
				(array2 = this._workingKey)[4] = array2[4] ^ Cast5Engine.F3(this._workingKey[5], this._Tm[num5 + 2], this._Tr[num5 + 2]);
				(array2 = this._workingKey)[3] = array2[3] ^ Cast5Engine.F1(this._workingKey[4], this._Tm[num5 + 3], this._Tr[num5 + 3]);
				(array2 = this._workingKey)[2] = array2[2] ^ Cast5Engine.F2(this._workingKey[3], this._Tm[num5 + 4], this._Tr[num5 + 4]);
				(array2 = this._workingKey)[1] = array2[1] ^ Cast5Engine.F3(this._workingKey[2], this._Tm[num5 + 5], this._Tr[num5 + 5]);
				(array2 = this._workingKey)[0] = array2[0] ^ Cast5Engine.F1(this._workingKey[1], this._Tm[num5 + 6], this._Tr[num5 + 6]);
				(array2 = this._workingKey)[7] = array2[7] ^ Cast5Engine.F2(this._workingKey[0], this._Tm[num5 + 7], this._Tr[num5 + 7]);
				this._Kr[l * 4] = (int)(this._workingKey[0] & 31U);
				this._Kr[l * 4 + 1] = (int)(this._workingKey[2] & 31U);
				this._Kr[l * 4 + 2] = (int)(this._workingKey[4] & 31U);
				this._Kr[l * 4 + 3] = (int)(this._workingKey[6] & 31U);
				this._Km[l * 4] = this._workingKey[7];
				this._Km[l * 4 + 1] = this._workingKey[5];
				this._Km[l * 4 + 2] = this._workingKey[3];
				this._Km[l * 4 + 3] = this._workingKey[1];
			}
		}

		// Token: 0x06001431 RID: 5169 RVA: 0x000696DC File Offset: 0x000686DC
		internal override int EncryptBlock(byte[] src, int srcIndex, byte[] dst, int dstIndex)
		{
			uint num = Pack.BE_To_UInt32(src, srcIndex);
			uint num2 = Pack.BE_To_UInt32(src, srcIndex + 4);
			uint num3 = Pack.BE_To_UInt32(src, srcIndex + 8);
			uint num4 = Pack.BE_To_UInt32(src, srcIndex + 12);
			uint[] array = new uint[4];
			this.CAST_Encipher(num, num2, num3, num4, array);
			Pack.UInt32_To_BE(array[0], dst, dstIndex);
			Pack.UInt32_To_BE(array[1], dst, dstIndex + 4);
			Pack.UInt32_To_BE(array[2], dst, dstIndex + 8);
			Pack.UInt32_To_BE(array[3], dst, dstIndex + 12);
			return 16;
		}

		// Token: 0x06001432 RID: 5170 RVA: 0x00069760 File Offset: 0x00068760
		internal override int DecryptBlock(byte[] src, int srcIndex, byte[] dst, int dstIndex)
		{
			uint num = Pack.BE_To_UInt32(src, srcIndex);
			uint num2 = Pack.BE_To_UInt32(src, srcIndex + 4);
			uint num3 = Pack.BE_To_UInt32(src, srcIndex + 8);
			uint num4 = Pack.BE_To_UInt32(src, srcIndex + 12);
			uint[] array = new uint[4];
			this.CAST_Decipher(num, num2, num3, num4, array);
			Pack.UInt32_To_BE(array[0], dst, dstIndex);
			Pack.UInt32_To_BE(array[1], dst, dstIndex + 4);
			Pack.UInt32_To_BE(array[2], dst, dstIndex + 8);
			Pack.UInt32_To_BE(array[3], dst, dstIndex + 12);
			return 16;
		}

		// Token: 0x06001433 RID: 5171 RVA: 0x000697E4 File Offset: 0x000687E4
		private void CAST_Encipher(uint A, uint B, uint C, uint D, uint[] result)
		{
			for (int i = 0; i < 6; i++)
			{
				int num = i * 4;
				C ^= Cast5Engine.F1(D, this._Km[num], this._Kr[num]);
				B ^= Cast5Engine.F2(C, this._Km[num + 1], this._Kr[num + 1]);
				A ^= Cast5Engine.F3(B, this._Km[num + 2], this._Kr[num + 2]);
				D ^= Cast5Engine.F1(A, this._Km[num + 3], this._Kr[num + 3]);
			}
			for (int j = 6; j < 12; j++)
			{
				int num2 = j * 4;
				D ^= Cast5Engine.F1(A, this._Km[num2 + 3], this._Kr[num2 + 3]);
				A ^= Cast5Engine.F3(B, this._Km[num2 + 2], this._Kr[num2 + 2]);
				B ^= Cast5Engine.F2(C, this._Km[num2 + 1], this._Kr[num2 + 1]);
				C ^= Cast5Engine.F1(D, this._Km[num2], this._Kr[num2]);
			}
			result[0] = A;
			result[1] = B;
			result[2] = C;
			result[3] = D;
		}

		// Token: 0x06001434 RID: 5172 RVA: 0x0006991C File Offset: 0x0006891C
		private void CAST_Decipher(uint A, uint B, uint C, uint D, uint[] result)
		{
			for (int i = 0; i < 6; i++)
			{
				int num = (11 - i) * 4;
				C ^= Cast5Engine.F1(D, this._Km[num], this._Kr[num]);
				B ^= Cast5Engine.F2(C, this._Km[num + 1], this._Kr[num + 1]);
				A ^= Cast5Engine.F3(B, this._Km[num + 2], this._Kr[num + 2]);
				D ^= Cast5Engine.F1(A, this._Km[num + 3], this._Kr[num + 3]);
			}
			for (int j = 6; j < 12; j++)
			{
				int num2 = (11 - j) * 4;
				D ^= Cast5Engine.F1(A, this._Km[num2 + 3], this._Kr[num2 + 3]);
				A ^= Cast5Engine.F3(B, this._Km[num2 + 2], this._Kr[num2 + 2]);
				B ^= Cast5Engine.F2(C, this._Km[num2 + 1], this._Kr[num2 + 1]);
				C ^= Cast5Engine.F1(D, this._Km[num2], this._Kr[num2]);
			}
			result[0] = A;
			result[1] = B;
			result[2] = C;
			result[3] = D;
		}

		// Token: 0x04000C76 RID: 3190
		private const int ROUNDS = 12;

		// Token: 0x04000C77 RID: 3191
		private const int BLOCK_SIZE = 16;

		// Token: 0x04000C78 RID: 3192
		private int[] _Kr = new int[48];

		// Token: 0x04000C79 RID: 3193
		private uint[] _Km = new uint[48];

		// Token: 0x04000C7A RID: 3194
		private int[] _Tr = new int[192];

		// Token: 0x04000C7B RID: 3195
		private uint[] _Tm = new uint[192];

		// Token: 0x04000C7C RID: 3196
		private uint[] _workingKey = new uint[8];
	}
}
