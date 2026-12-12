using System;

namespace System.IO.Compression
{
	// Token: 0x0200042C RID: 1068
	internal class GZipDecoder : IFileFormatReader
	{
		// Token: 0x06002801 RID: 10241 RVA: 0x000B7C7C File Offset: 0x000B5E7C
		public GZipDecoder()
		{
			this.Reset();
		}

		// Token: 0x06002802 RID: 10242 RVA: 0x000B7C8A File Offset: 0x000B5E8A
		public void Reset()
		{
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingID1;
			this.gzipFooterSubstate = GZipDecoder.GzipHeaderState.ReadingCRC;
			this.expectedCrc32 = 0U;
			this.expectedOutputStreamSizeModulo = 0U;
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x000B7CAC File Offset: 0x000B5EAC
		public bool ReadHeader(InputBuffer input)
		{
			int num;
			switch (this.gzipHeaderSubstate)
			{
			case GZipDecoder.GzipHeaderState.ReadingID1:
				num = input.GetBits(8);
				if (num < 0)
				{
					return false;
				}
				if (num != 31)
				{
					throw new InvalidDataException(SR.GetString("CorruptedGZipHeader"));
				}
				this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingID2;
				break;
			case GZipDecoder.GzipHeaderState.ReadingID2:
				break;
			case GZipDecoder.GzipHeaderState.ReadingCM:
				goto IL_00A5;
			case GZipDecoder.GzipHeaderState.ReadingFLG:
				goto IL_00CE;
			case GZipDecoder.GzipHeaderState.ReadingMMTime:
				goto IL_00F1;
			case GZipDecoder.GzipHeaderState.ReadingXFL:
				goto IL_0128;
			case GZipDecoder.GzipHeaderState.ReadingOS:
				goto IL_013D;
			case GZipDecoder.GzipHeaderState.ReadingXLen1:
				goto IL_0152;
			case GZipDecoder.GzipHeaderState.ReadingXLen2:
				goto IL_017B;
			case GZipDecoder.GzipHeaderState.ReadingXLenData:
				goto IL_01A8;
			case GZipDecoder.GzipHeaderState.ReadingFileName:
				goto IL_01E5;
			case GZipDecoder.GzipHeaderState.ReadingComment:
				goto IL_0212;
			case GZipDecoder.GzipHeaderState.ReadingCRC16Part1:
				goto IL_0240;
			case GZipDecoder.GzipHeaderState.ReadingCRC16Part2:
				goto IL_026A;
			case GZipDecoder.GzipHeaderState.Done:
				return true;
			default:
				throw new InvalidDataException(SR.GetString("UnknownState"));
			}
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			if (num != 139)
			{
				throw new InvalidDataException(SR.GetString("CorruptedGZipHeader"));
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingCM;
			IL_00A5:
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			if (num != 8)
			{
				throw new InvalidDataException(SR.GetString("UnknownCompressionMode"));
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingFLG;
			IL_00CE:
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			this.gzip_header_flag = num;
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingMMTime;
			this.loopCounter = 0;
			IL_00F1:
			while (this.loopCounter < 4)
			{
				num = input.GetBits(8);
				if (num < 0)
				{
					return false;
				}
				this.loopCounter++;
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingXFL;
			this.loopCounter = 0;
			IL_0128:
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingOS;
			IL_013D:
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingXLen1;
			IL_0152:
			if ((this.gzip_header_flag & 4) == 0)
			{
				goto IL_01E5;
			}
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			this.gzip_header_xlen = num;
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingXLen2;
			IL_017B:
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			this.gzip_header_xlen |= num << 8;
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingXLenData;
			this.loopCounter = 0;
			IL_01A8:
			while (this.loopCounter < this.gzip_header_xlen)
			{
				num = input.GetBits(8);
				if (num < 0)
				{
					return false;
				}
				this.loopCounter++;
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingFileName;
			this.loopCounter = 0;
			IL_01E5:
			if ((this.gzip_header_flag & 8) == 0)
			{
				this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingComment;
			}
			else
			{
				for (;;)
				{
					num = input.GetBits(8);
					if (num < 0)
					{
						break;
					}
					if (num == 0)
					{
						goto Block_20;
					}
				}
				return false;
				Block_20:
				this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingComment;
			}
			IL_0212:
			if ((this.gzip_header_flag & 16) == 0)
			{
				this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingCRC16Part1;
			}
			else
			{
				for (;;)
				{
					num = input.GetBits(8);
					if (num < 0)
					{
						break;
					}
					if (num == 0)
					{
						goto Block_23;
					}
				}
				return false;
				Block_23:
				this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingCRC16Part1;
			}
			IL_0240:
			if ((this.gzip_header_flag & 2) == 0)
			{
				this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.Done;
				return true;
			}
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.ReadingCRC16Part2;
			IL_026A:
			num = input.GetBits(8);
			if (num < 0)
			{
				return false;
			}
			this.gzipHeaderSubstate = GZipDecoder.GzipHeaderState.Done;
			return true;
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x000B7F4C File Offset: 0x000B614C
		public bool ReadFooter(InputBuffer input)
		{
			input.SkipToByteBoundary();
			if (this.gzipFooterSubstate == GZipDecoder.GzipHeaderState.ReadingCRC)
			{
				while (this.loopCounter < 4)
				{
					int bits = input.GetBits(8);
					if (bits < 0)
					{
						return false;
					}
					this.expectedCrc32 |= (uint)((uint)bits << 8 * this.loopCounter);
					this.loopCounter++;
				}
				this.gzipFooterSubstate = GZipDecoder.GzipHeaderState.ReadingFileSize;
				this.loopCounter = 0;
			}
			if (this.gzipFooterSubstate == GZipDecoder.GzipHeaderState.ReadingFileSize)
			{
				if (this.loopCounter == 0)
				{
					this.expectedOutputStreamSizeModulo = 0U;
				}
				while (this.loopCounter < 4)
				{
					int bits2 = input.GetBits(8);
					if (bits2 < 0)
					{
						return false;
					}
					this.expectedOutputStreamSizeModulo |= (uint)((uint)bits2 << 8 * this.loopCounter);
					this.loopCounter++;
				}
			}
			return true;
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x000B8014 File Offset: 0x000B6214
		public void UpdateWithBytesRead(byte[] buffer, int offset, int copied)
		{
			this.actualCrc32 = Crc32Helper.UpdateCrc32(this.actualCrc32, buffer, offset, copied);
			long num = this.actualStreamSizeModulo + (long)((ulong)copied);
			if (num >= 4294967296L)
			{
				num %= 4294967296L;
			}
			this.actualStreamSizeModulo = num;
		}

		// Token: 0x06002806 RID: 10246 RVA: 0x000B805E File Offset: 0x000B625E
		public void Validate()
		{
			if (this.expectedCrc32 != this.actualCrc32)
			{
				throw new InvalidDataException(SR.GetString("InvalidCRC"));
			}
			if (this.actualStreamSizeModulo != (long)((ulong)this.expectedOutputStreamSizeModulo))
			{
				throw new InvalidDataException(SR.GetString("InvalidStreamSize"));
			}
		}

		// Token: 0x040021B9 RID: 8633
		private GZipDecoder.GzipHeaderState gzipHeaderSubstate;

		// Token: 0x040021BA RID: 8634
		private GZipDecoder.GzipHeaderState gzipFooterSubstate;

		// Token: 0x040021BB RID: 8635
		private int gzip_header_flag;

		// Token: 0x040021BC RID: 8636
		private int gzip_header_xlen;

		// Token: 0x040021BD RID: 8637
		private uint expectedCrc32;

		// Token: 0x040021BE RID: 8638
		private uint expectedOutputStreamSizeModulo;

		// Token: 0x040021BF RID: 8639
		private int loopCounter;

		// Token: 0x040021C0 RID: 8640
		private uint actualCrc32;

		// Token: 0x040021C1 RID: 8641
		private long actualStreamSizeModulo;

		// Token: 0x02000828 RID: 2088
		internal enum GzipHeaderState
		{
			// Token: 0x040035B0 RID: 13744
			ReadingID1,
			// Token: 0x040035B1 RID: 13745
			ReadingID2,
			// Token: 0x040035B2 RID: 13746
			ReadingCM,
			// Token: 0x040035B3 RID: 13747
			ReadingFLG,
			// Token: 0x040035B4 RID: 13748
			ReadingMMTime,
			// Token: 0x040035B5 RID: 13749
			ReadingXFL,
			// Token: 0x040035B6 RID: 13750
			ReadingOS,
			// Token: 0x040035B7 RID: 13751
			ReadingXLen1,
			// Token: 0x040035B8 RID: 13752
			ReadingXLen2,
			// Token: 0x040035B9 RID: 13753
			ReadingXLenData,
			// Token: 0x040035BA RID: 13754
			ReadingFileName,
			// Token: 0x040035BB RID: 13755
			ReadingComment,
			// Token: 0x040035BC RID: 13756
			ReadingCRC16Part1,
			// Token: 0x040035BD RID: 13757
			ReadingCRC16Part2,
			// Token: 0x040035BE RID: 13758
			Done,
			// Token: 0x040035BF RID: 13759
			ReadingCRC,
			// Token: 0x040035C0 RID: 13760
			ReadingFileSize
		}

		// Token: 0x02000829 RID: 2089
		[Flags]
		internal enum GZipOptionalHeaderFlags
		{
			// Token: 0x040035C2 RID: 13762
			CRCFlag = 2,
			// Token: 0x040035C3 RID: 13763
			ExtraFieldsFlag = 4,
			// Token: 0x040035C4 RID: 13764
			FileNameFlag = 8,
			// Token: 0x040035C5 RID: 13765
			CommentFlag = 16
		}
	}
}
