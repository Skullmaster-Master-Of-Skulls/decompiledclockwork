using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Function;

namespace Spire.Pdf.General.Render.ColorSpace
{
	// Token: 0x02000E85 RID: 3717
	[Serializable]
	public class CalRGBColor : PDFColorSpace
	{
		// Token: 0x06006D88 RID: 28040 RVA: 0x00590094 File Offset: 0x0058F094
		internal CalRGBColor(spr\u23E2 A_0)
		{
			int num = 9;
			base..ctor();
			this.ᜆ = new float[] { 1f, 1f, 1f };
			float[] array = new float[3];
			this.ᜇ = array;
			this.ᜈ = new float[] { 1f, 0f, 0f, 0f, 1f, 0f, 0f, 0f, 1f };
			this.ᜉ = new float[] { 1f, 1f, 1f };
			spr\u23E2 spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("킆\ue188\ue28a歷\uea8e손ﲒﲔ練\ued98", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int i = 0; i < 3; i++)
				{
					this.ᜆ[i] = ((spr_u23E as spr\u2077).ᜂ(i) as spr\u22BC).ᜂ();
				}
			}
			spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("얆\ue588\uea8a\uee8c\ue48e손ﲒﲔ練\ued98", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int j = 0; j < 3; j++)
				{
					this.ᜇ[j] = ((spr_u23E as spr\u2077).ᜂ(j) as spr\u22BC).ᜂ();
				}
			}
			spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("삆\ue888\ue68a\ue08c\uee8e", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int k = 0; k < 3; k++)
				{
					this.ᜉ[k] = ((spr_u23E as spr\u2077).ᜂ(k) as spr\u22BC).ᜂ();
				}
			}
			spr_u23E = spr\u1AFE.ᜁ(A_0, PdfNamedAction.b("쪆\ue888ﾊﾌ\ue68e\ue990", num));
			spr_u23E = ((spr_u23E is spr\u1736) ? (spr_u23E as spr\u1736).ᜅ() : spr_u23E);
			if (spr_u23E != null)
			{
				for (int l = 0; l < 9; l++)
				{
					this.ᜈ[l] = ((spr_u23E as spr\u2077).ᜂ(l) as spr\u22BC).ᜂ();
				}
			}
			float[] array2 = spr\u1AFE.ᜁ(new float[] { 1f, 1f, 1f });
			float[] array3 = this.ᜀ(this.ᜆ, CalRGBColor.ᜀ, 3);
			float[] array4 = this.ᜀ(array2, CalRGBColor.ᜀ, 3);
			this.ᜄ = new float[]
			{
				array4[0] / array3[0],
				0f,
				0f,
				0f,
				array4[1] / array3[1],
				0f,
				0f,
				0f,
				array4[2] / array3[2]
			};
			this.ᜄ = this.ᜀ(CalRGBColor.ᜀ, this.ᜄ, 3);
			this.ᜄ = this.ᜀ(this.ᜄ, CalRGBColor.ᜁ, 3);
			this.ᜅ = this.ᜀ(this.ᜆ, this.ᜄ, 3);
			this.ᜅ = this.ᜀ(this.ᜅ);
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06006D89 RID: 28041 RVA: 0x005903A4 File Offset: 0x0058F3A4
		public override int NumComponents
		{
			get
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
				return 3;
			}
		}

		// Token: 0x06006D8A RID: 28042 RVA: 0x005903E0 File Offset: 0x0058F3E0
		public override float[] ToRGB(float[] comp)
		{
			switch (0)
			{
			default:
			{
				int num = 0;
				float[] array;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 1:
						goto IL_0088;
					case 2:
						array[num2] = 1f;
						num = 11;
						continue;
					case 3:
						goto IL_0088;
					case 4:
						if (array.Length == 3)
						{
							num = 6;
							continue;
						}
						return array;
					case 5:
						if ((double)array[num2] > 1.0)
						{
							num = 2;
							continue;
						}
						goto IL_022E;
					case 6:
					{
						float num3 = array[0];
						float num4 = array[2];
						array[0] = num4;
						array[2] = num3;
						num = 7;
						continue;
					}
					case 7:
						goto IL_0229;
					case 8:
						if (num2 < array.Length)
						{
							array[num2] = FunctionType0.Interpolate(array[num2], 0f, this.ᜅ[num2], 0f, 1f);
							num = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0126;
						default:
							if (false)
							{
							}
							num = 10;
							continue;
						}
						break;
					case 9:
						goto IL_0126;
					case 10:
						num = 4;
						continue;
					case 11:
						goto IL_022E;
					}
					if (comp.Length == 3)
					{
						num = 9;
						continue;
					}
					goto IL_0267;
					IL_0088:
					if (true)
					{
					}
					num = 8;
					continue;
					IL_0126:
					float num5 = (float)Math.Pow((double)comp[0], (double)this.ᜉ[0]);
					float num6 = (float)Math.Pow((double)comp[1], (double)this.ᜉ[1]);
					float num7 = (float)Math.Pow((double)comp[2], (double)this.ᜉ[2]);
					float[] array2 = new float[]
					{
						this.ᜈ[0] * num5 + this.ᜈ[3] * num6 + this.ᜈ[6] * num7,
						this.ᜈ[1] * num5 + this.ᜈ[4] * num6 + this.ᜈ[7] * num7,
						this.ᜈ[2] * num5 + this.ᜈ[5] * num6 + this.ᜈ[8] * num7
					};
					array2 = this.ᜀ(array2, this.ᜄ, 3);
					array = this.ᜀ(array2);
					num2 = 0;
					num = 3;
					continue;
					IL_022E:
					num2++;
					num = 1;
				}
				return array;
				IL_0229:
				return array;
				IL_0267:
				return this.ᜇ;
			}
			}
		}

		// Token: 0x06006D8B RID: 28043 RVA: 0x0059065C File Offset: 0x0058F65C
		private float[] ᜀ(float[] A_0)
		{
			float[] array;
			for (;;)
			{
				array = this.ᜀ(A_0, CalRGBColor.ᜂ, 3);
				int num = 0;
				int num2 = 12;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						array[num] = 0f;
						num2 = 9;
						continue;
					case 1:
						if ((double)array[num] > 1.0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0094;
					case 2:
						if ((double)array[num] < 0.0)
						{
							num2 = 0;
							continue;
						}
						num2 = 1;
						continue;
					case 3:
						return array;
					case 4:
						goto IL_0149;
					case 5:
						array[num] *= 12.92f;
						num2 = 7;
						continue;
					case 6:
						if (true)
						{
						}
						array[num] = 1f;
						num2 = 8;
						continue;
					case 7:
						goto IL_00EC;
					case 8:
						IL_0185:
						goto IL_0094;
					case 9:
						goto IL_0094;
					case 10:
						goto IL_00EC;
					case 11:
						if ((double)array[num] < 0.003928)
						{
							num2 = 5;
							continue;
						}
						array[num] = (float)(Math.Pow((double)array[num], 0.4166666666666667) * 1.055 - 0.055);
						num2 = 10;
						continue;
					case 12:
						goto IL_0149;
					case 13:
						if (num >= array.Length)
						{
							num2 = 3;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
					IL_0094:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0185;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					IL_00EC:
					num++;
					num2 = 4;
					continue;
					IL_0149:
					num2 = 13;
				}
			}
			return array;
		}

		// Token: 0x06006D8C RID: 28044 RVA: 0x00590828 File Offset: 0x0058F828
		public float[] FromRGB(float[] rgbvalue)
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
			return new float[3];
		}

		// Token: 0x06006D8D RID: 28045 RVA: 0x0059086C File Offset: 0x0058F86C
		public float[] FromCIEXYZ(float[] colorvalue)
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
			return new float[3];
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06006D8E RID: 28046 RVA: 0x005908B0 File Offset: 0x0058F8B0
		public override ColorSpaceType ColorSpace
		{
			get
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
				return ColorSpaceType.RGB;
			}
		}

		// Token: 0x06006D8F RID: 28047 RVA: 0x005908EC File Offset: 0x0058F8EC
		public float[] ToCIEXYZ(float[] colorvalue)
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
			return new float[3];
		}

		// Token: 0x06006D90 RID: 28048 RVA: 0x00590930 File Offset: 0x0058F930
		internal float[] ᜀ(float[] A_0, float[] A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				float[] array;
				for (;;)
				{
					int num = A_0.Length / A_2;
					int num2 = A_1.Length / A_2;
					array = new float[num * num2];
					int num3 = 0;
					int num4 = 4;
					for (;;)
					{
						switch (num4)
						{
						case 0:
						{
							int num5;
							if (num5 >= A_2)
							{
								num4 = 1;
								continue;
							}
							int num6;
							array[num3 * num2 + num6] += A_0[num3 * A_2 + num5] * A_1[num5 * num2 + num6];
							num5++;
							num4 = 2;
							continue;
						}
						case 1:
						{
							int num6;
							num6++;
							num4 = 7;
							continue;
						}
						case 2:
							goto IL_0115;
						case 3:
							num3++;
							num4 = 8;
							continue;
						case 4:
							goto IL_00C6;
						case 5:
							goto IL_0069;
						case 6:
							goto IL_00E2;
						case 7:
							goto IL_0069;
						case 8:
							goto IL_00C6;
						case 9:
						{
							int num6;
							if (num6 >= num2)
							{
								num4 = 3;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00F2;
							default:
							{
								if (false)
								{
								}
								int num5 = 0;
								num4 = 10;
								continue;
							}
							}
							break;
						}
						case 10:
							goto IL_0115;
						case 11:
						{
							if (num3 >= num)
							{
								num4 = 6;
								continue;
							}
							int num6 = 0;
							goto IL_00F2;
						}
						}
						break;
						IL_0069:
						num4 = 9;
						continue;
						IL_00C6:
						num4 = 11;
						continue;
						IL_00F2:
						num4 = 5;
						continue;
						IL_0115:
						num4 = 0;
					}
				}
				IL_00E2:
				if (true)
				{
				}
				return array;
			}
			}
		}

		// Token: 0x06006D91 RID: 28049 RVA: 0x00590AC0 File Offset: 0x0058FAC0
		// Note: this type is marked as 'beforefieldinit'.
		static CalRGBColor()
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
			CalRGBColor.ᜀ = new float[] { 0.40024f, -0.2263f, 0f, 0.7076f, 1.16532f, 0f, -0.08081f, 0.0457f, 0.91822f };
			CalRGBColor.ᜁ = new float[] { 1.859936f, 0.361191f, 0f, -1.129382f, 0.638812f, 0f, 0.219897f, -6E-06f, 1.089064f };
			CalRGBColor.ᜂ = new float[] { 3.24071f, -0.969258f, 0.0556352f, -1.53726f, 1.87599f, -0.203996f, -0.498571f, 0.0415557f, 1.05707f };
			CalRGBColor.ᜃ = new float[] { 2.04148f, -0.969258f, 0.0134455f, -0.564977f, 1.87599f, -0.118373f, -0.344713f, 0.0415557f, 1.01527f };
			CalRGBColor.ᜊ = new PDFColorSpace(ColorSpaceType.RGB);
		}

		// Token: 0x04005AF5 RID: 23285
		private new static readonly float[] ᜀ;

		// Token: 0x04005AF6 RID: 23286
		private bool[] \u2593\u0092\u00A9\u00A8;

		// Token: 0x04005AF7 RID: 23287
		private static readonly float[] ᜁ;

		// Token: 0x04005AF8 RID: 23288
		private static readonly float[] ᜂ;

		// Token: 0x04005AF9 RID: 23289
		private long \u2609\u00A4\u009F\u0088;

		// Token: 0x04005AFA RID: 23290
		private long \u25D9\u00A6\u0094\u00A8;

		// Token: 0x04005AFB RID: 23291
		private new static readonly float[] ᜃ;

		// Token: 0x04005AFC RID: 23292
		internal float[] ᜄ;

		// Token: 0x04005AFD RID: 23293
		internal float[] ᜅ;

		// Token: 0x04005AFE RID: 23294
		internal float[] ᜆ;

		// Token: 0x04005AFF RID: 23295
		internal float[] ᜇ;

		// Token: 0x04005B00 RID: 23296
		internal float[] ᜈ;

		// Token: 0x04005B01 RID: 23297
		private byte[] \u25D8\u00AF\u0080\u0087;

		// Token: 0x04005B02 RID: 23298
		internal float[] ᜉ;

		// Token: 0x04005B03 RID: 23299
		internal static PDFColorSpace ᜊ;
	}
}
