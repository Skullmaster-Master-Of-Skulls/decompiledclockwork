using System;
using System.IO;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Decode
{
	// Token: 0x02000031 RID: 49
	public class PngWriter
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00066598 File Offset: 0x00065598
		public PngWriter(Stream outp)
		{
			this.ᜇ = outp;
			outp.Write(PngWriter.ᜀ, 0, PngWriter.ᜀ.Length);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x000665C8 File Offset: 0x000655C8
		public void WriteHeader(int width, int height, int bitDepth, int colorType)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			PngWriter.OutputInt(width, memoryStream);
			PngWriter.OutputInt(height, memoryStream);
			memoryStream.WriteByte((byte)bitDepth);
			memoryStream.WriteByte((byte)colorType);
			memoryStream.WriteByte(0);
			memoryStream.WriteByte(0);
			memoryStream.WriteByte(0);
			this.WriteChunk(PngWriter.ᜁ, memoryStream.ToArray());
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00066650 File Offset: 0x00065650
		public void WriteEnd()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.WriteChunk(PngWriter.ᜄ, new byte[0]);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0006669C File Offset: 0x0006569C
		public void WriteCompressData(byte[] data, int stride)
		{
			MemoryStream memoryStream;
			for (;;)
			{
				memoryStream = new MemoryStream();
				spr\u2424 spr_u = new spr\u2424(memoryStream, 5);
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						memoryStream.Capacity = (int)memoryStream.Length;
						num2 = 5;
						continue;
					case 1:
						goto IL_006D;
					case 2:
						if (memoryStream.Length > 0L)
						{
							num2 = 0;
							continue;
						}
						goto IL_00EA;
					case 3:
						if (true)
						{
						}
						goto IL_006D;
					case 4:
						if (num >= data.Length)
						{
							num2 = 6;
							continue;
						}
						spr_u.WriteByte(0);
						spr_u.Write(data, num, stride);
						num += stride;
						num2 = 3;
						continue;
					case 5:
						goto IL_00E8;
					case 6:
						spr_u.ᜇ();
						goto IL_0044;
					}
					break;
					IL_0044:
					num2 = 2;
					continue;
					IL_006D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
			}
			IL_00E8:
			IL_00EA:
			this.WriteChunk(PngWriter.ᜃ, memoryStream.ToArray());
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000667A4 File Offset: 0x000657A4
		public void WriteData(byte[] data)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.WriteChunk(PngWriter.ᜃ, data);
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000667EC File Offset: 0x000657EC
		public void WritePalette(byte[] data)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.WriteChunk(PngWriter.ᜂ, data);
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00066834 File Offset: 0x00065834
		public void WriteIccProfile(byte[] data)
		{
			MemoryStream memoryStream;
			for (;;)
			{
				memoryStream = new MemoryStream();
				memoryStream.WriteByte(73);
				memoryStream.WriteByte(67);
				memoryStream.WriteByte(67);
				memoryStream.WriteByte(0);
				memoryStream.WriteByte(0);
				spr\u2424 spr_u = new spr\u2424(memoryStream, 5);
				spr_u.Write(data, 0, data.Length);
				spr_u.ᜇ();
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						IL_007B:
						memoryStream.Capacity = (int)memoryStream.Length;
						num = 2;
						continue;
					case 1:
						if (memoryStream.Length > 0L)
						{
							num = 0;
							continue;
						}
						goto IL_00A1;
					case 2:
						goto IL_00A1;
					}
					break;
					IL_00A1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007B;
					default:
						goto IL_00B7;
					}
				}
			}
			IL_00B7:
			if (false)
			{
			}
			this.WriteChunk(PngWriter.ᜅ, memoryStream.ToArray());
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00066910 File Offset: 0x00065910
		private static void ᜀ()
		{
			switch (0)
			{
			default:
			{
				int num = 2;
				uint[] array;
				for (;;)
				{
					int num3;
					uint num4;
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_0110;
					case 3:
					{
						uint num2 = 3988292384U ^ (num2 >> 1);
						num = 11;
						continue;
					}
					case 4:
						goto IL_006D;
					case 5:
						goto IL_006D;
					case 6:
						if (num3 >= 8)
						{
							num = 9;
							continue;
						}
						num = 8;
						continue;
					case 7:
					{
						if (num4 >= 256U)
						{
							num = 10;
							continue;
						}
						uint num2 = num4;
						num3 = 0;
						num = 4;
						continue;
					}
					case 8:
					{
						uint num2;
						if ((num2 & 1U) != 0U)
						{
							num = 3;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0110;
						default:
							if (false)
							{
							}
							num2 >>= 1;
							num = 12;
							continue;
						}
						break;
					}
					case 9:
					{
						uint num2;
						array[(int)((UIntPtr)num4)] = num2;
						num4 += 1U;
						num = 13;
						continue;
					}
					case 10:
						goto IL_0130;
					case 11:
						goto IL_00FB;
					case 12:
						goto IL_00FB;
					case 13:
						goto IL_0110;
					}
					if (PngWriter.ᜆ != null)
					{
						num = 0;
						continue;
					}
					array = new uint[256];
					num4 = 0U;
					num = 1;
					continue;
					IL_006D:
					num = 6;
					continue;
					IL_00FB:
					num3++;
					num = 5;
					continue;
					IL_0110:
					num = 7;
				}
				return;
				IL_0130:
				PngWriter.ᜆ = array;
				return;
			}
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00066AA8 File Offset: 0x00065AA8
		private static uint ᜀ(uint A_0, byte[] A_1, int A_2, int A_3)
		{
			uint num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					num = A_0;
					int num2 = 2;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_00B2;
						case 1:
							return num;
						case 2:
							if (PngWriter.ᜆ == null)
							{
								num2 = 6;
								continue;
							}
							goto IL_008C;
						case 3:
							goto IL_00B2;
						case 4:
							if (num3 >= A_3)
							{
								num2 = 1;
								continue;
							}
							num = PngWriter.ᜆ[(int)((UIntPtr)((num ^ (uint)A_1[num3 + A_2]) & 255U))] ^ (num >> 8);
							num3++;
							num2 = 3;
							continue;
						case 5:
							goto IL_008C;
						case 6:
							PngWriter.ᜀ();
							num2 = 5;
							continue;
						}
						break;
						IL_008C:
						num3 = 0;
						if (true)
						{
						}
						num2 = 0;
						continue;
						IL_00B2:
						num2 = 4;
					}
				}
				break;
			}
			return num;
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00066B84 File Offset: 0x00065B84
		private static uint ᜀ(byte[] A_0, int A_1, int A_2)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return PngWriter.ᜀ(uint.MaxValue, A_0, A_1, A_2) ^ uint.MaxValue;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00066BCC File Offset: 0x00065BCC
		private static uint ᜀ(byte[] A_0)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return PngWriter.ᜀ(uint.MaxValue, A_0, 0, A_0.Length) ^ uint.MaxValue;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00066C14 File Offset: 0x00065C14
		public void OutputInt(int n)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			PngWriter.OutputInt(n, this.ᜇ);
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00066C5C File Offset: 0x00065C5C
		public static void OutputInt(int n, Stream s)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			s.WriteByte((byte)(n >> 24));
			s.WriteByte((byte)(n >> 16));
			s.WriteByte((byte)(n >> 8));
			s.WriteByte((byte)n);
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00066CC0 File Offset: 0x00065CC0
		public void WriteChunk(byte[] chunkType, byte[] data)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.OutputInt(data.Length);
			this.ᜇ.Write(chunkType, 0, 4);
			this.ᜇ.Write(data, 0, data.Length);
			uint num = PngWriter.ᜀ(uint.MaxValue, chunkType, 0, chunkType.Length);
			num = PngWriter.ᜀ(num, data, 0, data.Length) ^ uint.MaxValue;
			this.OutputInt((int)num);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00066D44 File Offset: 0x00065D44
		// Note: this type is marked as 'beforefieldinit'.
		static PngWriter()
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			PngWriter.ᜀ = new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 };
			PngWriter.ᜁ = spr\u1AFE.ᜀ(PdfNamedAction.b("첄쾆춈\ud98a", num));
			PngWriter.ᜂ = spr\u1AFE.ᜀ(PdfNamedAction.b("햄쮆\udd88캊", num));
			PngWriter.ᜃ = spr\u1AFE.ᜀ(PdfNamedAction.b("첄쎆좈\udf8a", num));
			PngWriter.ᜄ = spr\u1AFE.ᜀ(PdfNamedAction.b("첄슆있쾊", num));
			PngWriter.ᜅ = spr\u1AFE.ᜀ(PdfNamedAction.b("\uec84쒆쪈\udb8a", num));
		}

		// Token: 0x0400020E RID: 526
		private static readonly byte[] ᜀ;

		// Token: 0x0400020F RID: 527
		private static readonly byte[] ᜁ;

		// Token: 0x04000210 RID: 528
		private static readonly byte[] ᜂ;

		// Token: 0x04000211 RID: 529
		private static readonly byte[] ᜃ;

		// Token: 0x04000212 RID: 530
		private static readonly byte[] ᜄ;

		// Token: 0x04000213 RID: 531
		private static readonly byte[] ᜅ;

		// Token: 0x04000214 RID: 532
		private long \u2593\u00AF\u009E\u00AB;

		// Token: 0x04000215 RID: 533
		private static uint[] ᜆ;

		// Token: 0x04000216 RID: 534
		private Stream ᜇ;
	}
}
