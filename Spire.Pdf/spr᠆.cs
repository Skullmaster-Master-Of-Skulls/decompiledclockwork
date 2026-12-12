using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.ComplexTypes;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.SimpleTypes;

// Token: 0x020009EF RID: 2543
internal class spr\u1806
{
	// Token: 0x06004E36 RID: 20022 RVA: 0x003F2BB4 File Offset: 0x003F1BB4
	private spr\u1806()
	{
	}

	// Token: 0x06004E37 RID: 20023 RVA: 0x003F2BC8 File Offset: 0x003F1BC8
	internal static spr\u23EB ᜀ(string A_0, PointF A_1, sprᣙ A_2, sprᝨ A_3, bool A_4)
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
		sprᝊ sprᝊ = spr\u1806.ᜀ(A_2, A_4, A_3);
		spr\u2262 spr_u = spr\u1806.ᜁ(A_2, A_3);
		spr\u2262 spr_u2 = spr\u1806.ᜀ(A_2, A_3);
		A_1 = new PointF(A_1.X, A_1.Y + sprᝊ.ᜃ());
		return new spr\u23EB(sprᝊ, spr_u, spr_u2, A_1, A_0, 0f);
	}

	// Token: 0x06004E38 RID: 20024 RVA: 0x003F2C48 File Offset: 0x003F1C48
	internal static float ᜁ(sprᣙ A_0, sprᝨ A_1, bool A_2)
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
		sprᝊ sprᝊ = spr\u1806.ᜀ(A_0, A_2, A_1);
		return sprᝊ.ᜐ();
	}

	// Token: 0x06004E39 RID: 20025 RVA: 0x003F2C94 File Offset: 0x003F1C94
	internal static float ᜀ(sprᣙ A_0, sprᝨ A_1, bool A_2)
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
		sprᝊ sprᝊ = spr\u1806.ᜀ(A_0, A_2, A_1);
		return sprᝊ.ᜇ();
	}

	// Token: 0x06004E3A RID: 20026 RVA: 0x003F2CE0 File Offset: 0x003F1CE0
	private static sprᝊ ᜀ(sprᣙ A_0, bool A_1, sprᝨ A_2)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_007D;
			case 2:
				goto IL_0051;
			}
			if (!A_1)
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
					break;
				}
			}
			else
			{
				num = 2;
			}
		}
		IL_0051:
		sprᢒ sprᢒ = A_2.ᜃ().ᜑ().ᜁ();
		goto IL_008F;
		IL_007D:
		sprᢒ = A_2.ᜃ().ᜑ().ᜀ();
		IL_008F:
		sprᢒ sprᢒ2 = sprᢒ;
		A_0.ᜁ().ᜀ(sprᢒ2);
		return A_2.ᜀ().ᜀ(A_0.ᜁ());
	}

	// Token: 0x06004E3B RID: 20027 RVA: 0x003F2D9C File Offset: 0x003F1D9C
	internal static spr\u2262 ᜁ(sprᣙ A_0, sprᝨ A_1)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0063;
			case 1:
				goto IL_0073;
			case 3:
				num = 1;
				continue;
			}
			if (A_0 == null)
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
					num = 3;
					break;
				}
			}
			else
			{
				if (true)
				{
				}
				num = 0;
			}
		}
		IL_0063:
		sprᢒ sprᢒ = A_0.ᜁ();
		goto IL_007A;
		IL_0073:
		sprᢒ = new sprᢒ();
		IL_007A:
		sprᢒ sprᢒ2 = sprᢒ;
		sprᢒ2.ᜀ(A_1.ᜃ().ᜑ().ᜀ());
		return sprᢒ2.\u1719().ᜀ(A_1.ᜃ().ᜁ().ᜅ());
	}

	// Token: 0x06004E3C RID: 20028 RVA: 0x003F2E58 File Offset: 0x003F1E58
	internal static spr\u2262 ᜀ(sprᣙ A_0, sprᝨ A_1)
	{
		int num = 0;
		spr\u2262 spr_u;
		for (;;)
		{
			sprᢒ sprᢒ;
			sprᢒ sprᢒ2;
			switch (num)
			{
			case 1:
				sprᢒ = A_0.ᜁ();
				goto IL_00CB;
			case 2:
				spr_u = sprᢒ2.\u1712().ᜄ().ᜀ(A_1.ᜃ().ᜁ().ᜅ());
				num = 6;
				continue;
			case 3:
				if (true)
				{
				}
				if (sprᢒ2.\u1712().ᜄ() != null)
				{
					num = 2;
					continue;
				}
				return spr_u;
			case 4:
				num = 3;
				continue;
			case 5:
				sprᢒ = new sprᢒ();
				goto IL_00CB;
			case 6:
				return spr_u;
			case 7:
				num = 5;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (sprᢒ2.\u1712() != null)
					{
						num = 4;
						continue;
					}
					return spr_u;
				}
				break;
			}
			IL_0034:
			if (A_0 == null)
			{
				num = 7;
				continue;
			}
			num = 1;
			continue;
			goto IL_0034;
			IL_00CB:
			sprᢒ2 = sprᢒ;
			sprᢒ2.ᜀ(A_1.ᜃ().ᜑ().ᜀ());
			spr_u = spr\u2262.ទ;
			num = 8;
		}
		return spr_u;
	}

	// Token: 0x06004E3D RID: 20029 RVA: 0x003F2F90 File Offset: 0x003F1F90
	internal static spr\u23F1 ᜀ(spr\u2494 A_0, spr\u209E A_1, int A_2)
	{
		spr\u23F1 spr_u23F;
		for (;;)
		{
			spr_u23F = A_1.ᜃ(A_2);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_1.ᜀ(A_0.ᜀ(), A_2);
					A_1.ᜅ().ᜀ(null);
					spr_u23F = A_0.ᜀ().ᜀ(A_1.ᜅ());
					num = 1;
					continue;
				case 1:
					goto IL_0080;
				case 2:
					if (spr_u23F == null)
					{
						num = 5;
						continue;
					}
					return spr_u23F;
				case 3:
					return spr_u23F;
				case 4:
					if (A_0.ᜀ() == null)
					{
						goto IL_0080;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				case 5:
					spr_u23F = new spr\u23F1(spr\u2262.ទ, 0f);
					num = 3;
					continue;
				}
				break;
				IL_0080:
				num = 2;
			}
		}
		return spr_u23F;
	}

	// Token: 0x06004E3E RID: 20030 RVA: 0x003F307C File Offset: 0x003F207C
	internal static sprᤕ ᜀ(spr\u2494 A_0, spr\u209E A_1, int A_2, spr᪑ A_3)
	{
		sprᤕ sprᤕ;
		for (;;)
		{
			sprᤕ = A_1.ᜀ(A_2, A_3);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_1.ᜅ().ᜀ(null);
					sprᤕ = A_0.ᜁ().ᜁ(A_1.ᜅ());
					num = 1;
					continue;
				case 1:
					goto IL_008E;
				case 2:
					if (A_0.ᜁ() == null)
					{
						goto IL_0090;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_008E:
		IL_0090:
		spr\u1806.ᜀ(sprᤕ, A_1.ᜅ().ᜀ());
		return sprᤕ;
	}

	// Token: 0x06004E3F RID: 20031 RVA: 0x003F312C File Offset: 0x003F212C
	private static void ᜀ(sprᤕ A_0, RectangleF A_1)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				IL_0008:
				break;
			case 1:
				if (true)
				{
				}
				num = 5;
				continue;
			case 2:
			{
				spr\u1BE7 spr_u1BE;
				if (spr\u25FD.ᜁ(spr_u1BE.ᜉ(), null))
				{
					num = 7;
					continue;
				}
				goto IL_00B2;
			}
			case 3:
				goto IL_00B2;
			case 4:
			{
				spr\u1BE7 spr_u1BE = (spr\u1BE7)A_0;
				num = 2;
				continue;
			}
			case 5:
				if (A_0.ᜋ() == PsBrushType.Texture)
				{
					num = 4;
					continue;
				}
				return;
			case 6:
				return;
			case 7:
			{
				spr\u1BE7 spr_u1BE;
				spr_u1BE.ᜀ(new spr\u25FD());
				num = 3;
				continue;
			}
			}
			if (A_0 != null)
			{
				num = 1;
				continue;
			}
			break;
			IL_00B2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			default:
			{
				if (false)
				{
				}
				spr\u1BE7 spr_u1BE;
				spr_u1BE.ᜉ().ᜀ(A_1.X, A_1.Y, MatrixOrder.Append);
				num = 6;
				break;
			}
			}
		}
	}

	// Token: 0x06004E40 RID: 20032 RVA: 0x003F3230 File Offset: 0x003F2230
	internal static void ᜀ(spr\u1B70 A_0, spr\u2494 A_1, spr\u209E A_2, int A_3)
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
		A_0.ᜀ(spr\u1806.ᜀ(A_1, A_2, A_3, A_0));
		A_0.ᜀ(spr\u1806.ᜀ(A_1, A_2, A_3));
	}

	// Token: 0x06004E41 RID: 20033 RVA: 0x003F3288 File Offset: 0x003F2288
	internal static float[] ᜀ(spr\u1D9D A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			float[] array;
			for (;;)
			{
				array = new float[A_0.\u1714()];
				IEnumerator enumerator = A_0.ᜎ().GetEnumerator();
				int num = 2;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						if (spr\u2109.ᜀ((double)array[num2]))
						{
							num = 5;
							continue;
						}
						goto IL_023E;
					case 1:
						goto IL_00AA;
					case 2:
						try
						{
							num = 5;
							for (;;)
							{
								int num3;
								switch (num)
								{
								case 0:
									goto IL_0164;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num = 10;
										continue;
									}
									spr\u1F8A spr_u1F8A = (spr\u1F8A)enumerator.Current;
									num3 = 0;
									num = 2;
									continue;
								}
								case 2:
									goto IL_0164;
								case 3:
								{
									sprᡯ sprᡯ;
									array[num3] += sprᡯ.ᜀ();
									goto IL_01D6;
								}
								case 4:
									goto IL_01F3;
								case 7:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01D6;
									default:
									{
										if (false)
										{
										}
										if (num3 >= array.Length)
										{
											num = 6;
											continue;
										}
										spr\u1F8A spr_u1F8A;
										sprᡯ sprᡯ = spr_u1F8A.ᜏ().ᜀ(num3);
										num = 8;
										continue;
									}
									}
									break;
								case 8:
								{
									sprᡯ sprᡯ;
									if (sprᡯ != null)
									{
										num = 3;
										continue;
									}
									goto IL_010E;
								}
								case 9:
									goto IL_010E;
								case 10:
									num = 4;
									continue;
								}
								goto IL_010C;
								IL_010E:
								num3++;
								num = 0;
								continue;
								IL_0141:
								num = 1;
								continue;
								IL_010C:
								goto IL_0141;
								IL_0164:
								num = 7;
								continue;
								IL_01D6:
								num = 9;
							}
							IL_01F3:
							goto IL_0255;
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
										goto IL_023B;
									case 2:
										if (disposable != null)
										{
											num = 0;
											continue;
										}
										goto IL_023D;
									}
									break;
								}
							}
							IL_023B:
							IL_023D:;
						}
						goto IL_023E;
						IL_0255:
						num2 = 0;
						num = 7;
						continue;
					case 3:
						return array;
					case 4:
						goto IL_023E;
					case 5:
						array[num2] = 1f;
						num = 4;
						continue;
					case 6:
						if (num2 >= array.Length)
						{
							num = 3;
							continue;
						}
						num = 0;
						continue;
					case 7:
						goto IL_00AA;
					}
					break;
					IL_00AA:
					num = 6;
					continue;
					IL_023E:
					num2++;
					num = 1;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06004E42 RID: 20034 RVA: 0x003F351C File Offset: 0x003F251C
	internal static int ᜀ(float A_0, sprᣙ A_1, sprᝨ A_2)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			sprᝊ sprᝊ = spr\u1806.ᜀ(A_1, false, A_2);
			if (A_0 < sprᝊ.ᜃ())
			{
				return (int)(sprᝊ.ᜃ() / A_0 + 1f);
			}
			break;
		}
		}
		return 1;
	}

	// Token: 0x06004E43 RID: 20035 RVA: 0x003F357C File Offset: 0x003F257C
	internal static string ᜂ(string A_0)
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
		string text = A_0.Replace('m', 'M');
		text = spr\u1806.ᜀ(text, true);
		return spr\u1806.ᜀ(text, false);
	}

	// Token: 0x06004E44 RID: 20036 RVA: 0x003F35D4 File Offset: 0x003F25D4
	private static string ᜀ(string A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 5;
			Match match;
			int num3;
			for (;;)
			{
				Regex regex;
				int num2;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					num = 4;
					continue;
				case 1:
					goto IL_011D;
				case 2:
					if (spr\u1CC6.ᜋ(match.Value))
					{
						num = 1;
						continue;
					}
					return A_0;
				case 3:
					regex = spr\u1806.ᜅ;
					goto IL_011F;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 1;
						goto IL_00EF;
					}
					break;
				case 6:
					if (!A_1)
					{
						num = 0;
						continue;
					}
					num = 7;
					continue;
				case 7:
					num2 = 5;
					goto IL_00EF;
				case 8:
					num = 3;
					continue;
				case 9:
					regex = spr\u1806.ᜄ;
					goto IL_011F;
				}
				IL_0048:
				if (!A_1)
				{
					num = 8;
					continue;
				}
				num = 9;
				continue;
				goto IL_0048;
				IL_00EF:
				num3 = num2;
				Regex regex2;
				match = regex2.Match(A_0);
				num = 2;
				continue;
				IL_011F:
				regex2 = regex;
				num = 6;
			}
			IL_011D:
			string value = match.Groups[num3].Value;
			return A_0.Replace(match.Value, match.Value.Replace(value, value.ToLower()));
		}
		}
	}

	// Token: 0x06004E45 RID: 20037 RVA: 0x003F3730 File Offset: 0x003F2730
	internal static bool ᜁ(string A_0)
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
			if (spr\u1CC6.ᜋ(A_0))
			{
				string text = spr\u1806.ᜂ.Replace(A_0, "");
				return spr\u1806.ᜃ.IsMatch(text);
			}
			break;
		}
		return false;
	}

	// Token: 0x06004E46 RID: 20038 RVA: 0x003F3794 File Offset: 0x003F2794
	internal static RectangleF ᜀ(RectangleF A_0, spr᪔ A_1, sprᝨ A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			float num2;
			float num3;
			float num5;
			float num4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num2 -= num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E1;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 1:
					if (num2 <= 0f)
					{
						num = 5;
						continue;
					}
					goto IL_0074;
				case 2:
					if (true)
					{
					}
					break;
				case 3:
					goto IL_0074;
				case 4:
					num4 = A_2.ᜂ().Height - num5;
					num = 10;
					continue;
				case 5:
					num2 = A_2.ᜂ().Width - num3;
					num = 3;
					continue;
				case 6:
					if (A_1.ᜂ() == LayoutMode.Edge)
					{
						num = 13;
						continue;
					}
					goto IL_0093;
				case 7:
					goto IL_00E1;
				case 8:
					num3 = (float)((double)A_2.ᜂ().Width * A_1.ᜇ());
					num5 = (float)((double)A_2.ᜂ().Height * A_1.ᜈ());
					num2 = (float)((double)A_2.ᜂ().Width * A_1.ᜆ());
					num4 = (float)((double)A_2.ᜂ().Height * A_1.ᜁ());
					num = 11;
					continue;
				case 9:
					goto IL_0093;
				case 10:
					goto IL_0104;
				case 11:
					if (A_1.ᜅ() == LayoutMode.Edge)
					{
						num = 0;
						continue;
					}
					goto IL_01DE;
				case 12:
					if (num4 <= 0f)
					{
						num = 4;
						continue;
					}
					goto IL_01BF;
				case 13:
					num4 -= num5;
					num = 9;
					continue;
				}
				if (A_1 != null)
				{
					num = 8;
					continue;
				}
				return A_0;
				IL_0074:
				num = 12;
				continue;
				IL_0093:
				num = 1;
				continue;
				IL_01DE:
				num = 6;
				continue;
				IL_00E1:
				goto IL_01DE;
			}
			IL_0104:
			IL_01BF:
			return new RectangleF(num3, num5, num2, num4);
		}
		}
	}

	// Token: 0x06004E47 RID: 20039 RVA: 0x003F39A8 File Offset: 0x003F29A8
	internal static sprỢ ᜀ(string A_0)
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
		return spr\u1806.ᜀ(new string[] { A_0 });
	}

	// Token: 0x06004E48 RID: 20040 RVA: 0x003F39F4 File Offset: 0x003F29F4
	internal static sprỢ ᜀ(string[] A_0)
	{
		switch (0)
		{
		default:
		{
			sprỢ sprỢ;
			for (;;)
			{
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0096:
					string text = A_0[num];
					spr\u2150 spr_u = new spr\u2150();
					sprỢ.ᜂ().ᜀ(spr_u);
					spr\u1CC0 spr_u1CC = new spr\u1CC0();
					spr_u.ᜀ(spr_u1CC);
					spr_u1CC.ᜀ(text);
					num++;
					num2 = 2;
					break;
				}
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					sprỢ = new sprỢ();
					sprỢ.ᜀ(new sprᱣ());
					num = 0;
					num2 = 3;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num >= A_0.Length)
						{
							num2 = 1;
							continue;
						}
						goto IL_0096;
					case 1:
						return sprỢ;
					case 2:
						goto IL_006D;
					case 3:
						goto IL_006D;
					}
					break;
					IL_006D:
					num2 = 0;
				}
			}
			return sprỢ;
		}
		}
	}

	// Token: 0x06004E49 RID: 20041 RVA: 0x003F3AD8 File Offset: 0x003F2AD8
	internal static string ᜀ(sprᡯ A_0)
	{
		int num = 17;
		string text;
		for (;;)
		{
			text = "";
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (text.Length > 22)
					{
						num2 = 3;
						continue;
					}
					goto IL_00C9;
				case 1:
					goto IL_00AA;
				case 2:
					if (A_0 != null)
					{
						num2 = 5;
						continue;
					}
					return text;
				case 3:
					goto IL_0065;
				case 4:
					if (A_0.ᜈ() != DmlChartValueType.None)
					{
						text = A_0.ᜁ();
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0065;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 5:
					num2 = 4;
					continue;
				}
				break;
			}
		}
		IL_0065:
		return string.Format(PdfNamedAction.b("\uf48eꆐ\uee92뮔릖래", num), text.Substring(0, 22));
		IL_00AA:
		return text;
		IL_00C9:
		if (true)
		{
		}
		return text;
	}

	// Token: 0x06004E4A RID: 20042 RVA: 0x003F3BB8 File Offset: 0x003F2BB8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1806()
	{
		int num = 0;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr\u1806.ᜂ = new Regex(PdfNamedAction.b("噽ꉿ겁꺃ꒅꆇ\uf689ꒋ튍첏캑잓뾕", num), RegexOptions.Compiled);
		spr\u1806.ᜃ = new Regex(PdfNamedAction.b("㕽ﱿ\ud981\ue383\uee85삇\ue789ﾋ揄춏\ue991ꖓ몕ꪗ\ue799\ue09b\ue49d\udb9f鎡袣閥햧횩\uf7ab쪭ﶯ\uefb1쾳螵钷躹솻슽릿링\uf5c3\ueac5ﷇ량냋闍뛏铑觓귕\ue9d7\uf6d9\uebdbꏝ", num), RegexOptions.Compiled);
		spr\u1806.ᜄ = new Regex(PdfNamedAction.b("噽\ue87f女떃ꪅ몇\uf789ꒋ햍붏캑낓쪕뎗욙뒛꒝ﲟﲡ莣瘟펧隩醫膭\uecaf鮱閳邵욷잹芻\ue2bd뎿鿁룃\ueec5\ueac7\ue4c9\ue6cb\ueccd紐껑ﳓ諕蓗蛙进\uf7dd짟죡췣컥ꗧ釩\uddeb십싯迱\uddf3", num), RegexOptions.Compiled);
		spr\u1806.ᜅ = new Regex(PdfNamedAction.b("噽쵿女떃ꪅ몇\uf789ꖋꚍ뢏즑릓쪕벗욙랛슝袟颡\uf8a3\uf8a5辧\uf6a9\ud7ab銭趯鶱\ue8b3龵馷鲹슻쎽ﺿ黁럃鯅듇\ue2c9\ueecb\ue0cd𢡊\uf0d1\ufdd3\uaad5\uf0d7蛙胛苝돟쯡췣쳥鯧釩\uddeb십싯迱\uddf3", num), RegexOptions.Compiled);
	}

	// Token: 0x0400386D RID: 14445
	private const int ᜀ = 5;

	// Token: 0x0400386E RID: 14446
	private const int ᜁ = 1;

	// Token: 0x0400386F RID: 14447
	private static readonly Regex ᜂ;

	// Token: 0x04003870 RID: 14448
	private static readonly Regex ᜃ;

	// Token: 0x04003871 RID: 14449
	private static readonly Regex ᜄ;

	// Token: 0x04003872 RID: 14450
	private static readonly Regex ᜅ;
}
