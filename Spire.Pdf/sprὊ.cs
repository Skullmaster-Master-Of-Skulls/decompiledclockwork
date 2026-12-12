using System;
using System.Collections;
using System.Diagnostics;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000A11 RID: 2577
[DebuggerStepThrough]
internal class sprὊ
{
	// Token: 0x06004F93 RID: 20371 RVA: 0x004020F4 File Offset: 0x004010F4
	private sprὊ()
	{
	}

	// Token: 0x06004F94 RID: 20372 RVA: 0x00402108 File Offset: 0x00401108
	public static bool ᜁ(char[] A_0, char[] A_1)
	{
		int num = 3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				goto IL_009D;
			case 1:
				return true;
			case 2:
				return false;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008E;
				default:
					if (false)
					{
					}
					goto IL_009D;
				}
				break;
			case 5:
				return false;
			case 6:
				if (A_0[num2] != A_1[num2])
				{
					goto IL_008E;
				}
				if (true)
				{
				}
				num2++;
				num = 4;
				continue;
			case 7:
				if (num2 >= A_0.Length)
				{
					num = 1;
					continue;
				}
				num = 6;
				continue;
			}
			if (A_0.Length != A_1.Length)
			{
				num = 5;
				continue;
			}
			num2 = 0;
			num = 0;
			continue;
			IL_008E:
			num = 2;
			continue;
			IL_009D:
			num = 7;
		}
		return false;
	}

	// Token: 0x06004F95 RID: 20373 RVA: 0x004021E4 File Offset: 0x004011E4
	public static bool ᜂ(byte[] A_0, byte[] A_1)
	{
		int num = 4;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				if (A_0[num2] != A_1[num2])
				{
					goto IL_008E;
				}
				num2++;
				if (true)
				{
				}
				num = 7;
				continue;
			case 1:
				return true;
			case 2:
				if (num2 >= A_0.Length)
				{
					num = 1;
					continue;
				}
				num = 0;
				continue;
			case 3:
				goto IL_009D;
			case 5:
				return false;
			case 6:
				return false;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008E;
				default:
					if (false)
					{
					}
					goto IL_009D;
				}
				break;
			}
			if (A_0.Length != A_1.Length)
			{
				num = 6;
				continue;
			}
			num2 = 0;
			num = 3;
			continue;
			IL_008E:
			num = 5;
			continue;
			IL_009D:
			num = 2;
		}
		return false;
	}

	// Token: 0x06004F96 RID: 20374 RVA: 0x004022C0 File Offset: 0x004012C0
	public static bool ᜀ(int[] A_0, int[] A_1)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00C1;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return true;
				default:
				{
					if (false)
					{
					}
					int num2;
					if (A_0[num2] != A_1[num2])
					{
						num = 7;
						continue;
					}
					num2++;
					num = 12;
					continue;
				}
				}
				break;
			case 2:
				return false;
			case 4:
			{
				if (A_0.Length != A_1.Length)
				{
					num = 8;
					continue;
				}
				int num2 = 0;
				num = 0;
				continue;
			}
			case 5:
			{
				int num2;
				if (num2 >= A_0.Length)
				{
					num = 11;
					continue;
				}
				num = 1;
				continue;
			}
			case 6:
				num = 10;
				continue;
			case 7:
				return false;
			case 8:
				return false;
			case 9:
				return true;
			case 10:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num = 2;
					continue;
				}
				num = 4;
				continue;
			case 11:
				return true;
			case 12:
				goto IL_00C1;
			case 13:
				if (A_0 != null)
				{
					num = 6;
					continue;
				}
				return false;
			}
			if (A_0 == A_1)
			{
				num = 9;
				continue;
			}
			num = 13;
			continue;
			IL_00C1:
			num = 5;
		}
		return true;
	}

	// Token: 0x06004F97 RID: 20375 RVA: 0x0040240C File Offset: 0x0040140C
	public static bool ᜀ(float[] A_0, float[] A_1)
	{
		int num = 2;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				return false;
			case 1:
				if (num2 >= A_0.Length)
				{
					num = 4;
					continue;
				}
				num = 7;
				continue;
			case 3:
				goto IL_0095;
			case 4:
				return true;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0086;
				default:
					if (false)
					{
					}
					goto IL_0095;
				}
				break;
			case 6:
				return false;
			case 7:
				if (A_0[num2] != A_1[num2])
				{
					goto IL_0086;
				}
				num2++;
				num = 5;
				continue;
			}
			if (A_0.Length != A_1.Length)
			{
				num = 6;
				continue;
			}
			if (true)
			{
			}
			num2 = 0;
			num = 3;
			continue;
			IL_0086:
			num = 0;
			continue;
			IL_0095:
			num = 1;
		}
		return false;
	}

	// Token: 0x06004F98 RID: 20376 RVA: 0x004024E8 File Offset: 0x004014E8
	public static string ᜁ(byte[] A_0)
	{
		int num = 4;
		if (A_0 != null)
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
				return sprὊ.ᜀ(A_0, 0, A_0.Length);
			}
		}
		return PdfNamedAction.b("첁\uf183\uea85\ue487", num);
	}

	// Token: 0x06004F99 RID: 20377 RVA: 0x0040254C File Offset: 0x0040154C
	public static string ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 13;
		int num2 = 2;
		StringBuilder stringBuilder;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00DC;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0052;
				}
				break;
			case 3:
				if (A_2 <= 0)
				{
					num2 = 0;
					continue;
				}
				stringBuilder.AppendFormat(PdfNamedAction.b("\uf08a붌떎즐ꆒ\ue894랖", num), A_0[A_1]);
				A_1++;
				A_2--;
				num2 = 4;
				continue;
			case 4:
				goto IL_00C2;
			case 5:
				goto IL_00C2;
			}
			IL_0031:
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			stringBuilder = new StringBuilder();
			num2 = 5;
			continue;
			goto IL_0031;
			IL_00C2:
			num2 = 3;
		}
		IL_0052:
		if (true)
		{
		}
		if (false)
		{
		}
		return PdfNamedAction.b("얊\uf88c\ue38e\ufd90", num);
		IL_00DC:
		return stringBuilder.ToString();
	}

	// Token: 0x06004F9A RID: 20378 RVA: 0x00402640 File Offset: 0x00401640
	public static string ᜀ(float[] A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				IL_0066:
				stringBuilder = new StringBuilder(A_0.Length * 10);
				stringBuilder.Append(PdfNamedAction.b("킊", num));
				bool flag = true;
				int num2 = 0;
				if (true)
				{
				}
				int num3 = 3;
				for (;;)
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
						float num4;
						switch (num3)
						{
						case 0:
							goto IL_00A4;
						case 1:
							if (num2 >= A_0.Length)
							{
								num3 = 6;
								continue;
							}
							num4 = A_0[num2];
							num3 = 2;
							continue;
						case 2:
							if (!flag)
							{
								goto IL_00E5;
							}
							flag = false;
							num3 = 0;
							continue;
						case 3:
							goto IL_00F3;
						case 4:
							goto IL_00F3;
						case 5:
							stringBuilder.Append(PdfNamedAction.b("\ua78a권", num));
							num3 = 7;
							continue;
						case 6:
							goto IL_0112;
						case 7:
							goto IL_00A4;
						}
						goto IL_0066;
						IL_00A4:
						stringBuilder.Append(num4);
						num2++;
						num3 = 4;
						continue;
						IL_00F3:
						num3 = 1;
						continue;
					}
					}
					IL_00E5:
					num3 = 5;
				}
			}
			IL_0112:
			stringBuilder.Append(PdfNamedAction.b("횊", num));
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06004F9B RID: 20379 RVA: 0x004027A4 File Offset: 0x004017A4
	public static int ᜀ(int[] A_0, int A_1, int A_2, int A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num4;
			for (;;)
			{
				num = A_1;
				int num2 = A_1 + A_2 - 1;
				int num3 = 6;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00A7;
					case 1:
						num = num4 + 1;
						num3 = 0;
						continue;
					case 2:
						goto IL_00E7;
					case 3:
					{
						int num5;
						if (num5 < A_3)
						{
							num3 = 1;
							continue;
						}
						goto IL_0058;
					}
					case 4:
						return num4;
					case 5:
					{
						if (num > num2)
						{
							num3 = 2;
							continue;
						}
						num4 = num + num2 >> 1;
						int num5 = A_0[num4];
						num3 = 8;
						continue;
					}
					case 6:
						goto IL_00A7;
					case 7:
						goto IL_00A7;
					case 8:
					{
						int num5;
						if (num5 == A_3)
						{
							num3 = 4;
							continue;
						}
						num3 = 3;
						continue;
					}
					}
					break;
					IL_0058:
					num2 = num4 - 1;
					num3 = 7;
					continue;
					IL_00A7:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						if (false)
						{
						}
						num3 = 5;
						break;
					}
				}
			}
			return num4;
			IL_00E7:
			return ~num;
		}
		}
	}

	// Token: 0x06004F9C RID: 20380 RVA: 0x004028B0 File Offset: 0x004018B0
	public static int ᜀ(byte[] A_0, int A_1, int A_2, byte A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num4;
			for (;;)
			{
				num = A_1;
				int num2 = A_1 + A_2 - 1;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_00E7;
					case 1:
					{
						byte b;
						if (b < A_3)
						{
							num3 = 8;
							continue;
						}
						goto IL_0058;
					}
					case 2:
						goto IL_00AF;
					case 3:
						return num4;
					case 4:
						goto IL_00AF;
					case 5:
						goto IL_00AF;
					case 6:
					{
						if (num > num2)
						{
							num3 = 0;
							continue;
						}
						num4 = num + num2 >> 1;
						byte b = A_0[num4];
						num3 = 7;
						continue;
					}
					case 7:
					{
						byte b;
						if (b == A_3)
						{
							num3 = 3;
							continue;
						}
						num3 = 1;
						continue;
					}
					case 8:
						num = num4 + 1;
						num3 = 5;
						continue;
					}
					break;
					IL_0058:
					num2 = num4 - 1;
					if (true)
					{
					}
					num3 = 2;
					continue;
					IL_00AF:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						if (false)
						{
						}
						num3 = 6;
						break;
					}
				}
			}
			return num4;
			IL_00E7:
			return ~num;
		}
		}
	}

	// Token: 0x06004F9D RID: 20381 RVA: 0x004029BC File Offset: 0x004019BC
	public static int ᜀ(float[] A_0, int A_1, int A_2, float A_3)
	{
		switch (0)
		{
		default:
		{
			int num;
			int num4;
			for (;;)
			{
				num = A_1;
				int num2 = A_1 + A_2 - 1;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						if (num > num2)
						{
							num3 = 3;
							continue;
						}
						num4 = num + num2 >> 1;
						float num5 = A_0[num4];
						num3 = 4;
						continue;
					}
					case 1:
						num = num4 + 1;
						num3 = 7;
						continue;
					case 2:
						goto IL_00A7;
					case 3:
						goto IL_00DF;
					case 4:
					{
						float num5;
						if (num5 == A_3)
						{
							num3 = 6;
							continue;
						}
						num3 = 8;
						continue;
					}
					case 5:
						goto IL_00A7;
					case 6:
						return num4;
					case 7:
						goto IL_00A7;
					case 8:
					{
						float num5;
						if (num5 < A_3)
						{
							num3 = 1;
							continue;
						}
						goto IL_0058;
					}
					}
					break;
					IL_0058:
					num2 = num4 - 1;
					num3 = 5;
					continue;
					IL_00A7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						if (false)
						{
						}
						num3 = 0;
						break;
					}
				}
			}
			return num4;
			IL_00DF:
			if (true)
			{
			}
			return ~num;
		}
		}
	}

	// Token: 0x06004F9E RID: 20382 RVA: 0x00402AC8 File Offset: 0x00401AC8
	public static void ᜀ(byte[] A_0, byte A_1, int A_2, int A_3)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_002C;
				case 1:
					goto IL_002C;
				case 2:
					return;
				case 3:
					if (num < A_3)
					{
						A_0[num + A_2] = A_1;
						num++;
						num2 = 0;
						continue;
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
						num2 = 2;
						continue;
					}
					break;
				}
				break;
				IL_002C:
				num2 = 3;
			}
		}
	}

	// Token: 0x06004F9F RID: 20383 RVA: 0x00402B54 File Offset: 0x00401B54
	public static bool ᜀ(byte[] A_0, byte[] A_1, int A_2)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004C;
					default:
						goto IL_007C;
					}
					break;
				case 1:
					goto IL_0084;
				case 2:
					if (num >= A_2)
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				case 3:
					goto IL_0084;
				case 4:
					return true;
				case 5:
					goto IL_004C;
				}
				break;
				IL_004C:
				if (A_0[num] != A_1[num])
				{
					num2 = 0;
					continue;
				}
				num++;
				if (true)
				{
				}
				num2 = 1;
				continue;
				IL_0084:
				num2 = 2;
			}
		}
		IL_007C:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06004FA0 RID: 20384 RVA: 0x00402C04 File Offset: 0x00401C04
	public static void ᜀ(char[] A_0, char[] A_1)
	{
		int num = 12;
		int num3;
		for (;;)
		{
			int num2 = Math.Min(A_0.Length, A_1.Length);
			num3 = 0;
			int num4 = 2;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_006F;
				case 1:
					if (num3 >= num2)
					{
						num4 = 4;
						continue;
					}
					num4 = 3;
					continue;
				case 2:
					goto IL_011D;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						if (false)
						{
						}
						if (A_0[num3] != A_1[num3])
						{
							num4 = 7;
							continue;
						}
						num3++;
						num4 = 5;
						continue;
					}
					break;
				case 4:
					num4 = 6;
					continue;
				case 5:
					goto IL_011D;
				case 6:
					if (true)
					{
					}
					if (A_0.Length != A_1.Length)
					{
						goto IL_0067;
					}
					return;
				case 7:
					goto IL_00C3;
				}
				break;
				IL_0067:
				num4 = 0;
				continue;
				IL_011D:
				num4 = 1;
			}
		}
		IL_006F:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("쮉ﺋﲍ\uf18f\ueb91뒓歹ﶗ\uf499ﮛ\uea9d좟톡蒣장\udaa7쾩貫쪭\ud9af풱튳펵쪷\udfb9튻쪽謹\ue2c1뿃\uf6c5뗇\ueac9귋ꃍ듏\uf2d1꿓\ue7d5ꗗ\uf4d9", num), A_0.Length, A_1.Length));
		IL_00C3:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("쮉ﺋﲍ\uf18f\ueb91뒓\ue095聯\uf699\ue99bﮝ펟芡얣풥춧誩좫잭횯풱톳쒵\uddb7풹좻麽ꆿ뛁\ue4c3뛅Ꟈ막ꗋ뫍맏뷑뫓\uf6d5\ue8d7ꋙꟛ\ueedd\udadf뫡훣鯥쓧쫩\udceb雭误쏱컳껵쫷蟹탻\udefdヿ稁缃㐅㈇刉㸋猍㸏", num), num3, A_0[num3], A_1[num3]));
	}

	// Token: 0x06004FA1 RID: 20385 RVA: 0x00402D50 File Offset: 0x00401D50
	public static void ᜁ(byte[] A_0, byte[] A_1)
	{
		int num = 19;
		int num3;
		for (;;)
		{
			int num2 = Math.Min(A_0.Length, A_1.Length);
			num3 = 0;
			int num4 = 2;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						if (A_0[num3] != A_1[num3])
						{
							num4 = 5;
							continue;
						}
						num3++;
						num4 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_011D;
				case 2:
					goto IL_011D;
				case 3:
					num4 = 7;
					continue;
				case 4:
					if (num3 >= num2)
					{
						num4 = 3;
						continue;
					}
					num4 = 0;
					continue;
				case 5:
					goto IL_00C3;
				case 6:
					goto IL_006F;
				case 7:
					if (A_0.Length != A_1.Length)
					{
						goto IL_005F;
					}
					return;
				}
				break;
				IL_005F:
				if (true)
				{
				}
				num4 = 6;
				continue;
				IL_011D:
				num4 = 4;
			}
		}
		IL_006F:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("킐\ue192\ue794\uf696\ue098뮚\uf19c爵쾠쒢톤쾦\udaa8讪첬\uddae풰鎲톴\udeb6\udfb8\uddba\ud8bc춾꓀귂뇄ﷆ\ue9c8냊\ufdcc닎\uf1d0닒믔돖律ꃚ\uecdcꋞ쿠", num), A_0.Length, A_1.Length));
		IL_00C3:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("킐\ue192\ue794\uf696\ue098뮚\ueb9cﺞ춠횢삤풦覨쪪\udfac쪮醰ힲ\udcb4톶\udfb8\udeba쾼\udabe꿀럂\ue5c4ꛆ뷈\uebca뷌ꃎꋐ뫒ꇔ뻖뛘뗚\ufddc\uefde駠飢헤\udde6뇨\ud9ea郬쏮퇰쏲跴賶죸쇺ꗼ췾簀⼂┄㜆焈瀊㼌㔎䤐ℒ栔㤖", num), num3, A_0[num3], A_1[num3]));
	}

	// Token: 0x06004FA2 RID: 20386 RVA: 0x00402E9C File Offset: 0x00401E9C
	public static void ᜀ(short[] A_0, short[] A_1)
	{
		int num = 3;
		int num3;
		for (;;)
		{
			int num2 = Math.Min(A_0.Length, A_1.Length);
			num3 = 0;
			int num4 = 0;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_011D;
				case 1:
					goto IL_0067;
				case 2:
					goto IL_00C3;
				case 3:
					num4 = 5;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						if (A_0[num3] != A_1[num3])
						{
							num4 = 2;
							continue;
						}
						num3++;
						num4 = 6;
						continue;
					}
					break;
				case 5:
					if (A_0.Length != A_1.Length)
					{
						goto IL_005F;
					}
					return;
				case 6:
					if (true)
					{
					}
					goto IL_011D;
				case 7:
					if (num3 >= num2)
					{
						num4 = 3;
						continue;
					}
					num4 = 4;
					continue;
				}
				break;
				IL_005F:
				num4 = 1;
				continue;
				IL_011D:
				num4 = 7;
			}
		}
		IL_0067:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("삀\uf182\uf784\ue686\uf088ꮊ\ue18c\uea8eﾐ\uf492\ue194ﾖ\uea98뮚ﲜ\ued9e쒠莢솤캦쾨춪좬\uddae풰\uddb2솴趶馸삺趼슾\ue1c0ꋂꯄꏆ\ue9c8냊ﳌ닎\uffd0", num), A_0.Length, A_1.Length));
		IL_00C3:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("삀\uf182\uf784\ue686\uf088ꮊﮌ\uee8e\ufd90\ue692\uf094\ue496릘漢\uef9c爵膠잢첤솦쾨캪\udfac쪮\udfb0잲閴횶춸鮺춼킾닀ꫂ뇄껆ꛈꗊ\uedccￎ꧐꣒\ue5d4\uedd6臘\ue9daꃜ\uf3de쇠폢鷤鳦\ud8e8퇪뗬\uddee賰\udff2헴쟶臸胺쿼엾夀\u3102砄⤆", num), num3, A_0[num3], A_1[num3]));
	}

	// Token: 0x06004FA3 RID: 20387 RVA: 0x00402FE8 File Offset: 0x00401FE8
	public static void ᜀ(float[] A_0, float[] A_1, float A_2)
	{
		int num = 16;
		int num3;
		for (;;)
		{
			int num2 = Math.Min(A_0.Length, A_1.Length);
			num3 = 0;
			int num4 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num4)
				{
				case 0:
					if (num3 >= num2)
					{
						num4 = 7;
						continue;
					}
					num4 = 6;
					continue;
				case 1:
					goto IL_00C5;
				case 2:
					goto IL_0139;
				case 3:
					goto IL_0139;
				case 4:
					goto IL_006F;
				case 5:
					if (A_0.Length != A_1.Length)
					{
						goto IL_0067;
					}
					return;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0067;
					default:
						if (false)
						{
						}
						if (A_0[num3] - A_1[num3] > A_2)
						{
							num4 = 1;
							continue;
						}
						num3++;
						num4 = 3;
						continue;
					}
					break;
				case 7:
					num4 = 5;
					continue;
				}
				break;
				IL_0067:
				num4 = 4;
				continue;
				IL_0139:
				num4 = 0;
			}
		}
		IL_006F:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("쾍\ue28f\ue091\uf593\uef95뢗\uf699鍊\uf09d잟횡첣향袧쮩\udeab쮭邯횱\uddb3킵\udeb7\udfb9캻\udbbd꺿뛁ﻃ\ue6c5돇韛뇋\ueecd뇏병냓\uf6d5ꏗ\uebd9ꇛ\uf0dd", num), A_0.Length, A_1.Length));
		IL_00C5:
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("쾍\ue28f\ue091\uf593\uef95뢗\uec99ﶛ\uf29d햟잡힣蚥즧\ud8a9즫躭풯\udbb1튳킵\uddb7좹\ud9bb킽뒿\ue2c1ꗃ닅\ue8c7뫉ꏋ뷍맏ꛑ뷓맕뛗龎ꟛ\ueedd鷟\ud8e1쓣鷥\ud9e7韩쳫飭華\udcf1퓳践쫷蟹\udcfb觽槿瘁氃★氇漉怋稍焏㈑漓┕攗㐙", num), new object[]
		{
			num3,
			A_0[num3],
			A_1[num3],
			A_2
		}));
	}

	// Token: 0x06004FA4 RID: 20388 RVA: 0x00403150 File Offset: 0x00402150
	public static void ᜀ(byte[] A_0, byte[] A_1)
	{
		int num = 5;
		int num2 = 4;
		for (;;)
		{
			int num3;
			switch (num2)
			{
			case 0:
			{
				if (true)
				{
				}
				if (num3 >= A_0.Length)
				{
					num2 = 1;
					continue;
				}
				byte b = A_0[num3];
				byte b2 = A_1[num3];
				num3++;
				num2 = 5;
				continue;
			}
			case 1:
				return;
			case 2:
				goto IL_00B4;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005B;
				default:
					goto IL_0085;
				}
				break;
			case 5:
				goto IL_00B4;
			}
			if (A_0.Length != A_1.Length)
			{
				num2 = 3;
				continue;
			}
			num3 = 0;
			IL_005B:
			num2 = 2;
			continue;
			IL_00B4:
			num2 = 0;
		}
		IL_0085:
		if (false)
		{
		}
		throw new InvalidOperationException(string.Format(PdfNamedAction.b("슂\uf784\uf586\ue888\uf28a권\ue38e\uf490ﶒ\uf294\ue396\uf198\ue89a붜ﺞ펠욢薤쎦삨춪쮬쪮쎰횲\udbb4쎶莸鮺욼达변\ue3c2꓄꧆귈\uebca뛌ﻎ곐\ufdd2", num), A_0.Length, A_1.Length));
	}

	// Token: 0x06004FA5 RID: 20389 RVA: 0x0040323C File Offset: 0x0040223C
	public static byte[] ᜀ(byte[] A_0, int A_1)
	{
		byte[] array;
		for (;;)
		{
			array = new byte[A_1];
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005F;
				case 1:
					goto IL_006E;
				case 2:
					if (true)
					{
					}
					if (A_1 <= A_0.Length)
					{
						goto IL_0070;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005F;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				break;
				IL_005F:
				A_1 = A_0.Length;
				num = 1;
			}
		}
		IL_006E:
		IL_0070:
		Array.Copy(A_0, array, A_1);
		return array;
	}

	// Token: 0x06004FA6 RID: 20390 RVA: 0x004032C4 File Offset: 0x004022C4
	public static int[] ᜀ(ArrayList A_0)
	{
		int[] array;
		for (;;)
		{
			array = new int[A_0.Count];
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0030;
				case 1:
					if (num < array.Length)
					{
						array[num] = (int)A_0[num];
						num++;
						num2 = 2;
						continue;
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
						num2 = 3;
						continue;
					}
					break;
				case 2:
					goto IL_0030;
				case 3:
					goto IL_0062;
				}
				break;
				IL_0030:
				num2 = 1;
			}
		}
		IL_0062:
		if (true)
		{
		}
		return array;
	}

	// Token: 0x06004FA7 RID: 20391 RVA: 0x00403368 File Offset: 0x00402368
	public static bool ᜀ(byte[] A_0)
	{
		while (A_0 == null)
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
				return false;
			}
		}
		if (true)
		{
		}
		return A_0.Length > 0;
	}

	// Token: 0x06004FA8 RID: 20392 RVA: 0x004033B0 File Offset: 0x004023B0
	public static bool ᜁ(string[] A_0)
	{
		while (A_0 == null)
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
				return false;
			}
		}
		return A_0.Length > 0;
	}

	// Token: 0x06004FA9 RID: 20393 RVA: 0x004033F8 File Offset: 0x004023F8
	public static string ᜀ(string[] A_0)
	{
		while (sprὊ.ᜁ(A_0))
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
				return string.Join("", A_0);
			}
		}
		return "";
	}

	// Token: 0x06004FAA RID: 20394 RVA: 0x00403450 File Offset: 0x00402450
	// Note: this type is marked as 'beforefieldinit'.
	static sprὊ()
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
		sprὊ.ᜀ = new byte[0];
	}

	// Token: 0x0400397B RID: 14715
	public static readonly byte[] ᜀ;
}
