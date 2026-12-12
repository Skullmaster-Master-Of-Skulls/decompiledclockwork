using System;
using System.Collections;

// Token: 0x02000C43 RID: 3139
internal class sprṣ
{
	// Token: 0x06006156 RID: 24918 RVA: 0x004D82B0 File Offset: 0x004D72B0
	internal static bool ᜀ(spr\u1924 A_0, spr\u1DBB A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = false;
			spr\u1924 spr_u = new spr\u1924();
			IEnumerator enumerator = A_0.GetEnumerator();
			goto IL_0032;
			try
			{
				for (;;)
				{
					IL_0032:
					int num = 8;
					for (;;)
					{
						IEnumerator enumerator2;
						sprᠡ sprᠡ;
						ArrayList arrayList;
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0032;
							default:
								if (false)
								{
								}
								num = 11;
								continue;
							}
							break;
						case 2:
							num = 6;
							continue;
						case 3:
							goto IL_020A;
						case 4:
							try
							{
								num = 4;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_01BC;
									case 1:
									{
										if (!enumerator2.MoveNext())
										{
											num = 2;
											continue;
										}
										sprἂ sprἂ = (sprἂ)enumerator2.Current;
										spr_u.ᜀ(sprἂ);
										num = 3;
										continue;
									}
									case 2:
										num = 0;
										continue;
									}
									IL_0174:
									num = 1;
									continue;
									goto IL_0174;
								}
								IL_01BC:
								goto IL_00F9;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator2 as IDisposable;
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
											goto IL_0207;
										case 2:
											if (disposable != null)
											{
												num = 0;
												continue;
											}
											goto IL_0209;
										}
										break;
									}
								}
								IL_0207:
								IL_0209:;
							}
							goto IL_020A;
							IL_00F9:
							sprᠡ.ᜆ();
							num = 5;
							continue;
						case 5:
							if (arrayList.Count > 1)
							{
								num = 7;
								continue;
							}
							break;
						case 6:
							goto IL_024B;
						case 7:
							flag = true;
							num = 1;
							continue;
						case 9:
							if (sprᠡ.ᜇ() is sprឫ)
							{
								num = 0;
								continue;
							}
							break;
						case 10:
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							sprᠡ = (sprᠡ)enumerator.Current;
							num = 9;
							continue;
						case 11:
							if (!A_1.ᜀ(sprᠡ))
							{
								num = 3;
								continue;
							}
							break;
						}
						IL_0123:
						num = 10;
						continue;
						goto IL_0123;
						IL_020A:
						sprឫ sprឫ = (sprឫ)sprᠡ.ᜇ();
						sprឫ.ᜢ();
						arrayList = sprṣ.ᜂ(sprឫ);
						enumerator2 = arrayList.GetEnumerator();
						num = 4;
					}
				}
				IL_024B:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable2.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_0293;
						case 2:
							if (disposable2 != null)
							{
								num = 0;
								continue;
							}
							goto IL_0295;
						}
						break;
					}
				}
				IL_0293:
				IL_0295:;
			}
			A_0.ᜀ(spr_u);
			return flag;
		}
		}
	}

	// Token: 0x06006157 RID: 24919 RVA: 0x004D8590 File Offset: 0x004D7590
	internal static ArrayList ᜂ(sprឫ A_0)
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
		return sprṣ.ᜀ(A_0, false);
	}

	// Token: 0x06006158 RID: 24920 RVA: 0x004D85D4 File Offset: 0x004D75D4
	internal static ArrayList ᜀ(sprឫ A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 4;
				for (;;)
				{
					ArrayList arrayList2;
					switch (num)
					{
					case 0:
						return arrayList;
					case 1:
					{
						IEnumerator enumerator = A_0.GetEnumerator();
						num = 5;
						continue;
					}
					case 2:
						if (!A_0.ᜟ())
						{
							num = 1;
							continue;
						}
						goto IL_0059;
					case 3:
						if (true)
						{
						}
						if (!A_1)
						{
							num = 0;
							continue;
						}
						goto IL_01E2;
					case 4:
						if (A_0.\u171A() != 0)
						{
							num = 6;
							continue;
						}
						goto IL_00C3;
					case 5:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									IEnumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
									sprឫ sprឫ = new sprឫ();
									sprឫ.ᜀ(sprᠡ.ᜇ());
									sprᠡ.ᜆ();
									arrayList2.Add(sprឫ);
									num = 1;
									continue;
								}
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										continue;
									default:
										if (false)
										{
										}
										break;
									}
									break;
								case 3:
									goto IL_0194;
								case 4:
									num = 3;
									continue;
								}
								IL_0135:
								num = 0;
								continue;
								goto IL_0135;
							}
							IL_0194:
							goto IL_0059;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator;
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
										goto IL_01DF;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_01E1;
									}
									break;
								}
							}
							IL_01DF:
							IL_01E1:;
						}
						goto IL_01E2;
					case 6:
						arrayList2 = sprṣ.ᜀ(A_0, 0, A_0.\u1712() - 1);
						A_0.ᜢ();
						num = 2;
						continue;
					case 7:
						goto IL_00C3;
					}
					break;
					IL_0059:
					arrayList.AddRange(arrayList2);
					num = 7;
					continue;
					IL_00C3:
					sprṣ.ᜀ(arrayList);
					num = 3;
				}
			}
			return arrayList;
			IL_01E2:
			return sprṣ.ᜀ(arrayList, 1.3f);
		}
		}
	}

	// Token: 0x06006159 RID: 24921 RVA: 0x004D87E0 File Offset: 0x004D77E0
	private static ArrayList ᜀ(ArrayList A_0, float A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList = new ArrayList(A_0.Count);
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 13;
				for (;;)
				{
					int num2;
					sprឫ sprឫ;
					bool flag;
					sprឫ sprឫ2;
					switch (num)
					{
					case 0:
						num = 7;
						continue;
					case 1:
						num = 6;
						continue;
					case 2:
						goto IL_009B;
					case 3:
						if (num2 != sprឫ.\u1712())
						{
							num = 1;
							continue;
						}
						goto IL_029F;
					case 4:
						if (!enumerator.MoveNext())
						{
							goto IL_0146;
						}
						sprឫ = (sprឫ)enumerator.Current;
						num = 23;
						continue;
					case 5:
						if (flag)
						{
							num = 20;
							continue;
						}
						goto IL_029F;
					case 6:
						if (!flag)
						{
							num = 21;
							continue;
						}
						goto IL_009B;
					case 8:
						num = 17;
						continue;
					case 9:
						num2 = 1;
						num = 19;
						continue;
					case 10:
						goto IL_0119;
					case 11:
						if (!flag)
						{
							num = 22;
							continue;
						}
						goto IL_0119;
					case 12:
						if (num2 >= sprឫ.\u1712())
						{
							num = 0;
							continue;
						}
						sprឫ2 = new sprឫ();
						sprឫ2.ᜀ(sprឫ.ᜀ(num2 - 1).ᜀ(0));
						num = 2;
						continue;
					case 14:
						goto IL_01E1;
					case 16:
						if (num2 == sprឫ.\u1712() - 1)
						{
							num = 18;
							continue;
						}
						goto IL_0119;
					case 17:
						goto IL_030A;
					case 18:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0146;
						default:
							if (false)
							{
							}
							sprឫ2 = new sprឫ();
							sprឫ2.ᜀ(sprឫ.ᜀ(num2).ᜀ(0));
							arrayList.Add(sprឫ2);
							num = 10;
							continue;
						}
						break;
					case 19:
						goto IL_01E1;
					case 20:
						sprឫ2.ᜀ(sprឫ.ᜀ(num2).ᜀ(0));
						num2++;
						num = 3;
						continue;
					case 21:
						goto IL_029F;
					case 22:
						num = 16;
						continue;
					case 23:
						if (sprឫ.\u1712() != 1)
						{
							num = 9;
							continue;
						}
						arrayList.Add(sprឫ);
						num = 15;
						continue;
					}
					goto IL_0096;
					IL_009B:
					flag = sprឫ.ᜀ(num2).ᜂ().Y - sprឫ.ᜀ(num2 - 1).ᜂ().Y < A_1 * sprឫ.ᜍ();
					num = 5;
					continue;
					IL_0119:
					num2++;
					num = 14;
					continue;
					IL_012E:
					num = 4;
					continue;
					IL_0096:
					goto IL_012E;
					IL_0146:
					num = 8;
					continue;
					IL_01E1:
					num = 12;
					continue;
					IL_029F:
					arrayList.Add(sprឫ2);
					num = 11;
				}
				IL_030A:;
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
							goto IL_0352;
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
							goto IL_0354;
						}
						break;
					}
				}
				IL_0352:
				IL_0354:;
			}
			if (true)
			{
			}
			return arrayList;
		}
		}
	}

	// Token: 0x0600615A RID: 24922 RVA: 0x004D8B74 File Offset: 0x004D7B74
	private static void ᜀ(ArrayList A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					ArrayList arrayList3;
					switch (num2)
					{
					case 0:
						goto IL_0177;
					case 1:
					{
						sprឫ sprឫ;
						if (sprឫ.\u1712() != 1)
						{
							goto IL_01E0;
						}
						goto IL_0162;
					}
					case 2:
						arrayList3 = new ArrayList();
						num2 = 7;
						continue;
					case 3:
						goto IL_007B;
					case 4:
						goto IL_007B;
					case 5:
						goto IL_0197;
					case 6:
						goto IL_00A1;
					case 7:
					{
						sprឫ sprឫ;
						if (sprṣ.ᜁ(sprឫ))
						{
							num2 = 17;
							continue;
						}
						arrayList3.Add(sprឫ);
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					case 8:
					{
						if (num >= A_0.Count)
						{
							num2 = 15;
							continue;
						}
						sprឫ sprឫ = (sprឫ)A_0[num];
						num2 = 1;
						continue;
					}
					case 9:
						goto IL_0162;
					case 10:
						num2 = 14;
						continue;
					case 11:
						goto IL_00A1;
					case 12:
						goto IL_0177;
					case 13:
						goto IL_00A1;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01E0;
						default:
						{
							if (false)
							{
							}
							sprឫ sprឫ;
							if (sprឫ.\u1712() == 2)
							{
								num2 = 2;
								continue;
							}
							arrayList3 = sprṣ.ᜀ(sprឫ);
							num2 = 11;
							continue;
						}
						}
						break;
					case 15:
					{
						int num3 = arrayList2.Count - 1;
						num2 = 0;
						continue;
					}
					case 16:
					{
						int num3;
						if (num3 < 0)
						{
							num2 = 5;
							continue;
						}
						A_0.RemoveAt((int)arrayList2[num3]);
						num3--;
						num2 = 12;
						continue;
					}
					case 17:
					{
						sprឫ sprឫ2 = new sprឫ();
						sprឫ sprឫ;
						spr\u1BFB.ᜀ(sprឫ, 0, sprឫ2);
						arrayList3.Add(sprឫ2);
						sprឫ sprឫ3 = new sprឫ();
						spr\u1BFB.ᜀ(sprឫ, 1, sprឫ3);
						arrayList3.Add(sprឫ3);
						num2 = 13;
						continue;
					}
					}
					break;
					IL_007B:
					num2 = 8;
					continue;
					IL_00A1:
					arrayList2.Add(num);
					arrayList.AddRange(arrayList3);
					num2 = 9;
					continue;
					IL_0162:
					num++;
					num2 = 3;
					continue;
					IL_0177:
					num2 = 16;
					continue;
					IL_01E0:
					num2 = 10;
				}
			}
			IL_0197:
			A_0.AddRange(arrayList);
			return;
		}
		}
	}

	// Token: 0x0600615B RID: 24923 RVA: 0x004D8DFC File Offset: 0x004D7DFC
	private static bool ᜁ(sprឫ A_0)
	{
		bool flag;
		for (;;)
		{
			if (true)
			{
			}
			flag = A_0.ᜀ(1).ᜆ().Width / A_0.ᜀ(0).ᜆ().Width > 1.4f;
			int num = 3;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0022;
				default:
					goto IL_0022;
				}
				IL_0082:
				num = 1;
				continue;
				IL_0022:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					flag |= Math.Abs(A_0.ᜀ(0).ᜍ() - A_0.ᜀ(1).ᜍ()) >= 1.5f || A_0.ᜀ(0).ᜏ() != A_0.ᜀ(1).ᜏ();
					num = 2;
					continue;
				case 1:
					num = 0;
					continue;
				case 2:
					return flag;
				case 3:
					if (!flag)
					{
						goto IL_0082;
					}
					return flag;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x0600615C RID: 24924 RVA: 0x004D8F00 File Offset: 0x004D7F00
	private static ArrayList ᜀ(sprឫ A_0)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				ArrayList arrayList2 = new ArrayList();
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
					{
						double num4;
						if ((double)arrayList2[num3] < num4)
						{
							num2 = 2;
							continue;
						}
						goto IL_01D3;
					}
					case 1:
					{
						int num5 = num3 + 1;
						sprឫ sprឫ;
						arrayList.Add(sprឫ);
						num2 = 19;
						continue;
					}
					case 2:
					{
						sprឫ sprឫ = new sprឫ();
						int num5;
						int num6 = num5;
						num2 = 18;
						continue;
					}
					case 3:
						return arrayList;
					case 4:
						goto IL_01AA;
					case 5:
					{
						float num7 = A_0.ᜀ(0).ᜆ().Left - A_0.ᜆ().Left;
						arrayList2[0] = (double)arrayList2[0] + (double)(num7 / A_0.ᜆ().Width);
						double num9;
						double num10;
						double num8 = sprℯ.ᜀ(arrayList2, out num9, out num10);
						num2 = 8;
						continue;
					}
					case 6:
						if (A_0.\u171A() != 0)
						{
							num2 = 20;
							continue;
						}
						return arrayList;
					case 7:
					{
						int num6;
						if (num6 >= num3 + 1)
						{
							num2 = 1;
							continue;
						}
						sprឫ sprឫ;
						spr\u1BFB.ᜀ(A_0, num6, sprឫ);
						num6++;
						num2 = 12;
						continue;
					}
					case 8:
					{
						if (true)
						{
						}
						double num8;
						if (num8 > 0.65)
						{
							num2 = 13;
							continue;
						}
						double num9;
						double num4 = num9 / 1.399999976158142;
						int num5 = 0;
						num3 = 0;
						num2 = 9;
						continue;
					}
					case 9:
						goto IL_0176;
					case 10:
						goto IL_0176;
					case 11:
						if (num >= A_0.\u1712())
						{
							num2 = 5;
							continue;
						}
						arrayList2.Add((double)A_0.ᜀ(num).ᜆ().Width / (double)A_0.ᜆ().Width);
						num++;
						num2 = 14;
						continue;
					case 12:
						goto IL_029C;
					case 13:
					{
						sprឫ sprឫ2 = new sprឫ();
						spr\u1BFB.ᜀ(A_0, 0, sprឫ2);
						arrayList.Add(sprឫ2);
						A_0.ᜢ();
						ArrayList arrayList3 = new ArrayList(1);
						arrayList3.Add(A_0);
						sprṣ.ᜀ(arrayList3);
						arrayList.AddRange(arrayList3);
						num2 = 3;
						continue;
					}
					case 14:
						goto IL_01AA;
					case 15:
						return arrayList;
					case 16:
						A_0.ᜢ();
						num2 = 6;
						continue;
					case 17:
						if (num3 >= A_0.\u1712())
						{
							num2 = 16;
							continue;
						}
						num2 = 0;
						continue;
					case 18:
						goto IL_0217;
					case 19:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0217;
						default:
							if (false)
							{
							}
							goto IL_01D3;
						}
						break;
					case 20:
						arrayList.Add(A_0);
						num2 = 15;
						continue;
					}
					break;
					IL_0176:
					num2 = 17;
					continue;
					IL_01AA:
					num2 = 11;
					continue;
					IL_01D3:
					num3++;
					num2 = 10;
					continue;
					IL_029C:
					num2 = 7;
					continue;
					IL_0217:
					goto IL_029C;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x0600615D RID: 24925 RVA: 0x004D9270 File Offset: 0x004D8270
	private static ArrayList ᜀ(sprឫ A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 1;
				for (;;)
				{
					int num3;
					sprឫ sprឫ;
					int num6;
					int num7;
					int num8;
					int num10;
					int num9;
					sprឫ sprឫ2;
					bool flag;
					int num11;
					int num12;
					switch (num)
					{
					case 0:
						goto IL_0329;
					case 1:
					{
						if (A_2 - A_1 <= 1)
						{
							num = 33;
							continue;
						}
						ArrayList arrayList2 = A_0.ᜀ(A_1, A_2 + 1);
						double num2 = spr\u20E2.ᜀ(arrayList2, out num3);
						sprឫ = new sprឫ();
						spr\u1BFB.ᜀ(A_0, A_1 + num3, sprឫ);
						spr\u1BFB.ᜀ(A_0, A_1 + num3 + 1, sprឫ);
						arrayList.Add(sprឫ);
						double num4 = (double)sprឫ.ᜍ();
						int num5 = 0;
						num6 = 0;
						num7 = 0;
						num = 16;
						continue;
					}
					case 2:
						goto IL_0166;
					case 3:
						goto IL_027B;
					case 4:
						return arrayList;
					case 5:
						if (num7 != 0)
						{
							num = 21;
							continue;
						}
						num = 7;
						continue;
					case 6:
					{
						ArrayList arrayList2;
						double num2;
						double num4;
						if (!spr\u2499.ᜀ((double)arrayList2[num8 - A_1], num2, 0.15000000596046448 * num4))
						{
							num = 11;
							continue;
						}
						goto IL_0443;
					}
					case 7:
						num9 = A_1 + num3 - num10;
						goto IL_0248;
					case 8:
						spr\u1BFB.ᜀ(A_0, A_2, sprឫ2);
						num = 26;
						continue;
					case 9:
						goto IL_0443;
					case 10:
					{
						int num5 = num10;
						num = 27;
						continue;
					}
					case 11:
						num = 17;
						continue;
					case 12:
						if (!flag)
						{
							num = 13;
							continue;
						}
						goto IL_012E;
					case 13:
						goto IL_0375;
					case 14:
						goto IL_00F2;
					case 15:
						arrayList.AddRange(sprṣ.ᜀ(A_0, num11, A_2));
						num = 30;
						continue;
					case 16:
						if (true)
						{
						}
						goto IL_00F2;
					case 17:
						if (!(A_0.ᜀ(num8).ᜀ(0) is spr\u1758))
						{
							num = 22;
							continue;
						}
						goto IL_0443;
					case 18:
						goto IL_03D4;
					case 19:
						num9 = A_1 + num3 + num10;
						goto IL_0248;
					case 20:
						if (num7 == 0)
						{
							num = 10;
							continue;
						}
						num6 = num10;
						num = 2;
						continue;
					case 21:
						num = 19;
						continue;
					case 22:
						num = 23;
						continue;
					case 23:
						if (A_0.ᜀ(A_1).ᜀ(0) is spr\u1758)
						{
							num = 9;
							continue;
						}
						goto IL_0375;
					case 24:
						if (flag)
						{
							num = 29;
							continue;
						}
						goto IL_03D4;
					case 25:
						if (num12 > A_1)
						{
							num = 0;
							continue;
						}
						goto IL_027B;
					case 26:
						goto IL_038C;
					case 27:
						goto IL_0166;
					case 28:
						if (A_2 - A_1 == 1)
						{
							num = 8;
							continue;
						}
						goto IL_038C;
					case 29:
						num = 20;
						continue;
					case 30:
						return arrayList;
					case 31:
						goto IL_012E;
					case 32:
						if (num11 < A_2)
						{
							num = 15;
							continue;
						}
						return arrayList;
					case 33:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0329;
						default:
							if (false)
							{
							}
							sprឫ2 = new sprឫ();
							spr\u1BFB.ᜀ(A_0, A_1, sprឫ2);
							num = 28;
							continue;
						}
						break;
					case 34:
					{
						int num5;
						num12 = A_1 + num3 - num5;
						num = 25;
						continue;
					}
					case 35:
						if (num7 >= 2)
						{
							num = 34;
							continue;
						}
						num10 = 0;
						num = 31;
						continue;
					}
					break;
					IL_00F2:
					num = 35;
					continue;
					IL_012E:
					num10++;
					num = 5;
					continue;
					IL_0166:
					num = 6;
					continue;
					IL_0248:
					num8 = num9;
					flag = (num8 >= A_1) & (num8 < A_2);
					num = 24;
					continue;
					IL_027B:
					num11 = A_1 + num3 + num6 + 1;
					num = 32;
					continue;
					IL_0329:
					arrayList.AddRange(sprṣ.ᜀ(A_0, A_1, num12));
					num = 3;
					continue;
					IL_0375:
					num7++;
					num = 14;
					continue;
					IL_038C:
					arrayList.Add(sprឫ2);
					num = 4;
					continue;
					IL_03D4:
					num = 12;
					continue;
					IL_0443:
					spr\u1BFB.ᜀ(A_0, num8 + num7, sprឫ);
					num = 18;
				}
			}
			return arrayList;
		}
		}
	}

	// Token: 0x040043DF RID: 17375
	private const float ᜀ = 1.4f;

	// Token: 0x040043E0 RID: 17376
	private const float ᜁ = 0.15f;

	// Token: 0x040043E1 RID: 17377
	private const float ᜂ = 1.5f;

	// Token: 0x040043E2 RID: 17378
	private const double ᜃ = 0.65;

	// Token: 0x040043E3 RID: 17379
	private const float ᜄ = 1.3f;
}
