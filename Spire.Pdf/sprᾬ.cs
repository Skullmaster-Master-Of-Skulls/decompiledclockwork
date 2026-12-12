using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Spire.Pdf.Actions;

// Token: 0x02000A08 RID: 2568
internal class spr\u1FAC
{
	// Token: 0x06004F37 RID: 20279 RVA: 0x003FEA8C File Offset: 0x003FDA8C
	private spr\u1FAC()
	{
	}

	// Token: 0x06004F38 RID: 20280 RVA: 0x003FEAA0 File Offset: 0x003FDAA0
	internal static string ᜃ(string A_0)
	{
		int num = 0;
		int num2 = 0;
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
				switch (num2)
				{
				case 1:
					goto IL_0069;
				case 2:
					goto IL_007A;
				}
				if (A_0.StartsWith(PdfNamedAction.b("偽\udc7f", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_007C;
			}
			IL_0069:
			A_0 = A_0.Substring(2);
			num2 = 2;
		}
		IL_007A:
		IL_007C:
		A_0 = A_0.Replace(PdfNamedAction.b("≽깿\ude81", num), PdfNamedAction.b("≽", num));
		Regex regex = new Regex(PdfNamedAction.b("⁽\ua87f겁꺃\uda85풇ꎉ뎋ꚍ쮏첑좓쪕쒗뒙솛떝ﲟﺡ\uf8a3袥\uf4a7蒩\uf0ab\uf2ad馯骱骳鶵醷麹", num));
		A_0 = regex.Replace(A_0, PdfNamedAction.b("婽녿ꚁ랃", num));
		return A_0;
	}

	// Token: 0x06004F39 RID: 20281 RVA: 0x003FEB84 File Offset: 0x003FDB84
	internal static string ᜂ(string A_0)
	{
		int num = 4;
		int num2 = 0;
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
				switch (num2)
				{
				case 1:
					goto IL_007A;
				case 2:
					goto IL_0069;
				}
				if (A_0.StartsWith(PdfNamedAction.b("겁ꮃ", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_007C;
			}
			IL_0069:
			A_0 = A_0.Substring(2);
			num2 = 1;
		}
		IL_007A:
		IL_007C:
		A_0 = A_0.Replace(PdfNamedAction.b("궁ꪃꦅ", num), PdfNamedAction.b("궁", num));
		Regex regex = new Regex(PdfNamedAction.b("\udc81것ꢅꊇꖉꖋ\uec8d꾏몑쾓좕랗욙삛낝ﶟ覡讣瘟\uf4a7蒩\uf0ab\uf2ad麯鶱鶳麵隷醹閻骽", num));
		A_0 = regex.Replace(A_0, PdfNamedAction.b("ꚁ떃ꊅ뮇", num));
		return A_0;
	}

	// Token: 0x06004F3A RID: 20282 RVA: 0x003FEC68 File Offset: 0x003FDC68
	public static string ᜁ(string A_0)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00CD;
			case 1:
				goto IL_012C;
			case 2:
				if (A_0[1] == ':')
				{
					num = 10;
					continue;
				}
				goto IL_00CD;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0043;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_0.Length < 2)
					{
						num = 1;
						continue;
					}
					num = 2;
					continue;
				}
				break;
			case 4:
				if (A_0.Length == 0)
				{
					num = 11;
					continue;
				}
				num = 3;
				continue;
			case 5:
				goto IL_00A1;
			case 6:
				goto IL_00D8;
			case 7:
				if (A_0[2] != '\\')
				{
					num = 0;
					continue;
				}
				num = 5;
				continue;
			case 9:
				num = 4;
				continue;
			case 10:
				num = 7;
				continue;
			case 11:
				goto IL_00CB;
			}
			goto IL_0040;
			IL_0043:
			num = 9;
			continue;
			IL_0040:
			if (A_0 != null)
			{
				goto IL_0043;
			}
			break;
			IL_00CD:
			num = 6;
		}
		return A_0;
		IL_00A1:
		string text = A_0.Substring(3);
		goto IL_012E;
		IL_00CB:
		return A_0;
		IL_00D8:
		text = A_0;
		goto IL_012E;
		IL_012C:
		return A_0.Replace('\\', '/');
		IL_012E:
		return text.Replace('\\', '/');
	}

	// Token: 0x06004F3B RID: 20283 RVA: 0x003FEDAC File Offset: 0x003FDDAC
	internal static byte[] ᜀ(string A_0, Encoding A_1)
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
		return A_1.GetBytes(A_0);
	}

	// Token: 0x06004F3C RID: 20284 RVA: 0x003FEDF0 File Offset: 0x003FDDF0
	internal static byte[] ᜀ(string A_0)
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
		return spr\u1FAC.ᜀ(A_0, spr\u1FAC.ᜀ);
	}

	// Token: 0x06004F3D RID: 20285 RVA: 0x003FEE38 File Offset: 0x003FDE38
	internal static string ᜀ(byte[] A_0)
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
		return spr\u1FAC.ᜀ(A_0, spr\u1FAC.ᜁ);
	}

	// Token: 0x06004F3E RID: 20286 RVA: 0x003FEE80 File Offset: 0x003FDE80
	internal static string ᜀ(byte[] A_0, Encoding A_1)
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
		return A_1.GetString(A_0, 0, A_0.Length);
	}

	// Token: 0x06004F3F RID: 20287 RVA: 0x003FEEC8 File Offset: 0x003FDEC8
	internal static int ᜁ(Stream A_0)
	{
		int num = 18;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num2 = 0;
			try
			{
				if (true)
				{
				}
				num2 = spr\u1FAC.ᜀ(A_0, PdfNamedAction.b("ﺏ\ue791\uf893", num));
			}
			catch (sprᜢ)
			{
			}
			break;
		}
		return num2;
	}

	// Token: 0x06004F40 RID: 20288 RVA: 0x003FEF3C File Offset: 0x003FDF3C
	internal static int ᜀ(Stream A_0)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return spr\u1FAC.ᜀ(A_0, PdfNamedAction.b("욄\ue886ﲈ\ue78a\ue98c꾎ﾐﲒ\ue194랖\ueb98ﺚﲜﮞ膠솢즤좦쪨삪趬芮醰\uddb2\udab4鞶\uddb8\udaba즼\udebe\ue0c0\ue3c2\ue5c4\uefc6마\ua4ca뻌ꛎꗐ뫒뫔맖律\uebdaꗜꓞ퇠\ud9e2뷤\udfe6铨싪", num));
	}

	// Token: 0x06004F41 RID: 20289 RVA: 0x003FEF94 File Offset: 0x003FDF94
	private static int ᜀ(Stream A_0, string A_1)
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
		{
			if (false)
			{
			}
			byte[] array = new byte[4];
			int num = A_0.Read(array, 0, array.Length);
			if (num == array.Length)
			{
				return (((int)array[3] * 256 + (int)array[2]) * 256 + (int)array[1]) * 256 + (int)array[0];
			}
			break;
		}
		}
		throw new sprᜢ(string.Format(A_1, A_0.Position));
	}

	// Token: 0x06004F42 RID: 20290 RVA: 0x003FF024 File Offset: 0x003FE024
	protected internal static long ᜀ(Stream A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			long position;
			for (;;)
			{
				position = A_0.Position;
				int num = 65536;
				byte[] array = new byte[]
				{
					(byte)(A_1 >> 24),
					(byte)((A_1 & 16711680) >> 16),
					(byte)((A_1 & 65280) >> 8),
					(byte)(A_1 & 255)
				};
				byte[] array2 = new byte[num];
				bool flag = false;
				int num2 = 13;
				for (;;)
				{
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						if (num3 >= num4)
						{
							num2 = 9;
							continue;
						}
						num2 = 11;
						continue;
					case 1:
					{
						long position2;
						A_0.Seek(position2, SeekOrigin.Begin);
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_00CF;
					case 3:
					{
						long position2 = A_0.Position;
						A_0.Seek((long)(num3 - num4), SeekOrigin.Current);
						int num5 = spr\u1FAC.ᜁ(A_0);
						flag = num5 == A_1;
						num2 = 5;
						continue;
					}
					case 4:
						goto IL_00FC;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013A;
						default:
							if (false)
							{
							}
							if (!flag)
							{
								num2 = 1;
								continue;
							}
							goto IL_00B1;
						}
						break;
					case 6:
						goto IL_0148;
					case 7:
						if (num4 != 0)
						{
							goto IL_013A;
						}
						goto IL_00FC;
					case 8:
						goto IL_0148;
					case 9:
						goto IL_00B1;
					case 10:
						goto IL_011B;
					case 11:
						if (array2[num3] == array[3])
						{
							num2 = 3;
							continue;
						}
						goto IL_00CF;
					case 12:
						num3 = 0;
						if (true)
						{
						}
						num2 = 8;
						continue;
					case 13:
						goto IL_011D;
					case 14:
						if (!flag)
						{
							num2 = 10;
							continue;
						}
						goto IL_022A;
					case 15:
						if (flag)
						{
							num2 = 4;
							continue;
						}
						goto IL_011D;
					}
					break;
					IL_00B1:
					num2 = 15;
					continue;
					IL_00CF:
					num3++;
					num2 = 6;
					continue;
					IL_00FC:
					num2 = 14;
					continue;
					IL_011D:
					num4 = A_0.Read(array2, 0, array2.Length);
					num2 = 7;
					continue;
					IL_013A:
					num2 = 12;
					continue;
					IL_0148:
					num2 = 0;
				}
			}
			IL_011B:
			A_0.Seek(position, SeekOrigin.Begin);
			return -1L;
			IL_022A:
			return A_0.Position - position - 4L;
		}
		}
	}

	// Token: 0x06004F43 RID: 20291 RVA: 0x003FF26C File Offset: 0x003FE26C
	internal static DateTime ᜂ(DateTime A_0)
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
		return A_0;
	}

	// Token: 0x06004F44 RID: 20292 RVA: 0x003FF2A8 File Offset: 0x003FE2A8
	internal static DateTime ᜁ(DateTime A_0)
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
		return A_0;
	}

	// Token: 0x06004F45 RID: 20293 RVA: 0x003FF2E4 File Offset: 0x003FE2E4
	internal static DateTime ᜁ(int A_0)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 12;
			int num3;
			int num4;
			int num5;
			int num6;
			int num7;
			int num8;
			for (;;)
			{
				bool flag;
				DateTime dateTime;
				switch (num2)
				{
				case 0:
					num3++;
					num4 = 0;
					num2 = 4;
					continue;
				case 1:
					num5++;
					num3 = 0;
					num2 = 13;
					continue;
				case 2:
					if (!flag)
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					return dateTime;
				case 3:
					goto IL_069B;
				case 4:
					goto IL_04BB;
				case 5:
					num2 = 11;
					continue;
				case 6:
					if (num4 >= 60)
					{
						num2 = 0;
						continue;
					}
					goto IL_04BB;
				case 7:
					if (num3 >= 24)
					{
						num2 = 1;
						continue;
					}
					goto IL_0598;
				case 8:
					goto IL_0585;
				case 9:
					num4++;
					num6 = 0;
					num2 = 3;
					continue;
				case 10:
					try
					{
						dateTime = new DateTime(num7, num8, num5, num3, num4, num6, 0);
						flag = true;
						goto IL_055E;
					}
					catch (ArgumentOutOfRangeException)
					{
						if (num7 == 1980)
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
								if (num8 != 0)
								{
									goto IL_0117;
								}
								break;
							}
							if (num5 == 0)
							{
								try
								{
									dateTime = new DateTime(1980, 1, 1, num3, num4, num6, 0);
									flag = true;
									goto IL_04B6;
								}
								catch (ArgumentOutOfRangeException)
								{
									try
									{
										dateTime = new DateTime(1980, 1, 1, 0, 0, 0, 0);
										flag = true;
									}
									catch (ArgumentOutOfRangeException)
									{
									}
									goto IL_04B6;
								}
							}
						}
						try
						{
							IL_0117:
							num2 = 29;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 1;
									continue;
								case 1:
									goto IL_0250;
								case 2:
									if (num7 >= 1980)
									{
										num2 = 9;
										continue;
									}
									num7++;
									num2 = 31;
									continue;
								case 3:
									goto IL_04B1;
								case 4:
									goto IL_0457;
								case 5:
									num2 = 40;
									continue;
								case 6:
									goto IL_0435;
								case 7:
									goto IL_0435;
								case 8:
									goto IL_0412;
								case 9:
									num2 = 17;
									continue;
								case 10:
									goto IL_0457;
								case 11:
									num2 = 4;
									continue;
								case 12:
									goto IL_0378;
								case 13:
									if (num5 >= 1)
									{
										num2 = 0;
										continue;
									}
									num5++;
									num2 = 37;
									continue;
								case 14:
									if (num8 <= 12)
									{
										num2 = 15;
										continue;
									}
									num8--;
									num2 = 10;
									continue;
								case 15:
									num2 = 39;
									continue;
								case 16:
									goto IL_03D6;
								case 17:
									goto IL_0353;
								case 18:
									num2 = 6;
									continue;
								case 19:
									if (num7 <= 2030)
									{
										num2 = 5;
										continue;
									}
									num7--;
									num2 = 20;
									continue;
								case 20:
									goto IL_0353;
								case 21:
									goto IL_0378;
								case 22:
									if (num8 >= 1)
									{
										num2 = 11;
										continue;
									}
									num8++;
									num2 = 34;
									continue;
								case 23:
									dateTime = new DateTime(num7, num8, num5, num3, num4, num6, 0);
									flag = true;
									num2 = 3;
									continue;
								case 24:
									if (num5 <= 28)
									{
										num2 = 18;
										continue;
									}
									num5--;
									num2 = 35;
									continue;
								case 25:
									num2 = 27;
									continue;
								case 26:
									goto IL_03D6;
								case 27:
									goto IL_0412;
								case 28:
									if (num6 >= 0)
									{
										num2 = 25;
										continue;
									}
									num6++;
									num2 = 26;
									continue;
								case 30:
									if (num6 <= 59)
									{
										num2 = 23;
										continue;
									}
									num6--;
									num2 = 8;
									continue;
								case 32:
									if (num4 <= 59)
									{
										num2 = 33;
										continue;
									}
									num4--;
									num2 = 21;
									continue;
								case 33:
									num2 = 16;
									continue;
								case 34:
									goto IL_0224;
								case 35:
									goto IL_0250;
								case 36:
									if (num4 >= 0)
									{
										num2 = 38;
										continue;
									}
									num4++;
									num2 = 7;
									continue;
								case 37:
									goto IL_02C1;
								case 38:
									num2 = 12;
									continue;
								case 39:
									goto IL_02C1;
								case 40:
									goto IL_0224;
								}
								goto IL_01D0;
								IL_0224:
								num2 = 22;
								continue;
								IL_0250:
								num2 = 24;
								continue;
								IL_02C1:
								num2 = 13;
								continue;
								IL_0306:
								num2 = 2;
								continue;
								IL_01D0:
								goto IL_0306;
								IL_0353:
								num2 = 19;
								continue;
								IL_0378:
								num2 = 32;
								continue;
								IL_03D6:
								num2 = 28;
								continue;
								IL_0412:
								num2 = 30;
								continue;
								IL_0435:
								num2 = 36;
								continue;
								IL_0457:
								num2 = 14;
							}
							IL_04B1:;
						}
						catch (ArgumentOutOfRangeException)
						{
						}
						IL_04B6:
						goto IL_055E;
					}
					goto IL_04BB;
					IL_055E:
					num2 = 2;
					continue;
				case 11:
				{
					if (A_0 == 0)
					{
						num2 = 14;
						continue;
					}
					short num9 = (short)(A_0 & 65535);
					short num10 = (short)(((long)A_0 & (long)((ulong)(-65536))) >> 16);
					num7 = 1980 + (((int)num10 & 65024) >> 9);
					num8 = (num10 & 480) >> 5;
					num5 = (int)(num10 & 31);
					num3 = ((int)num9 & 63488) >> 11;
					num4 = (num9 & 2016) >> 5;
					num6 = (int)((num9 & 31) * 2);
					num2 = 15;
					continue;
				}
				case 13:
					goto IL_0598;
				case 14:
					goto IL_0696;
				case 15:
					if (num6 >= 60)
					{
						num2 = 9;
						continue;
					}
					goto IL_069B;
				}
				if (A_0 != 65535)
				{
					num2 = 5;
					continue;
				}
				goto IL_0587;
				IL_04BB:
				num2 = 7;
				continue;
				IL_0598:
				dateTime = DateTime.Now;
				flag = false;
				num2 = 10;
				continue;
				IL_069B:
				num2 = 6;
			}
			IL_0585:
			string text = string.Format(PdfNamedAction.b("\uf78d뢏\ue991꒓\ueb95놗몙\uf19b뚝\udb9f鎡\ud9a3辥袧캩蒫햭芯쾱鶳隵킷銹잻趽붿\uebc1\ue4c3ꯅ\ue0c7뇉\uf8cb돍紐\uf2d1ꟓﻕꏗ\uefd9ꇛ\uf7dd", num), new object[] { num7, num8, num5, num3, num4, num6 });
			throw new spr\u2263(string.Format(PdfNamedAction.b("첍\uf18f\uf691뒓\uf295聯\uee99鍊놝풟쮡즣쎥袧첩쎫\udcad\uddaf펱삳隵톷풹鲻쪽\ua8bfꟁ\ue4c3볅ꇇ뫉\ueccb\ua8cd맏뻑뇓\uf8d5\uf8d7\uf2d9ꟛ\ueedd鷟쯡", num), text));
			IL_0587:
			return new DateTime(1995, 1, 1, 0, 0, 0, 0);
			IL_0696:
			goto IL_0587;
		}
		}
	}

	// Token: 0x06004F46 RID: 20294 RVA: 0x003FFA18 File Offset: 0x003FEA18
	internal static int ᜀ(DateTime A_0)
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
		A_0 = A_0.ToLocalTime();
		A_0 = spr\u1FAC.ᜁ(A_0);
		ushort num = (ushort)((A_0.Day & 31) | ((A_0.Month << 5) & 480) | ((A_0.Year - 1980 << 9) & 65024));
		ushort num2 = (ushort)(((A_0.Second / 2) & 31) | ((A_0.Minute << 5) & 2016) | ((A_0.Hour << 11) & 63488));
		return ((int)num << 16) | (int)num2;
	}

	// Token: 0x06004F47 RID: 20295 RVA: 0x003FFAD0 File Offset: 0x003FEAD0
	public static string ᜀ()
	{
		int num = 11;
		string text;
		for (;;)
		{
			text = PdfNamedAction.b("춈\ue48a歷솎\uf490\ue792쾔ﺖ\ue998뚚", num) + spr\u1FAC.ᜀ(8, 97) + PdfNamedAction.b("ꞈﾊ\ue08cﾎ", num);
			if (!File.Exists(text))
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0051;
				}
			}
		}
		IL_0051:
		if (false)
		{
		}
		if (true)
		{
		}
		return text;
	}

	// Token: 0x06004F48 RID: 20296 RVA: 0x003FFB4C File Offset: 0x003FEB4C
	private static string ᜀ(int A_0, int A_1)
	{
		switch (0)
		{
		default:
		{
			char[] array;
			for (;;)
			{
				bool flag = A_1 == 0;
				array = new char[A_0];
				int num = 0;
				int num2 = 8;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						num2 = 1;
						continue;
					case 1:
						num3 = 97;
						goto IL_0130;
					case 2:
						if (flag)
						{
							num2 = 3;
							continue;
						}
						goto IL_00DB;
					case 3:
						num2 = 5;
						continue;
					case 4:
						if (num >= A_0)
						{
							num2 = 7;
							continue;
						}
						num2 = 2;
						continue;
					case 5:
						if (spr\u1FAC.ᜂ.Next(2) == 0)
						{
							num2 = 6;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 6:
						num3 = 65;
						goto IL_0130;
					case 7:
						goto IL_00D9;
					case 8:
						goto IL_00BD;
					case 9:
						goto IL_00BD;
					case 10:
						goto IL_00DB;
					}
					break;
					IL_00BD:
					num2 = 4;
					continue;
					IL_00DB:
					array[num] = spr\u1FAC.ᜀ(A_1);
					num++;
					num2 = 9;
					continue;
					IL_0130:
					A_1 = num3;
					num2 = 10;
				}
			}
			IL_00D9:
			return new string(array);
		}
		}
	}

	// Token: 0x06004F49 RID: 20297 RVA: 0x003FFCA4 File Offset: 0x003FECA4
	private static char ᜀ(int A_0)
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
		return (char)(spr\u1FAC.ᜂ.Next(26) + A_0);
	}

	// Token: 0x06004F4A RID: 20298 RVA: 0x003FFCF0 File Offset: 0x003FECF0
	internal static int ᜀ(Stream A_0, byte[] A_1, int A_2, int A_3, string A_4)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			int num2;
			for (;;)
			{
				num2 = 0;
				bool flag = false;
				int num3 = 0;
				int num4 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num4)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004F;
						default:
							goto IL_007D;
						}
						break;
					case 1:
						if (flag)
						{
							num4 = 0;
							continue;
						}
						goto IL_0088;
					case 2:
						goto IL_0088;
					}
					break;
					IL_004F:
					num4 = 1;
					continue;
					try
					{
						IL_0088:
						num2 = A_0.Read(A_1, A_2, A_3);
						flag = true;
						goto IL_004F;
					}
					catch (IOException ex)
					{
						SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
						if (!securityPermission.IsUnrestricted())
						{
							throw;
						}
						uint num5 = spr\u1FAC.ᜀ(ex);
						if (num5 != 2147942433U)
						{
							throw new IOException(string.Format(PdfNamedAction.b("얅\ue987\ue489\ue28b\ue18d\ue48f늑\ue693\uf395聯ﺙ벛\uf89d즟캡솣蚥펧骩톫", num), A_4), ex);
						}
						num3++;
						if (num3 > 10)
						{
							throw new IOException(string.Format(PdfNamedAction.b("얅\ue987\ue489\ue28b\ue18d\ue48f늑\ue693\uf395聯ﺙ벛\uf89d즟캡솣蚥펧骩톫芭邯펱삳隵ힷ\udcb9\udabb춽ꖿ뛁\ue4c3\uf6c5냇뇉\ufdcb\uf4cd裏\uead1꧓\uf6d5맗볙\ua8db믝鋟싡헣훥죧飩觫髭苯鯱釳藵", num), A_4, A_2), ex);
						}
						Thread.Sleep(250 + num3 * 550);
						goto IL_004F;
					}
					return num2;
				}
			}
			IL_007D:
			if (false)
			{
			}
			return num2;
		}
		}
	}

	// Token: 0x06004F4B RID: 20299 RVA: 0x003FFE30 File Offset: 0x003FEE30
	private static uint ᜀ(Exception A_0)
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
		return (uint)Marshal.GetHRForException(A_0);
	}

	// Token: 0x06004F4C RID: 20300 RVA: 0x003FFE74 File Offset: 0x003FEE74
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1FAC()
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1FAC.ᜀ = Encoding.GetEncoding(PdfNamedAction.b("쒌춎\udc90ꞒꚔꂖ", num));
		spr\u1FAC.ᜁ = Encoding.GetEncoding(PdfNamedAction.b("\ud88c\udb8e힐뺒궔", num));
		spr\u1FAC.ᜂ = new Random();
	}

	// Token: 0x04003967 RID: 14695
	private static readonly Encoding ᜀ;

	// Token: 0x04003968 RID: 14696
	private static readonly Encoding ᜁ;

	// Token: 0x04003969 RID: 14697
	private static readonly Random ᜂ;
}
