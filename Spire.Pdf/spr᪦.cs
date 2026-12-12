using System;
using System.Collections;
using Spire.Pdf.Actions;

// Token: 0x02000649 RID: 1609
internal class spr\u1AA6 : sprᯊ
{
	// Token: 0x06002E52 RID: 11858 RVA: 0x00249C1C File Offset: 0x00248C1C
	internal spr\u1AA6(sprᯊ A_0, sprḎ A_1)
		: base(A_0, A_1)
	{
		this.ᜁ = new spr\u1CCB(A_1);
	}

	// Token: 0x06002E53 RID: 11859 RVA: 0x00249C48 File Offset: 0x00248C48
	internal spr\u1AA6(sprḎ A_0)
		: this(new spr\u1CCB(A_0), A_0)
	{
	}

	// Token: 0x06002E54 RID: 11860 RVA: 0x00249C64 File Offset: 0x00248C64
	internal override bool ᜀ(sprἂ A_0)
	{
		bool flag;
		for (;;)
		{
			flag = false;
			spr\u23D0 spr_u23D = A_0 as spr\u23D0;
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					goto IL_0116;
				case 2:
					flag = base.ᜀ(A_0);
					num = 0;
					continue;
				case 3:
					if (spr_u23D.ᜃ())
					{
						num = 5;
						continue;
					}
					goto IL_0116;
				case 4:
					flag = this.ᜀ(spr_u23D);
					num = 1;
					continue;
				case 5:
					num = 9;
					continue;
				case 6:
					if (!flag)
					{
						num = 2;
						continue;
					}
					this.ᜀ();
					sprᯊ.ᜀ(spr_u23D, this.ᜁ);
					num = 10;
					continue;
				case 7:
					num = 3;
					continue;
				case 8:
					if (spr_u23D == null)
					{
						goto IL_0116;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 9:
					if (spr_u23D.ᜀ(0).ᜌ() == 2)
					{
						num = 4;
						continue;
					}
					goto IL_0116;
				case 10:
					return flag;
				}
				break;
				IL_0116:
				num = 6;
			}
		}
		return flag;
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x00249DA8 File Offset: 0x00248DA8
	private new void ᜀ()
	{
		for (;;)
		{
			IEnumerator enumerator = this.ᜂ.GetEnumerator();
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_0139;
				case 2:
					if (true)
					{
					}
					try
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								sprត sprត = (sprត)enumerator.Current;
								this.ᜁ.ᜄ().ᜀ(sprត);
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
							case 3:
								num = 4;
								continue;
							case 4:
								goto IL_00F3;
							}
							IL_00CE:
							num = 2;
							continue;
							goto IL_00CE;
						}
						IL_00F3:
						goto IL_0036;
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
									goto IL_0138;
								case 2:
									goto IL_0136;
								}
								break;
							}
						}
						IL_0136:
						IL_0138:;
					}
					goto IL_0139;
					IL_0036:
					num = 3;
					continue;
				case 3:
					if (this.ᜂ.Count != 0)
					{
						num = 1;
						continue;
					}
					return;
				}
				break;
				IL_0139:
				this.ᜂ.Clear();
				num = 0;
			}
		}
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x00249F18 File Offset: 0x00248F18
	private new bool ᜀ(spr\u23D0 A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				sprឫ sprឫ = A_0.ᜀ(0).ᜀ(0) as sprឫ;
				int num = 6;
				for (;;)
				{
					spr\u23D0 spr_u23D;
					switch (num)
					{
					case 0:
						goto IL_0096;
					case 1:
					{
						ArrayList arrayList;
						if (this.ᜀ(sprឫ, out arrayList, spr_u23D))
						{
							num = 4;
							continue;
						}
						return flag;
					}
					case 2:
						spr_u23D = new spr\u23D0(true);
						num = 1;
						continue;
					case 3:
						return flag;
					case 4:
					{
						if (true)
						{
						}
						spr\u1924 spr_u = A_0.ᜀ(0).ᜀ(1) as spr\u1924;
						num = 5;
						continue;
					}
					case 5:
					{
						spr\u1924 spr_u;
						if (spr_u != null)
						{
							num = 7;
							continue;
						}
						goto IL_008A;
					}
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0096;
						default:
							if (false)
							{
							}
							if (sprឫ != null)
							{
								num = 2;
								continue;
							}
							return flag;
						}
						break;
					case 7:
					{
						ArrayList arrayList;
						spr\u1924 spr_u;
						flag = this.ᜀ(spr_u, arrayList);
						num = 9;
						continue;
					}
					case 8:
						base.ᜀ(spr_u23D);
						num = 3;
						continue;
					case 9:
						goto IL_008A;
					}
					break;
					IL_008A:
					num = 0;
					continue;
					IL_0096:
					if (spr_u23D.\u171A() == 0)
					{
						return flag;
					}
					num = 8;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x0024A07C File Offset: 0x0024907C
	private new bool ᜀ(spr\u1924 A_0, ArrayList A_1)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			sprឫ sprឫ;
			IEnumerator enumerator;
			for (;;)
			{
				flag = false;
				sprឫ = A_0 as sprឫ;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						spr\u23D0 spr_u23D;
						if (spr_u23D != null)
						{
							num = 1;
							continue;
						}
						return flag;
					}
					case 1:
					{
						spr\u23D0 spr_u23D;
						flag = this.ᜀ(spr_u23D, A_1);
						num = 2;
						continue;
					}
					case 2:
						goto IL_00B7;
					case 3:
						goto IL_009F;
					case 4:
					{
						spr\u1924 spr_u = new spr\u1924(sprṣ.ᜂ(sprឫ));
						enumerator = spr_u.GetEnumerator();
						num = 3;
						continue;
					}
					case 5:
					{
						if (sprឫ != null)
						{
							num = 4;
							continue;
						}
						spr\u23D0 spr_u23D = A_0 as spr\u23D0;
						num = 0;
						continue;
					}
					}
					break;
				}
			}
			IL_009F:
			try
			{
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 5;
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
							goto IL_0188;
						default:
						{
							if (false)
							{
							}
							sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
							ArrayList arrayList = this.ᜀ(sprᠡ.ᜇ(), A_1);
							num = 3;
							continue;
						}
						}
						break;
					case 3:
					{
						ArrayList arrayList;
						if (arrayList != null)
						{
							num = 6;
							continue;
						}
						this.ᜀ();
						sprᠡ sprᠡ;
						sprᠡ.ᜇ().ᜅ(A_0.ᜦ().ᜦ());
						flag = base.ᜀ(sprᠡ.ᜇ());
						num = 2;
						continue;
					}
					case 5:
						goto IL_01FE;
					case 6:
					{
						ArrayList arrayList2 = new ArrayList();
						ArrayList arrayList;
						arrayList2.Add(arrayList);
						sprᠡ sprᠡ;
						sprᠡ.ᜇ().ᜅ(sprឫ.ᜦ());
						flag = this.ᜀ((sprឫ)sprᠡ.ᜇ(), arrayList2);
						goto IL_0188;
					}
					}
					IL_012F:
					num = 1;
					continue;
					goto IL_012F;
					IL_0188:
					num = 4;
				}
				IL_01FE:;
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
							goto IL_0246;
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
							goto IL_0248;
						}
						break;
					}
				}
				IL_0246:
				IL_0248:;
			}
			return flag;
			IL_00B7:
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x06002E58 RID: 11864 RVA: 0x0024A2F0 File Offset: 0x002492F0
	private new bool ᜀ(sprឫ A_0, ArrayList A_1)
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
		return true;
	}

	// Token: 0x06002E59 RID: 11865 RVA: 0x0024A330 File Offset: 0x00249330
	private new bool ᜀ(spr\u23D0 A_0, ArrayList A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			bool flag = false;
			spr\u1BFB.ᜁ(A_0);
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						ArrayList arrayList = new ArrayList();
						ArrayList arrayList2;
						arrayList.Add(arrayList2);
						sprឫ sprឫ = new sprឫ();
						sprᠡ sprᠡ;
						sprឫ.ᜅ(sprᠡ.ᜇ().ᜦ());
						this.ᜀ(sprឫ, arrayList);
						flag = this.ᜀ(sprᠡ.ᜇ());
						this.ᜁ.ᜀ(sprᠡ.ᜇ().ᜆ().Bottom - sprᠡ.ᜇ().ᜦ().ᜆ()
							.Y);
						num = 9;
						continue;
					}
					case 1:
					{
						ArrayList arrayList3 = new ArrayList();
						ArrayList arrayList2;
						arrayList3.Add(arrayList2);
						sprᠡ sprᠡ;
						flag = this.ᜀ((sprឫ)sprᠡ.ᜇ(), arrayList3);
						num = 12;
						continue;
					}
					case 2:
						num = 6;
						continue;
					case 3:
						num = 7;
						continue;
					case 4:
					{
						ArrayList arrayList2;
						if (arrayList2 != null)
						{
							num = 3;
							continue;
						}
						this.ᜀ();
						sprᠡ sprᠡ;
						sprᠡ.ᜇ().ᜅ(A_0.ᜦ().ᜦ());
						sprᯊ.ᜀ(sprᠡ.ᜇ(), this.ᜁ);
						flag = this.ᜀ(sprᠡ.ᜇ());
						sprᠡ.ᜇ().ᜅ(A_0);
						num = 8;
						continue;
					}
					case 6:
						goto IL_028A;
					case 7:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is sprឫ)
						{
							goto IL_00B3;
						}
						num = 10;
						continue;
					}
					case 8:
						goto IL_01F9;
					case 9:
						goto IL_01F9;
					case 10:
					{
						sprᠡ sprᠡ;
						if (sprᠡ.ᜇ() is spr\u23D0)
						{
							num = 0;
							continue;
						}
						goto IL_01F9;
					}
					case 11:
					{
						if (!enumerator.MoveNext())
						{
							num = 2;
							continue;
						}
						sprᠡ sprᠡ = (sprᠡ)enumerator.Current;
						ArrayList arrayList2 = this.ᜀ(sprᠡ.ᜇ(), A_1);
						sprᠡ.ᜇ().ᜅ(sprᠡ.ᜇ().ᜦ().ᜦ());
						num = 4;
						continue;
					}
					case 12:
						goto IL_01F9;
					}
					goto IL_0079;
					IL_00B3:
					num = 1;
					continue;
					IL_0079:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B3;
					default:
						if (false)
						{
						}
						break;
					}
					IL_01F9:
					num = 11;
				}
				IL_028A:;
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
							goto IL_02D4;
						case 2:
							goto IL_02D2;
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

	// Token: 0x06002E5A RID: 11866 RVA: 0x0024A630 File Offset: 0x00249630
	private new ArrayList ᜀ(sprἂ A_0, ArrayList A_1)
	{
		ArrayList arrayList;
		for (;;)
		{
			IL_0030:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00DC:
				num = 8;
				break;
			case 1:
				goto IL_0050;
			default:
				goto IL_0050;
			}
			int num2;
			for (;;)
			{
				IL_0002:
				ArrayList arrayList2;
				switch (num)
				{
				case 0:
					return arrayList;
				case 1:
					arrayList = new ArrayList();
					num = 6;
					continue;
				case 2:
					goto IL_0064;
				case 3:
					if (arrayList2 != null)
					{
						num = 7;
						continue;
					}
					goto IL_0064;
				case 4:
					goto IL_00BB;
				case 5:
					if (num2 >= A_1.Count)
					{
						num = 0;
						continue;
					}
					arrayList2 = spr\u1AA6.ᜀ((ArrayList)A_1[num2], A_0);
					num = 3;
					continue;
				case 6:
					goto IL_00F7;
				case 7:
					goto IL_00B9;
				case 8:
					if (arrayList == null)
					{
						num = 1;
						continue;
					}
					goto IL_00F7;
				case 9:
					goto IL_00BB;
				}
				goto IL_0030;
				IL_0064:
				if (true)
				{
				}
				num2++;
				num = 4;
				continue;
				IL_00BB:
				num = 5;
				continue;
				IL_00F7:
				arrayList.AddRange(arrayList2);
				num = 2;
			}
			IL_00B9:
			goto IL_00DC;
			IL_0050:
			if (false)
			{
			}
			arrayList = null;
			num2 = 0;
			num = 9;
			goto IL_0002;
		}
		return arrayList;
	}

	// Token: 0x06002E5B RID: 11867 RVA: 0x0024A74C File Offset: 0x0024974C
	private new static ArrayList ᜀ(ArrayList A_0, sprἂ A_1)
	{
		int num = 11;
		for (;;)
		{
			ArrayList arrayList = null;
			int num2 = 6;
			for (;;)
			{
				spr\u1B6F spr_u1B6F;
				int num3;
				switch (num2)
				{
				case 0:
					return arrayList;
				case 1:
					goto IL_00EE;
				case 2:
					if (spr_u1B6F != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_0065;
				case 3:
					goto IL_0098;
				case 4:
					if (true)
					{
					}
					if (num3 >= A_0.Count)
					{
						num2 = 0;
						continue;
					}
					spr_u1B6F = A_0[num3] as spr\u1B6F;
					num2 = 2;
					continue;
				case 5:
					goto IL_00EE;
				case 6:
					if (A_0.Count == 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_0089;
				case 7:
					if (spr\u2499.ᜁ(spr_u1B6F.ᜀ(), A_1))
					{
						num2 = 12;
						continue;
					}
					goto IL_0098;
				case 8:
					goto IL_00D9;
				case 9:
					arrayList = new ArrayList();
					num2 = 8;
					continue;
				case 10:
					if (arrayList == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_00D9;
				case 11:
					goto IL_0063;
				case 12:
					num2 = 10;
					continue;
				case 13:
					num2 = 7;
					continue;
				}
				break;
				IL_0089:
				num3 = 0;
				num2 = 5;
				continue;
				IL_0098:
				num3++;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0089;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				IL_00D9:
				arrayList.Add(spr_u1B6F);
				num2 = 3;
				continue;
				IL_00EE:
				num2 = 4;
			}
		}
		IL_0063:
		throw new InvalidOperationException(PdfNamedAction.b("\ud988\uea8a\uea8c\uea8e놐\ue192\uf094\uf496\uf698ﲚ\uf39c\uf69e햠쪢쪤즦覨춪첬욮\uddb0횲톴馶", num));
		IL_0065:
		throw new InvalidOperationException(PdfNamedAction.b("\ud988\uea8a\uea8c\uea8e놐\ue192\uf094\uf496\uf698ﲚ\uf39c\uf69e햠쪢쪤즦覨춪첬욮\uddb0횲톴馶", num));
	}

	// Token: 0x06002E5C RID: 11868 RVA: 0x0024A8F4 File Offset: 0x002498F4
	private new bool ᜀ(sprឫ A_0, out ArrayList A_1, spr\u23D0 A_2)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_1 = new ArrayList();
				int num = -1;
				ArrayList arrayList = new ArrayList();
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u1B6F spr_u1B6F;
						if (spr_u1B6F.ᜁ((spr\u1B6F)arrayList[arrayList.Count - 1]))
						{
							num2 = 14;
							continue;
						}
						A_1.Add(arrayList);
						arrayList = new ArrayList();
						arrayList.Add(spr_u1B6F);
						num2 = 3;
						continue;
					}
					case 1:
					{
						if (true)
						{
						}
						ArrayList arrayList2;
						spr\u1B6F spr_u1B6F = this.ᜀ(A_0, num, out arrayList2);
						num2 = 11;
						continue;
					}
					case 2:
						goto IL_0142;
					case 3:
						goto IL_0142;
					case 4:
						if (++num >= A_0.\u1712())
						{
							num2 = 12;
							continue;
						}
						num2 = 17;
						continue;
					case 5:
						A_1.Add(arrayList);
						num2 = 6;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00EE;
						default:
							goto IL_0197;
						}
						break;
					case 7:
						A_2.ᜀ(A_0.ᜀ(num).ᜀ(0));
						num2 = 15;
						continue;
					case 8:
						goto IL_0142;
					case 9:
					{
						if (arrayList.Count != 0)
						{
							num2 = 13;
							continue;
						}
						spr\u1B6F spr_u1B6F;
						arrayList.Add(spr_u1B6F);
						num2 = 16;
						continue;
					}
					case 10:
						if (arrayList.Count != 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_024F;
					case 11:
					{
						spr\u1B6F spr_u1B6F;
						if (spr_u1B6F == null)
						{
							num2 = 7;
							continue;
						}
						num2 = 9;
						continue;
					}
					case 12:
						goto IL_00EE;
					case 13:
						num2 = 0;
						continue;
					case 14:
					{
						spr\u1B6F spr_u1B6F;
						arrayList.Add(spr_u1B6F);
						num2 = 2;
						continue;
					}
					case 15:
						goto IL_0142;
					case 16:
						goto IL_0142;
					case 17:
						if (A_0.ᜀ(num).ᜌ() == 1)
						{
							num2 = 1;
							continue;
						}
						goto IL_00EE;
					}
					break;
					IL_00EE:
					num2 = 10;
					continue;
					IL_0142:
					num2 = 4;
				}
			}
			IL_0197:
			if (false)
			{
			}
			IL_024F:
			return A_1.Count != 0;
		}
	}

	// Token: 0x06002E5D RID: 11869 RVA: 0x0024AB60 File Offset: 0x00249B60
	private new spr\u1B6F ᜀ(sprឫ A_0, int A_1, out ArrayList A_2)
	{
		spr\u1B6F spr_u1B6F;
		for (;;)
		{
			spr_u1B6F = null;
			A_2 = null;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (spr\u1B6F.ᜀ(A_0.ᜀ(A_1).ᜀ(0).ᜋ(), out A_2))
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					goto IL_0146;
				case 1:
					if (A_2 != null)
					{
						num = 5;
						continue;
					}
					return spr_u1B6F;
				case 2:
					goto IL_0146;
				case 3:
					goto IL_0146;
				case 4:
					if (spr\u1B6F.ᜀ(A_0.ᜀ(A_1).ᜀ(0).ᜋ()))
					{
						num = 8;
						continue;
					}
					num = 0;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0141;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 6:
					if (!this.ᜀ(A_2))
					{
						num = 9;
						continue;
					}
					return spr_u1B6F;
				case 7:
					goto IL_0141;
				case 8:
					spr_u1B6F = new spr\u1B6F(A_0.ᜀ(A_1).ᜀ(0), this.ᜃ);
					num = 2;
					continue;
				case 9:
					spr_u1B6F = null;
					num = 10;
					continue;
				case 10:
					return spr_u1B6F;
				}
				break;
				IL_0141:
				spr_u1B6F = new spr\u1B6F(A_0.ᜀ(A_1).ᜀ(0), A_2);
				num = 3;
				continue;
				IL_0146:
				num = 1;
			}
		}
		return spr_u1B6F;
	}

	// Token: 0x06002E5E RID: 11870 RVA: 0x0024ACD4 File Offset: 0x00249CD4
	private new bool ᜀ(ArrayList A_0)
	{
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			bool flag = true;
			IEnumerator enumerator = A_0.GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 5;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 6;
						continue;
					}
					case 1:
						goto IL_00D7;
					case 3:
						flag = false;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case 4:
						goto IL_00CB;
					case 5:
						goto IL_00CB;
					case 6:
					{
						int num2;
						if (num2 > 32767)
						{
							num = 3;
							continue;
						}
						break;
					}
					}
					IL_0083:
					num = 0;
					continue;
					goto IL_0083;
					IL_00CB:
					num = 1;
				}
				IL_00D7:;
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
							goto IL_011B;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_011D;
						case 2:
							disposable.Dispose();
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_011B:
				IL_011D:;
			}
			return flag;
		}
		}
	}

	// Token: 0x040024B0 RID: 9392
	private new const int ᜀ = 32767;

	// Token: 0x040024B1 RID: 9393
	private new readonly spr\u1CCB ᜁ;

	// Token: 0x040024B2 RID: 9394
	private readonly ArrayList ᜂ = new ArrayList();

	// Token: 0x040024B3 RID: 9395
	private int ᜃ;
}
