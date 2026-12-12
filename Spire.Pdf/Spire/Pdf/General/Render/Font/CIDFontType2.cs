using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E35 RID: 3637
	public class CIDFontType2 : TTFFont
	{
		// Token: 0x06006BF1 RID: 27633 RVA: 0x0057650C File Offset: 0x0057550C
		internal CIDFontType2(string A_0, spr\u23E2 A_1, PDFFontDescriptor A_2)
		{
			int num = 8;
			base..ctor(A_0, A_1, A_2);
			this.ᜀ = null;
			this.ᜁ = null;
			this.ᜂ = 1000;
			this.ᜃ = 1000;
			this.ᜀ(A_1);
			PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("얅솇캉\udf8b\uf78d\ue38f\ue691\uf193ﮕ톗\uf499瀞\uf19d", num));
			spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(A_1, PdfNamedAction.b("얅솇캉\ud88b\ue18d힏\udb91킓\udb95聯\uea99", num));
			if (spr_u23E != null)
			{
				if (spr_u23E is spr\u1736)
				{
					sprᩏ sprᩏ = (spr_u23E as spr\u1736).ᜅ() as sprᩏ;
					sprᩏ.ᜅ();
					this.ᜄ = sprᩏ.ᜃ();
					return;
				}
				if (spr_u23E is sprᩏ)
				{
					this.ᜄ = (spr_u23E as sprᩏ).ᜃ();
				}
			}
		}

		// Token: 0x06006BF2 RID: 27634 RVA: 0x005765D0 File Offset: 0x005755D0
		private new void ᜀ(spr\u23E2 A_0)
		{
			int num = 2;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u23E2 spr_u23E = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("쑿햁", num));
					int num2 = 36;
					for (;;)
					{
						spr\u23E2 spr_u23E2;
						int num3;
						int num4;
						int num5;
						int num6;
						int num12;
						switch (num2)
						{
						case 0:
							if (this.ᜂ == 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_06C0;
						case 1:
							this.ᜃ = (spr_u23E as spr\u22BC).ᜀ();
							num2 = 5;
							continue;
						case 2:
							if (spr_u23E2 != null)
							{
								num2 = 8;
								continue;
							}
							return;
						case 3:
							goto IL_02B9;
						case 4:
						{
							if (spr_u23E2 is spr\u1736)
							{
								num2 = 55;
								continue;
							}
							spr\u2077 spr_u = spr_u23E2 as spr\u2077;
							num2 = 33;
							continue;
						}
						case 5:
							goto IL_05AE;
						case 6:
							return;
						case 7:
							num3 = -1;
							num2 = 17;
							continue;
						case 8:
						{
							this.ᜁ = new Dictionary<char, float>();
							spr\u2077 spr_u = spr_u23E2 as spr\u2077;
							num3 = 0;
							num4 = 0;
							num5 = 0;
							num6 = 0;
							num2 = 3;
							continue;
						}
						case 9:
						{
							int num7;
							if (num7 > num5)
							{
								num2 = 7;
								continue;
							}
							int num8;
							this.ᜀ[(char)num7] = (float)num8;
							num7++;
							num2 = 24;
							continue;
						}
						case 10:
							goto IL_06FD;
						case 11:
							this.ᜂ = 1000;
							num2 = 52;
							continue;
						case 12:
							goto IL_0664;
						case 13:
						{
							int num9;
							if (num9 > num5)
							{
								num2 = 19;
								continue;
							}
							int num10;
							this.ᜁ[(char)num9] = (float)num10;
							num9++;
							num2 = 37;
							continue;
						}
						case 14:
						{
							spr\u2077 spr_u;
							if (num6 >= spr_u.ᜈ())
							{
								if (true)
								{
								}
								num2 = 6;
								continue;
							}
							num2 = 50;
							continue;
						}
						case 15:
							num3 = -1;
							num2 = 10;
							continue;
						case 16:
							goto IL_0511;
						case 17:
							goto IL_0664;
						case 18:
						{
							if (num3 == 1)
							{
								num2 = 35;
								continue;
							}
							spr\u2077 spr_u;
							int num10 = (spr_u.ᜂ(num6) as spr\u22BC).ᜀ();
							int num9 = num4;
							num2 = 48;
							continue;
						}
						case 19:
							num3 = -1;
							num2 = 34;
							continue;
						case 20:
							num3 = -1;
							num2 = 25;
							continue;
						case 21:
						{
							spr\u2077 spr_u;
							if (spr_u.ᜂ(num6) is spr\u2077)
							{
								num2 = 26;
								continue;
							}
							num5 = (spr_u.ᜂ(num6) as spr\u22BC).ᜀ();
							num2 = 47;
							continue;
						}
						case 22:
							goto IL_0664;
						case 23:
							goto IL_0511;
						case 24:
							goto IL_0718;
						case 25:
							goto IL_0664;
						case 26:
						{
							spr\u2077 spr_u;
							spr\u2077 spr_u2 = spr_u.ᜂ(num6) as spr\u2077;
							int num11 = 0;
							num2 = 23;
							continue;
						}
						case 27:
						{
							spr\u2077 spr_u;
							num4 = (spr_u.ᜂ(num12) as spr\u22BC).ᜀ();
							num2 = 12;
							continue;
						}
						case 28:
							goto IL_02B9;
						case 29:
							goto IL_0604;
						case 30:
							if (num3 == 0)
							{
								num2 = 27;
								continue;
							}
							num2 = 45;
							continue;
						case 31:
							goto IL_037B;
						case 32:
						{
							int num13;
							spr\u2077 spr_u3;
							if (num13 >= spr_u3.ᜈ())
							{
								num2 = 20;
								continue;
							}
							char c = (char)(num13 + num4);
							float num14 = (float)(spr_u3.ᜂ(num13) as spr\u22BC).ᜀ();
							this.ᜀ[c] = num14;
							num13++;
							num2 = 53;
							continue;
						}
						case 33:
							IL_05A9:
							goto IL_037B;
						case 34:
							goto IL_06FD;
						case 35:
							num2 = 21;
							continue;
						case 36:
							if (spr_u23E != null)
							{
								num2 = 44;
								continue;
							}
							goto IL_06C0;
						case 37:
							goto IL_0228;
						case 38:
						{
							spr\u2077 spr_u;
							spr\u2077 spr_u3 = spr_u.ᜂ(num12) as spr\u2077;
							int num13 = 0;
							num2 = 46;
							continue;
						}
						case 39:
							goto IL_06FD;
						case 40:
							num2 = 42;
							continue;
						case 41:
						{
							spr\u2077 spr_u;
							num4 = (spr_u.ᜂ(num6) as spr\u22BC).ᜀ();
							num2 = 39;
							continue;
						}
						case 42:
						{
							spr\u2077 spr_u;
							if (spr_u.ᜂ(num12) is spr\u2077)
							{
								num2 = 38;
								continue;
							}
							num5 = (spr_u.ᜂ(num12) as spr\u22BC).ᜀ();
							num2 = 22;
							continue;
						}
						case 43:
							goto IL_0604;
						case 44:
							this.ᜂ = (spr_u23E as spr\u22BC).ᜀ();
							num2 = 0;
							continue;
						case 45:
						{
							if (num3 == 1)
							{
								num2 = 40;
								continue;
							}
							spr\u2077 spr_u;
							int num8 = (spr_u.ᜂ(num12) as spr\u22BC).ᜀ();
							int num7 = num4;
							num2 = 54;
							continue;
						}
						case 46:
							goto IL_04B9;
						case 47:
							goto IL_06FD;
						case 48:
							goto IL_0228;
						case 49:
						{
							spr\u2077 spr_u;
							if (num12 >= spr_u.ᜈ())
							{
								num2 = 59;
								continue;
							}
							num2 = 30;
							continue;
						}
						case 50:
							if (num3 == 0)
							{
								num2 = 41;
								continue;
							}
							num2 = 18;
							continue;
						case 51:
						{
							spr\u2077 spr_u2;
							int num11;
							if (num11 >= spr_u2.ᜈ())
							{
								num2 = 15;
								continue;
							}
							char c2 = (char)(num11 + num4);
							float num15 = (float)(spr_u2.ᜂ(num11) as spr\u22BC).ᜀ();
							this.ᜁ[c2] = num15;
							num11++;
							num2 = 16;
							continue;
						}
						case 52:
							goto IL_06C0;
						case 53:
							goto IL_04B9;
						case 54:
							goto IL_0718;
						case 55:
						{
							spr\u2077 spr_u = (spr_u23E2 as spr\u1736).ᜅ() as spr\u2077;
							num2 = 31;
							continue;
						}
						case 56:
							this.ᜀ = new Dictionary<char, float>();
							num2 = 4;
							continue;
						case 57:
							if (spr_u23E2 != null)
							{
								num2 = 56;
								continue;
							}
							goto IL_016F;
						case 58:
							if (spr_u23E != null)
							{
								num2 = 1;
								continue;
							}
							goto IL_05AE;
						case 59:
							goto IL_016F;
						}
						break;
						IL_016F:
						spr_u23E = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("쑿햁뚃", num));
						num2 = 58;
						continue;
						IL_0228:
						num2 = 13;
						continue;
						IL_02B9:
						num2 = 14;
						continue;
						IL_037B:
						num12 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_05A9;
						default:
							if (false)
							{
							}
							num2 = 29;
							continue;
						}
						IL_04B9:
						num2 = 32;
						continue;
						IL_0511:
						num2 = 51;
						continue;
						IL_05AE:
						spr_u23E2 = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("흿낁", num));
						num2 = 2;
						continue;
						IL_0604:
						num2 = 49;
						continue;
						IL_0664:
						num3++;
						num12++;
						num2 = 43;
						continue;
						IL_06C0:
						num3 = 0;
						num4 = 0;
						num5 = 0;
						spr_u23E2 = PDFFontViewer.ᜁ(A_0, PdfNamedAction.b("흿", num));
						num2 = 57;
						continue;
						IL_06FD:
						num3++;
						num6++;
						num2 = 28;
						continue;
						IL_0718:
						num2 = 9;
					}
				}
				return;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06006BF3 RID: 27635 RVA: 0x00576D90 File Offset: 0x00575D90
		public new virtual int DefaultWidth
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
		}

		// Token: 0x06006BF4 RID: 27636 RVA: 0x00576DD4 File Offset: 0x00575DD4
		public override float GetWidth(char code, string name)
		{
			float num2;
			for (;;)
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0030;
					case 1:
						if (!this.ᜀ.TryGetValue(code, out num2))
						{
							num = 2;
							continue;
						}
						goto IL_008E;
					case 2:
						goto IL_0058;
					}
					if (this.ᜀ == null)
					{
						num = 0;
					}
					else
					{
						num = 1;
					}
				}
				IL_0058:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_006E;
				}
			}
			IL_0030:
			return 1f;
			IL_006E:
			if (true)
			{
			}
			if (false)
			{
			}
			return 1f;
			IL_008E:
			return num2 / (float)this.DefaultWidth;
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06006BF5 RID: 27637 RVA: 0x00576E78 File Offset: 0x00575E78
		public int DefaultWidthVertical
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
				return this.ᜃ;
			}
		}

		// Token: 0x06006BF6 RID: 27638 RVA: 0x00576EBC File Offset: 0x00575EBC
		public float GetWidthVertical(char code, string name)
		{
			if (this.ᜁ == null)
			{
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
					return 1f;
				}
			}
			float num = this.ᜁ[code];
			return num / (float)this.DefaultWidth;
		}

		// Token: 0x06006BF7 RID: 27639 RVA: 0x00576F20 File Offset: 0x00575F20
		[MethodImpl(MethodImplOptions.Synchronized)]
		protected internal override GraphicsPath GetOutline(char src, float width)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0067:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_0038;
			}
			for (;;)
			{
				IL_001E:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0058;
				case 1:
					goto IL_0079;
				case 2:
					if (this.ᜄ != null)
					{
						num = 0;
						continue;
					}
					goto IL_007B;
				}
				goto IL_0038;
			}
			IL_0058:
			int num2 = (int)this.ᜄ[num2 * 2 + 1];
			goto IL_0067;
			IL_0079:
			IL_007B:
			return base.GetOutline(num2, width);
			IL_0038:
			num2 = (int)(src & char.MaxValue);
			num = 2;
			goto IL_001E;
		}

		// Token: 0x06006BF8 RID: 27640 RVA: 0x00576FB0 File Offset: 0x00575FB0
		internal new int ᜀ(char A_0)
		{
			int num;
			for (;;)
			{
				num = (int)(A_0 & char.MaxValue);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜄ != null)
						{
							num2 = 5;
							continue;
						}
						num2 = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (this.ᜀ != null)
							{
								num2 = 2;
								continue;
							}
							break;
						}
						num = this.ᜁ.ᜁ(FontSupport.GetName((int)A_0));
						num2 = 6;
						continue;
					case 2:
						num = (int)A_0;
						num2 = 3;
						continue;
					case 3:
						return num;
					case 4:
						return num;
					case 5:
						if (true)
						{
						}
						num = (int)this.ᜄ[num * 2 + 1];
						num2 = 4;
						continue;
					case 6:
						return num;
					}
					break;
				}
			}
			return num;
		}

		// Token: 0x04005688 RID: 22152
		private new IDictionary<char, float> ᜀ;

		// Token: 0x04005689 RID: 22153
		private new IDictionary<char, float> ᜁ;

		// Token: 0x0400568A RID: 22154
		private int ᜂ;

		// Token: 0x0400568B RID: 22155
		private int[] \u25D8\u00A6\u0085\u0094;

		// Token: 0x0400568C RID: 22156
		private string \u2460\u00AB\u0096\u009F;

		// Token: 0x0400568D RID: 22157
		private long[] \u25D8\u00A6\u00AD\u0082;

		// Token: 0x0400568E RID: 22158
		private int ᜃ;

		// Token: 0x0400568F RID: 22159
		private byte[] \u2460\u00A8\u008C\u0097;

		// Token: 0x04005690 RID: 22160
		private int \u2609\u0095\u00AD\u0092;

		// Token: 0x04005691 RID: 22161
		private byte[] ᜄ;
	}
}
