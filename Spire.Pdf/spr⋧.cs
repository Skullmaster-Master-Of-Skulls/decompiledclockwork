using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exporting;

// Token: 0x0200061B RID: 1563
internal class spr\u22E7
{
	// Token: 0x06002CB5 RID: 11445 RVA: 0x00226AC0 File Offset: 0x00225AC0
	internal TokenType ᜍ()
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
		return this.ᜁ;
	}

	// Token: 0x06002CB6 RID: 11446 RVA: 0x00226B04 File Offset: 0x00225B04
	internal StringBuilder ᜎ()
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
		return this.ᜀ;
	}

	// Token: 0x06002CB7 RID: 11447 RVA: 0x00226B48 File Offset: 0x00225B48
	public int ᜏ()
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
		return this.ᜅ;
	}

	// Token: 0x06002CB8 RID: 11448 RVA: 0x00226B8C File Offset: 0x00225B8C
	public void ᜀ(int A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x06002CB9 RID: 11449 RVA: 0x00226BD0 File Offset: 0x00225BD0
	public char ᜐ()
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
		return this.ᜂ;
	}

	// Token: 0x06002CBA RID: 11450 RVA: 0x00226C14 File Offset: 0x00225C14
	public void ᜄ(char A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x06002CBB RID: 11451 RVA: 0x00226C58 File Offset: 0x00225C58
	public char ᜋ()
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

	// Token: 0x06002CBC RID: 11452 RVA: 0x00226C9C File Offset: 0x00225C9C
	public void ᜅ(char A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x06002CBD RID: 11453 RVA: 0x00226CE0 File Offset: 0x00225CE0
	public byte[] ᜌ()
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
		return this.ᜄ;
	}

	// Token: 0x06002CBE RID: 11454 RVA: 0x00226D24 File Offset: 0x00225D24
	public spr\u22E7(byte[] A_0)
	{
		this.ᜄ = A_0;
	}

	// Token: 0x06002CBF RID: 11455 RVA: 0x00226D4C File Offset: 0x00225D4C
	public TokenType ᜊ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜉ();
				char c = this.ᜈ();
				char c2 = c;
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0206;
					case 1:
						if (c == '\uffff')
						{
							num = 11;
							continue;
						}
						goto IL_0253;
					case 2:
						goto IL_0163;
					case 3:
						if (char.IsLetter(c))
						{
							num = 10;
							continue;
						}
						num = 1;
						continue;
					case 4:
						num = 0;
						continue;
					case 5:
						if (c2 != '[')
						{
							num = 12;
							continue;
						}
						goto IL_022F;
					case 6:
						goto IL_0139;
					case 7:
						switch (c2)
						{
						case '"':
						case '\'':
							goto IL_0241;
						case '#':
						case '$':
						case '&':
						case ')':
						case '*':
						case ',':
							goto IL_0139;
						case '%':
							goto IL_00D9;
						case '(':
							goto IL_022F;
						case '+':
						case '-':
							goto IL_01E0;
						case '.':
							goto IL_00C7;
						case '/':
							goto IL_021F;
						default:
							num = 4;
							continue;
						}
						break;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0206;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 9:
						if (char.IsDigit(c))
						{
							num = 2;
							continue;
						}
						num = 3;
						continue;
					case 10:
						goto IL_01DB;
					case 11:
						goto IL_01B9;
					case 12:
						num = 6;
						continue;
					}
					break;
					IL_0139:
					num = 9;
					continue;
					IL_0206:
					if (c2 == '<')
					{
						goto IL_0176;
					}
					num = 8;
				}
			}
			IL_00C7:
			return this.ᜁ = this.ᜅ();
			IL_00D9:
			return this.ᜁ = this.ᜇ();
			IL_0163:
			return this.ᜁ = this.ᜅ();
			IL_0176:
			return this.ᜁ = this.ᜃ();
			IL_01B9:
			return this.ᜁ = TokenType.Eof;
			IL_01DB:
			return this.ᜁ = this.ᜂ();
			IL_01E0:
			if (true)
			{
			}
			return this.ᜁ = this.ᜅ();
			IL_021F:
			return this.ᜁ = this.ᜆ();
			IL_022F:
			return this.ᜁ = this.ᜄ();
			IL_0241:
			return this.ᜁ = this.ᜂ();
			IL_0253:
			this.ᜑ();
			return TokenType.None;
		}
	}

	// Token: 0x06002CC0 RID: 11456 RVA: 0x00226FB4 File Offset: 0x00225FB4
	private void ᜉ()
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
		this.ᜀ.Length = 0;
	}

	// Token: 0x06002CC1 RID: 11457 RVA: 0x00226FFC File Offset: 0x00225FFC
	private char ᜈ()
	{
		int num = 12;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				char c;
				switch (c)
				{
				case '\t':
				case '\n':
				case '\f':
				case '\r':
					goto IL_0051;
				case '\v':
					goto IL_00C2;
				default:
					num = 13;
					continue;
				}
				break;
			}
			case 1:
				goto IL_0051;
			case 2:
				num = 11;
				continue;
			case 3:
			{
				char c;
				if (c != ' ')
				{
					if (true)
					{
					}
					num = 2;
					continue;
				}
				goto IL_0051;
			}
			case 4:
				goto IL_0147;
			case 5:
				num = 0;
				continue;
			case 6:
			{
				char c;
				if (c != '\0')
				{
					num = 5;
					continue;
				}
				goto IL_0051;
			}
			case 7:
			{
				if (this.ᜂ == '\uffff')
				{
					num = 9;
					continue;
				}
				char c = this.ᜂ;
				num = 8;
				continue;
			}
			case 8:
			{
				char c;
				if (c <= '\r')
				{
					num = 10;
					continue;
				}
				num = 3;
				continue;
			}
			case 9:
				goto IL_013A;
			case 10:
				num = 6;
				continue;
			case 11:
			{
				char c;
				if (c == '\u007f')
				{
					num = 1;
					continue;
				}
				goto IL_00C2;
			}
			case 13:
				num = 4;
				continue;
			}
			goto IL_004C;
			IL_0051:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0147;
			default:
				if (false)
				{
				}
				this.ᜑ();
				num = 14;
				continue;
			}
			IL_0117:
			num = 7;
			continue;
			IL_004C:
			goto IL_0117;
		}
		IL_00C2:
		return this.ᜂ;
		IL_013A:
		return this.ᜂ;
		IL_0147:
		goto IL_00C2;
	}

	// Token: 0x06002CC2 RID: 11458 RVA: 0x00227190 File Offset: 0x00226190
	internal char ᜑ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜂ = char.MaxValue;
				this.ᜃ = char.MaxValue;
				num = 3;
				continue;
			case 1:
				goto IL_007E;
			case 3:
				goto IL_00A1;
			}
			if (true)
			{
			}
			if (this.ᜄ.Length <= this.ᜅ)
			{
				num = 0;
			}
			else
			{
				this.ᜂ = this.ᜃ;
				this.ᜃ = (char)this.ᜄ[this.ᜅ++];
				num = 1;
			}
		}
		IL_007E:
		goto IL_00BF;
		IL_00A1:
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
		IL_00BF:
		return this.ᜂ;
	}

	// Token: 0x06002CC3 RID: 11459 RVA: 0x00227264 File Offset: 0x00226264
	private TokenType ᜇ()
	{
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0093:
				num = 4;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜉ();
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					char c;
					if ((c = this.ᜁ()) != '\n')
					{
						num = 3;
						continue;
					}
					return TokenType.Comment;
				}
				case 1:
					return TokenType.Comment;
				case 2:
					goto IL_0074;
				case 3:
					goto IL_0093;
				case 4:
				{
					char c;
					if (c == '\uffff')
					{
						num = 1;
						continue;
					}
					goto IL_0074;
				}
				}
				break;
				IL_0074:
				num = 0;
			}
		}
		return TokenType.Comment;
	}

	// Token: 0x06002CC4 RID: 11460 RVA: 0x00227308 File Offset: 0x00226308
	private TokenType ᜆ()
	{
		for (;;)
		{
			IL_0038:
			this.ᜉ();
			int num = 3;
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
					char c;
					switch (num)
					{
					case 0:
						return TokenType.Name;
					case 1:
						goto IL_009B;
					case 2:
						if (this.ᜀ(c))
						{
							num = 0;
							continue;
						}
						goto IL_0075;
					case 3:
						if (true)
						{
						}
						goto IL_0075;
					case 4:
						if (!this.ᜁ(c))
						{
							num = 1;
							continue;
						}
						return TokenType.Name;
					}
					goto IL_0038;
					IL_0075:
					c = this.ᜁ();
					num = 4;
					continue;
				}
				}
				IL_009B:
				num = 2;
			}
		}
		return TokenType.Name;
	}

	// Token: 0x06002CC5 RID: 11461 RVA: 0x002273B4 File Offset: 0x002263B4
	private TokenType ᜅ()
	{
		for (;;)
		{
			if (true)
			{
			}
			char c = this.ᜂ;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_014F:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ.Append(this.ᜂ);
					num = 7;
					continue;
				case 1:
					this.ᜀ.Append(this.ᜂ);
					num = 10;
					continue;
				case 2:
					if (c != '+')
					{
						num = 5;
						continue;
					}
					goto IL_00C3;
				case 3:
					if (c == '.')
					{
						num = 0;
						continue;
					}
					return TokenType.Integer;
				case 4:
					if (char.IsDigit(c))
					{
						goto IL_014F;
					}
					num = 3;
					continue;
				case 5:
					num = 8;
					continue;
				case 6:
					goto IL_0139;
				case 7:
					goto IL_00E9;
				case 8:
					if (c == '-')
					{
						num = 9;
						continue;
					}
					goto IL_0139;
				case 9:
					goto IL_00C3;
				case 10:
					goto IL_00E9;
				case 11:
					goto IL_0139;
				}
				break;
				IL_00C3:
				this.ᜀ.Append(this.ᜂ);
				c = this.ᜑ();
				num = 6;
				continue;
				IL_00E9:
				c = this.ᜑ();
				num = 11;
				continue;
				IL_0139:
				num = 4;
			}
		}
		return TokenType.Integer;
	}

	// Token: 0x06002CC6 RID: 11462 RVA: 0x00227524 File Offset: 0x00226524
	private TokenType ᜄ()
	{
		for (;;)
		{
			this.ᜉ();
			int num = 6;
			for (;;)
			{
				char c;
				switch (num)
				{
				case 0:
				{
					string text = this.ᜃ(c);
					this.ᜀ.Append(text);
					c = this.ᜑ();
					num = 9;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A3;
					default:
						if (false)
						{
						}
						c = this.ᜁ();
						num = 7;
						continue;
					}
					break;
				case 2:
					c = this.ᜁ();
					num = 10;
					continue;
				case 3:
				{
					char c2;
					if (c2 == '(')
					{
						num = 0;
						continue;
					}
					num = 14;
					continue;
				}
				case 4:
					if (c != '\uffff')
					{
						num = 1;
						continue;
					}
					return TokenType.String;
				case 5:
				{
					char c2 = this.ᜂ;
					num = 16;
					continue;
				}
				case 6:
				{
					if (this.ᜂ == '(')
					{
						num = 5;
						continue;
					}
					char c2 = this.ᜂ;
					num = 15;
					continue;
				}
				case 7:
					goto IL_01C2;
				case 8:
					if (true)
					{
					}
					goto IL_01C2;
				case 9:
					return TokenType.String;
				case 10:
					return TokenType.String;
				case 11:
					if (c == ']')
					{
						num = 2;
						continue;
					}
					num = 4;
					continue;
				case 12:
				{
					c = this.ᜁ();
					string text = this.ᜃ(c);
					this.ᜀ.Append(text);
					c = this.ᜑ();
					num = 13;
					continue;
				}
				case 13:
					goto IL_01C2;
				case 14:
					goto IL_00A3;
				case 15:
					goto IL_0176;
				case 16:
					goto IL_0176;
				}
				break;
				IL_00A3:
				if (c == '(')
				{
					num = 12;
					continue;
				}
				num = 11;
				continue;
				IL_0176:
				c = this.ᜁ();
				num = 8;
				continue;
				IL_01C2:
				num = 3;
			}
		}
		return TokenType.String;
	}

	// Token: 0x06002CC7 RID: 11463 RVA: 0x00227718 File Offset: 0x00226718
	private string ᜃ(char A_0)
	{
		string text;
		for (;;)
		{
			int num = 0;
			text = "";
			int num2 = 16;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					text += A_0.ToString();
					A_0 = this.ᜑ();
					num--;
					num2 = 1;
					continue;
				case 1:
					goto IL_0190;
				case 2:
					if (A_0 == '(')
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					num2 = 18;
					continue;
				case 3:
					num++;
					text += A_0.ToString();
					A_0 = this.ᜑ();
					num2 = 14;
					continue;
				case 4:
					goto IL_009B;
				case 5:
					goto IL_0190;
				case 6:
					if (num != 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0151;
				case 7:
					if (A_0 == '\uffff')
					{
						num2 = 15;
						continue;
					}
					text += A_0.ToString();
					A_0 = this.ᜑ();
					num2 = 9;
					continue;
				case 8:
					if (A_0 == '\\')
					{
						num2 = 11;
						continue;
					}
					num2 = 2;
					continue;
				case 9:
					goto IL_0190;
				case 10:
					num2 = 6;
					continue;
				case 11:
					text += A_0.ToString();
					A_0 = this.ᜑ();
					text += A_0.ToString();
					A_0 = this.ᜑ();
					num2 = 5;
					continue;
				case 12:
					num2 = 17;
					continue;
				case 13:
					if (A_0 == ')')
					{
						num2 = 12;
						continue;
					}
					goto IL_00F5;
				case 14:
					goto IL_0190;
				case 15:
					return text;
				case 16:
					goto IL_0190;
				case 17:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0190;
					default:
						if (false)
						{
						}
						if (num == 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_00F5;
					}
					break;
				case 18:
					if (A_0 == ')')
					{
						num2 = 10;
						continue;
					}
					goto IL_0151;
				}
				break;
				IL_00F5:
				num2 = 7;
				continue;
				IL_0151:
				num2 = 13;
				continue;
				IL_0190:
				num2 = 8;
			}
		}
		IL_009B:
		return text + A_0.ToString();
	}

	// Token: 0x06002CC8 RID: 11464 RVA: 0x00227960 File Offset: 0x00226960
	private TokenType ᜃ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				IL_0067:
				char c = '<';
				char c2 = '>';
				int num = 0;
				char c3 = this.ᜁ();
				for (;;)
				{
					IL_0076:
					int num2 = 2;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0076;
						default:
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								goto IL_00E0;
							case 1:
								if (c3 == c2)
								{
									num2 = 12;
									continue;
								}
								num2 = 6;
								continue;
							case 2:
								goto IL_00E0;
							case 3:
								this.ᜁ();
								num2 = 5;
								continue;
							case 4:
								if (num == 0)
								{
									num2 = 3;
									continue;
								}
								c3 = this.ᜁ();
								num--;
								num2 = 0;
								continue;
							case 5:
								goto IL_00AD;
							case 6:
								if (c3 != '\uffff')
								{
									num2 = 7;
									continue;
								}
								goto IL_016B;
							case 7:
								c3 = this.ᜁ();
								num2 = 9;
								continue;
							case 8:
								num++;
								c3 = this.ᜁ();
								num2 = 11;
								continue;
							case 9:
								goto IL_00E0;
							case 10:
								if (c3 == c)
								{
									num2 = 8;
									continue;
								}
								num2 = 1;
								continue;
							case 11:
								goto IL_00E0;
							case 12:
								num2 = 4;
								continue;
							}
							goto IL_0067;
							IL_00E0:
							num2 = 10;
							break;
						}
					}
				}
			}
			IL_00AD:
			IL_016B:
			if (true)
			{
			}
			return TokenType.HexString;
		}
	}

	// Token: 0x06002CC9 RID: 11465 RVA: 0x00227AE4 File Offset: 0x00226AE4
	private TokenType ᜂ()
	{
		for (;;)
		{
			IL_0018:
			if (true)
			{
			}
			this.ᜉ();
			char c = this.ᜂ;
			for (;;)
			{
				IL_002D:
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (!this.ᜂ(c))
						{
							num = 3;
							continue;
						}
						c = this.ᜁ();
						num = 2;
						continue;
					case 1:
						goto IL_0037;
					case 2:
						goto IL_0037;
					case 3:
						return TokenType.Operator;
					}
					goto IL_0018;
					IL_0037:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002D;
					default:
						if (false)
						{
						}
						num = 0;
						break;
					}
				}
			}
		}
		return TokenType.Operator;
	}

	// Token: 0x06002CCA RID: 11466 RVA: 0x00227B80 File Offset: 0x00226B80
	private bool ᜂ(char A_0)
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
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return true;
				case 1:
					if (A_0 != '\'')
					{
						if (true)
						{
						}
						num = 6;
						continue;
					}
					return true;
				case 3:
					return true;
				case 4:
					num = 1;
					continue;
				case 5:
					if (A_0 != '"')
					{
						num = 4;
						continue;
					}
					return true;
				case 6:
					num = 7;
					continue;
				case 7:
					if (A_0 == '*')
					{
						num = 0;
						continue;
					}
					return false;
				}
				if (char.IsLetter(A_0))
				{
					num = 3;
				}
				else
				{
					num = 5;
				}
			}
			return true;
		}
		}
		return false;
	}

	// Token: 0x06002CCB RID: 11467 RVA: 0x00227C50 File Offset: 0x00226C50
	private char ᜁ()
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
		this.ᜀ.Append(this.ᜂ);
		return this.ᜑ();
	}

	// Token: 0x06002CCC RID: 11468 RVA: 0x00227CA4 File Offset: 0x00226CA4
	private bool ᜁ(char A_0)
	{
		for (;;)
		{
			for (;;)
			{
				int num = 3;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						switch (A_0)
						{
						case '\t':
						case '\n':
						case '\f':
						case '\r':
							return true;
						case '\v':
							return false;
						default:
							num = 0;
							continue;
						}
						break;
					case 2:
						if (A_0 != ' ')
						{
							return false;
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
							num = 5;
							continue;
						}
						break;
					case 3:
						if (A_0 != '\0')
						{
							num = 4;
							continue;
						}
						return true;
					case 4:
						num = 1;
						continue;
					case 5:
						goto IL_007D;
					}
					break;
				}
			}
		}
		return true;
		IL_007D:
		return true;
	}

	// Token: 0x06002CCD RID: 11469 RVA: 0x00227D64 File Offset: 0x00226D64
	private bool ᜀ(char A_0)
	{
		for (;;)
		{
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return false;
				case 1:
					if (A_0 == '/')
					{
						return true;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					default:
						if (false)
						{
						}
						num = 10;
						continue;
					}
					break;
				case 2:
					return false;
				case 3:
					num = 4;
					continue;
				case 4:
					switch (A_0)
					{
					case '[':
					case ']':
						return true;
					case '\\':
						return false;
					default:
						num = 11;
						continue;
					}
					break;
				case 5:
					switch (A_0)
					{
					case '<':
					case '>':
						return true;
					case '=':
						return false;
					default:
						num = 3;
						continue;
					}
					break;
				case 6:
					if (true)
					{
					}
					switch (A_0)
					{
					case '%':
					case '(':
					case ')':
						return true;
					case '&':
					case '\'':
						return false;
					default:
						num = 9;
						continue;
					}
					break;
				case 7:
					num = 6;
					continue;
				case 8:
					goto IL_0042;
				case 9:
					num = 1;
					continue;
				case 10:
					num = 2;
					continue;
				case 11:
					num = 0;
					continue;
				}
				break;
				IL_0042:
				if (A_0 <= '/')
				{
					num = 7;
				}
				else
				{
					num = 5;
				}
			}
		}
		return true;
	}

	// Token: 0x06002CCE RID: 11470 RVA: 0x00227EBC File Offset: 0x00226EBC
	private bool ᜀ()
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
			for (;;)
			{
				char c = this.ᜃ;
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						if (Array.IndexOf<string>(spr\u22E7.ᜆ, c.ToString()) < 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_010F;
					case 1:
						goto IL_0074;
					case 2:
						if (this.ᜁ(c))
						{
							num2 = 5;
							continue;
						}
						goto IL_0074;
					case 3:
						return false;
					case 4:
						num2 = 2;
						continue;
					case 5:
						c = (char)this.ᜄ[this.ᜅ];
						num++;
						num2 = 1;
						continue;
					case 6:
						if (Array.IndexOf<string>(spr\u22E7.ᜆ, text) < 0)
						{
							num2 = 3;
							continue;
						}
						return true;
					}
					break;
					IL_0074:
					text = c.ToString();
					c = (char)this.ᜄ[this.ᜅ + num];
					text += c.ToString();
					num2 = 6;
				}
			}
			return false;
		}
		IL_010F:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x06002CCF RID: 11471 RVA: 0x00227FE4 File Offset: 0x00226FE4
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u22E7()
	{
		int num = 5;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u22E7.ᜆ = new string[]
		{
			PdfNamedAction.b("힂\uef84", num),
			PdfNamedAction.b("ꒂ", num),
			PdfNamedAction.b("힂쾄", num),
			PdfNamedAction.b("ꆂ", num)
		};
	}

	// Token: 0x04002369 RID: 9065
	private StringBuilder ᜀ = new StringBuilder();

	// Token: 0x0400236A RID: 9066
	private TokenType ᜁ;

	// Token: 0x0400236B RID: 9067
	private char ᜂ;

	// Token: 0x0400236C RID: 9068
	private char ᜃ;

	// Token: 0x0400236D RID: 9069
	private byte[] ᜄ;

	// Token: 0x0400236E RID: 9070
	private int ᜅ;

	// Token: 0x0400236F RID: 9071
	private static string[] ᜆ;
}
