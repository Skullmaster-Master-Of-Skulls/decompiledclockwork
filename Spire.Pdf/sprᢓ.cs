using System;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.PdfElement;

// Token: 0x020006B5 RID: 1717
internal class sprᢓ
{
	// Token: 0x06003281 RID: 12929 RVA: 0x0029D2E0 File Offset: 0x0029C2E0
	public sprᢓ(byte[] A_0)
	{
		this.ᜁ = A_0;
	}

	// Token: 0x06003282 RID: 12930 RVA: 0x0029D308 File Offset: 0x0029C308
	internal int ᜎ()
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

	// Token: 0x06003283 RID: 12931 RVA: 0x0029D34C File Offset: 0x0029C34C
	internal void ᜀ(int A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06003284 RID: 12932 RVA: 0x0029D390 File Offset: 0x0029C390
	internal byte[] ᜍ()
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
		return this.ᜁ;
	}

	// Token: 0x06003285 RID: 12933 RVA: 0x0029D3D4 File Offset: 0x0029C3D4
	internal char ᜑ()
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
		return this.ᜂ;
	}

	// Token: 0x06003286 RID: 12934 RVA: 0x0029D418 File Offset: 0x0029C418
	internal void ᜃ(char A_0)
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

	// Token: 0x06003287 RID: 12935 RVA: 0x0029D45C File Offset: 0x0029C45C
	internal char ᜌ()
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

	// Token: 0x06003288 RID: 12936 RVA: 0x0029D4A0 File Offset: 0x0029C4A0
	internal void ᜄ(char A_0)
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

	// Token: 0x06003289 RID: 12937 RVA: 0x0029D4E4 File Offset: 0x0029C4E4
	private bool ᜉ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				char c = this.ᜃ;
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						c = (char)this.ᜁ[this.ᜀ];
						num++;
						goto IL_00C7;
					case 1:
						if (true)
						{
						}
						goto IL_0067;
					case 2:
						num2 = 3;
						continue;
					case 3:
						if (this.ᜀ(c))
						{
							num2 = 0;
							continue;
						}
						goto IL_0067;
					case 4:
						if (Array.IndexOf<string>(sprᢓ.ᜅ, text) < 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_0105;
					case 5:
						return false;
					case 6:
						if (Array.IndexOf<string>(sprᢓ.ᜅ, c.ToString()) < 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0105;
					}
					break;
					IL_0067:
					text = c.ToString();
					string text2 = text;
					char c2 = (char)this.ᜁ[this.ᜀ + num];
					text = text2 + c2.ToString();
					num2 = 4;
					continue;
					IL_00C7:
					num2 = 1;
					continue;
					IL_0105:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C7;
					default:
						goto IL_011B;
					}
				}
			}
			return false;
			IL_011B:
			if (false)
			{
			}
			return true;
		}
	}

	// Token: 0x0600328A RID: 12938 RVA: 0x0029D620 File Offset: 0x0029C620
	private char ᜈ()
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
		return this.ᜀ(true);
	}

	// Token: 0x0600328B RID: 12939 RVA: 0x0029D664 File Offset: 0x0029C664
	private char ᜀ(bool A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0043;
			case 2:
				goto IL_0067;
			}
			if (!A_0)
			{
				break;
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
				num = 0;
				continue;
			}
			IL_0043:
			this.ᜄ.Append(this.ᜂ);
			if (true)
			{
			}
			num = 2;
		}
		IL_0067:
		return this.\u1712();
	}

	// Token: 0x0600328C RID: 12940 RVA: 0x0029D6EC File Offset: 0x0029C6EC
	private TokenType ᜇ()
	{
		for (;;)
		{
			this.ᜀ();
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_006C;
				case 1:
					goto IL_004E;
				case 2:
					num = 4;
					continue;
				case 3:
				{
					char c;
					if ((c = this.ᜈ()) != '\n')
					{
						num = 2;
						continue;
					}
					goto IL_006C;
				}
				case 4:
				{
					char c;
					if (c == '\uffff')
					{
						goto IL_0044;
					}
					goto IL_004E;
				}
				}
				break;
				IL_0044:
				num = 0;
				continue;
				IL_004E:
				num = 3;
				continue;
				IL_006C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0044;
				}
				goto Block_2;
			}
		}
		Block_2:
		if (false)
		{
		}
		return TokenType.Comment;
	}

	// Token: 0x0600328D RID: 12941 RVA: 0x0029D78C File Offset: 0x0029C78C
	private TokenType ᜆ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				char c = '<';
				char c2 = '>';
				int num = 0;
				char c3 = this.ᜈ();
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (c3 == c)
						{
							num++;
							c3 = this.ᜈ();
							num2 = 8;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A9;
						default:
							if (false)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					case 1:
						if (c3 == c2)
						{
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						c3 = this.ᜈ();
						num2 = 3;
						continue;
					case 2:
						if (num == 0)
						{
							num2 = 9;
							continue;
						}
						c3 = this.ᜈ();
						num--;
						goto IL_00A9;
					case 3:
						goto IL_00B7;
					case 4:
						goto IL_00B7;
					case 5:
						num2 = 1;
						continue;
					case 6:
						num2 = 2;
						continue;
					case 7:
						goto IL_00B7;
					case 8:
						goto IL_00B7;
					case 9:
						goto IL_0119;
					}
					break;
					IL_00A9:
					num2 = 7;
					continue;
					IL_00B7:
					num2 = 0;
				}
			}
			IL_0119:
			this.ᜈ();
			return TokenType.HexString;
		}
	}

	// Token: 0x0600328E RID: 12942 RVA: 0x0029D8CC File Offset: 0x0029C8CC
	private TokenType ᜅ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = false;
				int num = 0;
				this.ᜀ();
				bool flag3 = false;
				bool flag4 = false;
				int num2 = 36;
				for (;;)
				{
					char c2;
					char c3;
					bool flag5;
					switch (num2)
					{
					case 0:
						goto IL_017B;
					case 1:
						goto IL_0180;
					case 2:
						goto IL_0180;
					case 3:
						goto IL_0180;
					case 4:
						num2 = 6;
						continue;
					case 5:
						num2 = 34;
						continue;
					case 6:
						goto IL_04BA;
					case 7:
						if (this.ᜂ == 't')
						{
							num2 = 45;
							continue;
						}
						num2 = 41;
						continue;
					case 8:
						goto IL_04BA;
					case 9:
						if (this.ᜂ == 'b')
						{
							num2 = 39;
							continue;
						}
						num2 = 7;
						continue;
					case 10:
						goto IL_01FD;
					case 11:
						flag3 = !flag3;
						num2 = 46;
						continue;
					case 12:
						return TokenType.String;
					case 13:
						if (flag4)
						{
							num2 = 48;
							continue;
						}
						goto IL_0180;
					case 14:
						num2 = 28;
						continue;
					case 15:
						goto IL_0433;
					case 16:
						num2 = 20;
						continue;
					case 17:
					{
						char c;
						switch (c)
						{
						case '(':
							num++;
							num2 = 8;
							continue;
						case ')':
							num--;
							num2 = 27;
							continue;
						default:
							num2 = 4;
							continue;
						}
						break;
					}
					case 18:
						goto IL_0119;
					case 19:
						if (this.ᜂ == 'r')
						{
							num2 = 37;
							continue;
						}
						num2 = 22;
						continue;
					case 20:
						if (flag)
						{
							num2 = 5;
							continue;
						}
						this.ᜈ();
						num2 = 12;
						continue;
					case 21:
						if (c2 == '\\')
						{
							num2 = 11;
							continue;
						}
						flag3 = false;
						num2 = 10;
						continue;
					case 22:
						if (this.ᜂ == '\\')
						{
							num2 = 35;
							continue;
						}
						goto IL_0180;
					case 23:
						if (!flag3)
						{
							num2 = 16;
							continue;
						}
						goto IL_03A2;
					case 24:
						return TokenType.String;
					case 25:
						if (c2 != c3)
						{
							goto IL_03A2;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0119;
						default:
							if (false)
							{
							}
							num2 = 44;
							continue;
						}
						break;
					case 26:
						goto IL_04DE;
					case 27:
						goto IL_04BA;
					case 28:
						if (c2 == '\uffff')
						{
							num2 = 24;
							continue;
						}
						num2 = 25;
						continue;
					case 29:
						if (!flag3)
						{
							num2 = 31;
							continue;
						}
						goto IL_04BA;
					case 30:
						num2 = 29;
						continue;
					case 31:
					{
						char c = c2;
						num2 = 17;
						continue;
					}
					case 32:
						goto IL_0180;
					case 33:
						goto IL_0433;
					case 34:
						if (num == 0)
						{
							num2 = 0;
							continue;
						}
						c2 = this.ᜈ();
						num2 = 26;
						continue;
					case 35:
						flag5 = false;
						num2 = 32;
						continue;
					case 36:
						if (this.ᜂ == '(')
						{
							num2 = 18;
							continue;
						}
						c3 = ']';
						flag = true;
						num2 = 33;
						continue;
					case 37:
						this.ᜂ = '\r';
						num2 = 2;
						continue;
					case 38:
						if (!flag2)
						{
							num2 = 14;
							continue;
						}
						return TokenType.String;
					case 39:
						this.ᜂ = '\b';
						num2 = 3;
						continue;
					case 40:
						if (flag)
						{
							num2 = 30;
							continue;
						}
						goto IL_04BA;
					case 41:
						if (this.ᜂ == 'n')
						{
							num2 = 49;
							continue;
						}
						num2 = 19;
						continue;
					case 42:
						goto IL_0180;
					case 43:
						goto IL_04DE;
					case 44:
						num2 = 23;
						continue;
					case 45:
						this.ᜂ = '\t';
						num2 = 1;
						continue;
					case 46:
						goto IL_01FD;
					case 47:
						goto IL_04DE;
					case 48:
						num2 = 9;
						continue;
					case 49:
						this.ᜂ = '\n';
						num2 = 42;
						continue;
					}
					break;
					IL_0119:
					c3 = ')';
					flag = true;
					num2 = 15;
					continue;
					IL_0180:
					num2 = 21;
					continue;
					IL_01FD:
					flag4 = c2 == '\\';
					c2 = this.ᜀ(flag5);
					if (true)
					{
					}
					num2 = 43;
					continue;
					IL_03A2:
					flag5 = true;
					num2 = 40;
					continue;
					IL_0433:
					c2 = this.ᜈ();
					num2 = 47;
					continue;
					IL_04BA:
					num2 = 13;
					continue;
					IL_04DE:
					num2 = 38;
				}
			}
			IL_017B:
			this.ᜈ();
			return TokenType.String;
		}
	}

	// Token: 0x0600328F RID: 12943 RVA: 0x0029DE04 File Offset: 0x0029CE04
	private TokenType ᜄ()
	{
		for (;;)
		{
			this.ᜀ();
			int num = 0;
			for (;;)
			{
				char c;
				switch (num)
				{
				case 0:
					goto IL_0059;
				case 1:
					if (!this.ᜀ(c))
					{
						num = 4;
						continue;
					}
					return TokenType.Name;
				case 2:
					return TokenType.Name;
				case 3:
					if (this.ᜂ(c))
					{
						num = 2;
						continue;
					}
					goto IL_0059;
				case 4:
					if (true)
					{
					}
					num = 3;
					continue;
				}
				break;
				IL_0059:
				c = this.ᜈ();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return TokenType.Name;
				default:
					if (false)
					{
					}
					num = 1;
					break;
				}
			}
		}
		return TokenType.Name;
	}

	// Token: 0x06003290 RID: 12944 RVA: 0x0029DEB0 File Offset: 0x0029CEB0
	internal void ᜐ()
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
		this.ᜀ += 3;
	}

	// Token: 0x06003291 RID: 12945 RVA: 0x0029DEFC File Offset: 0x0029CEFC
	internal char \u1712()
	{
		for (;;)
		{
			IL_0000:
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00BD;
				case 1:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					this.ᜂ = char.MaxValue;
					this.ᜃ = char.MaxValue;
					num = 0;
					continue;
				case 3:
					goto IL_009A;
				}
				if (this.ᜁ.Length <= this.ᜀ)
				{
					num = 2;
				}
				else
				{
					this.ᜂ = this.ᜃ;
					this.ᜃ = (char)this.ᜁ[this.ᜀ++];
					num = 3;
				}
			}
		}
		IL_009A:
		IL_00BD:
		return this.ᜂ;
	}

	// Token: 0x06003292 RID: 12946 RVA: 0x0029DFD0 File Offset: 0x0029CFD0
	public TokenType ᜋ()
	{
		for (;;)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜀ();
					char c = this.ᜁ();
					char c2 = c;
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (c2 != '[')
							{
								num = 9;
								continue;
							}
							goto IL_01C4;
						case 1:
							goto IL_01BF;
						case 2:
							goto IL_013D;
						case 3:
							if (char.IsDigit(c))
							{
								num = 2;
								continue;
							}
							num = 6;
							continue;
						case 4:
							if (c == '\uffff')
							{
								num = 12;
								continue;
							}
							goto IL_0250;
						case 5:
							switch (c2)
							{
							case '"':
							case '\'':
								goto IL_00D9;
							case '#':
							case '$':
							case '&':
							case ')':
							case '*':
							case ',':
								goto IL_011D;
							case '%':
								goto IL_021C;
							case '(':
								goto IL_01C4;
							case '+':
							case '-':
								goto IL_022C;
							case '.':
								goto IL_0150;
							case '/':
								goto IL_00C7;
							default:
								num = 10;
								continue;
							}
							break;
						case 6:
							if (char.IsLetter(c))
							{
								num = 1;
								continue;
							}
							num = 4;
							continue;
						case 7:
							if (c2 != '<')
							{
								num = 11;
								continue;
							}
							goto IL_023E;
						case 8:
							goto IL_011D;
						case 9:
							num = 8;
							continue;
						case 10:
							num = 7;
							continue;
						case 11:
							num = 0;
							continue;
						case 12:
							goto IL_019D;
						}
						break;
						IL_011D:
						num = 3;
					}
				}
				IL_01C4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_01DA;
				}
				break;
			}
		}
		IL_00C7:
		return this.ᜆ = this.ᜄ();
		IL_00D9:
		return this.ᜆ = this.ᜂ();
		IL_013D:
		return this.ᜆ = this.ᜃ();
		IL_0150:
		return this.ᜆ = this.ᜃ();
		IL_019D:
		return this.ᜆ = TokenType.Eof;
		IL_01BF:
		return this.ᜆ = this.ᜂ();
		IL_01DA:
		if (false)
		{
		}
		if (true)
		{
		}
		return this.ᜆ = this.ᜅ();
		IL_021C:
		return this.ᜆ = this.ᜇ();
		IL_022C:
		return this.ᜆ = this.ᜃ();
		IL_023E:
		return this.ᜆ = this.ᜆ();
		IL_0250:
		this.\u1712();
		return TokenType.None;
	}

	// Token: 0x06003293 RID: 12947 RVA: 0x0029E238 File Offset: 0x0029D238
	private TokenType ᜃ()
	{
		for (;;)
		{
			char c = this.ᜂ;
			char c2 = c;
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0109;
				case 1:
					if (true)
					{
					}
					this.ᜄ.Append(this.ᜂ);
					num = 10;
					continue;
				case 2:
					if (c != '.')
					{
						num = 5;
						continue;
					}
					this.ᜄ.Append(this.ᜂ);
					num = 4;
					continue;
				case 3:
					goto IL_0109;
				case 4:
					goto IL_014B;
				case 5:
					return TokenType.Integer;
				case 6:
					num = 0;
					continue;
				case 7:
					if (char.IsDigit(c))
					{
						num = 1;
						continue;
					}
					num = 2;
					continue;
				case 8:
					switch (c2)
					{
					case '+':
					case '-':
						this.ᜄ.Append(this.ᜂ);
						c = this.\u1712();
						num = 9;
						continue;
					case ',':
						goto IL_0109;
					default:
						num = 6;
						continue;
					}
					break;
				case 9:
					goto IL_0109;
				case 10:
					goto IL_014B;
				}
				break;
				IL_0109:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_014B:
					c = this.\u1712();
					num = 3;
					break;
				default:
					if (false)
					{
					}
					num = 7;
					break;
				}
			}
		}
		return TokenType.Integer;
	}

	// Token: 0x06003294 RID: 12948 RVA: 0x0029E3A4 File Offset: 0x0029D3A4
	private TokenType ᜂ()
	{
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				this.ᜀ();
				char c = this.ᜂ;
				int num = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					}
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_0055;
					case 1:
						goto IL_006E;
					case 2:
						goto IL_0055;
					case 3:
						if (!this.ᜁ(c))
						{
							num = 1;
							continue;
						}
						c = this.ᜈ();
						num = 0;
						continue;
					}
					break;
					IL_0055:
					num = 3;
				}
			}
		}
		IL_006E:
		if (true)
		{
		}
		return TokenType.Operator;
	}

	// Token: 0x06003295 RID: 12949 RVA: 0x0029E43C File Offset: 0x0029D43C
	private bool ᜂ(char A_0)
	{
		for (;;)
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0 != '/')
					{
						num = 4;
						continue;
					}
					return true;
				case 1:
					if (A_0 <= '/')
					{
						num = 7;
						continue;
					}
					num = 9;
					continue;
				case 2:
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
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0137;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					}
					break;
				case 3:
					num = 10;
					continue;
				case 4:
					goto IL_0137;
				case 5:
					num = 0;
					continue;
				case 6:
					return false;
				case 7:
					num = 2;
					continue;
				case 8:
					num = 11;
					continue;
				case 9:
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
				case 10:
					switch (A_0)
					{
					case '[':
					case ']':
						return true;
					case '\\':
						return false;
					default:
						num = 8;
						continue;
					}
					break;
				case 11:
					return false;
				}
				break;
				IL_0137:
				num = 6;
			}
		}
		return true;
	}

	// Token: 0x06003296 RID: 12950 RVA: 0x0029E590 File Offset: 0x0029D590
	private bool ᜁ(char A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 != '\'')
				{
					if (true)
					{
					}
					num = 6;
					continue;
				}
				return true;
			case 1:
				num = 4;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A3;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				return false;
			case 4:
				if (A_0 != '"')
				{
					goto IL_00A3;
				}
				return true;
			case 5:
				num = 0;
				continue;
			case 6:
				num = 7;
				continue;
			case 7:
				if (A_0 != '*')
				{
					num = 3;
					continue;
				}
				return true;
			}
			if (!char.IsLetter(A_0))
			{
				num = 1;
				continue;
			}
			return true;
			IL_00A3:
			num = 5;
		}
		return false;
	}

	// Token: 0x06003297 RID: 12951 RVA: 0x0029E65C File Offset: 0x0029D65C
	private bool ᜀ(char A_0)
	{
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
				break;
			}
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0075;
				case 1:
					num = 3;
					continue;
				case 2:
					num = 5;
					continue;
				case 3:
					if (true)
					{
					}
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
						num = 2;
						continue;
					}
					break;
				case 4:
					if (A_0 != '\0')
					{
						num = 1;
						continue;
					}
					return true;
				case 5:
					if (A_0 == ' ')
					{
						num = 0;
						continue;
					}
					return false;
				}
				break;
			}
		}
		return true;
		IL_0075:
		return true;
	}

	// Token: 0x06003298 RID: 12952 RVA: 0x0029E71C File Offset: 0x0029D71C
	private char ᜁ()
	{
		int num = 9;
		for (;;)
		{
			if (true)
			{
			}
			switch (num)
			{
			case 1:
				goto IL_00D7;
			case 2:
			{
				char c;
				if (c != '\0')
				{
					num = 5;
					continue;
				}
				goto IL_00D7;
			}
			case 3:
				num = 7;
				continue;
			case 4:
				goto IL_009D;
			case 5:
				num = 6;
				continue;
			case 6:
			{
				char c;
				switch (c)
				{
				case '\t':
				case '\n':
				case '\f':
				case '\r':
					goto IL_00D7;
				case '\v':
					goto IL_0042;
				default:
					num = 3;
					continue;
				}
				break;
			}
			case 7:
			{
				char c;
				if (c == ' ')
				{
					num = 1;
					continue;
				}
				goto IL_0042;
			}
			case 8:
			{
				if (this.ᜂ == '\uffff')
				{
					num = 4;
					continue;
				}
				char c = this.ᜂ;
				num = 2;
				continue;
			}
			}
			IL_007D:
			num = 8;
			continue;
			goto IL_007D;
			IL_00D7:
			this.\u1712();
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0114;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
		}
		IL_0042:
		return this.ᜂ;
		IL_009D:
		IL_0114:
		return this.ᜂ;
	}

	// Token: 0x06003299 RID: 12953 RVA: 0x0029E844 File Offset: 0x0029D844
	private void ᜀ()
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
		this.ᜄ.Length = 0;
	}

	// Token: 0x0600329A RID: 12954 RVA: 0x0029E88C File Offset: 0x0029D88C
	internal StringBuilder ᜏ()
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
		return this.ᜄ;
	}

	// Token: 0x0600329B RID: 12955 RVA: 0x0029E8D0 File Offset: 0x0029D8D0
	internal TokenType ᜊ()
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
		return this.ᜆ;
	}

	// Token: 0x0600329C RID: 12956 RVA: 0x0029E914 File Offset: 0x0029D914
	// Note: this type is marked as 'beforefieldinit'.
	static sprᢓ()
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		sprᢓ.ᜅ = new string[]
		{
			PdfNamedAction.b("튅\ue287", num),
			PdfNamedAction.b("ꆅ", num),
			PdfNamedAction.b("튅슇", num),
			PdfNamedAction.b("ꒅ", num)
		};
	}

	// Token: 0x040027D1 RID: 10193
	private int ᜀ;

	// Token: 0x040027D2 RID: 10194
	private byte[] ᜁ;

	// Token: 0x040027D3 RID: 10195
	private char ᜂ;

	// Token: 0x040027D4 RID: 10196
	private char ᜃ;

	// Token: 0x040027D5 RID: 10197
	private StringBuilder ᜄ = new StringBuilder();

	// Token: 0x040027D6 RID: 10198
	private static string[] ᜅ;

	// Token: 0x040027D7 RID: 10199
	private TokenType ᜆ;
}
