using System;
using System.Collections;
using System.Drawing;

// Token: 0x02000B15 RID: 2837
internal class sprᨸ
{
	// Token: 0x060058DA RID: 22746 RVA: 0x004772D8 File Offset: 0x004762D8
	internal sprᨸ(spr᮱ A_0)
	{
		this.ᜁ = new spr᮱();
		this.ᜃ = new spr᮱();
		this.ᜂ = new spr᮱();
		this.ᜅ = A_0;
		this.ᜆ = new spr᮱();
		this.ᜀ = -1;
		this.ᜆ();
	}

	// Token: 0x060058DB RID: 22747 RVA: 0x0047732C File Offset: 0x0047632C
	private void ᜆ()
	{
		for (;;)
		{
			for (;;)
			{
				bool flag = true;
				spr\u1B5A spr_u1B5A = this.ᜅ();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (spr_u1B5A == null)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						this.ᜁ(spr_u1B5A);
						this.ᜀ(spr_u1B5A);
						num = 4;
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
							break;
						}
						this.ᜂ.ᜀ(this.ᜃ);
						this.ᜃ.\u171B();
						flag = false;
						num = 5;
						continue;
					case 2:
						if (!flag)
						{
							num = 3;
							continue;
						}
						break;
					case 3:
						goto IL_00A0;
					case 4:
						goto IL_0062;
					case 5:
						goto IL_0062;
					}
					break;
					IL_0062:
					this.ᜃ();
					this.ᜂ();
					this.ᜁ();
					this.ᜀ();
					num = 2;
				}
			}
		}
		IL_00A0:
		this.ᜅ.ᜢ();
		this.ᜆ.ᜢ();
	}

	// Token: 0x060058DC RID: 22748 RVA: 0x0047743C File Offset: 0x0047643C
	private spr\u1B5A ᜅ()
	{
		spr\u1B5A spr_u1B5A;
		for (;;)
		{
			spr_u1B5A = null;
			this.ᜀ++;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					for (;;)
					{
						spr_u1B5A = new spr\u1B5A(this.ᜅ.ᜀ(this.ᜀ));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_007E;
						}
					}
					IL_007E:
					if (false)
					{
					}
					num = 2;
					continue;
				case 1:
					if (this.ᜀ < this.ᜅ.\u1712())
					{
						num = 0;
						continue;
					}
					return spr_u1B5A;
				case 2:
					return spr_u1B5A;
				}
				break;
			}
		}
		return spr_u1B5A;
	}

	// Token: 0x060058DD RID: 22749 RVA: 0x004774E8 File Offset: 0x004764E8
	private void ᜁ(spr\u1B5A A_0)
	{
		switch (0)
		{
		default:
		{
			this.ᜄ = new Hashtable();
			IEnumerator enumerator = this.ᜃ.GetEnumerator();
			try
			{
				int num = 1;
				for (;;)
				{
					spr\u1DBB spr_u1DBB;
					switch (num)
					{
					case 0:
					{
						sprᠡ sprᠡ;
						this.ᜄ.Add(sprᠡ, spr_u1DBB.ᜁ(0));
						num = 10;
						continue;
					}
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						spr_u1DBB = sprᨸ.ᜀ(sprᠡ, A_0);
						num = 6;
						continue;
					}
					case 3:
						try
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 2:
									goto IL_01F8;
								case 3:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num = 4;
										continue;
									}
									sprᠡ sprᠡ2 = (sprᠡ)enumerator2.Current;
									spr\u1B4F spr_u1B4F = new spr\u1B4F(sprᠡ2);
									this.ᜁ.ᜀ(spr_u1B4F);
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										num = 1;
										continue;
									}
									break;
								}
								case 4:
									num = 2;
									continue;
								}
								IL_0187:
								num = 3;
								continue;
								goto IL_0187;
							}
							IL_01F8:
							goto IL_0098;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable = enumerator2 as IDisposable;
								num = 0;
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
										goto IL_0245;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0243;
									}
									break;
								}
							}
							IL_0243:
							IL_0245:;
						}
						goto IL_0246;
					case 4:
						goto IL_0246;
					case 5:
						goto IL_0252;
					case 6:
						if (!spr_u1DBB.ᜇ())
						{
							num = 7;
							continue;
						}
						break;
					case 7:
						num = 8;
						continue;
					case 8:
					{
						if (spr_u1DBB.ᜐ() == 1)
						{
							num = 0;
							continue;
						}
						sprᠡ sprᠡ;
						this.ᜂ.ᜀ(sprᠡ.ᜇ());
						sprᠡ.ᜆ();
						IEnumerator enumerator2 = spr_u1DBB.ᜎ();
						num = 3;
						continue;
					}
					case 10:
						goto IL_0098;
					}
					goto IL_0070;
					IL_0098:
					sprᨸ.ᜀ(A_0, spr_u1DBB);
					num = 9;
					continue;
					IL_00E4:
					num = 2;
					continue;
					IL_0070:
					goto IL_00E4;
					IL_0246:
					num = 5;
				}
				IL_0252:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable2 = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_029A;
						case 1:
							if (disposable2 != null)
							{
								num = 2;
								continue;
							}
							goto IL_029C;
						case 2:
							disposable2.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_029A:
				IL_029C:;
			}
			if (true)
			{
			}
			this.ᜄ();
			return;
		}
		}
	}

	// Token: 0x060058DE RID: 22750 RVA: 0x004777D4 File Offset: 0x004767D4
	private void ᜄ()
	{
		for (;;)
		{
			spr\u1DBB spr_u1DBB = this.ᜀ(this.ᜃ, true);
			spr_u1DBB.ᜀ(this.ᜀ(this.ᜂ, false));
			this.ᜀ(spr_u1DBB);
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜀ + 1 < this.ᜅ.\u1712())
					{
						num = 3;
						continue;
					}
					goto IL_00EB;
				case 1:
					goto IL_00EB;
				case 2:
					spr_u1DBB = this.ᜀ(this.ᜅ.ᜀ(this.ᜀ + 1), false);
					this.ᜀ(spr_u1DBB);
					goto IL_009B;
				case 3:
					num = 4;
					continue;
				case 4:
					if (spr\u2499.ᜉ(this.ᜅ.ᜀ(this.ᜀ), this.ᜅ.ᜀ(this.ᜀ + 1)))
					{
						num = 2;
						continue;
					}
					goto IL_00EB;
				}
				break;
				IL_009B:
				num = 1;
				continue;
				IL_00EB:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009B;
				default:
					goto IL_0101;
				}
			}
		}
		IL_0101:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x060058DF RID: 22751 RVA: 0x004778F0 File Offset: 0x004768F0
	private static void ᜀ(spr\u1B5A A_0, spr\u1DBB A_1)
	{
		IEnumerator enumerator = A_1.ᜎ();
		try
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_0099;
				case 3:
				{
					if (!enumerator.MoveNext())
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
							num = 0;
							continue;
						}
					}
					sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
					A_0.ᜂ(sprᠡ.ᜈ());
					num = 4;
					continue;
				}
				}
				IL_005B:
				num = 3;
				continue;
				goto IL_005B;
			}
			IL_0099:;
		}
		finally
		{
			for (;;)
			{
				if (true)
				{
				}
				IDisposable disposable = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00E1;
					case 1:
						if (disposable != null)
						{
							num = 2;
							continue;
						}
						goto IL_00E3;
					case 2:
						disposable.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_00E1:
			IL_00E3:;
		}
	}

	// Token: 0x060058E0 RID: 22752 RVA: 0x004779F4 File Offset: 0x004769F4
	private static spr\u1DBB ᜀ(sprᠡ A_0, spr\u1B5A A_1)
	{
		spr\u1DBB spr_u1DBB;
		for (;;)
		{
			IL_0034:
			spr_u1DBB = new spr\u1DBB();
			int num = 0;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C4:
				num2 = 9;
				break;
			default:
				if (false)
				{
				}
				num2 = 8;
				break;
			}
			for (;;)
			{
				sprᠡ sprᠡ;
				switch (num2)
				{
				case 0:
					if (!spr\u2499.ᜍ(A_0.ᜇ(), sprᠡ.ᜇ()))
					{
						num2 = 1;
						continue;
					}
					goto IL_012F;
				case 1:
					num2 = 4;
					continue;
				case 2:
					goto IL_0076;
				case 3:
					if (!A_1.ᜁ(num))
					{
						num2 = 7;
						continue;
					}
					goto IL_0062;
				case 4:
					if (spr\u2499.ᜍ(sprᠡ.ᜇ(), A_0.ᜇ()))
					{
						num2 = 10;
						continue;
					}
					goto IL_0062;
				case 5:
					return spr_u1DBB;
				case 6:
					goto IL_0062;
				case 7:
					sprᠡ = A_1.ᜀ().ᜁ(num);
					num2 = 0;
					continue;
				case 8:
					goto IL_0060;
				case 9:
					if (num >= A_1.ᜀ().ᜌ())
					{
						num2 = 5;
						continue;
					}
					num2 = 3;
					continue;
				case 10:
					goto IL_012F;
				}
				goto IL_0034;
				IL_0062:
				if (true)
				{
				}
				num++;
				num2 = 2;
				continue;
				IL_012F:
				spr_u1DBB.ᜄ(sprᠡ);
				num2 = 6;
			}
			IL_0076:
			IL_0060:
			goto IL_00C4;
		}
		return spr_u1DBB;
	}

	// Token: 0x060058E1 RID: 22753 RVA: 0x00477B48 File Offset: 0x00476B48
	private void ᜀ(spr\u1B5A A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00BB;
					case 1:
						goto IL_003A;
					case 2:
						goto IL_0097;
					case 3:
						if (!A_0.ᜁ(num))
						{
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						goto IL_003A;
					case 4:
					{
						spr\u1B4F spr_u1B4F = new spr\u1B4F(A_0.ᜀ().ᜁ(num));
						this.ᜁ.ᜀ(spr_u1B4F);
						num2 = 1;
						continue;
					}
					case 5:
						if (num >= A_0.ᜀ().ᜌ())
						{
							num2 = 0;
							continue;
						}
						num2 = 3;
						continue;
					case 6:
						goto IL_0097;
					}
					break;
					IL_003A:
					num++;
					num2 = 6;
					continue;
					IL_0097:
					num2 = 5;
				}
			}
			IL_00BB:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00D1;
			}
		}
		IL_00D1:
		if (false)
		{
		}
	}

	// Token: 0x060058E2 RID: 22754 RVA: 0x00477C30 File Offset: 0x00476C30
	private void ᜃ()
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
		spr\u1DBB spr_u1DBB = this.ᜀ(this.ᜁ, true);
		this.ᜀ(spr_u1DBB);
	}

	// Token: 0x060058E3 RID: 22755 RVA: 0x00477C80 File Offset: 0x00476C80
	private void ᜂ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0054;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 0;
				break;
			}
			break;
		}
		for (;;)
		{
			IL_0035:
			switch (num)
			{
			case 1:
				goto IL_00F0;
			case 2:
			{
				spr᮱ spr᮱;
				this.ᜃ.ᜀ(spr᮱);
				if (true)
				{
				}
				num = 1;
				continue;
			}
			case 3:
				try
				{
					num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
						{
							PointF pointF;
							spr\u1B4F spr_u1B4F;
							if (pointF != spr_u1B4F.ᜂ())
							{
								num = 5;
								continue;
							}
							break;
						}
						case 3:
							goto IL_01C9;
						case 4:
						{
							IEnumerator enumerator;
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
							spr\u1B4F spr_u1B4F = (spr\u1B4F)sprᠡ.ᜇ();
							PointF pointF = spr_u1B4F.ᜂ();
							spr_u1B4F.ᜀ((sprᠡ)this.ᜄ[sprᠡ]);
							num = 1;
							continue;
						}
						case 5:
						{
							spr᮱ spr᮱;
							spr\u1B4F spr_u1B4F;
							spr᮱.ᜀ(spr_u1B4F);
							sprᠡ sprᠡ;
							sprᠡ.ᜆ();
							num = 2;
							continue;
						}
						}
						IL_0125:
						num = 4;
						continue;
						goto IL_0125;
					}
					IL_01C9:
					goto IL_006A;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator;
						IDisposable disposable = enumerator as IDisposable;
						num = 0;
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
								goto IL_0216;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0214;
							}
							break;
						}
					}
					IL_0214:
					IL_0216:;
				}
				return;
				IL_006A:
				this.ᜄ.Clear();
				this.ᜃ.ᜢ();
				num = 4;
				continue;
			case 4:
			{
				spr᮱ spr᮱;
				if (spr᮱.\u171A() != 0)
				{
					num = 2;
					continue;
				}
				return;
			}
			case 5:
			{
				spr᮱ spr᮱ = new spr᮱();
				IEnumerator enumerator = this.ᜄ.Keys.GetEnumerator();
				num = 3;
				continue;
			}
			}
			goto IL_0054;
		}
		IL_00F0:
		return;
		IL_0054:
		if (this.ᜄ != null)
		{
			num = 5;
			goto IL_0035;
		}
	}

	// Token: 0x060058E4 RID: 22756 RVA: 0x00477EB4 File Offset: 0x00476EB4
	private void ᜁ()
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
		this.ᜃ.ᜀ(this.ᜁ);
		this.ᜁ.\u171B();
	}

	// Token: 0x060058E5 RID: 22757 RVA: 0x00477F0C File Offset: 0x00476F0C
	private void ᜀ()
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
			switch (0)
			{
			}
			break;
		}
		IEnumerator enumerator = this.ᜂ.GetEnumerator();
		try
		{
			int num = 9;
			for (;;)
			{
				spr\u1B4F spr_u1B4F;
				IEnumerator enumerator3;
				switch (num)
				{
				case 0:
				{
					sprឫ sprឫ = new sprឫ();
					IEnumerator enumerator2 = spr_u1B4F.GetEnumerator();
					num = 10;
					continue;
				}
				case 1:
				{
					try
					{
						num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								num = 4;
								continue;
							case 2:
							{
								if (!enumerator3.MoveNext())
								{
									num = 0;
									continue;
								}
								sprᠡ sprᠡ = (sprᠡ)enumerator3.Current;
								sprᠡ.ᜆ();
								num = 1;
								continue;
							}
							case 4:
								goto IL_039E;
							}
							IL_0358:
							num = 2;
							continue;
							goto IL_0358;
						}
						IL_039E:
						goto IL_02E5;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator3 as IDisposable;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_03E9;
								case 1:
									if (disposable != null)
									{
										num = 2;
										continue;
									}
									goto IL_03EB;
								case 2:
									disposable.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						IL_03E9:
						IL_03EB:;
					}
					goto Block_6;
					IL_02E5:
					sprឫ sprឫ;
					ArrayList arrayList = sprṣ.ᜂ(sprឫ);
					IEnumerator enumerator4 = arrayList.GetEnumerator();
					num = 4;
					continue;
				}
				case 2:
					goto IL_02BC;
				case 3:
					if (this.ᜀ(spr_u1B4F))
					{
						num = 0;
						continue;
					}
					break;
				case 4:
					try
					{
						num = 5;
						for (;;)
						{
							IEnumerator enumerator4;
							sprឫ sprឫ2;
							switch (num)
							{
							case 1:
							{
								IEnumerator enumerator5 = sprឫ2.GetEnumerator();
								num = 2;
								continue;
							}
							case 2:
								try
								{
									num = 3;
									for (;;)
									{
										switch (num)
										{
										case 1:
										{
											IEnumerator enumerator5;
											if (!enumerator5.MoveNext())
											{
												num = 4;
												continue;
											}
											sprᠡ sprᠡ2 = (sprᠡ)enumerator5.Current;
											this.ᜆ.ᜀ(sprᠡ2.ᜇ());
											num = 0;
											continue;
										}
										case 2:
											goto IL_01DC;
										case 4:
											num = 2;
											continue;
										}
										IL_01B6:
										num = 1;
										continue;
										goto IL_01B6;
									}
									IL_01DC:
									break;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator5;
										IDisposable disposable2 = enumerator5 as IDisposable;
										num = 2;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_0227;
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
												goto IL_0229;
											}
											break;
										}
									}
									IL_0227:
									IL_0229:;
								}
								goto IL_022A;
							case 3:
								num = 7;
								continue;
							case 4:
								goto IL_026E;
							case 6:
								if (!enumerator4.MoveNext())
								{
									num = 9;
									continue;
								}
								goto IL_022A;
							case 7:
								if ((double)sprឫ2.ᜐ() < sprᨸ.ᜇ)
								{
									num = 1;
									continue;
								}
								goto IL_0146;
							case 8:
								if (sprឫ2.\u1712() == 2)
								{
									num = 3;
									continue;
								}
								goto IL_0146;
							case 9:
								num = 4;
								continue;
							}
							IL_0120:
							num = 6;
							continue;
							goto IL_0120;
							IL_0146:
							this.ᜆ.ᜀ(sprឫ2);
							num = 0;
							continue;
							IL_022A:
							sprឫ2 = (sprឫ)enumerator4.Current;
							num = 8;
						}
						IL_026E:
						break;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator4;
							IDisposable disposable3 = enumerator4 as IDisposable;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_02B9;
								case 1:
									if (disposable3 != null)
									{
										num = 2;
										continue;
									}
									goto IL_02BB;
								case 2:
									disposable3.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						IL_02B9:
						IL_02BB:;
					}
					goto IL_02BC;
				case 5:
					if (spr_u1B4F != null)
					{
						num = 2;
						continue;
					}
					break;
				case 6:
					goto IL_050E;
				case 7:
					num = 6;
					continue;
				case 8:
					if (!enumerator.MoveNext())
					{
						num = 7;
						continue;
					}
					goto IL_04AD;
				case 10:
					goto IL_03EC;
				}
				goto IL_0089;
				IL_02BC:
				num = 3;
				continue;
				IL_0307:
				num = 8;
				continue;
				IL_0089:
				goto IL_0307;
				IL_04AD:
				sprᠡ sprᠡ3 = (sprᠡ)enumerator.Current;
				spr_u1B4F = sprᠡ3.ᜇ() as spr\u1B4F;
				num = 5;
				continue;
				Block_6:
				try
				{
					IL_03EC:
					num = 2;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_045F;
						case 3:
						{
							IEnumerator enumerator2;
							if (!enumerator2.MoveNext())
							{
								num = 4;
								continue;
							}
							sprᠡ sprᠡ4 = (sprᠡ)enumerator2.Current;
							sprឫ sprឫ;
							sprឫ.ᜀ(sprᠡ4.ᜇ());
							num = 0;
							continue;
						}
						case 4:
							num = 1;
							continue;
						}
						IL_0439:
						num = 3;
						continue;
						goto IL_0439;
					}
					IL_045F:
					goto IL_04E9;
				}
				finally
				{
					for (;;)
					{
						IEnumerator enumerator2;
						IDisposable disposable4 = enumerator2 as IDisposable;
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable4.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable4 != null)
								{
									num = 0;
									continue;
								}
								goto IL_04AC;
							case 2:
								goto IL_04AA;
							}
							break;
						}
					}
					IL_04AA:
					IL_04AC:;
				}
				goto IL_04AD;
				IL_04E9:
				enumerator3 = spr_u1B4F.GetEnumerator();
				num = 1;
			}
			IL_050E:;
		}
		finally
		{
			for (;;)
			{
				IDisposable disposable5 = enumerator as IDisposable;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0556;
					case 1:
						if (disposable5 != null)
						{
							num = 2;
							continue;
						}
						goto IL_0558;
					case 2:
						disposable5.Dispose();
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_0556:
			IL_0558:;
		}
		this.ᜂ.\u171B();
	}

	// Token: 0x060058E6 RID: 22758 RVA: 0x004784FC File Offset: 0x004774FC
	private bool ᜀ(spr\u1B4F A_0)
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
		return spr\u2499.ᜃ(A_0);
	}

	// Token: 0x060058E7 RID: 22759 RVA: 0x00478540 File Offset: 0x00477540
	private spr\u1DBB ᜀ(IEnumerable A_0, bool A_1)
	{
		int num;
		spr\u1DBB spr_u1DBB;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			for (;;)
			{
				IL_0036:
				if (true)
				{
				}
				IEnumerator enumerator2;
				switch (num)
				{
				case 0:
					try
					{
						num = 7;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								sprᠡ sprᠡ;
								spr_u1DBB.ᜄ(sprᠡ);
								sprᠡ sprᠡ2;
								spr_u1DBB.ᜄ(sprᠡ2);
								num = 3;
								continue;
							}
							case 1:
							{
								sprᠡ sprᠡ;
								sprᠡ sprᠡ2 = (sprᠡ)this.ᜄ[sprᠡ];
								RectangleF rectangleF = RectangleF.Union(sprᠡ.ᜇ().ᜆ(), sprᠡ2.ᜇ().ᜆ());
								num = 6;
								continue;
							}
							case 2:
							{
								sprᠡ sprᠡ;
								if (!spr_u1DBB.ᜀ(sprᠡ))
								{
									num = 1;
									continue;
								}
								break;
							}
							case 4:
								goto IL_0330;
							case 5:
								try
								{
									num = 1;
									for (;;)
									{
										sprᠡ sprᠡ;
										switch (num)
										{
										case 2:
										{
											sprᠡ sprᠡ3;
											spr_u1DBB.ᜄ(sprᠡ3);
											num = 9;
											continue;
										}
										case 3:
											num = 10;
											continue;
										case 4:
										{
											sprᠡ sprᠡ3;
											if (!spr_u1DBB.ᜀ(sprᠡ3))
											{
												num = 3;
												continue;
											}
											break;
										}
										case 5:
											goto IL_022A;
										case 6:
											num = 12;
											continue;
										case 7:
										{
											sprᠡ sprᠡ3;
											if (!sprᠡ.ᜁ(sprᠡ3, sprᠡ))
											{
												num = 8;
												continue;
											}
											break;
										}
										case 8:
											num = 4;
											continue;
										case 9:
											goto IL_0206;
										case 10:
										{
											RectangleF rectangleF;
											sprᠡ sprᠡ3;
											if (sprᨸ.ᜀ(rectangleF, sprᠡ3.ᜇ()))
											{
												num = 6;
												continue;
											}
											break;
										}
										case 11:
										{
											IEnumerator enumerator;
											if (!enumerator.MoveNext())
											{
												num = 13;
												continue;
											}
											sprᠡ sprᠡ3 = (sprᠡ)enumerator.Current;
											num = 7;
											continue;
										}
										case 12:
											if (A_1)
											{
												num = 2;
												continue;
											}
											goto IL_0206;
										case 13:
											num = 5;
											continue;
										}
										IL_0134:
										num = 11;
										continue;
										goto IL_0134;
										IL_0206:
										spr_u1DBB.ᜄ(sprᠡ);
										num = 0;
									}
									IL_022A:;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator;
										IDisposable disposable = enumerator as IDisposable;
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 0:
												if (disposable != null)
												{
													num = 2;
													continue;
												}
												goto IL_0274;
											case 1:
												goto IL_0272;
											case 2:
												disposable.Dispose();
												num = 1;
												continue;
											}
											break;
										}
									}
									IL_0272:
									IL_0274:;
								}
								break;
							case 6:
							{
								RectangleF rectangleF;
								if (rectangleF.IsEmpty)
								{
									num = 0;
									continue;
								}
								IEnumerator enumerator = A_0.GetEnumerator();
								num = 5;
								continue;
							}
							case 8:
								num = 4;
								continue;
							case 9:
							{
								if (!enumerator2.MoveNext())
								{
									num = 8;
									continue;
								}
								sprᠡ sprᠡ = (sprᠡ)enumerator2.Current;
								num = 2;
								continue;
							}
							}
							IL_0275:
							num = 9;
							continue;
							goto IL_0275;
						}
						IL_0330:
						return spr_u1DBB;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable2 = enumerator2 as IDisposable;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (disposable2 != null)
									{
										num = 1;
										continue;
									}
									goto IL_037A;
								case 1:
									disposable2.Dispose();
									num = 2;
									continue;
								case 2:
									goto IL_0378;
								}
								break;
							}
						}
						IL_0378:
						IL_037A:;
					}
					goto IL_037B;
				case 1:
					if (this.ᜄ != null)
					{
						num = 2;
						continue;
					}
					return spr_u1DBB;
				case 2:
					goto IL_037B;
				}
				goto IL_0051;
				IL_037B:
				enumerator2 = this.ᜄ.Keys.GetEnumerator();
				num = 0;
			}
			return spr_u1DBB;
		default:
			if (false)
			{
			}
			num = 0;
			switch (num)
			{
			}
			break;
		}
		IL_0051:
		spr_u1DBB = new spr\u1DBB();
		num = 1;
		goto IL_0036;
	}

	// Token: 0x060058E8 RID: 22760 RVA: 0x00478920 File Offset: 0x00477920
	private void ᜀ(spr\u1DBB A_0)
	{
		switch (0)
		{
		default:
		{
			spr᮱ spr᮱ = new spr᮱();
			spr᮱ spr᮱2 = new spr᮱();
			IEnumerator enumerator = A_0.ᜎ();
			try
			{
				sprᠡ sprᠡ;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0086:
					sprᠡ = (sprᠡ)enumerator.Current;
					num = 5;
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 7;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_013C;
					case 1:
						goto IL_010F;
					case 2:
					{
						sprᠡ sprᠡ2 = (sprᠡ)this.ᜄ[sprᠡ];
						spr\u1B4F spr_u1B4F = new spr\u1B4F(sprᠡ2);
						spr᮱.ᜀ(spr_u1B4F);
						this.ᜄ.Remove(sprᠡ);
						num = 1;
						continue;
					}
					case 3:
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						goto IL_0086;
					case 4:
						num = 0;
						continue;
					case 5:
						if (this.ᜄ.ContainsKey(sprᠡ))
						{
							num = 2;
							continue;
						}
						goto IL_010F;
					}
					IL_00B5:
					num = 3;
					continue;
					goto IL_00B5;
					IL_010F:
					spr᮱2.ᜀ(sprᠡ.ᜇ());
					sprᠡ.ᜆ();
					num = 6;
				}
				IL_013C:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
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
							goto IL_0186;
						case 2:
							goto IL_0184;
						}
						break;
					}
				}
				IL_0184:
				IL_0186:;
			}
			this.ᜁ.ᜀ(spr᮱);
			this.ᜂ.ᜀ(spr᮱2);
			return;
		}
		}
	}

	// Token: 0x060058E9 RID: 22761 RVA: 0x00478AE8 File Offset: 0x00477AE8
	private static bool ᜀ(RectangleF A_0, sprἂ A_1)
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
		bool flag = !spr\u2499.ᜁ(A_1.ᜆ(), A_0);
		return flag | !spr\u2499.ᜁ(A_0, A_1.ᜆ());
	}

	// Token: 0x060058EA RID: 22762 RVA: 0x00478B48 File Offset: 0x00477B48
	internal spr᮱ ᜇ()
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

	// Token: 0x060058EB RID: 22763 RVA: 0x00478B8C File Offset: 0x00477B8C
	// Note: this type is marked as 'beforefieldinit'.
	static sprᨸ()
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
		sprᨸ.ᜇ = 0.20000000298023224;
	}

	// Token: 0x04003E89 RID: 16009
	private int ᜀ;

	// Token: 0x04003E8A RID: 16010
	private spr᮱ ᜁ;

	// Token: 0x04003E8B RID: 16011
	private spr᮱ ᜂ;

	// Token: 0x04003E8C RID: 16012
	private spr᮱ ᜃ;

	// Token: 0x04003E8D RID: 16013
	private Hashtable ᜄ;

	// Token: 0x04003E8E RID: 16014
	private spr᮱ ᜅ;

	// Token: 0x04003E8F RID: 16015
	private spr᮱ ᜆ;

	// Token: 0x04003E90 RID: 16016
	private static readonly double ᜇ;
}
