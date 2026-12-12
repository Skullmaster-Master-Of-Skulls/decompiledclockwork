using System;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x0200090B RID: 2315
internal class spr\u1DFD
{
	// Token: 0x06004767 RID: 18279 RVA: 0x0038BD64 File Offset: 0x0038AD64
	public static bool ᜂ(string A_0)
	{
		int num = 13;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00A2;
			case 1:
				num2 = 4;
				continue;
			case 2:
				if (0 > A_0.IndexOf(PdfNamedAction.b("\udc8a\ue48c\ue18e\uf690\uf792ﲔ練ﺘ\ue89a", num)))
				{
					num2 = 0;
					continue;
				}
				return true;
			case 4:
				if (0 > A_0.IndexOf(PdfNamedAction.b("\udc8a\ue88c\ued8e\uf590朗ﮔ\uf096\uea98", num)))
				{
					num2 = 5;
					continue;
				}
				return true;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A2;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			}
			if (0 <= A_0.IndexOf(PdfNamedAction.b("\ud88a\uf48c\ue28e\uf390ﲒ璉", num)))
			{
				return true;
			}
			if (true)
			{
			}
			num2 = 1;
		}
		IL_00A2:
		return 0 <= A_0.IndexOf(PdfNamedAction.b("쾊\ue48c\ue18e\uf690\uf192\uf494\ue396\uea98", num));
	}

	// Token: 0x06004768 RID: 18280 RVA: 0x0038BE70 File Offset: 0x0038AE70
	public static string ᜁ(string A_0)
	{
		int num = 0;
		int num2 = 7;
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
					goto IL_0150;
				case 1:
					if (A_0 == PdfNamedAction.b("㍽퍿ꊁ힃\ue385慎\ue389\uea8b", num))
					{
						num2 = 9;
						continue;
					}
					num2 = 2;
					continue;
				case 2:
					if (A_0 == PdfNamedAction.b("㍽퍿ꊁ힃\ue785\ue687黎겋\udd8d\uf58f\ue091ﶓ\uf095", num))
					{
						num2 = 0;
						continue;
					}
					num2 = 8;
					continue;
				case 3:
					goto IL_0113;
				case 4:
					goto IL_007B;
				case 5:
					goto IL_00DF;
				case 6:
					if (A_0 == PdfNamedAction.b("⩽\ued7f\uf181ꒃ풅\ue587\ue489", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_0164;
				case 8:
					if (A_0 == PdfNamedAction.b("㵽\uef7f\uf781\uf683\uef85\ued87\uf889", num))
					{
						num2 = 3;
						continue;
					}
					return A_0;
				case 9:
					goto IL_0190;
				}
				if (A_0 == PdfNamedAction.b("㙽\ue57f\uee81\uf283", num))
				{
					num2 = 4;
					continue;
				}
				num2 = 6;
				continue;
			}
			IL_0164:
			num2 = 1;
		}
		IL_007B:
		return PdfNamedAction.b("㽽\uf27f\ueb81\ue583\uea85", num);
		IL_00DF:
		return PdfNamedAction.b("⩽\ue97f\uef81\ue183\uf585ꢇ쒉\ue98b轢낏삑ﮓﮕ聯\uf499", num);
		IL_0113:
		return PdfNamedAction.b("㵽\uef7f\uf781\uf683\uef85\ued87\uf889겋삍\uf58f\ue591", num);
		IL_0150:
		if (true)
		{
		}
		return PdfNamedAction.b("㍽\ue97f\ue181\uf683\ue985ﮇ\ue589\uea8b揄낏솑\uf593\uf895\ueb97몙쾛ﮝ튟쮡슣", num);
		IL_0190:
		return PdfNamedAction.b("⩽\ue97f\uef81\ue183\uf585ꢇ쒉\ue98b轢낏삑ﮓﮕ聯\uf499", num);
	}

	// Token: 0x06004769 RID: 18281 RVA: 0x0038C024 File Offset: 0x0038B024
	public static char ᜃ(char A_0)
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
			if (spr\u1DFD.ᜂ(A_0))
			{
				return A_0 - '\uf000';
			}
			break;
		}
		if (true)
		{
		}
		return A_0;
	}

	// Token: 0x0600476A RID: 18282 RVA: 0x0038C074 File Offset: 0x0038B074
	public static string ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_003C;
					case 1:
						goto IL_003C;
					case 2:
						goto IL_0057;
					case 3:
					{
						if (num >= A_0.Length)
						{
							num2 = 2;
							continue;
						}
						char c = A_0[num];
						stringBuilder.Append(spr\u1DFD.ᜃ(c));
						num++;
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
							num2 = 1;
							continue;
						}
						break;
					}
					}
					break;
					IL_003C:
					num2 = 3;
				}
			}
			IL_0057:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x0600476B RID: 18283 RVA: 0x0038C138 File Offset: 0x0038B138
	public static bool ᜂ(char A_0)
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
			if (A_0 < '\uf020')
			{
				return false;
			}
			if (true)
			{
			}
			break;
		}
		return A_0 <= '\uf0ff';
	}

	// Token: 0x0600476C RID: 18284 RVA: 0x0038C18C File Offset: 0x0038B18C
	public static bool ᜁ(char A_0)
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
			if (A_0 < ' ')
			{
				return false;
			}
			break;
		}
		return A_0 <= 'ÿ';
	}

	// Token: 0x0600476D RID: 18285 RVA: 0x0038C1DC File Offset: 0x0038B1DC
	public static char ᜀ(char A_0)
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
			if (spr\u1DFD.ᜁ(A_0))
			{
				return A_0 + '\uf000';
			}
			break;
		}
		return A_0;
	}
}
