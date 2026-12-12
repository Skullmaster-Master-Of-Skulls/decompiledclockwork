using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using spr;

// Token: 0x020008B5 RID: 2229
internal class spr\u1B60
{
	// Token: 0x0600453A RID: 17722 RVA: 0x00378264 File Offset: 0x00377264
	internal spr\u1B60(spr\u250B A_0)
	{
		this.ᜂ = A_0;
		this.ᜁ = new spr\u1ACC(this.ᜂ);
		this.ᜃ.Clear();
		this.ᜁ();
	}

	// Token: 0x0600453B RID: 17723 RVA: 0x003782AC File Offset: 0x003772AC
	internal spr\u1B60(spr\u1ACC A_0)
	{
		this.ᜁ = A_0;
		this.ᜀ();
	}

	// Token: 0x0600453C RID: 17724 RVA: 0x003782D8 File Offset: 0x003772D8
	internal void ᜃ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01B5;
					case 1:
					{
						spr\u25BB spr_u25BB;
						if (spr_u25BB.ᜂ() != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_01E3;
					}
					case 2:
						goto IL_00A4;
					case 3:
						goto IL_01E3;
					case 4:
					{
						if (num >= this.ᜁ.ᜆ())
						{
							num2 = 8;
							continue;
						}
						spr\u262A spr_u262A = this.ᜁ.ᜀ(num);
						spr\u25BB spr_u25BB = new spr\u25BB(spr_u262A);
						num2 = 1;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A4;
						default:
						{
							if (false)
							{
							}
							this.ᜀ = new $UNNAMED_TYPE$[this.ᜃ.Count];
							int num3 = 0;
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						}
						break;
					case 6:
						goto IL_01B5;
					case 7:
						if (this.ᜃ.Count != 0)
						{
							num2 = 5;
							continue;
						}
						return;
					case 8:
						num2 = 7;
						continue;
					case 9:
					{
						int num3;
						if (num3 >= this.ᜃ.Count)
						{
							num2 = 11;
							continue;
						}
						this.ᜀ[num3] = ($UNNAMED_TYPE$)this.ᜃ[num3];
						num3++;
						num2 = 10;
						continue;
					}
					case 10:
						goto IL_011E;
					case 11:
						return;
					case 12:
					{
						spr\u25BB spr_u25BB;
						this.ᜃ.Add(spr_u25BB.ᜂ());
						ArrayList arrayList;
						spr\u237E spr_u237E = spr_u25BB.ᜁ(out arrayList);
						this.ᜀ(true, spr_u237E, arrayList, spr_u25BB);
						ArrayList arrayList2;
						spr\u237E spr_u237E2 = spr_u25BB.ᜀ(out arrayList2);
						this.ᜀ(false, spr_u237E2, arrayList2, spr_u25BB);
						num2 = 3;
						continue;
					}
					}
					break;
					IL_011E:
					num2 = 9;
					continue;
					IL_00A4:
					goto IL_011E;
					IL_01B5:
					num2 = 4;
					continue;
					IL_01E3:
					num++;
					num2 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x0600453D RID: 17725 RVA: 0x003784E4 File Offset: 0x003774E4
	private void ᜀ(bool A_0, spr\u237E A_1, ArrayList A_2, spr\u25BB A_3)
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				int num2 = 0;
				spr\u237E spr_u237E = new spr\u237E();
				ArrayList arrayList = new ArrayList();
				int num3 = 0;
				int num4 = 24;
				for (;;)
				{
					spr\u259F spr_u259F;
					switch (num4)
					{
					case 0:
					{
						if (num3 >= A_1.ᜁ())
						{
							num4 = 5;
							continue;
						}
						spr_u259F = A_1.ᜀ(num3);
						int num5 = num2;
						num4 = 10;
						continue;
					}
					case 1:
						goto IL_039C;
					case 2:
						goto IL_02F5;
					case 3:
						goto IL_0105;
					case 4:
						spr_u237E.ᜂ(A_0 ? A_3.ᜂ().ᜄ() : A_3.ᜂ().ᜈ());
						num4 = 2;
						continue;
					case 5:
						return;
					case 6:
						spr_u237E.ᜂ(A_0 ? A_3.ᜂ().ᜇ() : A_3.ᜂ().ᜆ());
						num2 = 1;
						num4 = 11;
						continue;
					case 7:
						spr_u237E = new spr\u237E();
						num2 = 2;
						num3--;
						num4 = 18;
						continue;
					case 8:
						this.ᜀ(A_0, spr_u237E, arrayList, A_2, A_3);
						num4 = 17;
						continue;
					case 9:
						if (num3 == A_1.ᜁ() - 1)
						{
							if (true)
							{
							}
							num4 = 21;
							continue;
						}
						goto IL_039C;
					case 10:
					{
						int num5;
						switch (num5)
						{
						case 0:
						{
							bool flag = !spr\u1B60.ᜀ(spr_u259F, A_0, A_3.ᜂ());
							num4 = 16;
							continue;
						}
						case 1:
							goto IL_0247;
						case 2:
							num4 = 15;
							continue;
						default:
							num4 = 12;
							continue;
						}
						break;
					}
					case 11:
						if (spr_u237E.ᜁ() > 1)
						{
							num4 = 20;
							continue;
						}
						num3--;
						num4 = 1;
						continue;
					case 12:
						num4 = 3;
						continue;
					case 13:
						goto IL_03AE;
					case 14:
						spr_u237E.ᜂ(spr_u259F);
						arrayList.Add(num3);
						num4 = 30;
						continue;
					case 15:
						if (spr_u237E.ᜁ() == 0)
						{
							num4 = 22;
							continue;
						}
						goto IL_02F5;
					case 16:
					{
						bool flag;
						if (!flag)
						{
							num4 = 14;
							continue;
						}
						goto IL_0169;
					}
					case 17:
						goto IL_039C;
					case 18:
						goto IL_039C;
					case 19:
						if (spr\u1B60.ᜁ(spr_u259F, A_0, A_3.ᜂ()))
						{
							num4 = 7;
							continue;
						}
						goto IL_039C;
					case 20:
						this.ᜀ(A_0, spr_u237E, arrayList, A_2, A_3);
						arrayList.Clear();
						num4 = 28;
						continue;
					case 21:
						goto IL_01B7;
					case 22:
						num4 = 4;
						continue;
					case 23:
						num4 = 26;
						continue;
					case 24:
						goto IL_03AE;
					case 25:
						num4 = 9;
						continue;
					case 26:
						if (spr_u237E.ᜁ() > 1)
						{
							num4 = 8;
							continue;
						}
						goto IL_039C;
					case 27:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0247;
						default:
							if (false)
							{
							}
							if (num3 == A_1.ᜁ() - 1)
							{
								num4 = 23;
								continue;
							}
							goto IL_039C;
						}
						break;
					case 28:
						goto IL_039C;
					case 29:
					{
						bool flag;
						if (!flag)
						{
							num4 = 25;
							continue;
						}
						goto IL_01B7;
					}
					case 30:
						goto IL_0169;
					}
					break;
					IL_0169:
					num4 = 29;
					continue;
					IL_01B7:
					num4 = 6;
					continue;
					IL_0247:
					num4 = 19;
					continue;
					IL_02F5:
					spr_u237E.ᜂ(spr_u259F);
					arrayList.Add(num3);
					num4 = 27;
					continue;
					IL_039C:
					num3++;
					num4 = 13;
					continue;
					IL_03AE:
					num4 = 0;
				}
			}
			IL_0105:
			throw new InvalidOperationException(PdfNamedAction.b("쪂\ueb84\uf186\ue888\ue78a\ue48c\ueb8e놐\uf292ﮔ\uf696\uf598\ue29a\uee9c\uf69e튠莢횤펦좨\udfaa좬膮", num));
		}
	}

	// Token: 0x0600453E RID: 17726 RVA: 0x003788C8 File Offset: 0x003778C8
	private void ᜀ(bool A_0, spr\u237E A_1, ArrayList A_2, ArrayList A_3, spr\u25BB A_4)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u262A spr_u262A = new spr\u262A();
				spr_u262A.ᜀ(A_1);
				int num = 9;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (A_0)
						{
							num = 13;
							continue;
						}
						goto IL_0244;
					case 1:
						return;
					case 2:
						if (!A_0)
						{
							num = 10;
							continue;
						}
						goto IL_0261;
					case 3:
						A_4.ᜄ()[(int)A_3[(int)A_2[num2]]] = true;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 4:
						goto IL_0261;
					case 5:
					{
						spr\u25BB spr_u25BB;
						if (spr_u25BB.ᜂ() != null)
						{
							num = 7;
							continue;
						}
						return;
					}
					case 6:
						if (num2 >= A_2.Count)
						{
							num = 1;
							continue;
						}
						num = 0;
						continue;
					case 7:
					{
						spr\u25BB spr_u25BB;
						this.ᜃ.Add(spr_u25BB.ᜂ());
						ArrayList arrayList;
						spr\u237E spr_u237E = spr_u25BB.ᜀ(out arrayList);
						this.ᜀ(false, spr_u237E, arrayList, spr_u25BB);
						ArrayList arrayList2;
						spr\u237E spr_u237E2 = spr_u25BB.ᜁ(out arrayList2);
						this.ᜀ(true, spr_u237E2, arrayList2, spr_u25BB);
						num2 = 0;
						num = 11;
						continue;
					}
					case 8:
					{
						spr\u25BB spr_u25BB;
						if (spr_u25BB.ᜃ()[num2])
						{
							num = 16;
							continue;
						}
						goto IL_0261;
					}
					case 9:
					{
						spr_u262A.ᜀ(A_0 ? A_4.ᜅ().ᜂ() : A_4.ᜅ().ᜀ());
						spr\u25BB spr_u25BB = new spr\u25BB(spr_u262A);
						num = 5;
						continue;
					}
					case 10:
						num = 8;
						continue;
					case 11:
						goto IL_0135;
					case 12:
						goto IL_0135;
					case 13:
						num = 14;
						continue;
					case 14:
					{
						spr\u25BB spr_u25BB;
						if (spr_u25BB.ᜄ()[num2])
						{
							num = 3;
							continue;
						}
						goto IL_0244;
					}
					case 15:
						goto IL_0261;
					case 16:
						if (true)
						{
						}
						A_4.ᜃ()[(int)A_3[(int)A_2[num2]]] = true;
						num = 15;
						continue;
					}
					break;
					IL_0135:
					num = 6;
					continue;
					IL_0244:
					num = 2;
					continue;
					IL_0261:
					num2++;
					num = 12;
				}
			}
			return;
		}
	}

	// Token: 0x0600453F RID: 17727 RVA: 0x00378B50 File Offset: 0x00377B50
	private static bool ᜁ(spr\u259F A_0, bool A_1, $UNNAMED_TYPE$ A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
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
					switch (num)
					{
					case 0:
						goto IL_0081;
					case 1:
					{
						PointF pointF = A_0.ᜃ();
						num = 5;
						continue;
					}
					case 3:
						if (!A_1)
						{
							num = 4;
							continue;
						}
						return false;
					case 4:
						goto IL_0096;
					case 5:
					{
						PointF pointF;
						if (pointF.Y <= A_2.ᜅ().Bottom)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						return true;
					}
					}
					break;
				}
				IL_0054:
				if (A_1)
				{
					num = 1;
					continue;
				}
				goto IL_0081;
				goto IL_0054;
				IL_0081:
				num = 3;
			}
			IL_0096:
			return A_0.ᜃ().X > A_2.ᜅ().Right;
		}
		}
	}

	// Token: 0x06004540 RID: 17728 RVA: 0x00378C44 File Offset: 0x00377C44
	private static bool ᜀ(spr\u259F A_0, bool A_1, $UNNAMED_TYPE$ A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 1:
				{
					PointF pointF = A_0.ᜃ();
					num = 2;
					continue;
				}
				case 2:
				{
					if (true)
					{
					}
					PointF pointF;
					if (pointF.Y < A_2.ᜅ().Top)
					{
						return true;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return false;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				case 3:
					if (!A_1)
					{
						num = 4;
						continue;
					}
					return false;
				case 4:
					goto IL_0084;
				}
				if (A_1)
				{
					num = 1;
					continue;
				}
				IL_006F:
				num = 3;
			}
			IL_0084:
			return A_0.ᜃ().X < A_2.ᜅ().Left;
		}
		}
	}

	// Token: 0x06004541 RID: 17729 RVA: 0x00378D34 File Offset: 0x00377D34
	private void ᜁ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					spr\u1B70 spr_u1B;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_028D;
						default:
						{
							if (false)
							{
							}
							spr\u20DF spr_u20DF;
							if (spr_u20DF.ᜄ())
							{
								num2 = 23;
								continue;
							}
							int num3 = 0;
							num2 = 2;
							continue;
						}
						}
						break;
					case 1:
						if (true)
						{
						}
						if (spr\u259F.ᜀ(spr_u1B))
						{
							num2 = 16;
							continue;
						}
						num2 = 12;
						continue;
					case 2:
						goto IL_0087;
					case 3:
					{
						int num3;
						if (num3 >= 4)
						{
							num2 = 11;
							continue;
						}
						spr\u20DF spr_u20DF;
						this.ᜁ.ᜁ(spr_u20DF.ᜋ()[num3]);
						num3++;
						num2 = 15;
						continue;
					}
					case 4:
						goto IL_0160;
					case 5:
						goto IL_0160;
					case 6:
						goto IL_0206;
					case 7:
						goto IL_0206;
					case 8:
					{
						spr\u20DF spr_u20DF = new spr\u20DF(spr_u1B);
						spr_u20DF.ᜂ(num);
						RectangleF rectangleF = spr_u20DF.ᜎ();
						num2 = 22;
						continue;
					}
					case 9:
					{
						spr\u20DF spr_u20DF;
						RectangleF rectangleF2 = spr_u20DF.ᜎ();
						num2 = 14;
						continue;
					}
					case 10:
						goto IL_019D;
					case 11:
						num2 = 7;
						continue;
					case 12:
						if (spr\u20DF.ᜁ(spr_u1B))
						{
							num2 = 8;
							continue;
						}
						goto IL_0206;
					case 13:
						goto IL_0206;
					case 14:
					{
						RectangleF rectangleF2;
						if (rectangleF2.Height < 3f)
						{
							num2 = 10;
							continue;
						}
						spr\u20DF spr_u20DF;
						this.ᜁ.ᜂ().ᜃ(spr_u20DF);
						num2 = 6;
						continue;
					}
					case 15:
						goto IL_0087;
					case 16:
					{
						spr\u259F spr_u259F = new spr\u259F(spr_u1B);
						spr_u259F.ᜂ(num);
						this.ᜁ.ᜁ(spr_u259F);
						num2 = 13;
						continue;
					}
					case 17:
						num2 = 1;
						continue;
					case 18:
						goto IL_0198;
					case 19:
						goto IL_028D;
					case 20:
						goto IL_0206;
					case 21:
						if (num >= this.ᜁ.ᜁ().Count)
						{
							num2 = 18;
							continue;
						}
						spr_u1B = this.ᜁ.ᜁ()[num] as spr\u1B70;
						num2 = 19;
						continue;
					case 22:
					{
						RectangleF rectangleF;
						if (rectangleF.Width >= 3f)
						{
							num2 = 9;
							continue;
						}
						goto IL_019D;
					}
					case 23:
					{
						spr\u20DF spr_u20DF;
						this.ᜁ.ᜁ(spr_u20DF.ᜏ());
						num2 = 20;
						continue;
					}
					}
					break;
					IL_0087:
					num2 = 3;
					continue;
					IL_0160:
					num2 = 21;
					continue;
					IL_019D:
					num2 = 0;
					continue;
					IL_0206:
					num++;
					num2 = 4;
					continue;
					IL_028D:
					if (spr_u1B == null)
					{
						goto IL_0206;
					}
					num2 = 17;
				}
			}
			IL_0198:
			this.ᜀ();
			return;
		}
	}

	// Token: 0x06004542 RID: 17730 RVA: 0x00379044 File Offset: 0x00378044
	private void ᜀ()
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
		this.ᜁ.ᜀ(this.ᜁ.ᜂ().ᜃ());
		this.ᜁ.ᜀ(this.ᜄ());
		this.ᜁ.ᜃ();
		this.ᜁ.ᜀ();
		this.ᜁ.ᜄ();
	}

	// Token: 0x06004543 RID: 17731 RVA: 0x003790CC File Offset: 0x003780CC
	internal spr\u237E ᜄ()
	{
		spr\u237E spr_u237E;
		for (;;)
		{
			spr_u237E = new spr\u237E();
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_006E;
				case 1:
					goto IL_009B;
				case 2:
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E8;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 3:
				{
					if (num >= this.ᜁ.ᜅ().ᜀ())
					{
						num2 = 7;
						continue;
					}
					if (true)
					{
					}
					int num3 = 0;
					num2 = 4;
					continue;
				}
				case 4:
					goto IL_006E;
				case 5:
					goto IL_009B;
				case 6:
				{
					int num3;
					if (num3 >= 4)
					{
						num2 = 2;
						continue;
					}
					spr_u237E.ᜂ(this.ᜁ.ᜅ().ᜁ(num).ᜋ()[num3]);
					num3++;
					goto IL_00E8;
				}
				case 7:
					return spr_u237E;
				}
				break;
				IL_006E:
				num2 = 6;
				continue;
				IL_009B:
				num2 = 3;
				continue;
				IL_00E8:
				num2 = 0;
			}
		}
		return spr_u237E;
	}

	// Token: 0x06004544 RID: 17732 RVA: 0x003791D4 File Offset: 0x003781D4
	internal spr\u1ACC ᜂ()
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

	// Token: 0x06004545 RID: 17733 RVA: 0x00379218 File Offset: 0x00378218
	internal $UNNAMED_TYPE$[] ᜅ()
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
		return this.ᜀ;
	}

	// Token: 0x040031AA RID: 12714
	private $UNNAMED_TYPE$[] ᜀ;

	// Token: 0x040031AB RID: 12715
	private readonly spr\u1ACC ᜁ;

	// Token: 0x040031AC RID: 12716
	private readonly spr\u250B ᜂ;

	// Token: 0x040031AD RID: 12717
	private readonly ArrayList ᜃ = new ArrayList();
}
