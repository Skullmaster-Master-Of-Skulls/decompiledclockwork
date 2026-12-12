using System;
using System.Globalization;
using Spire.CompoundFile.Doc;

// Token: 0x020001F7 RID: 503
internal class spr\u241B : spr\u19E7
{
	// Token: 0x06001615 RID: 5653 RVA: 0x00165240 File Offset: 0x00164240
	internal override int ᜀ(byte[] A_0, int A_1, int A_2, char[] A_3, int A_4)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num3;
			uint num5;
			for (;;)
			{
				A_2 += A_1;
				int num2 = A_1;
				num3 = A_4;
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_0175;
					case 1:
						if (num2 + 3 >= A_2)
						{
							num4 = 4;
							continue;
						}
						num5 = (uint)(((int)A_0[num2 + 3] << 24) | ((int)A_0[num2 + 2] << 16) | ((int)A_0[num2 + 1] << 8) | (int)A_0[num2]);
						num4 = 11;
						continue;
					case 2:
						num4 = 3;
						continue;
					case 3:
						if (num5 <= 57343U)
						{
							if (true)
							{
							}
							num4 = 10;
							continue;
						}
						goto IL_0070;
					case 4:
						goto IL_0196;
					case 5:
						goto IL_019B;
					case 6:
						goto IL_00DA;
					case 7:
						goto IL_00DA;
					case 8:
						if (num5 >= 55296U)
						{
							num4 = 2;
							continue;
						}
						goto IL_0070;
					case 9:
						goto IL_0175;
					case 10:
						goto IL_00A6;
					case 11:
						if (num5 > 1114111U)
						{
							num4 = 12;
							continue;
						}
						num4 = 13;
						continue;
					case 12:
						goto IL_013E;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019B;
						default:
							if (false)
							{
							}
							if (num5 > 65535U)
							{
								num4 = 5;
								continue;
							}
							num4 = 8;
							continue;
						}
						break;
					}
					break;
					IL_0070:
					A_3[num3] = (char)num5;
					num4 = 6;
					continue;
					IL_00DA:
					num3++;
					num2 += 4;
					num4 = 9;
					continue;
					IL_0175:
					num4 = 1;
					continue;
					IL_019B:
					A_3[num3] = spr\u19E7.ᜀ(num5);
					num3++;
					num4 = 7;
				}
			}
			IL_00A6:
			throw new spr\u1FA8(string.Format(CultureInfo.CurrentUICulture, ClipboardData.b("⍩ɫᡭᅯṱᵳት塷\u1979ᑻώ\uf27f\ue381\ue783\uf285\ued87\uf889겋뺍\ue88f\ue991꒓겕\ue097\ue799벛\uf79d캟芡솣좥쮧얩좫잭\udeaf햱", num), new object[] { num5 }));
			IL_013E:
			throw new spr\u1FA8(string.Format(CultureInfo.CurrentUICulture, ClipboardData.b("⍩ɫᡭᅯṱᵳት塷\u1979ᑻώ\uf27f\ue381\ue783\uf285\ued87\uf889겋뺍\ue88f\ue991꒓겕\ue097\ue799벛\uf79d캟芡솣좥쮧얩좫잭\udeaf햱", num), new object[] { num5 }));
			IL_0196:
			return num3 - A_4;
		}
		}
	}
}
