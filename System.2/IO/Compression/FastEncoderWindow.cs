using System;
using System.Diagnostics;

namespace System.IO.Compression
{
	// Token: 0x02000429 RID: 1065
	internal class FastEncoderWindow
	{
		// Token: 0x060027EB RID: 10219 RVA: 0x000B76FA File Offset: 0x000B58FA
		public FastEncoderWindow()
		{
			this.ResetWindow();
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060027EC RID: 10220 RVA: 0x000B7708 File Offset: 0x000B5908
		public int BytesAvailable
		{
			get
			{
				return this.bufEnd - this.bufPos;
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060027ED RID: 10221 RVA: 0x000B7718 File Offset: 0x000B5918
		public DeflateInput UnprocessedInput
		{
			get
			{
				return new DeflateInput
				{
					Buffer = this.window,
					StartIndex = this.bufPos,
					Count = this.bufEnd - this.bufPos
				};
			}
		}

		// Token: 0x060027EE RID: 10222 RVA: 0x000B7757 File Offset: 0x000B5957
		public void FlushWindow()
		{
			this.ResetWindow();
		}

		// Token: 0x060027EF RID: 10223 RVA: 0x000B7760 File Offset: 0x000B5960
		private void ResetWindow()
		{
			this.window = new byte[16646];
			this.prev = new ushort[8450];
			this.lookup = new ushort[2048];
			this.bufPos = 8192;
			this.bufEnd = this.bufPos;
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060027F0 RID: 10224 RVA: 0x000B77B4 File Offset: 0x000B59B4
		public int FreeWindowSpace
		{
			get
			{
				return 16384 - this.bufEnd;
			}
		}

		// Token: 0x060027F1 RID: 10225 RVA: 0x000B77C2 File Offset: 0x000B59C2
		public void CopyBytes(byte[] inputBuffer, int startIndex, int count)
		{
			Array.Copy(inputBuffer, startIndex, this.window, this.bufEnd, count);
			this.bufEnd += count;
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x000B77E8 File Offset: 0x000B59E8
		public void MoveWindows()
		{
			Array.Copy(this.window, this.bufPos - 8192, this.window, 0, 8192);
			for (int i = 0; i < 2048; i++)
			{
				int num = (int)(this.lookup[i] - 8192);
				if (num <= 0)
				{
					this.lookup[i] = 0;
				}
				else
				{
					this.lookup[i] = (ushort)num;
				}
			}
			for (int i = 0; i < 8192; i++)
			{
				long num2 = (long)((ulong)this.prev[i] - 8192UL);
				if (num2 <= 0L)
				{
					this.prev[i] = 0;
				}
				else
				{
					this.prev[i] = (ushort)num2;
				}
			}
			this.bufPos = 8192;
			this.bufEnd = this.bufPos;
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x000B78A2 File Offset: 0x000B5AA2
		private uint HashValue(uint hash, byte b)
		{
			return (hash << 4) ^ (uint)b;
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x000B78AC File Offset: 0x000B5AAC
		private uint InsertString(ref uint hash)
		{
			hash = this.HashValue(hash, this.window[this.bufPos + 2]);
			uint num = (uint)this.lookup[(int)(hash & 2047U)];
			this.lookup[(int)(hash & 2047U)] = (ushort)this.bufPos;
			this.prev[this.bufPos & 8191] = (ushort)num;
			return num;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x000B7910 File Offset: 0x000B5B10
		private void InsertStrings(ref uint hash, int matchLen)
		{
			if (this.bufEnd - this.bufPos <= matchLen)
			{
				this.bufPos += matchLen - 1;
				return;
			}
			while (--matchLen > 0)
			{
				this.InsertString(ref hash);
				this.bufPos++;
			}
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x000B7960 File Offset: 0x000B5B60
		internal bool GetNextSymbolOrMatch(Match match)
		{
			uint num = this.HashValue(0U, this.window[this.bufPos]);
			num = this.HashValue(num, this.window[this.bufPos + 1]);
			int num2 = 0;
			int num3;
			if (this.bufEnd - this.bufPos <= 3)
			{
				num3 = 0;
			}
			else
			{
				int num4 = (int)this.InsertString(ref num);
				if (num4 != 0)
				{
					num3 = this.FindMatch(num4, out num2, 32, 32);
					if (this.bufPos + num3 > this.bufEnd)
					{
						num3 = this.bufEnd - this.bufPos;
					}
				}
				else
				{
					num3 = 0;
				}
			}
			if (num3 < 3)
			{
				match.State = MatchState.HasSymbol;
				match.Symbol = this.window[this.bufPos];
				this.bufPos++;
			}
			else
			{
				this.bufPos++;
				if (num3 <= 6)
				{
					int num5 = 0;
					int num6 = (int)this.InsertString(ref num);
					int num7;
					if (num6 != 0)
					{
						num7 = this.FindMatch(num6, out num5, (num3 < 4) ? 32 : 8, 32);
						if (this.bufPos + num7 > this.bufEnd)
						{
							num7 = this.bufEnd - this.bufPos;
						}
					}
					else
					{
						num7 = 0;
					}
					if (num7 > num3)
					{
						match.State = MatchState.HasSymbolAndMatch;
						match.Symbol = this.window[this.bufPos - 1];
						match.Position = num5;
						match.Length = num7;
						this.bufPos++;
						num3 = num7;
						this.InsertStrings(ref num, num3);
					}
					else
					{
						match.State = MatchState.HasMatch;
						match.Position = num2;
						match.Length = num3;
						num3--;
						this.bufPos++;
						this.InsertStrings(ref num, num3);
					}
				}
				else
				{
					match.State = MatchState.HasMatch;
					match.Position = num2;
					match.Length = num3;
					this.InsertStrings(ref num, num3);
				}
			}
			if (this.bufPos == 16384)
			{
				this.MoveWindows();
			}
			return true;
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x000B7B30 File Offset: 0x000B5D30
		private int FindMatch(int search, out int matchPos, int searchDepth, int niceLength)
		{
			int num = 0;
			int num2 = 0;
			int num3 = this.bufPos - 8192;
			byte b = this.window[this.bufPos];
			while (search > num3)
			{
				if (this.window[search + num] == b)
				{
					int num4 = 0;
					while (num4 < 258 && this.window[this.bufPos + num4] == this.window[search + num4])
					{
						num4++;
					}
					if (num4 > num)
					{
						num = num4;
						num2 = search;
						if (num4 > 32)
						{
							break;
						}
						b = this.window[this.bufPos + num4];
					}
				}
				if (--searchDepth == 0)
				{
					break;
				}
				search = (int)this.prev[search & 8191];
			}
			matchPos = this.bufPos - num2 - 1;
			if (num == 3 && matchPos >= 16384)
			{
				return 0;
			}
			return num;
		}

		// Token: 0x060027F8 RID: 10232 RVA: 0x000B7BF8 File Offset: 0x000B5DF8
		[Conditional("DEBUG")]
		private void VerifyHashes()
		{
			for (int i = 0; i < 2048; i++)
			{
				ushort num = this.lookup[i];
				while (num != 0 && this.bufPos - (int)num < 8192)
				{
					ushort num2 = this.prev[(int)(num & 8191)];
					if (this.bufPos - (int)num2 >= 8192)
					{
						break;
					}
					num = num2;
				}
			}
		}

		// Token: 0x060027F9 RID: 10233 RVA: 0x000B7C52 File Offset: 0x000B5E52
		private uint RecalculateHash(int position)
		{
			return (uint)((((int)this.window[position] << 8) ^ ((int)this.window[position + 1] << 4) ^ (int)this.window[position + 2]) & 2047);
		}

		// Token: 0x040021A8 RID: 8616
		private byte[] window;

		// Token: 0x040021A9 RID: 8617
		private int bufPos;

		// Token: 0x040021AA RID: 8618
		private int bufEnd;

		// Token: 0x040021AB RID: 8619
		private const int FastEncoderHashShift = 4;

		// Token: 0x040021AC RID: 8620
		private const int FastEncoderHashtableSize = 2048;

		// Token: 0x040021AD RID: 8621
		private const int FastEncoderHashMask = 2047;

		// Token: 0x040021AE RID: 8622
		private const int FastEncoderWindowSize = 8192;

		// Token: 0x040021AF RID: 8623
		private const int FastEncoderWindowMask = 8191;

		// Token: 0x040021B0 RID: 8624
		private const int FastEncoderMatch3DistThreshold = 16384;

		// Token: 0x040021B1 RID: 8625
		internal const int MaxMatch = 258;

		// Token: 0x040021B2 RID: 8626
		internal const int MinMatch = 3;

		// Token: 0x040021B3 RID: 8627
		private const int SearchDepth = 32;

		// Token: 0x040021B4 RID: 8628
		private const int GoodLength = 4;

		// Token: 0x040021B5 RID: 8629
		private const int NiceLength = 32;

		// Token: 0x040021B6 RID: 8630
		private const int LazyMatchThreshold = 6;

		// Token: 0x040021B7 RID: 8631
		private ushort[] prev;

		// Token: 0x040021B8 RID: 8632
		private ushort[] lookup;
	}
}
