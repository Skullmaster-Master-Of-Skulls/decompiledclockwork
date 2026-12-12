using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E37 RID: 3639
	public class Type1CFont : OutlineFont
	{
		// Token: 0x06006BFF RID: 27647 RVA: 0x0057B5D8 File Offset: 0x0057A5D8
		internal Type1CFont(string A_0, spr\u23E2 A_1, PDFFontDescriptor A_2)
			: base(A_0, A_1, A_2)
		{
			this.ᜀ = new string[256];
			this.ᜅ = new float[100];
			this.ᜆ = 0;
			this.ᜉ = new int[256];
			this.ᜋ = new Matrix(0.001f, 0f, 0f, -0.001f, 0f, 0f);
			if (base.Descriptor != null)
			{
				RectangleF fontBBox = base.Descriptor.FontBBox;
				this.ᜋ.Translate(0f, -base.Descriptor.FontBBox.Height);
			}
			this.\u1712 = 2;
			this.\u1713 = new float[32];
			this.\u1714 = 0;
			this.\u1715 = 0;
			this.\u1716 = 0;
			this.\u1717 = 0;
			this.\u1718 = 0;
			this.\u1719 = 0;
			this.\u171A = 0;
			this.\u171B = 0;
			this.\u171C = 0;
			this.\u171D = 1;
			spr\u23E2 spr_u23E = A_2.FontFile3;
			((spr_u23E as spr\u1736).ᜅ() as sprᩏ).ᜅ();
			this.ᜁ = ((spr_u23E as spr\u1736).ᜅ() as sprᩏ).ᜃ();
			this.ᜂ = PDFFontViewer.ᜀ(this.ᜁ);
			this.ᜃ = 0;
			this.ᜀ();
		}

		// Token: 0x06006C00 RID: 27648 RVA: 0x0057B738 File Offset: 0x0057A738
		private int ᜁ(bool A_0)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				for (;;)
				{
					this.ᜌ = (int)(this.ᜁ[this.ᜃ++] & byte.MaxValue);
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.ᜌ < 251)
							{
								num2 = 4;
								continue;
							}
							num2 = 12;
							continue;
						case 1:
							if (!A_0)
							{
								num2 = 6;
								continue;
							}
							goto IL_03A9;
						case 2:
							goto IL_023E;
						case 3:
							if (this.ᜌ == 30)
							{
								num2 = 18;
								continue;
							}
							goto IL_0183;
						case 4:
							goto IL_00EB;
						case 5:
							if (this.ᜌ == 28)
							{
								num2 = 21;
								continue;
							}
							num2 = 10;
							continue;
						case 6:
							goto IL_038F;
						case 7:
							num2 = 1;
							continue;
						case 8:
							if (!A_0)
							{
								num2 = 15;
								continue;
							}
							goto IL_0183;
						case 9:
							goto IL_03CE;
						case 10:
							if (this.ᜌ == 29)
							{
								num2 = 7;
								continue;
							}
							goto IL_03A9;
						case 11:
							goto IL_0176;
						case 12:
							if (this.ᜌ < 255)
							{
								num2 = 11;
								continue;
							}
							num2 = 14;
							continue;
						case 13:
							if (this.ᜌ < 32)
							{
								num2 = 2;
								continue;
							}
							num2 = 16;
							continue;
						case 14:
							if (!A_0)
							{
								num2 = 20;
								continue;
							}
							goto IL_0487;
						case 15:
							goto IL_036F;
						case 16:
							if (this.ᜌ < 247)
							{
								num2 = 19;
								continue;
							}
							num2 = 0;
							continue;
						case 17:
							if (this.ᜌ == 12)
							{
								num2 = 9;
								continue;
							}
							num2 = 13;
							continue;
						case 18:
							num2 = 8;
							continue;
						case 19:
							goto IL_0445;
						case 20:
							goto IL_01EE;
						case 21:
							goto IL_01A8;
						}
						break;
						IL_0183:
						num2 = 5;
						continue;
						IL_03A9:
						num2 = 17;
					}
				}
				IL_00EB:
				this.ᜌ = (this.ᜌ - 247) * 256 + (int)(this.ᜁ[this.ᜃ++] & byte.MaxValue) + 108;
				return this.ᜎ = Type1CFont.ᜐ;
				IL_0176:
				if (true)
				{
				}
				this.ᜌ = -(this.ᜌ - 251) * 256 - (int)(this.ᜁ[this.ᜃ++] & byte.MaxValue) - 108;
				return this.ᜎ = Type1CFont.ᜐ;
				IL_01A8:
				sbyte b = (sbyte)this.ᜁ[this.ᜃ];
				sbyte b2 = (sbyte)this.ᜁ[this.ᜃ + 1];
				this.ᜌ = ((int)b << 8) + ((int)b2 & 255);
				this.ᜃ += 2;
				return this.ᜎ = Type1CFont.ᜐ;
				IL_01EE:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_02CF:
					this.ᜌ = ((int)(this.ᜁ[this.ᜃ] & byte.MaxValue) << 24) | ((int)(this.ᜁ[this.ᜃ + 1] & byte.MaxValue) << 16) | ((int)(this.ᜁ[this.ᜃ + 2] & byte.MaxValue) << 8) | (int)(this.ᜁ[this.ᜃ + 3] & byte.MaxValue);
					this.ᜃ += 4;
					return this.ᜎ = Type1CFont.ᜐ;
				default:
					if (false)
					{
					}
					throw new Exception(PdfNamedAction.b("춉\ue38b揄낏\uf391뒓꒕궗꾙벛ﶝ쾟욡솣蚥\udfa7슩얫슭햯銱욳펵\ud9b7\udeb9햻킽ꞿ\ue2c1ꃃ꿅ꯇ뻉", num));
				}
				IL_023E:
				return this.ᜎ = Type1CFont.ᜏ;
				IL_036F:
				this.ReadFNum();
				return this.ᜎ = Type1CFont.ᜑ;
				IL_038F:
				goto IL_02CF;
				IL_03CE:
				this.ᜌ = 1000 + (int)(this.ᜁ[this.ᜃ++] & byte.MaxValue);
				return this.ᜎ = Type1CFont.ᜏ;
				IL_0445:
				this.ᜌ -= 139;
				return this.ᜎ = Type1CFont.ᜐ;
				IL_0487:
				this.ᜍ = (float)(((int)(this.ᜁ[this.ᜃ] & byte.MaxValue) << 24) | ((int)(this.ᜁ[this.ᜃ + 1] & byte.MaxValue) << 16) | ((int)(this.ᜁ[this.ᜃ + 2] & byte.MaxValue) << 8) | (int)(this.ᜁ[this.ᜃ + 3] & byte.MaxValue)) / 65536f;
				this.ᜃ += 4;
				return this.ᜎ = Type1CFont.ᜑ;
			}
			}
		}

		// Token: 0x06006C01 RID: 27649 RVA: 0x0057BC54 File Offset: 0x0057AC54
		public void ReadFNum()
		{
			switch (0)
			{
			default:
			{
				float num;
				bool flag;
				int num2;
				int num3;
				for (;;)
				{
					num = 0f;
					flag = false;
					num2 = 0;
					num3 = 0;
					float num4 = 1f;
					byte b = this.ᜁ[this.ᜃ++];
					int num5 = 12;
					for (;;)
					{
						int num6;
						switch (num5)
						{
						case 0:
							goto IL_01E5;
						case 1:
							num = num * 10f + (float)num6;
							num5 = 22;
							continue;
						case 2:
							if (num6 == 12)
							{
								num5 = 13;
								continue;
							}
							num5 = 5;
							continue;
						case 3:
							if (num6 == 10)
							{
								num5 = 14;
								continue;
							}
							num5 = 25;
							continue;
						case 4:
							b = this.ᜁ[this.ᜃ++];
							num5 = 21;
							continue;
						case 5:
							if (num6 == 14)
							{
								num5 = 24;
								continue;
							}
							num5 = 17;
							continue;
						case 6:
							goto IL_01E5;
						case 7:
							if (num4 == 1f)
							{
								num5 = 1;
								continue;
							}
							num += (float)num6 * num4;
							num4 /= 10f;
							num5 = 15;
							continue;
						case 8:
							if (num2 != 0)
							{
								num5 = 16;
								continue;
							}
							num5 = 7;
							continue;
						case 9:
							if (b == 221)
							{
								num5 = 4;
								continue;
							}
							goto IL_0199;
						case 10:
							goto IL_01E5;
						case 11:
							if (num6 < 10)
							{
								num5 = 19;
								continue;
							}
							num5 = 3;
							continue;
						case 12:
							goto IL_01E5;
						case 13:
							num2 = -1;
							num5 = 20;
							continue;
						case 14:
							num4 = 0.1f;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01AC;
							default:
								if (false)
								{
								}
								num5 = 10;
								continue;
							}
							break;
						case 15:
							goto IL_01E5;
						case 16:
							num3 = num3 * 10 + num6;
							num5 = 18;
							continue;
						case 17:
							goto IL_0155;
						case 18:
							goto IL_01E5;
						case 19:
							num5 = 8;
							continue;
						case 20:
							goto IL_01E5;
						case 21:
							goto IL_0199;
						case 22:
							goto IL_01E5;
						case 23:
							num2 = 1;
							num5 = 0;
							continue;
						case 24:
							flag = true;
							num5 = 6;
							continue;
						case 25:
							if (num6 == 11)
							{
								num5 = 23;
								continue;
							}
							num5 = 2;
							continue;
						}
						break;
						IL_01AC:
						num5 = 11;
						continue;
						IL_0199:
						num6 = (b >> 4) & 15;
						b = (byte)(((int)b << 4) | 13);
						goto IL_01AC;
						IL_01E5:
						num5 = 9;
					}
				}
				IL_0155:
				if (true)
				{
				}
				this.ᜍ = (float)(flag ? (-1) : 1) * num * (float)Math.Pow(10.0, (double)(num3 * num2));
				return;
			}
			}
		}

		// Token: 0x06006C02 RID: 27650 RVA: 0x0057BF90 File Offset: 0x0057AF90
		private int ᜃ(int A_0)
		{
			int num;
			for (;;)
			{
				IL_0018:
				num = 0;
				int num2 = 0;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0018;
						}
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_0026;
					case 1:
						goto IL_0026;
					case 2:
						return num;
					case 3:
						if (num2 >= A_0)
						{
							num3 = 2;
							continue;
						}
						num = (num << 8) | (int)(this.ᜁ[this.ᜃ++] & byte.MaxValue);
						num2++;
						num3 = 0;
						continue;
					}
					break;
					IL_0026:
					num3 = 3;
				}
			}
			return num;
		}

		// Token: 0x06006C03 RID: 27651 RVA: 0x0057C03C File Offset: 0x0057B03C
		private int ᜁ()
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
			return (int)(this.ᜁ[this.ᜃ++] & byte.MaxValue);
		}

		// Token: 0x06006C04 RID: 27652 RVA: 0x0057C098 File Offset: 0x0057B098
		public int GetIndexSize(int loc)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2;
				int num3;
				int num5;
				for (;;)
				{
					num2 = this.ᜃ;
					this.ᜃ = loc;
					num3 = this.ᜃ(2);
					int num4 = 4;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							num4 = 2;
							continue;
						case 1:
							goto IL_0089;
						case 2:
							if (num5 > 4)
							{
								num4 = 1;
								continue;
							}
							goto IL_0103;
						case 3:
							if (num5 >= 1)
							{
								if (true)
								{
								}
								num4 = 0;
								continue;
							}
							goto IL_00D6;
						case 4:
							if (num3 <= 0)
							{
								num4 = 5;
								continue;
							}
							num5 = this.ᜁ();
							num4 = 3;
							continue;
						case 5:
							goto IL_0064;
						}
						break;
					}
				}
				IL_0064:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D6:
					throw new Exception(PdfNamedAction.b("쒊\ueb8c\ue98e\ue290朗\uef94\uf296ꎘ뮚", num) + num5 + PdfNamedAction.b("\ua78a권\ue28e\ue490\ue092\ue194랖ﮘﺚ붜\uf69e쾠莢\ud7a4욦잨첪좬辮肰麲膴馶", num));
				default:
					if (false)
					{
					}
					return 2;
				}
				IL_0089:
				goto IL_00D6;
				IL_0103:
				this.ᜃ += num3 * num5;
				int num6 = this.ᜃ(num5);
				this.ᜃ = num2;
				return 2 + (num3 + 1) * num5 + num6;
			}
			}
		}

		// Token: 0x06006C05 RID: 27653 RVA: 0x0057C1D0 File Offset: 0x0057B1D0
		public int GetTableLength(int loc)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num = this.ᜃ;
				this.ᜃ = loc;
				int num2 = this.ᜃ(2);
				if (num2 > 0)
				{
					this.ᜃ = num;
					return num2;
				}
				break;
			}
			}
			return 2;
		}

		// Token: 0x06006C06 RID: 27654 RVA: 0x0057C234 File Offset: 0x0057B234
		internal Type1CFont.ᜀ ᜁ(int A_0, int A_1)
		{
			int num = 2;
			int num4;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
				{
					int num2;
					int num3;
					for (;;)
					{
						num2 = this.ᜃ;
						this.ᜃ = A_0;
						num3 = this.ᜃ(2);
						num4 = this.ᜁ();
						int num5 = 1;
						for (;;)
						{
							if (true)
							{
							}
							switch (num5)
							{
							case 0:
								goto IL_00DC;
							case 1:
								if (num4 >= 1)
								{
									num5 = 2;
									continue;
								}
								goto IL_0093;
							case 2:
								num5 = 3;
								continue;
							case 3:
								if (num4 > 4)
								{
									num5 = 0;
									continue;
								}
								goto IL_00DE;
							}
							break;
						}
					}
					IL_00DC:
					break;
					IL_00DE:
					this.ᜃ += num4 * A_1;
					int num6 = this.ᜃ(num4);
					Type1CFont.ᜀ ᜀ = new Type1CFont.ᜀ(num6 + 2 + A_0 + num4 * (num3 + 1), this.ᜃ(num4) - num6);
					this.ᜃ = num2;
					return ᜀ;
				}
				}
				break;
			}
			IL_0093:
			throw new Exception(PdfNamedAction.b("콿\ue481\ue283\uf585\ue187\uf089\ue98b뒍낏", num) + num4 + PdfNamedAction.b("걿ꊁ\ue983\uf385ﮇﺉ겋\uec8d\uf58f늑ﶓ\uf895뢗\ue899ﶛ\uf09d잟잡蒣鞥薧麩芫", num));
		}

		// Token: 0x06006C07 RID: 27655 RVA: 0x0057C35C File Offset: 0x0057B35C
		private void ᜀ(Type1CFont.ᜀ A_0)
		{
			for (;;)
			{
				this.ᜃ = A_0.ᜀ();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0257;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0182;
						default:
							if (false)
							{
							}
							this.\u171A = this.\u1717 + (int)this.ᜅ[0];
							this.\u171C = this.Calcoffset(this.\u171A);
							num = 19;
							continue;
						}
						break;
					case 2:
					{
						int num2;
						if (num2 == 1007)
						{
							num = 6;
							continue;
						}
						num = 4;
						continue;
					}
					case 3:
					{
						int num2;
						if (num2 == 16)
						{
							num = 26;
							continue;
						}
						num = 17;
						continue;
					}
					case 4:
					{
						int num2;
						if (num2 == 15)
						{
							num = 24;
							continue;
						}
						num = 3;
						continue;
					}
					case 5:
						goto IL_0170;
					case 6:
						num = 13;
						continue;
					case 7:
						if (base.Descriptor != null)
						{
							num = 28;
							continue;
						}
						goto IL_0170;
					case 8:
						return;
					case 9:
						this.\u1718 = (int)this.ᜅ[0];
						this.\u1717 = (int)this.ᜅ[1];
						num = 16;
						continue;
					case 10:
					{
						if (this.ᜃ >= A_0.ᜃ())
						{
							num = 8;
							continue;
						}
						int num2 = this.ᜀ(false);
						num = 18;
						continue;
					}
					case 11:
						if (true)
						{
						}
						goto IL_0170;
					case 12:
					{
						int num2;
						if (num2 == 19)
						{
							num = 1;
							continue;
						}
						goto IL_0170;
					}
					case 13:
						if (this.ᜆ == 4)
						{
							num = 29;
							continue;
						}
						this.ᜋ = new Matrix(this.ᜅ[0], this.ᜅ[1], this.ᜅ[2], -this.ᜅ[3], this.ᜅ[4], this.ᜅ[5]);
						num = 7;
						continue;
					case 14:
						this.\u1716 = (int)this.ᜅ[0];
						num = 27;
						continue;
					case 15:
						goto IL_0170;
					case 16:
						goto IL_0170;
					case 17:
					{
						int num2;
						if (num2 == 17)
						{
							num = 14;
							continue;
						}
						num = 25;
						continue;
					}
					case 18:
					{
						int num2;
						if (num2 == 1006)
						{
							num = 23;
							continue;
						}
						num = 2;
						continue;
					}
					case 19:
						goto IL_0170;
					case 20:
						if (base.Descriptor != null)
						{
							num = 31;
							continue;
						}
						goto IL_0170;
					case 21:
						goto IL_0170;
					case 22:
						goto IL_0170;
					case 23:
						this.\u1712 = (int)this.ᜅ[0];
						num = 15;
						continue;
					case 24:
						this.\u1714 = (int)this.ᜅ[0];
						num = 22;
						continue;
					case 25:
					{
						int num2;
						if (num2 == 18)
						{
							num = 9;
							continue;
						}
						num = 12;
						continue;
					}
					case 26:
						this.\u1715 = (int)this.ᜅ[0];
						num = 5;
						continue;
					case 27:
						goto IL_0170;
					case 28:
					{
						RectangleF fontBBox = base.Descriptor.FontBBox;
						this.ᜋ.Translate(0f, -base.Descriptor.FontBBox.Height * 2f);
						num = 11;
						continue;
					}
					case 29:
						this.ᜋ = new Matrix(this.ᜅ[0], this.ᜅ[1], this.ᜅ[2], -this.ᜅ[3], 0f, 0f);
						num = 20;
						continue;
					case 30:
						goto IL_0182;
					case 31:
					{
						RectangleF fontBBox2 = base.Descriptor.FontBBox;
						this.ᜋ.Translate(0f, -base.Descriptor.FontBBox.Height);
						num = 21;
						continue;
					}
					}
					break;
					IL_0170:
					this.ᜆ = 0;
					num = 30;
					continue;
					IL_0257:
					num = 10;
					continue;
					IL_0182:
					goto IL_0257;
				}
			}
		}

		// Token: 0x06006C08 RID: 27656 RVA: 0x0057C7CC File Offset: 0x0057B7CC
		private int ᜀ(bool A_0)
		{
			for (;;)
			{
				for (;;)
				{
					int num = this.ᜁ(A_0);
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜅ[this.ᜆ++] = ((num == Type1CFont.ᜐ) ? ((float)this.ᜌ) : this.ᜍ);
							num2 = 2;
							continue;
						case 1:
							if (true)
							{
							}
							if (num == Type1CFont.ᜏ)
							{
								num2 = 3;
								continue;
							}
							num2 = 0;
							continue;
						case 3:
							goto IL_0040;
						}
						break;
					}
				}
				continue;
				IL_0040:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0058;
				}
			}
			IL_0058:
			if (false)
			{
			}
			return this.ᜌ;
		}

		// Token: 0x06006C09 RID: 27657 RVA: 0x0057C894 File Offset: 0x0057B894
		private void ᜂ(int A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
					{
						int num2;
						int num3;
						if (num2 >= num3 + 1)
						{
							num = 0;
							continue;
						}
						int num4 = this.ᜁ() & 255;
						this.ᜉ[num4] = num2;
						num2++;
						num = 5;
						continue;
					}
					case 3:
						goto IL_00E7;
					case 4:
						goto IL_016D;
					case 5:
						goto IL_0172;
					case 6:
					{
						int num5;
						int num6;
						int num7;
						if (num5 >= num6 + num7 + 1)
						{
							num = 15;
							continue;
						}
						int num8;
						this.ᜉ[num5] = num8++;
						num5++;
						if (true)
						{
						}
						num = 3;
						continue;
					}
					case 7:
					{
						int num9;
						int num10;
						if (num9 >= num10)
						{
							num = 4;
							continue;
						}
						int num6 = this.ᜁ();
						int num7 = this.ᜁ();
						int num5 = num6;
						num = 17;
						continue;
					}
					case 8:
						goto IL_014C;
					case 9:
						goto IL_0172;
					case 10:
					{
						int num11;
						if ((num11 & 127) == 0)
						{
							num = 13;
							continue;
						}
						num = 14;
						continue;
					}
					case 11:
					{
						int num10 = this.ᜁ();
						int num8 = 1;
						int num9 = 0;
						num = 8;
						continue;
					}
					case 12:
						goto IL_014C;
					case 13:
					{
						int num3 = this.ᜁ();
						int num2 = 1;
						num = 9;
						continue;
					}
					case 14:
					{
						int num11;
						if ((num11 & 127) == 1)
						{
							num = 11;
							continue;
						}
						return;
					}
					case 15:
					{
						int num9;
						num9++;
						num = 12;
						continue;
					}
					case 16:
						goto IL_007F;
					case 17:
						goto IL_00E7;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00E0;
						}
						break;
					case 19:
					{
						if (A_0 == 1)
						{
							num = 18;
							continue;
						}
						this.ᜃ = A_0;
						int num11 = this.ᜁ();
						num = 10;
						continue;
					}
					}
					if (A_0 == 0)
					{
						num = 16;
						continue;
					}
					num = 19;
					continue;
					IL_00E7:
					num = 6;
					continue;
					IL_014C:
					num = 7;
					continue;
					IL_0172:
					num = 2;
				}
				IL_007F:
				Array.Copy(FontSupport.standardEncoding, 0, this.ᜉ, 0, FontSupport.standardEncoding.Length);
				return;
				IL_00E0:
				if (false)
				{
				}
				return;
				IL_016D:
				return;
			}
			}
		}

		// Token: 0x06006C0A RID: 27658 RVA: 0x0057CB1C File Offset: 0x0057BB1C
		private void ᜁ(int A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 24;
				for (;;)
				{
					int num9;
					int num10;
					int num12;
					switch (num)
					{
					case 0:
						goto IL_0123;
					case 1:
					{
						this.ᜈ = new int[229];
						int num2 = 0;
						num = 0;
						continue;
					}
					case 2:
					{
						int num3;
						if (num3 == 1)
						{
							num = 20;
							continue;
						}
						num = 11;
						continue;
					}
					case 3:
						goto IL_014E;
					case 4:
					{
						int num4;
						if (num4 >= this.\u171D)
						{
							num = 18;
							continue;
						}
						int num5 = this.ᜃ(2);
						int num6 = this.ᜃ(2) + 1;
						int num7 = 0;
						num = 29;
						continue;
					}
					case 5:
						goto IL_0207;
					case 6:
					{
						int num4 = 1;
						num = 26;
						continue;
					}
					case 7:
					{
						int num8 = 1;
						num = 31;
						continue;
					}
					case 8:
						goto IL_0123;
					case 9:
						if (A_0 == 1)
						{
							num = 32;
							continue;
						}
						num = 14;
						continue;
					case 10:
						return;
					case 11:
					{
						int num3;
						if (num3 == 2)
						{
							num = 6;
							continue;
						}
						return;
					}
					case 12:
						goto IL_00CA;
					case 13:
					{
						if (num9 >= this.\u171D)
						{
							num = 19;
							continue;
						}
						num10 = this.ᜃ(2);
						int num11 = this.ᜁ() + 1;
						num12 = 0;
						num = 3;
						continue;
					}
					case 14:
						if (A_0 == 2)
						{
							num = 21;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03E4;
						default:
						{
							if (false)
							{
							}
							this.ᜈ = new int[this.\u171D];
							this.ᜈ[0] = 0;
							this.ᜃ = A_0;
							int num3 = this.ᜁ();
							num = 28;
							continue;
						}
						}
						break;
					case 15:
						goto IL_00CA;
					case 16:
					{
						int num11;
						if (num12 >= num11)
						{
							num = 12;
							continue;
						}
						goto IL_03E4;
					}
					case 17:
						goto IL_014E;
					case 18:
						goto IL_0229;
					case 19:
						return;
					case 20:
						num9 = 1;
						num = 15;
						continue;
					case 21:
						goto IL_01DA;
					case 22:
						return;
					case 23:
						goto IL_031F;
					case 25:
						goto IL_0174;
					case 26:
						goto IL_0207;
					case 27:
					{
						int num6;
						int num7;
						if (num7 >= num6)
						{
							num = 5;
							continue;
						}
						int num4;
						int num5;
						this.ᜈ[num4++] = num5++;
						num7++;
						num = 25;
						continue;
					}
					case 28:
					{
						int num3;
						if (num3 == 0)
						{
							num = 7;
							continue;
						}
						num = 2;
						continue;
					}
					case 29:
						goto IL_0174;
					case 30:
					{
						int num8;
						if (num8 >= this.\u171D)
						{
							num = 10;
							continue;
						}
						this.ᜈ[num8] = this.ᜃ(2);
						num8++;
						num = 23;
						continue;
					}
					case 31:
						goto IL_031F;
					case 32:
						goto IL_0283;
					case 33:
					{
						int num2;
						if (num2 >= this.ᜈ.Length)
						{
							num = 22;
							continue;
						}
						this.ᜈ[num2] = num2;
						num2++;
						num = 8;
						continue;
					}
					}
					if (A_0 == 0)
					{
						if (true)
						{
						}
						num = 1;
						continue;
					}
					num = 9;
					continue;
					IL_00CA:
					num = 13;
					continue;
					IL_0123:
					num = 33;
					continue;
					IL_014E:
					num = 16;
					continue;
					IL_0174:
					num = 27;
					continue;
					IL_0207:
					num = 4;
					continue;
					IL_031F:
					num = 30;
					continue;
					IL_03E4:
					this.ᜈ[num9++] = num10++;
					num12++;
					num = 17;
				}
				return;
				IL_01DA:
				this.ᜈ = FontSupport.type1CExpertSubCharset;
				return;
				IL_0229:
				return;
				IL_0283:
				this.ᜈ = FontSupport.type1CExpertCharset;
				return;
			}
			}
		}

		// Token: 0x06006C0B RID: 27659 RVA: 0x0057CF38 File Offset: 0x0057BF38
		private void ᜀ(int A_0)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0091:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					goto IL_004D;
				}
				break;
			}
			int num2;
			int num3;
			string text;
			for (;;)
			{
				IL_0036:
				switch (num)
				{
				case 0:
					goto IL_0084;
				case 1:
					goto IL_0084;
				case 2:
					return;
				case 3:
				{
					if (num2 >= num3)
					{
						goto IL_0091;
					}
					Type1CFont.ᜀ ᜀ = this.ᜁ(A_0, num2);
					this.ᜇ[num2] = text.Substring(ᜀ.ᜀ(), ᜀ.ᜂ());
					num2++;
					num = 1;
					continue;
				}
				}
				goto IL_004D;
				IL_0084:
				num = 3;
			}
			return;
			IL_004D:
			if (true)
			{
			}
			this.ᜃ = A_0;
			num3 = this.ᜃ(2);
			this.ᜇ = new string[num3];
			text = this.ᜂ;
			num2 = 0;
			num = 0;
			goto IL_0036;
		}

		// Token: 0x06006C0C RID: 27660 RVA: 0x0057D018 File Offset: 0x0057C018
		private void ᜀ()
		{
			int num = 5;
			int num3;
			int num4;
			for (;;)
			{
				this.ᜁ();
				this.ᜁ();
				int num2 = this.ᜁ();
				this.ᜁ();
				num3 = num2;
				num4 = num3 + this.GetIndexSize(num3);
				int num5 = num4 + this.GetIndexSize(num4);
				this.\u1719 = num5 + this.GetIndexSize(num5);
				this.\u171B = this.Calcoffset(this.\u1719);
				this.ᜀ(num5);
				this.ᜃ = num4;
				if (this.ᜃ(2) != 1)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_00B2;
				}
			}
			if (true)
			{
			}
			throw new Exception(PdfNamedAction.b("캂\uea84\uf586\uec88ꮊ歷\ue78e\uf090ﶒ떔\uf896\uf798ﺚ붜咽캠춢톤螦삨얪趬\udbae\ud9b0\udab2운鞶\udfb8튺톼\udabe\ue0c0", num));
			IL_00B2:
			if (false)
			{
			}
			Type1CFont.ᜀ ᜀ = this.ᜁ(num3, 0);
			this.ᜊ = this.ᜂ.Substring(ᜀ.ᜀ(), ᜀ.ᜂ());
			this.ᜀ(this.ᜁ(num4, 0));
			this.ᜀ(new Type1CFont.ᜀ(this.\u1717, this.\u1718));
			this.ᜃ = this.\u1716;
			this.\u171D = this.ᜃ(2);
			this.ᜁ(this.\u1714);
			this.ᜂ(this.\u1715);
		}

		// Token: 0x06006C0D RID: 27661 RVA: 0x0057D15C File Offset: 0x0057C15C
		internal int ᜂ(string A_0)
		{
			int num;
			for (;;)
			{
				num = FontSupport.FindName(A_0, FontSupport.stdNames);
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num == -1)
						{
							num2 = 4;
							continue;
						}
						return num;
					case 1:
						goto IL_0072;
					case 2:
						return num;
					case 3:
						goto IL_0095;
					case 4:
						num = 0;
						num2 = 2;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0095;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (num == -1)
							{
								num2 = 3;
								continue;
							}
							goto IL_0072;
						}
						break;
					}
					break;
					IL_0072:
					num2 = 0;
					continue;
					IL_0095:
					num = FontSupport.FindName(A_0, this.ᜇ) + FontSupport.stdNames.Length;
					num2 = 1;
				}
			}
			return num;
		}

		// Token: 0x06006C0E RID: 27662 RVA: 0x0057D224 File Offset: 0x0057C224
		private string ᜀ(string A_0)
		{
			int num = 15;
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 0;
				int num3 = 5;
				for (;;)
				{
					char c;
					switch (num3)
					{
					case 0:
						if (num2 >= A_0.Length)
						{
							num3 = 6;
							continue;
						}
						c = A_0[num2];
						num3 = 3;
						continue;
					case 1:
						goto IL_0061;
					case 2:
						stringBuilder.Append(c);
						num3 = 9;
						continue;
					case 3:
						if (c >= ' ')
						{
							if (true)
							{
							}
							num3 = 4;
							continue;
						}
						goto IL_00FF;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0061;
						default:
							if (false)
							{
							}
							num3 = 7;
							continue;
						}
						break;
					case 5:
						goto IL_009F;
					case 6:
						goto IL_00BE;
					case 7:
						if (c < '\u0080')
						{
							num3 = 2;
							continue;
						}
						goto IL_00FF;
					case 8:
						goto IL_004B;
					case 9:
						goto IL_004B;
					}
					break;
					IL_004B:
					num2++;
					num3 = 1;
					continue;
					IL_009F:
					num3 = 0;
					continue;
					IL_0061:
					goto IL_009F;
					IL_00FF:
					stringBuilder.Append(PdfNamedAction.b("놌", num) + (int)c + PdfNamedAction.b("뎌", num));
					num3 = 8;
				}
			}
			IL_00BE:
			return stringBuilder.ToString();
		}

		// Token: 0x06006C0F RID: 27663 RVA: 0x0057D374 File Offset: 0x0057C374
		public int Calcoffset(int bs)
		{
			for (;;)
			{
				int tableLength = this.GetTableLength(bs);
				int num = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						if (tableLength < 33900)
						{
							num = 1;
							continue;
						}
						return 32768;
					case 1:
						return 1131;
					case 2:
						return 107;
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
							if (tableLength < 1240)
							{
								num = 2;
								continue;
							}
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
			}
			return 107;
		}

		// Token: 0x06006C10 RID: 27664 RVA: 0x0057D414 File Offset: 0x0057C414
		public string GetSID(int id)
		{
			while (id >= FontSupport.stdNames.Length)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				id -= FontSupport.stdNames.Length;
				return this.ᜇ[id];
			}
			return FontSupport.stdNames[id];
		}

		// Token: 0x06006C11 RID: 27665 RVA: 0x0057D478 File Offset: 0x0057C478
		private void ᜀ(float A_0, float A_1, char A_2, char A_3, GraphicsPath A_4)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					GraphicsPath outline = this.GetOutline(A_2, this.GetWidth(A_2, null));
					float width = outline.GetBounds().Width;
					int num = 3;
					for (;;)
					{
						GraphicsPath graphicsPath;
						float width3;
						switch (num)
						{
						case 0:
							goto IL_0064;
						case 1:
							goto IL_015E;
						case 2:
						{
							RectangleF bounds;
							if (bounds.Width == 0f)
							{
								num = 5;
								continue;
							}
							goto IL_0064;
						}
						case 3:
						{
							try
							{
								Matrix matrix = this.ᜋ.Clone();
								matrix.Invert();
								outline.Transform(matrix);
								goto IL_01BB;
							}
							catch (Exception)
							{
								goto IL_01BB;
							}
							goto Block_3;
							IL_01BB:
							float width2 = this.GetWidth(A_3, null);
							graphicsPath = this.GetOutline(A_3, width2);
							RectangleF bounds = graphicsPath.GetBounds();
							num = 2;
							continue;
						}
						case 4:
							return;
						case 5:
						{
							string name = FontSupport.GetName((int)A_3);
							float width2;
							graphicsPath = this.GetOutline(name, width2);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00B8;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						case 6:
							goto IL_0134;
						case 7:
							if (true)
							{
							}
							if (width3 > 0f)
							{
								num = 1;
								continue;
							}
							return;
						}
						break;
						IL_00B8:
						num = 6;
						continue;
						IL_0064:
						width3 = graphicsPath.GetBounds().Width;
						float num2 = 1.2f;
						float num3 = (width - width3) / 2f * num2;
						Matrix matrix2 = new Matrix();
						matrix2.Translate(-A_0 / 1000f, -A_1 / 1000f);
						matrix2.Translate(num3, 0f);
						goto IL_00B8;
						Block_3:
						try
						{
							IL_0134:
							Matrix matrix3 = this.ᜋ.Clone();
							matrix3.Invert();
							matrix2 = Type1CFont.AppendMatrix(matrix2, matrix3);
							goto IL_00D0;
						}
						catch (Exception)
						{
							goto IL_00D0;
						}
						goto IL_015E;
						IL_00D0:
						graphicsPath.Transform(matrix2);
						A_4.AddPath(outline, false);
						num = 7;
						continue;
						IL_015E:
						A_4.AddPath(graphicsPath, false);
						num = 4;
					}
				}
				return;
			}
		}

		// Token: 0x06006C12 RID: 27666 RVA: 0x0057D6AC File Offset: 0x0057C6AC
		public static Matrix AppendMatrix(Matrix matrix1, Matrix matrix2)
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
			return new Matrix(matrix1.Elements[0] * matrix2.Elements[0] + matrix1.Elements[1] * matrix2.Elements[2], matrix1.Elements[0] * matrix2.Elements[1] + matrix1.Elements[1] * matrix2.Elements[3], matrix1.Elements[2] * matrix2.Elements[0] + matrix1.Elements[3] * matrix2.Elements[2], matrix1.Elements[2] * matrix2.Elements[1] + matrix1.Elements[3] * matrix2.Elements[3], matrix1.OffsetX * matrix2.Elements[0] + matrix1.OffsetY * matrix2.Elements[2] + matrix2.OffsetX, matrix1.OffsetX * matrix2.Elements[1] + matrix1.OffsetY * matrix2.Elements[3] + matrix2.OffsetY);
		}

		// Token: 0x06006C13 RID: 27667 RVA: 0x0057D7C4 File Offset: 0x0057C7C4
		internal void ᜀ(Type1CFont.ᜀ A_0, GraphicsPath A_1, FlPoint A_2)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜃ = A_0.ᜀ();
					int num = 0;
					int num2 = 18;
					for (;;)
					{
						float num4;
						float num5;
						float num6;
						int num7;
						float num9;
						switch (num2)
						{
						case 0:
							goto IL_231E;
						case 1:
						{
							float[] array = this.ᜅ;
							int num3 = this.ᜆ++;
							array[num3] = (float)((num4 == num5) ? 1 : 0);
							num2 = 135;
							continue;
						}
						case 2:
							goto IL_231E;
						case 3:
							goto IL_231E;
						case 4:
						{
							bool flag;
							A_2.x = num6 + (flag ? 0f : this.ᜅ[num7++]);
							num2 = 99;
							continue;
						}
						case 5:
							goto IL_22CD;
						case 6:
							num2 = 165;
							continue;
						case 7:
							goto IL_0B39;
						case 8:
						{
							int num8;
							float[] array2 = new float[num8];
							Array.Copy(this.ᜅ, this.ᜆ - 1 - num7, array2, 0, num7);
							Array.Copy(this.ᜅ, this.ᜆ - 1 - num8, array2, num7, num8 - num7);
							Array.Copy(array2, 0, this.ᜅ, this.ᜆ - 1 - num8, num8);
							num2 = 114;
							continue;
						}
						case 9:
							goto IL_13FB;
						case 10:
						{
							bool flag2;
							A_2.y = num9 + (flag2 ? this.ᜅ[num7++] : 0f);
							num2 = 144;
							continue;
						}
						case 11:
							goto IL_102C;
						case 12:
							goto IL_07CC;
						case 13:
							goto IL_15CF;
						case 14:
							if (this.ᜆ == 5)
							{
								num2 = 22;
								continue;
							}
							goto IL_09D4;
						case 15:
							A_2.y += this.ᜅ[num7++];
							num2 = 121;
							continue;
						case 16:
							goto IL_078E;
						case 17:
							num2 = 103;
							continue;
						case 18:
							goto IL_231E;
						case 19:
							goto IL_231E;
						case 20:
							goto IL_0A0A;
						case 21:
							if (this.ᜆ > 2)
							{
								num2 = 105;
								continue;
							}
							goto IL_0AD9;
						case 22:
							this.ᜀ(this.ᜅ[1], this.ᜅ[2], (char)this.ᜅ[3], (char)this.ᜅ[4], A_1);
							num2 = 162;
							continue;
						case 23:
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 19;
							continue;
						case 24:
							this.ᜅ[this.ᜆ++] = (float)((num4 == 0f) ? 1 : 0);
							num2 = 122;
							continue;
						case 25:
							goto IL_231E;
						case 26:
							goto IL_231E;
						case 27:
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 60;
							continue;
						case 28:
							goto IL_231E;
						case 29:
							if (A_2.open)
							{
								num2 = 154;
								continue;
							}
							goto IL_0A0A;
						case 30:
							num4 = A_2.x + this.ᜅ[num7++];
							num5 = A_2.y + this.ᜅ[num7++];
							num6 = num4 + this.ᜅ[num7++];
							num9 = num5 + this.ᜅ[num7++];
							A_2.x = num6 + this.ᜅ[num7++];
							A_2.y = num9 + this.ᜅ[num7++];
							A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 41;
							continue;
						case 31:
							A_2.x += this.ᜅ[num7++];
							num2 = 98;
							continue;
						case 32:
							goto IL_231E;
						case 33:
							goto IL_231E;
						case 34:
							this.ᜅ[this.ᜆ++] = (float)((num4 != 0f && num5 != 0f) ? 1 : 0);
							num2 = 149;
							continue;
						case 35:
							goto IL_13FB;
						case 36:
							goto IL_0AD9;
						case 37:
						{
							if (num7 > 0)
							{
								num2 = 126;
								continue;
							}
							int num8;
							num7 = num8 - -num7 % num8;
							num2 = 130;
							continue;
						}
						case 38:
							A_2.x += this.ᜅ[num7++];
							num2 = 13;
							continue;
						case 39:
							goto IL_231E;
						case 40:
						{
							bool flag;
							num4 = A_2.x + (flag ? this.ᜅ[num7++] : 0f);
							num2 = 54;
							continue;
						}
						case 41:
							goto IL_231E;
						case 42:
							if (num7 > 0)
							{
								num2 = 8;
								continue;
							}
							goto IL_231E;
						case 43:
							goto IL_08D7;
						case 44:
							this.ᜅ[0] = this.ᜅ[1];
							num2 = 93;
							continue;
						case 45:
							if (num7 >= this.ᜆ)
							{
								num2 = 27;
								continue;
							}
							A_2.x += this.ᜅ[num7++];
							A_2.y += this.ᜅ[num7++];
							A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
							num2 = 158;
							continue;
						case 46:
							if (num7 >= this.ᜆ - 2)
							{
								num2 = 141;
								continue;
							}
							num4 = A_2.x + this.ᜅ[num7++];
							num5 = A_2.y + this.ᜅ[num7++];
							num6 = num4 + this.ᜅ[num7++];
							num9 = num5 + this.ᜅ[num7++];
							A_2.x = num6 + this.ᜅ[num7++];
							A_2.y = num9 + this.ᜅ[num7++];
							A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
							num2 = 161;
							continue;
						case 47:
							goto IL_06C1;
						case 48:
							if (num7 == this.ᜆ - 1)
							{
								num2 = 156;
								continue;
							}
							goto IL_13B8;
						case 49:
							goto IL_231E;
						case 50:
							goto IL_231E;
						case 51:
						{
							bool flag;
							if (flag)
							{
								num2 = 140;
								continue;
							}
							A_2.y += this.ᜅ[num7++];
							num2 = 119;
							continue;
						}
						case 52:
							if (A_2.open)
							{
								num2 = 78;
								continue;
							}
							goto IL_0B39;
						case 53:
							if (this.ᜆ > 1)
							{
								num2 = 44;
								continue;
							}
							goto IL_0BB7;
						case 54:
						{
							bool flag;
							num5 = A_2.y + (flag ? 0f : this.ᜅ[num7++]);
							num6 = num4 + this.ᜅ[num7++];
							num9 = num5 + this.ᜅ[num7++];
							num2 = 4;
							continue;
						}
						case 55:
							if (num7 >= this.ᜆ - 6)
							{
								num2 = 30;
								continue;
							}
							A_2.x += this.ᜅ[num7++];
							A_2.y += this.ᜅ[num7++];
							A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
							num2 = 147;
							continue;
						case 56:
							A_1.CloseFigure();
							num2 = 159;
							continue;
						case 57:
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 84;
							continue;
						case 58:
							goto IL_231E;
						case 59:
							goto IL_231E;
						case 60:
							goto IL_231E;
						case 61:
							goto IL_1B11;
						case 62:
							if (num7 < 0)
							{
								num2 = 92;
								continue;
							}
							goto IL_1CCA;
						case 63:
							goto IL_1D7C;
						case 64:
							this.ᜅ[this.ᜆ++] = (float)((num4 != 0f || num5 != 0f) ? 1 : 0);
							num2 = 25;
							continue;
						case 65:
							if (num7 >= this.ᜆ)
							{
								num2 = 57;
								continue;
							}
							num4 = A_2.x;
							num5 = A_2.y + this.ᜅ[num7++];
							num6 = num4 + this.ᜅ[num7++];
							num9 = num5 + this.ᜅ[num7++];
							A_2.x = num6;
							A_2.y = num9 + this.ᜅ[num7++];
							A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
							num2 = 134;
							continue;
						case 66:
							goto IL_231E;
						case 67:
							goto IL_231E;
						case 68:
							if (num7 >= this.ᜆ)
							{
								num2 = 23;
								continue;
							}
							num4 = A_2.x + this.ᜅ[num7++];
							num5 = A_2.y + this.ᜅ[num7++];
							num6 = num4 + this.ᜅ[num7++];
							num9 = num5 + this.ᜅ[num7++];
							A_2.x = num6 + this.ᜅ[num7++];
							A_2.y = num9 + this.ᜅ[num7++];
							A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
							num2 = 43;
							continue;
						case 69:
							goto IL_231E;
						case 70:
							this.ᜅ[this.ᜆ - 4] = this.ᜅ[this.ᜆ - 3];
							num2 = 61;
							continue;
						case 71:
							if ((this.ᜆ & 1) == 1)
							{
								num2 = 148;
								continue;
							}
							goto IL_102C;
						case 72:
							goto IL_231E;
						case 73:
						{
							float x;
							float num10;
							if (Math.Abs(num6 - x) > Math.Abs(num9 - num10))
							{
								num2 = 81;
								continue;
							}
							A_2.x = x;
							A_2.y = num9 + this.ᜅ[10];
							num2 = 5;
							continue;
						}
						case 74:
							if (A_2.open)
							{
								num2 = 56;
								continue;
							}
							goto IL_0C02;
						case 75:
							goto IL_231E;
						case 76:
							goto IL_1CCA;
						case 77:
							goto IL_231E;
						case 78:
							A_1.CloseFigure();
							num2 = 7;
							continue;
						case 79:
							goto IL_231E;
						case 80:
							goto IL_231E;
						case 81:
						{
							A_2.x = num6 + this.ᜅ[10];
							float num10;
							A_2.y = num10;
							num2 = 124;
							continue;
						}
						case 82:
						{
							bool flag2;
							num4 = A_2.x + (flag2 ? this.ᜅ[num7++] : 0f);
							num2 = 150;
							continue;
						}
						case 83:
							goto IL_115E;
						case 84:
							goto IL_231E;
						case 85:
							goto IL_231E;
						case 86:
							goto IL_0501;
						case 87:
							if (this.ᜅ[this.ᜆ - 2] > this.ᜅ[this.ᜆ - 1])
							{
								num2 = 70;
								continue;
							}
							goto IL_1B11;
						case 88:
							goto IL_231E;
						case 89:
							goto IL_231E;
						case 90:
							if ((num7 & 1) == 0)
							{
								num2 = 31;
								continue;
							}
							A_2.y += this.ᜅ[num7++];
							num2 = 111;
							continue;
						case 91:
						{
							if (num7 >= this.ᜆ)
							{
								num2 = 131;
								continue;
							}
							int num11;
							bool flag = ((num7 + num11) & 4) == 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0681;
							default:
								if (false)
								{
								}
								num2 = 40;
								continue;
							}
							break;
						}
						case 92:
							num7 = 0;
							num2 = 76;
							continue;
						case 93:
							goto IL_0BB7;
						case 94:
							if (A_2.open)
							{
								num2 = 157;
								continue;
							}
							goto IL_0501;
						case 95:
							goto IL_231E;
						case 96:
							goto IL_06C1;
						case 97:
							goto IL_231E;
						case 98:
							goto IL_0683;
						case 99:
						{
							bool flag;
							A_2.y = num9 + (flag ? this.ᜅ[num7++] : 0f);
							num2 = 48;
							continue;
						}
						case 100:
						{
							if (this.ᜃ >= A_0.ᜃ())
							{
								num2 = 167;
								continue;
							}
							int num12 = this.ᜀ(true);
							int num11 = 0;
							int num3 = num12;
							num2 = 117;
							continue;
						}
						case 101:
							goto IL_115E;
						case 102:
							goto IL_13B8;
						case 103:
						{
							bool flag2;
							if (flag2)
							{
								num2 = 38;
								continue;
							}
							A_2.y += this.ᜅ[num7++];
							num2 = 155;
							continue;
						}
						case 104:
							goto IL_231E;
						case 105:
							this.ᜅ[0] = this.ᜅ[1];
							this.ᜅ[1] = this.ᜅ[2];
							num2 = 36;
							continue;
						case 106:
							goto IL_08D7;
						case 107:
							goto IL_231E;
						case 108:
							goto IL_1612;
						case 109:
							goto IL_05BE;
						case 110:
							goto IL_231E;
						case 111:
							goto IL_0681;
						case 112:
							goto IL_231E;
						case 113:
							if ((num7 & 1) == 0)
							{
								num2 = 15;
								continue;
							}
							A_2.x += this.ᜅ[num7++];
							num2 = 16;
							continue;
						case 114:
							goto IL_231E;
						case 115:
							goto IL_231E;
						case 116:
							goto IL_0D2A;
						case 117:
						{
							int num3;
							switch (num3)
							{
							case 1:
							case 3:
								this.ᜆ = 0;
								num2 = 95;
								continue;
							case 2:
							case 9:
							case 12:
							case 13:
							case 15:
							case 16:
							case 17:
							case 28:
								goto IL_231E;
							case 4:
								num2 = 132;
								continue;
							case 5:
								num7 = 0;
								num2 = 109;
								continue;
							case 6:
								num7 = 0;
								num2 = 47;
								continue;
							case 7:
								num7 = 0;
								num2 = 12;
								continue;
							case 8:
								num7 = 0;
								num2 = 106;
								continue;
							case 10:
							{
								int num11 = this.ᜃ;
								num7 = (int)this.ᜅ[--this.ᜆ] + this.\u171C;
								Type1CFont.ᜀ ᜀ = this.ᜁ(this.\u171A, num7);
								this.ᜀ(ᜀ, A_1, A_2);
								this.ᜃ = num11;
								num2 = 39;
								continue;
							}
							case 11:
								return;
							case 14:
								num2 = 14;
								continue;
							case 18:
								num += this.ᜆ / 2;
								this.ᜆ = 0;
								num2 = 79;
								continue;
							case 19:
							case 20:
								num += this.ᜆ / 2;
								this.ᜃ += (num - 1) / 8 + 1;
								this.ᜆ = 0;
								num2 = 69;
								continue;
							case 21:
								num2 = 21;
								continue;
							case 22:
								num2 = 53;
								continue;
							case 23:
								num += this.ᜆ / 2;
								this.ᜆ = 0;
								num2 = 26;
								continue;
							case 24:
								num7 = 0;
								num2 = 116;
								continue;
							case 25:
								num7 = 0;
								num2 = 163;
								continue;
							case 26:
								num7 = 0;
								num2 = 71;
								continue;
							case 27:
								num7 = 0;
								num2 = 153;
								continue;
							case 29:
							{
								int num11 = this.ᜃ;
								num7 = (int)this.ᜅ[--this.ᜆ] + this.\u171B;
								Type1CFont.ᜀ ᜀ2 = this.ᜁ(this.\u1719, num7);
								this.ᜀ(ᜀ2, A_1, A_2);
								this.ᜃ = num11;
								num2 = 58;
								continue;
							}
							case 30:
							{
								int num11 = 4;
								num7 = 0;
								num2 = 35;
								continue;
							}
							case 31:
								num7 = 0;
								num2 = 138;
								continue;
							default:
								num2 = 6;
								continue;
							}
							break;
						}
						case 118:
							goto IL_231E;
						case 119:
							goto IL_13B8;
						case 120:
						{
							bool flag2;
							A_2.x = num6 + (flag2 ? 0f : this.ᜅ[num7++]);
							num2 = 10;
							continue;
						}
						case 121:
							goto IL_078E;
						case 122:
							goto IL_231E;
						case 123:
							if (num7 >= this.ᜆ)
							{
								num2 = 137;
								continue;
							}
							num2 = 90;
							continue;
						case 124:
							goto IL_22CD;
						case 125:
							A_2.y += this.ᜅ[num7++];
							num2 = 83;
							continue;
						case 126:
						{
							int num8;
							num7 %= num8;
							num2 = 63;
							continue;
						}
						case 127:
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 33;
							continue;
						case 128:
							this.ᜅ[0] = this.ᜅ[1];
							num2 = 136;
							continue;
						case 129:
							if (num7 >= this.ᜆ)
							{
								num2 = 142;
								continue;
							}
							num4 = A_2.x + this.ᜅ[num7++];
							num5 = A_2.y;
							num6 = num4 + this.ᜅ[num7++];
							num9 = num5 + this.ᜅ[num7++];
							A_2.x = num6 + this.ᜅ[num7++];
							A_2.y = num9;
							A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
							num2 = 101;
							continue;
						case 130:
							goto IL_1D7C;
						case 131:
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 3;
							continue;
						case 132:
							if (this.ᜆ > 1)
							{
								num2 = 128;
								continue;
							}
							goto IL_04B6;
						case 133:
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 143;
							continue;
						case 134:
							goto IL_102C;
						case 135:
							goto IL_231E;
						case 136:
							goto IL_04B6;
						case 137:
							A_2.open = true;
							this.ᜆ = 0;
							if (true)
							{
							}
							num2 = 49;
							continue;
						case 138:
							goto IL_1612;
						case 139:
						{
							if (num7 >= this.ᜆ)
							{
								num2 = 133;
								continue;
							}
							int num11;
							bool flag2 = ((num7 + num11) & 4) == 0;
							num2 = 82;
							continue;
						}
						case 140:
							A_2.x += this.ᜅ[num7++];
							num2 = 102;
							continue;
						case 141:
							A_2.x += this.ᜅ[num7++];
							A_2.y += this.ᜅ[num7++];
							A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 66;
							continue;
						case 142:
							A_2.open = true;
							this.ᜆ = 0;
							num2 = 32;
							continue;
						case 143:
							goto IL_231E;
						case 144:
							if (num7 == this.ᜆ - 1)
							{
								num2 = 17;
								continue;
							}
							goto IL_15CF;
						case 145:
							goto IL_231E;
						case 146:
							goto IL_231E;
						case 147:
							goto IL_0E53;
						case 148:
							A_2.x += this.ᜅ[num7++];
							num2 = 11;
							continue;
						case 149:
							goto IL_231E;
						case 150:
						{
							bool flag2;
							num5 = A_2.y + (flag2 ? 0f : this.ᜅ[num7++]);
							num6 = num4 + this.ᜅ[num7++];
							num9 = num5 + this.ᜅ[num7++];
							num2 = 120;
							continue;
						}
						case 151:
							num2 = 88;
							continue;
						case 152:
							if (num7 >= this.ᜆ)
							{
								num2 = 127;
								continue;
							}
							num2 = 113;
							continue;
						case 153:
							if ((this.ᜆ & 1) == 1)
							{
								num2 = 125;
								continue;
							}
							goto IL_115E;
						case 154:
							A_1.CloseFigure();
							num2 = 20;
							continue;
						case 155:
							goto IL_15CF;
						case 156:
							num2 = 51;
							continue;
						case 157:
							A_1.CloseFigure();
							num2 = 86;
							continue;
						case 158:
							goto IL_05BE;
						case 159:
							goto IL_0C02;
						case 160:
							goto IL_231E;
						case 161:
							goto IL_0D2A;
						case 162:
							goto IL_09D4;
						case 163:
							goto IL_0E53;
						case 164:
							goto IL_231E;
						case 165:
						{
							int num3;
							switch (num3)
							{
							case 1000:
								this.ᜆ = 0;
								num2 = 112;
								continue;
							case 1001:
							case 1002:
							case 1006:
							case 1007:
							case 1008:
							case 1013:
							case 1016:
							case 1017:
							case 1019:
							case 1025:
							case 1031:
							case 1032:
							case 1033:
								goto IL_231E;
							case 1003:
								num4 = this.ᜅ[--this.ᜆ];
								num5 = this.ᜅ[--this.ᜆ];
								num2 = 34;
								continue;
							case 1004:
								num4 = this.ᜅ[--this.ᜆ];
								num5 = this.ᜅ[--this.ᜆ];
								num2 = 64;
								continue;
							case 1005:
								num4 = this.ᜅ[--this.ᜆ];
								num2 = 24;
								continue;
							case 1009:
								this.ᜅ[this.ᜆ - 1] = Math.Abs(this.ᜅ[this.ᜆ - 1]);
								num2 = 72;
								continue;
							case 1010:
								num4 = this.ᜅ[--this.ᜆ];
								num5 = this.ᜅ[--this.ᜆ];
								this.ᜅ[this.ᜆ++] = num4 + num5;
								num2 = 160;
								continue;
							case 1011:
								num4 = this.ᜅ[--this.ᜆ];
								num5 = this.ᜅ[--this.ᜆ];
								this.ᜅ[this.ᜆ++] = num5 - num4;
								num2 = 166;
								continue;
							case 1012:
								num4 = this.ᜅ[--this.ᜆ];
								num5 = this.ᜅ[--this.ᜆ];
								this.ᜅ[this.ᜆ++] = num5 / num4;
								num2 = 104;
								continue;
							case 1014:
								this.ᜅ[this.ᜆ - 1] = -this.ᜅ[this.ᜆ - 1];
								num2 = 59;
								continue;
							case 1015:
							{
								num4 = this.ᜅ[--this.ᜆ];
								float[] array3 = this.ᜅ;
								num3 = --this.ᜆ;
								num5 = array3[num3];
								num2 = 1;
								continue;
							}
							case 1018:
								this.ᜆ--;
								num2 = 97;
								continue;
							case 1020:
							{
								float[] array4 = this.ᜅ;
								num3 = --this.ᜆ;
								num7 = array4[num3];
								float[] array5 = this.ᜅ;
								num3 = --this.ᜆ;
								num4 = array5[num3];
								this.\u1713[num7] = num4;
								num2 = 110;
								continue;
							}
							case 1021:
							{
								float[] array6 = this.ᜅ;
								num3 = --this.ᜆ;
								num7 = array6[num3];
								float[] array7 = this.ᜅ;
								num3 = this.ᜆ++;
								array7[num3] = this.\u1713[num7];
								num2 = 164;
								continue;
							}
							case 1022:
								num2 = 87;
								continue;
							case 1023:
							{
								float[] array8 = this.ᜅ;
								num3 = this.ᜆ++;
								array8[num3] = (float)new Random().Next();
								num2 = 50;
								continue;
							}
							case 1024:
							{
								float[] array9 = this.ᜅ;
								num3 = --this.ᜆ;
								num4 = array9[num3];
								float[] array10 = this.ᜅ;
								num3 = --this.ᜆ;
								num5 = array10[num3];
								float[] array11 = this.ᜅ;
								num3 = this.ᜆ++;
								array11[num3] = num5 * num4;
								num2 = 0;
								continue;
							}
							case 1026:
								this.ᜅ[this.ᜆ - 1] = (float)Math.Sqrt((double)this.ᜅ[this.ᜆ - 1]);
								num2 = 2;
								continue;
							case 1027:
							{
								num4 = this.ᜅ[this.ᜆ - 1];
								float[] array12 = this.ᜅ;
								num3 = this.ᜆ++;
								array12[num3] = num4;
								num2 = 77;
								continue;
							}
							case 1028:
								num4 = this.ᜅ[this.ᜆ - 1];
								this.ᜅ[this.ᜆ - 1] = this.ᜅ[this.ᜆ - 2];
								this.ᜅ[this.ᜆ - 2] = num4;
								num2 = 67;
								continue;
							case 1029:
								num7 = (int)this.ᜅ[this.ᜆ - 1];
								num2 = 62;
								continue;
							case 1030:
							{
								float[] array13 = this.ᜅ;
								num3 = --this.ᜆ;
								num7 = array13[num3];
								float[] array14 = this.ᜅ;
								num3 = --this.ᜆ;
								int num8 = array14[num3];
								num2 = 37;
								continue;
							}
							case 1034:
							{
								num4 = A_2.x + this.ᜅ[0];
								float num10 = (num5 = A_2.y);
								num6 = num4 + this.ᜅ[1];
								num9 = num5 + this.ᜅ[2];
								A_2.x = num6 + this.ᜅ[3];
								A_2.y = num9;
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
								num4 = A_2.x + this.ᜅ[4];
								num5 = A_2.y;
								num6 = num4 + this.ᜅ[5];
								num9 = num10;
								A_2.x = num6 + this.ᜅ[6];
								A_2.y = num9;
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
								A_2.open = true;
								this.ᜆ = 0;
								num2 = 28;
								continue;
							}
							case 1035:
								num4 = A_2.x + this.ᜅ[0];
								num5 = A_2.y + this.ᜅ[1];
								num6 = num4 + this.ᜅ[2];
								num9 = num5 + this.ᜅ[3];
								A_2.x = num6 + this.ᜅ[4];
								A_2.y = num9 + this.ᜅ[5];
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
								num4 = A_2.x + this.ᜅ[6];
								num5 = A_2.y + this.ᜅ[7];
								num6 = num4 + this.ᜅ[8];
								num9 = num5 + this.ᜅ[9];
								A_2.x = num6 + this.ᜅ[10];
								A_2.y = num9 + this.ᜅ[11];
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
								A_2.open = true;
								this.ᜆ = 0;
								num2 = 80;
								continue;
							case 1036:
							{
								float num10 = A_2.y;
								num4 = A_2.x + this.ᜅ[0];
								num5 = A_2.y + this.ᜅ[1];
								num6 = num4 + this.ᜅ[2];
								num9 = num5 + this.ᜅ[3];
								A_2.x = num6 + this.ᜅ[4];
								A_2.y = num9;
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
								num4 = A_2.x + this.ᜅ[5];
								num5 = A_2.y;
								num6 = num4 + this.ᜅ[6];
								num9 = num5 + this.ᜅ[7];
								A_2.x = num6 + this.ᜅ[8];
								A_2.y = num10;
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
								A_2.open = true;
								this.ᜆ = 0;
								num2 = 75;
								continue;
							}
							case 1037:
							{
								float num10 = A_2.y;
								float x = A_2.x;
								num4 = A_2.x + this.ᜅ[0];
								num5 = A_2.y + this.ᜅ[1];
								num6 = num4 + this.ᜅ[2];
								num9 = num5 + this.ᜅ[3];
								A_2.x = num6 + this.ᜅ[4];
								A_2.y = num9 + this.ᜅ[5];
								A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
								num4 = A_2.x + this.ᜅ[6];
								num5 = A_2.y + this.ᜅ[7];
								num6 = num4 + this.ᜅ[8];
								num9 = num5 + this.ᜅ[9];
								num2 = 73;
								continue;
							}
							default:
								num2 = 151;
								continue;
							}
							break;
						}
						case 166:
							goto IL_231E;
						case 167:
							return;
						case 168:
							goto IL_07CC;
						}
						break;
						IL_04B6:
						A_2.y += this.ᜅ[0];
						num2 = 94;
						continue;
						IL_0501:
						A_2.open = false;
						A_1.AddLine(A_2.x, A_2.y, A_2.x, A_2.y);
						this.ᜆ = 0;
						num2 = 115;
						continue;
						IL_05BE:
						num2 = 45;
						continue;
						IL_0683:
						A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
						num2 = 96;
						continue;
						IL_0681:
						goto IL_0683;
						IL_06C1:
						num2 = 123;
						continue;
						IL_078E:
						A_1.AddLine(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, A_2.x, A_2.y);
						num2 = 168;
						continue;
						IL_07CC:
						num2 = 152;
						continue;
						IL_08D7:
						num2 = 68;
						continue;
						IL_09D4:
						num2 = 29;
						continue;
						IL_0A0A:
						A_2.open = false;
						this.ᜆ = 0;
						num2 = 89;
						continue;
						IL_0AD9:
						A_2.x += this.ᜅ[0];
						A_2.y += this.ᜅ[1];
						num2 = 52;
						continue;
						IL_0B39:
						A_1.AddLine(A_2.x, A_2.y, A_2.x, A_2.y);
						A_2.open = false;
						this.ᜆ = 0;
						num2 = 107;
						continue;
						IL_0BB7:
						A_2.x += this.ᜅ[0];
						num2 = 74;
						continue;
						IL_0C02:
						A_1.AddLine(A_2.x, A_2.y, A_2.x, A_2.y);
						A_2.open = false;
						this.ᜆ = 0;
						num2 = 146;
						continue;
						IL_0D2A:
						num2 = 46;
						continue;
						IL_0E53:
						num2 = 55;
						continue;
						IL_102C:
						num2 = 65;
						continue;
						IL_115E:
						num2 = 129;
						continue;
						IL_13B8:
						A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
						num2 = 9;
						continue;
						IL_13FB:
						num2 = 91;
						continue;
						IL_15CF:
						A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
						num2 = 108;
						continue;
						IL_1612:
						num2 = 139;
						continue;
						IL_1B11:
						this.ᜆ -= 3;
						num2 = 145;
						continue;
						IL_1CCA:
						this.ᜅ[this.ᜆ - 1] = this.ᜅ[this.ᜆ - 2 - num7];
						num2 = 118;
						continue;
						IL_1D7C:
						num2 = 42;
						continue;
						IL_22CD:
						A_1.AddBezier(A_1.GetLastPoint().X, A_1.GetLastPoint().Y, num4, num5, num6, num9, A_2.x, A_2.y);
						A_2.open = true;
						this.ᜆ = 0;
						num2 = 85;
						continue;
						IL_231E:
						num2 = 100;
					}
				}
				return;
			}
		}

		// Token: 0x06006C14 RID: 27668 RVA: 0x0057FB1C File Offset: 0x0057EB1C
		private GraphicsPath ᜀ(int A_0, int A_1)
		{
			switch (0)
			{
			default:
			{
				GraphicsPath graphicsPath;
				Matrix matrix;
				for (;;)
				{
					graphicsPath = new GraphicsPath();
					FlPoint flPoint = new FlPoint();
					Type1CFont.ᜀ ᜀ = this.ᜁ(A_0, A_1);
					int num = this.ᜃ;
					this.ᜆ = 0;
					this.ᜀ(ᜀ, graphicsPath, flPoint);
					this.ᜃ = num;
					matrix = this.ᜋ;
					int num2 = 3;
					for (;;)
					{
						IL_0010:
						switch (num2)
						{
						case 0:
							goto IL_00DD;
						case 1:
							num2 = 0;
							continue;
						case 2:
							goto IL_00BC;
						case 3:
							while ((double)matrix.OffsetY <= 1.0)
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
									if (true)
									{
									}
									num2 = 1;
									goto IL_0010;
								}
							}
							num2 = 2;
							continue;
						}
						break;
					}
				}
				IL_00BC:
				double num3 = 0.9509999;
				goto IL_00E7;
				IL_00DD:
				num3 = (double)matrix.OffsetY;
				IL_00E7:
				double num4 = num3;
				this.ᜋ = new Matrix(this.ᜋ.Elements[0], this.ᜋ.Elements[1], this.ᜋ.Elements[2], this.ᜋ.Elements[3], this.ᜋ.Elements[4], (float)num4);
				graphicsPath.Transform(this.ᜋ);
				return graphicsPath;
			}
			}
		}

		// Token: 0x06006C15 RID: 27669 RVA: 0x0057FC70 File Offset: 0x0057EC70
		protected internal override GraphicsPath GetOutline(string name, float width)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num3;
				int num5;
				int num6;
				for (;;)
				{
					int num2 = this.ᜂ(name);
					num3 = 0;
					int num4 = 9;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_023B;
						case 1:
							goto IL_0105;
						case 2:
							if (true)
							{
							}
							name = name.Substring(1);
							num2 = this.ᜂ(name);
							num5 = 0;
							num4 = 4;
							continue;
						case 3:
							goto IL_0105;
						case 4:
							goto IL_00E0;
						case 5:
							if (num5 >= this.ᜈ.Length)
							{
								num4 = 16;
								continue;
							}
							num4 = 13;
							continue;
						case 6:
							goto IL_0129;
						case 7:
							if (num3 >= this.ᜈ.Length)
							{
								num4 = 12;
								continue;
							}
							num4 = 15;
							continue;
						case 8:
							goto IL_01BC;
						case 9:
							goto IL_0159;
						case 10:
							if (num6 >= this.ᜈ.Length)
							{
								num4 = 6;
								continue;
							}
							num4 = 14;
							continue;
						case 11:
							if (name.StartsWith(PdfNamedAction.b("\ud98b", num)))
							{
								num4 = 2;
								continue;
							}
							goto IL_027C;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_026E;
							default:
								if (false)
								{
								}
								num4 = 11;
								continue;
							}
							break;
						case 13:
							if (this.ᜈ[num5] == num2)
							{
								num4 = 17;
								continue;
							}
							num5++;
							num4 = 19;
							continue;
						case 14:
							if (this.ᜈ[num6] == num2)
							{
								num4 = 8;
								continue;
							}
							num6++;
							num4 = 3;
							continue;
						case 15:
							if (this.ᜈ[num3] == num2)
							{
								num4 = 0;
								continue;
							}
							num3++;
							num4 = 18;
							continue;
						case 16:
							num2--;
							num6 = 0;
							num4 = 1;
							continue;
						case 17:
							goto IL_0154;
						case 18:
							goto IL_0159;
						case 19:
							goto IL_00E0;
						}
						break;
						IL_00E0:
						num4 = 5;
						continue;
						IL_0105:
						num4 = 10;
						continue;
						IL_0159:
						num4 = 7;
					}
				}
				IL_0129:
				goto IL_027C;
				IL_0154:
				goto IL_026E;
				IL_01BC:
				return this.ᜀ(this.\u1716, num6);
				IL_023B:
				return this.ᜀ(this.\u1716, num3);
				IL_026E:
				return this.ᜀ(this.\u1716, num5);
				IL_027C:
				return this.ᜀ(this.\u1716, 0);
			}
			}
		}

		// Token: 0x06006C16 RID: 27670 RVA: 0x0057FF08 File Offset: 0x0057EF08
		internal int ᜀ(char A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num4;
				for (;;)
				{
					num = (int)A_0;
					string text = string.Empty;
					bool flag = false;
					int num2 = 32;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_016E;
						case 1:
							goto IL_013C;
						case 2:
							text = base.Encoding.Difference[A_0];
							flag = true;
							num2 = 14;
							continue;
						case 3:
							if (num3 >= this.ᜈ.Length)
							{
								num2 = 13;
								continue;
							}
							num2 = 9;
							continue;
						case 4:
							if (base.Encoding.Difference.Count > 0)
							{
								num2 = 39;
								continue;
							}
							goto IL_02C4;
						case 5:
							if (num4 > 0)
							{
								num2 = 22;
								continue;
							}
							return num;
						case 6:
							if (base.Encoding.BaseEncoding != null)
							{
								num2 = 38;
								continue;
							}
							goto IL_030B;
						case 7:
						{
							int num5;
							num = num5;
							num2 = 40;
							continue;
						}
						case 8:
							if (base.Encoding != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_030B;
						case 9:
							if (this.ᜈ[num3] == this.ᜉ[num4])
							{
								num2 = 27;
								continue;
							}
							num3++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 10:
							num2 = 6;
							continue;
						case 11:
							goto IL_016E;
						case 12:
							return num;
						case 13:
							num2 = 12;
							continue;
						case 14:
							goto IL_02C4;
						case 15:
							num2 = 19;
							continue;
						case 16:
							goto IL_030B;
						case 17:
							if (this.\u1715 != 0)
							{
								num2 = 15;
								continue;
							}
							goto IL_01CD;
						case 18:
							if (!string.IsNullOrEmpty(text))
							{
								num2 = 28;
								continue;
							}
							num4 = (int)(A_0 & 'ÿ');
							num2 = 17;
							continue;
						case 19:
							if (this.\u1715 == 1)
							{
								num2 = 25;
								continue;
							}
							num2 = 5;
							continue;
						case 20:
							num2 = 4;
							continue;
						case 21:
							goto IL_0207;
						case 22:
							num2 = 30;
							continue;
						case 23:
							return num;
						case 24:
						{
							int num6 = base.Encoding.BaseEncoding[(int)A_0];
							text = FontSupport.GetName(num6);
							num2 = 16;
							continue;
						}
						case 25:
							goto IL_01CD;
						case 26:
							num2 = 1;
							continue;
						case 27:
							num = num3;
							num2 = 23;
							continue;
						case 28:
						{
							int num7 = this.ᜂ(text);
							int num5 = 0;
							num2 = 21;
							continue;
						}
						case 29:
							if (base.Encoding.Difference.ContainsKey(A_0))
							{
								num2 = 2;
								continue;
							}
							goto IL_02C4;
						case 30:
							if (num4 < this.ᜉ.Length)
							{
								num2 = 33;
								continue;
							}
							return num;
						case 31:
							num2 = 37;
							continue;
						case 32:
							if (true)
							{
							}
							if (base.Encoding != null)
							{
								num2 = 31;
								continue;
							}
							goto IL_02C4;
						case 33:
							goto IL_0205;
						case 34:
						{
							int num5;
							if (num5 >= this.ᜈ.Length)
							{
								num2 = 26;
								continue;
							}
							num2 = 35;
							continue;
						}
						case 35:
						{
							int num5;
							int num7;
							if (this.ᜈ[num5] == num7)
							{
								num2 = 7;
								continue;
							}
							num5++;
							num2 = 36;
							continue;
						}
						case 36:
							goto IL_0207;
						case 37:
							if (base.Encoding.Difference != null)
							{
								num2 = 20;
								continue;
							}
							goto IL_02C4;
						case 38:
							num2 = 41;
							continue;
						case 39:
							num2 = 29;
							continue;
						case 40:
							return num;
						case 41:
							if (!flag)
							{
								num2 = 24;
								continue;
							}
							goto IL_030B;
						}
						break;
						IL_016E:
						num2 = 3;
						continue;
						IL_01CD:
						num3 = 0;
						num2 = 11;
						continue;
						IL_0207:
						num2 = 34;
						continue;
						IL_02C4:
						num2 = 8;
						continue;
						IL_030B:
						num2 = 18;
					}
				}
				IL_013C:
				return num;
				IL_0205:
				return this.ᜉ[num4];
			}
			}
		}

		// Token: 0x06006C17 RID: 27671 RVA: 0x005803B8 File Offset: 0x0057F3B8
		internal int ᜁ(string A_0)
		{
			int num;
			for (;;)
			{
				IL_0024:
				num = 0;
				int num2 = this.ᜂ(A_0);
				int num3 = 0;
				int num4 = 5;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (this.ᜈ[num3] == num2)
						{
							num4 = 1;
							continue;
						}
						num3++;
						num4 = 6;
						continue;
					case 1:
						if (true)
						{
						}
						num = num3;
						num4 = 3;
						continue;
					case 2:
						return num;
					case 3:
						goto IL_0052;
					case 4:
						if (num3 >= this.ᜈ.Length)
						{
							num4 = 2;
							continue;
						}
						num4 = 0;
						continue;
					case 5:
						goto IL_0098;
					case 6:
						goto IL_0098;
					}
					goto IL_0024;
					IL_0098:
					num4 = 4;
				}
				IL_0052:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0068;
				}
			}
			IL_0068:
			if (false)
			{
			}
			return num;
		}

		// Token: 0x06006C18 RID: 27672 RVA: 0x0058048C File Offset: 0x0057F48C
		protected internal override GraphicsPath GetOutline(char src, float width)
		{
			int num;
			int num3;
			for (;;)
			{
				num = (int)(src & 'ÿ');
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						goto IL_0082;
					case 1:
						if (this.\u1715 == 1)
						{
							num2 = 4;
							continue;
						}
						num2 = 9;
						continue;
					case 2:
						if (this.\u1715 != 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_00B2;
					case 3:
						goto IL_017F;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							goto IL_00B2;
						}
						break;
					case 5:
						goto IL_0082;
					case 6:
						num2 = 14;
						continue;
					case 7:
						goto IL_00E5;
					case 8:
						num2 = 10;
						continue;
					case 9:
						if (num > 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_019D;
					case 10:
						goto IL_0132;
					case 11:
						if (this.ᜈ[num3] == this.ᜉ[num])
						{
							num2 = 3;
							continue;
						}
						num3++;
						num2 = 0;
						continue;
					case 12:
						num2 = 1;
						continue;
					case 13:
						if (num3 >= this.ᜈ.Length)
						{
							num2 = 8;
							continue;
						}
						num2 = 11;
						continue;
					case 14:
						if (num < this.ᜉ.Length)
						{
							num2 = 7;
							continue;
						}
						goto IL_019D;
					}
					break;
					IL_0082:
					num2 = 13;
					continue;
					IL_00B2:
					num3 = 0;
					num2 = 5;
				}
			}
			IL_00E5:
			return this.ᜀ(this.\u1716, this.ᜉ[num]);
			IL_0132:
			goto IL_019D;
			IL_017F:
			return this.ᜀ(this.\u1716, num3);
			IL_019D:
			return this.ᜀ(this.\u1716, 0);
		}

		// Token: 0x06006C19 RID: 27673 RVA: 0x00580644 File Offset: 0x0057F644
		internal override spr\u2392 GetRenderTTFont()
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
			return spr\u20B9.ᜀ().ᜃ().ᜀ(spr\u25A2.ᜀ(), new spr\u1AD9(this.ᜁ));
		}

		// Token: 0x06006C1A RID: 27674 RVA: 0x005806A0 File Offset: 0x0057F6A0
		// Note: this type is marked as 'beforefieldinit'.
		static Type1CFont()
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
			Type1CFont.ᜏ = 0;
			Type1CFont.ᜐ = 1;
			Type1CFont.ᜑ = 2;
		}

		// Token: 0x0400569D RID: 22173
		internal new string[] ᜀ;

		// Token: 0x0400569E RID: 22174
		internal new byte[] ᜁ;

		// Token: 0x0400569F RID: 22175
		internal string ᜂ;

		// Token: 0x040056A0 RID: 22176
		internal int ᜃ;

		// Token: 0x040056A1 RID: 22177
		internal byte[] ᜄ;

		// Token: 0x040056A2 RID: 22178
		internal float[] ᜅ;

		// Token: 0x040056A3 RID: 22179
		internal int ᜆ;

		// Token: 0x040056A4 RID: 22180
		internal string[] ᜇ;

		// Token: 0x040056A5 RID: 22181
		internal int[] ᜈ;

		// Token: 0x040056A6 RID: 22182
		internal int[] ᜉ;

		// Token: 0x040056A7 RID: 22183
		internal string ᜊ;

		// Token: 0x040056A8 RID: 22184
		internal Matrix ᜋ;

		// Token: 0x040056A9 RID: 22185
		internal int ᜌ;

		// Token: 0x040056AA RID: 22186
		internal float ᜍ;

		// Token: 0x040056AB RID: 22187
		internal int ᜎ;

		// Token: 0x040056AC RID: 22188
		internal static int ᜏ;

		// Token: 0x040056AD RID: 22189
		internal static int ᜐ;

		// Token: 0x040056AE RID: 22190
		internal static int ᜑ;

		// Token: 0x040056AF RID: 22191
		internal int \u1712;

		// Token: 0x040056B0 RID: 22192
		internal float[] \u1713;

		// Token: 0x040056B1 RID: 22193
		internal int \u1714;

		// Token: 0x040056B2 RID: 22194
		internal int \u1715;

		// Token: 0x040056B3 RID: 22195
		internal int \u1716;

		// Token: 0x040056B4 RID: 22196
		internal int \u1717;

		// Token: 0x040056B5 RID: 22197
		internal int \u1718;

		// Token: 0x040056B6 RID: 22198
		internal int \u1719;

		// Token: 0x040056B7 RID: 22199
		internal int \u171A;

		// Token: 0x040056B8 RID: 22200
		internal int \u171B;

		// Token: 0x040056B9 RID: 22201
		internal int \u171C;

		// Token: 0x040056BA RID: 22202
		internal int \u171D;

		// Token: 0x02000E38 RID: 3640
		internal new class ᜀ
		{
			// Token: 0x06006C1B RID: 27675 RVA: 0x005806F0 File Offset: 0x0057F6F0
			public ᜀ(int A_0, int A_1)
			{
				this.ᜀ = A_0;
				this.ᜁ = A_1;
			}

			// Token: 0x06006C1C RID: 27676 RVA: 0x00580714 File Offset: 0x0057F714
			public int ᜀ()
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
				return this.ᜀ;
			}

			// Token: 0x06006C1D RID: 27677 RVA: 0x00580758 File Offset: 0x0057F758
			public int ᜂ()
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
				return this.ᜁ;
			}

			// Token: 0x06006C1E RID: 27678 RVA: 0x0058079C File Offset: 0x0057F79C
			public int ᜃ()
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
				return this.ᜀ + this.ᜁ;
			}

			// Token: 0x06006C1F RID: 27679 RVA: 0x005807E4 File Offset: 0x0057F7E4
			public virtual string ᜁ()
			{
				int num = 1;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return string.Concat(new object[]
				{
					PdfNamedAction.b("\u2d7e\ue080\ued82\ue284\ue286뎈ꮊﺌﮎ\uf090\ue192\ue194궖릘", num),
					this.ᜀ,
					PdfNamedAction.b("卾ꆀ\uef82\ue084\ue986뎈ꮊ", num),
					this.ᜁ
				});
			}

			// Token: 0x040056BB RID: 22203
			private int ᜀ;

			// Token: 0x040056BC RID: 22204
			private int ᜁ;
		}
	}
}
