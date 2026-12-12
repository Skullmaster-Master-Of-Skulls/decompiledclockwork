using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x02000694 RID: 1684
internal class spr\u217A : spr\u2289
{
	// Token: 0x060030E1 RID: 12513 RVA: 0x00286530 File Offset: 0x00285530
	public spr\u217A(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (spr\u1D59)A_0;
	}

	// Token: 0x060030E2 RID: 12514 RVA: 0x00286550 File Offset: 0x00285550
	private BarDirection ᜀ()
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
		return this.ᜀ.ᜈ();
	}

	// Token: 0x060030E3 RID: 12515 RVA: 0x00286598 File Offset: 0x00285598
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		for (;;)
		{
			Grouping grouping = this.ᜀ.ᜇ();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					switch (grouping)
					{
					case Grouping.Clustered:
					case Grouping.Standard:
						goto IL_0058;
					case Grouping.PercentStacked:
					case Grouping.Stacked:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BC;
						default:
							if (false)
							{
							}
							this.ᜀ((spr\u2286)A_0, A_1);
							num = 3;
							continue;
						}
						break;
					default:
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0058;
				case 3:
					goto IL_00AD;
				case 4:
					goto IL_006D;
				}
				break;
				IL_0058:
				this.ᜁ((spr\u2286)A_0, A_1);
				num = 4;
			}
		}
		IL_006D:
		IL_00AD:
		IL_00BC:
		base.ᜅ().ᜀ(A_0, A_1);
	}

	// Token: 0x060030E4 RID: 12516 RVA: 0x00286670 File Offset: 0x00285670
	private void ᜁ(spr\u2286 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜁ = A_0.ᜀ(this.ᜀ.ᜎ().Count, this.ᜀ.ᜆ());
				PointF pointF = A_0.ᜉ();
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					spr\u1F8A spr_u1F8A;
					int num3;
					PointF pointF2;
					switch (num2)
					{
					case 0:
						if (num >= this.ᜀ.ᜎ().Count)
						{
							goto IL_01C6;
						}
						spr_u1F8A = (spr\u1F8A)this.ᜀ.ᜎ()[num];
						num3 = 0;
						num2 = 12;
						continue;
					case 1:
						if (num3 >= spr_u1F8A.ᜉ())
						{
							num2 = 5;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01C6;
						default:
						{
							if (false)
							{
							}
							sprᡯ sprᡯ = spr_u1F8A.ᜎ().ᜀ(num3);
							sprᡯ sprᡯ2 = spr_u1F8A.ᜌ().ᜀ(num3);
							num2 = 7;
							continue;
						}
						}
						break;
					case 2:
						goto IL_01A4;
					case 3:
					{
						sprᡯ sprᡯ2;
						if (sprᡯ2 == null)
						{
							num2 = 6;
							continue;
						}
						num2 = 9;
						continue;
					}
					case 4:
						goto IL_01D2;
					case 5:
						num++;
						num2 = 11;
						continue;
					case 6:
						goto IL_01E6;
					case 7:
					{
						sprᡯ sprᡯ;
						if (sprᡯ != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_01E6;
					}
					case 8:
						goto IL_008D;
					case 9:
					{
						sprᡯ sprᡯ;
						sprᡯ sprᡯ2;
						pointF2 = A_0.ᜈ(sprᡯ.ᜀ(), sprᡯ2.ᜀ());
						goto IL_0170;
					}
					case 10:
						pointF2 = pointF;
						goto IL_0170;
					case 11:
						goto IL_01A4;
					case 12:
						goto IL_008D;
					case 13:
						num2 = 3;
						continue;
					}
					break;
					IL_008D:
					num2 = 1;
					continue;
					IL_0170:
					PointF pointF3 = pointF2;
					this.ᜀ(this.ᜀ.ᜎ().Count, num, num3, pointF, pointF3, spr_u1F8A, A_1);
					num3++;
					num2 = 8;
					continue;
					IL_01A4:
					num2 = 0;
					continue;
					IL_01C6:
					num2 = 4;
					continue;
					IL_01E6:
					num2 = 10;
				}
			}
			IL_01D2:
			if (true)
			{
			}
			return;
		}
	}

	// Token: 0x060030E5 RID: 12517 RVA: 0x00286898 File Offset: 0x00285898
	private void ᜀ(spr\u2286 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			this.ᜁ = A_0.ᜀ(1, this.ᜀ.ᜆ());
			PointF[] array = spr\u217A.ᜀ(this.ᜀ, A_0);
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			goto IL_0051;
			try
			{
				for (;;)
				{
					IL_0051:
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 7;
							continue;
						case 2:
						{
							int num2;
							spr\u1F8A spr_u1F8A;
							if (num2 >= spr_u1F8A.ᜉ())
							{
								num = 4;
								continue;
							}
							sprᡯ sprᡯ = spr_u1F8A.ᜎ().ᜀ(num2);
							sprᡯ sprᡯ2 = spr_u1F8A.ᜌ().ᜀ(num2);
							PointF pointF = A_0.ᜈ(sprᡯ.ᜀ(), sprᡯ2.ᜀ());
							this.ᜀ(1, 0, num2, array[num2], pointF, spr_u1F8A, A_1);
							array[num2] = pointF;
							num2++;
							num = 5;
							continue;
						}
						case 3:
							if (enumerator.MoveNext())
							{
								spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
								int num2 = 0;
								num = 6;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0051;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 5:
							goto IL_0147;
						case 6:
							goto IL_0147;
						case 7:
							goto IL_0179;
						}
						IL_00A2:
						num = 3;
						continue;
						goto IL_00A2;
						IL_0147:
						num = 2;
					}
				}
				IL_0179:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_01C1;
						case 1:
							disposable.Dispose();
							num = 0;
							continue;
						case 2:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_01C3;
						}
						break;
					}
				}
				IL_01C1:
				IL_01C3:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060030E6 RID: 12518 RVA: 0x00286A90 File Offset: 0x00285A90
	private static PointF[] ᜀ(spr\u1D59 A_0, spr\u2286 A_1)
	{
		PointF[] array;
		for (;;)
		{
			array = new PointF[A_0.\u1714()];
			PointF pointF = A_1.ᜈ(A_0.ᜄ().ᜋ(), 0f);
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0047;
					default:
						goto IL_007D;
					}
					break;
				case 1:
					goto IL_0047;
				case 2:
					if (num >= array.Length)
					{
						num2 = 0;
						continue;
					}
					array[num] = pointF;
					num++;
					num2 = 1;
					continue;
				case 3:
					goto IL_0047;
				}
				break;
				IL_0047:
				num2 = 2;
			}
		}
		IL_007D:
		if (true)
		{
		}
		if (false)
		{
		}
		return array;
	}

	// Token: 0x060030E7 RID: 12519 RVA: 0x00286B4C File Offset: 0x00285B4C
	private void ᜀ(int A_0, int A_1, int A_2, PointF A_3, PointF A_4, spr\u1F8A A_5, sprᝨ A_6)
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
		RectangleF rectangleF = this.ᜀ(A_0, A_1, A_3, A_4);
		spr\u1B70 spr_u1B = spr\u1B70.ᜀ(rectangleF);
		spr\u1806.ᜀ(spr_u1B, A_5.ᜅ().ᜀ(A_2).ᜃ(), A_6.ᜃ().\u1714(), A_5.ᜊ());
		A_6.ᜄ().ᜁ(spr_u1B);
		spr\u2413 spr_u = spr\u2413.ᜀ(A_2, A_5, this.ᜀ, A_6, rectangleF, A_3, A_4);
		base.ᜀ(spr_u);
	}

	// Token: 0x060030E8 RID: 12520 RVA: 0x00286BF4 File Offset: 0x00285BF4
	private RectangleF ᜀ(int A_0, int A_1, PointF A_2, PointF A_3)
	{
		switch (0)
		{
		default:
		{
			float num12;
			float num13;
			float num14;
			for (;;)
			{
				float num = this.ᜁ * (float)A_0;
				int num2 = 3;
				for (;;)
				{
					float num4;
					float num5;
					float num3;
					float num6;
					float num7;
					float num8;
					float num9;
					float num10;
					float num11;
					switch (num2)
					{
					case 0:
						num2 = 22;
						continue;
					case 1:
						num3 = num4 + num5;
						goto IL_0213;
					case 2:
						num6 = num - this.ᜁ * (float)(A_1 + 1);
						goto IL_00EF;
					case 3:
						if (!this.ᜀ.ᜄ().\u1733())
						{
							num2 = 0;
							continue;
						}
						num2 = 2;
						continue;
					case 4:
						num2 = 18;
						continue;
					case 5:
						num7 = A_3.Y;
						goto IL_025D;
					case 6:
						num8 = A_3.Y + num / 2f - this.ᜁ;
						goto IL_01B3;
					case 7:
						if (true)
						{
						}
						num9 = A_3.X - num / 2f;
						goto IL_0157;
					case 8:
						if (this.ᜀ() != BarDirection.Bar)
						{
							num2 = 23;
							continue;
						}
						num2 = 13;
						continue;
					case 9:
						if (this.ᜀ() != BarDirection.Column)
						{
							num2 = 14;
							continue;
						}
						num2 = 7;
						continue;
					case 10:
						if (this.ᜀ() != BarDirection.Bar)
						{
							num2 = 17;
							continue;
						}
						num2 = 6;
						continue;
					case 11:
						if (this.ᜀ() != BarDirection.Bar)
						{
							num2 = 4;
							continue;
						}
						num2 = 25;
						continue;
					case 12:
						num10 = this.ᜁ;
						goto IL_02B3;
					case 13:
						num7 = num11 - num5;
						goto IL_025D;
					case 14:
						num2 = 24;
						continue;
					case 15:
						num3 = num4;
						goto IL_0213;
					case 16:
						if (this.ᜀ() != BarDirection.Column)
						{
							num2 = 26;
							continue;
						}
						num2 = 12;
						continue;
					case 17:
						num2 = 19;
						continue;
					case 18:
						goto IL_02E3;
					case 19:
						num8 = A_2.Y;
						goto IL_01B3;
					case 20:
						if (this.ᜀ() != BarDirection.Column)
						{
							num2 = 27;
							continue;
						}
						num2 = 1;
						continue;
					case 21:
						num10 = A_3.X - A_2.X;
						goto IL_02B3;
					case 22:
						num6 = this.ᜁ * (float)A_1;
						goto IL_00EF;
					case 23:
						num2 = 5;
						continue;
					case 24:
						num9 = A_2.X;
						goto IL_0157;
					case 25:
						goto IL_0300;
					case 26:
						IL_0280:
						num2 = 21;
						continue;
					case 27:
						num2 = 15;
						continue;
					}
					break;
					IL_00EF:
					num5 = num6;
					num2 = 9;
					continue;
					IL_0157:
					num4 = num9;
					num2 = 10;
					continue;
					IL_01B3:
					num11 = num8;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0280;
					default:
						if (false)
						{
						}
						num2 = 20;
						continue;
					}
					IL_0213:
					num12 = num3;
					num2 = 8;
					continue;
					IL_025D:
					num13 = num7;
					num2 = 16;
					continue;
					IL_02B3:
					num14 = num10;
					num2 = 11;
				}
			}
			IL_02E3:
			float num15 = A_2.Y - A_3.Y;
			goto IL_0308;
			IL_0300:
			num15 = this.ᜁ;
			IL_0308:
			float num16 = num15;
			return new RectangleF(num12, num13, num14, num16);
		}
		}
	}

	// Token: 0x04002743 RID: 10051
	private new readonly spr\u1D59 ᜀ;

	// Token: 0x04002744 RID: 10052
	private new float ᜁ;
}
