using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000F69 RID: 3945
	public class EnumeratedColorSpaceMapper : ColorSpaceMapper
	{
		// Token: 0x0600750D RID: 29965 RVA: 0x005EC124 File Offset: 0x005EB124
		public new static BlkImgDataSrc createInstance(BlkImgDataSrc src, ColorSpace csMap)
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
			return new EnumeratedColorSpaceMapper(src, csMap);
		}

		// Token: 0x0600750E RID: 29966 RVA: 0x005EC168 File Offset: 0x005EB168
		protected internal EnumeratedColorSpaceMapper(BlkImgDataSrc src, ColorSpace csMap)
			: base(src, csMap)
		{
		}

		// Token: 0x0600750F RID: 29967 RVA: 0x005EC180 File Offset: 0x005EB180
		public override DataBlk getCompData(DataBlk out_Renamed, int c)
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
			return this.src.getCompData(out_Renamed, c);
		}

		// Token: 0x06007510 RID: 29968 RVA: 0x005EC1C8 File Offset: 0x005EB1C8
		public override DataBlk getInternCompData(DataBlk out_Renamed, int c)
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
			return this.src.getInternCompData(out_Renamed, c);
		}

		// Token: 0x06007511 RID: 29969 RVA: 0x005EC210 File Offset: 0x005EB210
		public override string ToString()
		{
			int num = 14;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0123:
				goto IL_0196;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_0058;
				}
				break;
			}
			int num2;
			int num3;
			StringBuilder stringBuilder;
			StringBuilder stringBuilder2;
			StringBuilder stringBuilder3;
			for (;;)
			{
				IL_0035:
				switch (num2)
				{
				case 0:
					if (num3 != 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_00CC;
				case 1:
					goto IL_01BF;
				case 2:
					goto IL_00CC;
				case 3:
					goto IL_00C7;
				case 4:
					goto IL_0123;
				case 5:
					if (true)
					{
					}
					if (num3 >= this.ncomps)
					{
						num2 = 1;
						continue;
					}
					num2 = 0;
					continue;
				case 6:
					stringBuilder.Append(PdfNamedAction.b("ꂋ꺍", num));
					stringBuilder2.Append(PdfNamedAction.b("ꂋ꺍", num));
					stringBuilder3.Append(PdfNamedAction.b("ꂋ꺍", num));
					num2 = 2;
					continue;
				}
				goto IL_0058;
				IL_00CC:
				stringBuilder.Append(Convert.ToString(this.shiftValueArray[num3]));
				stringBuilder2.Append(Convert.ToString(this.maxValueArray[num3]));
				stringBuilder3.Append(Convert.ToString(this.fixedPtBitsArray[num3]));
				num3++;
				num2 = 4;
			}
			IL_00C7:
			goto IL_0196;
			IL_01BF:
			stringBuilder.Append(PdfNamedAction.b("ꖋ", num));
			stringBuilder2.Append(PdfNamedAction.b("ꖋ", num));
			stringBuilder3.Append(PdfNamedAction.b("ꖋ", num));
			StringBuilder stringBuilder4 = new StringBuilder(PdfNamedAction.b("힋쮍ﺏ\ue791煉\uf395\uea97ﮙ\ue89bﮝ쒟\ue1a1쮣쪥잧\ud8a9ﾫ\udead톯톱톳\ufbb5\ud9b7쪹첻\udbbd늿\ue2c1", num));
			StringBuilder stringBuilder5;
			stringBuilder4.Append(stringBuilder5);
			stringBuilder4.Append(ColorSpaceMapper.eol).Append(PdfNamedAction.b("겋꺍", num)).Append(stringBuilder);
			stringBuilder4.Append(ColorSpaceMapper.eol).Append(PdfNamedAction.b("겋꺍", num)).Append(stringBuilder2);
			stringBuilder4.Append(ColorSpaceMapper.eol).Append(PdfNamedAction.b("겋꺍", num)).Append(stringBuilder3);
			return stringBuilder4.Append(PdfNamedAction.b("톋", num)).ToString();
			IL_0058:
			stringBuilder5 = new StringBuilder(PdfNamedAction.b("\ue28b\ued8dﾏﾑ\ue493\ue595ꖗ몙", num)).Append(Convert.ToString(this.ncomps));
			stringBuilder3 = new StringBuilder(PdfNamedAction.b("\uea8b\ue78d\ue88f\uf791\uf093욕\uf797\uf399\uf29b\uea9d\ue29f쮡킣향閧誩蒫", num));
			stringBuilder = new StringBuilder(PdfNamedAction.b("ﾋ\ue68d憐\uf491\ue093삕聯\uf699\ue99bﮝ鶟芡貣", num));
			stringBuilder2 = new StringBuilder(PdfNamedAction.b("\ue18b\uef8d\ue88f쒑\uf593歹\ued97ﾙꆛ뺝袟", num));
			num3 = 0;
			num2 = 3;
			goto IL_0035;
			IL_0196:
			num2 = 5;
			goto IL_0035;
		}
	}
}
