using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x02000C92 RID: 3218
internal class spr\u24C5
{
	// Token: 0x06006419 RID: 25625 RVA: 0x004F6150 File Offset: 0x004F5150
	public spr\u24C5()
	{
	}

	// Token: 0x0600641A RID: 25626 RVA: 0x004F6164 File Offset: 0x004F5164
	public spr\u24C5(spr\u23E2 A_0)
	{
		this.ᜃ = A_0 as spr\u1C3E;
	}

	// Token: 0x0600641B RID: 25627 RVA: 0x004F6184 File Offset: 0x004F5184
	public string ᜄ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				for (;;)
				{
					this.ᜁ = this.ᜃ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0062;
					}
				}
				IL_0062:
				if (false)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_0070;
			}
			if (true)
			{
			}
			if (this.ᜁ != null)
			{
				break;
			}
			num = 0;
		}
		IL_0070:
		return this.ᜁ;
	}

	// Token: 0x0600641C RID: 25628 RVA: 0x004F620C File Offset: 0x004F520C
	public FontStyle ᜉ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0070;
			case 2:
				for (;;)
				{
					this.ᜂ = this.ᜂ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0062;
					}
				}
				IL_0062:
				if (false)
				{
				}
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜂ != FontStyle.Regular)
			{
				break;
			}
			num = 2;
		}
		IL_0070:
		return this.ᜂ;
	}

	// Token: 0x0600641D RID: 25629 RVA: 0x004F6294 File Offset: 0x004F5294
	internal Dictionary<double, string> ᜈ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_004E;
			case 2:
				goto IL_0038;
			}
			if (this.ᜄ == null)
			{
				num = 2;
				continue;
			}
			goto IL_004E;
			IL_0038:
			this.ᜄ = this.ᜁ();
			num = 1;
			continue;
			IL_004E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0038;
			default:
				goto IL_0064;
			}
		}
		IL_0064:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜄ;
	}

	// Token: 0x0600641E RID: 25630 RVA: 0x004F631C File Offset: 0x004F531C
	internal void ᜀ(Dictionary<double, string> A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x0600641F RID: 25631 RVA: 0x004F6360 File Offset: 0x004F5360
	internal Dictionary<string, string> ᜇ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0038;
			case 1:
				if (true)
				{
				}
				goto IL_0056;
			}
			if (this.ᜅ == null)
			{
				num = 0;
				continue;
			}
			goto IL_0056;
			IL_0038:
			this.ᜅ = this.ᜀ();
			num = 1;
			continue;
			IL_0056:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0038;
			default:
				goto IL_006C;
			}
		}
		IL_006C:
		if (false)
		{
		}
		return this.ᜅ;
	}

	// Token: 0x06006420 RID: 25632 RVA: 0x004F63E8 File Offset: 0x004F53E8
	internal void ᜀ(Dictionary<string, string> A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06006421 RID: 25633 RVA: 0x004F642C File Offset: 0x004F542C
	internal spr\u1C3E ᜆ()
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
		return this.ᜃ;
	}

	// Token: 0x06006422 RID: 25634 RVA: 0x004F6470 File Offset: 0x004F5470
	public string ᜉ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				string text2 = A_0;
				char c = text2[0];
				int num2 = 3;
				for (;;)
				{
					int num3;
					int num4;
					string text6;
					switch (num2)
					{
					case 0:
						goto IL_0556;
					case 1:
					{
						List<byte> list;
						text = Encoding.BigEndianUnicode.GetString(list.ToArray());
						num2 = 4;
						continue;
					}
					case 2:
						num2 = 18;
						continue;
					case 3:
						if (c != '(')
						{
							num2 = 28;
							continue;
						}
						text2 = text2.Substring(1, text2.Length - 2);
						text = this.ᜇ(text2);
						num2 = 43;
						continue;
					case 4:
						return text;
					case 5:
						num2 = 37;
						continue;
					case 6:
						if (this.ᜈ().Count == 0)
						{
							num2 = 5;
							continue;
						}
						return text;
					case 7:
						goto IL_0433;
					case 8:
						if (true)
						{
						}
						goto IL_0592;
					case 9:
					{
						bool flag = true;
						num2 = 27;
						continue;
					}
					case 10:
						goto IL_05F5;
					case 11:
						if (this.ᜇ() != null)
						{
							num2 = 29;
							continue;
						}
						goto IL_0433;
					case 12:
						num2 = 44;
						continue;
					case 13:
						if (text2[num3 - 1] != '\\')
						{
							num2 = 26;
							continue;
						}
						goto IL_03DC;
					case 14:
						if (num4 < 0)
						{
							num2 = 23;
							continue;
						}
						num2 = 45;
						continue;
					case 15:
					{
						int num5;
						string text3;
						if (num5 >= text3.Length)
						{
							num2 = 1;
							continue;
						}
						char c2 = text3[num5];
						List<byte> list;
						list.Add((byte)c2);
						num5++;
						num2 = 22;
						continue;
					}
					case 16:
						if ((this.ᜃ.ᜈ(PdfNamedAction.b("좌\ue18e\uf290ﲒ\uf194ﺖ\uf798ﲚ", num)) as spr\u2017).ᜅ() == PdfNamedAction.b("쒌\ueb8e\uf490ﶒ\ue194ﺖ\ued98\ue29a난힞", num))
						{
							num2 = 34;
							continue;
						}
						return text;
					case 17:
						if (num4 >= 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_05F5;
					case 18:
						goto IL_05F5;
					case 19:
						if (this.ᜈ().Count > 0)
						{
							num2 = 31;
							continue;
						}
						goto IL_0210;
					case 20:
						goto IL_0592;
					case 21:
					{
						if (c != '<')
						{
							num2 = 12;
							continue;
						}
						string text4 = text2.Substring(1, text2.Length - 2);
						text = this.ᜆ(text4);
						num2 = 10;
						continue;
					}
					case 22:
						goto IL_06A6;
					case 23:
						num4 = text2.IndexOf('<');
						num3 = text2.IndexOf('>');
						num2 = 17;
						continue;
					case 24:
					{
						if (text2.Length <= 0)
						{
							num2 = 2;
							continue;
						}
						bool flag = false;
						num4 = text2.IndexOf('(');
						num3 = text2.IndexOf(')');
						num2 = 14;
						continue;
					}
					case 25:
						num2 = 48;
						continue;
					case 26:
						goto IL_0315;
					case 27:
						goto IL_0315;
					case 28:
						num2 = 21;
						continue;
					case 29:
						num2 = 49;
						continue;
					case 30:
						num2 = 19;
						continue;
					case 31:
						text = this.ᜄ(text);
						num2 = 39;
						continue;
					case 32:
						if (this.ᜃ.ᜆ(PdfNamedAction.b("좌\ue18e\uf290ﲒ\uf194ﺖ\uf798ﲚ", num)))
						{
							num2 = 46;
							continue;
						}
						return text;
					case 33:
						num2 = 53;
						continue;
					case 34:
					{
						string text5 = this.ᜂ(text);
						List<byte> list = new List<byte>();
						string text3 = text5;
						int num5 = 0;
						num2 = 51;
						continue;
					}
					case 35:
						text += this.ᜆ(text6);
						num2 = 20;
						continue;
					case 36:
						text = this.ᜃ(text);
						num2 = 7;
						continue;
					case 37:
						if (this.ᜇ().Count != 0)
						{
							return text;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03DC;
						default:
							if (false)
							{
							}
							num2 = 25;
							continue;
						}
						break;
					case 38:
						if (this.ᜈ() != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_0210;
					case 39:
						goto IL_0433;
					case 40:
						num2 = 55;
						continue;
					case 41:
					{
						bool flag;
						if (flag)
						{
							num2 = 35;
							continue;
						}
						text += this.ᜇ(text6);
						num2 = 8;
						continue;
					}
					case 42:
						num3 = text2.IndexOf(')', num3 + 1);
						num2 = 0;
						continue;
					case 43:
						goto IL_05F5;
					case 44:
						if (c != '[')
						{
							num2 = 40;
							continue;
						}
						text2 = text2.Substring(1, text2.Length - 2);
						num2 = 47;
						continue;
					case 45:
						if (num3 > 0)
						{
							num2 = 33;
							continue;
						}
						goto IL_0315;
					case 46:
						num2 = 6;
						continue;
					case 47:
						goto IL_061D;
					case 48:
						if (this.ᜃ.ᜈ(PdfNamedAction.b("좌\ue18e\uf290ﲒ\uf194ﺖ\uf798ﲚ", num)) is spr\u2017)
						{
							num2 = 52;
							continue;
						}
						return text;
					case 49:
						if (this.ᜇ().Count > 0)
						{
							num2 = 36;
							continue;
						}
						goto IL_0433;
					case 50:
						if (text2.IndexOf(')', num3 + 1) >= 0)
						{
							num2 = 42;
							continue;
						}
						goto IL_0315;
					case 51:
						goto IL_06A6;
					case 52:
						num2 = 16;
						continue;
					case 53:
						goto IL_0556;
					case 54:
						goto IL_061D;
					case 55:
						goto IL_05F5;
					}
					break;
					IL_0210:
					num2 = 11;
					continue;
					IL_0315:
					text6 = text2.Substring(num4 + 1, num3 - num4 - 1);
					num2 = 41;
					continue;
					IL_03DC:
					num2 = 50;
					continue;
					IL_0433:
					num2 = 32;
					continue;
					IL_0556:
					num2 = 13;
					continue;
					IL_0592:
					text2 = text2.Substring(num3 + 1, text2.Length - num3 - 1);
					num2 = 54;
					continue;
					IL_05F5:
					num2 = 38;
					continue;
					IL_061D:
					num2 = 24;
					continue;
					IL_06A6:
					num2 = 15;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06006423 RID: 25635 RVA: 0x004F6B60 File Offset: 0x004F5B60
	public string ᜀ(string A_0, Dictionary<double, string> A_1, Dictionary<string, string> A_2)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00B1:
			num = 6;
			break;
		default:
			if (false)
			{
			}
			num = 7;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 5;
				continue;
			case 1:
				goto IL_00D6;
			case 2:
				goto IL_0097;
			case 3:
				goto IL_00EA;
			case 4:
				goto IL_00E8;
			case 5:
				if (this.ᜇ().Count == 0)
				{
					num = 1;
					continue;
				}
				goto IL_00FE;
			case 6:
				if (this.ᜈ().Count == 0)
				{
					num = 3;
					continue;
				}
				goto IL_0097;
			case 8:
				if (this.ᜇ() != null)
				{
					num = 0;
					continue;
				}
				goto IL_00D6;
			case 9:
				goto IL_0076;
			}
			if (true)
			{
			}
			if (this.ᜈ() != null)
			{
				num = 9;
				continue;
			}
			goto IL_00EA;
			IL_0097:
			num = 8;
			continue;
			IL_00D6:
			this.ᜀ(A_2);
			num = 4;
			continue;
			IL_00EA:
			this.ᜀ(A_1);
			num = 2;
		}
		IL_0076:
		goto IL_00B1;
		IL_00E8:
		IL_00FE:
		return this.ᜉ(A_0);
	}

	// Token: 0x06006424 RID: 25636 RVA: 0x004F6C74 File Offset: 0x004F5C74
	public List<string> ᜈ(string A_0)
	{
		int num = 17;
		List<string> list3;
		try
		{
			switch (0)
			{
			default:
				for (;;)
				{
					string text = string.Empty;
					string text2 = A_0;
					List<string> list = new List<string>();
					char c = text2[0];
					int num2 = 5;
					for (;;)
					{
						int num3;
						string text4;
						string text3;
						int num5;
						switch (num2)
						{
						case 0:
							if (num3 < 0)
							{
								num2 = 47;
								continue;
							}
							goto IL_0424;
						case 1:
							num2 = 53;
							continue;
						case 2:
							goto IL_0875;
						case 3:
							text3 = this.ᜆ(text4);
							text += text3;
							num2 = 16;
							continue;
						case 4:
							goto IL_0600;
						case 5:
							if (c != '(')
							{
								num2 = 44;
								continue;
							}
							text2 = text2.Substring(1, text2.Length - 2);
							text = this.ᜇ(text2);
							num2 = 30;
							continue;
						case 6:
							goto IL_0600;
						case 7:
							goto IL_04D9;
						case 8:
							if (text2[num3 - 1] != '\\')
							{
								num2 = 65;
								continue;
							}
							num2 = 52;
							continue;
						case 9:
							goto IL_02DC;
						case 10:
							goto IL_0354;
						case 11:
							num2 = 56;
							continue;
						case 12:
							goto IL_01A4;
						case 13:
						{
							if (c != '<')
							{
								num2 = 39;
								continue;
							}
							string text5 = text2.Substring(1, text2.Length - 2);
							text = this.ᜆ(text5);
							num2 = 69;
							continue;
						}
						case 14:
							goto IL_0600;
						case 15:
							goto IL_04D9;
						case 16:
							goto IL_0463;
						case 17:
							if (this.ᜈ() != null)
							{
								num2 = 21;
								continue;
							}
							goto IL_040B;
						case 18:
							if (this.ᜃ.ᜈ(PdfNamedAction.b("쪎ﾐ\uf092杖\uf396\uf098\uf59a煮", num)) is spr\u2017)
							{
								num2 = 38;
								continue;
							}
							goto IL_02DC;
						case 19:
							text = this.ᜃ(text);
							num2 = 2;
							continue;
						case 20:
						{
							int num4;
							string text6;
							if (num4 >= text6.Length)
							{
								num2 = 48;
								continue;
							}
							char c2 = text6[num4];
							List<byte> list2;
							list2.Add((byte)c2);
							num4++;
							num2 = 33;
							continue;
						}
						case 21:
							num2 = 26;
							continue;
						case 22:
							num2 = 18;
							continue;
						case 23:
						{
							if (text2.Length <= 0)
							{
								num2 = 31;
								continue;
							}
							bool flag = false;
							num5 = text2.IndexOf('(');
							num3 = text2.IndexOf(')');
							num2 = 35;
							continue;
						}
						case 24:
							text = this.ᜄ(text);
							num2 = 61;
							continue;
						case 25:
							text3 = text2;
							list.Add(text3);
							num2 = 28;
							continue;
						case 26:
							if (this.ᜈ().Count > 0)
							{
								num2 = 59;
								continue;
							}
							goto IL_040B;
						case 27:
							if (num5 >= 0)
							{
								num2 = 51;
								continue;
							}
							goto IL_02DC;
						case 28:
							goto IL_02DC;
						case 29:
							if (c != '[')
							{
								num2 = 67;
								continue;
							}
							text2 = text2.Substring(1, text2.Length - 2);
							num2 = 15;
							continue;
						case 30:
							if (this.ᜃ.ᜆ(PdfNamedAction.b("쪎ﾐ\uf092杖\uf396\uf098\uf59a煮", num)))
							{
								num2 = 22;
								continue;
							}
							goto IL_02DC;
						case 31:
							num2 = 64;
							continue;
						case 32:
							if (this.ᜇ().Count > 0)
							{
								num2 = 45;
								continue;
							}
							goto IL_017C;
						case 33:
							goto IL_0354;
						case 34:
							if (text2.Length > 0)
							{
								num2 = 25;
								continue;
							}
							goto IL_0424;
						case 35:
							if (num5 < 0)
							{
								num2 = 49;
								continue;
							}
							goto IL_048B;
						case 36:
							if (this.ᜈ().Count > 0)
							{
								num2 = 24;
								continue;
							}
							goto IL_0875;
						case 37:
						{
							bool flag;
							if (flag)
							{
								num2 = 3;
								continue;
							}
							text3 = this.ᜇ(text4);
							text += text3;
							num2 = 43;
							continue;
						}
						case 38:
							num2 = 62;
							continue;
						case 39:
							num2 = 29;
							continue;
						case 40:
							if (this.ᜇ() != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0671;
						case 41:
							goto IL_0643;
						case 42:
							if (num3 > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_05C3;
						case 43:
							goto IL_0463;
						case 44:
							num2 = 13;
							continue;
						case 45:
							text3 = this.ᜃ(text3);
							num2 = 4;
							continue;
						case 46:
							goto IL_02DC;
						case 47:
							num2 = 34;
							continue;
						case 48:
						{
							List<byte> list2;
							text = Encoding.BigEndianUnicode.GetString(list2.ToArray());
							num2 = 9;
							continue;
						}
						case 49:
							num5 = text2.IndexOf('<');
							num3 = text2.IndexOf('>');
							num2 = 27;
							continue;
						case 50:
							goto IL_048B;
						case 51:
						{
							bool flag = true;
							num2 = 50;
							continue;
						}
						case 52:
							if (text2.IndexOf(')', num3 + 1) >= 0)
							{
								num2 = 68;
								continue;
							}
							goto IL_05C3;
						case 53:
							goto IL_0643;
						case 54:
						{
							string text7 = this.ᜂ(text);
							List<byte> list2 = new List<byte>();
							string text6 = text7;
							int num4 = 0;
							num2 = 10;
							continue;
						}
						case 55:
							if (this.ᜇ() != null)
							{
								num2 = 66;
								continue;
							}
							goto IL_017C;
						case 56:
							if (this.ᜇ().Count > 0)
							{
								num2 = 19;
								continue;
							}
							goto IL_0671;
						case 57:
							goto IL_0884;
						case 58:
							num2 = 36;
							continue;
						case 59:
							text3 = this.ᜄ(text3);
							num2 = 14;
							continue;
						case 60:
							if (this.ᜈ() != null)
							{
								num2 = 58;
								continue;
							}
							goto IL_0875;
						case 61:
							goto IL_0875;
						case 62:
							if ((this.ᜃ.ᜈ(PdfNamedAction.b("쪎ﾐ\uf092杖\uf396\uf098\uf59a煮", num)) as spr\u2017).ᜅ() == PdfNamedAction.b("욎\uf590\uf692ﮔ\ue396\uf098\uef9a\ue49c늞\ue9a0", num))
							{
								num2 = 54;
								continue;
							}
							goto IL_02DC;
						case 63:
							text3 = text2.Substring(0, num5);
							list.Add(text3);
							num2 = 12;
							continue;
						case 64:
							goto IL_02DC;
						case 65:
							goto IL_05C3;
						case 66:
							num2 = 32;
							continue;
						case 67:
							num2 = 46;
							continue;
						case 68:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0354;
							default:
								if (false)
								{
								}
								num3 = text2.IndexOf(')', num3 + 1);
								num2 = 41;
								continue;
							}
							break;
						case 69:
							goto IL_02DC;
						case 70:
							if (num5 != 0)
							{
								num2 = 63;
								continue;
							}
							goto IL_01A4;
						}
						break;
						IL_017C:
						num2 = 17;
						continue;
						IL_01A4:
						text4 = text2.Substring(num5 + 1, num3 - num5 - 1);
						num2 = 37;
						continue;
						IL_02DC:
						num2 = 40;
						continue;
						IL_0354:
						num2 = 20;
						continue;
						IL_040B:
						text3 = this.ᜂ(text3);
						num2 = 6;
						continue;
						IL_0424:
						num2 = 42;
						continue;
						IL_0463:
						num2 = 55;
						continue;
						IL_048B:
						num2 = 0;
						continue;
						IL_04D9:
						num2 = 23;
						continue;
						IL_05C3:
						num2 = 70;
						continue;
						IL_0600:
						text3 += PdfNamedAction.b("ﲎ", num);
						list.Add(text3);
						text2 = text2.Substring(num3 + 1, text2.Length - num3 - 1);
						num2 = 7;
						continue;
						IL_0643:
						num2 = 8;
						continue;
						IL_0671:
						num2 = 60;
						continue;
						IL_0875:
						list3 = list;
						num2 = 57;
					}
				}
				IL_0884:
				break;
			}
		}
		catch (Exception)
		{
			list3 = null;
		}
		if (true)
		{
		}
		return list3;
	}

	// Token: 0x06006425 RID: 25637 RVA: 0x004F7540 File Offset: 0x004F6540
	private string ᜇ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = A_0;
				this.ᜈ();
				int num2 = -1;
				int num3 = 3;
				int num4 = 11;
				for (;;)
				{
					string text2;
					int num5;
					int num6;
					switch (num4)
					{
					case 0:
					{
						num5 = (int)Convert.ToUInt64(text2, 8);
						char c = (char)num5;
						num4 = 3;
						continue;
					}
					case 1:
						if (num2 >= 0)
						{
							num4 = 22;
							continue;
						}
						return text;
					case 2:
						if (num6 > num2 + num3)
						{
							num4 = 27;
							continue;
						}
						num4 = 9;
						continue;
					case 3:
						if (this.ᜈ() != null)
						{
							num4 = 28;
							continue;
						}
						goto IL_04A2;
					case 4:
					{
						char c;
						string text3 = this.ᜃ(c.ToString());
						text = text.Remove(num2, num3 + 1);
						text = text.Insert(num2, text3);
						num4 = 24;
						continue;
					}
					case 5:
						num4 = 13;
						continue;
					case 6:
						goto IL_0112;
					case 7:
						if (text.IndexOf('\\', num2 + 1) >= 0)
						{
							num4 = 8;
							continue;
						}
						num2 = text.IndexOf('\0', num2 + 1);
						num4 = 1;
						continue;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02FD;
						default:
							if (false)
							{
							}
							num2 = text.IndexOf('\\', num2 + 1);
							num4 = 32;
							continue;
						}
						break;
					case 9:
						if (num6 < text.Length)
						{
							num4 = 30;
							continue;
						}
						text2 = string.Empty;
						num4 = 17;
						continue;
					case 10:
						goto IL_0139;
					case 11:
						if (true)
						{
						}
						goto IL_01DB;
					case 12:
						if (!text.Contains(PdfNamedAction.b("톌", num)))
						{
							num4 = 35;
							continue;
						}
						goto IL_02FD;
					case 13:
						if (this.ᜇ().Count > 0)
						{
							num4 = 4;
							continue;
						}
						goto IL_0252;
					case 14:
						if (!text.Contains(PdfNamedAction.b("趌", num)))
						{
							num4 = 29;
							continue;
						}
						goto IL_02FD;
					case 15:
					{
						char c2;
						int num7;
						if (int.TryParse(c2.ToString(), out num7))
						{
							num4 = 36;
							continue;
						}
						text2 = string.Empty;
						num4 = 16;
						continue;
					}
					case 16:
						goto IL_043C;
					case 17:
						goto IL_0211;
					case 18:
						text2 += text[num6];
						num4 = 34;
						continue;
					case 19:
						if (text2 != string.Empty)
						{
							num4 = 0;
							continue;
						}
						goto IL_01DB;
					case 20:
						if (this.ᜈ().Count > 0)
						{
							num4 = 21;
							continue;
						}
						goto IL_04A2;
					case 21:
					{
						char c;
						string text4 = this.ᜄ(c.ToString());
						text = text.Remove(num2, num3 + 1);
						text = text.Insert(num2, text4);
						num4 = 25;
						continue;
					}
					case 22:
						num3 = 2;
						num4 = 10;
						continue;
					case 23:
					{
						int num7;
						if (num7 < 8)
						{
							num4 = 18;
							continue;
						}
						goto IL_0211;
					}
					case 24:
						goto IL_01DB;
					case 25:
						goto IL_01DB;
					case 26:
						if (this.ᜇ() != null)
						{
							num4 = 5;
							continue;
						}
						goto IL_0252;
					case 27:
						goto IL_043C;
					case 28:
						num4 = 20;
						continue;
					case 29:
						return text;
					case 30:
					{
						int num7 = 0;
						char c3 = text[num6];
						char c2 = text[num6];
						num4 = 15;
						continue;
					}
					case 31:
						goto IL_0112;
					case 32:
						goto IL_0139;
					case 33:
						goto IL_01DB;
					case 34:
						goto IL_0211;
					case 35:
						num4 = 14;
						continue;
					case 36:
						num4 = 23;
						continue;
					}
					break;
					IL_0112:
					num4 = 2;
					continue;
					IL_0139:
					num6 = num2 + 1;
					num4 = 31;
					continue;
					IL_01DB:
					num4 = 12;
					continue;
					IL_0211:
					num6++;
					num4 = 6;
					continue;
					IL_0252:
					Encoding encoding = Encoding.GetEncoding(1252);
					string @string = encoding.GetString(new byte[] { Convert.ToByte(num5) });
					text = text.Remove(num2, num3 + 1);
					text = text.Insert(num2, @string);
					num4 = 33;
					continue;
					IL_02FD:
					text2 = string.Empty;
					num4 = 7;
					continue;
					IL_043C:
					num4 = 19;
					continue;
					IL_04A2:
					num4 = 26;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06006426 RID: 25638 RVA: 0x004F7A24 File Offset: 0x004F6A24
	private string ᜆ(string A_0)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num2 = 4;
				A_0 = this.ᜁ(A_0);
				string text2 = A_0;
				string text3 = text;
				string text4 = null;
				int num3 = 1;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_0194;
					case 1:
						goto IL_00AE;
					case 2:
						goto IL_01E6;
					case 3:
						if (!text4.Contains(PdfNamedAction.b("䁾", num)))
						{
							num3 = 8;
							continue;
						}
						goto IL_00EC;
					case 4:
						num2 = 2;
						num3 = 0;
						continue;
					case 5:
						goto IL_00EC;
					case 6:
						if (text4.Contains(PdfNamedAction.b("䁾", num)))
						{
							num3 = 5;
							continue;
						}
						goto IL_01E6;
					case 7:
						if (A_0.Length % 4 != 0)
						{
							goto IL_014F;
						}
						goto IL_0194;
					case 8:
						num3 = 6;
						continue;
					case 9:
						if (true)
						{
						}
						if (A_0.Length <= 0)
						{
							num3 = 11;
							continue;
						}
						num3 = 7;
						continue;
					case 10:
						goto IL_00AE;
					case 11:
						num3 = 3;
						continue;
					}
					break;
					IL_00AE:
					num3 = 9;
					continue;
					IL_00EC:
					text = text3;
					int num4 = int.Parse(text2, NumberStyles.HexNumber);
					byte[] bytes = BitConverter.GetBytes(num4);
					A_0 = Encoding.GetEncoding(1251).GetString(bytes);
					A_0 = A_0.Remove(1);
					text += A_0;
					num3 = 2;
					continue;
					IL_014F:
					num3 = 4;
					continue;
					IL_01E6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_014F;
					default:
						goto IL_01FC;
					}
					IL_0194:
					string text5 = A_0.Substring(0, num2);
					int num5 = (int)long.Parse(text5, NumberStyles.HexNumber);
					text += (char)num5;
					A_0 = A_0.Substring(num2, A_0.Length - num2);
					text4 = text.ToString();
					num3 = 10;
				}
			}
			IL_01FC:
			if (false)
			{
			}
			return text;
		}
		}
	}

	// Token: 0x06006427 RID: 25639 RVA: 0x004F7C34 File Offset: 0x004F6C34
	private string ᜃ()
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_022D;
					case 1:
						if (text.Contains(PdfNamedAction.b("ꮅ", num)))
						{
							num2 = 13;
							continue;
						}
						num2 = 14;
						continue;
					case 2:
						goto IL_0123;
					case 3:
						return text;
					case 4:
					{
						spr\u2017 spr_u = this.ᜃ.ᜈ(PdfNamedAction.b("쒅\ue987黎\ue98b좍ﾏﲑ\ue093", num)) as spr\u2017;
						num2 = 6;
						continue;
					}
					case 5:
						goto IL_0123;
					case 6:
					{
						spr\u2017 spr_u;
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("궅", num)))
						{
							num2 = 11;
							continue;
						}
						text = spr_u.ᜅ();
						num2 = 7;
						continue;
					}
					case 7:
						goto IL_022D;
					case 8:
						if (this.ᜃ.ᜆ(PdfNamedAction.b("쒅\ue987黎\ue98b좍ﾏﲑ\ue093", num)))
						{
							num2 = 4;
							continue;
						}
						return text;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0148;
						default:
							if (false)
							{
							}
							text = text.Split(new char[] { ',' })[0];
							num2 = 2;
							continue;
						}
						break;
					case 10:
						if (text.Contains(PdfNamedAction.b("쮅\udc87", num)))
						{
							goto IL_0148;
						}
						return text;
					case 11:
					{
						spr\u2017 spr_u;
						text = spr_u.ᜅ().Split(new char[] { '+' })[1];
						num2 = 0;
						continue;
					}
					case 12:
						text = text.Replace(PdfNamedAction.b("쮅\udc87", num), "");
						num2 = 3;
						continue;
					case 13:
						if (true)
						{
						}
						text = text.Split(new char[] { '-' })[0];
						num2 = 5;
						continue;
					case 14:
						if (text.Contains(PdfNamedAction.b("ꪅ", num)))
						{
							num2 = 9;
							continue;
						}
						goto IL_0123;
					}
					break;
					IL_0123:
					num2 = 10;
					continue;
					IL_0148:
					num2 = 12;
					continue;
					IL_022D:
					num2 = 1;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06006428 RID: 25640 RVA: 0x004F7EBC File Offset: 0x004F6EBC
	private FontStyle ᜂ()
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			FontStyle fontStyle;
			for (;;)
			{
				fontStyle = FontStyle.Regular;
				int num2 = 8;
				for (;;)
				{
					string text2;
					switch (num2)
					{
					case 0:
					{
						spr\u2017 spr_u;
						if (!spr_u.ᜅ().Contains(PdfNamedAction.b("꺂", num)))
						{
							num2 = 28;
							continue;
						}
						goto IL_0347;
					}
					case 1:
					{
						string text;
						if (!(text == PdfNamedAction.b("쪂\uf184\ue686\ue588\ue28a\uee8c", num)))
						{
							num2 = 18;
							continue;
						}
						goto IL_0172;
					}
					case 2:
						goto IL_0388;
					case 3:
						num2 = 7;
						continue;
					case 4:
					{
						spr\u2017 spr_u;
						text2 = spr_u.ᜅ().Split(new char[] { '-' })[1];
						num2 = 2;
						continue;
					}
					case 5:
						goto IL_0388;
					case 6:
						goto IL_0180;
					case 7:
					{
						string text;
						if (!(text == PdfNamedAction.b("솂\uea84\ueb86\ued88", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_01FF;
					}
					case 8:
						if (this.ᜃ.ᜆ(PdfNamedAction.b("솂\ue484\uf486\uec88춊\ue28c\ue18e\ue590", num)))
						{
							num2 = 27;
							continue;
						}
						return fontStyle;
					case 9:
					{
						string text;
						if (!(text == PdfNamedAction.b("솂\uea84\ueb86\ued88슊歷\uee8e\ufd90朗\uf694", num)))
						{
							num2 = 23;
							continue;
						}
						goto IL_0292;
					}
					case 10:
						goto IL_028D;
					case 11:
						num2 = 24;
						continue;
					case 12:
					{
						string text;
						if (!(text == PdfNamedAction.b("솂\uea84\ueb86\ued88쒊\uef8c\ue38e\uf890\ue292\ue094\uf296", num)))
						{
							num2 = 20;
							continue;
						}
						goto IL_0292;
					}
					case 13:
						goto IL_020D;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02DF;
						default:
							goto IL_02B6;
						}
						break;
					case 15:
					{
						spr\u2017 spr_u;
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("꺂", num)))
						{
							num2 = 4;
							continue;
						}
						num2 = 17;
						continue;
					}
					case 16:
					{
						if (true)
						{
						}
						spr\u2017 spr_u;
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("꾂", num)))
						{
							num2 = 21;
							continue;
						}
						return fontStyle;
					}
					case 17:
					{
						spr\u2017 spr_u;
						if (spr_u.ᜅ().Contains(PdfNamedAction.b("꾂", num)))
						{
							num2 = 29;
							continue;
						}
						goto IL_0388;
					}
					case 18:
						num2 = 22;
						continue;
					case 19:
						num2 = 9;
						continue;
					case 20:
						num2 = 10;
						continue;
					case 21:
						goto IL_0347;
					case 22:
					{
						string text;
						if (!(text == PdfNamedAction.b("첂\ue784\ueb86\ue088慠\uf88c\uea8e", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_0172;
					}
					case 23:
						num2 = 12;
						continue;
					case 24:
					{
						string text;
						if (!(text == PdfNamedAction.b("솂\uea84\ueb86\ued88욊\ud98c", num)))
						{
							num2 = 19;
							continue;
						}
						goto IL_01FF;
					}
					case 25:
					{
						string text;
						if ((text = text2) != null)
						{
							num2 = 26;
							continue;
						}
						return fontStyle;
					}
					case 26:
						num2 = 1;
						continue;
					case 27:
					{
						spr\u2017 spr_u = this.ᜃ.ᜈ(PdfNamedAction.b("솂\ue484\uf486\uec88춊\ue28c\ue18e\ue590", num)) as spr\u2017;
						num2 = 0;
						continue;
					}
					case 28:
						num2 = 16;
						continue;
					case 29:
					{
						spr\u2017 spr_u;
						text2 = spr_u.ᜅ().Split(new char[] { ',' })[1];
						goto IL_02DF;
					}
					}
					break;
					IL_0172:
					fontStyle = FontStyle.Italic;
					num2 = 6;
					continue;
					IL_01FF:
					fontStyle = FontStyle.Bold;
					num2 = 13;
					continue;
					IL_0292:
					fontStyle = FontStyle.Bold | FontStyle.Italic;
					num2 = 14;
					continue;
					IL_02DF:
					num2 = 5;
					continue;
					IL_0347:
					text2 = string.Empty;
					num2 = 15;
					continue;
					IL_0388:
					num2 = 25;
				}
			}
			IL_0180:
			IL_020D:
			IL_028D:
			return fontStyle;
			IL_02B6:
			if (false)
			{
			}
			return fontStyle;
		}
		}
	}

	// Token: 0x06006429 RID: 25641 RVA: 0x004F82F0 File Offset: 0x004F72F0
	internal spr\u23E2 ᜁ(spr\u23E2 A_0, string A_1)
	{
		spr\u1C3E spr_u1C3E;
		for (;;)
		{
			spr_u1C3E = A_0 as spr\u1C3E;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u1C3E = (A_0 as spr\u1736).ᜅ() as spr\u1C3E;
					num = 3;
					continue;
				case 1:
					goto IL_0080;
				case 2:
					if (spr_u1C3E == null)
					{
						num = 0;
						continue;
					}
					goto IL_006D;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0080;
					default:
						if (false)
						{
						}
						goto IL_006D;
					}
					break;
				case 4:
					if (spr_u1C3E.ᜆ(A_1))
					{
						num = 5;
						continue;
					}
					goto IL_00C4;
				case 5:
					goto IL_0063;
				case 6:
					if (spr_u1C3E != null)
					{
						num = 1;
						continue;
					}
					goto IL_00C4;
				}
				break;
				IL_006D:
				num = 6;
				continue;
				IL_0080:
				num = 4;
			}
		}
		IL_0063:
		if (true)
		{
		}
		return spr_u1C3E.ᜈ(A_1);
		IL_00C4:
		return null;
	}

	// Token: 0x0600642A RID: 25642 RVA: 0x004F83C4 File Offset: 0x004F73C4
	internal string ᜀ(spr\u23E2 A_0, string A_1)
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			spr\u1C3E spr_u1C3E = A_0 as spr\u1C3E;
			int num = 7;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (spr_u23E is sprᡧ)
						{
							num = 1;
							continue;
						}
						goto IL_0118;
					}
					break;
				case 1:
					goto IL_0097;
				case 2:
					spr_u1C3E = (A_0 as spr\u1736).ᜅ() as spr\u1C3E;
					num = 4;
					continue;
				case 3:
					spr_u23E = spr_u1C3E.ᜈ(A_1);
					num = 6;
					continue;
				case 4:
					goto IL_00EB;
				case 5:
					if (spr_u1C3E.ᜆ(A_1))
					{
						num = 3;
						continue;
					}
					goto IL_0118;
				case 6:
					if (spr_u23E is spr\u2017)
					{
						num = 8;
						continue;
					}
					num = 0;
					continue;
				case 7:
					if (spr_u1C3E == null)
					{
						num = 2;
						continue;
					}
					goto IL_00EB;
				case 8:
					goto IL_00BF;
				}
				break;
				IL_00EB:
				num = 5;
			}
		}
		IL_0097:
		return (spr_u23E as sprᡧ).ᜋ();
		IL_00BF:
		return (spr_u23E as spr\u2017).ᜅ();
		IL_0118:
		return null;
	}

	// Token: 0x0600642B RID: 25643 RVA: 0x004F84EC File Offset: 0x004F74EC
	internal bool ᜅ()
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				flag = false;
				string text = this.ᜀ(this.ᜃ, PdfNamedAction.b("\u2d7d\uf57f\ue081\uf083ﾅ\uf887\uef89", num));
				int num2 = 27;
				for (;;)
				{
					spr\u23E2 spr_u23E;
					spr\u23E2 spr_u23E2;
					spr\u23E2 spr_u23E3;
					spr\u1C3E spr_u1C3E;
					spr\u23E2 spr_u23E4;
					spr\u23E2 spr_u23E6;
					spr\u1C3E spr_u1C3E2;
					string text2;
					spr\u1C3E spr_u1C3E3;
					string text3;
					spr\u23E2 spr_u23E8;
					string text4;
					spr\u1C3E spr_u1C3E4;
					spr\u23E2 spr_u23E9;
					spr\u23E2 spr_u23E10;
					spr\u23E2 spr_u23E11;
					spr\u1C3E spr_u1C3E5;
					string text5;
					spr\u23E2 spr_u23E13;
					spr\u1C3E spr_u1C3E6;
					string text6;
					spr\u23E2 spr_u23E14;
					spr\u23E2 spr_u23E17;
					switch (num2)
					{
					case 0:
						goto IL_091D;
					case 1:
						goto IL_03E3;
					case 2:
						if (text == PdfNamedAction.b("⩽勵\uf281\ue183떅", num))
						{
							num2 = 3;
							continue;
						}
						num2 = 72;
						continue;
					case 3:
						spr_u23E = this.ᜁ(this.ᜃ, PdfNamedAction.b("㡽\uef7f\uec81\uf083슅\ued87黎\uef8bﲍ憐\ue291\ue093秊\uea97", num));
						num2 = 56;
						continue;
					case 4:
						if (spr_u23E2 == null)
						{
							num2 = 34;
							continue;
						}
						num2 = 53;
						continue;
					case 5:
						if (spr_u23E3 is spr\u1736)
						{
							num2 = 76;
							continue;
						}
						goto IL_0CFF;
					case 6:
						spr_u23E4 = this.ᜁ(spr_u1C3E, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b", num));
						num2 = 21;
						continue;
					case 7:
					{
						spr\u23E2 spr_u23E5;
						if (spr_u23E5 == null)
						{
							num2 = 25;
							continue;
						}
						flag = false;
						num2 = 9;
						continue;
					}
					case 8:
						if (spr_u23E6 == null)
						{
							num2 = 36;
							continue;
						}
						num2 = 75;
						continue;
					case 9:
						goto IL_050C;
					case 10:
					{
						spr\u23E2 spr_u23E7 = spr_u1C3E2.\u1714()[new spr\u2017(text2)];
						num2 = 44;
						continue;
					}
					case 11:
						if (spr_u1C3E3.ᜁ(new spr\u2017(text3)))
						{
							num2 = 97;
							continue;
						}
						flag = false;
						num2 = 28;
						continue;
					case 12:
						spr_u23E8 = (spr_u23E8 as spr\u1736).ᜅ();
						num2 = 100;
						continue;
					case 13:
						if (spr_u23E4 == null)
						{
							num2 = 6;
							continue;
						}
						goto IL_083B;
					case 14:
						if (spr_u1C3E2.ᜁ(new spr\u2017(text2)))
						{
							num2 = 10;
							continue;
						}
						flag = false;
						num2 = 52;
						continue;
					case 15:
						if (spr_u1C3E3.ᜁ(new spr\u2017(text4)))
						{
							num2 = 26;
							continue;
						}
						num2 = 11;
						continue;
					case 16:
						spr_u23E9 = this.ᜁ(spr_u1C3E4, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b", num));
						num2 = 91;
						continue;
					case 17:
						spr_u23E10 = (spr_u23E10 as spr\u1736).ᜅ();
						num2 = 68;
						continue;
					case 18:
						spr_u23E6 = (spr_u23E6 as spr\u1736).ᜅ();
						num2 = 23;
						continue;
					case 19:
						return flag;
					case 20:
						spr_u23E6 = this.ᜁ(this.ᜃ, PdfNamedAction.b("㡽\uef7f\uec81\uf083슅\ued87黎\uef8bﲍ憐\ue291\ue093秊\uea97", num));
						num2 = 8;
						continue;
					case 21:
						goto IL_083B;
					case 22:
						spr_u23E11 = (spr_u23E11 as spr\u1736).ᜅ();
						num2 = 81;
						continue;
					case 23:
						goto IL_0BA8;
					case 24:
						if (spr_u23E10 is spr\u1736)
						{
							num2 = 17;
							continue;
						}
						goto IL_0382;
					case 25:
						flag = true;
						num2 = 19;
						continue;
					case 26:
					{
						spr\u23E2 spr_u23E12 = spr_u1C3E3.\u1714()[new spr\u2017(text4)];
						num2 = 35;
						continue;
					}
					case 27:
						if (string.IsNullOrEmpty(text))
						{
							num2 = 79;
							continue;
						}
						goto IL_0805;
					case 28:
						goto IL_04F9;
					case 29:
						flag = true;
						num2 = 47;
						continue;
					case 30:
						if (spr_u1C3E5.ᜁ(new spr\u2017(text5)))
						{
							if (true)
							{
							}
							num2 = 65;
							continue;
						}
						return flag;
					case 31:
						goto IL_065F;
					case 32:
						if (text.Equals(PdfNamedAction.b("⩽勵\uf281\ue183랅", num)))
						{
							num2 = 43;
							continue;
						}
						num2 = 54;
						continue;
					case 33:
						spr_u23E13 = (spr_u23E13 as spr\u1736).ᜅ();
						num2 = 38;
						continue;
					case 34:
						return false;
					case 35:
					{
						spr\u23E2 spr_u23E12;
						if (spr_u23E12 != null)
						{
							num2 = 70;
							continue;
						}
						flag = false;
						num2 = 74;
						continue;
					}
					case 36:
						return false;
					case 37:
						spr_u23E9 = this.ᜁ(spr_u1C3E4, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b붍", num));
						num2 = 66;
						continue;
					case 38:
						goto IL_0310;
					case 39:
						flag = true;
						num2 = 82;
						continue;
					case 40:
						if (spr_u1C3E6.ᜁ(new spr\u2017(text6)))
						{
							num2 = 57;
							continue;
						}
						return flag;
					case 41:
						return false;
					case 42:
						goto IL_0722;
					case 43:
						spr_u23E2 = this.ᜁ(this.ᜃ, PdfNamedAction.b("㡽\uef7f\uec81\uf083슅\ued87黎\uef8bﲍ憐\ue291\ue093秊\uea97", num));
						num2 = 4;
						continue;
					case 44:
					{
						spr\u23E2 spr_u23E7;
						if (spr_u23E7 == null)
						{
							num2 = 87;
							continue;
						}
						flag = false;
						num2 = 0;
						continue;
					}
					case 45:
						flag = false;
						num2 = 1;
						continue;
					case 46:
						flag = false;
						num2 = 85;
						continue;
					case 47:
						goto IL_04E6;
					case 48:
						if (spr_u23E14 is spr\u1736)
						{
							num2 = 60;
							continue;
						}
						goto IL_0952;
					case 49:
						spr_u23E2 = (spr_u23E2 as spr\u1736).ᜅ();
						num2 = 95;
						continue;
					case 50:
						spr_u23E14 = this.ᜃ.\u1714()[new spr\u2017(PdfNamedAction.b("㩽\ue57f\uf181\ue783\ue385\ue687\uee89\ued8b\ue08d\ue48f풑ﮓ\uf895\uec97\ue999", num))];
						num2 = 48;
						continue;
					case 51:
						return flag;
					case 52:
						return flag;
					case 53:
						if (spr_u23E2 is spr\u1736)
						{
							num2 = 49;
							continue;
						}
						goto IL_05F8;
					case 54:
						if (text == PdfNamedAction.b("⩽\uf27f\uf781\ue183튅\uf187憎\ue98b", num))
						{
							num2 = 20;
							continue;
						}
						num2 = 2;
						continue;
					case 55:
						if (spr_u23E9 == null)
						{
							num2 = 46;
							continue;
						}
						flag = true;
						num2 = 71;
						continue;
					case 56:
						if (spr_u23E == null)
						{
							num2 = 59;
							continue;
						}
						num2 = 78;
						continue;
					case 57:
					{
						spr\u23E2 spr_u23E15 = spr_u1C3E6.\u1714()[new spr\u2017(text6)];
						num2 = 92;
						continue;
					}
					case 58:
						if (spr_u23E13 is spr\u1736)
						{
							num2 = 33;
							continue;
						}
						goto IL_0310;
					case 59:
						return false;
					case 60:
						spr_u23E14 = (spr_u23E14 as spr\u1736).ᜅ();
						num2 = 86;
						continue;
					case 61:
						if (text == PdfNamedAction.b("㵽쥿욁슃\ue985\ue687ﺉ\ud88b\uf78d\ue08f\uf791꒓", num))
						{
							num2 = 50;
							continue;
						}
						return flag;
					case 62:
						goto IL_0C61;
					case 63:
						if (spr_u23E11 is spr\u1736)
						{
							num2 = 22;
							continue;
						}
						goto IL_0B03;
					case 64:
						if (spr_u23E9 == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0872;
					case 65:
					{
						spr\u23E2 spr_u23E16 = spr_u1C3E5.\u1714()[new spr\u2017(text5)];
						num2 = 93;
						continue;
					}
					case 66:
						goto IL_08EB;
					case 67:
						return flag;
					case 68:
						goto IL_0382;
					case 69:
						goto IL_051F;
					case 70:
						flag = true;
						num2 = 80;
						continue;
					case 71:
						goto IL_025E;
					case 72:
						if (text == PdfNamedAction.b("㵽쥿욁슃\ue985\ue687ﺉ\ud88b\uf78d\ue08f\uf791ꚓ", num))
						{
							num2 = 104;
							continue;
						}
						num2 = 61;
						continue;
					case 73:
						spr_u23E17 = (spr_u23E17 as spr\u1736).ᜅ();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_030B;
						default:
							if (false)
							{
							}
							num2 = 42;
							continue;
						}
						break;
					case 74:
						goto IL_086D;
					case 75:
						if (spr_u23E6 is spr\u1736)
						{
							num2 = 18;
							continue;
						}
						goto IL_0BA8;
					case 76:
						spr_u23E3 = (spr_u23E3 as spr\u1736).ᜅ();
						num2 = 83;
						continue;
					case 77:
						if (spr_u23E8 is spr\u1736)
						{
							num2 = 12;
							continue;
						}
						goto IL_07C0;
					case 78:
						if (spr_u23E is spr\u1736)
						{
							num2 = 88;
							continue;
						}
						goto IL_0A51;
					case 79:
						text = this.ᜀ(this.ᜃ, PdfNamedAction.b("\u2d7d", num));
						num2 = 96;
						continue;
					case 80:
						goto IL_0532;
					case 81:
						goto IL_0B03;
					case 82:
						return flag;
					case 83:
						goto IL_0CFF;
					case 84:
						if (spr_u23E17 is spr\u1736)
						{
							num2 = 73;
							continue;
						}
						goto IL_0722;
					case 85:
						goto IL_0462;
					case 86:
						goto IL_0952;
					case 87:
						flag = true;
						num2 = 69;
						continue;
					case 88:
						spr_u23E = (spr_u23E as spr\u1736).ᜅ();
						num2 = 98;
						continue;
					case 89:
						spr_u23E3 = this.ᜃ.\u1714()[new spr\u2017(PdfNamedAction.b("㩽\ue57f\uf181\ue783\ue385\ue687\uee89\ued8b\ue08d\ue48f풑ﮓ\uf895\uec97\ue999", num))];
						num2 = 5;
						continue;
					case 90:
						if (spr_u23E17 == null)
						{
							num2 = 41;
							continue;
						}
						num2 = 84;
						continue;
					case 91:
						goto IL_0872;
					case 92:
					{
						spr\u23E2 spr_u23E15;
						if (spr_u23E15 != null)
						{
							num2 = 29;
							continue;
						}
						flag = false;
						num2 = 51;
						continue;
					}
					case 93:
					{
						spr\u23E2 spr_u23E16;
						if (spr_u23E16 != null)
						{
							num2 = 39;
							continue;
						}
						flag = false;
						num2 = 31;
						continue;
					}
					case 94:
						if (text == PdfNamedAction.b("⩽勵\uf281\ue183뚅", num))
						{
							num2 = 89;
							continue;
						}
						num2 = 32;
						continue;
					case 95:
						goto IL_05F8;
					case 96:
						goto IL_0805;
					case 97:
					{
						spr\u23E2 spr_u23E5 = spr_u1C3E3.\u1714()[new spr\u2017(text3)];
						num2 = 7;
						continue;
					}
					case 98:
						goto IL_0A51;
					case 99:
						if (spr_u23E9 == null)
						{
							num2 = 37;
							continue;
						}
						goto IL_08EB;
					case 100:
						goto IL_07C0;
					case 101:
						if (spr_u23E4 == null)
						{
							num2 = 45;
							continue;
						}
						flag = true;
						num2 = 67;
						continue;
					case 102:
						spr_u23E4 = this.ᜁ(spr_u1C3E, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b붍", num));
						num2 = 62;
						continue;
					case 103:
						if (spr_u23E4 == null)
						{
							num2 = 102;
							continue;
						}
						goto IL_0C61;
					case 104:
						goto IL_030B;
					}
					break;
					IL_030B:
					spr_u23E17 = this.ᜁ(this.ᜃ, PdfNamedAction.b("㡽\uef7f\uec81\uf083슅\ued87黎\uef8bﲍ憐\ue291\ue093秊\uea97", num));
					num2 = 90;
					continue;
					IL_0310:
					spr_u1C3E = spr_u23E13 as spr\u1C3E;
					spr_u23E4 = this.ᜁ(spr_u1C3E, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b벍", num));
					num2 = 13;
					continue;
					IL_0382:
					spr\u1C3E spr_u1C3E7 = spr_u23E10 as spr\u1C3E;
					spr_u23E13 = spr_u1C3E7.\u1714()[new spr\u2017(PdfNamedAction.b("㡽\uef7f\uec81\uf083슅\ued87黎\uef8bﲍ憐\ue291\ue093秊\uea97", num))];
					num2 = 58;
					continue;
					IL_05F8:
					spr_u1C3E3 = spr_u23E2 as spr\u1C3E;
					text4 = PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b벍", num);
					text3 = PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b붍", num);
					num2 = 15;
					continue;
					IL_0722:
					spr_u1C3E6 = spr_u23E17 as spr\u1C3E;
					text6 = PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b벍", num);
					num2 = 40;
					continue;
					IL_07C0:
					spr_u1C3E4 = spr_u23E8 as spr\u1C3E;
					spr_u23E9 = this.ᜁ(spr_u1C3E4, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b벍", num));
					num2 = 64;
					continue;
					IL_0805:
					num2 = 94;
					continue;
					IL_083B:
					num2 = 103;
					continue;
					IL_0872:
					num2 = 99;
					continue;
					IL_08EB:
					num2 = 55;
					continue;
					IL_0952:
					spr\u2077 spr_u = spr_u23E14 as spr\u2077;
					spr_u23E10 = spr_u.ᜂ(0);
					num2 = 24;
					continue;
					IL_0A51:
					spr_u1C3E2 = spr_u23E as spr\u1C3E;
					text2 = PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b붍", num);
					num2 = 14;
					continue;
					IL_0B03:
					spr\u1C3E spr_u1C3E8 = spr_u23E11 as spr\u1C3E;
					spr_u23E8 = spr_u1C3E8.\u1714()[new spr\u2017(PdfNamedAction.b("㡽\uef7f\uec81\uf083슅\ued87黎\uef8bﲍ憐\ue291\ue093秊\uea97", num))];
					num2 = 77;
					continue;
					IL_0BA8:
					spr_u1C3E5 = spr_u23E6 as spr\u1C3E;
					text5 = PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b벍", num);
					num2 = 30;
					continue;
					IL_0C61:
					num2 = 101;
					continue;
					IL_0CFF:
					spr\u2077 spr_u2 = spr_u23E3 as spr\u2077;
					spr_u23E11 = spr_u2.ᜂ(0);
					num2 = 63;
				}
			}
			return false;
			IL_025E:
			IL_03E3:
			return flag;
			IL_0462:
			IL_04E6:
			IL_04F9:
			IL_050C:
			IL_051F:
			IL_0532:
			IL_065F:
			IL_086D:
			IL_091D:
			return flag;
		}
		}
	}

	// Token: 0x0600642C RID: 25644 RVA: 0x004F92A4 File Offset: 0x004F82A4
	private Dictionary<double, string> ᜁ()
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			Dictionary<double, string> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<double, string>();
				int num2 = 15;
				for (;;)
				{
					List<string> list;
					int num4;
					int num7;
					string text;
					int num9;
					string @string;
					int num12;
					double num15;
					double num17;
					double num21;
					switch (num2)
					{
					case 0:
						goto IL_01E1;
					case 1:
					{
						int num3;
						if (num3 <= list.Count - 1)
						{
							num2 = 56;
							continue;
						}
						goto IL_0803;
					}
					case 2:
					{
						bool flag = false;
						int num5;
						num4 = num5;
						int num6 = num5;
						int num8;
						num7 = num8;
						num2 = 39;
						continue;
					}
					case 3:
						goto IL_0246;
					case 4:
						if (list[1].Length > 4)
						{
							num2 = 24;
							continue;
						}
						num2 = 5;
						continue;
					case 5:
						if (!dictionary.ContainsKey((double)long.Parse(list[0], NumberStyles.HexNumber)))
						{
							num2 = 26;
							continue;
						}
						goto IL_01E1;
					case 6:
					{
						bool flag2 = false;
						num2 = 62;
						continue;
					}
					case 7:
					{
						char[] array = new char[] { '\n', '\r' };
						string[] array2 = text.Split(array);
						num9 = 0;
						num2 = 14;
						continue;
					}
					case 8:
						goto IL_0955;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_037C;
						default:
							if (false)
							{
							}
							if (list.Count == 3)
							{
								num2 = 54;
								continue;
							}
							num2 = 16;
							continue;
						}
						break;
					case 10:
					{
						int num10;
						if (num10 < 0)
						{
							num2 = 6;
							continue;
						}
						int num6;
						int num11 = @string.IndexOf(PdfNamedAction.b("\u1a7e\uef80\ue782\ue784\ue186ﮈ\uea8a\ue38c\ue88e\uf490", num), num6 + 5);
						num4 = num10;
						num7 = num11;
						num6 = num7;
						bool flag2 = true;
						num2 = 11;
						continue;
					}
					case 11:
						goto IL_064C;
					case 12:
					{
						string text2;
						dictionary.Add((double)long.Parse(list[0], NumberStyles.HexNumber), text2.ToString());
						num2 = 58;
						continue;
					}
					case 13:
					{
						bool flag2;
						if (!flag2)
						{
							num2 = 57;
							continue;
						}
						goto IL_01F8;
					}
					case 14:
						goto IL_02ED;
					case 15:
						if (this.ᜃ.ᜆ(PdfNamedAction.b("⭾\uee80횂\ueb84\uee86\uea88\ue48a\ue98c\uea8e", num)))
						{
							num2 = 45;
							continue;
						}
						return dictionary;
					case 16:
						if (list.Count > 1)
						{
							num2 = 59;
							continue;
						}
						goto IL_0803;
					case 17:
						goto IL_0381;
					case 18:
					{
						bool flag;
						if (flag)
						{
							num2 = 7;
							continue;
						}
						num2 = 44;
						continue;
					}
					case 19:
						num2 = 4;
						continue;
					case 20:
						goto IL_0803;
					case 21:
						goto IL_0246;
					case 22:
					{
						bool flag;
						if (!flag)
						{
							num2 = 30;
							continue;
						}
						goto IL_0612;
					}
					case 23:
					{
						string[] array3;
						if (num12 >= array3.Length)
						{
							num2 = 65;
							continue;
						}
						list = spr\u24C5.ᜀ(array3[num12]);
						num2 = 9;
						continue;
					}
					case 24:
					{
						string text3 = list[1];
						text3 = text3.Replace(PdfNamedAction.b("彾", num), "");
						string text2 = "";
						int num13 = text3.Length / 4;
						int num14 = 0;
						num2 = 60;
						continue;
					}
					case 25:
						goto IL_02C7;
					case 26:
					{
						char c = (char)long.Parse(list[1], NumberStyles.HexNumber);
						dictionary.Add((double)long.Parse(list[0], NumberStyles.HexNumber), c.ToString());
						num2 = 0;
						continue;
					}
					case 27:
					{
						if (num4 < 0)
						{
							num2 = 2;
							continue;
						}
						num7 = @string.IndexOf(PdfNamedAction.b("\u1a7e\uef80\ue782\ue784\ue186\uea88\ue38a\uec8cﶎ", num), num4);
						int num6 = num7;
						bool flag = true;
						num2 = 31;
						continue;
					}
					case 28:
						goto IL_0928;
					case 29:
						goto IL_0803;
					case 30:
						num2 = 46;
						continue;
					case 31:
						if (true)
						{
						}
						goto IL_01F8;
					case 32:
						goto IL_04D7;
					case 33:
					{
						sprᩏ sprᩏ;
						sprᩏ.ᜅ();
						@string = Encoding.UTF8.GetString(sprᩏ.ᜃ(), 0, sprᩏ.ᜃ().Length);
						bool flag2 = false;
						bool flag = false;
						int num5 = @string.IndexOf(PdfNamedAction.b("ᵾ\ue480\ue482\uec84\ue986\uea88\ue68a\uec8cﾎ", num));
						int num8 = @string.IndexOf(PdfNamedAction.b("\u1a7e\uef80\ue782\ue684\uea86\ue888ﮊ", num));
						int num6 = num5;
						num4 = num5;
						num7 = num8;
						num2 = 47;
						continue;
					}
					case 34:
						if (!dictionary.ContainsKey(num15))
						{
							num2 = 36;
							continue;
						}
						goto IL_08A1;
					case 35:
					{
						double num16;
						if (num15 > num16)
						{
							num2 = 20;
							continue;
						}
						num2 = 34;
						continue;
					}
					case 36:
					{
						int num3;
						dictionary.Add(num15, ((char)long.Parse(list[num3], NumberStyles.HexNumber)).ToString());
						num3++;
						num2 = 1;
						continue;
					}
					case 37:
						goto IL_0757;
					case 38:
						if (list.Count > 1)
						{
							num2 = 19;
							continue;
						}
						goto IL_01E1;
					case 39:
						goto IL_01F8;
					case 40:
						goto IL_02ED;
					case 41:
					{
						char c2;
						dictionary.Add(num17, c2.ToString());
						num2 = 28;
						continue;
					}
					case 42:
						goto IL_02C7;
					case 43:
					{
						spr\u23E2 spr_u23E;
						if (spr_u23E is spr\u1736)
						{
							num2 = 64;
							continue;
						}
						sprᩏ sprᩏ = spr_u23E as sprᩏ;
						num2 = 8;
						continue;
					}
					case 44:
					{
						bool flag2;
						if (flag2)
						{
							num2 = 48;
							continue;
						}
						goto IL_0246;
					}
					case 45:
					{
						spr\u23E2 spr_u23E = this.ᜃ.ᜈ(PdfNamedAction.b("⭾\uee80횂\ueb84\uee86\uea88\ue48a\ue98c\uea8e", num));
						num2 = 43;
						continue;
					}
					case 46:
					{
						bool flag2;
						if (flag2)
						{
							num2 = 55;
							continue;
						}
						return dictionary;
					}
					case 47:
						goto IL_0246;
					case 48:
					{
						char[] array4 = new char[] { '\n', '\r' };
						string[] array3 = text.Split(array4);
						num12 = 0;
						num2 = 66;
						continue;
					}
					case 49:
						num2 = 29;
						continue;
					case 50:
					{
						string[] array2;
						if (num9 >= array2.Length)
						{
							num2 = 70;
							continue;
						}
						list = spr\u24C5.ᜀ(array2[num9]);
						num2 = 38;
						continue;
					}
					case 51:
					{
						bool flag;
						if (!flag)
						{
							num2 = 52;
							continue;
						}
						goto IL_064C;
					}
					case 52:
					{
						int num6;
						int num10 = @string.IndexOf(PdfNamedAction.b("ᵾ\ue480\ue482\uec84\ue986\ueb88\ued8aﾌ\uee8eﾐ\uf492\uf094", num), num6);
						num2 = 10;
						continue;
					}
					case 53:
						if (!dictionary.ContainsKey(num17))
						{
							num2 = 41;
							continue;
						}
						goto IL_0928;
					case 54:
					{
						double num18 = (double)long.Parse(list[0], NumberStyles.HexNumber);
						double num19 = (double)long.Parse(list[1], NumberStyles.HexNumber);
						string text4 = list[2];
						double num20 = (double)Convert.ToInt64(text4, 16);
						num17 = num18;
						num21 = 0.0;
						num2 = 61;
						continue;
					}
					case 55:
						goto IL_0612;
					case 56:
						goto IL_037C;
					case 57:
					{
						int num6;
						num4 = @string.IndexOf(PdfNamedAction.b("ᵾ\ue480\ue482\uec84\ue986\ueb88\ued8a\uee8c\ue78e\uf090\ue192", num), num6);
						num2 = 27;
						continue;
					}
					case 58:
						goto IL_01E1;
					case 59:
					{
						double num22 = (double)long.Parse(list[0], NumberStyles.HexNumber);
						double num16 = (double)long.Parse(list[1], NumberStyles.HexNumber);
						int num3 = 2;
						num15 = num22;
						num2 = 25;
						continue;
					}
					case 60:
						goto IL_0757;
					case 61:
						goto IL_04D7;
					case 62:
						goto IL_064C;
					case 63:
					{
						sprᩏ sprᩏ;
						if (sprᩏ != null)
						{
							num2 = 33;
							continue;
						}
						return dictionary;
					}
					case 64:
					{
						spr\u23E2 spr_u23E;
						sprᩏ sprᩏ = (spr_u23E as spr\u1736).ᜅ() as sprᩏ;
						num2 = 68;
						continue;
					}
					case 65:
						num2 = 3;
						continue;
					case 66:
						goto IL_0381;
					case 67:
					{
						int num13;
						int num14;
						if (num14 >= num13)
						{
							num2 = 12;
							continue;
						}
						string text3;
						char c3 = (char)long.Parse(text3.Substring(0, 4), NumberStyles.HexNumber);
						text3 = text3.Substring(4);
						string text2;
						text2 += c3.ToString();
						num14++;
						num2 = 37;
						continue;
					}
					case 68:
						goto IL_0955;
					case 69:
					{
						double num19;
						if (num17 > num19)
						{
							num2 = 49;
							continue;
						}
						double num20;
						double num23 = num20 + num21;
						string text5 = ((int)num23).ToString(PdfNamedAction.b("ݾ", num));
						double num24 = (double)long.Parse(text5, NumberStyles.HexNumber);
						char c2 = (char)num24;
						num2 = 53;
						continue;
					}
					case 70:
						num2 = 21;
						continue;
					}
					break;
					IL_01E1:
					num9++;
					num2 = 40;
					continue;
					IL_01F8:
					num2 = 51;
					continue;
					IL_0246:
					num2 = 13;
					continue;
					IL_02C7:
					num2 = 35;
					continue;
					IL_02ED:
					num2 = 50;
					continue;
					IL_0381:
					num2 = 23;
					continue;
					IL_04D7:
					num2 = 69;
					continue;
					IL_0612:
					text = @string.Substring(num4, num7 - num4);
					list = new List<string>();
					num2 = 18;
					continue;
					IL_064C:
					num2 = 22;
					continue;
					IL_0757:
					num2 = 67;
					continue;
					IL_0803:
					num12++;
					num2 = 17;
					continue;
					IL_08A1:
					num15 += 1.0;
					num2 = 42;
					continue;
					IL_037C:
					goto IL_08A1;
					IL_0928:
					num17 += 1.0;
					num21 += 1.0;
					num2 = 32;
					continue;
					IL_0955:
					num2 = 63;
				}
			}
			return dictionary;
		}
		}
	}

	// Token: 0x0600642D RID: 25645 RVA: 0x004F9CF4 File Offset: 0x004F8CF4
	private Dictionary<string, string> ᜀ()
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			Dictionary<string, string> dictionary;
			for (;;)
			{
				dictionary = new Dictionary<string, string>();
				spr\u1C3E spr_u1C3E = null;
				int num2 = 7;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0304;
					case 1:
						if (spr_u1C3E != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0367;
					case 2:
						num2 = 12;
						continue;
					case 3:
					{
						int num3 = 0;
						spr\u2077 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("햐朗\uf394\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)) as spr\u2077;
						num4 = 0;
						num2 = 8;
						continue;
					}
					case 4:
						goto IL_0161;
					case 5:
						if (this.ᜃ.ᜈ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)) is spr\u1736)
						{
							num2 = 9;
							continue;
						}
						num2 = 16;
						continue;
					case 6:
					{
						spr\u2077 spr_u;
						if (spr_u.ᜂ(num4) is spr\u2017)
						{
							num2 = 17;
							continue;
						}
						goto IL_0161;
					}
					case 7:
						if (this.ᜃ.ᜆ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_0367;
					case 8:
						goto IL_0201;
					case 9:
						spr_u1C3E = (this.ᜃ.ᜈ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)) as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 13;
						continue;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0304;
						default:
							if (false)
							{
							}
							goto IL_0201;
						}
						break;
					case 11:
						goto IL_0344;
					case 12:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("햐朗\uf394\uf196ﲘ\ue99a\uf89c\uf19e슠욢횤", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_0367;
					case 13:
						goto IL_0344;
					case 14:
					{
						spr\u2077 spr_u;
						if (num4 >= spr_u.ᜈ())
						{
							num2 = 18;
							continue;
						}
						string text = string.Empty;
						num2 = 20;
						continue;
					}
					case 15:
					{
						spr\u2077 spr_u;
						string text = (spr_u.ᜂ(num4) as spr\u22BC).ᜂ().ToString();
						int num3 = int.Parse(text);
						num2 = 4;
						continue;
					}
					case 16:
						if (this.ᜃ.ᜈ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)) is spr\u1C3E)
						{
							num2 = 21;
							continue;
						}
						goto IL_0344;
					case 17:
					{
						spr\u2077 spr_u;
						string text = (spr_u.ᜂ(num4) as spr\u2017).ᜅ();
						int num3;
						dictionary.Add(num3.ToString(), spr\u24C5.ᜅ(text));
						num3++;
						num2 = 19;
						continue;
					}
					case 18:
						goto IL_0226;
					case 19:
						goto IL_0161;
					case 20:
					{
						spr\u2077 spr_u;
						if (spr_u.ᜂ(num4) is spr\u22BC)
						{
							num2 = 15;
							continue;
						}
						num2 = 6;
						continue;
					}
					case 21:
						spr_u1C3E = this.ᜃ.ᜈ(PdfNamedAction.b("풐ﶒ\uf694\uf896ﶘ\uf29a\uf39c\uf89e", num)) as spr\u1C3E;
						num2 = 11;
						continue;
					}
					break;
					IL_0161:
					num4++;
					num2 = 10;
					continue;
					IL_0201:
					num2 = 14;
					continue;
					IL_0304:
					num2 = 5;
					continue;
					IL_0344:
					num2 = 1;
				}
			}
			IL_0226:
			IL_0367:
			if (true)
			{
			}
			return dictionary;
		}
		}
	}

	// Token: 0x0600642E RID: 25646 RVA: 0x004FA074 File Offset: 0x004F9074
	internal static string ᜅ(string A_0)
	{
		int num = 0;
		int num2 = 9;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 1;
				continue;
			case 1:
				if (spr᱅.\u1BAA == null)
				{
					num2 = 5;
					continue;
				}
				goto IL_1532;
			case 2:
			{
				int num3;
				if (spr᱅.\u1BAA.TryGetValue(A_0, out num3))
				{
					num2 = 8;
					continue;
				}
				return A_0;
			}
			case 3:
				goto IL_0FBC;
			case 4:
				num2 = 3;
				continue;
			case 5:
				spr᱅.\u1BAA = new Dictionary<string, int>(154)
				{
					{
						PdfNamedAction.b("ѽ\ue57f\uf081\ueb83", num),
						0
					},
					{
						PdfNamedAction.b("ᅽ\uee7f\ue781", num),
						1
					},
					{
						PdfNamedAction.b("\u0a7d\uf77f\ued81", num),
						2
					},
					{
						PdfNamedAction.b("\u0a7d\ue87f\uf081\ue183\ue385", num),
						3
					},
					{
						PdfNamedAction.b("\u187d\uef7f\uf781\uf683", num),
						4
					},
					{
						PdfNamedAction.b("\u187d\ue97f\uf481\ue183", num),
						5
					},
					{
						PdfNamedAction.b("ൽ\ue97f嬨", num),
						6
					},
					{
						PdfNamedAction.b("ൽ\ue57f\uf481\ue183\ue885", num),
						7
					},
					{
						PdfNamedAction.b("᭽\ue97f\ue581\uec83\uf285", num),
						8
					},
					{
						PdfNamedAction.b("ၽ\ue97f\uec81\ue183", num),
						9
					},
					{
						PdfNamedAction.b("ώ\uf27f\ueb81\uea83\ue185", num),
						10
					},
					{
						PdfNamedAction.b("ώ\uf37f\ue181\ued83\uef85\ueb87\ue389ﺋ\ued8d\ue58fﾑ", num),
						11
					},
					{
						PdfNamedAction.b("ώ\uf37f\ue181\ued83\uef85ﲇ\ue389\ue08b\uea8d\uf58f", num),
						12
					},
					{
						PdfNamedAction.b("ώ\uf37f\uf681\ue183\uf485\ue187黎\ue78b", num),
						13
					},
					{
						PdfNamedAction.b("ώ\uf47f", num),
						14
					},
					{
						PdfNamedAction.b("ώ\uf47f\ueb81\ue883\ue285\ued87", num),
						15
					},
					{
						PdfNamedAction.b("ᱽ\ue17f\ue181\uef83\uf585\ue487\ueb89ﾋ\ue68d", num),
						16
					},
					{
						PdfNamedAction.b("ᱽ\ue17f\uf081", num),
						17
					},
					{
						PdfNamedAction.b("ᱽ\uf27f\ue381\ue783\ue385\ue487\uef89\uea8b揄", num),
						18
					},
					{
						PdfNamedAction.b("ᱽ\uf27f\ue381\ue783\ue385慎\ue389\ueb8b\ue68d\ue48f", num),
						19
					},
					{
						PdfNamedAction.b("ᱽ\uf27f\ue381\ue783\ued85\ued87ﺉ\ue08b\ueb8d\uf68f\ue691", num),
						20
					},
					{
						PdfNamedAction.b("ᱽ\uf27f\ue381\ue783\ued85\ued87ﺉﺋ\ue78d\uf78f晴\ue093", num),
						21
					},
					{
						PdfNamedAction.b("ᱽ\uf27f\ue781\uf283\ue385", num),
						22
					},
					{
						PdfNamedAction.b("ᱽ\uf27f\ued81\uef83\ue385\ue687\ue889\ued8bﲍ", num),
						23
					},
					{
						PdfNamedAction.b("ᱽ\uf57f\uee81\ue883\ue385ﲇ릉", num),
						24
					},
					{
						PdfNamedAction.b("ᵽ\ue17f\uf081\ueb83\ue885", num),
						25
					},
					{
						PdfNamedAction.b("ᵽ\ue37f\ue781\ue083\uef85\ue487\ue689\ued8b", num),
						26
					},
					{
						PdfNamedAction.b("ᵽ\ue57f\ue681\ued83\uea85\ue487\ueb89", num),
						27
					},
					{
						PdfNamedAction.b("ᵽ\ue57f\uec81\uf083", num),
						28
					},
					{
						PdfNamedAction.b("ᵽ\ue97f\uf081\ue783\uf385\ue587\uec89\ue08b\ueb8d\ue88f", num),
						29
					},
					{
						PdfNamedAction.b("ᵽ\uef7f\uee81\ueb83\ue885", num),
						30
					},
					{
						PdfNamedAction.b("ᵽ\uef7f\uef81\ue983\ue785", num),
						31
					},
					{
						PdfNamedAction.b("ᵽ\uef7f\uf281ﶃ\uf485\ue187\ued89\ue48b揄", num),
						32
					},
					{
						PdfNamedAction.b("ᵽ\uf57f\uf081\uf683\ue385\ue687\ue989\uf58b뾍", num),
						33
					},
					{
						PdfNamedAction.b("\u1a7d\ue17f\ue581\ue383\ue385慎", num),
						34
					},
					{
						PdfNamedAction.b("\u1a7d\ue17f\ue581\ue383\ue385慎\uee89\uee8b\ue28d", num),
						35
					},
					{
						PdfNamedAction.b("\u1a7d\ue57f\ue581\uf683\ue385\ued87", num),
						36
					},
					{
						PdfNamedAction.b("\u1a7d\ue97f\ue781\uf683\ue385ﮇ\ue389ﾋ", num),
						37
					},
					{
						PdfNamedAction.b("\u1a7d\ue97f\uf481\ued83\ue285\ued87", num),
						38
					},
					{
						PdfNamedAction.b("\u1a7d\uef7f\uee81\ue883\ue785慎", num),
						39
					},
					{
						PdfNamedAction.b("\u1a7d\uef7f\uf681\ue583\ue585\ueb87\uef89\ue28b揄", num),
						40
					},
					{
						PdfNamedAction.b("\u1a7d\uef7f\uf681\ue883\ue385ﮇ黎\ue58b", num),
						41
					},
					{
						PdfNamedAction.b("᭽\ue17f\ue181\uf183\uf285\ued87", num),
						42
					},
					{
						PdfNamedAction.b("᭽\ue37f\ueb81\uf683\ue585ﶇ\ue789\uea8b\ue28d\uf58f\uea91", num),
						43
					},
					{
						PdfNamedAction.b("᭽\ue47f\ueb81\ue183\uf485\ued87黎\ue58bﶍ", num),
						44
					},
					{
						PdfNamedAction.b("᭽\ue77f\uf081\ue583\uf085\ued87", num),
						45
					},
					{
						PdfNamedAction.b("᭽\uec7f\uee81\ued83\uf685ﮇ\ue389ﾋ", num),
						46
					},
					{
						PdfNamedAction.b("᭽\ued7f\ue681\ue583\uf585\ue087", num),
						47
					},
					{
						PdfNamedAction.b("᭽\uee7f\ue681\ue583\uf585\ue087", num),
						48
					},
					{
						PdfNamedAction.b("᭽\uf17f\uf781\ue583\uea85", num),
						49
					},
					{
						PdfNamedAction.b("᭽\uf47f\uea81", num),
						50
					},
					{
						PdfNamedAction.b("᭽\uf87f\ue181\ue883\ue785\ue587", num),
						51
					},
					{
						PdfNamedAction.b("᭽\uf87f\ue181\ue883\ue785\ue587\uee89\ue38b轢ﺏ", num),
						52
					},
					{
						PdfNamedAction.b("\u187d\ue97f", num),
						53
					},
					{
						PdfNamedAction.b("\u187d\uec7f\ued81\uf683\uef85\ue687", num),
						54
					},
					{
						PdfNamedAction.b("\u187d\uf27f\ue381\ue783\uf285\ue187\ue589\ue28b", num),
						55
					},
					{
						PdfNamedAction.b("\u197d\ue57f\uf081\ue983\ue785\ue687\uee89\uee8b\ue28d\ue38f", num),
						56
					},
					{
						PdfNamedAction.b("\u197d\uf27f\ue381\uf283\ue385", num),
						57
					},
					{
						PdfNamedAction.b("\u197d\uf27f\ue781\ue583\uf285\ued87\uf889", num),
						58
					},
					{
						PdfNamedAction.b("\u197d\uf57f\ueb81\ue883\uea85\ued87\ue789\ue38b揄ﲏ\uf791\uf293\ue295겗", num),
						59
					},
					{
						PdfNamedAction.b("\u197d\uf57f\ueb81\ue883\uea85\ued87\ue789\ue38b揄\ue28fﮑ\uf393ﺕ\uec97꺙", num),
						60
					},
					{
						PdfNamedAction.b("\u197d\uf57f\ueb81\ue883\uf585\ue187\ue489\ueb8b\ue28dﲏ\uf791\uf293\ue295", num),
						61
					},
					{
						PdfNamedAction.b("\u197d\uf57f\ueb81\ue883\uf585\ue187\ue489\ueb8b\ue28d\ue28fﮑ\uf393ﺕ\uec97", num),
						62
					},
					{
						PdfNamedAction.b("ᙽ\uf57f\uec81\ue383\ue785慎ﾉ\ue18b\ue28d\uf18f\ue791\ue093", num),
						63
					},
					{
						PdfNamedAction.b("ᙽ勵\uf281\uec83\ue385\ue687뾉", num),
						64
					},
					{
						PdfNamedAction.b("\u177d\ue17f\ue181\uf183\uf285\ued87", num),
						65
					},
					{
						PdfNamedAction.b("\u177d\ue37f\ueb81\uf683\ue585ﶇ\ue789\uea8b\ue28d\uf58f\uea91", num),
						66
					},
					{
						PdfNamedAction.b("\u177d\ue47f\ueb81\ue183\uf485\ued87黎\ue58bﶍ", num),
						67
					},
					{
						PdfNamedAction.b("\u177d\ue77f\uf081\ue583\uf085\ued87", num),
						68
					},
					{
						PdfNamedAction.b("ች\ue57f\uf181\uf783", num),
						69
					},
					{
						PdfNamedAction.b("ች\uef7f\ue581\ued83\ue585\ue987\ue689\ue28b\ue18d\ue48f", num),
						70
					},
					{
						PdfNamedAction.b("ች\uf37f\uee81\ue583\uf585\ue087", num),
						71
					},
					{
						PdfNamedAction.b("\u137d\ue17f\ue181\uf683\ue985\ue687", num),
						72
					},
					{
						PdfNamedAction.b("\u137d\ue97f\uec81\uf183\uf585", num),
						73
					},
					{
						PdfNamedAction.b("\u137d\uf57f", num),
						74
					},
					{
						PdfNamedAction.b("\u137d\uf57f\uee81\uf083\uef85\uf887\ue689\uf58b", num),
						75
					},
					{
						PdfNamedAction.b("ၽ\uf47f\ueb81\ue883\ue285\ued87", num),
						76
					},
					{
						PdfNamedAction.b("ၽ\uf57f\uef81\ue683\ue385慎黎\ue58b\ue98dﺏ", num),
						77
					},
					{
						PdfNamedAction.b("ᅽ\ue17f\ue181\uf183\uf285\ued87", num),
						78
					},
					{
						PdfNamedAction.b("ᅽ\ue37f\ueb81\uf683\ue585ﶇ\ue789\uea8b\ue28d\uf58f\uea91", num),
						79
					},
					{
						PdfNamedAction.b("ᅽ\ue47f\ueb81\ue183\uf485\ued87黎\ue58bﶍ", num),
						80
					},
					{
						PdfNamedAction.b("ᅽ\ue57f", num),
						81
					},
					{
						PdfNamedAction.b("ᅽ\ue77f\ued81\uea83\ue385\ue387", num),
						82
					},
					{
						PdfNamedAction.b("ᅽ\ue77f\uf081\ue583\uf085\ued87", num),
						83
					},
					{
						PdfNamedAction.b("ᅽ\uee7f\ue781\uec83\ue785\ue487\uec89", num),
						84
					},
					{
						PdfNamedAction.b("ᅽ\uee7f\ue781\uf583\uf385\ue987\uf889\uf88b\ueb8d\ue28f", num),
						85
					},
					{
						PdfNamedAction.b("ᅽ\uee7f\ue781\uf783\uf385\uf887\uef89ﺋ\ue78dﾏ\ue091", num),
						86
					},
					{
						PdfNamedAction.b("ᅽ\uf27f\ue681\ue283\ue385\ue587\ue389\ue28b\ue78dﺏ\uf791", num),
						87
					},
					{
						PdfNamedAction.b("ᅽ\uf27f\ue681\ue983\ue785ﮇ\ue989曆\ue28d憐ﲑ\uf193", num),
						88
					},
					{
						PdfNamedAction.b("ᅽ\uf37f\uee81\ue583\uf585\ue087", num),
						89
					},
					{
						PdfNamedAction.b("ᅽ\uf47f\ueb81\ue883\ue285\ued87", num),
						90
					},
					{
						PdfNamedAction.b("\u0e7d\ue17f\uf081\ue583\ue185慎\ueb89ﲋ\ue68d", num),
						91
					},
					{
						PdfNamedAction.b("\u0e7d\ue17f\uf081\ue183\ue885\ue487\uef89\uea8b揄", num),
						92
					},
					{
						PdfNamedAction.b("\u0e7d\ue17f\uf081\ue183\ue885慎\ue389\ueb8b\ue68d\ue48f", num),
						93
					},
					{
						PdfNamedAction.b("\u0e7d\ue57f\uf081\ue783\ue385\ue687ﺉ", num),
						94
					},
					{
						PdfNamedAction.b("\u0e7d\ue57f\uf081\ued83\ue985\uec87", num),
						95
					},
					{
						PdfNamedAction.b("\u0e7d\ue57f\uf081\ued83\ue985\uec87\ue989\ue98b\ue08d\ue48f\uf791\ue693\uf395ﲗ", num),
						96
					},
					{
						PdfNamedAction.b("\u0e7d\ue57f\uf081\uf083\uee85\ue787ﾉﾋ\uef8dﺏ\uf691", num),
						97
					},
					{
						PdfNamedAction.b("\u0e7d\uec7f\uf781\uf783", num),
						98
					},
					{
						PdfNamedAction.b("\u0e7d\uec7f\uf781\uf783\ueb85\ue187\ue489曆ﶍ", num),
						99
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ue781\uf783\uf285\ue187\ue589\ue28b", num),
						100
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ue781\uf783\uf285\ue187\ue589\ue28b\uea8dﾏ\ue591望", num),
						101
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385\uec87\ue889\ue08b", num),
						102
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385\uec87\ue889\ue08b\uec8d\uf18f\ue191\uf193", num),
						103
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385\uec87\ue889\ue08b\ue28d\uf58f\uf491\ue093", num),
						104
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385\uec87\ue889\ue08bﲍ憐\uf591ﲓ\ue295", num),
						105
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385\ue487\uef89\uea8b揄", num),
						106
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385慎\ue389\ueb8b\ue68d\ue48f", num),
						107
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385ﮇ\ue389\ue28b\ue98dﲏ\uf091\uf593\ue595ﶗ", num),
						108
					},
					{
						PdfNamedAction.b("\u0f7d\uf57f\ued81\uf083\ue385ﮇ\ue389\ue28b\ue98dﲏ\uf791", num),
						109
					},
					{
						PdfNamedAction.b("౽\ue57f\ue581\ued83\uf585ﲇ\uef89ﺋ\ueb8d\uf48f", num),
						110
					},
					{
						PdfNamedAction.b("౽\ue97f\uec81\ue383", num),
						111
					},
					{
						PdfNamedAction.b("ൽ\ue37f\ue381\uf683\ue985\ue687", num),
						112
					},
					{
						PdfNamedAction.b("ൽ\ue57f\ue181\uf083\uef85\ue787\ue489", num),
						113
					},
					{
						PdfNamedAction.b("ൽ\ue57f\uef81\ued83\ue585\ue787\ue689\ue38b\ue08d", num),
						114
					},
					{
						PdfNamedAction.b("ൽ\uec7f\ue381\uf783\uee85", num),
						115
					},
					{
						PdfNamedAction.b("ൽ\uf07f\ue381\ue783\ue385뺇", num),
						116
					},
					{
						PdfNamedAction.b("ൽ\uf07f\ue381\ue783\ue385", num),
						117
					},
					{
						PdfNamedAction.b("\u0b7d\ue47f\ueb81\ue183\uf485\ued87黎\ue58bﶍ", num),
						118
					},
					{
						PdfNamedAction.b("ᙽ勵\uf281\uec83\ue385\ue687", num),
						119
					},
					{
						PdfNamedAction.b("\u0b7d\uee7f\ue681\ue183\uf485ﮇ\ue989\ue38bﲍ\uf58f", num),
						120
					},
					{
						PdfNamedAction.b("ώ\ue47f\ueb81\ue183\uf485\ued87黎\ue58bﶍ", num),
						121
					},
					{
						PdfNamedAction.b("ώ\ued7f\uf281\ue183\uf485ﮇ\ueb89\ue28b\uea8d", num),
						122
					},
					{
						PdfNamedAction.b("㽽\ue47f\ueb81\ue183\uf485\ued87黎\ue58bﶍ", num),
						123
					},
					{
						PdfNamedAction.b("⭽\ue47f\ueb81\ue183\uf485\ued87黎\ue58bﶍ", num),
						124
					},
					{
						PdfNamedAction.b("ώ\uec7f\ue781\ue283", num),
						125
					},
					{
						PdfNamedAction.b("ᱽ\ue57f\uf681", num),
						126
					},
					{
						PdfNamedAction.b("\u197d\ue97f\uef81\ue183\uea85", num),
						127
					},
					{
						PdfNamedAction.b("\u1a7d\ue17f\uee81\ue183\uf285", num),
						128
					},
					{
						PdfNamedAction.b("ᙽ\ue57f", num),
						129
					},
					{
						PdfNamedAction.b("ࡽ\ue17f\uf481", num),
						130
					},
					{
						PdfNamedAction.b("ѽ\ue17fﮁ\ued83\ue885", num),
						131
					},
					{
						PdfNamedAction.b("ᙽ\ue57f\uf681", num),
						132
					},
					{
						PdfNamedAction.b("\u0a7d\ue57f\uf681", num),
						133
					},
					{
						PdfNamedAction.b("ݽ\uef7f\ue681", num),
						134
					},
					{
						PdfNamedAction.b("ᕽ\ue17f\ue481", num),
						135
					},
					{
						PdfNamedAction.b("\u187d\ue97f\uec81\ue583\uea85\ue387\ueb89\uea8b", num),
						136
					},
					{
						PdfNamedAction.b("ች\ue17f\uef81\ue183\ue285", num),
						137
					},
					{
						PdfNamedAction.b("\u137d\ue57f\uef81", num),
						138
					},
					{
						PdfNamedAction.b("\u187d\ue97f\uec81\ue583\uea85\ue587\uef89\ue18b", num),
						139
					},
					{
						PdfNamedAction.b("ၽ\uf57f\uec81", num),
						140
					},
					{
						PdfNamedAction.b("\u187d\ue97f\uec81\ue583\uea85\ue687ﾉ\ue28b", num),
						141
					},
					{
						PdfNamedAction.b("ൽ\ue17f\uef81\ue183\ued85\ue087", num),
						142
					},
					{
						PdfNamedAction.b("ώ勵\ueb81\uea83", num),
						143
					},
					{
						PdfNamedAction.b("\u0e7d\ue57f", num),
						144
					},
					{
						PdfNamedAction.b("\u187d\ue97f\uec81\ue583\uea85\uf887\uef89", num),
						145
					},
					{
						PdfNamedAction.b("\u0a7d\uf37f\ue381\ue083\uef85", num),
						146
					},
					{
						PdfNamedAction.b("\u187d\ue97f\uec81\ue583\uea85ﲇ黎\ued8b\uea8d憐", num),
						147
					},
					{
						PdfNamedAction.b("\u0f7d\uef7f\ue481", num),
						148
					},
					{
						PdfNamedAction.b("౽\ue57f\uf181\uec83", num),
						149
					},
					{
						PdfNamedAction.b("ൽ\ue87f\ueb81\uea83", num),
						150
					},
					{
						PdfNamedAction.b("\u0a7d\ue17f\uf481", num),
						151
					},
					{
						PdfNamedAction.b("\u137d\ue17f\uf381\ue583\ue085", num),
						152
					},
					{
						PdfNamedAction.b("\u0e7d\ue17f\uf181\ue183\uf785", num),
						153
					}
				};
				num2 = 6;
				continue;
			case 6:
				goto IL_1532;
			case 7:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_1484;
				case 1:
					goto IL_190D;
				case 2:
					goto IL_19E6;
				case 3:
					goto IL_16C9;
				case 4:
					goto IL_177D;
				case 5:
					goto IL_193A;
				case 6:
					goto IL_12E0;
				case 7:
					goto IL_1723;
				case 8:
					goto IL_178C;
				case 9:
					goto IL_1466;
				case 10:
					goto IL_18E0;
				case 11:
					goto IL_191C;
				case 12:
					goto IL_179B;
				case 13:
					goto IL_1475;
				case 14:
					goto IL_1493;
				case 15:
					goto IL_00AE;
				case 16:
					goto IL_1394;
				case 17:
					goto IL_12C2;
				case 18:
					goto IL_15AC;
				case 19:
					goto IL_100C;
				case 20:
					goto IL_0ED7;
				case 21:
					goto IL_12EF;
				case 22:
					goto IL_1958;
				case 23:
					goto IL_1358;
				case 24:
					goto IL_18D1;
				case 25:
					goto IL_0EC8;
				case 26:
					goto IL_192B;
				case 27:
					goto IL_184A;
				case 28:
					goto IL_0090;
				case 29:
					goto IL_0F57;
				case 30:
					goto IL_1457;
				case 31:
					goto IL_0EE6;
				case 32:
					goto IL_130D;
				case 33:
					goto IL_00EA;
				case 34:
					goto IL_12B3;
				case 35:
					goto IL_0F93;
				case 36:
					goto IL_0F84;
				case 37:
					goto IL_17F5;
				case 38:
					goto IL_19B2;
				case 39:
					goto IL_16D8;
				case 40:
					goto IL_1633;
				case 41:
					goto IL_0F75;
				case 42:
					goto IL_1886;
				case 43:
					goto IL_1985;
				case 44:
					goto IL_0F48;
				case 45:
					goto IL_15E8;
				case 46:
					goto IL_1741;
				case 47:
					goto IL_1831;
				case 48:
					goto IL_0FD0;
				case 49:
					goto IL_158E;
				case 50:
					goto IL_14DE;
				case 51:
					goto IL_1376;
				case 52:
					goto IL_0FEE;
				case 53:
					goto IL_14A2;
				case 54:
					goto IL_1642;
				case 55:
					goto IL_1895;
				case 56:
					goto IL_13D0;
				case 57:
					goto IL_0F2A;
				case 58:
					goto IL_0F1B;
				case 59:
					goto IL_1750;
				case 60:
					goto IL_1949;
				case 61:
					goto IL_1714;
				case 62:
					goto IL_13C1;
				case 63:
					goto IL_13DF;
				case 64:
					goto IL_141B;
				case 65:
					goto IL_0117;
				case 66:
					goto IL_157F;
				case 67:
					goto IL_18EF;
				case 68:
					goto IL_176E;
				case 69:
					goto IL_140C;
				case 70:
					goto IL_0FC1;
				case 71:
					goto IL_1570;
				case 72:
					goto IL_1804;
				case 73:
					goto IL_159D;
				case 74:
					goto IL_18C2;
				case 75:
					goto IL_1705;
				case 76:
					goto IL_0FA2;
				case 77:
					goto IL_17D7;
				case 78:
					goto IL_14ED;
				case 79:
					goto IL_1A13;
				case 80:
					goto IL_1615;
				case 81:
					goto IL_13EE;
				case 82:
					goto IL_1385;
				case 83:
					goto IL_19A3;
				case 84:
					goto IL_1448;
				case 85:
					goto IL_0081;
				case 86:
					goto IL_13B2;
				case 87:
					goto IL_1561;
				case 88:
					goto IL_1A04;
				case 89:
					goto IL_00DB;
				case 90:
					goto IL_142A;
				case 91:
					goto IL_1367;
				case 92:
					goto IL_12FE;
				case 93:
					goto IL_1994;
				case 94:
					goto IL_168D;
				case 95:
					goto IL_1859;
				case 96:
					goto IL_1660;
				case 97:
					goto IL_0F39;
				case 98:
					goto IL_15CA;
				case 99:
					goto IL_14CF;
				case 100:
					goto IL_15D9;
				case 101:
					goto IL_17C8;
				case 102:
					goto IL_14C0;
				case 103:
					goto IL_169C;
				case 104:
					goto IL_00BD;
				case 105:
					goto IL_14B1;
				case 106:
					goto IL_0056;
				case 107:
					goto IL_16E7;
				case 108:
					goto IL_167E;
				case 109:
					goto IL_1606;
				case 110:
					goto IL_1651;
				case 111:
					goto IL_17AA;
				case 112:
					goto IL_14FC;
				case 113:
					goto IL_0FDF;
				case 114:
					goto IL_132B;
				case 115:
					goto IL_13A3;
				case 116:
					goto IL_16AB;
				case 117:
					goto IL_1624;
				case 118:
					goto IL_12D1;
				case 119:
					goto IL_1732;
				case 120:
					goto IL_1439;
				case 121:
					goto IL_0F0C;
				case 122:
					goto IL_18B3;
				case 123:
					goto IL_19F5;
				case 124:
					goto IL_009F;
				case 125:
					goto IL_0F66;
				case 126:
					goto IL_1967;
				case 127:
					goto IL_131C;
				case 128:
					goto IL_133A;
				case 129:
					goto IL_15BB;
				case 130:
					goto IL_15F7;
				case 131:
					goto IL_0FFD;
				case 132:
					goto IL_1976;
				case 133:
					goto IL_00F9;
				case 134:
					goto IL_1349;
				case 135:
					goto IL_18FE;
				case 136:
					goto IL_17B9;
				case 137:
					goto IL_0EFD;
				case 138:
					goto IL_166F;
				case 139:
					goto IL_00CC;
				case 140:
					goto IL_12A4;
				case 141:
					goto IL_13FD;
				case 142:
					goto IL_1813;
				case 143:
					goto IL_16BA;
				case 144:
					goto IL_18A4;
				case 145:
					goto IL_1877;
				case 146:
					goto IL_17E6;
				case 147:
					goto IL_16F6;
				case 148:
					goto IL_1868;
				case 149:
					goto IL_0108;
				case 150:
					goto IL_19D7;
				case 151:
					goto IL_1822;
				case 152:
					goto IL_19C1;
				case 153:
					goto IL_175F;
				default:
					num2 = 4;
					continue;
				}
				break;
			}
			case 8:
				num2 = 7;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 0;
				continue;
			}
			return A_0;
			IL_1532:
			num2 = 2;
		}
		IL_0056:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_158E:
			return PdfNamedAction.b("䍽", num);
		default:
			if (false)
			{
			}
			return PdfNamedAction.b("晝", num);
		}
		IL_0081:
		return PdfNamedAction.b("佽꽿뚁", num);
		IL_0090:
		return PdfNamedAction.b("\udc7d", num);
		IL_009F:
		return PdfNamedAction.b("ꉽ", num);
		IL_00AE:
		return PdfNamedAction.b("鵽", num);
		IL_00BD:
		return PdfNamedAction.b("扝", num);
		IL_00CC:
		return PdfNamedAction.b("齸", num);
		IL_00DB:
		return PdfNamedAction.b("虽", num);
		IL_00EA:
		return PdfNamedAction.b("\uda7d", num);
		IL_00F9:
		return PdfNamedAction.b("\ua678", num);
		IL_0108:
		return PdfNamedAction.b("陸", num);
		IL_0117:
		return PdfNamedAction.b("鍽", num);
		IL_0EC8:
		return PdfNamedAction.b("륿", num);
		IL_0ED7:
		return PdfNamedAction.b("╽", num);
		IL_0EE6:
		if (true)
		{
		}
		return PdfNamedAction.b("剽", num);
		IL_0EFD:
		return PdfNamedAction.b("ꉸ", num);
		IL_0F0C:
		return PdfNamedAction.b("驽", num);
		IL_0F1B:
		return PdfNamedAction.b("䁽", num);
		IL_0F2A:
		return PdfNamedAction.b("ṽ", num);
		IL_0F39:
		return PdfNamedAction.b("九", num);
		IL_0F48:
		return PdfNamedAction.b("镽", num);
		IL_0F57:
		return PdfNamedAction.b("롿", num);
		IL_0F66:
		return PdfNamedAction.b("깸", num);
		IL_0F75:
		return PdfNamedAction.b("佼", num);
		IL_0F84:
		return PdfNamedAction.b("칽", num);
		IL_0F93:
		return PdfNamedAction.b("彝", num);
		IL_0FA2:
		return PdfNamedAction.b("载", num);
		IL_0FBC:
		return A_0;
		IL_0FC1:
		return PdfNamedAction.b("퉽", num);
		IL_0FD0:
		return PdfNamedAction.b("浝", num);
		IL_0FDF:
		return PdfNamedAction.b("\ud97d", num);
		IL_0FEE:
		return PdfNamedAction.b("\udf7d", num);
		IL_0FFD:
		return PdfNamedAction.b("\ua878", num);
		IL_100C:
		return PdfNamedAction.b("ͽ", num);
		IL_12A4:
		return PdfNamedAction.b("鹸", num);
		IL_12B3:
		return PdfNamedAction.b("幝", num);
		IL_12C2:
		return PdfNamedAction.b("ɽ", num);
		IL_12D1:
		return PdfNamedAction.b("艽", num);
		IL_12E0:
		return PdfNamedAction.b("䡽", num);
		IL_12EF:
		return PdfNamedAction.b("⍽", num);
		IL_12FE:
		return PdfNamedAction.b("噽", num);
		IL_130D:
		return PdfNamedAction.b("흽", num);
		IL_131C:
		return PdfNamedAction.b("걸", num);
		IL_132B:
		return PdfNamedAction.b("䕽", num);
		IL_133A:
		return PdfNamedAction.b("굸", num);
		IL_1349:
		return PdfNamedAction.b("ꝸ", num);
		IL_1358:
		return PdfNamedAction.b("ɽ", num);
		IL_1367:
		return PdfNamedAction.b("졽", num);
		IL_1376:
		return PdfNamedAction.b("彽", num);
		IL_1385:
		return PdfNamedAction.b("ꕿ", num);
		IL_1394:
		return PdfNamedAction.b("≽", num);
		IL_13A3:
		return PdfNamedAction.b("兽", num);
		IL_13B2:
		return PdfNamedAction.b("읽", num);
		IL_13C1:
		return PdfNamedAction.b("䑝", num);
		IL_13D0:
		return PdfNamedAction.b("ꅽ", num);
		IL_13DF:
		return PdfNamedAction.b("ꍿ", num);
		IL_13EE:
		return PdfNamedAction.b("ᅽ\ue57f", num);
		IL_13FD:
		return PdfNamedAction.b("ꅸ", num);
		IL_140C:
		return PdfNamedAction.b("䉽", num);
		IL_141B:
		return PdfNamedAction.b("卽", num);
		IL_142A:
		return PdfNamedAction.b("譽", num);
		IL_1439:
		return PdfNamedAction.b("ⅽ", num);
		IL_1448:
		return PdfNamedAction.b("佽꽿낁", num);
		IL_1457:
		return PdfNamedAction.b("䑽", num);
		IL_1466:
		return PdfNamedAction.b("䝽", num);
		IL_1475:
		return PdfNamedAction.b("命", num);
		IL_1484:
		return PdfNamedAction.b("乽", num);
		IL_1493:
		return PdfNamedAction.b("㹽", num);
		IL_14A2:
		return PdfNamedAction.b("\u187d\uec7f", num);
		IL_14B1:
		return PdfNamedAction.b("捝", num);
		IL_14C0:
		return PdfNamedAction.b("屽", num);
		IL_14CF:
		return PdfNamedAction.b("콽", num);
		IL_14DE:
		return PdfNamedAction.b("蹽", num);
		IL_14ED:
		return PdfNamedAction.b("赽", num);
		IL_14FC:
		return PdfNamedAction.b("ὼ", num);
		IL_1561:
		return PdfNamedAction.b("푽", num);
		IL_1570:
		return PdfNamedAction.b("㱼", num);
		IL_157F:
		return PdfNamedAction.b("遽", num);
		IL_159D:
		return PdfNamedAction.b("江", num);
		IL_15AC:
		return PdfNamedAction.b("ս", num);
		IL_15BB:
		return PdfNamedAction.b("꩸", num);
		IL_15CA:
		return PdfNamedAction.b("啽", num);
		IL_15D9:
		return PdfNamedAction.b("䅽", num);
		IL_15E8:
		return PdfNamedAction.b("陽", num);
		IL_15F7:
		return PdfNamedAction.b("ꭸ", num);
		IL_1606:
		return PdfNamedAction.b("好", num);
		IL_1615:
		return PdfNamedAction.b("衽", num);
		IL_1624:
		return PdfNamedAction.b("幽", num);
		IL_1633:
		return PdfNamedAction.b("ꝿ", num);
		IL_1642:
		return PdfNamedAction.b("\uec7c", num);
		IL_1651:
		return PdfNamedAction.b("큽", num);
		IL_1660:
		return PdfNamedAction.b("쥽", num);
		IL_166F:
		return PdfNamedAction.b("ꁸ", num);
		IL_167E:
		return PdfNamedAction.b("摝", num);
		IL_168D:
		return PdfNamedAction.b("孽", num);
		IL_169C:
		return PdfNamedAction.b("恝", num);
		IL_16AB:
		return PdfNamedAction.b("幽", num);
		IL_16BA:
		return PdfNamedAction.b("鱸", num);
		IL_16C9:
		return PdfNamedAction.b("䵽", num);
		IL_16D8:
		return PdfNamedAction.b("婽", num);
		IL_16E7:
		return PdfNamedAction.b("杝", num);
		IL_16F6:
		return PdfNamedAction.b("魸", num);
		IL_1705:
		return PdfNamedAction.b("\ua97d", num);
		IL_1714:
		return PdfNamedAction.b("䝝", num);
		IL_1723:
		return PdfNamedAction.b("䥽", num);
		IL_1732:
		return PdfNamedAction.b("卽", num);
		IL_1741:
		return PdfNamedAction.b("偽깿겁", num);
		IL_1750:
		return PdfNamedAction.b("핽", num);
		IL_175F:
		return PdfNamedAction.b("幽", num);
		IL_176E:
		return PdfNamedAction.b("鉽", num);
		IL_177D:
		return PdfNamedAction.b("䩽", num);
		IL_178C:
		return PdfNamedAction.b("䙽", num);
		IL_179B:
		return PdfNamedAction.b("}", num);
		IL_17AA:
		return PdfNamedAction.b("ꑿ", num);
		IL_17B9:
		return PdfNamedAction.b("ꑸ", num);
		IL_17C8:
		return PdfNamedAction.b("셽", num);
		IL_17D7:
		return PdfNamedAction.b("嵽", num);
		IL_17E6:
		return PdfNamedAction.b("顸", num);
		IL_17F5:
		return PdfNamedAction.b("홽", num);
		IL_1804:
		return PdfNamedAction.b("텽", num);
		IL_1813:
		return PdfNamedAction.b("齸", num);
		IL_1822:
		return PdfNamedAction.b("걸", num);
		IL_1831:
		return PdfNamedAction.b("橝鑟", num);
		IL_184A:
		return PdfNamedAction.b("왽", num);
		IL_1859:
		return PdfNamedAction.b("偽", num);
		IL_1868:
		return PdfNamedAction.b("饸", num);
		IL_1877:
		return PdfNamedAction.b("鵸", num);
		IL_1886:
		return PdfNamedAction.b("靽", num);
		IL_1895:
		return PdfNamedAction.b("㩝", num);
		IL_18A4:
		return PdfNamedAction.b("驸", num);
		IL_18B3:
		return PdfNamedAction.b("塽", num);
		IL_18C2:
		return PdfNamedAction.b("쉾", num);
		IL_18D1:
		return PdfNamedAction.b("屝", num);
		IL_18E0:
		return PdfNamedAction.b("魽", num);
		IL_18EF:
		return PdfNamedAction.b("酽", num);
		IL_18FE:
		return PdfNamedAction.b("ꕸ", num);
		IL_190D:
		return PdfNamedAction.b("佽", num);
		IL_191C:
		return PdfNamedAction.b("⁽", num);
		IL_192B:
		return PdfNamedAction.b("饽", num);
		IL_193A:
		return PdfNamedAction.b("䭽", num);
		IL_1949:
		return PdfNamedAction.b("약", num);
		IL_1958:
		return PdfNamedAction.b("ꙿ", num);
		IL_1967:
		return PdfNamedAction.b("꽸", num);
		IL_1976:
		return PdfNamedAction.b("ꥸ", num);
		IL_1985:
		return PdfNamedAction.b("鑽", num);
		IL_1994:
		return PdfNamedAction.b("坽", num);
		IL_19A3:
		return PdfNamedAction.b("豽", num);
		IL_19B2:
		return PdfNamedAction.b("襽", num);
		IL_19C1:
		string text = "";
		return text + '\u0013';
		IL_19D7:
		return PdfNamedAction.b("靸", num);
		IL_19E6:
		return PdfNamedAction.b("䱽", num);
		IL_19F5:
		return PdfNamedAction.b("멽", num);
		IL_1A04:
		return PdfNamedAction.b("쑽", num);
		IL_1A13:
		return PdfNamedAction.b("詽", num);
	}

	// Token: 0x0600642F RID: 25647 RVA: 0x004FBAA4 File Offset: 0x004FAAA4
	private string ᜄ(string A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				bool flag = false;
				bool flag2 = true;
				int num2 = 67;
				for (;;)
				{
					int num5;
					string text2;
					string text3;
					string text4;
					string text5;
					string text6;
					int num10;
					switch (num2)
					{
					case 0:
					{
						char c;
						if (c != 'f')
						{
							num2 = 125;
							continue;
						}
						text += this.ᜈ()[12.0];
						num2 = 11;
						continue;
					}
					case 1:
					{
						char c2;
						if (this.ᜈ().ContainsKey((double)c2))
						{
							num2 = 106;
							continue;
						}
						goto IL_0D36;
					}
					case 2:
						goto IL_0D36;
					case 3:
					{
						char c3;
						switch (c3)
						{
						case 'r':
							text += this.ᜈ()[13.0];
							num2 = 101;
							continue;
						case 's':
						case 'u':
							goto IL_0B94;
						case 't':
							text += this.ᜈ()[9.0];
							num2 = 105;
							continue;
						case 'v':
							text += this.ᜈ()[11.0];
							num2 = 99;
							continue;
						default:
							num2 = 23;
							continue;
						}
						break;
					}
					case 4:
						if (flag2)
						{
							num2 = 28;
							continue;
						}
						goto IL_0A33;
					case 5:
					{
						char c2;
						text += c2;
						num2 = 72;
						continue;
					}
					case 6:
						num2 = 88;
						continue;
					case 7:
						num2 = 13;
						continue;
					case 8:
						num2 = 14;
						continue;
					case 9:
					{
						int num3;
						if (num3 >= A_0.Length)
						{
							num2 = 89;
							continue;
						}
						char c4 = A_0[num3];
						List<byte> list;
						list.Add((byte)c4);
						num3++;
						num2 = 115;
						continue;
					}
					case 10:
						goto IL_0D36;
					case 11:
						goto IL_0D36;
					case 12:
						goto IL_0B61;
					case 13:
					{
						char c3;
						switch (c3)
						{
						case 'a':
							text += this.ᜈ()[7.0];
							num2 = 114;
							continue;
						case 'b':
							text += this.ᜈ()[8.0];
							num2 = 46;
							continue;
						default:
							num2 = 34;
							continue;
						}
						break;
					}
					case 14:
					{
						char c3;
						if (c3 != 'n')
						{
							num2 = 64;
							continue;
						}
						text += this.ᜈ()[10.0];
						num2 = 16;
						continue;
					}
					case 15:
						num2 = 93;
						continue;
					case 16:
						goto IL_0EA1;
					case 17:
					{
						char c3;
						if (c3 != '\0')
						{
							num2 = 7;
							continue;
						}
						num2 = 66;
						continue;
					}
					case 18:
					{
						int num4;
						num4++;
						num2 = 41;
						continue;
					}
					case 19:
						goto IL_04F7;
					case 20:
						goto IL_0609;
					case 21:
					{
						char c5;
						if (this.ᜈ().ContainsKey((double)c5))
						{
							num2 = 44;
							continue;
						}
						text = string.Empty;
						flag2 = false;
						goto IL_03C2;
					}
					case 22:
						goto IL_0D36;
					case 23:
						num2 = 30;
						continue;
					case 24:
						goto IL_0B94;
					case 25:
						goto IL_0609;
					case 26:
						num2 = 48;
						continue;
					case 27:
					{
						char c3;
						if (c3 != 'f')
						{
							num2 = 8;
							continue;
						}
						text += this.ᜈ()[12.0];
						num2 = 120;
						continue;
					}
					case 28:
						return text;
					case 29:
						num2 = 17;
						continue;
					case 30:
						goto IL_0B94;
					case 31:
						num2 = 127;
						continue;
					case 32:
						goto IL_03FF;
					case 33:
						goto IL_04F7;
					case 34:
						num2 = 24;
						continue;
					case 35:
					{
						char c2;
						if (c2 != '\0')
						{
							num2 = 113;
							continue;
						}
						goto IL_0609;
					}
					case 36:
						goto IL_0D36;
					case 37:
						goto IL_0C82;
					case 38:
						goto IL_0609;
					case 39:
					{
						char c;
						if (c <= 'b')
						{
							num2 = 126;
							continue;
						}
						num2 = 0;
						continue;
					}
					case 40:
					{
						char c2;
						if (c2 == '\\')
						{
							num2 = 78;
							continue;
						}
						num2 = 81;
						continue;
					}
					case 41:
						goto IL_0B61;
					case 42:
					{
						byte[] bytes;
						if (num5 >= bytes.Length)
						{
							num2 = 109;
							continue;
						}
						text2 = this.ᜈ()[(double)bytes[num5]];
						num2 = 45;
						continue;
					}
					case 43:
					{
						char c2;
						text3 = this.ᜈ()[(double)c2];
						num2 = 71;
						continue;
					}
					case 44:
					{
						char c5;
						text4 = this.ᜈ()[(double)c5];
						num2 = 90;
						continue;
					}
					case 45:
						if (text2.Contains(PdfNamedAction.b("뢆", num)))
						{
							num2 = 50;
							continue;
						}
						goto IL_0FC4;
					case 46:
						goto IL_0EA1;
					case 47:
						goto IL_038F;
					case 48:
						if (!flag)
						{
							num2 = 112;
							continue;
						}
						goto IL_0464;
					case 49:
					{
						char c2;
						if (c2 != '\0')
						{
							num2 = 5;
							continue;
						}
						goto IL_0609;
					}
					case 50:
					{
						int num6 = text2.IndexOf(PdfNamedAction.b("뢆", num));
						text2 = text2.Remove(num6, 1);
						num2 = 58;
						continue;
					}
					case 51:
						flag = true;
						num2 = 134;
						continue;
					case 52:
					{
						char c2;
						text += this.ᜈ()[(double)c2];
						num2 = 116;
						continue;
					}
					case 53:
						num5 = 0;
						num2 = 19;
						continue;
					case 54:
						goto IL_03FF;
					case 55:
						goto IL_0B11;
					case 56:
					{
						char c2;
						char c = c2;
						num2 = 39;
						continue;
					}
					case 57:
						if (this.ᜇ().Count > 0)
						{
							num2 = 65;
							continue;
						}
						goto IL_0733;
					case 58:
						goto IL_0FC4;
					case 59:
						if ((text5 = text) == null)
						{
							num2 = 62;
							continue;
						}
						goto IL_032C;
					case 60:
					{
						char c2;
						if (this.ᜈ().ContainsKey((double)c2))
						{
							num2 = 52;
							continue;
						}
						goto IL_0EA1;
					}
					case 61:
					{
						char c;
						switch (c)
						{
						case 'r':
							text += this.ᜈ()[13.0];
							num2 = 22;
							continue;
						case 's':
						case 'u':
							goto IL_0AB5;
						case 't':
							text += this.ᜈ()[9.0];
							num2 = 77;
							continue;
						case 'v':
							text += this.ᜈ()[11.0];
							num2 = 10;
							continue;
						default:
							num2 = 31;
							continue;
						}
						break;
					}
					case 62:
						text5 = "";
						goto IL_032C;
					case 63:
					{
						bool flag3;
						if (flag3)
						{
							num2 = 53;
							continue;
						}
						num2 = 129;
						continue;
					}
					case 64:
						num2 = 3;
						continue;
					case 65:
					{
						char c2;
						text += this.ᜃ(c2.ToString());
						num2 = 25;
						continue;
					}
					case 66:
						if ((text6 = text) == null)
						{
							num2 = 79;
							continue;
						}
						goto IL_0928;
					case 67:
						if (flag2)
						{
							num2 = 74;
							continue;
						}
						goto IL_0A33;
					case 68:
						num2 = 57;
						continue;
					case 69:
					{
						char c3;
						if (c3 <= 'b')
						{
							num2 = 29;
							continue;
						}
						num2 = 27;
						continue;
					}
					case 70:
					{
						char c2;
						if (c2 == '\\')
						{
							num2 = 82;
							continue;
						}
						goto IL_0EFB;
					}
					case 71:
						if (text3.Contains(PdfNamedAction.b("뢆", num)))
						{
							num2 = 131;
							continue;
						}
						goto IL_0C66;
					case 72:
						goto IL_0609;
					case 73:
						flag = true;
						num2 = 38;
						continue;
					case 74:
					{
						text = string.Empty;
						string text7 = this.ᜂ(A_0);
						List<byte> list = new List<byte>();
						int num3 = 0;
						num2 = 47;
						continue;
					}
					case 75:
					{
						int num4;
						string text8;
						if (num4 >= text8.Length)
						{
							if (true)
							{
							}
							num2 = 37;
							continue;
						}
						char c5 = text8[num4];
						num2 = 21;
						continue;
					}
					case 76:
						goto IL_0C82;
					case 77:
						goto IL_0D36;
					case 78:
						flag = true;
						num2 = 83;
						continue;
					case 79:
						text6 = "";
						goto IL_0928;
					case 80:
						if (flag)
						{
							num2 = 56;
							continue;
						}
						num2 = 111;
						continue;
					case 81:
						if (this.ᜇ() != null)
						{
							num2 = 68;
							continue;
						}
						goto IL_0733;
					case 82:
						num2 = 128;
						continue;
					case 83:
						goto IL_0609;
					case 84:
						if (!flag)
						{
							num2 = 43;
							continue;
						}
						goto IL_033E;
					case 85:
					{
						bool flag3 = false;
						num2 = 122;
						continue;
					}
					case 86:
						goto IL_0E23;
					case 87:
					{
						int num7;
						if (this.ᜈ().ContainsKey((double)num7))
						{
							num2 = 108;
							continue;
						}
						goto IL_033E;
					}
					case 88:
						goto IL_0AB5;
					case 89:
					{
						List<byte> list;
						string text7 = Encoding.BigEndianUnicode.GetString(list.ToArray());
						string text8 = text7;
						int num4 = 0;
						num2 = 12;
						continue;
					}
					case 90:
						if (text4.Contains(PdfNamedAction.b("뢆", num)))
						{
							num2 = 92;
							continue;
						}
						goto IL_0D49;
					case 91:
					{
						int num7;
						if (num7 > 256)
						{
							num2 = 26;
							continue;
						}
						goto IL_0464;
					}
					case 92:
					{
						int num8 = text4.IndexOf(PdfNamedAction.b("뢆", num));
						text4 = text4.Remove(num8, 1);
						num2 = 102;
						continue;
					}
					case 93:
						if (this.ᜇ().Count > 0)
						{
							num2 = 132;
							continue;
						}
						goto IL_08F0;
					case 94:
					{
						char c;
						if (c != '\0')
						{
							num2 = 137;
							continue;
						}
						num2 = 59;
						continue;
					}
					case 95:
					{
						char c2;
						char c3 = c2;
						num2 = 69;
						continue;
					}
					case 96:
					{
						byte[] bytes;
						int num9;
						if (!this.ᜈ().ContainsKey((double)bytes[num9]))
						{
							num2 = 85;
							continue;
						}
						num9++;
						num2 = 32;
						continue;
					}
					case 97:
						goto IL_0D36;
					case 98:
					{
						if (num10 >= A_0.Length)
						{
							num2 = 130;
							continue;
						}
						char c2 = A_0[num10];
						int num7 = (int)c2;
						num2 = 70;
						continue;
					}
					case 99:
						goto IL_0EA1;
					case 100:
						num2 = 61;
						continue;
					case 101:
						goto IL_0EA1;
					case 102:
						goto IL_0D49;
					case 103:
						goto IL_0609;
					case 104:
					{
						char c;
						if (c != 'n')
						{
							num2 = 100;
							continue;
						}
						text += this.ᜈ()[10.0];
						num2 = 2;
						continue;
					}
					case 105:
						goto IL_0EA1;
					case 106:
					{
						char c2;
						text += this.ᜈ()[(double)c2];
						num2 = 36;
						continue;
					}
					case 107:
						goto IL_0609;
					case 108:
						num2 = 84;
						continue;
					case 109:
						flag = false;
						num2 = 124;
						continue;
					case 110:
						goto IL_0D36;
					case 111:
					{
						char c2;
						if (c2 == '\\')
						{
							num2 = 51;
							continue;
						}
						num2 = 138;
						continue;
					}
					case 112:
					{
						char c2;
						byte[] bytes = Encoding.BigEndianUnicode.GetBytes(new char[] { c2 });
						bool flag3 = true;
						int num9 = 0;
						num2 = 54;
						continue;
					}
					case 113:
					{
						char c2;
						text += c2;
						num2 = 135;
						continue;
					}
					case 114:
						goto IL_0EA1;
					case 115:
						goto IL_038F;
					case 116:
						goto IL_0EA1;
					case 117:
						goto IL_0EA1;
					case 118:
						goto IL_0E23;
					case 119:
						goto IL_0C66;
					case 120:
						goto IL_0EA1;
					case 121:
					{
						byte[] bytes;
						int num9;
						if (num9 >= bytes.Length)
						{
							num2 = 55;
							continue;
						}
						num2 = 96;
						continue;
					}
					case 122:
						goto IL_0B11;
					case 123:
						goto IL_0609;
					case 124:
						goto IL_0609;
					case 125:
						num2 = 104;
						continue;
					case 126:
						num2 = 94;
						continue;
					case 127:
						goto IL_0AB5;
					case 128:
						if (!flag)
						{
							num2 = 73;
							continue;
						}
						goto IL_0EFB;
					case 129:
						if (flag)
						{
							num2 = 95;
							continue;
						}
						num2 = 40;
						continue;
					case 130:
						return text;
					case 131:
					{
						int num11 = text3.IndexOf(PdfNamedAction.b("뢆", num));
						text3 = text3.Remove(num11, 1);
						num2 = 119;
						continue;
					}
					case 132:
					{
						char c2;
						text += this.ᜃ(c2.ToString());
						num2 = 107;
						continue;
					}
					case 133:
						goto IL_0D36;
					case 134:
						goto IL_0609;
					case 135:
						goto IL_0609;
					case 136:
					{
						char c;
						switch (c)
						{
						case 'a':
							text += this.ᜈ()[7.0];
							num2 = 97;
							continue;
						case 'b':
							text += this.ᜈ()[8.0];
							num2 = 110;
							continue;
						default:
							num2 = 6;
							continue;
						}
						break;
					}
					case 137:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03C2;
						default:
							if (false)
							{
							}
							num2 = 136;
							continue;
						}
						break;
					case 138:
						if (this.ᜇ() != null)
						{
							num2 = 15;
							continue;
						}
						goto IL_08F0;
					}
					break;
					IL_032C:
					text = text5;
					num2 = 133;
					continue;
					IL_033E:
					num2 = 91;
					continue;
					IL_038F:
					num2 = 9;
					continue;
					IL_03C2:
					num2 = 76;
					continue;
					IL_03FF:
					num2 = 121;
					continue;
					IL_0464:
					num2 = 80;
					continue;
					IL_04F7:
					num2 = 42;
					continue;
					IL_0609:
					num10++;
					num2 = 118;
					continue;
					IL_0733:
					num2 = 35;
					continue;
					IL_08F0:
					num2 = 49;
					continue;
					IL_0928:
					text = text6;
					num2 = 117;
					continue;
					IL_0A33:
					num10 = 0;
					num2 = 86;
					continue;
					IL_0AB5:
					num2 = 1;
					continue;
					IL_0B11:
					num2 = 63;
					continue;
					IL_0B61:
					num2 = 75;
					continue;
					IL_0B94:
					num2 = 60;
					continue;
					IL_0C66:
					text += text3;
					flag = false;
					num2 = 103;
					continue;
					IL_0C82:
					num2 = 4;
					continue;
					IL_0D36:
					flag = false;
					num2 = 123;
					continue;
					IL_0D49:
					text += text4;
					num2 = 18;
					continue;
					IL_0E23:
					num2 = 98;
					continue;
					IL_0EA1:
					flag = false;
					num2 = 20;
					continue;
					IL_0EFB:
					num2 = 87;
					continue;
					IL_0FC4:
					text += text2;
					num5++;
					num2 = 33;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06006430 RID: 25648 RVA: 0x004FCB4C File Offset: 0x004FBB4C
	private string ᜃ(string A_0)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				bool flag = false;
				int num = 0;
				int num2 = 24;
				for (;;)
				{
					char c;
					string text2;
					switch (num2)
					{
					case 0:
						if (c != 'n')
						{
							num2 = 4;
							continue;
						}
						text += this.ᜈ()[10.0];
						num2 = 22;
						continue;
					case 1:
						text2 = "";
						goto IL_0332;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012A;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 3:
					{
						char c2;
						if (c2 == '\\')
						{
							num2 = 11;
							continue;
						}
						text += c2;
						num2 = 34;
						continue;
					}
					case 4:
						num2 = 36;
						continue;
					case 5:
						num2 = 15;
						continue;
					case 6:
					{
						if (num >= A_0.Length)
						{
							num2 = 16;
							continue;
						}
						char c2 = A_0[num];
						num2 = 18;
						continue;
					}
					case 7:
						if (c != 'f')
						{
							num2 = 2;
							continue;
						}
						text += this.ᜈ()[12.0];
						num2 = 33;
						continue;
					case 8:
						goto IL_031F;
					case 9:
						goto IL_042B;
					case 10:
						goto IL_031F;
					case 11:
						flag = true;
						num2 = 9;
						continue;
					case 12:
						if (c <= 'b')
						{
							num2 = 37;
							continue;
						}
						num2 = 7;
						continue;
					case 13:
					{
						if (true)
						{
						}
						char c2;
						c = c2;
						num2 = 12;
						continue;
					}
					case 14:
						if (c != '\0')
						{
							num2 = 19;
							continue;
						}
						num2 = 17;
						continue;
					case 15:
						goto IL_031F;
					case 16:
						return text;
					case 17:
						if ((text2 = text) == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0332;
					case 18:
					{
						Dictionary<string, string> dictionary = this.ᜇ();
						char c2;
						int num3 = (int)c2;
						if (dictionary.ContainsKey(num3.ToString()))
						{
							num2 = 31;
							continue;
						}
						num2 = 32;
						continue;
					}
					case 19:
						num2 = 35;
						continue;
					case 20:
						goto IL_042B;
					case 21:
						goto IL_031F;
					case 22:
						goto IL_031F;
					case 23:
						goto IL_031F;
					case 24:
						goto IL_021D;
					case 25:
						goto IL_031F;
					case 26:
						goto IL_042B;
					case 27:
						goto IL_031F;
					case 28:
						goto IL_031F;
					case 29:
						num2 = 21;
						continue;
					case 30:
						goto IL_021D;
					case 31:
					{
						string text3 = text;
						Dictionary<string, string> dictionary2 = this.ᜇ();
						char c2;
						int num4 = (int)c2;
						text = text3 + dictionary2[num4.ToString()];
						flag = false;
						num2 = 20;
						continue;
					}
					case 32:
						if (flag)
						{
							num2 = 13;
							continue;
						}
						num2 = 3;
						continue;
					case 33:
						goto IL_031F;
					case 34:
						goto IL_042B;
					case 35:
						goto IL_012A;
					case 36:
						switch (c)
						{
						case 'r':
							text += this.ᜈ()[13.0];
							num2 = 25;
							continue;
						case 's':
						case 'u':
							goto IL_031F;
						case 't':
							text += this.ᜈ()[9.0];
							num2 = 28;
							continue;
						case 'v':
							text += this.ᜈ()[11.0];
							num2 = 8;
							continue;
						default:
							num2 = 5;
							continue;
						}
						break;
					case 37:
						num2 = 14;
						continue;
					}
					break;
					IL_012A:
					switch (c)
					{
					case 'a':
						text += this.ᜈ()[7.0];
						num2 = 27;
						continue;
					case 'b':
						text += this.ᜈ()[8.0];
						num2 = 10;
						continue;
					default:
						num2 = 29;
						continue;
					}
					IL_021D:
					num2 = 6;
					continue;
					IL_031F:
					flag = false;
					num2 = 26;
					continue;
					IL_0332:
					text = text2;
					num2 = 23;
					continue;
					IL_042B:
					num++;
					num2 = 30;
				}
			}
			return text;
		}
		}
	}

	// Token: 0x06006431 RID: 25649 RVA: 0x004FD024 File Offset: 0x004FC024
	private string ᜂ(string A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text2;
					string text;
					if ((text = text2) != null)
					{
						goto IL_039A;
					}
					goto IL_0300;
				}
				case 1:
					goto IL_01CF;
				case 2:
					if (spr᱅.\u1BAB == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_00F8;
				case 4:
					num2 = 17;
					continue;
				case 5:
				{
					if (!A_0.Contains(PdfNamedAction.b("≽", num)))
					{
						num2 = 13;
						continue;
					}
					int num3 = A_0.IndexOf('\\');
					string text2 = A_0.Substring(num3 + 1, 1);
					num2 = 0;
					continue;
				}
				case 6:
					goto IL_01CF;
				case 7:
					goto IL_01CF;
				case 8:
					goto IL_01CF;
				case 9:
					spr᱅.\u1BAB = new Dictionary<string, int>(8)
					{
						{
							PdfNamedAction.b("ώ", num),
							0
						},
						{
							PdfNamedAction.b("ᱽ", num),
							1
						},
						{
							PdfNamedAction.b("\u187d", num),
							2
						},
						{
							PdfNamedAction.b("ၽ", num),
							3
						},
						{
							PdfNamedAction.b("౽", num),
							4
						},
						{
							PdfNamedAction.b("\u0a7d", num),
							5
						},
						{
							PdfNamedAction.b("ࡽ", num),
							6
						},
						{
							PdfNamedAction.b("好", num),
							7
						}
					};
					num2 = 16;
					continue;
				case 10:
					goto IL_01CF;
				case 11:
					num2 = 20;
					continue;
				case 12:
					goto IL_01CF;
				case 13:
					return A_0;
				case 14:
					goto IL_01CF;
				case 15:
				{
					string text;
					int num4;
					if (spr᱅.\u1BAB.TryGetValue(text, out num4))
					{
						num2 = 4;
						continue;
					}
					goto IL_0300;
				}
				case 16:
					goto IL_00F8;
				case 17:
				{
					int num4;
					switch (num4)
					{
					case 0:
						A_0 = A_0.Replace(PdfNamedAction.b("≽\ue17f", num), PdfNamedAction.b("祽", num));
						num2 = 18;
						continue;
					case 1:
						A_0 = A_0.Replace(PdfNamedAction.b("≽\ue27f", num), PdfNamedAction.b("白", num));
						num2 = 1;
						continue;
					case 2:
						A_0 = A_0.Replace(PdfNamedAction.b("≽\ue67f", num), PdfNamedAction.b("牽", num));
						num2 = 8;
						continue;
					case 3:
						A_0 = A_0.Replace(PdfNamedAction.b("≽\uee7f", num), PdfNamedAction.b("瑽", num));
						num2 = 6;
						continue;
					case 4:
						A_0 = A_0.Replace(PdfNamedAction.b("≽\uf27f", num), PdfNamedAction.b("獽", num));
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_039A;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 5:
						A_0 = A_0.Replace(PdfNamedAction.b("≽\uf47f", num), PdfNamedAction.b("睽", num));
						num2 = 12;
						continue;
					case 6:
						A_0 = A_0.Replace(PdfNamedAction.b("≽\uf67f", num), PdfNamedAction.b("畽", num));
						num2 = 21;
						continue;
					case 7:
						A_0 = A_0.Replace(PdfNamedAction.b("≽ꝿ", num), PdfNamedAction.b("好", num));
						num2 = 10;
						continue;
					default:
						num2 = 11;
						continue;
					}
					break;
				}
				case 18:
					goto IL_01CF;
				case 19:
					num2 = 2;
					continue;
				case 20:
					goto IL_0300;
				case 21:
					goto IL_01CF;
				}
				goto IL_0081;
				IL_00F8:
				num2 = 15;
				continue;
				IL_01CF:
				num2 = 5;
				continue;
				IL_0081:
				if (true)
				{
				}
				goto IL_01CF;
				IL_0300:
				A_0 = A_0.Replace(PdfNamedAction.b("≽", num), "");
				num2 = 14;
				continue;
				IL_039A:
				num2 = 19;
			}
			return A_0;
		}
		}
	}

	// Token: 0x06006432 RID: 25650 RVA: 0x004FD494 File Offset: 0x004FC494
	private string ᜁ(string A_0)
	{
		int num = 14;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return A_0;
			case 2:
				if (!A_0.Contains(PdfNamedAction.b("蚋", num)))
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002B;
				}
				if (false)
				{
				}
				if (true)
				{
				}
				A_0 = A_0.Replace(PdfNamedAction.b("蚋", num), "");
				num2 = 1;
				continue;
			}
			IL_002B:
			num2 = 2;
			continue;
			goto IL_002B;
		}
		return A_0;
	}

	// Token: 0x06006433 RID: 25651 RVA: 0x004FD54C File Offset: 0x004FC54C
	internal static List<string> ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			List<string> list;
			for (;;)
			{
				list = new List<string>();
				string text = A_0;
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				int num4 = 2;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						string text2 = text.Substring(num + 1, num2 - 1 - num);
						list.Add(text2);
						text = text.Substring(num2 + 1, text.Length - 1 - num2);
						num4 = 4;
						continue;
					}
					case 1:
						num4 = 5;
						continue;
					case 2:
						goto IL_00E0;
					case 3:
						goto IL_00E0;
					case 4:
						goto IL_005B;
					case 5:
						if (num2 >= 0)
						{
							num4 = 0;
							continue;
						}
						goto IL_005B;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (num < 0)
							{
								num4 = 7;
								continue;
							}
							num = text.IndexOf('<');
							num2 = text.IndexOf('>');
							break;
						}
						num4 = 8;
						continue;
					case 7:
						goto IL_0118;
					case 8:
						if (num >= 0)
						{
							num4 = 1;
							continue;
						}
						goto IL_005B;
					}
					break;
					IL_005B:
					num3++;
					num4 = 3;
					continue;
					IL_00E0:
					num4 = 6;
				}
			}
			IL_0118:
			if (true)
			{
			}
			return list;
		}
		}
	}

	// Token: 0x040044E8 RID: 17640
	private const string ᜀ = "?";

	// Token: 0x040044E9 RID: 17641
	private string ᜁ;

	// Token: 0x040044EA RID: 17642
	private FontStyle ᜂ;

	// Token: 0x040044EB RID: 17643
	private spr\u1C3E ᜃ;

	// Token: 0x040044EC RID: 17644
	private Dictionary<double, string> ᜄ;

	// Token: 0x040044ED RID: 17645
	private Dictionary<string, string> ᜅ;
}
