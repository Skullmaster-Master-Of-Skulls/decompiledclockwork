using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Doc.Fields.Shape;

// Token: 0x0200034D RID: 845
internal class sprᣛ
{
	// Token: 0x06002D1F RID: 11551 RVA: 0x002B4BCC File Offset: 0x002B3BCC
	internal sprᣛ(spr\u25AC A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06002D20 RID: 11552 RVA: 0x002B4BF4 File Offset: 0x002B3BF4
	internal SizeF ᜁ(sprṏ A_0)
	{
		switch (0)
		{
		default:
		{
			float num3;
			float num4;
			for (;;)
			{
				spr\u24A6 spr_u24A = new spr\u24A6();
				this.ᜀ(A_0, spr_u24A);
				sprᴐ sprᴐ = A_0.ᜉ().ᜧ();
				SizeF size = this.ᜀ.Size;
				float num = sprᣛ.ᜀ(A_0.ᜉ());
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 2;
						continue;
					case 1:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 2:
						goto IL_00A3;
					case 3:
						IL_018F:
						goto IL_00B3;
					case 4:
						if (num == -90f)
						{
							num2 = 5;
							continue;
						}
						goto IL_00B3;
					case 5:
						goto IL_016E;
					case 6:
						goto IL_0169;
					case 7:
						if ((double)num3 <= A_0.ᜉ().\u177D())
						{
							num2 = 0;
							continue;
						}
						num2 = 6;
						continue;
					case 8:
						if (num != 90f)
						{
							num2 = 1;
							continue;
						}
						goto IL_016E;
					}
					break;
					IL_00B3:
					num3 = (float)((double)size.Width + sprᴐ.ᜃ() + sprᴐ.ᜂ());
					num4 = (float)((double)size.Height + sprᴐ.ᜅ() + sprᴐ.ᜁ());
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_018F;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					IL_016E:
					size = new SizeF(size.Height, size.Width);
					num2 = 3;
				}
			}
			IL_00A3:
			float num5 = (float)A_0.ᜉ().\u177D();
			goto IL_0194;
			IL_0169:
			num5 = (float)((double)num3);
			IL_0194:
			return new SizeF(num5, num4);
		}
		}
	}

	// Token: 0x06002D21 RID: 11553 RVA: 0x002B4DA0 File Offset: 0x002B3DA0
	internal void ᜀ(sprṏ A_0, spr\u24A6 A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			spr\u24A6 spr_u24A;
			spr\u1937 spr_u;
			float num2;
			float width;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = 3;
					continue;
				case 1:
					goto IL_00F4;
				case 2:
					if (spr_u24A != null)
					{
						goto IL_00F7;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0085;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 3:
					if (!this.ᜁ.ᜀ(A_0.ᜉ()))
					{
						num = 1;
						continue;
					}
					spr_u = A_0.ᜉ();
					num2 = sprᣛ.ᜀ(spr_u);
					this.ᜀ = sprᣛ.ᜀ(A_0, num2);
					width = this.ᜀ.Width;
					spr_u24A = this.ᜀ(A_0);
					goto IL_0085;
				case 4:
					return;
				}
				if (this.ᜁ != null)
				{
					num = 0;
					continue;
				}
				return;
				IL_0085:
				num = 2;
			}
			return;
			IL_00F4:
			return;
			IL_00F7:
			spr_u24A.ᜀ(this.ᜀ(num2));
			sprᝪ sprᝪ = this.ᜁ(spr_u);
			spr_u24A.ᜀ(spr\u1B70.ᜀ(new RectangleF(-sprᝪ.ᜁ(), 0f, sprᝪ.ᜁ() + sprᝪ.ᜀ() + width, this.ᜀ.Height)));
			A_1.ᜁ(spr_u24A);
			return;
		}
		}
	}

	// Token: 0x06002D22 RID: 11554 RVA: 0x002B4EFC File Offset: 0x002B3EFC
	private sprᝪ ᜁ(spr\u1937 A_0)
	{
		switch (0)
		{
		default:
		{
			float num2;
			float num3;
			for (;;)
			{
				sprᴐ sprᴐ = A_0.ᜧ();
				LayoutFlow layoutFlow = sprᴐ.ᜀ();
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00C7;
					case 1:
						num = 2;
						continue;
					case 2:
						if (true)
						{
						}
						num2 = (float)sprᴐ.ᜃ();
						num3 = (float)sprᴐ.ᜂ();
						num = 4;
						continue;
					case 3:
						goto IL_00A9;
					case 4:
						goto IL_00FB;
					case 5:
						switch (layoutFlow)
						{
						case LayoutFlow.TopToBottomIdeographic:
						case LayoutFlow.TopToBottom:
							num2 = (float)sprᴐ.ᜅ();
							num3 = (float)sprᴐ.ᜁ();
							num = 0;
							continue;
						case LayoutFlow.BottomToTop:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = (float)sprᴐ.ᜁ();
								num3 = (float)sprᴐ.ᜅ();
								num = 3;
								continue;
							}
							break;
						}
						num = 1;
						continue;
					}
					break;
				}
			}
			IL_00A9:
			IL_00C7:
			IL_00FB:
			float num4 = (float)(5.0 + A_0.ᝅ());
			return new sprᝪ(num2 + num4, num3 + num4);
		}
		}
	}

	// Token: 0x06002D23 RID: 11555 RVA: 0x002B5024 File Offset: 0x002B4024
	internal bool ᜀ()
	{
		if (this.ᜁ != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0030;
			}
			if (false)
			{
			}
			IL_0030:
			if (true)
			{
			}
			return this.ᜁ.ᜃ();
		}
		return false;
	}

	// Token: 0x06002D24 RID: 11556 RVA: 0x002B5078 File Offset: 0x002B4078
	private spr\u24A6 ᜀ(sprṏ A_0)
	{
		switch (0)
		{
		default:
		{
			object obj;
			float y;
			Color color2;
			for (;;)
			{
				spr\u1937 spr_u = A_0.ᜉ();
				float num = Math.Max(0f, this.ᜀ.Width);
				float num2 = Math.Max(0f, this.ᜀ.Height);
				int num3 = 2;
				for (;;)
				{
					Color color;
					switch (num3)
					{
					case 0:
						color = Color.Empty;
						goto IL_00E5;
					case 1:
						if (!this.ᜀ())
						{
							num3 = 8;
							continue;
						}
						goto IL_010C;
					case 2:
					{
						spr\u25AC spr_u25AC = this.ᜁ;
						if (spr_u.ᜧ().ᜇ() != TextBoxWrapMode.None)
						{
							goto IL_0158;
						}
						if (!spr_u.ᜧ().ᜆ())
						{
							goto IL_0158;
						}
						float num4 = 0f;
						IL_0171:
						spr_u25AC.ᜁ(num4);
						this.ᜁ.ᜀ(num2);
						obj = this.ᜁ.ᜀ(spr_u, new spr\u230C());
						y = this.ᜀ.Y;
						this.ᜀ(A_0.ᜉ().ᜧ().ᜄ());
						num3 = 11;
						continue;
						IL_0158:
						num4 = num;
						goto IL_0171;
					}
					case 3:
						color = spr_u.\u1738();
						goto IL_00E5;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AB;
						default:
							if (false)
							{
							}
							this.ᜀ = new RectangleF(this.ᜀ.Location, new SizeF(this.ᜁ.ᜂ(), this.ᜀ.Height));
							num3 = 14;
							continue;
						}
						break;
					case 5:
						num3 = 1;
						continue;
					case 6:
						goto IL_00AB;
					case 7:
						goto IL_0253;
					case 8:
						this.ᜀ = new RectangleF(this.ᜀ.Location, new SizeF(this.ᜁ.ᜂ(), this.ᜁ.ᜀ()));
						num3 = 7;
						continue;
					case 9:
						if (true)
						{
						}
						num3 = 10;
						continue;
					case 10:
						if (spr_u.ᜦ().ᜉ() != FillType.Solid)
						{
							num3 = 6;
							continue;
						}
						num3 = 3;
						continue;
					case 11:
						if (spr_u.ᝆ())
						{
							num3 = 9;
							continue;
						}
						goto IL_00AB;
					case 12:
						if (this.ᜁ.ᜂ() > this.ᜀ.Width)
						{
							num3 = 4;
							continue;
						}
						goto IL_02B0;
					case 13:
						if (spr_u.ᜟ())
						{
							num3 = 5;
							continue;
						}
						goto IL_010C;
					case 14:
						goto IL_02AE;
					}
					break;
					IL_00AB:
					num3 = 0;
					continue;
					IL_00E5:
					color2 = color;
					num3 = 13;
					continue;
					IL_010C:
					num3 = 12;
				}
			}
			IL_0253:
			IL_02AE:
			IL_02B0:
			return this.ᜁ.ᜀ(obj, new SizeF(this.ᜁ.ᜂ(), this.ᜁ.ᜀ()), this.ᜀ.Height - this.ᜀ.Y + y, color2);
		}
		}
	}

	// Token: 0x06002D25 RID: 11557 RVA: 0x002B537C File Offset: 0x002B437C
	private void ᜀ(TextBoxAnchor A_0)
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
		PointF pointF = sprᣛ.ᜀ(this.ᜀ, new SizeF(this.ᜁ.ᜂ(), this.ᜁ.ᜀ()), A_0);
		this.ᜀ = new RectangleF(pointF, this.ᜀ.Size);
	}

	// Token: 0x06002D26 RID: 11558 RVA: 0x002B53F8 File Offset: 0x002B43F8
	internal static RectangleF ᜀ(sprṏ A_0, float A_1)
	{
		switch (0)
		{
		default:
		{
			PointF pointF;
			SizeF sizeF;
			for (;;)
			{
				RectangleF rectangleF = A_0.ᜑ();
				spr\u1BA8 spr_u1BA = A_0.ᜈ();
				spr\u1937 spr_u = A_0.ᜉ();
				float num = (float)spr_u.ᝅ();
				int num2 = 1;
				for (;;)
				{
					float height;
					float num3;
					float num5;
					float num4;
					float num6;
					float width;
					float num8;
					float num9;
					switch (num2)
					{
					case 0:
						if (height != 0f)
						{
							num2 = 12;
							continue;
						}
						num2 = 14;
						continue;
					case 1:
						if (num > 1f)
						{
							num2 = 5;
							continue;
						}
						goto IL_01F1;
					case 2:
						num3 = 1f;
						goto IL_037B;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_033D;
						}
						if (false)
						{
						}
						if (spr\u1BA8.ᜀ(spr_u))
						{
							num2 = 9;
							continue;
						}
						goto IL_03D9;
					case 4:
						num4 = num5 / height;
						goto IL_0208;
					case 5:
						goto IL_033D;
					case 6:
						goto IL_00AF;
					case 7:
						num3 = num6 / width;
						goto IL_037B;
					case 8:
						goto IL_03D7;
					case 9:
					{
						float num7 = (num8 - num9) * 0.5f;
						pointF = new PointF(pointF.X - num7, pointF.Y + num7);
						num2 = 8;
						continue;
					}
					case 10:
						num2 = 7;
						continue;
					case 11:
						if (!spr_u.\u171D())
						{
							num2 = 13;
							continue;
						}
						goto IL_00AF;
					case 12:
						num2 = 4;
						continue;
					case 13:
						goto IL_01F1;
					case 14:
						num4 = 1f;
						goto IL_0208;
					case 15:
						if (true)
						{
						}
						if (width != 0f)
						{
							num2 = 10;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
					IL_00AF:
					float num10 = num * 0.5f;
					float num11 = rectangleF.X;
					float num12 = rectangleF.Y;
					num9 = rectangleF.Width;
					num8 = rectangleF.Height;
					float num13 = num11 + num9;
					float num14 = num12 + num8;
					width = A_0.ᜍ().Width;
					height = A_0.ᜍ().Height;
					float num15 = (float)spr_u.ᜧ().ᜃ() + num10;
					float num16 = (float)spr_u.ᜧ().ᜅ() + num10;
					float num17 = (float)spr_u.ᜧ().ᜂ() + num10;
					float num18 = (float)spr_u.ᜧ().ᜁ() + num10;
					num6 = (float)spr_u.\u1776();
					num5 = (float)spr_u.ឍ();
					float num19 = width - num15 - num17;
					float num20 = height - num16 - num18;
					float num21 = num11 / num6;
					float num22 = num13 / num6;
					float num23 = num12 / num5;
					float num24 = num14 / num5;
					float num25 = num19 * num21 + num15;
					float num26 = num19 * num22 + num15;
					float num27 = num20 * num23 + num16;
					float num28 = num20 * num24 + num16;
					num2 = 15;
					continue;
					IL_01F1:
					num = 0f;
					num2 = 6;
					continue;
					IL_0208:
					float num29 = num4;
					float num30;
					num11 = num25 * num30 + num10;
					num13 = num26 * num30 + num10;
					num12 = num27 * num29 - num10;
					num14 = num28 * num29 - num10;
					PointF[] array = new PointF[]
					{
						new PointF(num11, num12),
						new PointF(num13, num14)
					};
					spr_u1BA.ᜀ(array, true);
					num9 = array[1].X - array[0].X;
					num8 = array[1].Y - array[0].Y;
					sizeF = sprᣛ.ᜀ(spr_u, num9, num8, A_1);
					pointF = array[0];
					num2 = 3;
					continue;
					IL_033D:
					num2 = 11;
					continue;
					IL_037B:
					num30 = num3;
					num2 = 0;
				}
			}
			IL_03D7:
			IL_03D9:
			return new RectangleF(pointF, sizeF);
		}
		}
	}

	// Token: 0x06002D27 RID: 11559 RVA: 0x002B57E8 File Offset: 0x002B47E8
	private static PointF ᜀ(RectangleF A_0, SizeF A_1, TextBoxAnchor A_2)
	{
		PointF location;
		for (;;)
		{
			SizeF size = A_0.Size;
			location = A_0.Location;
			int num = 0;
			for (;;)
			{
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
						if (size.Height <= A_1.Height)
						{
							num = 5;
							continue;
						}
						break;
					}
					num = 1;
					continue;
				case 1:
					switch (A_2)
					{
					case TextBoxAnchor.Top:
					case TextBoxAnchor.TopCentered:
					case TextBoxAnchor.MiddleCentered:
					case TextBoxAnchor.BottomCentered:
					case TextBoxAnchor.TopBaseline:
					case TextBoxAnchor.BottomBaseline:
					case TextBoxAnchor.TopCenteredBaseline:
					case TextBoxAnchor.BottomCenteredBaseline:
						return location;
					case TextBoxAnchor.Middle:
						location = new PointF(location.X, location.Y + (size.Height - A_1.Height) * 0.5f);
						num = 4;
						continue;
					case TextBoxAnchor.Bottom:
						location = new PointF(location.X, location.Y + (size.Height - A_1.Height));
						num = 6;
						continue;
					default:
						num = 2;
						continue;
					}
					break;
				case 2:
					num = 3;
					continue;
				case 3:
					goto IL_00B3;
				case 4:
					return location;
				case 5:
					goto IL_0070;
				case 6:
					goto IL_00A3;
				}
				break;
			}
		}
		IL_0070:
		if (true)
		{
		}
		return location;
		IL_00A3:
		return location;
		IL_00B3:
		throw new ArgumentOutOfRangeException();
	}

	// Token: 0x06002D28 RID: 11560 RVA: 0x002B5948 File Offset: 0x002B4948
	internal static float ᜀ(spr\u1937 A_0)
	{
		for (;;)
		{
			IL_0038:
			LayoutFlow layoutFlow = A_0.ᜧ().ᜀ();
			int num = 0;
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
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						switch (layoutFlow)
						{
						case LayoutFlow.TopToBottomIdeographic:
						case LayoutFlow.TopToBottom:
							goto IL_007A;
						case LayoutFlow.BottomToTop:
							goto IL_006A;
						default:
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0080;
					case 2:
						goto IL_008B;
					}
					goto IL_0038;
				}
				IL_0080:
				num = 2;
			}
		}
		IL_006A:
		return -90f;
		IL_007A:
		return 90f;
		IL_008B:
		return 0f;
	}

	// Token: 0x06002D29 RID: 11561 RVA: 0x002B59E8 File Offset: 0x002B49E8
	private static SizeF ᜀ(spr\u1937 A_0, float A_1, float A_2, float A_3)
	{
		float num;
		float num2;
		for (;;)
		{
			IL_0030:
			num = A_1;
			num2 = A_2;
			int num3 = 1;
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
					switch (num3)
					{
					case 0:
						goto IL_0078;
					case 1:
						goto IL_003C;
					case 2:
						num = A_2;
						num2 = A_1;
						if (true)
						{
						}
						num3 = 0;
						continue;
					}
					goto IL_0030;
				}
				IL_003C:
				if (!((A_3 != 0f) ^ spr\u1BA8.ᜀ(A_0)))
				{
					goto IL_007A;
				}
				num3 = 2;
			}
		}
		IL_0078:
		IL_007A:
		return new SizeF(num, num2);
	}

	// Token: 0x06002D2A RID: 11562 RVA: 0x002B5A78 File Offset: 0x002B4A78
	private spr\u25FD ᜀ(float A_0)
	{
		spr\u25FD spr_u25FD;
		for (;;)
		{
			spr_u25FD = new spr\u25FD();
			spr_u25FD.ᜀ(A_0, MatrixOrder.Append);
			int num = 3;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (A_0 == -90f)
					{
						num = 2;
						continue;
					}
					goto IL_00DB;
				case 1:
					goto IL_0079;
				case 2:
					spr_u25FD.ᜀ(0f, this.ᜀ.Width, MatrixOrder.Append);
					num = 1;
					continue;
				case 3:
					if (A_0 == 90f)
					{
						num = 5;
						continue;
					}
					num = 0;
					continue;
				case 4:
					goto IL_00D9;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						spr_u25FD.ᜀ(this.ᜀ.Height, 0f, MatrixOrder.Append);
						num = 4;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0079:
		IL_00D9:
		IL_00DB:
		spr_u25FD.ᜀ(this.ᜀ.X, this.ᜀ.Y, MatrixOrder.Append);
		return spr_u25FD;
	}

	// Token: 0x04002670 RID: 9840
	private RectangleF ᜀ = RectangleF.Empty;

	// Token: 0x04002671 RID: 9841
	private readonly spr\u25AC ᜁ;
}
