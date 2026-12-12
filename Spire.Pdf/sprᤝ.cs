using System;

// Token: 0x0200089A RID: 2202
internal class sprᤝ
{
	// Token: 0x060043DF RID: 17375 RVA: 0x00365BB0 File Offset: 0x00364BB0
	public static Guid ᜀ(byte[] A_0)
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
		return sprᤝ.ᜀ(A_0, 0, A_0.Length);
	}

	// Token: 0x060043E0 RID: 17376 RVA: 0x00365BF8 File Offset: 0x00364BF8
	public static Guid ᜀ(byte[] A_0, int A_1, int A_2)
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
		sprᬌ sprᬌ = new sprᬌ();
		return new Guid(sprᬌ.ᜀ(A_0, A_1, A_2));
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x00365C48 File Offset: 0x00364C48
	public static int ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			for (;;)
			{
				num = 352654597;
				num2 = num;
				int num3 = 0;
				int num4 = A_0.Length;
				int num5 = 10;
				for (;;)
				{
					int num6;
					int num7;
					int num8;
					int num9;
					int num10;
					switch (num5)
					{
					case 0:
						goto IL_0202;
					case 1:
						num6 = 0;
						goto IL_0186;
					case 2:
						if (true)
						{
						}
						if (num4 <= 0)
						{
							num5 = 0;
							continue;
						}
						num7 = (int)A_0[num3];
						num5 = 11;
						continue;
					case 3:
						num8 = (int)A_0[num3 + 1];
						goto IL_012D;
					case 4:
						num2 = ((num2 << 5) + num2 + (num2 >> 27)) ^ num9;
						num3 += 4;
						num4 -= 4;
						num5 = 12;
						continue;
					case 5:
						if (num4 > 2)
						{
							num5 = 4;
							continue;
						}
						goto IL_0231;
					case 6:
						num6 = (int)A_0[num3 + 3];
						goto IL_0186;
					case 7:
						num5 = 15;
						continue;
					case 8:
						num10 = (int)A_0[num3 + 2];
						goto IL_00B6;
					case 9:
						if (num4 <= 3)
						{
							num5 = 16;
							continue;
						}
						num5 = 6;
						continue;
					case 10:
						goto IL_0079;
					case 11:
						if (num4 <= 1)
						{
							num5 = 7;
							continue;
						}
						num5 = 3;
						continue;
					case 12:
						goto IL_01DB;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0079;
						default:
							if (false)
							{
							}
							if (num4 <= 2)
							{
								num5 = 17;
								continue;
							}
							num5 = 8;
							continue;
						}
						break;
					case 14:
						num10 = 0;
						goto IL_00B6;
					case 15:
						num8 = 0;
						goto IL_012D;
					case 16:
						num5 = 1;
						continue;
					case 17:
						num5 = 14;
						continue;
					}
					break;
					IL_00B6:
					int num11 = num10;
					num5 = 9;
					continue;
					IL_012D:
					int num12 = num8;
					num5 = 13;
					continue;
					IL_0186:
					int num13 = num6;
					int num14 = num12;
					num14 <<= 16;
					num14 += num7;
					num9 = num13;
					num9 <<= 16;
					num9 += num11;
					num = ((num << 5) + num + (num >> 27)) ^ num14;
					num5 = 5;
					continue;
					IL_01DB:
					num5 = 2;
					continue;
					IL_0079:
					goto IL_01DB;
				}
			}
			IL_0202:
			IL_0231:
			return num + num2 * 1566083941;
		}
		}
	}
}
