using System;
using System.Globalization;
using Spire.CompoundFile.Doc;

// Token: 0x020001F8 RID: 504
internal class sprḦ : spr\u19E7
{
	// Token: 0x06001617 RID: 5655 RVA: 0x00165488 File Offset: 0x00164488
	internal override int ᜀ(byte[] A_0, int A_1, int A_2, char[] A_3, int A_4)
	{
		int num = 15;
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
				int num4 = 7;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (num5 >= 55296U)
						{
							num4 = 3;
							continue;
						}
						goto IL_0070;
					case 1:
						goto IL_0191;
					case 2:
						goto IL_00DA;
					case 3:
						num4 = 9;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D3;
						default:
							goto IL_0154;
						}
						break;
					case 5:
						goto IL_01B2;
					case 6:
						goto IL_00A6;
					case 7:
						goto IL_0191;
					case 8:
						if (num5 > 1114111U)
						{
							num4 = 4;
							continue;
						}
						goto IL_01D3;
					case 9:
						if (num5 <= 57343U)
						{
							if (true)
							{
							}
							num4 = 6;
							continue;
						}
						goto IL_0070;
					case 10:
						if (num5 > 65535U)
						{
							num4 = 12;
							continue;
						}
						num4 = 0;
						continue;
					case 11:
						goto IL_00DA;
					case 12:
						A_3[num3] = spr\u19E7.ᜀ(num5);
						num3++;
						num4 = 2;
						continue;
					case 13:
						if (num2 + 3 >= A_2)
						{
							num4 = 5;
							continue;
						}
						num5 = (uint)(((int)A_0[num2] << 24) | ((int)A_0[num2 + 1] << 16) | ((int)A_0[num2 + 2] << 8) | (int)A_0[num2 + 3]);
						num4 = 8;
						continue;
					}
					break;
					IL_0070:
					A_3[num3] = (char)num5;
					num4 = 11;
					continue;
					IL_00DA:
					num3++;
					num2 += 4;
					num4 = 1;
					continue;
					IL_0191:
					num4 = 13;
					continue;
					IL_01D3:
					num4 = 10;
				}
			}
			IL_00A6:
			throw new spr\u1FA8(string.Format(CultureInfo.CurrentUICulture, ClipboardData.b("㱴\u1976\u0f78\u1a7aᅼᙾ\ue580ꎂ\ue684\uef86\ue888力\uec8c\uec8e\ue590\uf692\ue794랖ꦘ\ue39a\ue69c꾞鮠\udba2\ud8a4螦삨얪趬쪮\udfb0킲\udab4펶킸햺\udabc", num), new object[] { num5 }));
			IL_0154:
			if (false)
			{
			}
			throw new spr\u1FA8(string.Format(CultureInfo.CurrentUICulture, ClipboardData.b("㱴\u1976\u0f78\u1a7aᅼᙾ\ue580ꎂ\ue684\uef86\ue888力\uec8c\uec8e\ue590\uf692\ue794랖ꦘ\ue39a\ue69c꾞鮠\udba2\ud8a4螦삨얪趬쪮\udfb0킲\udab4펶킸햺\udabc", num), new object[] { num5 }));
			IL_01B2:
			return num3 - A_4;
		}
		}
	}
}
