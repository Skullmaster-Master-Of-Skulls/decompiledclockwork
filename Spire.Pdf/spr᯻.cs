using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Word.ToFlowDoucment.PageElement;

// Token: 0x02000757 RID: 1879
internal class spr\u1BFB
{
	// Token: 0x060038C9 RID: 14537 RVA: 0x002E144C File Offset: 0x002E044C
	internal static bool ᜂ(spr\u1924 A_0)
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
		return spr\u1BFB.ᜁ(A_0, new spr\u1DBB());
	}

	// Token: 0x060038CA RID: 14538 RVA: 0x002E1494 File Offset: 0x002E0494
	internal static bool ᜁ(spr\u1924 A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = false;
			spr᮱ spr᮱ = new spr᮱();
			spr\u1DBB spr_u1DBB = A_0.ᜀ(PageElementSortDimensionEnum.Top, false);
			IEnumerator enumerator = spr_u1DBB.ᜎ();
			try
			{
				int num = 0;
				for (;;)
				{
					bool flag2;
					switch (num)
					{
					case 1:
						num = 10;
						continue;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 9;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 11;
						continue;
					}
					case 3:
						goto IL_00B3;
					case 4:
					{
						sprᠡ sprᠡ;
						PointF pointF = sprᠡ.ᜇ().ᜂ();
						num = 6;
						continue;
					}
					case 5:
						goto IL_01A3;
					case 6:
					{
						sprᠡ sprᠡ;
						if (!spr\u1BFB.ᜀ(sprᠡ, A_0, spr᮱, A_1, false))
						{
							num = 1;
							continue;
						}
						num = 8;
						continue;
					}
					case 7:
					{
						sprᠡ sprᠡ;
						PointF pointF;
						if (pointF != sprᠡ.ᜇ().ᜂ())
						{
							num = 12;
							continue;
						}
						goto IL_00B3;
					}
					case 8:
						flag2 = true;
						goto IL_0161;
					case 9:
						num = 5;
						continue;
					case 10:
					{
						sprᠡ sprᠡ;
						flag2 = spr\u1BFB.ᜀ(sprᠡ, A_0, spr᮱, A_1, true);
						goto IL_0161;
					}
					case 11:
					{
						sprᠡ sprᠡ;
						if (!A_1.ᜀ(sprᠡ))
						{
							num = 4;
							continue;
						}
						break;
					}
					case 12:
					{
						sprᠡ sprᠡ;
						spr᮱.ᜀ(sprᠡ.ᜇ());
						sprᠡ.ᜆ();
						num = 3;
						continue;
					}
					}
					goto IL_007B;
					IL_00B3:
					bool flag3;
					flag = flag || flag3;
					num = 13;
					continue;
					IL_0117:
					num = 2;
					continue;
					IL_007B:
					goto IL_0117;
					IL_0161:
					flag3 = flag2;
					num = 7;
				}
				IL_01A3:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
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
								goto IL_0209;
							default:
								if (false)
								{
								}
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_0209;
							}
							break;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_0207;
						}
						break;
					}
				}
				IL_0207:
				IL_0209:;
			}
			A_0.ᜀ(spr᮱);
			A_0.ᜢ();
			return flag;
		}
		}
	}

	// Token: 0x060038CB RID: 14539 RVA: 0x002E16E0 File Offset: 0x002E06E0
	internal static bool ᜁ(spr\u1924 A_0)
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
		return sprṣ.ᜀ(A_0, new spr\u1DBB());
	}

	// Token: 0x060038CC RID: 14540 RVA: 0x002E1728 File Offset: 0x002E0728
	internal static bool ᜀ(spr\u1924 A_0)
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
		return spr\u1BFB.ᜀ(A_0, new spr\u1DBB());
	}

	// Token: 0x060038CD RID: 14541 RVA: 0x002E1770 File Offset: 0x002E0770
	internal static bool ᜀ(spr\u1924 A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag = false;
			spr\u1DBB spr_u1DBB = A_0.ᜀ(PageElementSortDimensionEnum.Width, true);
			spr᮱ spr᮱ = new spr᮱();
			IEnumerator enumerator = spr_u1DBB.ᜎ();
			try
			{
				int num = 5;
				for (;;)
				{
					bool flag2;
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						if (flag2)
						{
							num = 3;
							continue;
						}
						goto IL_00A8;
					case 2:
						goto IL_045A;
					case 3:
					{
						spr\u1DBB spr_u1DBB2;
						IEnumerator enumerator2 = spr_u1DBB2.ᜎ();
						num = 14;
						continue;
					}
					case 4:
					{
						sprᠡ sprᠡ;
						if (!(sprᠡ.ᜇ() is spr\u23D0))
						{
							num = 11;
							continue;
						}
						break;
					}
					case 6:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ().ᜊ())
						{
							num = 13;
							continue;
						}
						break;
					}
					case 7:
						num = 6;
						continue;
					case 9:
					{
						sprᠡ sprᠡ;
						spr\u1DBB spr_u1DBB2 = A_0.ᜁ(sprᠡ.ᜇ().ᜆ(), false);
						spr_u1DBB2.ᜂ(sprᠡ);
						spr\u1BFB.ᜁ(spr_u1DBB2);
						spr_u1DBB2.ᜁ(A_1);
						flag2 = spr\u1BFB.ᜀ(sprᠡ, spr_u1DBB2);
						num = 1;
						continue;
					}
					case 10:
					{
						sprᠡ sprᠡ;
						if (!A_1.ᜀ(sprᠡ))
						{
							num = 7;
							continue;
						}
						break;
					}
					case 11:
						num = 10;
						continue;
					case 12:
					{
						RectangleF rectangleF;
						if (!rectangleF.IsEmpty)
						{
							num = 9;
							continue;
						}
						break;
					}
					case 13:
					{
						sprᠡ sprᠡ;
						RectangleF rectangleF = sprᠡ.ᜇ().ᜆ();
						num = 12;
						continue;
					}
					case 14:
						try
						{
							num = 1;
							for (;;)
							{
								sprᠡ sprᠡ;
								sprᠡ sprᠡ2;
								switch (num)
								{
								case 0:
									if (sprᠡ2.ᜇ() is spr\u1924)
									{
										num = 15;
										continue;
									}
									goto IL_01A0;
								case 2:
									num = 8;
									continue;
								case 3:
									if (!spr\u1BFB.ᜀ(sprᠡ2, spr᮱))
									{
										num = 4;
										continue;
									}
									goto IL_02CD;
								case 4:
									num = 0;
									continue;
								case 5:
									spr᮱.ᜀ(sprᠡ2.ᜇ());
									num = 12;
									continue;
								case 6:
									if (!(sprᠡ.ᜇ() is sprṛ))
									{
										num = 10;
										continue;
									}
									goto IL_02CD;
								case 7:
									goto IL_0275;
								case 8:
									goto IL_02F7;
								case 9:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᠡ2 = (sprᠡ)enumerator2.Current;
									num = 3;
									continue;
								}
								case 10:
									spr᮱.ᜀ(sprᠡ.ᜇ());
									num = 11;
									continue;
								case 11:
									goto IL_02CD;
								case 12:
									goto IL_022B;
								case 14:
									goto IL_01A0;
								case 15:
								{
									spr\u1924 spr_u = (spr\u1924)sprᠡ2.ᜇ();
									spr_u.ᜢ();
									num = 14;
									continue;
								}
								case 16:
									if (sprᠡ.ᜇ() is spr\u1924)
									{
										num = 17;
										continue;
									}
									goto IL_0275;
								case 17:
								{
									spr\u1924 spr_u2 = (spr\u1924)sprᠡ.ᜇ();
									spr_u2.ᜢ();
									num = 7;
									continue;
								}
								case 18:
									if (!(sprᠡ2.ᜇ() is sprṛ))
									{
										num = 5;
										continue;
									}
									goto IL_022B;
								}
								goto IL_0142;
								IL_01A0:
								num = 18;
								continue;
								IL_01E4:
								num = 9;
								continue;
								IL_0142:
								goto IL_01E4;
								IL_022B:
								num = 16;
								continue;
								IL_0275:
								num = 6;
								continue;
								IL_02CD:
								sprᠡ2.ᜆ();
								sprᠡ.ᜆ();
								num = 13;
							}
							IL_02F7:
							goto IL_00A8;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0344;
									case 2:
										goto IL_0342;
									}
									break;
								}
							}
							IL_0342:
							IL_0344:;
						}
						break;
					case 15:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 4;
						continue;
					}
					}
					goto IL_007C;
					IL_00A8:
					flag = flag || flag2;
					num = 8;
					continue;
					IL_0345:
					num = 15;
					continue;
					IL_007C:
					goto IL_0345;
				}
				IL_045A:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					if (true)
					{
					}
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
								goto IL_04C8;
							default:
								if (false)
								{
								}
								if (disposable2 != null)
								{
									num = 2;
									continue;
								}
								goto IL_04C8;
							}
							break;
						case 1:
							goto IL_04C6;
						case 2:
							disposable2.Dispose();
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_04C6:
				IL_04C8:;
			}
			A_0.ᜀ(spr᮱);
			A_0.ᜢ();
			return flag;
		}
		}
	}

	// Token: 0x060038CE RID: 14542 RVA: 0x002E1C94 File Offset: 0x002E0C94
	private static bool ᜀ(sprᠡ A_0, spr᮱ A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				spr\u24C1 spr_u24C = A_0.ᜇ() as spr\u24C1;
				if (true)
				{
				}
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						if (spr_u24C.\u1712() == 0)
						{
							num = 2;
							continue;
						}
						return flag;
					case 1:
						if (spr_u24C != null)
						{
							num = 3;
							continue;
						}
						return flag;
					case 2:
						goto IL_0153;
					case 3:
						num = 0;
						continue;
					case 4:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 4;
									continue;
								case 1:
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0105;
									default:
									{
										if (false)
										{
										}
										sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
										flag = true;
										A_1.ᜀ(sprᠡ.ᜇ());
										sprᠡ.ᜆ();
										num = 3;
										continue;
									}
									}
									break;
								case 4:
									goto IL_0105;
								}
								IL_00D9:
								num = 1;
								continue;
								goto IL_00D9;
							}
							IL_0105:
							return flag;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 1;
										continue;
									case 1:
										goto IL_0150;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_0152;
									}
									break;
								}
							}
							IL_0150:
							IL_0152:;
						}
						goto IL_0153;
					}
					break;
					IL_0153:
					spr\u1DBB spr_u1DBB = spr_u24C.ᜄ();
					enumerator = spr_u1DBB.ᜎ();
					num = 4;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038CF RID: 14543 RVA: 0x002E1E48 File Offset: 0x002E0E48
	internal static void ᜀ(sprឫ A_0, int A_1, sprឫ A_2)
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
		sprᠡ sprᠡ = A_0.ᜀ(A_1).ᜁ(0);
		A_2.ᜀ(sprᠡ.ᜇ());
		sprᠡ.ᜆ();
	}

	// Token: 0x060038D0 RID: 14544 RVA: 0x002E1EA4 File Offset: 0x002E0EA4
	private static bool ᜀ(sprᠡ A_0, spr\u1924 A_1, spr᮱ A_2, spr\u1DBB A_3, bool A_4)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num2 = 1;
				for (;;)
				{
					sprἂ sprἂ;
					spr\u1DBB spr_u1DBB;
					sprἂ sprἂ2;
					spr\u1DBB spr_u1DBB2;
					switch (num2)
					{
					case 0:
					{
						if (true)
						{
						}
						sprឫ sprឫ = A_0.ᜇ() as sprឫ;
						num2 = 4;
						continue;
					}
					case 1:
						if (!A_4)
						{
							num2 = 6;
							continue;
						}
						num2 = 9;
						continue;
					case 2:
					{
						sprឫ sprឫ2;
						if (spr\u1BFB.ᜀ(sprἂ, spr_u1DBB, out sprឫ2, A_1, A_4))
						{
							num2 = 7;
							continue;
						}
						return flag;
					}
					case 3:
					{
						sprឫ sprឫ;
						sprἂ2 = sprឫ.ᜀ(sprឫ.\u1712() - 1).ᜀ(0);
						goto IL_017E;
					}
					case 4:
					{
						sprឫ sprឫ;
						if (sprឫ == null)
						{
							num2 = 14;
							continue;
						}
						num2 = 11;
						continue;
					}
					case 5:
						if (spr\u1BFB.ᜀ(spr_u1DBB, A_0))
						{
							num2 = 0;
							continue;
						}
						return flag;
					case 6:
						num2 = 13;
						continue;
					case 7:
					{
						sprឫ sprឫ;
						sprឫ sprឫ2;
						sprឫ.ᜀ(sprឫ2);
						flag = true;
						IEnumerator enumerator = spr_u1DBB.ᜎ();
						num2 = 10;
						continue;
					}
					case 8:
						num2 = 3;
						continue;
					case 9:
						spr_u1DBB2 = A_1.ᜀ(A_0, 0.3f, 0f);
						goto IL_00C9;
					case 10:
						goto IL_0139;
					case 11:
						if (!A_4)
						{
							num2 = 8;
							continue;
						}
						num2 = 12;
						continue;
					case 12:
					{
						sprឫ sprឫ;
						sprἂ2 = sprឫ.ᜀ(0).ᜀ(0);
						goto IL_017E;
					}
					case 13:
						spr_u1DBB2 = A_1.ᜅ(A_0, 0.3f, 0f);
						goto IL_00C9;
					case 14:
						goto IL_00C7;
					}
					break;
					IL_00C9:
					spr_u1DBB = spr_u1DBB2;
					spr\u1BFB.ᜁ(spr_u1DBB);
					spr_u1DBB.ᜁ(A_3);
					num2 = 5;
					continue;
					IL_017E:
					sprἂ = sprἂ2;
					num2 = 2;
				}
			}
			IL_00C7:
			throw new InvalidOperationException(PdfNamedAction.b("쾅\ue687ﲉ\ued8b\ue28d憐\uf691뒓\ud995\ue897ﾙ\uee9bﾝ풟쮡쮣좥蚧", num));
			IL_0139:
			try
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_028A;
					case 3:
						num2 = 1;
						continue;
					case 4:
					{
						IEnumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_028A;
						default:
						{
							if (false)
							{
							}
							sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
							A_2.ᜀ(sprᠡ.ᜇ());
							sprᠡ.ᜆ();
							num2 = 0;
							continue;
						}
						}
						break;
					}
					}
					IL_025E:
					num2 = 4;
					continue;
					goto IL_025E;
				}
				IL_028A:;
			}
			finally
			{
				for (;;)
				{
					IEnumerator enumerator;
					IDisposable disposable = enumerator as IDisposable;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							disposable.Dispose();
							num2 = 1;
							continue;
						case 1:
							goto IL_02D2;
						case 2:
							if (disposable != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_02D4;
						}
						break;
					}
				}
				IL_02D2:
				IL_02D4:;
			}
			return flag;
		}
		}
	}

	// Token: 0x060038D1 RID: 14545 RVA: 0x002E2198 File Offset: 0x002E1198
	private static void ᜁ(spr\u1DBB A_0)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB = new spr\u1DBB();
			IEnumerator enumerator = A_0.ᜎ();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᠡ sprᠡ;
						spr_u1DBB.ᜄ(sprᠡ);
						num = 3;
						continue;
					}
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 6;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						num = 4;
						continue;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							sprᠡ sprᠡ;
							if (sprᠡ.ᜇ() is spr\u23D0)
							{
								num = 0;
								continue;
							}
							break;
						}
						}
						break;
					case 5:
						goto IL_00D6;
					case 6:
						num = 5;
						continue;
					}
					IL_0096:
					num = 1;
					continue;
					goto IL_0096;
				}
				IL_00D6:;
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
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_011A;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_011C;
						}
						break;
					}
				}
				IL_011A:
				IL_011C:;
			}
			if (true)
			{
			}
			A_0.ᜁ(spr_u1DBB);
			return;
		}
		}
	}

	// Token: 0x060038D2 RID: 14546 RVA: 0x002E22EC File Offset: 0x002E12EC
	private static bool ᜀ(sprἂ A_0, spr\u1DBB A_1, out sprឫ A_2, spr\u1924 A_3, bool A_4)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				A_2 = null;
				ArrayList arrayList = new ArrayList();
				arrayList.Add(A_0);
				int num = 9;
				for (;;)
				{
					if (true)
					{
					}
					bool flag2;
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						goto IL_0071;
					case 1:
						if (A_2 == null)
						{
							num = 4;
							continue;
						}
						goto IL_0183;
					case 2:
						goto IL_0183;
					case 3:
						flag = true;
						num = 1;
						continue;
					case 4:
						A_2 = new sprឫ();
						num = 2;
						continue;
					case 5:
						if (!flag2)
						{
							num = 7;
							continue;
						}
						goto IL_00E4;
					case 6:
						return flag;
					case 7:
						num = 12;
						continue;
					case 8:
						A_2.ᜃ(A_0);
						num = 6;
						continue;
					case 9:
						goto IL_00E4;
					case 10:
						try
						{
							num = 4;
							for (;;)
							{
								switch (num)
								{
								case 1:
									goto IL_0252;
								case 2:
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
								case 3:
									num = 1;
									continue;
								}
								IL_01DC:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0252;
								default:
									if (false)
									{
									}
									num = 2;
									continue;
								}
								goto IL_01DC;
							}
							IL_0252:
							goto IL_014B;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_029F;
									case 2:
										goto IL_029D;
									}
									break;
								}
							}
							IL_029D:
							IL_029F:;
						}
						return flag;
						IL_014B:
						A_2.ᜀ(arrayList);
						spr\u1BFB.ᜀ(A_1);
						num = 0;
						continue;
					case 11:
						if (flag2)
						{
							num = 3;
							continue;
						}
						goto IL_0071;
					case 12:
						if (A_2 != null)
						{
							num = 8;
							continue;
						}
						return flag;
					}
					break;
					IL_0071:
					flag2 &= !A_1.ᜇ();
					num = 5;
					continue;
					IL_00E4:
					spr\u1DBB spr_u1DBB = spr\u1BFB.ᜀ(A_1, A_4, false);
					spr\u1DBB spr_u1DBB2 = spr\u1BFB.ᜀ(A_1, A_4, true);
					flag2 = spr\u1BFB.ᜁ(arrayList, spr_u1DBB);
					flag2 &= (spr\u1BFB.ᜀ(arrayList, spr_u1DBB) & spr\u1BFB.ᜀ(A_0, spr_u1DBB, A_3)) | spr\u1BFB.ᜀ(spr_u1DBB, spr_u1DBB2, A_0);
					num = 11;
					continue;
					IL_0183:
					arrayList.Clear();
					enumerator = spr_u1DBB.ᜎ();
					num = 10;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038D3 RID: 14547 RVA: 0x002E25AC File Offset: 0x002E15AC
	private static bool ᜀ(spr\u1DBB A_0, spr\u1DBB A_1, sprἂ A_2)
	{
		switch (0)
		{
		default:
		{
			float num;
			float num3;
			for (;;)
			{
				num = 0f;
				int num2 = 0;
				num3 = 0f;
				int num4 = 0;
				int num5 = 4;
				for (;;)
				{
					int num6;
					switch (num5)
					{
					case 0:
						goto IL_0154;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0108;
						default:
							if (false)
							{
							}
							goto IL_005A;
						}
						break;
					case 2:
						if (num4 >= A_0.ᜐ())
						{
							num5 = 3;
							continue;
						}
						goto IL_0108;
					case 3:
						num3 /= (float)A_0.ᜐ();
						num /= (float)num2;
						num5 = 8;
						continue;
					case 4:
						goto IL_005A;
					case 5:
						goto IL_0154;
					case 6:
						if (true)
						{
						}
						num3 += (float)spr\u2499.\u1713(A_0.ᜁ(num4).ᜇ(), A_2);
						num4++;
						num5 = 1;
						continue;
					case 7:
						goto IL_0152;
					case 8:
						if (num > 1f)
						{
							num5 = 7;
							continue;
						}
						return false;
					case 9:
						if (num6 >= A_1.ᜐ())
						{
							num5 = 6;
							continue;
						}
						num2++;
						num += (float)spr\u2499.\u1713(A_0.ᜁ(num4).ᜇ(), A_1.ᜁ(num6).ᜇ());
						num6++;
						num5 = 0;
						continue;
					}
					break;
					IL_005A:
					num5 = 2;
					continue;
					IL_0108:
					num6 = 0;
					num5 = 5;
					continue;
					IL_0154:
					num5 = 9;
				}
			}
			IL_0152:
			return num3 < num;
		}
		}
	}

	// Token: 0x060038D4 RID: 14548 RVA: 0x002E2738 File Offset: 0x002E1738
	private static bool ᜀ(sprἂ A_0, spr\u1DBB A_1, spr\u1924 A_2)
	{
		switch (0)
		{
		default:
		{
			bool flag = true;
			RectangleF rectangleF = A_0.ᜆ();
			IEnumerator enumerator = A_1.ᜎ();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0263;
					case 2:
						num = 0;
						continue;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						rectangleF = RectangleF.Union(rectangleF, sprᠡ.ᜇ().ᜦ().ᜆ());
						num = 1;
						continue;
					}
					}
					IL_023D:
					num = 3;
					continue;
					goto IL_023D;
				}
				IL_0263:
				goto IL_01CC;
			}
			finally
			{
				for (;;)
				{
					IL_027D:
					IDisposable disposable = enumerator as IDisposable;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_02BA:
						disposable.Dispose();
						num = 0;
						break;
					default:
						if (false)
						{
						}
						num = 1;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_02CA;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_02CC;
						case 2:
							goto IL_02B8;
						}
						goto IL_027D;
					}
					IL_02B8:
					goto IL_02BA;
				}
				IL_02CA:
				IL_02CC:;
			}
			return flag;
			for (;;)
			{
				IL_01CC:
				spr\u1DBB spr_u1DBB = A_2.ᜀ(rectangleF, 0.001f);
				IEnumerator enumerator2 = spr_u1DBB.ᜎ();
				try
				{
					int num = 8;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0172;
						case 1:
							num = 12;
							continue;
						case 2:
						{
							sprᠡ sprᠡ2;
							if (sprᠡ2.ᜇ() is spr\u1924)
							{
								num = 3;
								continue;
							}
							break;
						}
						case 3:
						{
							sprᠡ sprᠡ2;
							spr\u1924 spr_u = (spr\u1924)sprᠡ2.ᜇ();
							num = 4;
							continue;
						}
						case 4:
						{
							sprᠡ sprᠡ2;
							if (spr\u2499.ᜂ(sprᠡ2.ᜇ()))
							{
								num = 1;
								continue;
							}
							num = 10;
							continue;
						}
						case 5:
							flag = false;
							num = 0;
							continue;
						case 6:
							goto IL_0172;
						case 7:
							goto IL_017E;
						case 9:
						{
							if (!enumerator2.MoveNext())
							{
								if (true)
								{
								}
								num = 13;
								continue;
							}
							sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
							num = 2;
							continue;
						}
						case 10:
						{
							spr\u1924 spr_u;
							if (spr_u.\u1712() >= 3)
							{
								num = 5;
								continue;
							}
							break;
						}
						case 11:
							flag = false;
							num = 6;
							continue;
						case 12:
						{
							spr\u1924 spr_u;
							if (spr_u.\u171A() >= 2)
							{
								num = 11;
								continue;
							}
							break;
						}
						case 13:
							goto IL_0172;
						}
						IL_0091:
						num = 9;
						continue;
						goto IL_0091;
						IL_0172:
						num = 7;
					}
					IL_017E:
					break;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator2 as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_01C9;
							case 1:
								disposable2.Dispose();
								num = 0;
								continue;
							case 2:
								if (disposable2 != null)
								{
									num = 1;
									continue;
								}
								goto IL_01CB;
							}
							break;
						}
					}
					IL_01C9:
					IL_01CB:;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038D5 RID: 14549 RVA: 0x002E2A54 File Offset: 0x002E1A54
	private static bool ᜁ(ArrayList A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag = !A_1.ᜇ();
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				if (true)
				{
				}
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						try
						{
							num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 4;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
									num = 1;
									continue;
								}
								case 1:
								{
									sprᠡ sprᠡ;
									sprἂ sprἂ;
									if (!spr\u2499.ᜇ(sprἂ, sprᠡ.ᜇ()))
									{
										num = 3;
										continue;
									}
									break;
								}
								case 2:
									goto IL_0122;
								case 3:
									flag = false;
									num = 2;
									continue;
								case 4:
									goto IL_0122;
								case 5:
									goto IL_012E;
								}
								IL_00C9:
								num = 0;
								continue;
								goto IL_00C9;
								IL_0122:
								num = 5;
							}
							IL_012E:
							break;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_017B;
									case 2:
										goto IL_0179;
									}
									break;
								}
							}
							IL_0179:
							IL_017B:;
						}
						goto IL_017C;
					case 1:
						goto IL_017C;
					case 2:
						goto IL_0188;
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						sprἂ sprἂ = (sprἂ)enumerator.Current;
						IEnumerator enumerator2 = A_1.ᜎ();
						num = 0;
						continue;
					}
					}
					IL_007A:
					num = 3;
					continue;
					goto IL_007A;
					IL_017C:
					num = 2;
				}
				IL_0188:;
			}
			finally
			{
				for (;;)
				{
					IL_019F:
					IDisposable disposable2 = enumerator as IDisposable;
					int num;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_01DB:
						disposable2.Dispose();
						num = 0;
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
							goto IL_01EB;
						case 1:
							goto IL_01D9;
						case 2:
							if (disposable2 != null)
							{
								num = 1;
								continue;
							}
							goto IL_01ED;
						}
						goto IL_019F;
					}
					IL_01D9:
					goto IL_01DB;
				}
				IL_01EB:
				IL_01ED:;
			}
			return flag;
		}
		}
	}

	// Token: 0x060038D6 RID: 14550 RVA: 0x002E2C84 File Offset: 0x002E1C84
	private static bool ᜀ(ArrayList A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 6;
			bool flag;
			for (;;)
			{
				bool flag2;
				bool flag3;
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					flag2 = false;
					goto IL_0246;
				case 2:
					if (flag)
					{
						num = 13;
						continue;
					}
					return flag;
				case 3:
				{
					ArrayList arrayList;
					if (arrayList.Count != 0)
					{
						num = 9;
						continue;
					}
					return flag;
				}
				case 4:
					try
					{
						num = 4;
						for (;;)
						{
							sprᠡ sprᠡ;
							sprᠡ sprᠡ2;
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_01FB;
								default:
								{
									if (false)
									{
									}
									double num2 = spr\u2499.\u1714(sprᠡ.ᜇ(), sprᠡ2.ᜇ());
									ArrayList arrayList;
									arrayList.Add(num2);
									num = 3;
									continue;
								}
								}
								break;
							case 2:
							{
								IEnumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num = 7;
									continue;
								}
								sprᠡ = (sprᠡ)enumerator.Current;
								num = 5;
								continue;
							}
							case 3:
								goto IL_01BC;
							case 5:
								if (sprᠡ.ᜀ(sprᠡ2, null))
								{
									num = 0;
									continue;
								}
								goto IL_01BC;
							case 6:
								goto IL_01FB;
							case 7:
								num = 6;
								continue;
							}
							goto IL_0145;
							IL_01BC:
							sprᠡ2 = sprᠡ;
							num = 1;
							continue;
							IL_01CC:
							num = 2;
							continue;
							IL_0145:
							goto IL_01CC;
						}
						IL_01FB:
						goto IL_0267;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
							IDisposable disposable = enumerator as IDisposable;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0243;
								case 1:
									if (disposable != null)
									{
										num = 2;
										continue;
									}
									goto IL_0245;
								case 2:
									disposable.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						IL_0243:
						IL_0245:;
					}
					goto IL_0246;
					IL_0267:
					if (true)
					{
					}
					num = 3;
					continue;
				case 5:
					flag2 = A_0.Count != 0;
					goto IL_0246;
				case 7:
				{
					double num3;
					if (num3 == 0.0)
					{
						num = 11;
						continue;
					}
					num = 10;
					continue;
				}
				case 8:
					flag3 = true;
					goto IL_00F7;
				case 9:
				{
					ArrayList arrayList;
					double num3 = sprℯ.ᜀ(arrayList);
					num = 7;
					continue;
				}
				case 10:
				{
					double num3;
					flag3 = num3 / 0.30000001192092896 <= (double)spr\u1BFB.ᜀ;
					goto IL_00F7;
				}
				case 11:
					num = 8;
					continue;
				case 12:
					num = 5;
					continue;
				case 13:
				{
					sprᠡ sprᠡ2 = null;
					ArrayList arrayList = new ArrayList();
					IEnumerator enumerator = A_1.ᜎ();
					num = 4;
					continue;
				}
				}
				if (!A_1.ᜇ())
				{
					num = 12;
					continue;
				}
				num = 1;
				continue;
				IL_00F7:
				flag = flag3;
				num = 0;
				continue;
				IL_0246:
				flag = flag2;
				num = 2;
			}
			return flag;
		}
		}
	}

	// Token: 0x060038D7 RID: 14551 RVA: 0x002E2F58 File Offset: 0x002E1F58
	private static void ᜀ(spr\u1DBB A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			spr\u1DBB spr_u1DBB = new spr\u1DBB();
			IEnumerator enumerator = A_0.ᜎ();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						sprᠡ sprᠡ;
						sprᠡ.ᜆ();
						spr_u1DBB.ᜄ(sprᠡ);
						num = 5;
						continue;
					}
					case 1:
						goto IL_0114;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 3;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						sprឫ sprឫ = sprᠡ.ᜇ() as sprឫ;
						num = 7;
						continue;
					}
					case 3:
						num = 1;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
						{
							if (false)
							{
							}
							sprឫ sprឫ;
							if (!sprឫ.ᜟ())
							{
								goto IL_008C;
							}
							break;
						}
						}
						num = 0;
						continue;
					case 7:
					{
						sprឫ sprឫ;
						if (sprឫ != null)
						{
							num = 8;
							continue;
						}
						break;
					}
					case 8:
					{
						sprឫ sprឫ;
						sprឫ.ᜢ();
						num = 6;
						continue;
					}
					}
					IL_008C:
					num = 2;
					continue;
					goto IL_008C;
				}
				IL_0114:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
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
							goto IL_015D;
						case 1:
							disposable.Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_015B;
						}
						break;
					}
				}
				IL_015B:
				IL_015D:;
			}
			A_0.ᜁ(spr_u1DBB);
			return;
		}
		}
	}

	// Token: 0x060038D8 RID: 14552 RVA: 0x002E30E4 File Offset: 0x002E20E4
	private static spr\u1DBB ᜀ(spr\u1DBB A_0, bool A_1, bool A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u1DBB spr_u1DBB = new spr\u1DBB();
			IEnumerator enumerator = A_0.ᜎ();
			try
			{
				int num = 5;
				for (;;)
				{
					spr\u1758 spr_u;
					sprᠡ sprᠡ;
					switch (num)
					{
					case 1:
					{
						sprឫ sprឫ;
						if (sprឫ.\u1712() > 1)
						{
							num = 21;
							continue;
						}
						goto IL_00D9;
					}
					case 2:
						goto IL_00D9;
					case 3:
						num = 11;
						continue;
					case 4:
					{
						if (A_1)
						{
							num = 10;
							continue;
						}
						sprឫ sprឫ;
						spr_u1DBB.ᜄ(sprឫ.ᜀ(0).ᜁ(0));
						num = 13;
						continue;
					}
					case 6:
						if (spr_u != null)
						{
							num = 22;
							continue;
						}
						break;
					case 7:
					{
						sprឫ sprឫ;
						spr_u1DBB.ᜄ(sprឫ.ᜀ(sprឫ.\u1712() - 2).ᜁ(0));
						num = 17;
						continue;
					}
					case 8:
					{
						if (!enumerator.MoveNext())
						{
							num = 25;
							continue;
						}
						sprᠡ = (sprᠡ)enumerator.Current;
						sprឫ sprឫ = sprᠡ.ᜇ() as sprឫ;
						num = 24;
						continue;
					}
					case 9:
						num = 20;
						continue;
					case 10:
					{
						sprឫ sprឫ;
						spr_u1DBB.ᜄ(sprឫ.ᜀ(sprឫ.\u1712() - 1).ᜁ(0));
						num = 2;
						continue;
					}
					case 11:
						if (A_1)
						{
							num = 9;
							continue;
						}
						num = 1;
						continue;
					case 12:
						sprᠡ.ᜆ();
						num = 0;
						continue;
					case 13:
						goto IL_00D9;
					case 14:
					{
						sprឫ sprឫ;
						if (sprឫ.\u171A() == 0)
						{
							num = 12;
							continue;
						}
						num = 16;
						continue;
					}
					case 15:
						num = 14;
						continue;
					case 16:
						if (!A_2)
						{
							num = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02F3;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 17:
						goto IL_00D9;
					case 19:
						goto IL_00D9;
					case 20:
					{
						sprឫ sprឫ;
						if (sprឫ.\u1712() - 2 >= 0)
						{
							num = 7;
							continue;
						}
						goto IL_00D9;
					}
					case 21:
					{
						sprឫ sprឫ;
						spr_u1DBB.ᜄ(sprឫ.ᜀ(1).ᜁ(0));
						num = 19;
						continue;
					}
					case 22:
						spr_u1DBB.ᜄ(sprᠡ);
						num = 18;
						continue;
					case 23:
						goto IL_02F3;
					case 24:
					{
						sprឫ sprឫ;
						if (sprឫ != null)
						{
							num = 15;
							continue;
						}
						goto IL_00D9;
					}
					case 25:
						num = 23;
						continue;
					}
					goto IL_0098;
					IL_00D9:
					spr_u = sprᠡ.ᜇ() as spr\u1758;
					num = 6;
					continue;
					IL_01D1:
					num = 8;
					continue;
					IL_0098:
					goto IL_01D1;
				}
				IL_02F3:;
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
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_033B;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_033D;
						}
						break;
					}
				}
				IL_033B:
				IL_033D:;
			}
			if (true)
			{
			}
			return spr_u1DBB;
		}
		}
	}

	// Token: 0x060038D9 RID: 14553 RVA: 0x002E3460 File Offset: 0x002E2460
	private static bool ᜀ(spr\u1DBB A_0, sprᠡ A_1)
	{
		switch (0)
		{
		default:
		{
			RectangleF rectangleF;
			for (;;)
			{
				if (true)
				{
				}
				bool flag = true;
				rectangleF = A_0.ᜄ();
				IEnumerator enumerator = A_0.ᜎ();
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						if (flag)
						{
							num = 0;
							continue;
						}
						return false;
					case 2:
						if (A_1.ᜇ() is sprឫ)
						{
							num = 4;
							continue;
						}
						return false;
					case 3:
						goto IL_0090;
					case 4:
						num = 6;
						continue;
					case 5:
						try
						{
							num = 5;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									sprᠡ sprᠡ;
									if (!spr\u2499.ᜂ(sprᠡ.ᜇ()))
									{
										num = 8;
										continue;
									}
									goto IL_0115;
								}
								case 1:
									goto IL_016D;
								case 2:
									goto IL_016D;
								case 3:
								{
									if (!enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									num = 0;
									continue;
								}
								case 4:
									goto IL_0115;
								case 5:
									IL_009D:
									break;
								case 6:
									goto IL_0179;
								case 7:
								{
									sprᠡ sprᠡ;
									if (spr\u2499.ᜁ(sprᠡ.ᜇ()) > 1f)
									{
										num = 4;
										continue;
									}
									break;
								}
								case 8:
									num = 7;
									continue;
								}
								IL_00F9:
								num = 3;
								continue;
								goto IL_00F9;
								IL_0115:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_009D;
								default:
									if (false)
									{
									}
									flag = false;
									num = 1;
									continue;
								}
								IL_016D:
								num = 6;
							}
							IL_0179:
							goto IL_01FF;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_01C5;
									case 2:
										goto IL_01C3;
									}
									break;
								}
							}
							IL_01C3:
							IL_01C5:;
						}
						return true;
						IL_01FF:
						num = 1;
						continue;
					case 6:
						if (!spr\u2499.ᜃ(A_1.ᜇ().ᜆ(), rectangleF))
						{
							num = 3;
							continue;
						}
						return true;
					}
					break;
				}
			}
			IL_0090:
			return spr\u2499.ᜃ(rectangleF, A_1.ᜇ().ᜆ());
		}
		}
	}

	// Token: 0x060038DA RID: 14554 RVA: 0x002E369C File Offset: 0x002E269C
	private static bool ᜀ(sprᠡ A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag = false;
			IEnumerator enumerator = A_1.ᜎ();
			try
			{
				int num = 17;
				for (;;)
				{
					sprᠡ sprᠡ;
					switch (num)
					{
					case 0:
					{
						RectangleF rectangleF;
						if (!rectangleF.IsEmpty)
						{
							num = 1;
							continue;
						}
						break;
					}
					case 1:
						num = 12;
						continue;
					case 2:
						if (flag)
						{
							num = 15;
							continue;
						}
						break;
					case 3:
					{
						if (spr\u2499.ᜃ(A_0.ᜇ(), sprᠡ.ᜇ()))
						{
							num = 13;
							continue;
						}
						RectangleF rectangleF = RectangleF.Intersect(A_0.ᜇ().ᜆ(), sprᠡ.ᜇ().ᜆ());
						num = 0;
						continue;
					}
					case 5:
						if (!enumerator.MoveNext())
						{
							num = 8;
							continue;
						}
						sprᠡ = (sprᠡ)enumerator.Current;
						num = 9;
						continue;
					case 7:
						num = 3;
						continue;
					case 8:
						num = 16;
						continue;
					case 9:
						if (sprᠡ.ᜇ().ᜊ())
						{
							num = 14;
							continue;
						}
						break;
					case 10:
					{
						spr\u1924 spr_u = (spr\u1924)sprᠡ.ᜇ();
						RectangleF rectangleF;
						spr\u1DBB spr_u1DBB = spr_u.ᜂ(rectangleF);
						flag = spr\u1BFB.ᜀ(A_0, spr_u1DBB);
						num = 2;
						continue;
					}
					case 11:
						if (!spr\u2499.ᜃ(sprᠡ.ᜇ(), A_0.ᜇ()))
						{
							num = 7;
							continue;
						}
						goto IL_01F9;
					case 12:
						if (sprᠡ.ᜇ() is spr\u1924)
						{
							num = 10;
							continue;
						}
						break;
					case 13:
						goto IL_01F9;
					case 14:
						num = 11;
						continue;
					case 15:
					{
						spr\u1924 spr_u;
						spr_u.ᜢ();
						sprᠡ.ᜀ(spr_u);
						num = 4;
						continue;
					}
					case 16:
						goto IL_021F;
					}
					IL_0137:
					num = 5;
					continue;
					goto IL_0137;
					IL_01F9:
					spr\u1BFB.ᜀ(sprᠡ, A_0);
					flag = true;
					num = 6;
				}
				IL_021F:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (disposable != null)
							{
								goto IL_024C;
							}
							goto IL_0269;
						case 1:
							goto IL_0269;
						case 2:
							disposable.Dispose();
							num = 1;
							continue;
						}
						break;
						IL_024C:
						num = 2;
						continue;
						IL_0269:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024C;
						default:
							goto IL_027F;
						}
					}
				}
				IL_027F:
				if (true)
				{
				}
				if (false)
				{
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x060038DB RID: 14555 RVA: 0x002E3960 File Offset: 0x002E2960
	private static void ᜀ(sprᠡ A_0, sprᠡ A_1)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			sprἂ sprἂ;
			sprἂ sprἂ2;
			sprឫ sprឫ2;
			for (;;)
			{
				IL_004C:
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_00F1:
					sprឫ sprឫ = new sprឫ();
					sprឫ.ᜀ(sprἂ);
					sprឫ.ᜀ(sprἂ2);
					A_0.ᜆ();
					A_1.ᜀ(sprឫ);
					num2 = 1;
					break;
				}
				default:
					if (false)
					{
					}
					sprἂ = A_1.ᜇ();
					sprἂ2 = A_0.ᜇ();
					num2 = 5;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (sprឫ2 != null)
						{
							num2 = 2;
							continue;
						}
						num2 = 4;
						continue;
					case 1:
						goto IL_0124;
					case 2:
						goto IL_0148;
					case 3:
						sprឫ2 = sprἂ as sprឫ;
						num2 = 0;
						continue;
					case 4:
						if (sprἂ is spr\u24C1)
						{
							num2 = 6;
							continue;
						}
						goto IL_0098;
					case 5:
						if (sprἂ.ᜎ())
						{
							num2 = 3;
							continue;
						}
						num2 = 7;
						continue;
					case 6:
						goto IL_0199;
					case 7:
						if (sprἂ is sprᾖ)
						{
							num2 = 8;
							continue;
						}
						return;
					case 8:
						goto IL_016A;
					}
					goto IL_004C;
				}
				IL_016A:
				goto IL_00F1;
			}
			IL_0098:
			throw new ArgumentException(PdfNamedAction.b("즉\ue38bﮍﲏ\uf691뒓\uf895\uf797\uee99벛\uf39d얟킡쎣쎥", num) + sprἂ.ToString());
			IL_0124:
			return;
			IL_0148:
			A_0.ᜆ();
			sprឫ2.ᜀ(sprἂ2);
			A_1.ᜀ(sprឫ2);
			return;
			IL_0199:
			sprឫ sprឫ3 = new sprឫ();
			sprឫ3.ᜀ(sprἂ);
			A_0.ᜆ();
			sprឫ3.ᜀ(sprἂ2);
			A_1.ᜀ(sprឫ3);
			return;
		}
		}
	}

	// Token: 0x060038DC RID: 14556 RVA: 0x002E3B0C File Offset: 0x002E2B0C
	internal static int ᜀ()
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
		return spr\u1BFB.ᜁ;
	}

	// Token: 0x060038DE RID: 14558 RVA: 0x002E3B60 File Offset: 0x002E2B60
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1BFB()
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
		spr\u1BFB.ᜀ = 2.5f;
		spr\u1BFB.ᜁ = 5;
	}

	// Token: 0x04002A7D RID: 10877
	private static readonly float ᜀ;

	// Token: 0x04002A7E RID: 10878
	private static readonly int ᜁ;
}
