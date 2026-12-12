using System;
using System.Collections.Generic;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exporting;

// Token: 0x02000C91 RID: 3217
internal class spr\u22B3
{
	// Token: 0x06006412 RID: 25618 RVA: 0x004F5378 File Offset: 0x004F4378
	public spr\u22B3(byte[] A_0)
	{
		this.ᜀ = new spr\u22E7(A_0);
		this.ᜁ = this.ᜀ.ᜎ();
		this.ᜂ = new sprᠰ();
	}

	// Token: 0x06006413 RID: 25619 RVA: 0x004F53C0 File Offset: 0x004F43C0
	public sprᠰ ᜃ()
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
		this.ᜀ(TokenType.Eof);
		return this.ᜂ;
	}

	// Token: 0x06006414 RID: 25620 RVA: 0x004F540C File Offset: 0x004F440C
	private void ᜀ(TokenType A_0)
	{
		int num = 9;
		int num2 = 7;
		for (;;)
		{
			TokenType tokenType;
			switch (num2)
			{
			case 0:
				return;
			case 5:
				this.ᜀ();
				this.ᜃ.Clear();
				this.ᜁ();
				num2 = 11;
				continue;
			case 6:
				return;
			case 8:
				num2 = 3;
				continue;
			case 9:
				if (this.ᜁ.ToString() == PdfNamedAction.b("캆춈", num))
				{
					num2 = 5;
					continue;
				}
				this.ᜀ();
				this.ᜃ.Clear();
				num2 = 4;
				continue;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0178;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 13:
			{
				if (tokenType == A_0)
				{
					num2 = 6;
					continue;
				}
				TokenType tokenType2 = tokenType;
				if (true)
				{
				}
				num2 = 14;
				continue;
			}
			case 14:
			{
				TokenType tokenType2;
				switch (tokenType2)
				{
				case TokenType.Comment:
				case TokenType.BeginArray:
					break;
				case TokenType.Integer:
					this.ᜃ.Add(this.ᜁ.ToString());
					num2 = 10;
					continue;
				case TokenType.Real:
					this.ᜃ.Add(this.ᜁ.ToString());
					num2 = 1;
					continue;
				case TokenType.String:
				case TokenType.HexString:
				case TokenType.UnicodeString:
				case TokenType.UnicodeHexString:
					this.ᜃ.Add(this.ᜁ.ToString());
					num2 = 12;
					continue;
				case TokenType.Name:
					this.ᜃ.Add(this.ᜁ.ToString());
					num2 = 2;
					continue;
				case TokenType.Operator:
					num2 = 9;
					continue;
				case TokenType.EndArray:
					goto IL_011D;
				default:
					num2 = 8;
					continue;
				}
				break;
			}
			case 15:
				goto IL_0178;
			}
			IL_016D:
			num2 = 15;
			continue;
			goto IL_016D;
			IL_0178:
			if ((tokenType = this.ᜂ()) == TokenType.Eof)
			{
				num2 = 0;
			}
			else
			{
				num2 = 13;
			}
		}
		IL_011D:
		throw new InvalidOperationException(PdfNamedAction.b("슆ﮈ力\ue28cﶎ놐\ue492ﶔﺖ\uf598ﺚ붜\uef9e삠톢횤캦잨첪趬첮\udeb0\uddb2솴튶ힸ쾺", num));
	}

	// Token: 0x06006415 RID: 25621 RVA: 0x004F567C File Offset: 0x004F467C
	private TokenType ᜂ()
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
		return this.ᜀ.ᜊ();
	}

	// Token: 0x06006416 RID: 25622 RVA: 0x004F56C4 File Offset: 0x004F46C4
	private void ᜁ()
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			char c;
			char c3;
			for (;;)
			{
				string text = "";
				int num2 = -1;
				int num3 = 5;
				for (;;)
				{
					int num4;
					char c2;
					int num5;
					switch (num3)
					{
					case 0:
					{
						bool flag = false;
						num3 = 10;
						continue;
					}
					case 1:
						text = Encoding.ASCII.GetString(this.ᜀ.ᜌ());
						num2 = text.LastIndexOf(PdfNamedAction.b("쎅솇", num));
						num3 = 22;
						continue;
					case 2:
						goto IL_03A9;
					case 3:
						num3 = 8;
						continue;
					case 4:
					{
						TokenType tokenType;
						if (tokenType == TokenType.None)
						{
							if (true)
							{
							}
							num3 = 0;
							continue;
						}
						num3 = 20;
						continue;
					}
					case 5:
						goto IL_0310;
					case 6:
						goto IL_0369;
					case 7:
						if (num4 < num2)
						{
							num3 = 6;
							continue;
						}
						goto IL_0266;
					case 8:
						if (string.IsNullOrEmpty(text))
						{
							num3 = 1;
							continue;
						}
						goto IL_01FF;
					case 9:
						c = this.ᜀ.ᜑ();
						c2 = c;
						num3 = 28;
						continue;
					case 10:
						goto IL_0266;
					case 11:
						goto IL_02AC;
					case 12:
						if (c3 == 'E')
						{
							num3 = 9;
							continue;
						}
						this.ᜃ.Add(c3.ToString());
						num3 = 23;
						continue;
					case 13:
						if (Array.IndexOf<string>(spr\u22B3.ᜄ, this.ᜀ.ᜎ().ToString()) < 0)
						{
							num3 = 14;
							continue;
						}
						goto IL_00AD;
					case 14:
					{
						bool flag = false;
						num3 = 16;
						continue;
					}
					case 15:
						num3 = 4;
						continue;
					case 16:
						goto IL_0266;
					case 17:
					{
						bool flag;
						if (flag)
						{
							num3 = 11;
							continue;
						}
						this.ᜃ.Add(c3.ToString());
						this.ᜃ.Add(c.ToString());
						num3 = 27;
						continue;
					}
					case 18:
						num3 = 13;
						continue;
					case 19:
					{
						int num6;
						if (num5 >= num6)
						{
							num3 = 21;
							continue;
						}
						TokenType tokenType = this.ᜂ();
						num3 = 26;
						continue;
					}
					case 20:
					{
						TokenType tokenType;
						if (tokenType == TokenType.Operator)
						{
							num3 = 18;
							continue;
						}
						goto IL_00AD;
					}
					case 21:
						goto IL_0266;
					case 22:
						goto IL_01FF;
					case 23:
						goto IL_0310;
					case 24:
						goto IL_0310;
					case 25:
						goto IL_03A9;
					case 26:
						if (num4 < num2)
						{
							num3 = 15;
							continue;
						}
						goto IL_0266;
					case 27:
						goto IL_0310;
					case 28:
						if (c == 'I')
						{
							num3 = 3;
							continue;
						}
						this.ᜃ.Add(c3.ToString());
						this.ᜃ.Add(c.ToString());
						num3 = 24;
						continue;
					}
					break;
					IL_00AD:
					num5++;
					num3 = 25;
					continue;
					IL_01FF:
					char c4;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_0369:
						int num6 = 3;
						num5 = 0;
						num3 = 2;
						continue;
					}
					default:
					{
						if (false)
						{
						}
						c4 = this.ᜀ.ᜋ();
						num4 = this.ᜀ.ᜏ();
						this.ᜀ.ᜑ();
						bool flag = true;
						num3 = 7;
						continue;
					}
					}
					IL_0266:
					this.ᜀ.ᜄ(c2);
					this.ᜀ.ᜅ(c4);
					this.ᜀ.ᜀ(num4);
					num3 = 17;
					continue;
					IL_0310:
					c3 = this.ᜀ.ᜑ();
					num3 = 12;
					continue;
					IL_03A9:
					num3 = 19;
				}
			}
			IL_02AC:
			this.ᜁ.Length = 0;
			this.ᜁ.Append(c3);
			this.ᜁ.Append(c);
			this.ᜀ();
			this.ᜃ.Clear();
			c = this.ᜀ.ᜑ();
			return;
		}
		}
	}

	// Token: 0x06006417 RID: 25623 RVA: 0x004F5B00 File Offset: 0x004F4B00
	private void ᜀ()
	{
		string text = this.ᜁ.ToString();
		int num = Array.IndexOf<string>(spr\u22B3.ᜄ, text);
		if (num >= 0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				sprᳵ sprᳵ = new sprᳵ(text, this.ᜃ.ToArray());
				this.ᜂ.ᜀ(sprᳵ);
				return;
			}
			}
		}
	}

	// Token: 0x06006418 RID: 25624 RVA: 0x004F5B78 File Offset: 0x004F4B78
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u22B3()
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
		spr\u22B3.ᜄ = new string[]
		{
			PdfNamedAction.b("\uef8c", num),
			PdfNamedAction.b("쾌", num),
			PdfNamedAction.b("\uef8c\uf78e", num),
			PdfNamedAction.b("쾌\uf78e", num),
			PdfNamedAction.b("쾌쮎튐", num),
			PdfNamedAction.b("쾌욎", num),
			PdfNamedAction.b("쾌슎튐", num),
			PdfNamedAction.b("쾌\udb8e", num),
			PdfNamedAction.b("쾌힎", num),
			PdfNamedAction.b("\uee8c", num),
			PdfNamedAction.b("\uee8c\ue28e", num),
			PdfNamedAction.b("캌\udc8e", num),
			PdfNamedAction.b("\uee8cﲎ", num),
			PdfNamedAction.b("\ue98c", num),
			PdfNamedAction.b("\ue98c뾎", num),
			PdfNamedAction.b("\ue98c뺎", num),
			PdfNamedAction.b("즌\ue08e", num),
			PdfNamedAction.b("즌\udf8e", num),
			PdfNamedAction.b("좌욎", num),
			PdfNamedAction.b("좌슎튐", num),
			PdfNamedAction.b("좌\udb8e", num),
			PdfNamedAction.b("좌힎", num),
			PdfNamedAction.b("\ueb8c", num),
			PdfNamedAction.b("쮌", num),
			PdfNamedAction.b("\ueb8c\uf78e", num),
			PdfNamedAction.b("쪌", num),
			PdfNamedAction.b("\uea8c", num),
			PdfNamedAction.b("\uea8cﲎ", num),
			PdfNamedAction.b("\ue58c", num),
			PdfNamedAction.b("\ue48c", num),
			PdfNamedAction.b("쒌쮎", num),
			PdfNamedAction.b("\ue78c", num),
			PdfNamedAction.b("잌", num),
			PdfNamedAction.b("욌", num),
			PdfNamedAction.b("\ue68c", num),
			PdfNamedAction.b("\ue18c", num),
			PdfNamedAction.b("\ue08c", num),
			PdfNamedAction.b("삌", num),
			PdfNamedAction.b("삌\udf8e", num),
			PdfNamedAction.b("\ue38c", num),
			PdfNamedAction.b("ﲌ", num),
			PdfNamedAction.b("\udc8c", num),
			PdfNamedAction.b("ﾌ\uea8e", num),
			PdfNamedAction.b("\udf8c좎", num),
			PdfNamedAction.b("ﾌ\ue88e", num),
			PdfNamedAction.b("ﾌ\ue68e", num),
			PdfNamedAction.b("ﺌ", num),
			PdfNamedAction.b("\ude8c", num),
			PdfNamedAction.b("\ude8c첎", num),
			PdfNamedAction.b("ﺌ\uec8e", num),
			PdfNamedAction.b("\ude8c첎\udf90", num),
			PdfNamedAction.b("ﺌ\uec8eﾐ", num),
			PdfNamedAction.b("ﺌ\ue78e", num),
			PdfNamedAction.b("\ueb8cꖎ", num),
			PdfNamedAction.b("\ud98c\uf78e", num),
			PdfNamedAction.b("\ud98c\uec8e", num),
			PdfNamedAction.b("\ud98c\ueb8e", num),
			PdfNamedAction.b("\ud98c쮎", num),
			PdfNamedAction.b("\ud98c\ue98e", num),
			PdfNamedAction.b("\ud98c\ue58e", num),
			PdfNamedAction.b("\ud98c얎", num),
			PdfNamedAction.b("\ud98c쎎", num),
			PdfNamedAction.b("\ud98c\ue28e", num),
			PdfNamedAction.b("\ud98cﶎ", num),
			PdfNamedAction.b("\ud98cﲎ", num),
			PdfNamedAction.b("\ud98c\uf88e", num),
			PdfNamedAction.b("\ud98c\uf58e", num),
			PdfNamedAction.b("ﮌ", num),
			PdfNamedAction.b("戴", num),
			PdfNamedAction.b("\uda8c", num),
			PdfNamedAction.b("\uda8cꖎ", num),
			PdfNamedAction.b("\uda8c\uf78e", num),
			PdfNamedAction.b("\uf48c", num),
			PdfNamedAction.b("\ud98cꖎ", num),
			PdfNamedAction.b("\uef8cꖎ", num),
			PdfNamedAction.b("쾌ꖎ", num),
			PdfNamedAction.b("ꪌ", num),
			PdfNamedAction.b("꾌", num),
			PdfNamedAction.b("歷ﶎ\ue490\uf692", num)
		};
	}

	// Token: 0x040044E3 RID: 17635
	private spr\u22E7 ᜀ;

	// Token: 0x040044E4 RID: 17636
	private StringBuilder ᜁ;

	// Token: 0x040044E5 RID: 17637
	private sprᠰ ᜂ;

	// Token: 0x040044E6 RID: 17638
	private List<string> ᜃ = new List<string>();

	// Token: 0x040044E7 RID: 17639
	private static string[] ᜄ;
}
