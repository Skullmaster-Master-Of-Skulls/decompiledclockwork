using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the base class for PdfBlend and PdfColorBlend classes.
	/// Implements basic routines needed by both classes.
	/// </summary>
	// Token: 0x02000F0F RID: 3855
	public abstract class PdfBlendBase
	{
		// Token: 0x060072CD RID: 29389 RVA: 0x005D13B4 File Offset: 0x005D03B4
		protected PdfBlendBase()
		{
		}

		// Token: 0x060072CE RID: 29390 RVA: 0x005D13C8 File Offset: 0x005D03C8
		protected PdfBlendBase(int count)
		{
		}

		/// <summary>
		/// Gets or sets the positions array.
		/// </summary>
		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x060072CF RID: 29391 RVA: 0x005D13DC File Offset: 0x005D03DC
		// (set) Token: 0x060072D0 RID: 29392 RVA: 0x005D1420 File Offset: 0x005D0420
		public float[] Positions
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
				return this.ᜂ;
			}
			set
			{
				int num = 16;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (value != null)
					{
						this.ᜂ = this.SetArray(value) as float[];
						return;
					}
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ude8dﾏ\ue191ﶓ\ue295\uf197\uf599\uf29b\ued9d", num));
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x060072D1 RID: 29393 RVA: 0x005D1490 File Offset: 0x005D0490
		protected int Count
		{
			get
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
				return this.ᜁ;
			}
		}

		// Token: 0x060072D2 RID: 29394 RVA: 0x005D14D4 File Offset: 0x005D04D4
		protected static float Gcd(float[] values)
		{
			int num = 13;
			int num2 = 9;
			for (;;)
			{
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					goto IL_0143;
				case 1:
					goto IL_00DA;
				case 2:
				{
					if (values.Length < 1)
					{
						num2 = 10;
						continue;
					}
					float num3 = values[0];
					if (true)
					{
					}
					num2 = 11;
					continue;
				}
				case 3:
					num4++;
					num2 = 1;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0143;
					default:
						goto IL_006A;
					}
					break;
				case 5:
				{
					if (num4 >= num5)
					{
						num2 = 6;
						continue;
					}
					float num3 = PdfBlendBase.Gcd(values[num4], num3);
					num2 = 8;
					continue;
				}
				case 6:
				{
					float num3;
					return num3;
				}
				case 7:
					goto IL_00DA;
				case 8:
				{
					float num3;
					if (num3 != 0.001f)
					{
						num2 = 3;
						continue;
					}
					return num3;
				}
				case 10:
					goto IL_00D8;
				case 11:
				{
					if (values.Length > 1)
					{
						num2 = 0;
						continue;
					}
					float num3;
					return num3;
				}
				}
				if (values == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 2;
				continue;
				IL_00DA:
				num2 = 5;
				continue;
				IL_0143:
				num4 = 1;
				num5 = values.Length;
				num2 = 7;
			}
			IL_006A:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("ﶊ\uec8c\ue38e\ue490\uf692\ue694", num));
			IL_00D8:
			throw new ArgumentException(PdfNamedAction.b("얊\ue28cﮎ놐\uf692ﮔ\uf896\uec98ﲚ\uf59c뾞힠슢즤튦첨\ud8aa趬욮\udfb0鎲솴\udfb6\udcb8鮺\udcbc춾돀ꋂ별\ue9c6", num), PdfNamedAction.b("ﶊ\uec8c\ue38e\ue490\uf692\ue694", num));
		}

		// Token: 0x060072D3 RID: 29395 RVA: 0x005D164C File Offset: 0x005D064C
		protected static float Gcd(float u, float v)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E8;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (u > 1f)
							{
								num2 = 3;
								continue;
							}
							num2 = 2;
							continue;
						case 1:
							if (v > 1f)
							{
								num2 = 7;
								continue;
							}
							goto IL_0112;
						case 2:
							if (v >= 0f)
							{
								num2 = 6;
								continue;
							}
							goto IL_00EA;
						case 3:
							goto IL_00E8;
						case 5:
							num2 = 0;
							continue;
						case 6:
							if (true)
							{
							}
							num2 = 1;
							continue;
						case 7:
							goto IL_009F;
						}
						if (u < 0f)
						{
							goto IL_00FE;
						}
						num2 = 5;
						break;
					}
				}
				IL_009F:
				goto IL_00EA;
				IL_00E8:
				goto IL_00FE;
				IL_00EA:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf085", num));
				IL_00FE:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf385", num));
				IL_0112:
				int num3 = (int)Math.Max(1f, u * 1000f);
				int num4 = (int)Math.Max(1f, v * 1000f);
				int num5 = PdfBlendBase.Gcd(num3, num4);
				return (float)num5 / 1000f;
			}
			}
		}

		// Token: 0x060072D4 RID: 29396 RVA: 0x005D17A4 File Offset: 0x005D07A4
		protected static int Gcd(int u, int v)
		{
			int num = 13;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00AF;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return u;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					goto IL_0097;
				case 3:
					if (u != 1)
					{
						num2 = 10;
						continue;
					}
					goto IL_0079;
				case 4:
					goto IL_00AD;
				case 5:
					if (v == 1)
					{
						num2 = 2;
						continue;
					}
					goto IL_00AF;
				case 6:
					return u;
				case 7:
				{
					if (v == 0)
					{
						num2 = 6;
						continue;
					}
					int num3 = v;
					v = u % v;
					u = num3;
					num2 = 0;
					continue;
				}
				case 8:
					goto IL_0077;
				case 9:
					if (v <= 0)
					{
						num2 = 4;
						continue;
					}
					num2 = 3;
					continue;
				case 10:
					num2 = 5;
					continue;
				}
				if (u <= 0)
				{
					num2 = 8;
					continue;
				}
				num2 = 9;
				continue;
				IL_00AF:
				num2 = 7;
			}
			IL_0077:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﺊ", num), PdfNamedAction.b("\udf8a\ue58c\uea8e놐\uf292\ue794\uf096\uec98\uf69a\uf89c\uf19e햠킢薤쒦좨얪趬솮\udeb0잲閴햶\udcb8鮺톼\udabe닀냂\ue5c4\ua8c6믈\uebca\ua8cc뻎ꓐ닒맔\uf7d6귘듚\ufddcꗞ蓠釢諤짦", num));
			IL_0079:
			if (true)
			{
			}
			return 1;
			IL_0097:
			goto IL_0079;
			IL_00AD:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﶊ", num), PdfNamedAction.b("\udf8a\ue58c\uea8e놐\uf292\ue794\uf096\uec98\uf69a\uf89c\uf19e햠킢薤쒦좨얪趬솮\udeb0잲閴햶\udcb8鮺톼\udabe닀냂\ue5c4\ua8c6믈\uebca\ua8cc뻎ꓐ닒맔\uf7d6귘듚\ufddcꗞ蓠釢諤짦", num));
		}

		// Token: 0x060072D5 RID: 29397 RVA: 0x005D18FC File Offset: 0x005D08FC
		private static bool ᜀ(int A_0, int A_1)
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
			bool flag = true;
			flag &= (A_0 & 1) <= 0;
			return flag & ((A_1 & 1) <= 0);
		}

		// Token: 0x060072D6 RID: 29398 RVA: 0x005D1954 File Offset: 0x005D0954
		private static bool ᜀ(int A_0)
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
			return (A_0 & 1) <= 0;
		}

		// Token: 0x060072D7 RID: 29399 RVA: 0x005D1998 File Offset: 0x005D0998
		internal static PdfRGBColor ᜀ(double A_0, PdfRGBColor A_1, PdfRGBColor A_2, PdfColorSpace A_3)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				PdfRGBColor pdfRGBColor;
				int num5;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_016D:
					float num2 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.Red, (double)A_2.Red);
					float num3 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.Green, (double)A_2.Green);
					float num4 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.Blue, (double)A_2.Blue);
					pdfRGBColor = new PdfRGBColor(num2, num3, num4);
					num5 = 0;
					break;
				}
				default:
					if (false)
					{
					}
					goto IL_0054;
				}
				for (;;)
				{
					IL_0035:
					switch (num5)
					{
					case 0:
						return pdfRGBColor;
					case 1:
						goto IL_0110;
					case 2:
						switch (A_3)
						{
						case PdfColorSpace.RGB:
							goto IL_016D;
						case PdfColorSpace.CMYK:
						{
							float num6 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.C, (double)A_2.C);
							float num7 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.M, (double)A_2.M);
							float num8 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.Y, (double)A_2.Y);
							float num9 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.K, (double)A_2.K);
							pdfRGBColor = new PdfRGBColor(num6, num7, num8, num9);
							num5 = 1;
							continue;
						}
						case PdfColorSpace.GrayScale:
						{
							float num10 = (float)PdfBlendBase.ᜀ(A_0, (double)A_1.Gray, (double)A_2.Gray);
							pdfRGBColor = new PdfRGBColor(num10);
							num5 = 4;
							continue;
						}
						default:
							num5 = 5;
							continue;
						}
						break;
					case 3:
						goto IL_0154;
					case 4:
						goto IL_0143;
					case 5:
						num5 = 3;
						continue;
					}
					goto IL_0054;
				}
				IL_0110:
				IL_0143:
				return pdfRGBColor;
				IL_0154:
				throw new ArgumentException(PdfNamedAction.b("킄\ue986愈ﺊﶌﾎﺐ\ue192\ue194\uf296ﶘ뮚ﺜ\uf09e춠첢키햦覨\ud8aa\uddac캮튰횲", num));
				IL_0054:
				if (true)
				{
				}
				pdfRGBColor = default(PdfRGBColor);
				num5 = 2;
				goto IL_0035;
			}
			}
		}

		// Token: 0x060072D8 RID: 29400 RVA: 0x005D1B80 File Offset: 0x005D0B80
		internal static double ᜀ(double A_0, double A_1, double A_2)
		{
			double num;
			for (;;)
			{
				IL_0040:
				num = 0.0;
				int num2 = 1;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							return num;
						case 1:
							if (A_0 == 0.0)
							{
								num2 = 2;
								continue;
							}
							num2 = 6;
							continue;
						case 2:
							num = A_1;
							num2 = 3;
							continue;
						case 3:
							goto IL_00A2;
						case 4:
							goto IL_0072;
						case 5:
							num = A_2;
							num2 = 4;
							continue;
						case 6:
							if (A_0 == 1.0)
							{
								num2 = 5;
								continue;
							}
							goto IL_00AC;
						}
						goto IL_0040;
					}
					IL_00AC:
					num = A_1 + (A_0 - 0.0) * (A_2 - A_1) / 1.0;
					num2 = 0;
				}
			}
			IL_0072:
			return num;
			IL_00A2:
			if (true)
			{
			}
			return num;
		}

		// Token: 0x060072D9 RID: 29401 RVA: 0x005D1C70 File Offset: 0x005D0C70
		protected Array SetArray(Array array)
		{
			int num = 3;
			int num2 = 5;
			for (;;)
			{
				if (true)
				{
				}
				int length;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F6;
					default:
						goto IL_00B8;
					}
					break;
				case 1:
					if (length != this.Count)
					{
						num2 = 2;
						continue;
					}
					return array;
				case 2:
					goto IL_011F;
				case 3:
					if (length < 0)
					{
						num2 = 0;
						continue;
					}
					num2 = 8;
					continue;
				case 4:
					this.ᜁ = length;
					num2 = 7;
					continue;
				case 6:
					goto IL_0050;
				case 7:
					goto IL_0064;
				case 8:
					if (this.Count <= 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_00F6;
				}
				if (array == null)
				{
					num2 = 6;
					continue;
				}
				length = array.Length;
				num2 = 3;
				continue;
				IL_00F6:
				num2 = 1;
			}
			IL_0050:
			throw new ArgumentNullException(PdfNamedAction.b("\ue080\uf182\uf784\ue686\uf088", num));
			IL_0064:
			return array;
			IL_00B8:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("햀\ueb82\ue084Ꞇ\ue888力ﾌ\uee8e\ue890뎒\uf694\uf696\uf798뮚\uf39c\uf09e햠莢잤슦覨쪪쎬辮풰\udeb2어\udab6삸鮺\udcbc춾돀ꋂ별", num), PdfNamedAction.b("\ue080\uf182\uf784\ue686\uf088", num));
			IL_011F:
			throw new ArgumentException(PdfNamedAction.b("햀\ueb82\ue084Ꞇ\ue888力ﾌ\uee8e\ue890뎒\ue694ﾖ\uf698\uee9a\uf19cﮞ膠슢스햦첨캪趬\ud8ae\ud8b0잲\uddb4鞶視풺좼톾뗀\ue3c2뗄뗆ꛈ믊\ua8cc뷎ꗐ\uaad2", num), PdfNamedAction.b("톀\uec82\uf684\uee86ﶈ\ue28a\ue28c\ue18e\ue290", num));
		}

		// Token: 0x04005E53 RID: 24147
		private float \u25D9\u0086\u00A5\u00A8;

		// Token: 0x04005E54 RID: 24148
		private byte \u2593\u0085\u00A4\u008F;

		// Token: 0x04005E55 RID: 24149
		private long[] \u25D9\u0098\u009D\u00AC;

		// Token: 0x04005E56 RID: 24150
		private const float ᜀ = 1000f;

		// Token: 0x04005E57 RID: 24151
		private int ᜁ;

		// Token: 0x04005E58 RID: 24152
		private float[] \u2460\u00A5\u007F\u00A0;

		// Token: 0x04005E59 RID: 24153
		private float[] ᜂ;
	}
}
