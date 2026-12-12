using System;

// Token: 0x02000A6A RID: 2666
internal class spr\u22EB
{
	// Token: 0x06005312 RID: 21266 RVA: 0x0042AF00 File Offset: 0x00429F00
	public static spr\u22EB ᜀ(spr\u25CD A_0)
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
		return new spr\u22EB
		{
			ᜄ = new string(A_0.ᜀ(4)),
			ᜁ = A_0.ᜁ(),
			ᜃ = A_0.ᜄ(),
			ᜂ = A_0.ᜄ()
		};
	}

	// Token: 0x06005313 RID: 21267 RVA: 0x0042AF78 File Offset: 0x00429F78
	public void ᜀ(spr\u24E2 A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0048;
					case 1:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							goto IL_0048;
						}
						break;
					case 2:
						goto IL_0066;
					case 3:
						if (num >= this.ᜄ.Length)
						{
							num2 = 2;
							continue;
						}
						A_0.ᜀ((byte)this.ᜄ[num]);
						num++;
						num2 = 0;
						continue;
					}
					break;
					IL_0048:
					num2 = 3;
				}
			}
		}
		IL_0066:
		A_0.ᜂ(this.ᜁ);
		A_0.ᜀ(this.ᜃ);
		A_0.ᜀ(this.ᜂ);
	}

	// Token: 0x06005314 RID: 21268 RVA: 0x0042B040 File Offset: 0x0042A040
	public static int ᜀ(byte[] A_0)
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
		return spr\u22EB.ᜀ(A_0, 0, A_0.Length);
	}

	// Token: 0x06005315 RID: 21269 RVA: 0x0042B088 File Offset: 0x0042A088
	public static int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num2;
			int num6;
			int num7;
			int num8;
			int num9;
			for (;;)
			{
				num = 0;
				num2 = A_1;
				int num3 = A_2 / 4;
				int num4 = 0;
				int num5 = 1;
				for (;;)
				{
					int num11;
					int num12;
					switch (num5)
					{
					case 0:
						if (num2 >= A_2)
						{
							num5 = 14;
							continue;
						}
						num5 = 13;
						continue;
					case 1:
						goto IL_00C6;
					case 2:
						goto IL_00C6;
					case 3:
						goto IL_0094;
					case 4:
						goto IL_0196;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00F2;
						default:
							if (false)
							{
							}
							num5 = 3;
							continue;
						}
						break;
					case 6:
						num5 = 15;
						continue;
					case 7:
					{
						if (num4 >= num3)
						{
							num5 = 10;
							continue;
						}
						num6 = (int)A_0[num2++];
						num7 = (int)A_0[num2++];
						num8 = (int)A_0[num2++];
						num9 = (int)A_0[num2++];
						int num10 = num9 | (num8 << 8) | (num7 << 16) | (num6 << 24);
						num += num10;
						num4++;
						num5 = 2;
						continue;
					}
					case 8:
						num11 = 0;
						goto IL_0166;
					case 9:
						if (true)
						{
						}
						if (num2 >= A_2)
						{
							num5 = 5;
							continue;
						}
						num5 = 4;
						continue;
					case 10:
						num5 = 0;
						continue;
					case 11:
						if (num2 >= A_2)
						{
							num5 = 6;
							continue;
						}
						num5 = 12;
						continue;
					case 12:
						goto IL_00F2;
					case 13:
						num11 = (int)A_0[num2++];
						goto IL_0166;
					case 14:
						num5 = 8;
						continue;
					case 15:
						num12 = 0;
						goto IL_019C;
					}
					break;
					IL_00C6:
					num5 = 7;
					continue;
					IL_0166:
					num6 = num11;
					num5 = 11;
					continue;
					IL_019C:
					num7 = num12;
					num5 = 9;
					continue;
					IL_00F2:
					num12 = (int)A_0[num2++];
					goto IL_019C;
				}
			}
			IL_0094:
			int num13 = 0;
			goto IL_01ED;
			IL_0196:
			num13 = (int)A_0[num2];
			IL_01ED:
			num8 = num13;
			num9 = 0;
			int num14 = num9 | (num8 << 8) | (num7 << 16) | (num6 << 24);
			return num + num14;
		}
		}
	}

	// Token: 0x04003B6C RID: 15212
	public const int ᜀ = 16;

	// Token: 0x04003B6D RID: 15213
	public int ᜁ;

	// Token: 0x04003B6E RID: 15214
	public uint ᜂ;

	// Token: 0x04003B6F RID: 15215
	public uint ᜃ;

	// Token: 0x04003B70 RID: 15216
	public string ᜄ;
}
