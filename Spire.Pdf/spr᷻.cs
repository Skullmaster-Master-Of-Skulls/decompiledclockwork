using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Font;

// Token: 0x02000C2F RID: 3119
internal class spr\u1DFB
{
	// Token: 0x06006060 RID: 24672 RVA: 0x004C355C File Offset: 0x004C255C
	internal spr\u1DFB(string A_0)
	{
		this.ᜄ = A_0;
	}

	// Token: 0x06006061 RID: 24673 RVA: 0x004C3578 File Offset: 0x004C2578
	internal static string ᜁ(string A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = A_0;
				int num2 = 29;
				for (;;)
				{
					int num3;
					string text3;
					string[] array2;
					int num5;
					switch (num2)
					{
					case 0:
						if (!(A_0 == PdfNamedAction.b("쉿\ued81\ueb83\ued85ﮇ\ue289\ue98b\ue28d\uf68f늑잓\uef95\uf597\uf899\uf39b\uf29d肟\uf1a1솣킥춧쒩", num)))
						{
							goto IL_01FC;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_017D;
						default:
							if (false)
							{
							}
							num2 = 12;
							continue;
						}
						break;
					case 1:
						goto IL_0420;
					case 2:
						goto IL_02E4;
					case 3:
					{
						char c = text[num3 - 1];
						num2 = 8;
						continue;
					}
					case 4:
						goto IL_0315;
					case 5:
						A_0 = A_0.Replace(PdfNamedAction.b("퉿\ue781\ue383\uf385\ue487\ueb89ﺋ", num), "");
						num2 = 14;
						continue;
					case 6:
					{
						int num4;
						string[] array;
						if (num4 >= array.Length)
						{
							num2 = 7;
							continue;
						}
						string text2 = array[num4];
						A_0 = A_0 + text2 + PdfNamedAction.b("ꁿ", num);
						num4++;
						num2 = 31;
						continue;
					}
					case 7:
						num2 = 9;
						continue;
					case 8:
					{
						char c;
						if (!PdfNamedAction.b("셿삁잃슅춇첉쮋욍\ud98f\ud891\udf93\uda95햗풙펛캝\uf19f\uf0a1\uf7a3\uf2a5ﶧﲩﮫ\uf6ad\ue9af\ue8b1薳蒵讷躹覻袽\uf7bf贈ﷃ\uf6c5", num).Contains(c.ToString()))
						{
							num2 = 28;
							continue;
						}
						goto IL_0393;
					}
					case 9:
						if (A_0.Contains(PdfNamedAction.b("푿\ueb81\ue983\ue385ﮇ", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_0420;
					case 10:
						if (A_0.Contains(PdfNamedAction.b("퉿\ue781\ue383\uf385\ue487\ueb89ﺋ", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_017D;
					case 11:
						goto IL_04A8;
					case 12:
						A_0 = PdfNamedAction.b("쉿\ued81\ueb83\ued85ﮇ\ue289\ue98b\ue28d\uf68f늑잓\uef95\uf597\uf899\uf39b\uf29d肟閡", num);
						num2 = 19;
						continue;
					case 13:
						A_0 = PdfNamedAction.b("푿\ueb81\ue983\ue385ﮇꪉ슋\ueb8d\ue78f늑욓秊\uf597ﮙ\uf29b", num);
						num2 = 1;
						continue;
					case 14:
						goto IL_041B;
					case 15:
						if (A_0.Contains(PdfNamedAction.b("쥿\uf681\ue583\uea85\ue187\ue989", num)))
						{
							num2 = 25;
							continue;
						}
						goto IL_04F2;
					case 16:
						if (num3 >= text.Length)
						{
							num2 = 24;
							continue;
						}
						if (true)
						{
						}
						text3 = text.Substring(num3, 1);
						num2 = 32;
						continue;
					case 17:
						if (A_0.Contains(PdfNamedAction.b("쉿\ued81\ue883\ue285", num)))
						{
							num2 = 30;
							continue;
						}
						num2 = 15;
						continue;
					case 18:
						goto IL_0268;
					case 19:
						goto IL_01FC;
					case 20:
						if (num3 > 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0393;
					case 21:
						num2 = 20;
						continue;
					case 22:
						goto IL_0310;
					case 23:
						goto IL_0393;
					case 24:
					{
						A_0 = string.Empty;
						string[] array = array2;
						int num4 = 0;
						num2 = 18;
						continue;
					}
					case 25:
						A_0 = A_0.Replace(PdfNamedAction.b("쥿\uf681\ue583\uea85\ue187\ue989", num), "");
						num2 = 22;
						continue;
					case 26:
						goto IL_0315;
					case 27:
						text = text.Replace(PdfNamedAction.b("ꍿ낁뒃", num), PdfNamedAction.b("ꁿ", num));
						num2 = 11;
						continue;
					case 28:
					{
						num5++;
						string[] array3 = new string[num5 + 1];
						Array.Copy(array2, 0, array3, 0, num5);
						array2 = array3;
						num2 = 23;
						continue;
					}
					case 29:
						if (text.Contains(PdfNamedAction.b("ꍿ낁뒃", num)))
						{
							num2 = 27;
							continue;
						}
						goto IL_04A8;
					case 30:
						A_0 = A_0.Replace(PdfNamedAction.b("쉿\ued81\ue883\ue285", num), "");
						num2 = 2;
						continue;
					case 31:
						goto IL_0268;
					case 32:
						if (PdfNamedAction.b("셿삁잃슅춇첉쮋욍\ud98f\ud891\udf93\uda95햗풙펛캝\uf19f\uf0a1\uf7a3\uf2a5ﶧﲩﮫ\uf6ad\ue9af\ue8b1薳蒵讷躹覻袽\uf7bf贈ﷃ\uf6c5", num).Contains(text3))
						{
							num2 = 21;
							continue;
						}
						goto IL_0393;
					}
					break;
					IL_017D:
					num2 = 17;
					continue;
					IL_01FC:
					num2 = 10;
					continue;
					IL_0268:
					num2 = 6;
					continue;
					IL_0315:
					num2 = 16;
					continue;
					IL_0393:
					string[] array4;
					IntPtr intPtr;
					(array4 = array2)[(int)(intPtr = (IntPtr)num5)] = array4[(int)intPtr] + text3;
					num3++;
					num2 = 4;
					continue;
					IL_0420:
					num2 = 0;
					continue;
					IL_04A8:
					array2 = new string[] { "" };
					num5 = 0;
					num3 = 0;
					num2 = 26;
				}
			}
			IL_02E4:
			IL_0310:
			IL_041B:
			IL_04F2:
			A_0 = A_0.Trim();
			return A_0;
		}
	}

	// Token: 0x06006062 RID: 24674 RVA: 0x004C3A80 File Offset: 0x004C2A80
	internal void ᜃ(string A_0)
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00E1;
			case 1:
				if (A_0.Contains(PdfNamedAction.b("캋\ue18dﲏ\uf691", num)))
				{
					num2 = 6;
					continue;
				}
				if (true)
				{
				}
				num2 = 2;
				continue;
			case 2:
				if (A_0.Contains(PdfNamedAction.b("얋揄\uf18fﺑﶓ\uf595", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_00E1;
			case 3:
				this.ᜀ(FontStyle.Italic);
				num2 = 0;
				continue;
			case 5:
				goto IL_0053;
			case 6:
				goto IL_00DF;
			}
			if (A_0.Contains(PdfNamedAction.b("\ude8b\ueb8d\uf78f\ue791\uf893\uf795\uea97", num)))
			{
				num2 = 5;
				continue;
			}
			num2 = 1;
			continue;
			IL_00E1:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00F7;
			}
		}
		IL_0053:
		this.ᜀ(FontStyle.Regular);
		return;
		IL_00DF:
		this.ᜀ(FontStyle.Bold);
		return;
		IL_00F7:
		if (false)
		{
		}
	}

	// Token: 0x06006063 RID: 24675 RVA: 0x004C3B8C File Offset: 0x004C2B8C
	internal FontStyle ᜊ()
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

	// Token: 0x06006064 RID: 24676 RVA: 0x004C3BD0 File Offset: 0x004C2BD0
	internal void ᜀ(FontStyle A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06006065 RID: 24677 RVA: 0x004C3C14 File Offset: 0x004C2C14
	private Font ᜀ(string A_0, float A_1, FontStyle A_2)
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
		return new Font(A_0, A_1, A_2);
	}

	// Token: 0x06006066 RID: 24678 RVA: 0x004C3C58 File Offset: 0x004C2C58
	internal void ᜁ(Graphics A_0, spr\u21BB A_1, bool A_2)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005D:
			if (!this.ᜃ().\u1713())
			{
				goto IL_0102;
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_003C;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				num = 5;
				continue;
			case 1:
				num = 2;
				continue;
			case 2:
				if (!this.ᜉ())
				{
					num = 0;
					continue;
				}
				goto IL_0102;
			case 3:
				goto IL_005D;
			case 4:
				goto IL_00D6;
			case 5:
				if (this.ᜃ().ᜈ())
				{
					num = 4;
					continue;
				}
				goto IL_0102;
			}
			goto IL_003C;
		}
		IL_00D6:
		PointF pointF = new PointF(A_1.ᜐ().X, A_1.ᜐ().Y - A_1.ᜋ());
		this.ᜃ().ᜀ(A_1, this, A_0, pointF);
		return;
		IL_003C:
		if (true)
		{
		}
		this.ᜄ(Math.Abs(this.ᜆ()));
		num = 3;
		goto IL_001E;
		IL_0102:
		this.ᜀ(A_0, A_1, A_2);
	}

	// Token: 0x06006067 RID: 24679 RVA: 0x004C3D70 File Offset: 0x004C2D70
	private void ᜀ(Graphics A_0, spr\u21BB A_1, bool A_2)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			GraphicsState graphicsState;
			for (;;)
			{
				IL_01A3:
				Font font = this.ᜃ().ᜁ(this.ᜆ());
				PointF pointF = new PointF(A_1.ᜐ().X, A_1.ᜐ().Y - A_1.ᜋ());
				graphicsState = A_0.Save();
				float num2 = A_0.Transform.Elements[0];
				float num3 = A_0.Transform.Elements[1];
				float num4 = A_0.Transform.Elements[2];
				float num5 = A_0.Transform.Elements[3];
				int num6 = 7;
				for (;;)
				{
					int num7;
					StringFormat stringFormat;
					string text;
					SizeF sizeF;
					StringFormat stringFormat2;
					List<float> list;
					float num9;
					int num10;
					float num11;
					SizeF sizeF2;
					int num12;
					string[] array;
					string text4;
					int length;
					string text5;
					int num13;
					int num15;
					string text6;
					int num17;
					int num20;
					string[] array2;
					string text7;
					int num21;
					switch (num6)
					{
					case 0:
						if (Math.Abs(num5) < 1f)
						{
							num6 = 86;
							continue;
						}
						goto IL_02EC;
					case 1:
						if (this.ᜃ().\u1713())
						{
							num6 = 12;
							continue;
						}
						goto IL_02BF;
					case 2:
						if (num7 >= 0)
						{
							num6 = 8;
							continue;
						}
						goto IL_0447;
					case 3:
						goto IL_0D8C;
					case 4:
						if (this.ᜂ().Length <= 0)
						{
							num6 = 5;
							continue;
						}
						num6 = 9;
						continue;
					case 5:
						return;
					case 6:
						num6 = 76;
						continue;
					case 7:
						if (num2 < 0f)
						{
							num6 = 95;
							continue;
						}
						goto IL_02EC;
					case 8:
						num6 = 93;
						continue;
					case 9:
						if (!this.ᜉ())
						{
							num6 = 30;
							continue;
						}
						num6 = 84;
						continue;
					case 10:
						if (this.ᜄ() != 0f)
						{
							num6 = 70;
							continue;
						}
						stringFormat = new StringFormat(StringFormat.GenericTypographic)
						{
							Alignment = StringAlignment.Near,
							LineAlignment = StringAlignment.Near,
							FormatFlags = (StringFormatFlags.FitBlackBox | StringFormatFlags.NoWrap | StringFormatFlags.LineLimit | StringFormatFlags.NoClip)
						};
						num6 = 53;
						continue;
					case 11:
						goto IL_07F1;
					case 12:
						this.ᜃ().ᜁ(this.ᜃ().ᜍ(text), this.ᜃ().ᜍ(this.ᜂ()));
						num6 = 57;
						continue;
					case 13:
						goto IL_0470;
					case 14:
					{
						float num8;
						sizeF = new SizeF(num8, 0f);
						string text2;
						A_0.DrawString(text2, font, new Pen(this.ᜅ()).Brush, pointF.X + this.ᜈ(), pointF.Y, stringFormat2);
						num6 = 88;
						continue;
					}
					case 15:
					{
						string text3;
						char c;
						text3 += c;
						num6 = 23;
						continue;
					}
					case 16:
						num9 = list[num7];
						num6 = 75;
						continue;
					case 17:
					{
						if (num10 >= text.Length)
						{
							num6 = 18;
							continue;
						}
						char c = text[num10];
						num6 = 44;
						continue;
					}
					case 18:
					{
						string text3;
						A_0.DrawString(text3, font, new Pen(this.ᜅ()).Brush, new RectangleF(pointF, new SizeF(num11 + 2f, sizeF2.Height + 2f)), stringFormat);
						num6 = 82;
						continue;
					}
					case 19:
						if (++num12 != array.Length)
						{
							num6 = 51;
							continue;
						}
						goto IL_0A98;
					case 20:
						goto IL_092E;
					case 21:
						if (this.ᜉ())
						{
							num6 = 62;
							continue;
						}
						goto IL_02BF;
					case 22:
						num6 = 83;
						continue;
					case 23:
						goto IL_0E2B;
					case 24:
						goto IL_0D71;
					case 25:
						goto IL_0A98;
					case 26:
						num6 = 27;
						continue;
					case 27:
					{
						if (this.ᜃ().ᜐ())
						{
							num6 = 52;
							continue;
						}
						length = text4.Length;
						float num8 = 0f;
						num6 = 73;
						continue;
					}
					case 28:
						goto IL_0470;
					case 29:
					{
						GraphicsState graphicsState2 = A_0.Save();
						float width = A_0.MeasureString(text5[num13].ToString(), font, PointF.Empty, stringFormat2).Width;
						sizeF = this.ᜀ(A_0, A_1, font, text5[num13].ToString(), (float)((int)this.ᜆ()), stringFormat2);
						float num14 = sizeF.Width / width;
						A_0.ScaleTransform(num14, 1f);
						char c2;
						A_0.DrawString(c2.ToString(), font, new Pen(this.ᜅ()).Brush, (pointF.X + this.ᜈ()) / num14, pointF.Y, stringFormat2);
						A_0.Restore(graphicsState2);
						num6 = 48;
						continue;
					}
					case 30:
						num6 = 91;
						continue;
					case 31:
						if (text.EndsWith(PdfNamedAction.b("ꁿ", num)))
						{
							num6 = 40;
							continue;
						}
						goto IL_092E;
					case 32:
						num6 = 77;
						continue;
					case 33:
						goto IL_08F5;
					case 34:
						goto IL_02EC;
					case 35:
					{
						if (num15 >= text6.Length)
						{
							num6 = 32;
							continue;
						}
						char c2 = text6[num15];
						num6 = 38;
						continue;
					}
					case 36:
						if (this.ᜃ().\u1713())
						{
							num6 = 60;
							continue;
						}
						goto IL_0E42;
					case 37:
						goto IL_0A6D;
					case 38:
						if (this.ᜃ().ᜐ())
						{
							num6 = 29;
							continue;
						}
						num6 = 42;
						continue;
					case 39:
						if (this.ᜃ().\u1713())
						{
							num6 = 72;
							continue;
						}
						goto IL_07F1;
					case 40:
						goto IL_0B1D;
					case 41:
					{
						if (true)
						{
						}
						int num16;
						if (list[num16] > 0f)
						{
							num6 = 69;
							continue;
						}
						goto IL_0A3A;
					}
					case 42:
					{
						if (this.ᜃ().\u1713())
						{
							num6 = 67;
							continue;
						}
						sizeF = this.ᜀ(A_0, A_1, font, this.ᜂ()[num17].ToString(), (float)((int)this.ᜆ()), stringFormat2);
						char c2;
						A_0.DrawString(c2.ToString(), font, new Pen(this.ᜅ()).Brush, pointF.X + this.ᜈ(), pointF.Y, stringFormat2);
						num6 = 28;
						continue;
					}
					case 43:
						goto IL_03E2;
					case 44:
					{
						char c;
						if (this.ᜃ().\u1718.Contains(c))
						{
							num6 = 15;
							continue;
						}
						goto IL_0E2B;
					}
					case 45:
						goto IL_0412;
					case 46:
						num6 = 80;
						continue;
					case 47:
						A_0.DrawString(text, font, new Pen(this.ᜅ()).Brush, new RectangleF(pointF, new SizeF(num11 + 2f, sizeF2.Height + 2f)), stringFormat);
						num6 = 24;
						continue;
					case 48:
						goto IL_0470;
					case 49:
						num6 = 61;
						continue;
					case 50:
						if (this.ᜄ() == 0f)
						{
							num6 = 26;
							continue;
						}
						goto IL_0D47;
					case 51:
						this.ᜃ(this.ᜈ() + (this.ᜇ() + num9 + this.ᜄ()));
						num6 = 25;
						continue;
					case 52:
						goto IL_0D47;
					case 53:
						if (!text.StartsWith(PdfNamedAction.b("ꁿ", num)))
						{
							num6 = 55;
							continue;
						}
						goto IL_0B1D;
					case 54:
						if (this.ᜉ())
						{
							num6 = 94;
							continue;
						}
						goto IL_0E42;
					case 55:
						num6 = 31;
						continue;
					case 56:
						goto IL_0E6F;
					case 57:
						goto IL_02BF;
					case 58:
						goto IL_0412;
					case 59:
						if (sizeF.Width > 0f)
						{
							num6 = 78;
							continue;
						}
						goto IL_0470;
					case 60:
					{
						string text3 = string.Empty;
						num10 = 0;
						num6 = 74;
						continue;
					}
					case 61:
						if (num3 == 0f)
						{
							num6 = 6;
							continue;
						}
						goto IL_02EC;
					case 62:
						num6 = 1;
						continue;
					case 63:
						goto IL_0E6F;
					case 64:
					{
						if (!this.ᜃ().ᜐ())
						{
							num6 = 47;
							continue;
						}
						GraphicsState graphicsState3 = A_0.Save();
						float width2 = A_0.MeasureString(text, font, PointF.Empty, new StringFormat()).Width;
						float num18 = this.ᜀ(A_0, A_1, font, this.ᜂ(), (float)((int)this.ᜆ()), stringFormat).Width / width2;
						A_0.ScaleTransform(num18, 1f);
						A_0.DrawString(text, font, new Pen(this.ᜅ()).Brush, (pointF.X + this.ᜈ()) / num18, pointF.Y, new StringFormat());
						A_0.Restore(graphicsState3);
						num6 = 92;
						continue;
					}
					case 65:
						if (num5 < 0f)
						{
							num6 = 46;
							continue;
						}
						goto IL_02EC;
					case 66:
						if (this.ᜇ() == 0f)
						{
							num6 = 81;
							continue;
						}
						goto IL_0987;
					case 67:
					{
						char c2;
						int num19 = text.IndexOf(c2);
						sizeF = new SizeF(list[num19], 0f);
						num6 = 59;
						continue;
					}
					case 68:
						if (num20 >= array2.Length)
						{
							num6 = 22;
							continue;
						}
						text4 = array2[num20];
						num6 = 50;
						continue;
					case 69:
					{
						float num8;
						int num16;
						num8 += list[num16];
						string text2;
						char c3;
						text2 += c3;
						num6 = 85;
						continue;
					}
					case 70:
						goto IL_0987;
					case 71:
						num6 = 0;
						continue;
					case 72:
						list = this.ᜃ().ᜀ(A_1, this, this.ᜂ(), (int)this.ᜆ());
						num6 = 11;
						continue;
					case 73:
						if (this.ᜃ().\u1713())
						{
							num6 = 89;
							continue;
						}
						sizeF = this.ᜀ(A_0, A_1, font, this.ᜂ().Substring(num17, length), (float)((int)this.ᜆ()), stringFormat2);
						A_0.DrawString(text4, font, new Pen(this.ᜅ()).Brush, pointF.X + this.ᜈ(), pointF.Y, stringFormat2);
						num6 = 43;
						continue;
					case 74:
						goto IL_0A6D;
					case 75:
						goto IL_0447;
					case 76:
						if (num4 == 0f)
						{
							num6 = 71;
							continue;
						}
						goto IL_02EC;
					case 77:
						goto IL_03AF;
					case 78:
					{
						char c2;
						A_0.DrawString(c2.ToString(), font, new Pen(this.ᜅ()).Brush, pointF.X + this.ᜈ(), pointF.Y, stringFormat2);
						num6 = 13;
						continue;
					}
					case 79:
						goto IL_03AF;
					case 80:
						if (Math.Abs(num2) < 1f)
						{
							num6 = 49;
							continue;
						}
						goto IL_02EC;
					case 81:
						num6 = 10;
						continue;
					case 82:
						goto IL_0D71;
					case 83:
						goto IL_04BA;
					case 84:
						text7 = this.ᜃ().ᜁ(this.ᜃ().ᜍ(this.ᜂ()), string.Empty, true);
						goto IL_0358;
					case 85:
						goto IL_0A3A;
					case 86:
						A_0.TranslateTransform(0f, this.ᜆ() * 2f);
						A_0.ScaleTransform(-1f, -1f);
						num6 = 34;
						continue;
					case 87:
					{
						string text8;
						if (num21 >= text8.Length)
						{
							num6 = 14;
							continue;
						}
						char c3 = text8[num21];
						int num16 = text.IndexOf(c3);
						num6 = 41;
						continue;
					}
					case 88:
						goto IL_03E2;
					case 89:
					{
						string text2 = string.Empty;
						string text8 = text4;
						num21 = 0;
						num6 = 45;
						continue;
					}
					case 90:
						goto IL_08F5;
					case 91:
						text7 = this.ᜂ();
						goto IL_0358;
					case 92:
						goto IL_0D71;
					case 93:
						if (list.Count > 0)
						{
							num6 = 16;
							continue;
						}
						goto IL_0447;
					case 94:
						num6 = 36;
						continue;
					case 95:
						num6 = 65;
						continue;
					}
					break;
					IL_02BF:
					num6 = 66;
					continue;
					IL_02EC:
					num6 = 4;
					continue;
					IL_0358:
					text = text7;
					num6 = 21;
					continue;
					IL_03AF:
					num17++;
					num6 = 19;
					continue;
					IL_03E2:
					this.ᜃ(this.ᜈ() + (sizeF.Width + this.ᜄ()));
					num17 += length;
					num6 = 79;
					continue;
					IL_0412:
					num6 = 87;
					continue;
					IL_0447:
					this.ᜀ();
					sizeF = SizeF.Empty;
					num17 = 0;
					array2 = array;
					num20 = 0;
					num6 = 33;
					continue;
					IL_0470:
					this.ᜃ(this.ᜈ() + (sizeF.Width + this.ᜄ()));
					num13++;
					num17++;
					num15++;
					num6 = 63;
					continue;
					IL_07F1:
					num12 = 0;
					num13 = 0;
					stringFormat2 = new StringFormat(StringFormat.GenericTypographic);
					stringFormat2.Alignment = StringAlignment.Near;
					stringFormat2.LineAlignment = StringAlignment.Near;
					stringFormat2.FormatFlags = StringFormatFlags.FitBlackBox | StringFormatFlags.NoWrap | StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
					StringFormat stringFormat3 = new StringFormat(StringFormat.GenericTypographic)
					{
						FormatFlags = StringFormatFlags.MeasureTrailingSpaces
					};
					array = this.ᜀ(text).Split(new char[] { ' ' });
					num9 = this.ᜀ(A_0, A_1, font, PdfNamedAction.b("ꁿ", num), (float)((int)this.ᜆ()), stringFormat3).Width;
					num7 = text.IndexOf(' ');
					num6 = 2;
					continue;
					IL_08F5:
					num6 = 68;
					continue;
					IL_092E:
					sizeF2 = this.ᜀ(A_0, A_1, font, this.ᜂ(), (float)((int)this.ᜆ()), stringFormat);
					num11 = sizeF2.Width / 100f * this.ᜀ();
					num6 = 54;
					continue;
					IL_0987:
					list = new List<float>();
					num6 = 39;
					continue;
					IL_0A3A:
					num21++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01A3;
					default:
						if (false)
						{
						}
						num6 = 58;
						continue;
					}
					IL_0A6D:
					num6 = 17;
					continue;
					IL_0A98:
					num20++;
					num6 = 90;
					continue;
					IL_0B1D:
					stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
					num6 = 20;
					continue;
					IL_0D47:
					num13 = 0;
					text5 = this.ᜃ().ᜍ(text4);
					text6 = text4;
					num15 = 0;
					num6 = 56;
					continue;
					IL_0D71:
					this.ᜃ(this.ᜈ() + num11);
					num6 = 3;
					continue;
					IL_0E2B:
					num10++;
					num6 = 37;
					continue;
					IL_0E42:
					num6 = 64;
					continue;
					IL_0E6F:
					num6 = 35;
				}
			}
			return;
			IL_04BA:
			IL_0D8C:
			A_0.Restore(graphicsState);
			return;
		}
		}
	}

	// Token: 0x06006068 RID: 24680 RVA: 0x004C4D90 File Offset: 0x004C3D90
	private void ᜀ(Graphics A_0, spr\u21BB A_1)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2 = 30;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					Type1CFont type1CFont;
					bool flag = Math.Abs(type1CFont.ᜋ.Elements[3] * 1000f) >= 1f;
					num2 = 36;
					continue;
				}
				case 1:
					num2 = 34;
					continue;
				case 2:
					num2 = 15;
					continue;
				case 3:
					goto IL_0309;
				case 4:
				{
					Type1CFont type1CFont2;
					if (type1CFont2 != null)
					{
						num2 = 35;
						continue;
					}
					goto IL_057B;
				}
				case 5:
				{
					Type1CFont type1CFont2 = this.ᜃ().\u1712 as Type1CFont;
					num2 = 4;
					continue;
				}
				case 6:
				{
					TTFFont ttffont = this.ᜃ().\u1712 as TTFFont;
					A_0.TranslateTransform(0f, (float)(-(float)(ttffont.Descriptor.Ascent + ttffont.Descriptor.Descent)) / 1000f);
					num2 = 7;
					continue;
				}
				case 7:
					return;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02C9;
					default:
						if (false)
						{
						}
						num2 = 11;
						continue;
					}
					break;
				case 9:
					if (this.ᜃ().\u1712.Subtype == PdfNamedAction.b("튅慎ﾉ\ue98b\uda8d\ue98f\ue291\uf193", num))
					{
						num2 = 6;
						continue;
					}
					return;
				case 10:
				{
					RectangleF fontBBox;
					if (fontBBox.Height != 0f)
					{
						num2 = 29;
						continue;
					}
					goto IL_057B;
				}
				case 11:
				{
					Type0Font type0Font;
					if (type0Font.ᜀ[0] is CIDFontType2)
					{
						num2 = 25;
						continue;
					}
					goto IL_0309;
				}
				case 12:
					if (this.ᜃ().\u1712 != null)
					{
						num2 = 31;
						continue;
					}
					return;
				case 13:
					if (this.ᜃ().\u1712.Subtype == PdfNamedAction.b("튅\uf187憎\ue98b뺍", num))
					{
						num2 = 24;
						continue;
					}
					goto IL_0309;
				case 14:
				{
					Type1CFont type1CFont;
					RectangleF fontBBox2 = type1CFont.Descriptor.FontBBox;
					num2 = 26;
					continue;
				}
				case 15:
					if (true)
					{
					}
					if (this.ᜃ().\u1712.Subtype == PdfNamedAction.b("튅\uf187憎\ue98b뾍", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_057B;
				case 16:
					num2 = 22;
					continue;
				case 17:
				{
					bool flag2;
					if (flag2)
					{
						num2 = 1;
						continue;
					}
					goto IL_057B;
				}
				case 18:
				{
					Type1CFont type1CFont;
					A_0.TranslateTransform(0f, A_1.ᜋ() * (type1CFont.Descriptor.FontBBox.Bottom * type1CFont.ᜋ.Elements[3]));
					num2 = 3;
					continue;
				}
				case 19:
					num2 = 13;
					continue;
				case 20:
					goto IL_057B;
				case 21:
					goto IL_0309;
				case 22:
				{
					Type1CFont type1CFont;
					if (type1CFont.ᜋ.Elements[3] != 0f)
					{
						num2 = 14;
						continue;
					}
					goto IL_0309;
				}
				case 23:
				{
					Type0Font type0Font;
					A_0.TranslateTransform(0f, (float)(-(float)(type0Font.ᜀ[0].Descriptor.Ascent + type0Font.ᜀ[0].Descriptor.Descent)) / 1000f);
					num2 = 21;
					continue;
				}
				case 24:
				{
					Type0Font type0Font = this.ᜃ().\u1712 as Type0Font;
					num2 = 27;
					continue;
				}
				case 25:
					goto IL_02C9;
				case 26:
				{
					RectangleF fontBBox2;
					if (fontBBox2.Height != 0f)
					{
						num2 = 18;
						continue;
					}
					goto IL_0309;
				}
				case 27:
				{
					Type0Font type0Font;
					if (type0Font != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0309;
				}
				case 28:
				{
					Type0Font type0Font;
					if ((type0Font.ᜀ[0] as CIDFontType2).ᜀ != null)
					{
						num2 = 23;
						continue;
					}
					Type1CFont type1CFont = (type0Font.ᜀ[0] as CIDFontType2).ᜁ;
					num2 = 33;
					continue;
				}
				case 29:
				{
					Type1CFont type1CFont2;
					A_0.TranslateTransform(0f, A_1.ᜋ() * (type1CFont2.Descriptor.FontBBox.Bottom / type1CFont2.Descriptor.FontBBox.Height / type1CFont2.ᜋ.Elements[3] / 1000f) * 1f);
					num2 = 20;
					continue;
				}
				case 31:
					num2 = 9;
					continue;
				case 32:
				{
					Type1CFont type1CFont2;
					RectangleF fontBBox = type1CFont2.Descriptor.FontBBox;
					num2 = 10;
					continue;
				}
				case 33:
				{
					Type1CFont type1CFont;
					if (type1CFont != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_0309;
				}
				case 34:
				{
					Type1CFont type1CFont2;
					if (type1CFont2.ᜋ.Elements[3] != 0f)
					{
						num2 = 32;
						continue;
					}
					goto IL_057B;
				}
				case 35:
				{
					Type1CFont type1CFont2;
					bool flag2 = Math.Abs(type1CFont2.ᜋ.Elements[3] * 1000f) >= 0.5f;
					num2 = 17;
					continue;
				}
				case 36:
				{
					bool flag;
					if (flag)
					{
						num2 = 16;
						continue;
					}
					goto IL_0309;
				}
				case 37:
					if (this.ᜃ().\u1712 != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_0309;
				}
				if (this.ᜃ().\u1712 != null)
				{
					num2 = 2;
					continue;
				}
				goto IL_057B;
				IL_02C9:
				num2 = 28;
				continue;
				IL_0309:
				num2 = 12;
				continue;
				IL_057B:
				num2 = 37;
			}
			return;
		}
		}
	}

	// Token: 0x06006069 RID: 24681 RVA: 0x004C5390 File Offset: 0x004C4390
	private SizeF ᜀ(Graphics A_0, spr\u21BB A_1, Font A_2, string A_3, float A_4, StringFormat A_5)
	{
		float num = (float)this.ᜃ().ᜁ(A_1, this, A_3, (int)A_4);
		if (num > 0f)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				return new SizeF(num, A_4);
			}
		}
		return A_0.MeasureString(A_3, A_2, PointF.Empty, A_5);
	}

	// Token: 0x0600606A RID: 24682 RVA: 0x004C5404 File Offset: 0x004C4404
	private string ᜀ(string A_0)
	{
		int num = 17;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = -1;
				int num3 = 22;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 14;
						continue;
					case 1:
						if (A_0.Length > num2 + 1)
						{
							num3 = 7;
							continue;
						}
						A_0 = A_0.Remove(num2, 1);
						num2 = -1;
						num3 = 21;
						continue;
					case 2:
					{
						string text;
						if (!(text == PdfNamedAction.b("ꞎ", num)))
						{
							num3 = 0;
							continue;
						}
						goto IL_00B8;
					}
					case 3:
						if (A_0.Contains('\0'.ToString()))
						{
							num3 = 18;
							continue;
						}
						return A_0;
					case 4:
						A_0 = A_0.Replace(PdfNamedAction.b("薎", num), "");
						num3 = 23;
						continue;
					case 5:
					{
						string text;
						if (text == PdfNamedAction.b("薎", num))
						{
							num3 = 11;
							continue;
						}
						goto IL_0094;
					}
					case 6:
						if (num2 >= 0)
						{
							num3 = 16;
							continue;
						}
						goto IL_0094;
					case 7:
					{
						string text = A_0[num2 + 1].ToString();
						num3 = 6;
						continue;
					}
					case 8:
						num3 = 1;
						continue;
					case 9:
						if (num2 < 0)
						{
							goto IL_00A7;
						}
						goto IL_02A2;
					case 10:
						return A_0;
					case 11:
						goto IL_00B8;
					case 12:
						if (A_0.Contains(PdfNamedAction.b("薎", num)))
						{
							num3 = 4;
							continue;
						}
						goto IL_0221;
					case 13:
						num3 = 5;
						continue;
					case 14:
					{
						string text;
						if (!(text == PdfNamedAction.b("Ꚏ", num)))
						{
							num3 = 13;
							continue;
						}
						goto IL_00B8;
					}
					case 15:
					{
						string text;
						if (!(text == PdfNamedAction.b("펎", num)))
						{
							num3 = 20;
							continue;
						}
						goto IL_00B8;
					}
					case 16:
						num3 = 15;
						continue;
					case 17:
						num3 = 12;
						continue;
					case 18:
						A_0 = A_0.Replace('\0'.ToString(), string.Empty);
						num3 = 10;
						continue;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A7;
						default:
							if (false)
							{
							}
							if (num2 >= 0)
							{
								num3 = 8;
								continue;
							}
							goto IL_0094;
						}
						break;
					case 20:
						num3 = 2;
						continue;
					case 21:
						goto IL_0094;
					case 22:
						goto IL_02A2;
					case 23:
						goto IL_0221;
					case 24:
						goto IL_0094;
					}
					break;
					IL_0094:
					num3 = 9;
					continue;
					IL_00A7:
					num3 = 17;
					continue;
					IL_00B8:
					A_0 = A_0.Remove(num2, 1);
					num3 = 24;
					continue;
					IL_0221:
					num3 = 3;
					continue;
					IL_02A2:
					if (true)
					{
					}
					num2 = A_0.IndexOf(PdfNamedAction.b("펎", num), num2 + 1);
					num3 = 19;
				}
			}
			return A_0;
		}
	}

	// Token: 0x0600606B RID: 24683 RVA: 0x004C5754 File Offset: 0x004C4754
	internal Color ᜅ()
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
		return this.ᜀ;
	}

	// Token: 0x0600606C RID: 24684 RVA: 0x004C5798 File Offset: 0x004C4798
	internal void ᜀ(Color A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x0600606D RID: 24685 RVA: 0x004C57DC File Offset: 0x004C47DC
	internal string ᜁ()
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

	// Token: 0x0600606E RID: 24686 RVA: 0x004C5820 File Offset: 0x004C4820
	internal void ᜄ(string A_0)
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
		this.ᜃ(A_0);
		this.ᜁ = spr\u1DFB.ᜁ(A_0);
	}

	// Token: 0x0600606F RID: 24687 RVA: 0x004C5870 File Offset: 0x004C4870
	internal float ᜆ()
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

	// Token: 0x06006070 RID: 24688 RVA: 0x004C58B4 File Offset: 0x004C48B4
	internal void ᜄ(float A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06006071 RID: 24689 RVA: 0x004C58F8 File Offset: 0x004C48F8
	internal string ᜂ()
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
		return this.ᜄ;
	}

	// Token: 0x06006072 RID: 24690 RVA: 0x004C593C File Offset: 0x004C493C
	internal void ᜂ(string A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06006073 RID: 24691 RVA: 0x004C5980 File Offset: 0x004C4980
	internal float ᜀ()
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
		return this.ᜅ;
	}

	// Token: 0x06006074 RID: 24692 RVA: 0x004C59C4 File Offset: 0x004C49C4
	internal void ᜁ(float A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06006075 RID: 24693 RVA: 0x004C5A08 File Offset: 0x004C4A08
	internal float ᜇ()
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
		return this.ᜆ;
	}

	// Token: 0x06006076 RID: 24694 RVA: 0x004C5A4C File Offset: 0x004C4A4C
	internal void ᜂ(float A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06006077 RID: 24695 RVA: 0x004C5A90 File Offset: 0x004C4A90
	internal spr\u2283 ᜃ()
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
		return this.ᜊ;
	}

	// Token: 0x06006078 RID: 24696 RVA: 0x004C5AD4 File Offset: 0x004C4AD4
	internal void ᜀ(spr\u2283 A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x06006079 RID: 24697 RVA: 0x004C5B18 File Offset: 0x004C4B18
	internal float ᜈ()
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
		return this.ᜈ;
	}

	// Token: 0x0600607A RID: 24698 RVA: 0x004C5B5C File Offset: 0x004C4B5C
	internal void ᜃ(float A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x0600607B RID: 24699 RVA: 0x004C5BA0 File Offset: 0x004C4BA0
	internal float ᜄ()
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
		return this.ᜇ;
	}

	// Token: 0x0600607C RID: 24700 RVA: 0x004C5BE4 File Offset: 0x004C4BE4
	internal void ᜀ(float A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x0600607D RID: 24701 RVA: 0x004C5C28 File Offset: 0x004C4C28
	internal bool ᜉ()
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
		return this.ᜉ;
	}

	// Token: 0x0600607E RID: 24702 RVA: 0x004C5C6C File Offset: 0x004C4C6C
	internal void ᜀ(bool A_0)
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
		this.ᜉ = A_0;
	}

	// Token: 0x04004305 RID: 17157
	internal Color ᜀ;

	// Token: 0x04004306 RID: 17158
	internal string ᜁ;

	// Token: 0x04004307 RID: 17159
	internal float ᜂ;

	// Token: 0x04004308 RID: 17160
	internal FontStyle ᜃ;

	// Token: 0x04004309 RID: 17161
	internal string ᜄ;

	// Token: 0x0400430A RID: 17162
	internal float ᜅ;

	// Token: 0x0400430B RID: 17163
	internal float ᜆ;

	// Token: 0x0400430C RID: 17164
	internal float ᜇ;

	// Token: 0x0400430D RID: 17165
	internal float ᜈ;

	// Token: 0x0400430E RID: 17166
	internal bool ᜉ;

	// Token: 0x0400430F RID: 17167
	internal spr\u2283 ᜊ;
}
