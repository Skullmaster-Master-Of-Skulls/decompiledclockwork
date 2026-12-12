using System;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields;

// Token: 0x0200024E RID: 590
internal class spr\u1AB5
{
	// Token: 0x06001DBC RID: 7612 RVA: 0x001D6400 File Offset: 0x001D5400
	internal static bool ᜀ(Regex A_0)
	{
		int num = 5;
		string text = A_0.ToString();
		if (text.Length != 0)
		{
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
					goto IL_0042;
				}
			}
			IL_0042:
			if (false)
			{
			}
			return text == ClipboardData.b("䍪剬卮䱰\u2d72ॴ⭶\u2e78ݺⅼ\u0b7e\ua880ꮂ몄몆궈\uf78a톌\ud88e\ued90쾒\ue194뺖", num);
		}
		return true;
	}

	// Token: 0x06001DBD RID: 7613 RVA: 0x001D646C File Offset: 0x001D546C
	internal static Regex ᜀ(string A_0, bool A_1, bool A_2)
	{
		int num = 3;
		for (;;)
		{
			IL_0021:
			A_0 = Regex.Escape(A_0);
			for (;;)
			{
				IL_0029:
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A8;
					case 1:
						if (A_2)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						goto IL_0093;
					case 2:
						goto IL_0093;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0029;
						default:
							if (false)
							{
							}
							A_0 = ClipboardData.b("䅨呪公剮⽰\u0f72⥴⁶ո❺ॼ噾", num) + A_0 + ClipboardData.b("䅨呪偬䭮൰⽲≴୶╸\u0f7a呼", num);
							num2 = 2;
							continue;
						}
						break;
					}
					goto IL_0021;
					IL_0093:
					num2 = 0;
				}
			}
		}
		IL_00A8:
		return new Regex(A_0, A_1 ? RegexOptions.None : RegexOptions.IgnoreCase);
	}

	// Token: 0x06001DBE RID: 7614 RVA: 0x001D6534 File Offset: 0x001D5534
	internal static int ᜀ(Paragraph A_0, int A_1, out TextRange A_2)
	{
		int num;
		for (;;)
		{
			A_2 = null;
			num = 0;
			int num2 = 0;
			int count = A_0.Items.Count;
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					num3 = 3;
					continue;
				case 1:
					return num;
				case 2:
					goto IL_0097;
				case 3:
					if (A_2.StartPos + A_2.TextLength >= A_1)
					{
						if (true)
						{
						}
						num3 = 7;
						continue;
					}
					goto IL_0049;
				case 4:
					return num;
				case 5:
					goto IL_0097;
				case 6:
					if (A_2 != null)
					{
						num3 = 0;
						continue;
					}
					goto IL_0049;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0049;
					default:
						if (false)
						{
						}
						num = num2;
						num3 = 4;
						continue;
					}
					break;
				case 8:
					if (num2 >= count)
					{
						num3 = 1;
						continue;
					}
					A_2 = A_0[num2] as TextRange;
					num3 = 6;
					continue;
				}
				break;
				IL_0049:
				num2++;
				num3 = 5;
				continue;
				IL_0097:
				num3 = 8;
			}
		}
		return num;
	}

	// Token: 0x04001F76 RID: 8054
	internal const string ᜀ = "(?<=^|\\W|\\t)";

	// Token: 0x04001F77 RID: 8055
	internal const string ᜁ = "(?=$|\\W|\\t)";

	// Token: 0x04001F78 RID: 8056
	internal const string ᜂ = "(?<=^|\\W|\\t)(?=$|\\W|\\t)";
}
