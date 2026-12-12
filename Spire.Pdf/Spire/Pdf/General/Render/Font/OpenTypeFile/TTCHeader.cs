using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x020001E1 RID: 481
	public class TTCHeader
	{
		// Token: 0x06000D81 RID: 3457 RVA: 0x000CF1C4 File Offset: 0x000CE1C4
		public static TTCHeader ReadTTCHeader(OpenTypeFile file)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				TTCHeader ttcheader;
				for (;;)
				{
					ttcheader = null;
					MBOBuffer mbobuffer = file.ReadPaddedBuffer(0U, 12U);
					OTTag ottag = null;
					uint num2 = 0U;
					uint num3 = 0U;
					int num4 = 9;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if ((ulong)(12U + num3 * 4U) >= (ulong)file.GetFileLength())
							{
								num4 = 13;
								continue;
							}
							ttcheader = new TTCHeader
							{
								TTCTag = ottag,
								version = num2,
								DirectoryCount = num3
							};
							mbobuffer = file.ReadPaddedBuffer(12U, num3 * 4U);
							num4 = 3;
							continue;
						case 1:
							if (mbobuffer != null)
							{
								num4 = 12;
								continue;
							}
							return ttcheader;
						case 2:
							if (mbobuffer != null)
							{
								num4 = 15;
								continue;
							}
							return ttcheader;
						case 3:
							if (mbobuffer != null)
							{
								num4 = 19;
								continue;
							}
							goto IL_01A5;
						case 4:
							ottag = new OTTag(mbobuffer.GetBuffer());
							num2 = mbobuffer.GetUint(4U);
							num3 = mbobuffer.GetUint(8U);
							num4 = 22;
							continue;
						case 5:
							num4 = 1;
							continue;
						case 6:
							goto IL_01A5;
						case 7:
							if (num2 == 131072U)
							{
								num4 = 21;
								continue;
							}
							return ttcheader;
						case 8:
						{
							uint num5;
							if (num5 >= ttcheader.DirectoryCount)
							{
								num4 = 6;
								continue;
							}
							uint @uint = mbobuffer.GetUint(num5 * 4U);
							ttcheader.DirectoryOffsets.Add(@uint);
							num5 += 1U;
							num4 = 20;
							continue;
						}
						case 9:
							if (mbobuffer != null)
							{
								num4 = 4;
								continue;
							}
							goto IL_016A;
						case 10:
							if (num2 != 65536U)
							{
								if (true)
								{
								}
								num4 = 16;
								continue;
							}
							goto IL_02DC;
						case 11:
							num4 = 10;
							continue;
						case 12:
							goto IL_0165;
						case 13:
							return ttcheader;
						case 14:
							goto IL_00B6;
						case 15:
							ttcheader.DsigLength = mbobuffer.GetUint(0U);
							ttcheader.DsigOffset = mbobuffer.GetUint(4U);
							num4 = 23;
							continue;
						case 16:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0165;
							default:
								if (false)
								{
								}
								num4 = 7;
								continue;
							}
							break;
						case 17:
							if (ottag == PdfNamedAction.b("ﺉ\uf88b\ued8d\uf68f", num))
							{
								num4 = 11;
								continue;
							}
							return ttcheader;
						case 18:
							if (num2 == 131072U)
							{
								num4 = 5;
								continue;
							}
							return ttcheader;
						case 19:
						{
							uint num5 = 0U;
							num4 = 14;
							continue;
						}
						case 20:
							goto IL_00B6;
						case 21:
							goto IL_02DC;
						case 22:
							goto IL_016A;
						case 23:
							goto IL_01F3;
						}
						break;
						IL_00B6:
						num4 = 8;
						continue;
						IL_0165:
						uint num6 = 12U + num3 * 4U;
						mbobuffer = file.ReadPaddedBuffer(num6, 8U);
						num4 = 2;
						continue;
						IL_016A:
						num4 = 17;
						continue;
						IL_01A5:
						num4 = 18;
						continue;
						IL_02DC:
						num4 = 0;
					}
				}
				IL_01F3:
				return ttcheader;
			}
			}
		}

		// Token: 0x04000DE0 RID: 3552
		public uint DirectoryCount;

		// Token: 0x04000DE1 RID: 3553
		public ArrayList DirectoryOffsets = new ArrayList();

		// Token: 0x04000DE2 RID: 3554
		private bool \u25D9\u0097ª\u00B0;

		// Token: 0x04000DE3 RID: 3555
		public uint DsigLength;

		// Token: 0x04000DE4 RID: 3556
		private float \u2460\u009D\u0084\u009D;

		// Token: 0x04000DE5 RID: 3557
		public uint DsigOffset;

		// Token: 0x04000DE6 RID: 3558
		public OTTag TTCTag;

		// Token: 0x04000DE7 RID: 3559
		private int[] \u2460\u009E\u00A8\u0088;

		// Token: 0x04000DE8 RID: 3560
		public uint version;
	}
}
