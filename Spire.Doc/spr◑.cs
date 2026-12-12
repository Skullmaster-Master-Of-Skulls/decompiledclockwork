using System;
using System.Drawing;
using System.Text;
using Spire.CompoundFile.Doc;

// Token: 0x020001E6 RID: 486
internal class spr\u25D1
{
	// Token: 0x0600151C RID: 5404 RVA: 0x00158C98 File Offset: 0x00157C98
	private spr\u25D1()
	{
	}

	// Token: 0x0600151D RID: 5405 RVA: 0x00158CAC File Offset: 0x00157CAC
	internal static string ᜈ(string A_0)
	{
		for (;;)
		{
			IL_0034:
			if (true)
			{
			}
			int num = 0;
			int num2 = 3;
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
						return A_0;
					case 1:
						if (num >= 9)
						{
							num2 = 0;
							continue;
						}
						A_0 = A_0.Replace(((char)num).ToString(), spr\u25D1.ᜂ(num));
						num++;
						goto IL_0085;
					case 2:
						goto IL_0048;
					case 3:
						goto IL_0048;
					}
					goto IL_0034;
					IL_0048:
					num2 = 1;
					continue;
				}
				IL_0085:
				num2 = 2;
			}
		}
		return A_0;
	}

	// Token: 0x0600151E RID: 5406 RVA: 0x00158D4C File Offset: 0x00157D4C
	internal static string ᜂ(int A_0)
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return string.Format(ClipboardData.b("側\u0c76䥸ٺ", num), A_0 + 1);
	}

	// Token: 0x0600151F RID: 5407 RVA: 0x00158DAC File Offset: 0x00157DAC
	internal static string ᜀ(int[] A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int i = 0;
			int num = 0;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_0054;
				case 1:
					num = 2;
					continue;
				case 2:
					if (stringBuilder.Length > 0)
					{
						num = 5;
						continue;
					}
					goto IL_00E1;
				case 3:
					while (i >= A_0.Length)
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
							num = 1;
							goto IL_0002;
						}
					}
					stringBuilder.Append(sprᜌ.ᜍ(A_0[i]));
					stringBuilder.Append(',');
					i++;
					num = 4;
					continue;
				case 4:
					if (true)
					{
					}
					goto IL_0054;
				case 5:
					stringBuilder.Length--;
					num = 6;
					continue;
				case 6:
					goto IL_00DF;
				}
				break;
				IL_0054:
				num = 3;
			}
		}
		IL_00DF:
		IL_00E1:
		return stringBuilder.ToString();
	}

	// Token: 0x06001520 RID: 5408 RVA: 0x00158EA0 File Offset: 0x00157EA0
	internal static string ᜀ(byte[] A_0, int A_1)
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
		return spr\u1CC6.ᜀ(A_0, A_1, 4, true);
	}

	// Token: 0x06001521 RID: 5409 RVA: 0x00158EE4 File Offset: 0x00157EE4
	internal static string ᜁ(int A_0)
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
		return sprᜌ.ᜀ(A_0);
	}

	// Token: 0x06001522 RID: 5410 RVA: 0x00158F28 File Offset: 0x00157F28
	internal static string ᜀ(object A_0)
	{
		if (!(A_0 is int))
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
				return null;
			}
		}
		if (true)
		{
		}
		return sprᜌ.ᜀ((int)A_0);
	}

	// Token: 0x06001523 RID: 5411 RVA: 0x00158F7C File Offset: 0x00157F7C
	internal static int ᜇ(string A_0)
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
		return sprᜌ.ᜃ(A_0);
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x00158FC0 File Offset: 0x00157FC0
	internal static int ᜆ(string A_0)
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
		return sprᜌ.ᜄ(A_0);
	}

	// Token: 0x06001525 RID: 5413 RVA: 0x00159004 File Offset: 0x00158004
	internal static int ᜅ(string A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (spr\u1CC6.ᜅ(A_0))
				{
					num = 2;
					continue;
				}
				goto IL_008D;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0084;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_0084;
			case 3:
				goto IL_0055;
			}
			if (A_0.Length == 8)
			{
				num = 3;
			}
			else
			{
				num = 0;
			}
		}
		IL_0055:
		return spr\u25D1.ᜆ(A_0);
		IL_0084:
		return (int)(sprᜌ.ᜅ(A_0) & (long)((ulong)(-1)));
		IL_008D:
		return spr\u25D1.ᜆ(A_0);
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x001590A4 File Offset: 0x001580A4
	internal static void ᜁ(string A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			IL_0034:
			int num = 0;
			int num2 = 2;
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
						if (num >= A_0.Length)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						A_1[A_2++] = (byte)sprᜌ.ᜄ(A_0.Substring(num, 2));
						num += 2;
						goto IL_0087;
					case 1:
						goto IL_0040;
					case 2:
						goto IL_0040;
					case 3:
						return;
					}
					goto IL_0034;
					IL_0040:
					num2 = 0;
					continue;
				}
				IL_0087:
				num2 = 1;
			}
		}
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x00159148 File Offset: 0x00158148
	internal static void ᜀ(string A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			IL_003C:
			A_2 = A_2 + A_0.Length / 2 - 1;
			int num = 0;
			int num2 = 2;
			for (;;)
			{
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
					switch (num2)
					{
					case 0:
						goto IL_0056;
					case 1:
						return;
					case 2:
						goto IL_0056;
					case 3:
						if (num >= A_0.Length)
						{
							num2 = 1;
							continue;
						}
						A_1[A_2--] = (byte)sprᜌ.ᜄ(A_0.Substring(num, 2));
						num += 2;
						goto IL_0095;
					}
					goto IL_003C;
					IL_0056:
					num2 = 3;
					continue;
				}
				IL_0095:
				num2 = 0;
			}
		}
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x001591F8 File Offset: 0x001581F8
	internal static string ᜀ(Color A_0)
	{
		int num = 8;
		if (!A_0.IsEmpty)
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
				return sprᜌ.ᜀ(A_0.ToArgb()).Substring(2);
			}
		}
		if (true)
		{
		}
		return ClipboardData.b("\u0f6dկٱ\u1b73", num);
	}

	// Token: 0x06001529 RID: 5417 RVA: 0x00159268 File Offset: 0x00158268
	internal static Color ᜄ(string A_0)
	{
		int num = 16;
		for (;;)
		{
			A_0 = A_0.ToLower();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					if (A_0 == ClipboardData.b("\u1775൷\u0e79፻", num))
					{
						num2 = 2;
						continue;
					}
					A_0 = A_0.Trim(spr\u25D1.ᜂ);
					num2 = 1;
					continue;
				case 1:
					goto IL_0094;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0094;
					default:
						goto IL_006D;
					}
					break;
				case 3:
					goto IL_00A7;
				}
				break;
				IL_0094:
				if (!spr\u25D1.ᜂ(A_0))
				{
					goto IL_00B9;
				}
				num2 = 3;
			}
		}
		IL_006D:
		if (false)
		{
		}
		return Color.Empty;
		IL_00A7:
		return spr\u25D1.ᜃ(A_0);
		IL_00B9:
		return Color.FromName(A_0);
	}

	// Token: 0x0600152A RID: 5418 RVA: 0x00159334 File Offset: 0x00158334
	private static Color ᜃ(string A_0)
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
		int num = spr\u25D1.ᜆ(A_0);
		int num2 = (num & 16711680) >> 16;
		int num3 = (num & 65280) >> 8;
		int num4 = num & 255;
		return Color.FromArgb(num2, num3, num4);
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x0015939C File Offset: 0x0015839C
	private static bool ᜂ(string A_0)
	{
		int num = 0;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 1:
				goto IL_0088;
			case 2:
				return true;
			case 3:
				goto IL_0044;
			case 4:
				goto IL_0088;
			case 5:
				if (num2 >= A_0.Length)
				{
					num = 2;
					continue;
				}
				num = 7;
				continue;
			case 6:
				return false;
			case 7:
				if (!spr\u1CC6.ᜀ(A_0[num2]))
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				num2++;
				num = 1;
				continue;
			}
			if (A_0.Length != 6)
			{
				num = 3;
				continue;
			}
			num2 = 0;
			num = 4;
			continue;
			IL_0088:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return false;
			default:
				if (false)
				{
				}
				num = 5;
				break;
			}
		}
		IL_0044:
		return false;
	}

	// Token: 0x0600152C RID: 5420 RVA: 0x00159480 File Offset: 0x00158480
	internal static string ᜀ(int A_0)
	{
		int num = 16;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		int num2 = A_0 >> 16;
		int num3 = A_0 % 65536;
		string text = sprᜌ.ᜍ(num2);
		return string.Format(ClipboardData.b("൵䡷ݹ剻ս녿ﾁ", num), text, sprᜌ.ᜉ(num3));
	}

	// Token: 0x0600152D RID: 5421 RVA: 0x001594F4 File Offset: 0x001584F4
	internal static int ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 1;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (spr\u1CC6.ᜋ(A_0))
						{
							num2 = 3;
							continue;
						}
						return num;
					case 2:
						goto IL_0050;
					case 3:
					{
						string[] array = A_0.Split(new char[] { '.' });
						num3 = sprᜌ.ᜐ(array[0]);
						num4 = 0;
						if (true)
						{
						}
						num2 = 4;
						continue;
					}
					case 4:
					{
						string[] array;
						if (array.Length > 1)
						{
							num2 = 5;
							continue;
						}
						goto IL_0050;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num;
						default:
						{
							if (false)
							{
							}
							string[] array;
							num4 = sprᜌ.ᜐ(array[1]);
							num2 = 2;
							continue;
						}
						}
						break;
					}
					break;
					IL_0050:
					num = (num3 << 16) | num4;
					num2 = 0;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x0600152E RID: 5422 RVA: 0x001595F4 File Offset: 0x001585F4
	internal static string ᜀ(byte[] A_0)
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return sprឈ.ᜀ(A_0, ClipboardData.b("硱", num));
	}

	// Token: 0x0600152F RID: 5423 RVA: 0x0015964C File Offset: 0x0015864C
	internal static int ᜀ(string A_0)
	{
		int num = 4;
		int num2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return int.MinValue;
			case 1:
				goto IL_00DD;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0088;
				default:
					if (false)
					{
					}
					if (A_0[num2] > '9')
					{
						num = 5;
						continue;
					}
					num2--;
					num = 1;
					continue;
				}
				break;
			case 3:
				num = 7;
				continue;
			case 5:
				goto IL_00C5;
			case 6:
				goto IL_0088;
			case 7:
				if (A_0[num2] >= '0')
				{
					num = 6;
					continue;
				}
				goto IL_00FC;
			case 8:
				goto IL_00DD;
			case 9:
				if (num2 >= 0)
				{
					num = 3;
					continue;
				}
				goto IL_00FC;
			}
			if (!spr\u1CC6.ᜋ(A_0))
			{
				num = 0;
				continue;
			}
			num2 = A_0.Length - 1;
			num = 8;
			continue;
			IL_0088:
			num = 2;
			continue;
			IL_00DD:
			num = 9;
		}
		return int.MinValue;
		IL_00C5:
		IL_00FC:
		if (true)
		{
		}
		return sprᜌ.ᜊ(A_0.Substring(num2 + 1));
	}

	// Token: 0x06001530 RID: 5424 RVA: 0x0015976C File Offset: 0x0015876C
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u25D1()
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
		spr\u25D1.ᜂ = new char[] { '#' };
	}

	// Token: 0x040019AF RID: 6575
	internal const int ᜀ = 0;

	// Token: 0x040019B0 RID: 6576
	internal const int ᜁ = 9;

	// Token: 0x040019B1 RID: 6577
	private static readonly char[] ᜂ;
}
