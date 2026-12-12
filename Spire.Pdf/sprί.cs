using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x0200088A RID: 2186
internal class sprί : spr\u2289
{
	// Token: 0x0600435D RID: 17245 RVA: 0x00360FF0 File Offset: 0x0035FFF0
	public sprί(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (sprΆ)A_0;
	}

	// Token: 0x0600435E RID: 17246 RVA: 0x00361010 File Offset: 0x00360010
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				base.ᜅ().ᜀ(A_0, A_1);
				IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
				int num = 8;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜀ.ᜆ().ᜂ())
						{
							num = 7;
							continue;
						}
						return;
					case 1:
						if (this.ᜀ.ᜋ())
						{
							num = 6;
							continue;
						}
						goto IL_007E;
					case 2:
						goto IL_0192;
					case 3:
					{
						spr\u2286 spr_u;
						base.ᜂ(spr_u, A_1);
						num = 2;
						continue;
					}
					case 4:
						if (this.ᜀ.ᜅ())
						{
							goto IL_00A9;
						}
						goto IL_0192;
					case 5:
						goto IL_007E;
					case 6:
					{
						spr\u2286 spr_u;
						base.ᜃ(spr_u, A_1);
						num = 5;
						continue;
					}
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A9;
						default:
						{
							if (false)
							{
							}
							spr\u2286 spr_u;
							this.ᜀ(spr_u, A_1);
							num = 9;
							continue;
						}
						}
						break;
					case 8:
					{
						try
						{
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									num = 2;
									continue;
								case 2:
									goto IL_0145;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
									PointF[] array = A_0.ᜀ(spr_u1F8A);
									this.ᜀ(spr_u1F8A, array, A_1);
									num = 3;
									continue;
								}
								}
								IL_0120:
								num = 4;
								continue;
								goto IL_0120;
							}
							IL_0145:
							goto IL_01F6;
						}
						finally
						{
							for (;;)
							{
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
										goto IL_0191;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_018F;
									}
									break;
								}
							}
							IL_018F:
							IL_0191:;
						}
						goto IL_0192;
						IL_01F6:
						spr\u2286 spr_u = (spr\u2286)A_0;
						num = 1;
						continue;
					}
					case 9:
						return;
					}
					break;
					IL_007E:
					if (true)
					{
					}
					num = 4;
					continue;
					IL_00A9:
					num = 3;
					continue;
					IL_0192:
					num = 0;
				}
			}
			return;
		}
	}

	// Token: 0x0600435F RID: 17247 RVA: 0x00361254 File Offset: 0x00360254
	protected override void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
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
		sprί.ᜁ(this.ᜀ, this.ᜀ.ᜌ(), A_0, A_1);
	}

	// Token: 0x06004360 RID: 17248 RVA: 0x003612A8 File Offset: 0x003602A8
	protected override void ᜁ(spr\u1D51 A_0, sprᝨ A_1)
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
		sprί.ᜀ(this.ᜀ, this.ᜀ.ᜌ(), A_0, A_1);
	}

	// Token: 0x06004361 RID: 17249 RVA: 0x003612FC File Offset: 0x003602FC
	internal static void ᜁ(spr\u1D9D A_0, bool A_1, spr\u1D51 A_2, sprᝨ A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00F8:
				if (true)
				{
				}
				num = 2;
				break;
			case 1:
				goto IL_002E;
			default:
				goto IL_002E;
			}
			spr\u1F8A spr_u1F8A;
			int num2;
			string[] array;
			for (;;)
			{
				IL_0036:
				switch (num)
				{
				case 0:
					goto IL_008B;
				case 1:
					return;
				case 2:
					goto IL_008B;
				case 3:
					goto IL_0089;
				case 4:
					if (spr_u1F8A.ᜅ().ᜀ())
					{
						num = 3;
						continue;
					}
					goto IL_0112;
				case 5:
				{
					if (num2 >= array.Length)
					{
						num = 1;
						continue;
					}
					spr\u24A6 spr_u24A = spr\u24E4.ᜀ(true, A_1, spr_u1F8A.ᜊ(), spr_u1F8A.ᜅ().ᜀ(num2), A_2.ᜉ(), A_2.ᜎ(), A_2.ᜇ(), A_3);
					A_2.ᜀ(spr_u24A, array[num2]);
					num2++;
					num = 0;
					continue;
				}
				}
				goto IL_0055;
				IL_008B:
				num = 5;
			}
			IL_0089:
			array = spr\u2289.ᜀ(A_0, spr_u1F8A);
			num2 = 0;
			goto IL_00F8;
			IL_0112:
			sprί.ᜀ(A_0, A_1, A_2, A_3);
			return;
			IL_002E:
			if (false)
			{
			}
			IL_0055:
			spr_u1F8A = (spr\u1F8A)A_0.ᜎ()[0];
			num = 4;
			goto IL_0036;
		}
		}
	}

	// Token: 0x06004362 RID: 17250 RVA: 0x00361424 File Offset: 0x00360424
	internal static void ᜀ(spr\u1D9D A_0, bool A_1, spr\u1D51 A_2, sprᝨ A_3)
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
			switch (0)
			{
			default:
			{
				IEnumerator enumerator = A_0.ᜎ().GetEnumerator();
				try
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
							spr\u24A6 spr_u24A = spr\u24E4.ᜀ(true, A_1, spr_u1F8A.ᜊ(), spr_u1F8A.ᜈ(), A_2.ᜉ(), A_2.ᜎ(), A_2.ᜇ(), A_3);
							A_2.ᜀ(spr_u24A, spr_u1F8A.ᜇ());
							num = 1;
							continue;
						}
						case 1:
							goto IL_00B3;
						case 2:
							num = 3;
							continue;
						case 3:
							goto IL_00DE;
						}
						goto IL_005E;
						IL_00B3:
						num = 0;
						continue;
						IL_005E:
						if (true)
						{
						}
						goto IL_00B3;
					}
					IL_00DE:;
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
								goto IL_0124;
							case 1:
								disposable.Dispose();
								num = 2;
								continue;
							case 2:
								goto IL_0122;
							}
							break;
						}
					}
					IL_0122:
					IL_0124:;
				}
				break;
			}
			}
			break;
		}
	}

	// Token: 0x06004363 RID: 17251 RVA: 0x00361570 File Offset: 0x00360570
	private void ᜀ(spr\u2286 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				int num3;
				switch (num)
				{
				case 0:
					goto IL_01B3;
				case 1:
					return;
				case 2:
				{
					sprᡯ sprᡯ;
					if (sprᡯ != null)
					{
						num = 4;
						continue;
					}
					goto IL_017F;
				}
				case 3:
					num = 2;
					continue;
				case 4:
					num = 14;
					continue;
				case 5:
					goto IL_0192;
				case 6:
					goto IL_017F;
				case 7:
				{
					sprᡯ sprᡯ;
					sprᡯ sprᡯ2;
					PointF pointF = A_0.ᜈ(sprᡯ2.ᜀ(), sprᡯ.ᜀ());
					sprᡯ sprᡯ3;
					sprᡯ sprᡯ4;
					PointF pointF2 = A_0.ᜈ(sprᡯ3.ᜀ(), sprᡯ4.ᜀ());
					float num2;
					spr\u1C79.ᜀ(pointF, pointF2, num2, this.ᜀ.ᜆ(), A_1);
					if (true)
					{
					}
					num = 6;
					continue;
				}
				case 9:
				{
					spr\u1F8A spr_u1F8A;
					if (num3 >= spr_u1F8A.ᜉ())
					{
						num = 1;
						continue;
					}
					sprᡯ sprᡯ2 = spr_u1F8A.ᜎ().ᜀ(num3);
					sprᡯ sprᡯ = spr_u1F8A.ᜌ().ᜀ(num3);
					spr\u1F8A spr_u1F8A2;
					sprᡯ sprᡯ3 = spr_u1F8A2.ᜎ().ᜀ(num3);
					sprᡯ sprᡯ4 = spr_u1F8A2.ᜌ().ᜀ(num3);
					num = 10;
					continue;
				}
				case 10:
				{
					sprᡯ sprᡯ2;
					if (sprᡯ2 != null)
					{
						num = 3;
						continue;
					}
					goto IL_017F;
				}
				case 11:
				{
					sprᡯ sprᡯ4;
					if (sprᡯ4 != null)
					{
						num = 7;
						continue;
					}
					goto IL_017F;
				}
				case 12:
					goto IL_01B3;
				case 13:
					return;
				case 14:
				{
					sprᡯ sprᡯ3;
					if (sprᡯ3 != null)
					{
						num = 5;
						continue;
					}
					goto IL_017F;
				}
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0192:
					num = 11;
					continue;
				default:
				{
					if (false)
					{
					}
					if (this.ᜀ.ᜎ().Count <= 1)
					{
						num = 13;
						continue;
					}
					spr\u1F8A spr_u1F8A = (spr\u1F8A)this.ᜀ.ᜎ()[0];
					spr\u1F8A spr_u1F8A2 = (spr\u1F8A)this.ᜀ.ᜎ()[this.ᜀ.ᜎ().Count - 1];
					float num2 = A_0.ᜀ(1, this.ᜀ.ᜆ().ᜃ());
					num3 = 0;
					num = 12;
					continue;
				}
				}
				IL_017F:
				num3++;
				num = 0;
				continue;
				IL_01B3:
				num = 9;
			}
			return;
		}
		}
	}

	// Token: 0x06004364 RID: 17252 RVA: 0x003617E0 File Offset: 0x003607E0
	private void ᜀ(spr\u1F8A A_0, PointF[] A_1, sprᝨ A_2)
	{
		int num = 6;
		for (;;)
		{
			bool flag;
			switch (num)
			{
			case 0:
				sprί.ᜀ(A_1, A_2, A_0);
				num = 2;
				continue;
			case 1:
				num = 4;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0086;
				}
				break;
			case 3:
				flag = true;
				goto IL_0096;
			case 4:
				flag = A_0.\u1713();
				goto IL_0096;
			case 5:
				if (this.ᜀ.ᜌ())
				{
					num = 0;
					continue;
				}
				goto IL_00D4;
			}
			IL_0036:
			if (!this.ᜀ.ᜈ())
			{
				num = 1;
				continue;
			}
			num = 3;
			continue;
			goto IL_0036;
			IL_0096:
			bool flag2 = flag;
			sprί.ᜁ(A_1, A_2, A_0, false, flag2);
			num = 5;
		}
		IL_0086:
		if (false)
		{
		}
		if (true)
		{
		}
		IL_00D4:
		spr\u2413[] array = spr\u2413.ᜀ(A_0, this.ᜀ, A_2, A_1);
		base.ᜀ(array);
	}

	// Token: 0x06004365 RID: 17253 RVA: 0x003618D8 File Offset: 0x003608D8
	internal static void ᜁ(PointF[] A_0, sprᝨ A_1, spr\u1F8A A_2, bool A_3, bool A_4)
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
		spr\u24A6 spr_u24A = sprί.ᜀ(A_0, A_1, A_2, A_3, A_4);
		A_1.ᜄ().ᜁ(spr_u24A);
	}

	// Token: 0x06004366 RID: 17254 RVA: 0x0036192C File Offset: 0x0036092C
	private static spr\u24A6 ᜀ(PointF[] A_0, sprᝨ A_1, spr\u1F8A A_2, bool A_3, bool A_4)
	{
		if (A_3)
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
				return sprί.ᜀ(A_0, A_1, A_2, A_4);
			}
		}
		return sprί.ᜁ(A_0, A_1, A_2, A_4);
	}

	// Token: 0x06004367 RID: 17255 RVA: 0x00361984 File Offset: 0x00360984
	private static spr\u24A6 ᜁ(PointF[] A_0, sprᝨ A_1, spr\u1F8A A_2, bool A_3)
	{
		spr\u24A6 spr_u24A;
		for (;;)
		{
			spr_u24A = new spr\u24A6();
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					if (!A_3)
					{
						num = 0;
						continue;
					}
					goto IL_0060;
				case 2:
					if (A_2.\u1713())
					{
						num = 5;
						continue;
					}
					sprί.ᜁ(A_2, A_0, spr_u24A, A_1);
					num = 4;
					continue;
				case 3:
					return spr_u24A;
				case 4:
					return spr_u24A;
				case 5:
					goto IL_0060;
				}
				break;
				IL_0060:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					sprί.ᜀ(A_2, A_0, spr_u24A, A_1);
					num = 3;
					break;
				}
			}
		}
		return spr_u24A;
	}

	// Token: 0x06004368 RID: 17256 RVA: 0x00361A44 File Offset: 0x00360A44
	private static void ᜁ(spr\u1F8A A_0, PointF[] A_1, spr\u24A6 A_2, sprᝨ A_3)
	{
		for (;;)
		{
			PointF pointF = A_1[0];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0039;
				case 1:
					goto IL_0039;
				case 2:
				{
					if (num >= A_1.Length)
					{
						num2 = 3;
						continue;
					}
					spr\u1B70 spr_u1B = spr\u1B70.ᜀ(pointF, A_1[num]);
					A_2.ᜁ(spr_u1B);
					spr\u1806.ᜀ(spr_u1B, A_0.ᜅ().ᜀ(num).ᜃ(), A_3.ᜃ().\u1715(), A_0.ᜊ());
					pointF = A_1[num];
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				case 3:
					return;
				}
				break;
				IL_0039:
				num2 = 2;
			}
		}
	}

	// Token: 0x06004369 RID: 17257 RVA: 0x00361B30 File Offset: 0x00360B30
	private static void ᜀ(spr\u1F8A A_0, PointF[] A_1, spr\u24A6 A_2, sprᝨ A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				PointF[] array = sprί.ᜂ(A_1);
				int num = 0;
				int num2 = 0;
				if (true)
				{
				}
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						IL_015E:
						goto IL_0048;
					case 1:
						return;
					case 2:
						goto IL_0048;
					case 3:
					{
						if (num2 >= array.Length - 3)
						{
							num3 = 1;
							continue;
						}
						spr\u1B70 spr_u1B = new spr\u1B70();
						A_2.ᜁ(spr_u1B);
						num++;
						PointF[] array2 = new PointF[]
						{
							array[num2],
							array[num2 + 1],
							array[num2 + 2],
							array[num2 + 3]
						};
						spr_u1B.ᜁ(spr\u1926.ᜀ(array2));
						spr\u1806.ᜀ(spr_u1B, A_0.ᜅ().ᜀ(num).ᜃ(), A_3.ᜃ().\u1715(), A_0.ᜊ());
						num2 += 3;
						num3 = 0;
						continue;
					}
					}
					break;
					IL_0048:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015E;
					default:
						if (false)
						{
						}
						num3 = 3;
						break;
					}
				}
			}
			return;
		}
	}

	// Token: 0x0600436A RID: 17258 RVA: 0x00361CA0 File Offset: 0x00360CA0
	private static spr\u24A6 ᜀ(PointF[] A_0, sprᝨ A_1, spr\u1F8A A_2, bool A_3)
	{
		spr\u24A6 spr_u24A;
		spr\u1B70 spr_u1B;
		for (;;)
		{
			spr_u24A = new spr\u24A6();
			spr_u1B = new spr\u1B70();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (!A_3)
					{
						goto IL_0037;
					}
					goto IL_0049;
				case 1:
					if (!A_2.\u1713())
					{
						num = 4;
						continue;
					}
					goto IL_0049;
				case 2:
					goto IL_0066;
				case 3:
					goto IL_0051;
				case 4:
					num = 2;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0037;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				break;
				IL_0037:
				if (true)
				{
				}
				num = 5;
				continue;
				IL_0049:
				num = 3;
			}
		}
		IL_0051:
		spr\u1926 spr_u = spr\u1926.ᜀ(sprί.ᜂ(A_0));
		goto IL_00B5;
		IL_0066:
		spr_u = spr\u1926.ᜀ(A_0, false);
		IL_00B5:
		spr\u1926 spr_u2 = spr_u;
		spr_u1B.ᜁ(spr_u2);
		spr\u1806.ᜀ(spr_u1B, A_2.ᜈ().ᜃ(), A_1.ᜃ().\u1714(), A_2.ᜊ());
		spr_u24A.ᜁ(spr_u1B);
		return spr_u24A;
	}

	// Token: 0x0600436B RID: 17259 RVA: 0x00361D98 File Offset: 0x00360D98
	internal static void ᜀ(PointF[] A_0, sprᝨ A_1, spr\u1F8A A_2)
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
					return;
				case 1:
					if (true)
					{
					}
					if (num >= A_0.Length)
					{
						num2 = 0;
						continue;
					}
					spr\u1D33.ᜂ(A_0[num], A_2.ᜅ().ᜀ(num).ᜇ(), A_2.ᜊ(), A_1);
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 2:
					goto IL_0024;
				case 3:
					goto IL_0024;
				}
				break;
				IL_0024:
				num2 = 1;
			}
		}
	}

	// Token: 0x0600436C RID: 17260 RVA: 0x00361E4C File Offset: 0x00360E4C
	private static PointF[] ᜂ(PointF[] A_0)
	{
		int num = 0;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0076;
			case 1:
				if (A_0.Length < 2)
				{
					num2 = 0;
					continue;
				}
				goto IL_00B2;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_003C;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("ᕽ\uee7f\ued81\uf083\uf585", num));
		IL_0076:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
		{
			IL_00B2:
			PointF[] array = sprί.ᜁ(A_0);
			PointF[] array2 = sprί.ᜀ(A_0, array);
			return sprί.ᜀ(A_0, array, array2);
		}
		default:
			if (false)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("⩽\uf77f\ued81ꒃ\uf685\ue787\ue389\ue28b揄\ue38f늑\ue693\uf395\ue997\uef99\uf59b\uec9d얟욡", num), PdfNamedAction.b("ᕽ\uee7f\ued81\uf083\uf585", num));
		}
	}

	// Token: 0x0600436D RID: 17261 RVA: 0x00361F24 File Offset: 0x00360F24
	private static PointF[] ᜁ(PointF[] A_0)
	{
		switch (0)
		{
		default:
		{
			PointF[] array;
			for (;;)
			{
				int num = A_0.Length - 1;
				array = new PointF[num];
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						int num3;
						if (num3 >= num)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						float[] array2;
						float[] array3;
						array[num3] = new PointF(array2[num3], array3[num3]);
						num3++;
						num2 = 2;
						continue;
					}
					case 1:
					{
						if (num == 1)
						{
							num2 = 5;
							continue;
						}
						PointF[] array4 = sprί.ᜀ(A_0);
						float[] array5 = new float[array4.Length];
						float[] array6 = new float[array4.Length];
						int num4 = 0;
						num2 = 7;
						continue;
					}
					case 2:
						goto IL_00FF;
					case 3:
						return array;
					case 4:
						return array;
					case 5:
						array[0] = new PointF((2f * A_0[0].X + A_0[1].X) / 3f, (2f * A_0[0].Y + A_0[1].Y) / 3f);
						num2 = 4;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return array;
						default:
						{
							if (false)
							{
							}
							float[] array5;
							float[] array2 = sprί.ᜀ(array5);
							float[] array6;
							float[] array3 = sprί.ᜀ(array6);
							int num3 = 0;
							num2 = 9;
							continue;
						}
						}
						break;
					case 7:
						goto IL_008A;
					case 8:
						goto IL_008A;
					case 9:
						goto IL_00FF;
					case 10:
					{
						PointF[] array4;
						int num4;
						if (num4 >= array4.Length)
						{
							num2 = 6;
							continue;
						}
						float[] array5;
						array5[num4] = array4[num4].X;
						float[] array6;
						array6[num4] = array4[num4].Y;
						num4++;
						num2 = 8;
						continue;
					}
					}
					break;
					IL_008A:
					num2 = 10;
					continue;
					IL_00FF:
					num2 = 0;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x0600436E RID: 17262 RVA: 0x00362134 File Offset: 0x00361134
	private static PointF[] ᜀ(PointF[] A_0, PointF[] A_1)
	{
		PointF[] array;
		for (;;)
		{
			IL_0044:
			int num = A_1.Length;
			array = new PointF[num];
			int num2 = 4;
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
					switch (num2)
					{
					case 0:
						goto IL_00A6;
					case 1:
						if (true)
						{
						}
						array[0] = new PointF(2f * A_1[0].X - A_0[0].X, 2f * A_1[0].Y - A_0[0].Y);
						num2 = 7;
						continue;
					case 2:
					{
						int num3;
						array[num3] = ((num3 < num - 1) ? new PointF(2f * A_0[num3 + 1].X - A_1[num3 + 1].X, 2f * A_0[num3 + 1].Y - A_1[num3 + 1].Y) : new PointF((A_0[num].X + A_1[num - 1].X) / 2f, (A_0[num].Y + A_1[num - 1].Y) / 2f));
						num3++;
						goto IL_01C9;
					}
					case 3:
					{
						int num3;
						if (num3 >= num)
						{
							num2 = 6;
							continue;
						}
						num2 = 2;
						continue;
					}
					case 4:
					{
						if (num == 1)
						{
							num2 = 1;
							continue;
						}
						int num3 = 0;
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_00A6;
					case 6:
						return array;
					case 7:
						return array;
					}
					goto IL_0044;
					IL_00A6:
					num2 = 3;
					continue;
				}
				IL_01C9:
				num2 = 0;
			}
		}
		return array;
	}

	// Token: 0x0600436F RID: 17263 RVA: 0x0036231C File Offset: 0x0036131C
	private static PointF[] ᜀ(PointF[] A_0, PointF[] A_1, PointF[] A_2)
	{
		PointF[] array;
		for (;;)
		{
			IL_0040:
			array = new PointF[A_0.Length * 3 - 2];
			int num = 0;
			int num2 = 5;
			for (;;)
			{
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00D2;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_005C;
					case 1:
						goto IL_00D2;
					case 2:
						goto IL_0103;
					case 3:
						array[num3 + 1] = A_1[num];
						array[num3 + 2] = A_2[num];
						num2 = 0;
						continue;
					case 4:
						goto IL_00E7;
					case 5:
						goto IL_00E7;
					case 6:
						if (num >= A_0.Length)
						{
							num2 = 2;
							continue;
						}
						num3 = num * 3;
						array[num3] = A_0[num];
						num2 = 1;
						continue;
					}
					goto IL_0040;
					IL_00E7:
					num2 = 6;
					continue;
				}
				IL_005C:
				num++;
				num2 = 4;
				continue;
				IL_00D2:
				if (num3 + 1 >= array.Length)
				{
					goto IL_005C;
				}
				num2 = 3;
			}
		}
		IL_0103:
		if (true)
		{
		}
		return array;
	}

	// Token: 0x06004370 RID: 17264 RVA: 0x00362444 File Offset: 0x00361444
	private static PointF[] ᜀ(PointF[] A_0)
	{
		int num;
		PointF[] array;
		for (;;)
		{
			if (true)
			{
			}
			num = A_0.Length - 1;
			array = new PointF[num];
			int num2 = 1;
			int num3 = 3;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 >= num - 1)
					{
						num3 = 1;
						continue;
					}
					array[num2] = new PointF(4f * A_0[num2].X + 2f * A_0[num2 + 1].X, 4f * A_0[num2].Y + 2f * A_0[num2 + 1].Y);
					num2++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00ED;
					default:
						if (false)
						{
						}
						num3 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_004F;
				case 2:
					goto IL_0039;
				case 3:
					goto IL_0039;
				}
				break;
				IL_0039:
				num3 = 0;
			}
		}
		IL_004F:
		IL_00ED:
		array[0] = new PointF(A_0[0].X + 2f * A_0[1].X, A_0[0].Y + 2f * A_0[1].Y);
		array[num - 1] = new PointF((8f * A_0[num - 1].X + A_0[num].X) / 2f, (8f * A_0[num - 1].Y + A_0[num].Y) / 2f);
		return array;
	}

	// Token: 0x06004371 RID: 17265 RVA: 0x003625F0 File Offset: 0x003615F0
	private static float[] ᜀ(float[] A_0)
	{
		switch (0)
		{
		default:
		{
			float[] array;
			for (;;)
			{
				int num = A_0.Length;
				array = new float[num];
				float[] array2 = new float[num];
				float num2 = 2f;
				array[0] = A_0[0] / num2;
				int num3 = 1;
				int num4 = 0;
				for (;;)
				{
					float num6;
					switch (num4)
					{
					case 0:
						goto IL_0083;
					case 1:
						if (num3 >= num - 1)
						{
							num4 = 3;
							continue;
						}
						num4 = 9;
						continue;
					case 2:
						if (num3 >= num)
						{
							num4 = 7;
							continue;
						}
						if (true)
						{
						}
						array2[num3] = 1f / num2;
						num4 = 1;
						continue;
					case 3:
						num4 = 10;
						continue;
					case 4:
						goto IL_00DB;
					case 5:
						goto IL_0083;
					case 6:
					{
						int num5;
						if (num5 >= num)
						{
							num4 = 11;
							continue;
						}
						array[num - num5 - 1] -= array2[num - num5] * array[num - num5];
						num5++;
						num4 = 4;
						continue;
					}
					case 7:
					{
						int num5 = 1;
						num4 = 8;
						continue;
					}
					case 8:
						goto IL_00DB;
					case 9:
						num6 = 4f;
						goto IL_0170;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return array;
						default:
							if (false)
							{
							}
							num6 = 3.5f;
							goto IL_0170;
						}
						break;
					case 11:
						return array;
					}
					break;
					IL_0083:
					num4 = 2;
					continue;
					IL_00DB:
					num4 = 6;
					continue;
					IL_0170:
					num2 = num6 - array2[num3];
					array[num3] = (A_0[num3] - array[num3 - 1]) / num2;
					num3++;
					num4 = 5;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x040030B9 RID: 12473
	private new readonly sprΆ ᜀ;
}
