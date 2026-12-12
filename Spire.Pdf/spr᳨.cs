using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using Spire.Pdf.Actions;

// Token: 0x02000647 RID: 1607
[DefaultMember("Item")]
internal class spr\u1CE8 : spr\u20DF
{
	// Token: 0x06002E38 RID: 11832 RVA: 0x00248A50 File Offset: 0x00247A50
	internal spr\u1CE8(spr\u1B70 A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x00248A70 File Offset: 0x00247A70
	internal spr\u1CE8(spr\u20DF A_0)
		: base(A_0)
	{
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x00248A90 File Offset: 0x00247A90
	internal override void ᜀ(Graphics A_0, PointF A_1)
	{
		for (;;)
		{
			base.ᜀ(A_0, A_1);
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num >= this.ᜁ())
					{
						num2 = 2;
						continue;
					}
					this.ᜁ(num).ᜀ(A_0, A_1);
					num++;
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
						goto IL_003E;
					}
					break;
				case 2:
					return;
				case 3:
					if (true)
					{
					}
					goto IL_003E;
				}
				break;
				IL_003E:
				num2 = 0;
			}
		}
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x00248B30 File Offset: 0x00247B30
	internal new spr\u20DF ᜁ(int A_0)
	{
		int num = 3;
		if (A_0 < this.ᜀ.Count)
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
				return (spr\u20DF)this.ᜀ[A_0];
			}
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("톀\uef82\ue084\ue686愈\uee8a권ﶎ\uf490\ue392杖\ue596\ued98뮚\uf89c\ue79e슠욢햤펦삨쒪쎬", num));
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x00248BAC File Offset: 0x00247BAC
	internal void ᜀ(int A_0, spr\u20DF A_1)
	{
		int num = 7;
		if (A_0 < this.ᜀ.Count)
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
				this.ᜀ[A_0] = A_1;
				return;
			}
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("햄\ueb86\uec88\uea8aﺌ\uea8e놐\ue192\uf094\ue796\uf698\ue99a\ue99c뾞쒠\udba2욤슦\ud9a8\udfaa쒬삮\udfb0", num));
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x00248C24 File Offset: 0x00247C24
	internal bool ᜃ(spr\u20DF A_0)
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
		return spr\u1CE8.ᜀ(A_0, this);
	}

	// Token: 0x06002E3E RID: 11838 RVA: 0x00248C68 File Offset: 0x00247C68
	internal spr\u20F9 ᜂ()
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
		spr\u20F9 spr_u20F = new spr\u20F9();
		spr\u1CE8.ᜀ(this, spr_u20F);
		return spr_u20F;
	}

	// Token: 0x06002E3F RID: 11839 RVA: 0x00248CB4 File Offset: 0x00247CB4
	internal static void ᜀ(spr\u20DF A_0, spr\u20F9 A_1)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				spr\u20DF spr_u20DF;
				spr_u20DF.ᜂ(A_0.ᜍ().ᜑ());
				A_1.ᜀ(spr_u20DF);
				num = 5;
				continue;
			}
			case 1:
				goto IL_0089;
			case 2:
				goto IL_0089;
			case 3:
				return;
			case 4:
			{
				int num2;
				spr\u1CE8 spr_u1CE;
				if (num2 >= spr_u1CE.ᜁ())
				{
					num = 3;
					continue;
				}
				spr\u1CE8.ᜀ(spr_u1CE.ᜁ(num2), A_1);
				num2++;
				num = 2;
				continue;
			}
			case 5:
				return;
			case 7:
			{
				spr\u1CE8 spr_u1CE = (spr\u1CE8)A_0;
				int num2 = 0;
				num = 1;
				continue;
			}
			case 8:
			{
				spr\u20DF spr_u20DF;
				if (!A_0.ᜀ(out spr_u20DF))
				{
					return;
				}
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			}
			if (A_0.ᜀ())
			{
				num = 7;
				continue;
			}
			num = 8;
			continue;
			IL_0089:
			num = 4;
		}
	}

	// Token: 0x06002E40 RID: 11840 RVA: 0x00248DD4 File Offset: 0x00247DD4
	internal spr\u237E ᜃ()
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
		spr\u237E spr_u237E = new spr\u237E();
		spr\u1CE8.ᜀ(this, spr_u237E);
		return spr_u237E;
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x00248E20 File Offset: 0x00247E20
	private static void ᜀ(spr\u20DF A_0, spr\u237E A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007F;
			case 1:
				goto IL_009B;
			case 3:
				if (!A_0.ᜄ())
				{
					return;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					num = 5;
					continue;
				}
				break;
			case 4:
			{
				spr\u1CE8 spr_u1CE = (spr\u1CE8)A_0;
				int num2 = 0;
				num = 0;
				continue;
			}
			case 5:
				A_1.ᜂ(A_0.ᜏ());
				num = 7;
				continue;
			case 6:
			{
				spr\u1CE8 spr_u1CE;
				int num2;
				if (num2 >= spr_u1CE.ᜁ())
				{
					num = 1;
					continue;
				}
				spr\u1CE8.ᜀ(spr_u1CE.ᜁ(num2), A_1);
				num2++;
				num = 8;
				continue;
			}
			case 7:
				return;
			case 8:
				goto IL_007F;
			}
			if (A_0.ᜀ())
			{
				num = 4;
				continue;
			}
			num = 3;
			continue;
			IL_007F:
			num = 6;
		}
		IL_009B:
		if (true)
		{
		}
	}

	// Token: 0x06002E42 RID: 11842 RVA: 0x00248F2C File Offset: 0x00247F2C
	private static bool ᜀ(spr\u20DF A_0, spr\u20DF A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 17;
				for (;;)
				{
					spr\u1CE8 spr_u1CE;
					int num2;
					spr\u20F9 spr_u20F;
					spr\u20F9 spr_u20F2;
					switch (num)
					{
					case 0:
						goto IL_0391;
					case 1:
						num = 11;
						continue;
					case 2:
						goto IL_00F3;
					case 3:
					{
						RectangleF rectangleF;
						if (rectangleF.Width >= 1f)
						{
							num = 5;
							continue;
						}
						goto IL_0106;
					}
					case 4:
						return flag;
					case 5:
					{
						RectangleF rectangleF2 = spr_u1CE.ᜁ(num2).ᜎ();
						num = 13;
						continue;
					}
					case 6:
						flag = true;
						num = 22;
						continue;
					case 7:
						goto IL_0391;
					case 8:
						goto IL_00C9;
					case 9:
						if (A_1.ᜀ())
						{
							num = 28;
							continue;
						}
						num = 29;
						continue;
					case 10:
						goto IL_0391;
					case 11:
						if (!sprᯒ.ᜀ(A_0.ᜌ(), spr_u1CE.ᜌ()))
						{
							num = 12;
							continue;
						}
						return flag;
					case 12:
						spr_u1CE.ᜁ(A_0);
						flag = true;
						num = 25;
						continue;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EE;
						default:
						{
							if (false)
							{
							}
							RectangleF rectangleF2;
							if (rectangleF2.Height < 1f)
							{
								num = 16;
								continue;
							}
							num = 14;
							continue;
						}
						}
						break;
					case 14:
						if (spr\u1CE8.ᜀ(A_0, spr_u1CE.ᜁ(num2)))
						{
							num = 6;
							continue;
						}
						num = 32;
						continue;
					case 15:
						num = 9;
						continue;
					case 16:
						goto IL_0106;
					case 17:
						if (A_0.ᜅ(A_1))
						{
							num = 15;
							continue;
						}
						return flag;
					case 18:
						if (!flag)
						{
							num = 1;
							continue;
						}
						return flag;
					case 19:
						goto IL_00C9;
					case 20:
					{
						spr\u1CE8 spr_u1CE2 = spr\u1CE8.ᜂ(A_1);
						spr_u1CE2.ᜁ(A_0);
						num = 26;
						continue;
					}
					case 21:
						num = 23;
						continue;
					case 22:
						goto IL_0181;
					case 23:
						if (sprᯒ.ᜀ(A_0.ᜌ(), spr_u1CE.ᜌ()))
						{
							num = 30;
							continue;
						}
						spr_u1CE.ᜀ(num2, A_0);
						num = 31;
						continue;
					case 24:
						goto IL_00EE;
					case 25:
						return flag;
					case 26:
						goto IL_024D;
					case 27:
					{
						if (num2 >= spr_u1CE.ᜁ())
						{
							num = 24;
							continue;
						}
						RectangleF rectangleF = spr_u1CE.ᜁ(num2).ᜎ();
						if (true)
						{
						}
						num = 3;
						continue;
					}
					case 28:
						spr_u1CE = (spr\u1CE8)A_1;
						spr_u20F = new spr\u20F9();
						spr_u20F2 = new spr\u20F9();
						num2 = 0;
						num = 8;
						continue;
					case 29:
						if (!sprᯒ.ᜀ(A_0.ᜌ(), A_1.ᜌ()))
						{
							num = 20;
							continue;
						}
						goto IL_024D;
					case 30:
						spr_u20F.ᜀ(spr_u1CE.ᜁ(num2));
						num = 2;
						continue;
					case 31:
						goto IL_00F3;
					case 32:
						if (spr_u1CE.ᜁ(num2).ᜅ(A_0))
						{
							num = 21;
							continue;
						}
						spr\u1CE8.ᜁ(A_0, spr_u1CE.ᜁ(num2), spr_u20F2, spr_u20F);
						num = 7;
						continue;
					}
					break;
					IL_00C9:
					num = 27;
					continue;
					IL_00F3:
					flag = true;
					num = 0;
					continue;
					IL_0106:
					spr_u20F.ᜀ(spr_u1CE.ᜁ(num2));
					num = 10;
					continue;
					IL_0181:
					spr_u1CE.ᜁ(spr_u20F2);
					spr_u1CE.ᜀ(spr_u20F);
					spr\u1CE8.ᜀ(spr_u1CE);
					num = 18;
					continue;
					IL_00EE:
					goto IL_0181;
					IL_024D:
					flag = true;
					num = 4;
					continue;
					IL_0391:
					num2++;
					num = 19;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06002E43 RID: 11843 RVA: 0x00249348 File Offset: 0x00248348
	private static void ᜀ(spr\u1CE8 A_0)
	{
		for (;;)
		{
			int num = A_0.ᜁ() - 1;
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0081;
				case 1:
					A_0.ᜀ(num);
					num2 = 3;
					continue;
				case 2:
					return;
				case 3:
					goto IL_0037;
				case 4:
					if (sprᯒ.ᜀ(A_0.ᜌ(), A_0.ᜁ(num).ᜌ()))
					{
						num2 = 1;
						continue;
					}
					goto IL_0037;
				case 5:
					if (num < 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0056;
				case 6:
					goto IL_0081;
				}
				break;
				IL_0037:
				num--;
				num2 = 0;
				continue;
				IL_0056:
				num2 = 4;
				continue;
				IL_0081:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0056;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 5;
					break;
				}
			}
		}
	}

	// Token: 0x06002E44 RID: 11844 RVA: 0x00249420 File Offset: 0x00248420
	private new static void ᜁ(spr\u20DF A_0, spr\u20DF A_1, spr\u20F9 A_2, spr\u20F9 A_3)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 5;
			spr\u1CE8 spr_u1CE;
			spr\u20F9 spr_u20F;
			spr\u20F9 spr_u20F2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007C;
				case 1:
				{
					spr_u1CE = (spr\u1CE8)A_1;
					spr_u20F = new spr\u20F9();
					spr_u20F2 = new spr\u20F9();
					int num2 = spr_u1CE.ᜁ() - 1;
					num = 3;
					continue;
				}
				case 2:
					goto IL_0092;
				case 3:
					goto IL_007C;
				case 4:
				{
					int num2;
					if (num2 < 0)
					{
						num = 2;
						continue;
					}
					spr\u1CE8.ᜁ(A_0, spr_u1CE.ᜁ(num2), spr_u20F2, spr_u20F);
					num2--;
					num = 0;
					continue;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				goto IL_005C;
				IL_0067:
				num = 1;
				continue;
				IL_007C:
				num = 4;
				continue;
				IL_005C:
				if (A_1.ᜀ())
				{
					goto IL_0067;
				}
				goto IL_00F4;
			}
			IL_0092:
			spr_u1CE.ᜁ(spr_u20F2);
			spr_u1CE.ᜀ(spr_u20F);
			spr\u1CE8.ᜀ(A_0, A_1, A_2, A_3);
			return;
			IL_00F4:
			spr\u1CE8.ᜀ(A_0, A_1, A_2, A_3);
			return;
		}
		}
	}

	// Token: 0x06002E45 RID: 11845 RVA: 0x0024952C File Offset: 0x0024852C
	private static void ᜀ(spr\u20DF A_0, spr\u20DF A_1, spr\u20F9 A_2, spr\u20F9 A_3)
	{
		for (;;)
		{
			spr\u20F9 spr_u20F = spr\u20DF.ᜁ(A_0, A_1);
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 5;
					continue;
				case 1:
					if (spr_u20F != null)
					{
						num = 0;
						continue;
					}
					return;
				case 2:
					goto IL_00CC;
				case 3:
					return;
				case 4:
					if (A_1.ᜀ())
					{
						num = 7;
						continue;
					}
					goto IL_00CC;
				case 5:
					if (spr_u20F.ᜀ() == 0)
					{
						num = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00CC;
					default:
						if (false)
						{
						}
						num = 4;
						continue;
					}
					break;
				case 6:
					goto IL_00CA;
				case 7:
					spr\u1CE8.ᜀ(spr_u20F, (spr\u1CE8)A_1);
					if (true)
					{
					}
					num = 2;
					continue;
				}
				break;
				IL_00CC:
				A_2.ᜀ(spr_u20F);
				A_3.ᜀ(A_1);
				num = 3;
			}
		}
		IL_00CA:
		A_3.ᜀ(A_1);
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x00249628 File Offset: 0x00248628
	private static void ᜀ(spr\u20F9 A_0, spr\u1CE8 A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0040;
				case 1:
					return;
				case 2:
					goto IL_00FA;
				case 3:
				{
					IL_00BB:
					int num3;
					spr\u1CE8 spr_u1CE = new spr\u1CE8(A_0.ᜁ(num3));
					A_0.ᜀ(num3, spr_u1CE);
					spr_u1CE.ᜁ(A_1.ᜁ(num));
					num2 = 2;
					continue;
				}
				case 4:
				{
					int num3;
					if (num3 >= A_0.ᜀ())
					{
						num2 = 7;
						continue;
					}
					num2 = 10;
					continue;
				}
				case 5:
				{
					if (num >= A_1.ᜁ())
					{
						num2 = 1;
						continue;
					}
					int num3 = 0;
					num2 = 0;
					continue;
				}
				case 6:
					goto IL_0040;
				case 7:
					goto IL_00FA;
				case 8:
					goto IL_00BD;
				case 9:
					goto IL_00BD;
				case 10:
				{
					int num3;
					if (A_1.ᜁ(num).ᜅ(A_0.ᜁ(num3)))
					{
						num2 = 3;
						continue;
					}
					num3++;
					num2 = 6;
					continue;
				}
				}
				break;
				IL_0040:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BB;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				IL_00BD:
				num2 = 5;
				continue;
				IL_00FA:
				num++;
				num2 = 9;
			}
		}
	}

	// Token: 0x06002E47 RID: 11847 RVA: 0x00249770 File Offset: 0x00248770
	private static spr\u1CE8 ᜂ(spr\u20DF A_0)
	{
		spr\u1CE8 spr_u1CE;
		for (;;)
		{
			spr_u1CE = new spr\u1CE8(A_0);
			if (true)
			{
			}
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					return spr_u1CE;
				case 1:
					A_0.ᜍ().ᜀ(A_0);
					A_0.ᜍ().ᜁ(spr_u1CE);
					num = 0;
					continue;
				case 2:
					if (spr\u20DF.ᜂ(A_0.ᜍ(), null))
					{
						num = 1;
						continue;
					}
					return spr_u1CE;
				}
				break;
			}
		}
		return spr_u1CE;
	}

	// Token: 0x06002E48 RID: 11848 RVA: 0x0024980C File Offset: 0x0024880C
	private new void ᜁ(spr\u20DF A_0)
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
		this.ᜀ.Add(A_0);
		A_0.ᜁ(this);
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x0024985C File Offset: 0x0024885C
	private new void ᜁ(spr\u20F9 A_0)
	{
		for (;;)
		{
			IL_0046:
			int num = 0;
			for (;;)
			{
				IL_0048:
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0048;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							if (num >= A_0.ᜀ())
							{
								num2 = 1;
								continue;
							}
							this.ᜁ(A_0.ᜁ(num));
							num++;
							num2 = 3;
							continue;
						case 1:
							return;
						case 2:
							goto IL_0052;
						case 3:
							goto IL_0052;
						}
						goto IL_0046;
						IL_0052:
						num2 = 0;
						break;
					}
				}
			}
		}
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x002498F4 File Offset: 0x002488F4
	private void ᜀ(spr\u20DF A_0)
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
		this.ᜀ.Remove(A_0);
	}

	// Token: 0x06002E4B RID: 11851 RVA: 0x0024993C File Offset: 0x0024893C
	private void ᜀ(int A_0)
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
		this.ᜀ.RemoveAt(A_0);
	}

	// Token: 0x06002E4C RID: 11852 RVA: 0x00249984 File Offset: 0x00248984
	private void ᜀ(spr\u20F9 A_0)
	{
		for (;;)
		{
			IL_003E:
			int num = 0;
			for (;;)
			{
				IL_0040:
				int num2 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0040;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_0063;
						case 1:
							goto IL_004A;
						case 2:
							goto IL_004A;
						case 3:
							if (num >= A_0.ᜀ())
							{
								num2 = 0;
								continue;
							}
							this.ᜀ(A_0.ᜁ(num));
							num++;
							num2 = 1;
							continue;
						}
						goto IL_003E;
						IL_004A:
						num2 = 3;
						break;
					}
				}
			}
		}
		IL_0063:
		if (true)
		{
		}
	}

	// Token: 0x06002E4D RID: 11853 RVA: 0x00249A1C File Offset: 0x00248A1C
	internal override bool ᜀ()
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
		return true;
	}

	// Token: 0x06002E4E RID: 11854 RVA: 0x00249A58 File Offset: 0x00248A58
	internal new int ᜁ()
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
		return this.ᜀ.Count;
	}

	// Token: 0x040024AF RID: 9391
	private new readonly ArrayList ᜀ = new ArrayList();
}
