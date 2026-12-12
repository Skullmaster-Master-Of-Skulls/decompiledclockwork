using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color;
using Spire.Pdf.General.Render.Decode.Jpeg2000.j2k.image;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Lut
{
	// Token: 0x02000F51 RID: 3921
	public class MonochromeTransformTosRGB
	{
		// Token: 0x06007469 RID: 29801 RVA: 0x005E1944 File Offset: 0x005E0944
		public override string ToString()
		{
			int num = 11;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder(PdfNamedAction.b("튈욊\ue28c\ue18eﺐ\uf092ﶔ\ue596\uf698\uf69a\uf89c쮞펠슢쮤풦쾨쒪\udfac슮\ue5b0\udcb2운\ue5b6ﺸ了鶼", num));
			StringBuilder stringBuilder2 = new StringBuilder(PdfNamedAction.b("ꦈꮊ", num));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ue288\uf88a\udf8c좎펐삒ﶔ\uf696ﶘ\uf49a\uea9c첞춠첢햤슦钨讪", num)).Append(Convert.ToString(12.92));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ue288\uf88a\udf8c좎펐삒ﶔ\uf696ﶘ\uf49a\uea9c\udc9e풠힢쪤솦쾨險趬", num)).Append(Convert.ToString(0.0031308));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ue288\uf88a\udf8c좎펐삒ﶔ\uf696ﶘ\uf49a\uea9c첞춠첢햤슦钨讪", num)).Append(Convert.ToString(12.92));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ue288\uf88a\udf8c좎펐ꮒ요ﾖ\uf898ﾚ\uf29c\ue89e\uf2a0쾢쪤\ud7a6첨險趬", num)).Append(Convert.ToString(MonochromeTransformTosRGB.ksRGB8ShadowSlope));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ue288\uf88a\udf8c좎펐횒\ued94\ue796\uf698\uf59a\uf89c\uf19e햠麢薤", num)).Append(Convert.ToString(0.4166666666666667));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ue288\uf88a\udf8c좎펐ꮒ요\uf496\uf898\uf79a\uf89c\ude9e잠힢삤햦\ueca8펪\uddac銮醰", num)).Append(Convert.ToString(269.025));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ue288\uf88a\udf8c좎펐ꮒ잔\uf296ﶘ\uee9aﺜ爵\ue0a0얢톤슦\udba8\ueeaa햬\udfae貰鎲", num)).Append(Convert.ToString(14.025));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\ued88ﲊ쒌\ue18e\ue190\ue692\ue194\uda96\uf898\ue39a쮜ﺞ춠횢삤骦覨", num)).Append(Convert.ToString(this.ᜂ));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("튈\ue78a\uf88cﮎ놐꺒떔첖\uea98\uf39a\uf29c\ued9e햠\uf8a2", num) + this.ᜁ.Length + PdfNamedAction.b("품횊킌", num));
			stringBuilder2.Append(MonochromeTransformTosRGB.ᜀ).Append(PdfNamedAction.b("\uef88잊\uf88cﮎ겐뎒떔", num) + this.ᜃ.ToString());
			stringBuilder.Append(ColorSpace.indent(PdfNamedAction.b("ꦈꮊ", num), stringBuilder2));
			return stringBuilder.Append(PdfNamedAction.b("품", num)).ToString();
		}

		// Token: 0x0600746A RID: 29802 RVA: 0x005E1BDC File Offset: 0x005E0BDC
		public MonochromeTransformTosRGB(RestrictedICCProfile ricc, int dwInputMaxValue, int dwInputShiftValue)
		{
			int num = 11;
			base..ctor();
			if (ricc.Type != 0)
			{
				throw new ArgumentException(PdfNamedAction.b("쒈\ue48a\ue38c\ue08e\uf290ﮒ\ue794\uf896\uf498ﺚ즜\ued9e삠춢횤솦욨\ud9aa사ﮮ\udeb0삲\ue7b4\uf0b6\ufbb8膺鶼좾돀곂ꯄꃆ\ue9c8뿊듌뿎듐\uf3d2鳔铖高诚꿜냞蟠諢觤苦짨飪飬鿮臰鿲鳴鋶鷸", num));
			}
			this.ᜂ = dwInputMaxValue;
			this.ᜁ = new short[dwInputMaxValue + 1];
			this.ᜃ = LookUpTableFP.createInstance(ricc.trc[0], dwInputMaxValue + 1);
			int i;
			for (i = 0; i <= dwInputMaxValue; i++)
			{
				if ((double)this.ᜃ.lut[i] > 0.0031308)
				{
					break;
				}
				this.ᜁ[i] = (short)(Math.Floor(MonochromeTransformTosRGB.ksRGB8ShadowSlope * (double)this.ᜃ.lut[i] + 0.5) - (double)dwInputShiftValue);
			}
			while (i <= dwInputMaxValue)
			{
				this.ᜁ[i] = (short)(Math.Floor(269.025 * Math.Pow((double)this.ᜃ.lut[i], 0.4166666666666667) - 14.025 + 0.5) - (double)dwInputShiftValue);
				i++;
			}
		}

		// Token: 0x0600746B RID: 29803 RVA: 0x005E1D00 File Offset: 0x005E0D00
		public virtual void apply(DataBlkInt inb, DataBlkInt outb)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						int[] array = (int[])inb.Data;
						int[] array2 = (int[])outb.Data;
						int num = 11;
						for (;;)
						{
							int num2;
							int num3;
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num2 = 0;
									num = 1;
									continue;
								}
								break;
							case 1:
								if (true)
								{
								}
								goto IL_00D0;
							case 2:
								goto IL_0138;
							case 3:
								num2 = this.ᜂ;
								num = 13;
								continue;
							case 4:
								goto IL_0138;
							case 5:
								return;
							case 6:
								if (num2 > this.ᜂ)
								{
									num = 3;
									continue;
								}
								goto IL_00D0;
							case 7:
								if (num2 < 0)
								{
									num = 0;
									continue;
								}
								num = 6;
								continue;
							case 8:
								goto IL_01B0;
							case 9:
								goto IL_00AF;
							case 10:
								if (num3 >= inb.h * inb.w)
								{
									num = 5;
									continue;
								}
								num2 = array[num3];
								num = 7;
								continue;
							case 11:
								if (array2 != null)
								{
									num = 12;
									continue;
								}
								goto IL_00AF;
							case 12:
								num = 14;
								continue;
							case 13:
								goto IL_00D0;
							case 14:
								if (array2.Length < array.Length)
								{
									num = 9;
									continue;
								}
								goto IL_01B0;
							}
							break;
							IL_00AF:
							array2 = new int[array.Length];
							outb.Data = array2;
							num = 8;
							continue;
							IL_00D0:
							array2[num3] = (int)this.ᜁ[num2];
							num3++;
							num = 4;
							continue;
							IL_0138:
							num = 10;
							continue;
							IL_01B0:
							outb.uly = inb.uly;
							outb.ulx = inb.ulx;
							outb.h = inb.h;
							outb.w = inb.w;
							outb.offset = inb.offset;
							outb.scanw = inb.scanw;
							int offset = inb.offset;
							num3 = 0;
							num = 2;
						}
					}
				}
				return;
			}
		}

		// Token: 0x0600746C RID: 29804 RVA: 0x005E1F20 File Offset: 0x005E0F20
		public virtual void apply(DataBlkFloat inb, DataBlkFloat outb)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					for (;;)
					{
						float[] array = (float[])inb.Data;
						float[] array2 = (float[])outb.Data;
						int num = 4;
						for (;;)
						{
							int num2;
							int num3;
							switch (num)
							{
							case 0:
								if (num2 > this.ᜂ)
								{
									num = 12;
									continue;
								}
								goto IL_0113;
							case 1:
								goto IL_00AA;
							case 2:
								goto IL_0113;
							case 3:
								goto IL_0189;
							case 4:
								if (array2 != null)
								{
									num = 6;
									continue;
								}
								goto IL_00AA;
							case 5:
								goto IL_0189;
							case 6:
								num = 9;
								continue;
							case 7:
								return;
							case 8:
								goto IL_0113;
							case 9:
								if (array2.Length < array.Length)
								{
									num = 1;
									continue;
								}
								goto IL_01FD;
							case 10:
								goto IL_01FD;
							case 11:
								if (num2 < 0)
								{
									if (true)
									{
									}
									num = 14;
									continue;
								}
								num = 0;
								continue;
							case 12:
								num2 = this.ᜂ;
								num = 8;
								continue;
							case 13:
								if (num3 >= inb.h * inb.w)
								{
									num = 7;
									continue;
								}
								num2 = (int)array[num3];
								num = 11;
								continue;
							case 14:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num2 = 0;
									num = 2;
									continue;
								}
								break;
							}
							break;
							IL_00AA:
							array2 = new float[array.Length];
							outb.Data = array2;
							outb.uly = inb.uly;
							outb.ulx = inb.ulx;
							outb.h = inb.h;
							outb.w = inb.w;
							outb.offset = inb.offset;
							outb.scanw = inb.scanw;
							num = 10;
							continue;
							IL_0113:
							array2[num3] = (float)this.ᜁ[num2];
							num3++;
							num = 5;
							continue;
							IL_0189:
							num = 13;
							continue;
							IL_01FD:
							int offset = inb.offset;
							num3 = 0;
							num = 3;
						}
					}
				}
				return;
			}
		}

		// Token: 0x0600746D RID: 29805 RVA: 0x005E2144 File Offset: 0x005E1144
		// Note: this type is marked as 'beforefieldinit'.
		static MonochromeTransformTosRGB()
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
			MonochromeTransformTosRGB.ᜀ = Environment.NewLine;
			MonochromeTransformTosRGB.ksRGB8ShadowSlope = 3294.6;
		}

		// Token: 0x04006000 RID: 24576
		public const double ksRGBShadowCutoff = 0.0031308;

		// Token: 0x04006001 RID: 24577
		public const double ksRGBShadowSlope = 12.92;

		// Token: 0x04006002 RID: 24578
		private byte \u2609\u008B\u008B\u00A4;

		// Token: 0x04006003 RID: 24579
		public const double ksRGBExponent = 0.4166666666666667;

		// Token: 0x04006004 RID: 24580
		private long[] \u2593\u009A\u00A9\u00A8;

		// Token: 0x04006005 RID: 24581
		public const double ksRGB8ScaleAfterExp = 269.025;

		// Token: 0x04006006 RID: 24582
		public const double ksRGB8ReduceAfterExp = 14.025;

		// Token: 0x04006007 RID: 24583
		private long[] \u2593\u009D\u009B\u009A;

		// Token: 0x04006008 RID: 24584
		private static readonly string ᜀ;

		// Token: 0x04006009 RID: 24585
		public static readonly double ksRGB8ShadowSlope;

		// Token: 0x0400600A RID: 24586
		private short[] ᜁ;

		// Token: 0x0400600B RID: 24587
		private long[] \u2609\u00A8\u007F\u0094;

		// Token: 0x0400600C RID: 24588
		private int ᜂ;

		// Token: 0x0400600D RID: 24589
		private byte \u2593\u0088\u0099\u00A9;

		// Token: 0x0400600E RID: 24590
		private byte \u25D9\u0088\u0096\u0082;

		// Token: 0x0400600F RID: 24591
		private LookUpTableFP ᜃ;
	}
}
