using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

// Token: 0x020006A1 RID: 1697
internal abstract class sprᦥ : spr\u2343
{
	// Token: 0x06003192 RID: 12690 RVA: 0x0028DB80 File Offset: 0x0028CB80
	protected sprᦥ(sprᢚ A_0, int A_1)
	{
		this.ᜑ = A_0;
		this.ᜐ = A_1;
	}

	// Token: 0x06003193 RID: 12691
	public abstract bool ᜁ();

	// Token: 0x06003194 RID: 12692 RVA: 0x0028DBA4 File Offset: 0x0028CBA4
	public static sprᦥ ᜀ(spr\u25CD A_0)
	{
		int num = 6;
		int num2 = (int)A_0.ᜆ();
		if (num2 == 0)
		{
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
				int num3 = (int)A_0.ᜆ();
				spr\u1978[] array = sprᦥ.ᜀ(A_0, num3);
				return sprᦥ.ᜀ(A_0, array);
			}
			}
		}
		if (true)
		{
		}
		throw new InvalidOperationException(PdfNamedAction.b("톃\ue885\ued87\uf289ﲋ\ueb8d\uf38f\ue691\uf193\uf295뢗蓮\uf19bﾝ킟芡킣장쪧용즫躭욯ힱ욳억톷햹튻邽", num));
	}

	// Token: 0x06003195 RID: 12693 RVA: 0x0028DC20 File Offset: 0x0028CC20
	private static spr\u1978[] ᜀ(spr\u25CD A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u1978[] array;
			for (;;)
			{
				IL_0027:
				long num = A_0.ᜂ().Position - 4L;
				array = new spr\u1978[A_1];
				int num2 = 0;
				for (;;)
				{
					IL_003F:
					if (true)
					{
					}
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							return array;
						case 1:
						{
							if (num2 >= A_1)
							{
								num3 = 0;
								continue;
							}
							int num4 = (int)A_0.ᜆ();
							int num5 = (int)A_0.ᜆ();
							int num6 = A_0.ᜁ();
							long position = A_0.ᜂ().Position;
							long num7 = num + (long)num6;
							A_0.ᜂ().Position = num7;
							int num8 = (int)A_0.ᜆ();
							A_0.ᜂ().Position = position;
							array[num2] = new spr\u1978(num4, num5, num8, num7);
							num2++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_003F;
							default:
								if (false)
								{
								}
								num3 = 2;
								continue;
							}
							break;
						}
						case 2:
							goto IL_0052;
						case 3:
							goto IL_0052;
						}
						goto IL_0027;
						IL_0052:
						num3 = 1;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06003196 RID: 12694 RVA: 0x0028DD34 File Offset: 0x0028CD34
	private static sprᦥ ᜀ(spr\u25CD A_0, spr\u1978[] A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			spr\u1978 spr_u;
			for (;;)
			{
				spr_u = sprᦥ.ᜀ(A_1, 3, 10, 12);
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u != null)
						{
							num2 = 5;
							continue;
						}
						spr_u = sprᦥ.ᜀ(A_1, 3, 0, 4);
						num2 = 3;
						continue;
					case 1:
						goto IL_00F4;
					case 2:
						goto IL_016F;
					case 3:
						if (spr_u != null)
						{
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F4;
						default:
							if (false)
							{
							}
							spr_u = sprᦥ.ᜀ(A_1, 3, 1, 4);
							num2 = 4;
							continue;
						}
						break;
					case 4:
						if (spr_u != null)
						{
							num2 = 7;
							continue;
						}
						spr_u = sprᦥ.ᜀ(A_1, 0, 4);
						if (true)
						{
						}
						num2 = 6;
						continue;
					case 5:
						goto IL_0061;
					case 6:
						if (spr_u != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0197;
					case 7:
						goto IL_00CD;
					}
					break;
				}
			}
			IL_0061:
			sprḛ sprḛ = sprḛ.ᜀ(A_0, spr_u);
			return new spr\u22B5(sprḛ.ᜃ(), sprḛ.ᜀ());
			IL_00CD:
			sprᭈ sprᭈ = sprᭈ.ᜀ(A_0, spr_u);
			return new spr\u2368(sprᭈ.ᜃ(), sprᭈ.ᜀ(), spr_u.ᜂ(), spr_u.ᜀ());
			IL_00F4:
			sprᭈ sprᭈ2 = sprᭈ.ᜀ(A_0, spr_u);
			return new spr\u2368(sprᭈ2.ᜃ(), sprᭈ2.ᜀ(), spr_u.ᜂ(), spr_u.ᜀ());
			IL_016F:
			sprᭈ sprᭈ3 = sprᭈ.ᜀ(A_0, spr_u);
			return new spr\u2368(sprᭈ3.ᜃ(), sprᭈ3.ᜀ(), spr_u.ᜂ(), spr_u.ᜀ());
			IL_0197:
			throw new InvalidOperationException(PdfNamedAction.b("솁\ue583\ue885\ue687\ue589\uf88b꺍\uf68fﮑ望\uf295뢗ﮙ벛\uec9d얟펡톣쾥\udaa7쾩좫躭펯\udfb1햳욵颷\udfb9튻\uddbd꾿ꛁ귃\ua8c5꿇\ueac9뻋ꯍ돏뷑ꛓ닕\uf6d7", num));
		}
		}
	}

	// Token: 0x06003197 RID: 12695 RVA: 0x0028DEEC File Offset: 0x0028CEEC
	private static spr\u1978 ᜀ(spr\u1978[] A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			spr\u1978 spr_u2;
			for (;;)
			{
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u1978 spr_u;
						if (spr_u.ᜀ() != A_2)
						{
							goto IL_0055;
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
							num2 = 2;
							continue;
						}
						break;
					}
					case 1:
						return spr_u2;
					case 2:
						num2 = 9;
						continue;
					case 3:
						goto IL_00D9;
					case 4:
					{
						spr\u1978 spr_u;
						spr_u2 = spr_u;
						num2 = 1;
						continue;
					}
					case 5:
					{
						if (num >= A_0.Length)
						{
							num2 = 7;
							continue;
						}
						spr\u1978 spr_u = A_0[num];
						num2 = 8;
						continue;
					}
					case 6:
						goto IL_00D9;
					case 7:
						goto IL_00F7;
					case 8:
					{
						spr\u1978 spr_u;
						if (spr_u.ᜂ() == A_1)
						{
							num2 = 10;
							continue;
						}
						goto IL_0055;
					}
					case 9:
					{
						spr\u1978 spr_u;
						if (spr_u.ᜁ() == A_3)
						{
							goto IL_0123;
						}
						goto IL_0055;
					}
					case 10:
						num2 = 0;
						continue;
					}
					break;
					IL_0055:
					num++;
					num2 = 6;
					continue;
					IL_00D9:
					num2 = 5;
					continue;
					IL_0123:
					num2 = 4;
				}
			}
			return spr_u2;
			IL_00F7:
			if (true)
			{
			}
			return null;
		}
		}
	}

	// Token: 0x06003198 RID: 12696 RVA: 0x0028E030 File Offset: 0x0028D030
	private static spr\u1978 ᜀ(spr\u1978[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u1978 spr_u;
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					spr\u1978 spr_u2;
					switch (num2)
					{
					case 0:
						goto IL_004A;
					case 1:
						goto IL_004A;
					case 2:
						spr_u = spr_u2;
						num2 = 8;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D4;
						default:
							goto IL_00B8;
						}
						break;
					case 4:
						goto IL_00D4;
					case 5:
						num2 = 4;
						continue;
					case 6:
						if (num >= A_0.Length)
						{
							num2 = 3;
							continue;
						}
						spr_u2 = A_0[num];
						num2 = 7;
						continue;
					case 7:
						if (spr_u2.ᜂ() == A_1)
						{
							num2 = 5;
							continue;
						}
						goto IL_00EE;
					case 8:
						return spr_u;
					}
					break;
					IL_004A:
					num2 = 6;
					continue;
					IL_00D4:
					if (spr_u2.ᜁ() == A_2)
					{
						num2 = 2;
						continue;
					}
					IL_00EE:
					num++;
					num2 = 1;
				}
			}
			return spr_u;
			IL_00B8:
			if (true)
			{
			}
			if (false)
			{
			}
			return null;
		}
		}
	}

	// Token: 0x06003199 RID: 12697 RVA: 0x0028E144 File Offset: 0x0028D144
	public spr\u2567 ᜀ(spr\u2186 A_0, bool A_1, Dictionary<char, int> A_2)
	{
		switch (0)
		{
		default:
		{
			spr\u2567 spr_u;
			for (;;)
			{
				spr_u = new spr\u2567(A_1);
				int num = 10;
				for (;;)
				{
					spr\u2211 spr_u2;
					switch (num)
					{
					case 0:
						spr_u.ᜁ(spr_u2);
						num = 5;
						continue;
					case 1:
						try
						{
							num = 6;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_019A;
								case 2:
								{
									Dictionary<char, int>.KeyCollection.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									char c = enumerator.Current;
									int num2 = A_2[c];
									spr\u205A spr_u205A = A_0.ᜀ(num2);
									spr\u2211 spr_u3 = new spr\u2211((int)c, num2, (int)spr_u205A.ᜀ, (int)spr_u205A.ᜁ);
									spr_u.ᜀ(spr_u3);
									num = 3;
									continue;
								}
								case 3:
								{
									spr\u2211 spr_u3;
									if (spr_u3.ᜃ() == 0)
									{
										num = 4;
										continue;
									}
									break;
								}
								case 4:
								{
									spr\u2211 spr_u3;
									spr_u.ᜁ(spr_u3);
									num = 1;
									continue;
								}
								case 5:
									num = 0;
									continue;
								}
								IL_00F7:
								num = 2;
								continue;
								goto IL_00F7;
							}
							IL_019A:
							return spr_u;
						}
						finally
						{
							Dictionary<char, int>.KeyCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_01AD;
					case 2:
					{
						if (A_2.Count == 0)
						{
							num = 8;
							continue;
						}
						Dictionary<char, int>.KeyCollection.Enumerator enumerator = A_2.Keys.GetEnumerator();
						num = 1;
						continue;
					}
					case 3:
						num = 6;
						continue;
					case 4:
						goto IL_01AD;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008D;
						default:
							if (false)
							{
							}
							goto IL_028F;
						}
						break;
					case 6:
						return spr_u;
					case 7:
						goto IL_0084;
					case 8:
						goto IL_00B7;
					case 9:
						if (spr_u2.ᜃ() == 0)
						{
							num = 0;
							continue;
						}
						goto IL_028F;
					case 10:
						if (A_2 != null)
						{
							num = 4;
							continue;
						}
						goto IL_00B7;
					case 11:
						goto IL_0084;
					case 12:
						goto IL_008D;
					}
					break;
					IL_0084:
					num = 12;
					continue;
					IL_008D:
					if (true)
					{
					}
					int num3;
					if (num3 >= this.ᜑ.ᜁ())
					{
						num = 3;
						continue;
					}
					int num4 = this.ᜑ.ᜅ(num3);
					int num5 = (int)this.ᜑ.ᜁ(num3);
					spr\u205A spr_u205A2 = A_0.ᜀ(num5);
					spr_u2 = new spr\u2211(num4, num5, (int)spr_u205A2.ᜀ, (int)spr_u205A2.ᜁ);
					spr_u.ᜀ(spr_u2);
					num = 9;
					continue;
					IL_00B7:
					num3 = 0;
					num = 11;
					continue;
					IL_01AD:
					num = 2;
					continue;
					IL_028F:
					num3++;
					num = 7;
				}
			}
			return spr_u;
		}
		}
	}

	// Token: 0x0600319A RID: 12698 RVA: 0x0028E408 File Offset: 0x0028D408
	public void ᜀ(sprᢚ A_0)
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
		this.ᜑ = A_0;
	}

	// Token: 0x0600319B RID: 12699 RVA: 0x0028E44C File Offset: 0x0028D44C
	internal override void ᜀ(spr\u24E2 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u24AF[] array = this.ᜀ();
				ArrayList arrayList = new ArrayList();
				int num = 0;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0079;
					case 1:
						return;
					case 2:
						goto IL_00BA;
					case 3:
						goto IL_00BA;
					case 4:
					{
						A_0.ᜃ(0);
						A_0.ᜃ(array.Length);
						int num3 = 4 + 8 * array.Length;
						int num4 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					case 5:
					{
						int num5;
						if (num5 >= array.Length)
						{
							num2 = 1;
							continue;
						}
						A_0.ᜀ((byte[])arrayList[num5]);
						num5++;
						num2 = 3;
						continue;
					}
					case 6:
					{
						int num4;
						if (num4 >= array.Length)
						{
							num2 = 10;
							continue;
						}
						A_0.ᜃ(array[num4].ᜂ());
						A_0.ᜃ(array[num4].ᜁ());
						int num3;
						A_0.ᜀ((uint)num3);
						num3 += ((byte[])arrayList[num4]).Length;
						num4++;
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_0079;
					case 8:
						goto IL_0097;
					case 9:
						goto IL_0097;
					case 10:
					{
						int num5 = 0;
						num2 = 2;
						continue;
					}
					case 11:
						if (num >= array.Length)
						{
							num2 = 4;
							continue;
						}
						arrayList.Add(array[num].ᜄ());
						num++;
						if (true)
						{
						}
						num2 = 9;
						continue;
					}
					break;
					IL_0079:
					num2 = 6;
					continue;
					IL_0097:
					num2 = 11;
					continue;
					IL_00BA:
					num2 = 5;
				}
			}
			return;
		}
	}

	// Token: 0x0600319C RID: 12700
	protected abstract spr\u24AF[] ᜀ();

	// Token: 0x0400275C RID: 10076
	public new const int ᜀ = 4;

	// Token: 0x0400275D RID: 10077
	public const int ᜁ = 12;

	// Token: 0x0400275E RID: 10078
	internal const int ᜂ = 0;

	// Token: 0x0400275F RID: 10079
	internal new const int ᜃ = 1;

	// Token: 0x04002760 RID: 10080
	internal new const int ᜄ = 2;

	// Token: 0x04002761 RID: 10081
	internal const int ᜅ = 3;

	// Token: 0x04002762 RID: 10082
	internal const int ᜆ = 0;

	// Token: 0x04002763 RID: 10083
	internal const int ᜇ = 1;

	// Token: 0x04002764 RID: 10084
	internal const int ᜈ = 10;

	// Token: 0x04002765 RID: 10085
	internal const int ᜉ = 0;

	// Token: 0x04002766 RID: 10086
	internal const int ᜊ = 1;

	// Token: 0x04002767 RID: 10087
	internal const int ᜋ = 2;

	// Token: 0x04002768 RID: 10088
	internal const int ᜌ = 3;

	// Token: 0x04002769 RID: 10089
	internal const int ᜍ = 25;

	// Token: 0x0400276A RID: 10090
	internal const int ᜎ = 1033;

	// Token: 0x0400276B RID: 10091
	internal const int ᜏ = 0;

	// Token: 0x0400276C RID: 10092
	protected readonly int ᜐ;

	// Token: 0x0400276D RID: 10093
	protected sprᢚ ᜑ;
}
