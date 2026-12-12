using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Apache.Bzip2
{
	// Token: 0x02000678 RID: 1656
	public class CBZip2InputStream : Stream
	{
		// Token: 0x060034A6 RID: 13478 RVA: 0x0011E9A4 File Offset: 0x0011D9A4
		private static void Cadvise()
		{
		}

		// Token: 0x060034A7 RID: 13479 RVA: 0x0011E9B4 File Offset: 0x0011D9B4
		private static void CompressedStreamEOF()
		{
			CBZip2InputStream.Cadvise();
		}

		// Token: 0x060034A8 RID: 13480 RVA: 0x0011E9C8 File Offset: 0x0011D9C8
		private void MakeMaps()
		{
			this.nInUse = 0;
			for (int i = 0; i < 256; i++)
			{
				if (this.inUse[i])
				{
					this.seqToUnseq[this.nInUse] = (char)i;
					this.unseqToSeq[i] = (char)this.nInUse;
					this.nInUse++;
				}
			}
		}

		// Token: 0x060034A9 RID: 13481 RVA: 0x0011EA24 File Offset: 0x0011DA24
		public CBZip2InputStream(Stream zStream)
		{
			this.ll8 = null;
			this.tt = null;
			this.BsSetStream(zStream);
			this.Initialize();
			this.InitBlock();
			this.SetupBlock();
		}

		// Token: 0x060034AA RID: 13482 RVA: 0x0011EB2C File Offset: 0x0011DB2C
		internal static int[][] InitIntArray(int n1, int n2)
		{
			int[][] array = new int[n1][];
			for (int i = 0; i < n1; i++)
			{
				array[i] = new int[n2];
			}
			return array;
		}

		// Token: 0x060034AB RID: 13483 RVA: 0x0011EB58 File Offset: 0x0011DB58
		internal static char[][] InitCharArray(int n1, int n2)
		{
			char[][] array = new char[n1][];
			for (int i = 0; i < n1; i++)
			{
				array[i] = new char[n2];
			}
			return array;
		}

		// Token: 0x060034AC RID: 13484 RVA: 0x0011EB84 File Offset: 0x0011DB84
		public override int ReadByte()
		{
			if (this.streamEnd)
			{
				return -1;
			}
			int num = this.currentChar;
			switch (this.currentState)
			{
			case 3:
				this.SetupRandPartB();
				break;
			case 4:
				this.SetupRandPartC();
				break;
			case 6:
				this.SetupNoRandPartB();
				break;
			case 7:
				this.SetupNoRandPartC();
				break;
			}
			return num;
		}

		// Token: 0x060034AD RID: 13485 RVA: 0x0011EBF0 File Offset: 0x0011DBF0
		private void Initialize()
		{
			char c = this.BsGetUChar();
			char c2 = this.BsGetUChar();
			if (c != 'B' && c2 != 'Z')
			{
				throw new IOException("Not a BZIP2 marked stream");
			}
			c = this.BsGetUChar();
			c2 = this.BsGetUChar();
			if (c != 'h' || c2 < '1' || c2 > '9')
			{
				this.BsFinishedWithStream();
				this.streamEnd = true;
				return;
			}
			this.SetDecompressStructureSizes((int)(c2 - '0'));
			this.computedCombinedCRC = 0;
		}

		// Token: 0x060034AE RID: 13486 RVA: 0x0011EC5C File Offset: 0x0011DC5C
		private void InitBlock()
		{
			char c = this.BsGetUChar();
			char c2 = this.BsGetUChar();
			char c3 = this.BsGetUChar();
			char c4 = this.BsGetUChar();
			char c5 = this.BsGetUChar();
			char c6 = this.BsGetUChar();
			if (c == '\u0017' && c2 == 'r' && c3 == 'E' && c4 == '8' && c5 == 'P' && c6 == '\u0090')
			{
				this.Complete();
				return;
			}
			if (c != '1' || c2 != 'A' || c3 != 'Y' || c4 != '&' || c5 != 'S' || c6 != 'Y')
			{
				CBZip2InputStream.BadBlockHeader();
				this.streamEnd = true;
				return;
			}
			this.storedBlockCRC = this.BsGetInt32();
			if (this.BsR(1) == 1)
			{
				this.blockRandomised = true;
			}
			else
			{
				this.blockRandomised = false;
			}
			this.GetAndMoveToFrontDecode();
			this.mCrc.InitialiseCRC();
			this.currentState = 1;
		}

		// Token: 0x060034AF RID: 13487 RVA: 0x0011ED2C File Offset: 0x0011DD2C
		private void EndBlock()
		{
			this.computedBlockCRC = this.mCrc.GetFinalCRC();
			if (this.storedBlockCRC != this.computedBlockCRC)
			{
				CBZip2InputStream.CrcError();
			}
			this.computedCombinedCRC = (this.computedCombinedCRC << 1) | (int)((uint)this.computedCombinedCRC >> 31);
			this.computedCombinedCRC ^= this.computedBlockCRC;
		}

		// Token: 0x060034B0 RID: 13488 RVA: 0x0011ED88 File Offset: 0x0011DD88
		private void Complete()
		{
			this.storedCombinedCRC = this.BsGetInt32();
			if (this.storedCombinedCRC != this.computedCombinedCRC)
			{
				CBZip2InputStream.CrcError();
			}
			this.BsFinishedWithStream();
			this.streamEnd = true;
		}

		// Token: 0x060034B1 RID: 13489 RVA: 0x0011EDC4 File Offset: 0x0011DDC4
		private static void BlockOverrun()
		{
			CBZip2InputStream.Cadvise();
		}

		// Token: 0x060034B2 RID: 13490 RVA: 0x0011EDD8 File Offset: 0x0011DDD8
		private static void BadBlockHeader()
		{
			CBZip2InputStream.Cadvise();
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x0011EDEC File Offset: 0x0011DDEC
		private static void CrcError()
		{
			CBZip2InputStream.Cadvise();
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x0011EE00 File Offset: 0x0011DE00
		private void BsFinishedWithStream()
		{
			try
			{
				if (this.bsStream != null)
				{
					Platform.Dispose(this.bsStream);
					this.bsStream = null;
				}
			}
			catch
			{
			}
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x0011EE48 File Offset: 0x0011DE48
		private void BsSetStream(Stream f)
		{
			this.bsStream = f;
			this.bsLive = 0;
			this.bsBuff = 0;
		}

		// Token: 0x060034B6 RID: 13494 RVA: 0x0011EE6C File Offset: 0x0011DE6C
		private int BsR(int n)
		{
			while (this.bsLive < n)
			{
				char c = '\0';
				try
				{
					c = (char)this.bsStream.ReadByte();
				}
				catch (IOException)
				{
					CBZip2InputStream.CompressedStreamEOF();
				}
				if (c == '\uffff')
				{
					CBZip2InputStream.CompressedStreamEOF();
				}
				int num = (int)c;
				this.bsBuff = (this.bsBuff << 8) | (num & 255);
				this.bsLive += 8;
			}
			int num2 = (this.bsBuff >> this.bsLive - n) & ((1 << n) - 1);
			this.bsLive -= n;
			return num2;
		}

		// Token: 0x060034B7 RID: 13495 RVA: 0x0011EF18 File Offset: 0x0011DF18
		private char BsGetUChar()
		{
			return (char)this.BsR(8);
		}

		// Token: 0x060034B8 RID: 13496 RVA: 0x0011EF30 File Offset: 0x0011DF30
		private int BsGetint()
		{
			int num = 0;
			num = (num << 8) | this.BsR(8);
			num = (num << 8) | this.BsR(8);
			num = (num << 8) | this.BsR(8);
			return (num << 8) | this.BsR(8);
		}

		// Token: 0x060034B9 RID: 13497 RVA: 0x0011EF70 File Offset: 0x0011DF70
		private int BsGetIntVS(int numBits)
		{
			return this.BsR(numBits);
		}

		// Token: 0x060034BA RID: 13498 RVA: 0x0011EF84 File Offset: 0x0011DF84
		private int BsGetInt32()
		{
			return this.BsGetint();
		}

		// Token: 0x060034BB RID: 13499 RVA: 0x0011EF98 File Offset: 0x0011DF98
		private void HbCreateDecodeTables(int[] limit, int[] basev, int[] perm, char[] length, int minLen, int maxLen, int alphaSize)
		{
			int num = 0;
			for (int i = minLen; i <= maxLen; i++)
			{
				for (int j = 0; j < alphaSize; j++)
				{
					if ((int)length[j] == i)
					{
						perm[num] = j;
						num++;
					}
				}
			}
			for (int i = 0; i < 23; i++)
			{
				basev[i] = 0;
			}
			for (int i = 0; i < alphaSize; i++)
			{
				IntPtr intPtr;
				basev[(int)(intPtr = (IntPtr)(length[i] + '\u0001'))] = basev[(int)intPtr] + 1;
			}
			for (int i = 1; i < 23; i++)
			{
				IntPtr intPtr;
				basev[(int)(intPtr = (IntPtr)i)] = basev[(int)intPtr] + basev[i - 1];
			}
			for (int i = 0; i < 23; i++)
			{
				limit[i] = 0;
			}
			int num2 = 0;
			for (int i = minLen; i <= maxLen; i++)
			{
				num2 += basev[i + 1] - basev[i];
				limit[i] = num2 - 1;
				num2 <<= 1;
			}
			for (int i = minLen + 1; i <= maxLen; i++)
			{
				basev[i] = (limit[i - 1] + 1 << 1) - basev[i];
			}
		}

		// Token: 0x060034BC RID: 13500 RVA: 0x0011F07C File Offset: 0x0011E07C
		private void RecvDecodingTables()
		{
			char[][] array = CBZip2InputStream.InitCharArray(6, 258);
			bool[] array2 = new bool[16];
			for (int i = 0; i < 16; i++)
			{
				if (this.BsR(1) == 1)
				{
					array2[i] = true;
				}
				else
				{
					array2[i] = false;
				}
			}
			for (int i = 0; i < 256; i++)
			{
				this.inUse[i] = false;
			}
			for (int i = 0; i < 16; i++)
			{
				if (array2[i])
				{
					for (int j = 0; j < 16; j++)
					{
						if (this.BsR(1) == 1)
						{
							this.inUse[i * 16 + j] = true;
						}
					}
				}
			}
			this.MakeMaps();
			int num = this.nInUse + 2;
			int num2 = this.BsR(3);
			int num3 = this.BsR(15);
			for (int i = 0; i < num3; i++)
			{
				int j = 0;
				while (this.BsR(1) == 1)
				{
					j++;
				}
				this.selectorMtf[i] = (char)j;
			}
			char[] array3 = new char[6];
			char c = '\0';
			while ((int)c < num2)
			{
				array3[(int)c] = c;
				c += '\u0001';
			}
			for (int i = 0; i < num3; i++)
			{
				c = this.selectorMtf[i];
				char c2 = array3[(int)c];
				while (c > '\0')
				{
					array3[(int)c] = array3[(int)(c - '\u0001')];
					c -= '\u0001';
				}
				array3[0] = c2;
				this.selector[i] = c2;
			}
			for (int k = 0; k < num2; k++)
			{
				int num4 = this.BsR(5);
				for (int i = 0; i < num; i++)
				{
					while (this.BsR(1) == 1)
					{
						if (this.BsR(1) == 0)
						{
							num4++;
						}
						else
						{
							num4--;
						}
					}
					array[k][i] = (char)num4;
				}
			}
			for (int k = 0; k < num2; k++)
			{
				int num5 = 32;
				int num6 = 0;
				for (int i = 0; i < num; i++)
				{
					if ((int)array[k][i] > num6)
					{
						num6 = (int)array[k][i];
					}
					if ((int)array[k][i] < num5)
					{
						num5 = (int)array[k][i];
					}
				}
				this.HbCreateDecodeTables(this.limit[k], this.basev[k], this.perm[k], array[k], num5, num6, num);
				this.minLens[k] = num5;
			}
		}

		// Token: 0x060034BD RID: 13501 RVA: 0x0011F288 File Offset: 0x0011E288
		private void GetAndMoveToFrontDecode()
		{
			char[] array = new char[256];
			int num = 100000 * this.blockSize100k;
			this.origPtr = this.BsGetIntVS(24);
			this.RecvDecodingTables();
			int num2 = this.nInUse + 1;
			int num3 = -1;
			int num4 = 0;
			for (int i = 0; i <= 255; i++)
			{
				this.unzftab[i] = 0;
			}
			for (int i = 0; i <= 255; i++)
			{
				array[i] = (char)i;
			}
			this.last = -1;
			if (num4 == 0)
			{
				num3++;
				num4 = 50;
			}
			num4--;
			int num5 = (int)this.selector[num3];
			int num6 = this.minLens[num5];
			int j;
			int num8;
			for (j = this.BsR(num6); j > this.limit[num5][num6]; j = (j << 1) | num8)
			{
				num6++;
				while (this.bsLive < 1)
				{
					char c = '\0';
					try
					{
						c = (char)this.bsStream.ReadByte();
					}
					catch (IOException)
					{
						CBZip2InputStream.CompressedStreamEOF();
					}
					if (c == '\uffff')
					{
						CBZip2InputStream.CompressedStreamEOF();
					}
					int num7 = (int)c;
					this.bsBuff = (this.bsBuff << 8) | (num7 & 255);
					this.bsLive += 8;
				}
				num8 = (this.bsBuff >> this.bsLive - 1) & 1;
				this.bsLive--;
			}
			int num9 = this.perm[num5][j - this.basev[num5][num6]];
			while (num9 != num2)
			{
				if (num9 == 0 || num9 == 1)
				{
					int k = -1;
					int num10 = 1;
					do
					{
						if (num9 == 0)
						{
							k += num10;
						}
						else if (num9 == 1)
						{
							k += 2 * num10;
						}
						num10 *= 2;
						if (num4 == 0)
						{
							num3++;
							num4 = 50;
						}
						num4--;
						int num11 = (int)this.selector[num3];
						int num12 = this.minLens[num11];
						int l;
						int num14;
						for (l = this.BsR(num12); l > this.limit[num11][num12]; l = (l << 1) | num14)
						{
							num12++;
							while (this.bsLive < 1)
							{
								char c2 = '\0';
								try
								{
									c2 = (char)this.bsStream.ReadByte();
								}
								catch (IOException)
								{
									CBZip2InputStream.CompressedStreamEOF();
								}
								if (c2 == '\uffff')
								{
									CBZip2InputStream.CompressedStreamEOF();
								}
								int num13 = (int)c2;
								this.bsBuff = (this.bsBuff << 8) | (num13 & 255);
								this.bsLive += 8;
							}
							num14 = (this.bsBuff >> this.bsLive - 1) & 1;
							this.bsLive--;
						}
						num9 = this.perm[num11][l - this.basev[num11][num12]];
					}
					while (num9 == 0 || num9 == 1);
					k++;
					char c3 = this.seqToUnseq[(int)array[0]];
					int[] array2;
					IntPtr intPtr;
					(array2 = this.unzftab)[(int)(intPtr = (IntPtr)c3)] = array2[(int)intPtr] + k;
					while (k > 0)
					{
						this.last++;
						this.ll8[this.last] = c3;
						k--;
					}
					if (this.last >= num)
					{
						CBZip2InputStream.BlockOverrun();
					}
				}
				else
				{
					this.last++;
					if (this.last >= num)
					{
						CBZip2InputStream.BlockOverrun();
					}
					char c4 = array[num9 - 1];
					int[] array2;
					IntPtr intPtr;
					(array2 = this.unzftab)[(int)(intPtr = (IntPtr)this.seqToUnseq[(int)c4])] = array2[(int)intPtr] + 1;
					this.ll8[this.last] = this.seqToUnseq[(int)c4];
					int m;
					for (m = num9 - 1; m > 3; m -= 4)
					{
						array[m] = array[m - 1];
						array[m - 1] = array[m - 2];
						array[m - 2] = array[m - 3];
						array[m - 3] = array[m - 4];
					}
					while (m > 0)
					{
						array[m] = array[m - 1];
						m--;
					}
					array[0] = c4;
					if (num4 == 0)
					{
						num3++;
						num4 = 50;
					}
					num4--;
					int num15 = (int)this.selector[num3];
					int num16 = this.minLens[num15];
					int n;
					int num18;
					for (n = this.BsR(num16); n > this.limit[num15][num16]; n = (n << 1) | num18)
					{
						num16++;
						while (this.bsLive < 1)
						{
							char c5 = '\0';
							try
							{
								c5 = (char)this.bsStream.ReadByte();
							}
							catch (IOException)
							{
								CBZip2InputStream.CompressedStreamEOF();
							}
							int num17 = (int)c5;
							this.bsBuff = (this.bsBuff << 8) | (num17 & 255);
							this.bsLive += 8;
						}
						num18 = (this.bsBuff >> this.bsLive - 1) & 1;
						this.bsLive--;
					}
					num9 = this.perm[num15][n - this.basev[num15][num16]];
				}
			}
		}

		// Token: 0x060034BE RID: 13502 RVA: 0x0011F77C File Offset: 0x0011E77C
		private void SetupBlock()
		{
			int[] array = new int[257];
			array[0] = 0;
			this.i = 1;
			while (this.i <= 256)
			{
				array[this.i] = this.unzftab[this.i - 1];
				this.i++;
			}
			this.i = 1;
			while (this.i <= 256)
			{
				int[] array2;
				IntPtr intPtr;
				(array2 = array)[(int)(intPtr = (IntPtr)this.i)] = array2[(int)intPtr] + array[this.i - 1];
				this.i++;
			}
			this.i = 0;
			while (this.i <= this.last)
			{
				char c = this.ll8[this.i];
				this.tt[array[(int)c]] = this.i;
				int[] array2;
				IntPtr intPtr;
				(array2 = array)[(int)(intPtr = (IntPtr)c)] = array2[(int)intPtr] + 1;
				this.i++;
			}
			this.tPos = this.tt[this.origPtr];
			this.count = 0;
			this.i2 = 0;
			this.ch2 = 256;
			if (this.blockRandomised)
			{
				this.rNToGo = 0;
				this.rTPos = 0;
				this.SetupRandPartA();
				return;
			}
			this.SetupNoRandPartA();
		}

		// Token: 0x060034BF RID: 13503 RVA: 0x0011F8B4 File Offset: 0x0011E8B4
		private void SetupRandPartA()
		{
			if (this.i2 <= this.last)
			{
				this.chPrev = this.ch2;
				this.ch2 = (int)this.ll8[this.tPos];
				this.tPos = this.tt[this.tPos];
				if (this.rNToGo == 0)
				{
					this.rNToGo = BZip2Constants.rNums[this.rTPos];
					this.rTPos++;
					if (this.rTPos == 512)
					{
						this.rTPos = 0;
					}
				}
				this.rNToGo--;
				this.ch2 ^= ((this.rNToGo == 1) ? 1 : 0);
				this.i2++;
				this.currentChar = this.ch2;
				this.currentState = 3;
				this.mCrc.UpdateCRC(this.ch2);
				return;
			}
			this.EndBlock();
			this.InitBlock();
			this.SetupBlock();
		}

		// Token: 0x060034C0 RID: 13504 RVA: 0x0011F9B0 File Offset: 0x0011E9B0
		private void SetupNoRandPartA()
		{
			if (this.i2 <= this.last)
			{
				this.chPrev = this.ch2;
				this.ch2 = (int)this.ll8[this.tPos];
				this.tPos = this.tt[this.tPos];
				this.i2++;
				this.currentChar = this.ch2;
				this.currentState = 6;
				this.mCrc.UpdateCRC(this.ch2);
				return;
			}
			this.EndBlock();
			this.InitBlock();
			this.SetupBlock();
		}

		// Token: 0x060034C1 RID: 13505 RVA: 0x0011FA44 File Offset: 0x0011EA44
		private void SetupRandPartB()
		{
			if (this.ch2 != this.chPrev)
			{
				this.currentState = 2;
				this.count = 1;
				this.SetupRandPartA();
				return;
			}
			this.count++;
			if (this.count >= 4)
			{
				this.z = this.ll8[this.tPos];
				this.tPos = this.tt[this.tPos];
				if (this.rNToGo == 0)
				{
					this.rNToGo = BZip2Constants.rNums[this.rTPos];
					this.rTPos++;
					if (this.rTPos == 512)
					{
						this.rTPos = 0;
					}
				}
				this.rNToGo--;
				this.z ^= ((this.rNToGo == 1) ? '\u0001' : '\0');
				this.j2 = 0;
				this.currentState = 4;
				this.SetupRandPartC();
				return;
			}
			this.currentState = 2;
			this.SetupRandPartA();
		}

		// Token: 0x060034C2 RID: 13506 RVA: 0x0011FB3C File Offset: 0x0011EB3C
		private void SetupRandPartC()
		{
			if (this.j2 < (int)this.z)
			{
				this.currentChar = this.ch2;
				this.mCrc.UpdateCRC(this.ch2);
				this.j2++;
				return;
			}
			this.currentState = 2;
			this.i2++;
			this.count = 0;
			this.SetupRandPartA();
		}

		// Token: 0x060034C3 RID: 13507 RVA: 0x0011FBA8 File Offset: 0x0011EBA8
		private void SetupNoRandPartB()
		{
			if (this.ch2 != this.chPrev)
			{
				this.currentState = 5;
				this.count = 1;
				this.SetupNoRandPartA();
				return;
			}
			this.count++;
			if (this.count >= 4)
			{
				this.z = this.ll8[this.tPos];
				this.tPos = this.tt[this.tPos];
				this.currentState = 7;
				this.j2 = 0;
				this.SetupNoRandPartC();
				return;
			}
			this.currentState = 5;
			this.SetupNoRandPartA();
		}

		// Token: 0x060034C4 RID: 13508 RVA: 0x0011FC38 File Offset: 0x0011EC38
		private void SetupNoRandPartC()
		{
			if (this.j2 < (int)this.z)
			{
				this.currentChar = this.ch2;
				this.mCrc.UpdateCRC(this.ch2);
				this.j2++;
				return;
			}
			this.currentState = 5;
			this.i2++;
			this.count = 0;
			this.SetupNoRandPartA();
		}

		// Token: 0x060034C5 RID: 13509 RVA: 0x0011FCA4 File Offset: 0x0011ECA4
		private void SetDecompressStructureSizes(int newSize100k)
		{
			if (0 <= newSize100k && newSize100k <= 9 && 0 <= this.blockSize100k)
			{
				int num = this.blockSize100k;
			}
			this.blockSize100k = newSize100k;
			if (newSize100k == 0)
			{
				return;
			}
			int num2 = 100000 * newSize100k;
			this.ll8 = new char[num2];
			this.tt = new int[num2];
		}

		// Token: 0x060034C6 RID: 13510 RVA: 0x0011FCF8 File Offset: 0x0011ECF8
		public override void Flush()
		{
		}

		// Token: 0x060034C7 RID: 13511 RVA: 0x0011FD08 File Offset: 0x0011ED08
		public override int Read(byte[] buffer, int offset, int count)
		{
			int i;
			for (i = 0; i < count; i++)
			{
				int num = this.ReadByte();
				if (num == -1)
				{
					break;
				}
				buffer[i + offset] = (byte)num;
			}
			return i;
		}

		// Token: 0x060034C8 RID: 13512 RVA: 0x0011FD38 File Offset: 0x0011ED38
		public override long Seek(long offset, SeekOrigin origin)
		{
			return 0L;
		}

		// Token: 0x060034C9 RID: 13513 RVA: 0x0011FD48 File Offset: 0x0011ED48
		public override void SetLength(long value)
		{
		}

		// Token: 0x060034CA RID: 13514 RVA: 0x0011FD58 File Offset: 0x0011ED58
		public override void Write(byte[] buffer, int offset, int count)
		{
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x060034CB RID: 13515 RVA: 0x0011FD68 File Offset: 0x0011ED68
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x060034CC RID: 13516 RVA: 0x0011FD78 File Offset: 0x0011ED78
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060034CD RID: 13517 RVA: 0x0011FD88 File Offset: 0x0011ED88
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060034CE RID: 13518 RVA: 0x0011FD98 File Offset: 0x0011ED98
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x060034CF RID: 13519 RVA: 0x0011FDA8 File Offset: 0x0011EDA8
		// (set) Token: 0x060034D0 RID: 13520 RVA: 0x0011FDB8 File Offset: 0x0011EDB8
		public override long Position
		{
			get
			{
				return 0L;
			}
			set
			{
			}
		}

		// Token: 0x04001A3A RID: 6714
		private const int START_BLOCK_STATE = 1;

		// Token: 0x04001A3B RID: 6715
		private const int RAND_PART_A_STATE = 2;

		// Token: 0x04001A3C RID: 6716
		private const int RAND_PART_B_STATE = 3;

		// Token: 0x04001A3D RID: 6717
		private const int RAND_PART_C_STATE = 4;

		// Token: 0x04001A3E RID: 6718
		private const int NO_RAND_PART_A_STATE = 5;

		// Token: 0x04001A3F RID: 6719
		private const int NO_RAND_PART_B_STATE = 6;

		// Token: 0x04001A40 RID: 6720
		private const int NO_RAND_PART_C_STATE = 7;

		// Token: 0x04001A41 RID: 6721
		private int last;

		// Token: 0x04001A42 RID: 6722
		private int origPtr;

		// Token: 0x04001A43 RID: 6723
		private int blockSize100k;

		// Token: 0x04001A44 RID: 6724
		private bool blockRandomised;

		// Token: 0x04001A45 RID: 6725
		private int bsBuff;

		// Token: 0x04001A46 RID: 6726
		private int bsLive;

		// Token: 0x04001A47 RID: 6727
		private CRC mCrc = new CRC();

		// Token: 0x04001A48 RID: 6728
		private bool[] inUse = new bool[256];

		// Token: 0x04001A49 RID: 6729
		private int nInUse;

		// Token: 0x04001A4A RID: 6730
		private char[] seqToUnseq = new char[256];

		// Token: 0x04001A4B RID: 6731
		private char[] unseqToSeq = new char[256];

		// Token: 0x04001A4C RID: 6732
		private char[] selector = new char[18002];

		// Token: 0x04001A4D RID: 6733
		private char[] selectorMtf = new char[18002];

		// Token: 0x04001A4E RID: 6734
		private int[] tt;

		// Token: 0x04001A4F RID: 6735
		private char[] ll8;

		// Token: 0x04001A50 RID: 6736
		private int[] unzftab = new int[256];

		// Token: 0x04001A51 RID: 6737
		private int[][] limit = CBZip2InputStream.InitIntArray(6, 258);

		// Token: 0x04001A52 RID: 6738
		private int[][] basev = CBZip2InputStream.InitIntArray(6, 258);

		// Token: 0x04001A53 RID: 6739
		private int[][] perm = CBZip2InputStream.InitIntArray(6, 258);

		// Token: 0x04001A54 RID: 6740
		private int[] minLens = new int[6];

		// Token: 0x04001A55 RID: 6741
		private Stream bsStream;

		// Token: 0x04001A56 RID: 6742
		private bool streamEnd = false;

		// Token: 0x04001A57 RID: 6743
		private int currentChar = -1;

		// Token: 0x04001A58 RID: 6744
		private int currentState = 1;

		// Token: 0x04001A59 RID: 6745
		private int storedBlockCRC;

		// Token: 0x04001A5A RID: 6746
		private int storedCombinedCRC;

		// Token: 0x04001A5B RID: 6747
		private int computedBlockCRC;

		// Token: 0x04001A5C RID: 6748
		private int computedCombinedCRC;

		// Token: 0x04001A5D RID: 6749
		private int i2;

		// Token: 0x04001A5E RID: 6750
		private int count;

		// Token: 0x04001A5F RID: 6751
		private int chPrev;

		// Token: 0x04001A60 RID: 6752
		private int ch2;

		// Token: 0x04001A61 RID: 6753
		private int i;

		// Token: 0x04001A62 RID: 6754
		private int tPos;

		// Token: 0x04001A63 RID: 6755
		private int rNToGo = 0;

		// Token: 0x04001A64 RID: 6756
		private int rTPos = 0;

		// Token: 0x04001A65 RID: 6757
		private int j2;

		// Token: 0x04001A66 RID: 6758
		private char z;
	}
}
