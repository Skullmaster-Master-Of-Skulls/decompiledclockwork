using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000908 RID: 2312
internal class sprᝅ
{
	// Token: 0x0600474B RID: 18251 RVA: 0x0038A73C File Offset: 0x0038973C
	public static string ᜂ(int A_0)
	{
		int num = 10;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0055:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			num2 = 2;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (sprᝅ.ᜀ(A_0))
				{
					num2 = 3;
					continue;
				}
				goto IL_00DD;
			case 1:
				goto IL_005D;
			case 3:
				goto IL_00C7;
			}
			if (!sprᝅ.ᜁ(A_0))
			{
				goto IL_0055;
			}
			num2 = 0;
		}
		IL_005D:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﶇﺉ\uea8b붍ꊏ톑ﲓ\uf795\uea97", num));
		IL_00C7:
		char c = (char)((A_0 - 65536) / 1024 + 55296);
		char c2 = (char)((A_0 - 65536) % 1024 + 56320);
		return new string(new char[] { c, c2 });
		IL_00DD:
		return new string((char)A_0, 1);
	}

	// Token: 0x0600474C RID: 18252 RVA: 0x0038A830 File Offset: 0x00389830
	public static int ᜀ(char A_0, char A_1)
	{
		int num = 16;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0055:
			num2 = 3;
			break;
		default:
			if (false)
			{
			}
			num2 = 0;
			break;
		}
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 1:
				goto IL_0095;
			case 2:
				if (!sprᝅ.ᜀ(A_1))
				{
					num2 = 1;
					continue;
				}
				goto IL_00AB;
			case 3:
				goto IL_005D;
			}
			if (!sprᝅ.ᜁ(A_0))
			{
				goto IL_0055;
			}
			num2 = 2;
		}
		IL_005D:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue28d\uf58f\uf391\uf093", num));
		IL_0095:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("揄\uf18fﮑ\uf893", num));
		IL_00AB:
		return (int)((A_0 - '\ud800') * 'Ѐ' + (A_1 - '\udc00')) + 65536;
	}

	// Token: 0x0600474D RID: 18253 RVA: 0x0038A904 File Offset: 0x00389904
	public static int ᜁ(string A_0, int A_1)
	{
		int num = 0;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 >= A_0.Length)
				{
					num2 = 7;
					continue;
				}
				num2 = 2;
				continue;
			case 1:
				num2 = 0;
				continue;
			case 2:
				if (!sprᝅ.ᜂ(A_0[A_1]))
				{
					num2 = 8;
					continue;
				}
				goto IL_00E5;
			case 4:
				goto IL_0104;
			case 5:
				if (A_1 >= 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0106;
			case 6:
				goto IL_004C;
			case 7:
				goto IL_0144;
			case 8:
				goto IL_0081;
			case 9:
				if (sprᝅ.ᜀ(A_0, A_1))
				{
					num2 = 4;
					continue;
				}
				goto IL_0146;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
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
				num2 = 5;
				continue;
			}
			IL_00E5:
			num2 = 9;
		}
		IL_004C:
		throw new ArgumentNullException(PdfNamedAction.b("ൽ", num));
		IL_0081:
		return (int)A_0[A_1];
		IL_0104:
		return sprᝅ.ᜀ(A_0[A_1], A_0[A_1 + 1]);
		IL_0106:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\u0e7d\uef7f\uf181\ued83\uf285\ue187\ue589\ue28b", num));
		IL_0144:
		goto IL_0106;
		IL_0146:
		throw new ArgumentException(PdfNamedAction.b("㵽\ue87f\ue381\uf683\ue785\ueb87ﺉ\ue98bﲍ\ue38f늑ﶓ\ue595뢗\uf499\uf39b\uea9d肟쎡蒣킥즧용얫쪭邯솱솳쒵쪷햹\udbbb\udfbd뒿ꟁ\ue4c3뛅꧇ꏉ뻋\ue0cd", num));
	}

	// Token: 0x0600474E RID: 18254 RVA: 0x0038AA6C File Offset: 0x00389A6C
	public static bool ᜀ(string A_0, int A_1)
	{
		int num = 15;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_004C;
			case 1:
				goto IL_00F6;
			case 2:
				goto IL_0136;
			case 3:
				return false;
			case 4:
				if (A_1 >= 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_00F8;
			case 5:
				if (true)
				{
				}
				num2 = 8;
				continue;
			case 7:
				if (sprᝅ.ᜁ(A_0[A_1]))
				{
					num2 = 1;
					continue;
				}
				return false;
			case 8:
				if (A_1 >= A_0.Length)
				{
					num2 = 2;
					continue;
				}
				num2 = 9;
				continue;
			case 9:
				if (A_1 == A_0.Length - 1)
				{
					num2 = 3;
					continue;
				}
				goto IL_00D2;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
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
				num2 = 4;
				continue;
			}
			IL_00D2:
			num2 = 7;
		}
		IL_004C:
		throw new ArgumentNullException(PdfNamedAction.b("ﺌ", num));
		IL_00F6:
		return sprᝅ.ᜀ(A_0[A_1 + 1]);
		IL_00F8:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﶌ\ue08e\ue290朗\ue194ﺖ\uf698\uf59a", num));
		IL_0136:
		goto IL_00F8;
	}

	// Token: 0x0600474F RID: 18255 RVA: 0x0038ABB4 File Offset: 0x00389BB4
	public static bool ᜁ(int A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0076;
				default:
					if (false)
					{
					}
					goto IL_004C;
				}
				break;
			case 1:
				num = 3;
				continue;
			case 2:
				goto IL_0064;
			case 3:
				if (A_0 >= 55296)
				{
					goto IL_0076;
				}
				return true;
			case 4:
				if (A_0 > 57343)
				{
					num = 2;
					continue;
				}
				return false;
			}
			if (A_0 >= 0)
			{
				num = 1;
				continue;
			}
			IL_004C:
			num = 4;
			continue;
			IL_0076:
			if (true)
			{
			}
			num = 0;
		}
		IL_0064:
		return A_0 <= 1114111;
	}

	// Token: 0x06004750 RID: 18256 RVA: 0x0038AC68 File Offset: 0x00389C68
	public static bool ᜀ(int A_0)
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
			if (A_0 < 65536)
			{
				return false;
			}
			break;
		}
		return A_0 <= 1114111;
	}

	// Token: 0x06004751 RID: 18257 RVA: 0x0038ACBC File Offset: 0x00389CBC
	public static bool ᜂ(char A_0)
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
			if (sprᝅ.ᜁ(A_0))
			{
				return true;
			}
			break;
		}
		return sprᝅ.ᜀ(A_0);
	}

	// Token: 0x06004752 RID: 18258 RVA: 0x0038AD0C File Offset: 0x00389D0C
	public static bool ᜁ(char A_0)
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
			if (A_0 < '\ud800')
			{
				return false;
			}
			break;
		}
		if (true)
		{
		}
		return A_0 <= '\udbff';
	}

	// Token: 0x06004753 RID: 18259 RVA: 0x0038AD60 File Offset: 0x00389D60
	public static bool ᜀ(char A_0)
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
			if (A_0 < '\udc00')
			{
				return false;
			}
			break;
		}
		return A_0 <= '\udfff';
	}

	// Token: 0x06004754 RID: 18260 RVA: 0x0038ADB4 File Offset: 0x00389DB4
	public static string ᜀ(int[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 2;
			StringBuilder stringBuilder;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00F5;
				case 1:
					goto IL_00CD;
				case 3:
				{
					if (A_0.Length < 1)
					{
						num = 1;
						continue;
					}
					stringBuilder = new StringBuilder();
					int num2 = 0;
					num = 4;
					continue;
				}
				case 4:
					goto IL_00CF;
				case 5:
				{
					int num2;
					if (num2 >= A_0.Length)
					{
						num = 0;
						continue;
					}
					int num3 = A_0[num2];
					stringBuilder.Append(sprᝅ.ᜂ(num3));
					num2++;
					num = 6;
					continue;
				}
				case 6:
					goto IL_00CF;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						break;
					}
					num = 3;
					continue;
				}
				if (A_0 != null)
				{
					num = 7;
					continue;
				}
				break;
				IL_00CF:
				if (true)
				{
				}
				num = 5;
			}
			IL_00CD:
			goto IL_00F7;
			IL_00F5:
			return stringBuilder.ToString();
			IL_00F7:
			return "";
		}
		}
	}

	// Token: 0x06004755 RID: 18261 RVA: 0x0038AEC4 File Offset: 0x00389EC4
	public static int[] ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 0;
			spr\u2450 spr_u;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 1:
					goto IL_006E;
				case 2:
					try
					{
						num = 2;
						for (;;)
						{
							switch (num)
							{
							case 1:
								num = 4;
								continue;
							case 3:
							{
								if (!enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								int num2 = (int)enumerator.Current;
								spr_u.ᜂ(num2);
								num = 0;
								continue;
							}
							case 4:
								goto IL_00DF;
							}
							IL_00BA:
							num = 3;
							continue;
							goto IL_00BA;
						}
						IL_00DF:
						goto IL_0150;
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
									goto IL_0123;
								case 1:
									disposable.Dispose();
									num = 0;
									continue;
								case 2:
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto IL_0125;
								}
								break;
							}
						}
						IL_0123:
						IL_0125:;
					}
					goto IL_0126;
				}
				IL_0034:
				if (spr\u1CC6.ᜋ(A_0))
				{
					goto IL_0126;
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
					num = 1;
					continue;
				}
				goto IL_0034;
				IL_0126:
				spr_u = new spr\u2450();
				enumerator = new spr\u2333(A_0).ᜂ();
				num = 2;
			}
			IL_006E:
			return new int[0];
			IL_0150:
			return spr_u.ᜌ();
		}
		}
	}

	// Token: 0x06004756 RID: 18262 RVA: 0x0038B038 File Offset: 0x0038A038
	public static string ᜀ(int[] A_0, int A_1, int A_2)
	{
		int num = 15;
		int num2 = 11;
		StringBuilder stringBuilder;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0.Length < 1)
				{
					num2 = 8;
					continue;
				}
				num2 = 2;
				continue;
			case 1:
				num2 = 14;
				continue;
			case 2:
				if (A_1 >= 0)
				{
					num2 = 5;
					continue;
				}
				goto IL_012C;
			case 3:
				goto IL_012A;
			case 4:
				goto IL_00DD;
			case 5:
				num2 = 12;
				continue;
			case 6:
				goto IL_01A6;
			case 7:
				if (A_2 >= A_1)
				{
					num2 = 1;
					continue;
				}
				goto IL_0066;
			case 8:
				goto IL_0093;
			case 9:
				goto IL_0182;
			case 10:
				goto IL_0110;
			case 12:
				if (A_1 >= A_0.Length)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
			case 13:
				goto IL_0110;
			case 14:
			{
				if (A_2 > A_0.Length)
				{
					num2 = 9;
					continue;
				}
				stringBuilder = new StringBuilder();
				int num3 = A_1;
				num2 = 13;
				continue;
			}
			case 15:
			{
				int num3;
				if (num3 >= A_2)
				{
					num2 = 3;
					continue;
				}
				stringBuilder.Append(sprᝅ.ᜂ(A_0[num3]));
				num3++;
				num2 = 10;
				continue;
			}
			}
			if (A_0 != null)
			{
				num2 = 4;
				continue;
			}
			goto IL_0093;
			IL_00DD:
			num2 = 0;
			continue;
			IL_0093:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00DD;
			default:
				goto IL_00A9;
			}
			IL_0110:
			num2 = 15;
		}
		IL_0066:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue88c\ue18e\uf590", num));
		IL_00A9:
		if (true)
		{
		}
		if (false)
		{
		}
		return "";
		IL_012A:
		return stringBuilder.ToString();
		IL_012C:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﺌﮎ\uf090\ue192\ue194", num));
		IL_0182:
		goto IL_0066;
		IL_01A6:
		goto IL_012C;
	}

	// Token: 0x04003301 RID: 13057
	private const int ᜀ = 55296;

	// Token: 0x04003302 RID: 13058
	private const int ᜁ = 56319;

	// Token: 0x04003303 RID: 13059
	private const int ᜂ = 56320;

	// Token: 0x04003304 RID: 13060
	private const int ᜃ = 57343;

	// Token: 0x04003305 RID: 13061
	private const int ᜄ = 65536;

	// Token: 0x04003306 RID: 13062
	private const int ᜅ = 1114111;
}
