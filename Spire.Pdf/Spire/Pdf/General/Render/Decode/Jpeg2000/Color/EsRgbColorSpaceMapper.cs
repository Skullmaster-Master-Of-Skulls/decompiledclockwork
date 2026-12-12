using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.util;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Color
{
	// Token: 0x02000F68 RID: 3944
	public class EsRgbColorSpaceMapper : ColorSpaceMapper
	{
		// Token: 0x06007507 RID: 29959 RVA: 0x005EBBF8 File Offset: 0x005EABF8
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
			return new EsRgbColorSpaceMapper(src, csMap);
		}

		// Token: 0x06007508 RID: 29960 RVA: 0x005EBC3C File Offset: 0x005EAC3C
		protected internal EsRgbColorSpaceMapper(BlkImgDataSrc src, ColorSpace csMap)
			: base(src, csMap)
		{
			this.ᜀ();
		}

		// Token: 0x06007509 RID: 29961 RVA: 0x005EBC58 File Offset: 0x005EAC58
		private void ᜀ()
		{
			int num = 17;
			int num2 = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (this.ncomps != 3)
					{
						num2 = 2;
						continue;
					}
					return;
				case 2:
					goto IL_00BC;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (this.ncomps == 1)
				{
					return;
				}
				num2 = 0;
			}
			IL_00BC:
			string text = PdfNamedAction.b("쪎\ue290솒\uf294\uf596\uda98\uf49a\uf19c\uf09e펠\uf0a2햤욦쪨캪\ue0ac캮솰쎲킴얶莸鮺\ud8bc銾닀釂苄藆\ue9c8뿊뿌껎뿐ꃒ돔룖ꯘ뛚볜ꯞ裠賢诤쟦뛨藪苬鯮껰폲铴蟶觸韺铼髾攀⌂焄栆⤈", num) + this.ncomps + PdfNamedAction.b("꾎\uf290ﲒ\uf894\ue796\uf698\uf59a\uf89c\uf19e햠莢첤쪦좨첪좬", num);
			FacilityManager.getMsgLogger().printmsg(3, text);
			throw new ColorSpaceException(text);
		}

		// Token: 0x0600750A RID: 29962 RVA: 0x005EBD30 File Offset: 0x005EAD30
		public override DataBlk getCompData(DataBlk outblk, int c)
		{
			int num = 11;
			switch (0)
			{
			default:
				for (;;)
				{
					int dataType = outblk.DataType;
					double num2 = Math.Pow(2.0, (double)this.src.getNomRangeBits(c));
					double num3 = num2 * 0.375;
					int num4 = 7;
					for (;;)
					{
						switch (num4)
						{
						case 0:
						{
							DataBlkInt dataBlkInt;
							outblk = dataBlkInt;
							num4 = 2;
							continue;
						}
						case 1:
						{
							IL_00DF:
							DataBlkInt dataBlkInt;
							int num5;
							if (num5 >= dataBlkInt.data_array.Length)
							{
								num4 = 0;
								continue;
							}
							int num6 = dataBlkInt.data_array[num5];
							num6 += (int)(num2 / 2.0);
							num6 -= (int)num3;
							num6 *= 2;
							num6 -= (int)(num2 / 2.0);
							dataBlkInt.data_array[num5] = num6;
							num5++;
							if (true)
							{
							}
							num4 = 6;
							continue;
						}
						case 2:
							return outblk;
						case 3:
							if (dataType == 4)
							{
								num4 = 5;
								continue;
							}
							return outblk;
						case 4:
							goto IL_00AD;
						case 5:
						{
							FacilityManager.getMsgLogger().printmsg(2, PdfNamedAction.b("\udc88\ue58aﺌ搜\ue190\ue392杖\ue596\ued98ﺚ列뾞쒠躢횤\uf5a6\ueea8\ue9aa趬\uebae킰잲풴\ue3b6삸쮺\ud8bc龾\ue9c0ꗂ꧄\ua8c6\ua8c8뿊\ue4cc", num));
							DataBlkFloat dataBlkFloat = (DataBlkFloat)this.src.getInternCompData(outblk, c);
							outblk = dataBlkFloat;
							num4 = 9;
							continue;
						}
						case 6:
							goto IL_00AD;
						case 7:
							if (dataType == 3)
							{
								num4 = 8;
								continue;
							}
							num4 = 3;
							continue;
						case 8:
						{
							DataBlkInt dataBlkInt = (DataBlkInt)this.src.getInternCompData(outblk, c);
							int num5 = 0;
							num4 = 4;
							continue;
						}
						case 9:
							return outblk;
						}
						break;
						IL_00AD:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DF;
						default:
							if (false)
							{
							}
							num4 = 1;
							break;
						}
					}
				}
				return outblk;
			}
		}

		// Token: 0x0600750B RID: 29963 RVA: 0x005EBF14 File Offset: 0x005EAF14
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
			return this.getCompData(out_Renamed, c);
		}

		// Token: 0x0600750C RID: 29964 RVA: 0x005EBF58 File Offset: 0x005EAF58
		public override string ToString()
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				StringBuilder stringBuilder2;
				for (;;)
				{
					stringBuilder = new StringBuilder(PdfNamedAction.b("\ue986\uea88\ue48a\ue08cﾎ\ue290꺒떔", num)).Append(Convert.ToString(this.ncomps));
					stringBuilder2 = new StringBuilder();
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0071;
						case 1:
							goto IL_007A;
						case 2:
							goto IL_008C;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007A;
							default:
								if (false)
								{
								}
								goto IL_0071;
							}
							break;
						}
						break;
						IL_0071:
						num3 = 1;
						continue;
						IL_007A:
						if (num2 >= this.ncomps)
						{
							num3 = 2;
						}
						else
						{
							stringBuilder2.Append(PdfNamedAction.b("Ꞇꦈ", num)).Append(PdfNamedAction.b("\ue486\ue688\ue68aﶌ\ue08eﾐ\uf692ﮔ\ue396슘", num)).Append(Convert.ToString(num2))
								.Append(PdfNamedAction.b("\uda86ꦈ\ue38a\ue88c\ue68e\uf690ﮒ\ue194뮖릘\uec9a\uf49cﮞ햠쮢薤骦覨莪", num))
								.Append(this.src.getCompImgHeight(num2))
								.Append(PdfNamedAction.b("ꮆꦈ", num))
								.Append(this.src.getCompImgWidth(num2))
								.Append(PdfNamedAction.b("꺆", num))
								.Append(ColorSpaceMapper.eol);
							num2++;
							if (true)
							{
							}
							num3 = 3;
						}
					}
				}
				IL_008C:
				StringBuilder stringBuilder3 = new StringBuilder(PdfNamedAction.b("\udc86첈\uf88a\udf8c좎펐킒杖ﮖ\uf698\ue99a캜\uef9e삠삢삤\ueaa6좨\udbaa\uddac쪮쎰鎲", num));
				stringBuilder3.Append(stringBuilder).Append(ColorSpaceMapper.eol);
				stringBuilder3.Append(stringBuilder2).Append(PdfNamedAction.b("Ꞇꦈ", num));
				return stringBuilder3.Append(PdfNamedAction.b("\uda86", num)).ToString();
			}
			}
		}
	}
}
