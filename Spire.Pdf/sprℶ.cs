using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000498 RID: 1176
internal class sprℶ
{
	// Token: 0x06001FE1 RID: 8161 RVA: 0x001916F0 File Offset: 0x001906F0
	internal sprℶ()
	{
		this.ᜀ = new spr᮱();
	}

	// Token: 0x06001FE2 RID: 8162 RVA: 0x00191710 File Offset: 0x00190710
	internal spr\u23D0 ᜀ(spr᮱ A_0)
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
		spr\u23D0 spr_u23D = new spr\u23D0(false);
		this.ᜀ(spr_u23D, this.ᜀ.ᜀ(PageElementSortDimensionEnum.Default, false), false);
		spr_u23D.ᜢ();
		this.ᜁ(spr_u23D);
		return spr_u23D;
	}

	// Token: 0x06001FE3 RID: 8163 RVA: 0x00191780 File Offset: 0x00190780
	private void ᜀ(spr\u23D0 A_0, spr\u1DBB A_1, bool A_2)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			IEnumerator enumerator = A_1.ᜎ();
			try
			{
				int num = 5;
				for (;;)
				{
					sprᠡ sprᠡ;
					spr\u1DBB spr_u1DBB;
					spr\u23D0 spr_u23D;
					switch (num)
					{
					case 0:
						if (sprᠡ.ᜇ() is spr\u1758)
						{
							num = 7;
							continue;
						}
						goto IL_0147;
					case 1:
						if (((spr\u1758)sprᠡ.ᜇ()).\u1712())
						{
							num = 15;
							continue;
						}
						goto IL_0147;
					case 2:
						goto IL_01F9;
					case 3:
						if (!spr_u1DBB.ᜇ())
						{
							num = 14;
							continue;
						}
						goto IL_01CC;
					case 4:
						num = 6;
						continue;
					case 6:
						if (spr_u23D != null)
						{
							num = 8;
							continue;
						}
						break;
					case 7:
						num = 1;
						continue;
					case 8:
						spr_u23D.ᜀ(sprᠡ.ᜇ());
						sprᠡ.ᜆ();
						num = 12;
						continue;
					case 9:
						goto IL_019F;
					case 10:
						num = 2;
						continue;
					case 11:
						if (!enumerator.MoveNext())
						{
							num = 10;
							continue;
						}
						sprᠡ = (sprᠡ)enumerator.Current;
						spr_u23D = null;
						spr_u1DBB = this.ᜁ(sprᠡ, A_1, A_2);
						num = 3;
						continue;
					case 13:
						goto IL_019F;
					case 14:
						num = 0;
						continue;
					case 15:
						goto IL_01CC;
					case 16:
						if (!(sprᠡ.ᜇ() is sprṛ))
						{
							num = 4;
							continue;
						}
						break;
					}
					IL_011F:
					num = 11;
					continue;
					goto IL_011F;
					IL_0147:
					spr_u23D = new spr\u23D0(!A_2);
					this.ᜀ(spr_u23D, spr_u1DBB, !A_2);
					A_0.ᜀ(spr_u23D);
					num = 9;
					continue;
					IL_019F:
					num = 16;
					continue;
					IL_01CC:
					A_0.ᜀ(sprᠡ.ᜇ());
					sprᠡ.ᜆ();
					num = 13;
				}
				IL_01F9:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						disposable = enumerator as IDisposable;
						break;
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_025C;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_025E;
						}
						break;
					}
				}
				IL_025C:
				IL_025E:;
			}
			return;
		}
		}
	}

	// Token: 0x06001FE4 RID: 8164 RVA: 0x00191A14 File Offset: 0x00190A14
	private void ᜁ(spr\u23D0 A_0)
	{
		IEnumerator enumerator = A_0.GetEnumerator();
		try
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
				{
					sprᠡ sprᠡ;
					if (sprᠡ.ᜇ() is spr\u23D0)
					{
						num = 6;
						continue;
					}
					break;
				}
				case 2:
					goto IL_00A5;
				case 5:
				{
					if (!enumerator.MoveNext())
					{
						num = 0;
						continue;
					}
					sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
					num = 1;
					continue;
				}
				case 6:
				{
					sprᠡ sprᠡ;
					this.ᜁ((spr\u23D0)sprᠡ.ᜇ());
					num = 4;
					continue;
				}
				}
				IL_0062:
				num = 5;
				continue;
				goto IL_0062;
			}
			IL_00A5:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					disposable = enumerator as IDisposable;
					break;
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0101;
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
						goto IL_0103;
					}
					break;
				}
			}
			IL_0101:
			IL_0103:;
		}
		if (true)
		{
		}
		this.ᜀ(A_0);
	}

	// Token: 0x06001FE5 RID: 8165 RVA: 0x00191B50 File Offset: 0x00190B50
	private void ᜀ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList = new ArrayList();
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						arrayList.Add(sprᠡ.ᜇ());
						sprᠡ.ᜆ();
						num = 0;
						continue;
					}
					case 2:
						goto IL_0094;
					case 3:
						num = 2;
						continue;
					}
					IL_006F:
					num = 1;
					continue;
					goto IL_006F;
				}
				IL_0094:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						disposable = enumerator as IDisposable;
						break;
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00F4;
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
							goto IL_00F6;
						}
						break;
					}
				}
				IL_00F4:
				IL_00F6:;
			}
			if (true)
			{
			}
			A_0.ᜢ();
			A_0.ᜀ(arrayList);
			return;
		}
		}
	}

	// Token: 0x06001FE6 RID: 8166 RVA: 0x00191C84 File Offset: 0x00190C84
	private spr\u1DBB ᜁ(sprᠡ A_0, spr\u1DBB A_1, bool A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB;
			for (;;)
			{
				spr_u1DBB = this.ᜀ(A_0, A_1, A_2);
				int num = 7;
				for (;;)
				{
					spr\u1DBB spr_u1DBB2;
					bool flag;
					switch (num)
					{
					case 0:
						if (spr_u1DBB.ᜐ() < spr_u1DBB2.ᜐ())
						{
							num = 5;
							continue;
						}
						goto IL_00F2;
					case 1:
						if (!spr_u1DBB.ᜇ())
						{
							num = 8;
							continue;
						}
						return spr_u1DBB;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (spr_u1DBB2 == null)
							{
								return spr_u1DBB;
							}
							break;
						}
						num = 12;
						continue;
					case 3:
						goto IL_00F2;
					case 4:
						return spr_u1DBB;
					case 5:
						num = 11;
						continue;
					case 6:
						if (true)
						{
						}
						flag = true;
						spr_u1DBB = spr_u1DBB2;
						num = 3;
						continue;
					case 7:
						if (A_2)
						{
							num = 4;
							continue;
						}
						num = 1;
						continue;
					case 8:
						goto IL_012E;
					case 9:
						return spr_u1DBB;
					case 10:
						if (!flag)
						{
							num = 9;
							continue;
						}
						goto IL_012E;
					case 11:
						if (spr_u1DBB2.ᜐ() < A_1.ᜐ())
						{
							num = 6;
							continue;
						}
						goto IL_00F2;
					case 12:
						spr_u1DBB2.ᜂ(A_1);
						num = 0;
						continue;
					}
					break;
					IL_00F2:
					num = 10;
					continue;
					IL_012E:
					flag = false;
					RectangleF rectangleF = spr_u1DBB.ᜄ();
					rectangleF = RectangleF.Union(rectangleF, A_0.ᜇ().ᜆ());
					spr_u1DBB2 = this.ᜀ.ᜂ(rectangleF);
					num = 2;
				}
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001FE7 RID: 8167 RVA: 0x00191E24 File Offset: 0x00190E24
	private spr\u1DBB ᜀ(sprᠡ A_0, spr\u1DBB A_1, bool A_2)
	{
		spr\u1DBB spr_u1DBB;
		for (;;)
		{
			spr_u1DBB = new spr\u1DBB();
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return spr_u1DBB;
				case 1:
					goto IL_0087;
				case 2:
					if (num >= 2)
					{
						num2 = 0;
						continue;
					}
					spr_u1DBB.ᜀ(this.ᜀ(A_0, A_1, !A_2, num));
					num++;
					num2 = 1;
					continue;
				case 3:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0087;
					default:
						if (false)
						{
						}
						goto IL_004E;
					}
					break;
				}
				break;
				IL_004E:
				num2 = 2;
				continue;
				IL_0087:
				goto IL_004E;
			}
		}
		return spr_u1DBB;
	}

	// Token: 0x06001FE8 RID: 8168 RVA: 0x00191EC8 File Offset: 0x00190EC8
	private void ᜀ(spr\u1DBB A_0, bool A_1, int A_2)
	{
		bool flag;
		PageElementSortDimensionEnum pageElementSortDimensionEnum3;
		for (;;)
		{
			flag = A_2 == 0;
			int num = 6;
			for (;;)
			{
				PageElementSortDimensionEnum pageElementSortDimensionEnum;
				PageElementSortDimensionEnum pageElementSortDimensionEnum2;
				switch (num)
				{
				case 0:
					if (A_2 != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00F6;
				case 1:
					pageElementSortDimensionEnum = PageElementSortDimensionEnum.Top;
					goto IL_00B1;
				case 2:
					pageElementSortDimensionEnum2 = PageElementSortDimensionEnum.Left;
					goto IL_00E8;
				case 3:
					goto IL_00F4;
				case 4:
					num = 0;
					continue;
				case 5:
					num = 1;
					continue;
				case 6:
					if (A_1)
					{
						num = 4;
						continue;
					}
					if (true)
					{
					}
					num = 9;
					continue;
				case 7:
					pageElementSortDimensionEnum2 = PageElementSortDimensionEnum.Right;
					goto IL_00E8;
				case 8:
					num = 2;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F6;
					default:
						if (false)
						{
						}
						if (A_2 != 0)
						{
							num = 5;
							continue;
						}
						num = 11;
						continue;
					}
					break;
				case 10:
					goto IL_00BD;
				case 11:
					pageElementSortDimensionEnum = PageElementSortDimensionEnum.Bottom;
					goto IL_00B1;
				}
				break;
				IL_00B1:
				pageElementSortDimensionEnum3 = pageElementSortDimensionEnum;
				num = 10;
				continue;
				IL_00E8:
				pageElementSortDimensionEnum3 = pageElementSortDimensionEnum2;
				num = 3;
				continue;
				IL_00F6:
				num = 7;
			}
		}
		IL_00BD:
		IL_00F4:
		A_0.ᜀ(pageElementSortDimensionEnum3, flag);
	}

	// Token: 0x06001FE9 RID: 8169 RVA: 0x00191FE4 File Offset: 0x00190FE4
	private spr\u1DBB ᜀ(sprᠡ A_0, spr\u1DBB A_1, bool A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			spr\u1DBB spr_u1DBB;
			for (;;)
			{
				RectangleF rectangleF;
				switch (num)
				{
				case 0:
					return spr_u1DBB;
				case 1:
					spr_u1DBB = this.ᜀ.ᜃ(A_0, 0f, this.ᜀ.ᜆ().Width);
					num = 4;
					continue;
				case 2:
					if (A_3 == 0)
					{
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0123;
					default:
						if (false)
						{
						}
						spr_u1DBB = this.ᜀ.ᜆ(A_0, 0f, this.ᜀ.ᜆ().Width);
						num = 9;
						continue;
					}
					break;
				case 3:
					goto IL_0123;
				case 4:
					goto IL_0169;
				case 5:
					goto IL_0169;
				case 7:
					num = 2;
					continue;
				case 8:
					goto IL_0169;
				case 9:
					goto IL_0169;
				case 10:
					if (!spr_u1DBB.ᜇ())
					{
						num = 3;
						continue;
					}
					return spr_u1DBB;
				case 11:
					spr_u1DBB = this.ᜀ.ᜀ(A_0, Math.Abs(rectangleF.Bottom - A_0.ᜇ().ᜆ().Bottom), 0f);
					num = 5;
					continue;
				case 12:
					if (A_3 == 0)
					{
						num = 11;
						continue;
					}
					spr_u1DBB = this.ᜀ.ᜅ(A_0, Math.Abs(A_0.ᜇ().ᜆ().Top - rectangleF.Bottom), 0f);
					num = 8;
					continue;
				}
				if (A_2)
				{
					num = 7;
					continue;
				}
				rectangleF = A_1.ᜄ();
				num = 12;
				continue;
				IL_0123:
				this.ᜀ(spr_u1DBB, A_2, A_3);
				num = 0;
				continue;
				IL_0169:
				spr_u1DBB.ᜁ(sprℶ.ᜀ(A_0, A_2, spr_u1DBB));
				spr_u1DBB.ᜂ(A_1);
				if (true)
				{
				}
				num = 10;
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x06001FEA RID: 8170 RVA: 0x00192220 File Offset: 0x00191220
	private static spr\u1DBB ᜀ(sprᠡ A_0, bool A_1, spr\u1DBB A_2)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u1DBB spr_u1DBB = new spr\u1DBB();
			IEnumerator enumerator = A_2.ᜎ();
			try
			{
				int num = 3;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num)
					{
					case 0:
						if (!A_1)
						{
							num = 8;
							continue;
						}
						num = 5;
						continue;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 7;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 0;
						continue;
					}
					case 4:
						goto IL_012D;
					case 5:
					{
						sprᠡ sprᠡ;
						flag = !spr\u2499.ᜋ(sprᠡ.ᜇ(), A_0.ᜇ());
						goto IL_00E1;
					}
					case 6:
					{
						sprᠡ sprᠡ;
						spr_u1DBB.ᜄ(sprᠡ);
						num = 2;
						continue;
					}
					case 7:
						num = 4;
						continue;
					case 8:
						num = 9;
						continue;
					case 9:
					{
						sprᠡ sprᠡ;
						flag = !spr\u2499.ᜊ(sprᠡ.ᜇ(), A_0.ᜇ());
						goto IL_00E1;
					}
					case 10:
						if (flag2)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_0084:
					num = 1;
					continue;
					goto IL_0084;
					IL_00E1:
					flag2 = flag;
					num = 10;
				}
				IL_012D:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						disposable = enumerator as IDisposable;
						break;
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								num = 1;
								continue;
							}
							goto IL_0192;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0190;
						}
						break;
					}
				}
				IL_0190:
				IL_0192:;
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x04001B70 RID: 7024
	private spr᮱ ᜀ;
}
