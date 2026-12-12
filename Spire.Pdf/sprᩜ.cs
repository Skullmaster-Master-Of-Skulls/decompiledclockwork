using System;
using System.Collections;
using System.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x02000693 RID: 1683
internal class spr\u1A5C : spr\u2289
{
	// Token: 0x060030D8 RID: 12504 RVA: 0x00285B28 File Offset: 0x00284B28
	public spr\u1A5C(spr\u1D9D A_0)
		: base(A_0)
	{
		this.ᜀ = (sprᬞ)A_0;
	}

	// Token: 0x060030D9 RID: 12505 RVA: 0x00285B54 File Offset: 0x00284B54
	private float ᜁ()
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
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 1:
					this.ᜀ();
					goto IL_0067;
				}
				if (float.IsNaN(this.ᜁ))
				{
					num = 1;
					continue;
				}
				goto IL_0071;
			}
			IL_0067:
			num = 0;
		}
		IL_006F:
		IL_0071:
		return this.ᜁ;
	}

	// Token: 0x060030DA RID: 12506 RVA: 0x00285BD8 File Offset: 0x00284BD8
	internal override void ᜀ(sprṆ A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			base.ᜅ().ᜀ(A_0, A_1);
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						spr\u23EC[] array;
						if (num2 >= array.Length)
						{
							num = 2;
							continue;
						}
						spr\u23EC spr_u23EC = array[num2];
						RectangleF rectangleF = new RectangleF(spr_u23EC.ᜀ().X - spr_u23EC.ᜁ() / 2f, spr_u23EC.ᜀ().Y - spr_u23EC.ᜁ() / 2f, spr_u23EC.ᜁ(), spr_u23EC.ᜁ());
						spr\u1F8A spr_u1F8A;
						spr\u1B70 spr_u1B = spr\u1A5C.ᜀ(spr_u1F8A.ᜊ(), spr_u1F8A.ᜅ().ᜀ(num2), rectangleF, A_1);
						A_1.ᜄ().ᜁ(spr_u1B);
						spr\u2413 spr_u = spr\u2413.ᜀ(num2, spr_u1F8A, this.ᜀ, A_1, spr_u23EC);
						base.ᜀ(spr_u);
						num2++;
						num = 5;
						continue;
					}
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 7;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						spr\u23EC[] array = this.ᜀ(spr_u1F8A, (spr\u2286)A_0);
						int num2 = 0;
						num = 3;
						continue;
					}
					case 3:
						goto IL_016A;
					case 4:
						goto IL_019C;
					case 5:
						goto IL_016A;
					case 7:
						num = 4;
						continue;
					}
					IL_00A3:
					num = 1;
					continue;
					goto IL_00A3;
					IL_016A:
					num = 0;
				}
				IL_019C:;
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
								num = 2;
								continue;
							}
							goto IL_0202;
						case 1:
							goto IL_0200;
						case 2:
							for (;;)
							{
								disposable.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_01F1;
								}
							}
							IL_01F1:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0200:
				IL_0202:;
			}
			return;
		}
		}
	}

	// Token: 0x060030DB RID: 12507 RVA: 0x00285E04 File Offset: 0x00284E04
	protected override void ᜀ(spr\u1D51 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1F8A spr_u1F8A = (spr\u1F8A)this.ᜀ.ᜎ()[0];
				int num = 1;
				for (;;)
				{
					int num2;
					string[] array;
					switch (num)
					{
					case 0:
						goto IL_0074;
					case 1:
						if (spr_u1F8A.ᜅ().ᜀ())
						{
							num = 5;
							continue;
						}
						goto IL_0111;
					case 2:
						return;
					case 3:
					{
						if (num2 >= array.Length)
						{
							num = 2;
							continue;
						}
						spr\u24A6 spr_u24A = spr\u24E4.ᜀ(spr_u1F8A.ᜊ(), spr_u1F8A.ᜅ().ᜀ(num2), A_0.ᜋ(), A_1);
						A_0.ᜀ(spr_u24A, array[num2]);
						num2++;
						num = 0;
						continue;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CC;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0074;
						}
						break;
					case 5:
						goto IL_00CC;
					}
					break;
					IL_0074:
					num = 3;
					continue;
					IL_00CC:
					array = spr\u2289.ᜀ(this.ᜀ, spr_u1F8A);
					num2 = 0;
					num = 4;
				}
			}
			return;
			IL_0111:
			this.ᜁ(A_0, A_1);
			return;
		}
	}

	// Token: 0x060030DC RID: 12508 RVA: 0x00285F2C File Offset: 0x00284F2C
	protected override void ᜁ(spr\u1D51 A_0, sprᝨ A_1)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 4;
						continue;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						spr\u24A6 spr_u24A = spr\u24E4.ᜀ(spr_u1F8A.ᜊ(), spr_u1F8A.ᜈ(), A_0.ᜋ(), A_1);
						A_0.ᜀ(spr_u24A, spr_u1F8A.ᜇ());
						num = 3;
						continue;
					}
					case 4:
						goto IL_00B5;
					}
					IL_0090:
					num = 1;
					continue;
					goto IL_0090;
				}
				IL_00B5:;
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
								num = 2;
								continue;
							}
							goto IL_0117;
						case 1:
							goto IL_0115;
						case 2:
							for (;;)
							{
								disposable.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_0106;
								}
							}
							IL_0106:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
				}
				IL_0115:
				IL_0117:;
			}
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x060030DD RID: 12509 RVA: 0x0028606C File Offset: 0x0028506C
	internal static spr\u1B70 ᜀ(int A_0, spr\u18AD A_1, RectangleF A_2, sprᝨ A_3)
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
		spr\u1B70 spr_u1B = new spr\u1B70();
		spr\u220E spr_u220E = new spr\u220E(A_2);
		spr\u1926 spr_u = new spr\u1926();
		spr_u.ᜀ(spr_u220E);
		spr_u1B.ᜁ(spr_u);
		spr\u1806.ᜀ(spr_u1B, A_1.ᜃ(), A_3.ᜃ().\u1714(), A_0);
		return spr_u1B;
	}

	// Token: 0x060030DE RID: 12510 RVA: 0x002860E4 File Offset: 0x002850E4
	private spr\u23EC[] ᜀ(spr\u1F8A A_0, spr\u2286 A_1)
	{
		switch (0)
		{
		default:
		{
			ArrayList arrayList;
			for (;;)
			{
				arrayList = new ArrayList();
				int num = 0;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						sprᡯ sprᡯ;
						if (sprᡯ != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_0060;
					}
					case 1:
					{
						if (num >= A_0.ᜉ())
						{
							num2 = 2;
							continue;
						}
						sprᡯ sprᡯ = A_0.ᜎ().ᜀ(num);
						sprᡯ sprᡯ2 = A_0.ᜌ().ᜀ(num);
						sprᡯ sprᡯ3 = A_0.ᜁ().ᜀ(num);
						num2 = 0;
						continue;
					}
					case 2:
						goto IL_00F8;
					case 3:
					{
						sprᡯ sprᡯ;
						sprᡯ sprᡯ2;
						sprᡯ sprᡯ3;
						arrayList.Add(new spr\u23EC(A_1.ᜈ(sprᡯ.ᜀ(), sprᡯ2.ᜀ()), this.ᜀ(A_1, sprᡯ3)));
						num2 = 10;
						continue;
					}
					case 4:
					{
						sprᡯ sprᡯ2;
						if (sprᡯ2 != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0060;
					}
					case 5:
						goto IL_006D;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006D;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 7:
					{
						if (true)
						{
						}
						sprᡯ sprᡯ3;
						if (sprᡯ3 != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0060;
					}
					case 8:
						goto IL_00D7;
					case 9:
						num2 = 4;
						continue;
					case 10:
						goto IL_0060;
					}
					break;
					IL_0060:
					num++;
					num2 = 5;
					continue;
					IL_00D7:
					num2 = 1;
					continue;
					IL_006D:
					goto IL_00D7;
				}
			}
			IL_00F8:
			spr\u23EC[] array = new spr\u23EC[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}
		}
	}

	// Token: 0x060030DF RID: 12511 RVA: 0x0028627C File Offset: 0x0028527C
	internal float ᜀ(spr\u2286 A_0, sprᡯ A_1)
	{
		float num;
		for (;;)
		{
			num = Math.Min(A_0.ᜢ(), A_0.ᜤ()) / 8f;
			if (true)
			{
			}
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0061;
					default:
						goto IL_007F;
					}
					break;
				case 1:
					goto IL_00AA;
				case 2:
					if (this.ᜀ.ᜁ() != SizeRepresents.Area)
					{
						num2 = 3;
						continue;
					}
					goto IL_0061;
				case 3:
					num2 = 1;
					continue;
				}
				break;
				IL_0061:
				num2 = 0;
			}
		}
		IL_007F:
		if (false)
		{
		}
		float num3 = (float)Math.Sqrt((double)(A_1.ᜀ() * (num * num) / this.ᜁ()));
		goto IL_00BB;
		IL_00AA:
		num3 = A_1.ᜀ() * num / this.ᜁ();
		IL_00BB:
		float num4 = num3;
		return 2f * num4 * (float)this.ᜀ.ᜃ() / 100f;
	}

	// Token: 0x060030E0 RID: 12512 RVA: 0x00286360 File Offset: 0x00285360
	private void ᜀ()
	{
		switch (0)
		{
		default:
		{
			this.ᜁ = 0f;
			IEnumerator enumerator = this.ᜀ.ᜎ().GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
					{
						spr\u1F8A spr_u1F8A;
						if (num2 >= spr_u1F8A.ᜉ())
						{
							num = 1;
							continue;
						}
						sprᡯ sprᡯ = spr_u1F8A.ᜁ().ᜀ(num2);
						num = 2;
						continue;
					}
					case 2:
					{
						sprᡯ sprᡯ;
						if (sprᡯ != null)
						{
							num = 5;
							continue;
						}
						goto IL_00EB;
					}
					case 3:
					{
						if (!enumerator.MoveNext())
						{
							num = 8;
							continue;
						}
						spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
						num2 = 0;
						num = 10;
						continue;
					}
					case 5:
					{
						sprᡯ sprᡯ;
						this.ᜁ = Math.Max(this.ᜁ, sprᡯ.ᜀ());
						num = 9;
						continue;
					}
					case 6:
						goto IL_012E;
					case 7:
						goto IL_00C8;
					case 8:
						num = 6;
						continue;
					case 9:
						goto IL_00EB;
					case 10:
						goto IL_00C8;
					}
					IL_0090:
					num = 3;
					continue;
					goto IL_0090;
					IL_00C8:
					num = 0;
					continue;
					IL_00EB:
					num2++;
					num = 7;
				}
				IL_012E:;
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
							goto IL_0199;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_019B;
						case 2:
							for (;;)
							{
								disposable.Dispose();
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									goto IL_018A;
								}
							}
							IL_018A:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					}
				}
				IL_0199:
				IL_019B:;
			}
			return;
		}
		}
	}

	// Token: 0x04002741 RID: 10049
	private new readonly sprᬞ ᜀ;

	// Token: 0x04002742 RID: 10050
	private new float ᜁ = float.NaN;
}
