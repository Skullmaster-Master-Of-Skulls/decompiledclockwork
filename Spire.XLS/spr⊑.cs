using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200043F RID: 1087
internal class spr\u2291
{
	// Token: 0x0600414F RID: 16719 RVA: 0x002494D4 File Offset: 0x002484D4
	public spr\u2291(XlsWorkbook A_0)
	{
		int num = 1;
		this.ᜉ = new StringBuilder();
		this.ᜋ = ',';
		this.ᜌ = NumberFormatInfo.CurrentInfo;
		this.ᜍ = -1;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("唶嘸吺嘼", num));
		}
		this.ᜊ = A_0;
	}

	// Token: 0x06004150 RID: 16720 RVA: 0x00249538 File Offset: 0x00248538
	public void ᜁ(string A_0)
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
		this.ᜄ = A_0;
		this.ᜂ = A_0.Length;
		this.ᜃ = 0;
		this.ᜊ();
	}

	// Token: 0x06004151 RID: 16721 RVA: 0x00249594 File Offset: 0x00248594
	private void ᜊ()
	{
		if (this.ᜃ < this.ᜂ)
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
					goto IL_002E;
				}
			}
			IL_002E:
			if (false)
			{
			}
			this.ᜁ = this.ᜄ[this.ᜃ];
			this.ᜃ++;
			return;
		}
		this.ᜁ = '\u0001';
	}

	// Token: 0x06004152 RID: 16722 RVA: 0x0024960C File Offset: 0x0024860C
	private void ᜀ(char A_0)
	{
		for (;;)
		{
			int num = Math.Min(this.ᜄ.Length - 1, this.ᜃ);
			int num2 = this.ᜄ.LastIndexOf(A_0, num);
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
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
						int num4 = this.ᜃ - num2;
						this.ᜃ = num2 + 1;
						this.ᜉ.Remove(this.ᜉ.Length - num4 + 1, num4 - 1);
						this.ᜁ = A_0;
						if (true)
						{
						}
						num3 = 2;
						continue;
					}
					}
					break;
				case 1:
					if (num2 >= 0)
					{
						num3 = 0;
						continue;
					}
					return;
				case 2:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x06004153 RID: 16723 RVA: 0x002496DC File Offset: 0x002486DC
	public void ᜋ()
	{
		int num = 9;
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜇ = this.ᜆ;
				this.ᜈ = this.ᜅ;
				this.ᜉ.Length = 0;
				int num2 = 10;
				for (;;)
				{
					char c;
					char c2;
					char c3;
					char c4;
					switch (num2)
					{
					case 0:
						goto IL_02E0;
					case 1:
						goto IL_02E0;
					case 2:
					{
						int num3;
						if (num3 / this.ᜀ(this.ᜄ, '!', '\'') <= 2)
						{
							num2 = 45;
							continue;
						}
						goto IL_0234;
					}
					case 3:
						if (c != '^')
						{
							num2 = 15;
							continue;
						}
						this.ᜆ = FormulaToken.tPower;
						this.ᜊ();
						num2 = 42;
						continue;
					case 4:
						goto IL_02E0;
					case 5:
						c2 = this.ᜄ[this.ᜄ.IndexOf(this.ᜁ) + 1];
						num2 = 43;
						continue;
					case 6:
						goto IL_02E0;
					case 7:
						goto IL_07E0;
					case 8:
						this.ᜄ();
						num2 = 16;
						continue;
					case 9:
						if (c != '\u0001')
						{
							num2 = 25;
							continue;
						}
						this.ᜆ = FormulaToken.EndOfFormula;
						num2 = 67;
						continue;
					case 10:
						if (this.ᜆ != FormulaToken.DDELink)
						{
							num2 = 52;
							continue;
						}
						goto IL_05C8;
					case 11:
						return;
					case 12:
						switch (c)
						{
						case '"':
							this.ᜍ = -1;
							this.ᜀ(true);
							this.ᜆ = FormulaToken.tStringConstant;
							num2 = 1;
							continue;
						case '#':
							this.ᜂ();
							num2 = 14;
							continue;
						case '$':
						case ',':
						case '.':
						case '0':
						case '1':
						case '2':
						case '3':
						case '4':
						case '5':
						case '6':
						case '7':
						case '8':
						case '9':
						case ';':
							goto IL_0823;
						case '%':
							this.ᜊ();
							this.ᜆ = FormulaToken.tPercent;
							num2 = 0;
							continue;
						case '&':
							this.ᜊ();
							this.ᜆ = FormulaToken.tConcat;
							num2 = 47;
							continue;
						case '\'':
							this.ᜍ = -1;
							num2 = 50;
							continue;
						case '(':
							this.ᜊ();
							this.ᜆ = FormulaToken.tParentheses;
							num2 = 40;
							continue;
						case ')':
							this.ᜊ();
							this.ᜆ = FormulaToken.CloseParenthesis;
							num2 = 56;
							continue;
						case '*':
							this.ᜊ();
							this.ᜆ = FormulaToken.tMul;
							num2 = 66;
							continue;
						case '+':
							this.ᜊ();
							this.ᜆ = FormulaToken.tAdd;
							num2 = 62;
							continue;
						case '-':
							this.ᜊ();
							this.ᜆ = FormulaToken.tSub;
							num2 = 69;
							continue;
						case '/':
							this.ᜊ();
							this.ᜆ = FormulaToken.tDiv;
							num2 = 53;
							continue;
						case ':':
							this.ᜊ();
							this.ᜆ = FormulaToken.tCellRange;
							num2 = 36;
							continue;
						case '<':
							this.ᜇ();
							num2 = 4;
							continue;
						case '=':
							this.ᜊ();
							this.ᜆ = FormulaToken.tEqual;
							num2 = 28;
							continue;
						case '>':
							this.ᜈ();
							num2 = 51;
							continue;
						default:
							num2 = 61;
							continue;
						}
						break;
					case 13:
						goto IL_06AE;
					case 14:
						goto IL_02E0;
					case 15:
						num2 = 54;
						continue;
					case 16:
						goto IL_02E0;
					case 17:
						c3 = this.ᜄ[this.ᜄ.IndexOf(this.ᜁ) - 1];
						num2 = 22;
						continue;
					case 18:
						goto IL_02E0;
					case 19:
					{
						int num3 = this.ᜁ(this.ᜄ, '\'');
						num2 = 27;
						continue;
					}
					case 20:
						goto IL_02E0;
					case 21:
						this.ᜉ();
						num2 = 6;
						continue;
					case 22:
						goto IL_0781;
					case 23:
						if (this.ᜁ != '.')
						{
							num2 = 64;
							continue;
						}
						goto IL_051F;
					case 24:
						if (this.ᜄ.IndexOf(this.ᜁ) > 0)
						{
							num2 = 17;
							continue;
						}
						goto IL_0781;
					case 25:
						num2 = 12;
						continue;
					case 26:
						goto IL_0823;
					case 27:
					{
						int num3;
						if (num3 % 2 == 0)
						{
							num2 = 73;
							continue;
						}
						goto IL_07E0;
					}
					case 28:
						goto IL_02E0;
					case 29:
						this.ᜊ();
						this.ᜆ = FormulaToken.Comma;
						num2 = 18;
						continue;
					case 30:
						goto IL_02E0;
					case 31:
						if (this.ᜁ == ' ')
						{
							num2 = 8;
							continue;
						}
						goto IL_02E0;
					case 32:
						if (char.IsDigit(c2))
						{
							num2 = 68;
							continue;
						}
						goto IL_0293;
					case 33:
						goto IL_0823;
					case 34:
						goto IL_0234;
					case 35:
						if (this.ᜁ == c4)
						{
							num2 = 55;
							continue;
						}
						goto IL_0293;
					case 36:
						goto IL_02E0;
					case 37:
						if (this.ᜄ.IndexOf(this.ᜁ) < this.ᜄ.Length - 1)
						{
							num2 = 5;
							continue;
						}
						goto IL_06AE;
					case 38:
						goto IL_02E0;
					case 39:
						if (this.ᜇ == FormulaToken.DDELink)
						{
							num2 = 44;
							continue;
						}
						this.ᜆ = FormulaToken.Identifier;
						this.ᜅ();
						num2 = 49;
						continue;
					case 40:
						goto IL_02E0;
					case 41:
						if (c <= '>')
						{
							num2 = 59;
							continue;
						}
						num2 = 3;
						continue;
					case 42:
						goto IL_02E0;
					case 43:
						goto IL_06AE;
					case 44:
						this.ᜊ();
						num2 = 30;
						continue;
					case 45:
						num2 = 72;
						continue;
					case 46:
						this.ᜅ();
						num2 = 38;
						continue;
					case 47:
						goto IL_02E0;
					case 48:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0422;
						default:
							if (false)
							{
							}
							if (this.ᜁ > ' ')
							{
								num2 = 46;
								continue;
							}
							num2 = 31;
							continue;
						}
						break;
					case 49:
						goto IL_02E0;
					case 50:
						if (this.ᜄ.Contains(RecordTableEnumerator.b("ᠾ", num)))
						{
							num2 = 19;
							continue;
						}
						goto IL_0234;
					case 51:
						goto IL_02E0;
					case 52:
						this.ᜆ = FormulaToken.None;
						num2 = 58;
						continue;
					case 53:
						goto IL_02E0;
					case 54:
						if (c != '{')
						{
							num2 = 57;
							continue;
						}
						this.ᜁ();
						this.ᜆ = FormulaToken.tArray1;
						num2 = 74;
						continue;
					case 55:
						num2 = 71;
						continue;
					case 56:
						goto IL_02E0;
					case 57:
						num2 = 26;
						continue;
					case 58:
						goto IL_05C8;
					case 59:
						num2 = 9;
						continue;
					case 60:
						if (this.ᜆ != FormulaToken.None)
						{
							num2 = 11;
							continue;
						}
						this.ᜊ();
						num2 = 13;
						continue;
					case 61:
						goto IL_0422;
					case 62:
						goto IL_02E0;
					case 63:
						if (char.IsDigit(this.ᜁ))
						{
							num2 = 21;
							continue;
						}
						num2 = 23;
						continue;
					case 64:
						num2 = 35;
						continue;
					case 65:
						num2 = 32;
						continue;
					case 66:
						goto IL_02E0;
					case 67:
						goto IL_02E0;
					case 68:
						goto IL_051F;
					case 69:
						goto IL_02E0;
					case 70:
						if (true)
						{
						}
						if (this.ᜁ == this.ᜋ)
						{
							num2 = 29;
							continue;
						}
						num2 = 48;
						continue;
					case 71:
						if (char.IsDigit(c3))
						{
							num2 = 65;
							continue;
						}
						goto IL_0293;
					case 72:
						if ((this.ᜀ(this.ᜄ, '(') + this.ᜀ(this.ᜄ, ')')) % 2 != 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_0234;
					case 73:
						num2 = 2;
						continue;
					case 74:
						goto IL_02E0;
					}
					break;
					IL_0234:
					this.ᜀ(true);
					num2 = 39;
					continue;
					IL_0293:
					c = this.ᜁ;
					num2 = 41;
					continue;
					IL_02E0:
					num2 = 60;
					continue;
					IL_0422:
					num2 = 33;
					continue;
					IL_051F:
					this.ᜉ();
					num2 = 20;
					continue;
					IL_05C8:
					c4 = this.ᜌ.NumberDecimalSeparator[0];
					c3 = ' ';
					c2 = ' ';
					num2 = 24;
					continue;
					IL_06AE:
					this.ᜅ = this.ᜃ;
					num2 = 63;
					continue;
					IL_0781:
					num2 = 37;
					continue;
					IL_07E0:
					this.ᜍ = this.ᜄ.LastIndexOf('\'');
					num2 = 34;
					continue;
					IL_0823:
					num2 = 70;
				}
			}
			return;
		}
	}

	// Token: 0x06004154 RID: 16724 RVA: 0x0024A090 File Offset: 0x00249090
	private int ᜁ(string A_0, char A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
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
					num = 0;
					char[] array = A_0.ToCharArray();
					char[] array2 = array;
					int num2 = 0;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_00BD;
						case 1:
							goto IL_00BD;
						case 2:
							return num;
						case 3:
						{
							if (true)
							{
							}
							char c;
							if (c == A_1)
							{
								num3 = 5;
								continue;
							}
							goto IL_0072;
						}
						case 4:
						{
							if (num2 >= array2.Length)
							{
								num3 = 2;
								continue;
							}
							char c = array2[num2];
							num3 = 3;
							continue;
						}
						case 5:
							num++;
							num3 = 6;
							continue;
						case 6:
							goto IL_0072;
						}
						break;
						IL_0072:
						num2++;
						num3 = 0;
						continue;
						IL_00BD:
						num3 = 4;
					}
					break;
				}
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06004155 RID: 16725 RVA: 0x0024A17C File Offset: 0x0024917C
	private int ᜀ(string A_0, char A_1)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				bool flag = false;
				num = 0;
				char[] array = A_0.ToCharArray();
				char[] array2 = array;
				int num2 = 0;
				int num3 = 10;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num++;
						num3 = 4;
						continue;
					case 1:
					{
						char c;
						if (c != A_1)
						{
							goto IL_0076;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0076;
						default:
							if (false)
							{
							}
							num3 = 11;
							continue;
						}
						break;
					}
					case 2:
						goto IL_012C;
					case 3:
					{
						char c;
						if (c == '\'')
						{
							if (true)
							{
							}
							num3 = 8;
							continue;
						}
						goto IL_012C;
					}
					case 4:
						goto IL_0076;
					case 5:
						return num;
					case 6:
					{
						if (num2 >= array2.Length)
						{
							num3 = 5;
							continue;
						}
						char c = array2[num2];
						num3 = 1;
						continue;
					}
					case 7:
						goto IL_00BD;
					case 8:
						flag = !flag;
						num3 = 2;
						continue;
					case 9:
						if (!flag)
						{
							num3 = 0;
							continue;
						}
						goto IL_0076;
					case 10:
						goto IL_00BD;
					case 11:
						num3 = 9;
						continue;
					}
					break;
					IL_0076:
					num3 = 3;
					continue;
					IL_00BD:
					num3 = 6;
					continue;
					IL_012C:
					num2++;
					num3 = 7;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06004156 RID: 16726 RVA: 0x0024A2E4 File Offset: 0x002492E4
	private int ᜀ(string A_0, char A_1, char A_2)
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				IL_003B:
				num = 0;
				int num2 = 0;
				char[] array = A_0.ToCharArray();
				char[] array2 = array;
				int num3 = 0;
				for (;;)
				{
					IL_004C:
					int num4 = 1;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							return num;
						case 1:
							goto IL_00D3;
						case 2:
							if (array[num2 - 1] == A_2)
							{
								num4 = 4;
								continue;
							}
							goto IL_0061;
						case 3:
							goto IL_0061;
						case 4:
							num++;
							num4 = 3;
							continue;
						case 5:
							num4 = 2;
							continue;
						case 6:
						{
							char c;
							if (c == A_1)
							{
								num4 = 5;
								continue;
							}
							goto IL_0061;
						}
						case 7:
							goto IL_00D3;
						case 8:
						{
							if (num3 >= array2.Length)
							{
								num4 = 0;
								continue;
							}
							char c = array2[num3];
							num4 = 6;
							continue;
						}
						}
						goto IL_003B;
						IL_0061:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004C;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2++;
							num3++;
							num4 = 7;
							continue;
						}
						IL_00D3:
						num4 = 8;
					}
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06004157 RID: 16727 RVA: 0x0024A40C File Offset: 0x0024940C
	public void ᜐ()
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
		this.ᜈ = this.ᜅ;
		this.ᜇ = this.ᜆ;
	}

	// Token: 0x06004158 RID: 16728 RVA: 0x0024A460 File Offset: 0x00249460
	public void ᜌ()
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
		this.ᜅ = this.ᜈ;
		this.ᜆ = this.ᜇ;
		this.ᜁ = this.ᜄ[this.ᜅ];
		this.ᜉ.Length = 0;
	}

	// Token: 0x06004159 RID: 16729 RVA: 0x0024A4D8 File Offset: 0x002494D8
	private void ᜉ()
	{
		for (;;)
		{
			this.ᜆ = FormulaToken.tInteger;
			this.ᜆ();
			int num = 8;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜆ = FormulaToken.tNumber;
					this.ᜉ.Append(this.ᜁ);
					this.ᜊ();
					goto IL_01DE;
				case 1:
					goto IL_00A4;
				case 2:
					num = 12;
					continue;
				case 3:
					this.ᜆ = FormulaToken.Identifier;
					this.ᜉ.Append(this.ᜁ);
					this.ᜊ();
					this.ᜆ();
					num = 9;
					continue;
				case 4:
					goto IL_007F;
				case 5:
					if (this.ᜁ != '-')
					{
						num = 2;
						continue;
					}
					goto IL_007F;
				case 6:
					if (this.ᜁ == ':')
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					goto IL_00A2;
				case 8:
					if (this.ᜁ == this.ᜌ.NumberDecimalSeparator[0])
					{
						num = 10;
						continue;
					}
					goto IL_00A4;
				case 9:
					return;
				case 10:
					this.ᜆ = FormulaToken.tNumber;
					this.ᜉ.Append(this.ᜁ);
					this.ᜊ();
					this.ᜆ();
					num = 1;
					continue;
				case 11:
					if (char.ToUpper(this.ᜁ) == 'E')
					{
						num = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01DE;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 12:
					if (this.ᜁ == '+')
					{
						if (true)
						{
						}
						num = 4;
						continue;
					}
					goto IL_0078;
				}
				break;
				IL_007F:
				this.ᜉ.Append(this.ᜁ);
				this.ᜊ();
				num = 7;
				continue;
				IL_00A4:
				num = 11;
				continue;
				IL_01DE:
				num = 5;
			}
		}
		IL_0078:
		this.ᜆ();
		return;
		IL_00A2:
		goto IL_0078;
	}

	// Token: 0x0600415A RID: 16730 RVA: 0x0024A6E8 File Offset: 0x002496E8
	private void ᜈ()
	{
		for (;;)
		{
			if (true)
			{
			}
			this.ᜊ();
			if (this.ᜁ == '=')
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0049;
			}
		}
		this.ᜊ();
		this.ᜆ = FormulaToken.tGreaterEqual;
		return;
		IL_0049:
		if (false)
		{
		}
		this.ᜆ = FormulaToken.tGreater;
	}

	// Token: 0x0600415B RID: 16731 RVA: 0x0024A74C File Offset: 0x0024974C
	private void ᜇ()
	{
		for (;;)
		{
			this.ᜊ();
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005E;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ == '=')
						{
							num = 1;
							continue;
						}
						num = 2;
						continue;
					case 1:
						goto IL_005C;
					case 2:
						if (this.ᜁ == '>')
						{
							num = 3;
							continue;
						}
						goto IL_009B;
					case 3:
						goto IL_008A;
					}
					break;
				}
				break;
			}
			}
		}
		IL_005C:
		this.ᜊ();
		this.ᜆ = FormulaToken.tLessEqual;
		return;
		IL_005E:
		this.ᜊ();
		this.ᜆ = FormulaToken.tNotEqual;
		return;
		IL_008A:
		goto IL_005E;
		IL_009B:
		this.ᜆ = FormulaToken.tLessThan;
	}

	// Token: 0x0600415C RID: 16732 RVA: 0x0024A808 File Offset: 0x00249808
	private void ᜆ()
	{
		int num = 2;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					if (!char.IsDigit(this.ᜁ))
					{
						num = 1;
						continue;
					}
					this.ᜉ.Append(this.ᜁ);
					this.ᜊ();
					num = 3;
					continue;
				case 1:
					return;
				}
				IL_0046:
				num = 0;
				break;
				goto IL_0046;
			}
		}
	}

	// Token: 0x0600415D RID: 16733 RVA: 0x0024A8A8 File Offset: 0x002498A8
	private void ᜀ(char A_0, char A_1)
	{
		for (;;)
		{
			Stack<char> stack = new Stack<char>();
			stack.Push(A_0);
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					stack.Pop();
					num = 5;
					continue;
				case 2:
					stack.Push(A_0);
					num = 6;
					continue;
				case 3:
					if (this.ᜁ == A_0)
					{
						num = 2;
						continue;
					}
					goto IL_0064;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0064;
					default:
						if (false)
						{
						}
						goto IL_008A;
					}
					break;
				case 5:
					if (stack.Count == 0)
					{
						num = 7;
						continue;
					}
					goto IL_00C3;
				case 6:
					goto IL_00C3;
				case 7:
					return;
				case 8:
					if (this.ᜁ == A_1)
					{
						num = 1;
						continue;
					}
					goto IL_00C3;
				case 9:
					if (this.ᜁ == '\u0001')
					{
						num = 0;
						continue;
					}
					goto IL_008A;
				}
				break;
				IL_0064:
				if (true)
				{
				}
				num = 8;
				continue;
				IL_008A:
				this.ᜊ();
				this.ᜉ.Append(this.ᜁ);
				num = 3;
				continue;
				IL_00C3:
				num = 9;
			}
		}
	}

	// Token: 0x0600415E RID: 16734 RVA: 0x0024A9E4 File Offset: 0x002499E4
	private void ᜅ()
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				bool flag2 = false;
				int num2 = 0;
				int num3 = 18;
				for (;;)
				{
					char c;
					string text;
					switch (num3)
					{
					case 0:
						if (this.ᜁ == ':')
						{
							num3 = 23;
							continue;
						}
						goto IL_0505;
					case 1:
						if (this.ᜁ != '#')
						{
							num3 = 60;
							continue;
						}
						goto IL_04DE;
					case 2:
						num3 = 1;
						continue;
					case 3:
						goto IL_0242;
					case 4:
						if (this.ᜁ == '(')
						{
							num3 = 28;
							continue;
						}
						num3 = 31;
						continue;
					case 5:
						goto IL_0176;
					case 6:
						num3 = 37;
						continue;
					case 7:
						if (c != '\u0001')
						{
							num3 = 13;
							continue;
						}
						goto IL_02E6;
					case 8:
						goto IL_0451;
					case 9:
						if (num2 > 1)
						{
							num3 = 38;
							continue;
						}
						goto IL_0505;
					case 10:
						goto IL_0242;
					case 11:
						if (this.ᜁ == '\'')
						{
							num3 = 42;
							continue;
						}
						goto IL_0242;
					case 12:
						if (this.ᜁ != '!')
						{
							num3 = 6;
							continue;
						}
						goto IL_04DE;
					case 13:
						goto IL_03B9;
					case 14:
						if (this.ᜁ != '.')
						{
							num3 = 54;
							continue;
						}
						goto IL_04DE;
					case 15:
						goto IL_0543;
					case 16:
						goto IL_02E6;
					case 17:
						if (this.ᜁ == '\u0001')
						{
							num3 = 16;
							continue;
						}
						goto IL_03B9;
					case 18:
						goto IL_0543;
					case 19:
						if (this.ᜆ == FormulaToken.DDELink)
						{
							num3 = 20;
							continue;
						}
						num3 = 9;
						continue;
					case 20:
						this.ᜊ();
						num3 = 29;
						continue;
					case 21:
						c = ']';
						this.ᜀ(this.ᜁ, c);
						c = '\u0001';
						num3 = 10;
						continue;
					case 22:
						num3 = 4;
						continue;
					case 23:
						flag2 = true;
						goto IL_0207;
					case 24:
						goto IL_05F1;
					case 25:
						num3 = 14;
						continue;
					case 26:
						if (this.ᜁ == '|')
						{
							num3 = 8;
							continue;
						}
						num3 = 47;
						continue;
					case 27:
						if (this.ᜆ != FormulaToken.DDELink)
						{
							num3 = 22;
							continue;
						}
						return;
					case 28:
						goto IL_06AA;
					case 29:
						goto IL_05F1;
					case 30:
						goto IL_01AE;
					case 31:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0207;
						default:
							if (false)
							{
							}
							if (string.Compare(text, RecordTableEnumerator.b("䠻䰽㔿❁", num), StringComparison.CurrentCultureIgnoreCase) == 0)
							{
								num3 = 58;
								continue;
							}
							num3 = 50;
							continue;
						}
						break;
					case 32:
						num3 = 36;
						continue;
					case 33:
						num3 = 12;
						continue;
					case 34:
						this.ᜆ = (flag ? FormulaToken.Identifier3D : FormulaToken.Identifier);
						num3 = 63;
						continue;
					case 35:
						if (this.ᜁ != '\'')
						{
							num3 = 2;
							continue;
						}
						goto IL_04DE;
					case 36:
						if (this.ᜁ != '[')
						{
							num3 = 40;
							continue;
						}
						goto IL_04DE;
					case 37:
						if (this.ᜁ != ':')
						{
							num3 = 25;
							continue;
						}
						goto IL_04DE;
					case 38:
						num3 = 56;
						continue;
					case 39:
						if (this.ᜁ != '_')
						{
							num3 = 33;
							continue;
						}
						goto IL_04DE;
					case 40:
						num3 = 35;
						continue;
					case 41:
						num3 = 39;
						continue;
					case 42:
						c = this.ᜁ;
						num3 = 3;
						continue;
					case 43:
						num3 = 17;
						continue;
					case 44:
						if (!char.IsLetterOrDigit(this.ᜁ))
						{
							num3 = 45;
							continue;
						}
						goto IL_04DE;
					case 45:
						num3 = 61;
						continue;
					case 46:
						flag = true;
						num2++;
						num3 = 19;
						continue;
					case 47:
						if (this.ᜉ.ToString() == RecordTableEnumerator.b("猻䠽┿ぁ㉃⽅ⵇ㵉测浍ɏᝑቓ睕", num))
						{
							num3 = 5;
							continue;
						}
						num3 = 62;
						continue;
					case 48:
						goto IL_05F1;
					case 49:
						goto IL_0200;
					case 50:
						if (string.Compare(text, RecordTableEnumerator.b("娻弽ⰿㅁ⅃", num), StringComparison.CurrentCultureIgnoreCase) == 0)
						{
							num3 = 30;
							continue;
						}
						if (true)
						{
						}
						num3 = 26;
						continue;
					case 51:
						if (this.ᜁ == '!')
						{
							num3 = 46;
							continue;
						}
						num3 = 0;
						continue;
					case 52:
						if (this.ᜁ == '[')
						{
							num3 = 21;
							continue;
						}
						num3 = 11;
						continue;
					case 53:
						if (this.ᜁ != c)
						{
							num3 = 43;
							continue;
						}
						goto IL_02E6;
					case 54:
						num3 = 55;
						continue;
					case 55:
						if (this.ᜁ != '$')
						{
							num3 = 32;
							continue;
						}
						goto IL_04DE;
					case 56:
						if (flag2)
						{
							num3 = 64;
							continue;
						}
						goto IL_0505;
					case 57:
						if (this.ᜁ != ']')
						{
							num3 = 24;
							continue;
						}
						goto IL_04DE;
					case 58:
						goto IL_05CB;
					case 59:
						goto IL_0505;
					case 60:
						num3 = 57;
						continue;
					case 61:
						if (this.ᜁ < '\u0080')
						{
							num3 = 41;
							continue;
						}
						goto IL_04DE;
					case 62:
						if (this.ᜉ.ToString().EndsWith(RecordTableEnumerator.b("ᴻᴽሿ\u0741Ƀ杅", num)))
						{
							num3 = 49;
							continue;
						}
						num3 = 34;
						continue;
					case 63:
						return;
					case 64:
						this.ᜀ(':');
						num3 = 48;
						continue;
					}
					break;
					IL_0207:
					num3 = 59;
					continue;
					IL_0242:
					num3 = 7;
					continue;
					IL_02E6:
					this.ᜊ();
					num3 = 15;
					continue;
					IL_03B9:
					this.ᜊ();
					this.ᜉ.Append(this.ᜁ);
					num3 = 53;
					continue;
					IL_04DE:
					num3 = 51;
					continue;
					IL_0505:
					this.ᜉ.Append(this.ᜁ);
					c = '\u0001';
					num3 = 52;
					continue;
					IL_0543:
					num3 = 44;
					continue;
					IL_05F1:
					text = this.ᜉ.ToString();
					num3 = 27;
				}
			}
			IL_0176:
			this.ᜆ = FormulaToken.Identifier3D;
			return;
			IL_01AE:
			this.ᜆ = FormulaToken.ValueFalse;
			return;
			IL_0200:
			this.ᜆ = FormulaToken.tError;
			return;
			IL_0451:
			this.ᜊ();
			this.ᜆ = FormulaToken.DDELink;
			return;
			IL_05CB:
			this.ᜆ = FormulaToken.ValueTrue;
			return;
			IL_06AA:
			this.ᜆ = FormulaToken.tFunction1;
			return;
		}
	}

	// Token: 0x0600415F RID: 16735 RVA: 0x0024B16C File Offset: 0x0024A16C
	private void ᜄ()
	{
		if (true)
		{
		}
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜁ != ' ')
				{
					num = 1;
					continue;
				}
				this.ᜉ.Append(this.ᜁ);
				this.ᜊ();
				num = 3;
				continue;
			case 1:
				goto IL_0044;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0044;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			IL_002A:
			num = 0;
			continue;
			goto IL_002A;
		}
		IL_0044:
		this.ᜆ = FormulaToken.Space;
	}

	// Token: 0x06004160 RID: 16736 RVA: 0x0024B214 File Offset: 0x0024A214
	private void ᜀ(bool A_0)
	{
		int num = 0;
		for (;;)
		{
			char c = '\0';
			int num2 = 12;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 17;
					continue;
				case 1:
					if (this.ᜃ())
					{
						num2 = 6;
						continue;
					}
					goto IL_0080;
				case 2:
					c = this.ᜁ;
					this.ᜊ();
					num2 = 10;
					continue;
				case 3:
					this.ᜉ.Append(this.ᜁ);
					this.ᜊ();
					num2 = 15;
					continue;
				case 4:
					num2 = 1;
					continue;
				case 5:
					num2 = 9;
					continue;
				case 6:
					this.ᜊ();
					num2 = 13;
					continue;
				case 7:
					goto IL_019C;
				case 8:
					goto IL_00D8;
				case 9:
					if (A_0)
					{
						num2 = 16;
						continue;
					}
					return;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D8;
					default:
						if (false)
						{
						}
						goto IL_013F;
					}
					break;
				case 11:
					goto IL_013F;
				case 12:
					if (A_0)
					{
						num2 = 2;
						continue;
					}
					goto IL_013F;
				case 13:
					if (this.ᜁ == c)
					{
						num2 = 3;
						continue;
					}
					return;
				case 14:
					if (this.ᜁ == '\u0001')
					{
						num2 = 5;
						continue;
					}
					num2 = 8;
					continue;
				case 15:
					goto IL_013F;
				case 16:
					this.ᜀ(RecordTableEnumerator.b("缵嘷夹医匽〿⹁⅃㉅ⵇ橉㽋㩍≏㭑㩓ㅕ瑗穙ㅛ㝝\u135fᅡ\u0d63ࡥཧ䩩", num) + c + RecordTableEnumerator.b("വᠷ椹䠻䰽⤿ⱁ⍃晅㭇㹉ⵋ㱍\u244f㝑こ", num), null);
					num2 = 7;
					continue;
				case 17:
					if (this.ᜁ == c)
					{
						num2 = 4;
						continue;
					}
					goto IL_0080;
				}
				break;
				IL_0080:
				this.ᜉ.Append(this.ᜁ);
				this.ᜊ();
				num2 = 11;
				continue;
				IL_00D8:
				if (A_0)
				{
					num2 = 0;
					continue;
				}
				goto IL_0080;
				IL_013F:
				num2 = 14;
			}
		}
		IL_019C:;
	}

	// Token: 0x06004161 RID: 16737 RVA: 0x0024B43C File Offset: 0x0024A43C
	private bool ᜃ()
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
			if (this.ᜍ == -1)
			{
				return true;
			}
			break;
		}
		return this.ᜃ == this.ᜍ + 1;
	}

	// Token: 0x06004162 RID: 16738 RVA: 0x0024B494 File Offset: 0x0024A494
	private void ᜂ()
	{
		switch (0)
		{
		default:
		{
			ICollection<string> keys = FormulaUtil.ErrorNameToCode.Keys;
			string text = null;
			IEnumerator<string> enumerator = keys.GetEnumerator();
			try
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_00C8;
					case 2:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						string text2 = enumerator.Current;
						int length = text2.Length;
						num = 3;
						continue;
					}
					case 3:
					{
						string text2;
						int length;
						if (string.Compare(text2, 0, this.ᜄ, this.ᜃ - 1, length, StringComparison.CurrentCultureIgnoreCase) == 0)
						{
							num = 6;
							continue;
						}
						break;
					}
					case 4:
						goto IL_00D4;
					case 5:
						goto IL_00C8;
					case 6:
					{
						string text2;
						text = text2;
						num = 5;
						continue;
					}
					}
					IL_009B:
					num = 2;
					continue;
					goto IL_009B;
					IL_00C8:
					num = 4;
				}
				IL_00D4:;
			}
			finally
			{
				int num = 0;
				for (;;)
				{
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
							break;
						}
						break;
					case 1:
						enumerator.Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_012F;
					}
					if (enumerator == null)
					{
						break;
					}
					num = 1;
				}
				IL_012F:;
			}
			if (true)
			{
			}
			this.ᜉ.Length = 0;
			this.ᜉ.Append(text);
			this.ᜃ += text.Length - 1;
			this.ᜆ = FormulaToken.tError;
			this.ᜊ();
			return;
		}
		}
	}

	// Token: 0x06004163 RID: 16739 RVA: 0x0024B628 File Offset: 0x0024A628
	private void ᜁ()
	{
		int num = 1;
		for (;;)
		{
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_011D:
				num2 = 6;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜉ.Length = 0;
				num2 = 2;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 10;
					continue;
				case 1:
					goto IL_012A;
				case 2:
					goto IL_009C;
				case 3:
					goto IL_00F1;
				case 4:
					this.ᜀ(RecordTableEnumerator.b("琶嘸为儼嬾⽀摂ㅄ杆⽈≊⍌⭎煐㙒㭔㍖祘㑚㭜罞`ᅢᝤ٦\u1068", num), null);
					num2 = 3;
					continue;
				case 5:
					if (this.ᜁ == '\u0001')
					{
						num2 = 4;
						continue;
					}
					goto IL_0180;
				case 6:
					this.ᜀ();
					num2 = 9;
					continue;
				case 7:
					if (this.ᜁ != '}')
					{
						num2 = 0;
						continue;
					}
					goto IL_012A;
				case 8:
					goto IL_009C;
				case 9:
					goto IL_009C;
				case 10:
					if (this.ᜁ == '\u0001')
					{
						num2 = 1;
						continue;
					}
					this.ᜉ.Append(this.ᜁ);
					num2 = 11;
					continue;
				case 11:
					if (this.ᜁ == '"')
					{
						goto IL_011D;
					}
					this.ᜊ();
					num2 = 8;
					continue;
				}
				break;
				IL_009C:
				num2 = 7;
				continue;
				IL_012A:
				this.ᜉ.Append(this.ᜁ);
				num2 = 5;
			}
		}
		IL_00F1:
		IL_0180:
		this.ᜊ();
	}

	// Token: 0x06004164 RID: 16740 RVA: 0x0024B7BC File Offset: 0x0024A7BC
	private void ᜀ()
	{
		int num = 0;
		for (;;)
		{
			IL_0041:
			char c;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_011C:
				if (this.ᜁ != c)
				{
					goto IL_0095;
				}
				num2 = 5;
				break;
			default:
				if (false)
				{
				}
				c = this.ᜁ;
				this.ᜊ();
				num2 = 10;
				break;
			}
			for (;;)
			{
				IL_000B:
				switch (num2)
				{
				case 0:
					if (this.ᜁ == '\u0001')
					{
						num2 = 6;
						continue;
					}
					return;
				case 1:
					goto IL_0179;
				case 2:
					if (this.ᜁ == '\u0001')
					{
						num2 = 11;
						continue;
					}
					this.ᜉ.Append(this.ᜁ);
					num2 = 3;
					continue;
				case 3:
					goto IL_011C;
				case 4:
					goto IL_0074;
				case 5:
					this.ᜊ();
					num2 = 8;
					continue;
				case 6:
					this.ᜀ(RecordTableEnumerator.b("电夷吹\u1b3b䨽怿⑁ⵃ⡅ⱇ橉⥋⁍㑏牑㭓さ硗⹙㑛㭝䁟ᅡ\u1063ᑥŧѩ୫", num), null);
					num2 = 7;
					continue;
				case 7:
					goto IL_00F2;
				case 8:
					if (this.ᜁ == c)
					{
						num2 = 9;
						continue;
					}
					goto IL_0138;
				case 9:
					this.ᜉ.Append(this.ᜁ);
					num2 = 1;
					continue;
				case 10:
					goto IL_0074;
				case 11:
					goto IL_0138;
				}
				goto IL_0041;
				IL_0074:
				num2 = 2;
				continue;
				IL_0138:
				num2 = 0;
			}
			IL_0179:
			IL_0095:
			this.ᜊ();
			num2 = 4;
			goto IL_000B;
		}
		IL_00F2:
		if (true)
		{
		}
	}

	// Token: 0x06004165 RID: 16741 RVA: 0x0024B954 File Offset: 0x0024A954
	public void ᜀ(string A_0, Exception A_1)
	{
		int num = 3;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0103;
			case 1:
				if (true)
				{
				}
				A_0 = A_0 + RecordTableEnumerator.b("\u1738\u1b3a", num) + A_1.Message;
				num2 = 0;
				continue;
			case 2:
				goto IL_0074;
			case 4:
				if (A_1 == null)
				{
					goto IL_0105;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009A;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 5:
				A_0 = A_0 + RecordTableEnumerator.b("\u1738\u1b3a", num) + A_1.Message;
				num2 = 2;
				continue;
			}
			if (A_1 is spr\u2313)
			{
				num2 = 1;
				continue;
			}
			A_0 = A_0 + RecordTableEnumerator.b("\u1938\u1b3a尼䬾慀㍂⩄㑆⁈㽊\u244c⁎㽐獒", num) + this.ᜅ;
			IL_009A:
			num2 = 4;
		}
		IL_0074:
		IL_0103:
		IL_0105:
		throw new spr\u2313(A_0, this.ᜄ, this.ᜃ, A_1);
	}

	// Token: 0x06004166 RID: 16742 RVA: 0x0024BA7C File Offset: 0x0024AA7C
	public void ᜀ(string A_0)
	{
		int num = 8;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_0042;
			case 2:
				if (A_0.Length == 0)
				{
					num2 = 1;
					continue;
				}
				goto IL_0093;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0038;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 4:
				goto IL_005B;
			}
			goto IL_0035;
			IL_0038:
			num2 = 3;
			continue;
			IL_0035:
			if (A_0 != null)
			{
				goto IL_0038;
			}
			IL_0042:
			A_0 = string.Empty;
			num2 = 4;
		}
		IL_005B:
		IL_0093:
		string text = string.Format(RecordTableEnumerator.b("䔽瀿㽁ᅃ⡅ⵇ㉉㱋⭍㍏♑ㅓ㉕硗⹙㍛㕝՟ౡ䑣ብᅧ\u1a69५呭偯ॱ䕳୵呷婹\u0f7b\u0a7d\uf27f\ueb81\uea83\ue185ꢇﲉ\ued8b\ue28d\ue58f\uf791꺓뚕\ue397ꢙ\ue19b", num), A_0, this.ᜆ, this.ᜉ);
		this.ᜀ(text, null);
	}

	// Token: 0x06004167 RID: 16743 RVA: 0x0024BB4C File Offset: 0x0024AB4C
	public string ᜎ()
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
		return this.ᜉ.ToString();
	}

	// Token: 0x06004168 RID: 16744 RVA: 0x0024BB94 File Offset: 0x0024AB94
	public char ᜏ()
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
		return this.ᜋ;
	}

	// Token: 0x06004169 RID: 16745 RVA: 0x0024BBD8 File Offset: 0x0024ABD8
	public void ᜁ(char A_0)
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
		this.ᜋ = A_0;
	}

	// Token: 0x0600416A RID: 16746 RVA: 0x0024BC1C File Offset: 0x0024AC1C
	public NumberFormatInfo ᜍ()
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
		return this.ᜌ;
	}

	// Token: 0x0600416B RID: 16747 RVA: 0x0024BC60 File Offset: 0x0024AC60
	public void ᜀ(NumberFormatInfo A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x04001D0B RID: 7435
	private const char ᜀ = '\u0001';

	// Token: 0x04001D0C RID: 7436
	private char ᜁ;

	// Token: 0x04001D0D RID: 7437
	private int ᜂ;

	// Token: 0x04001D0E RID: 7438
	private int ᜃ;

	// Token: 0x04001D0F RID: 7439
	private string ᜄ;

	// Token: 0x04001D10 RID: 7440
	private int ᜅ;

	// Token: 0x04001D11 RID: 7441
	public FormulaToken ᜆ;

	// Token: 0x04001D12 RID: 7442
	public FormulaToken ᜇ;

	// Token: 0x04001D13 RID: 7443
	private int ᜈ;

	// Token: 0x04001D14 RID: 7444
	private StringBuilder ᜉ;

	// Token: 0x04001D15 RID: 7445
	private XlsWorkbook ᜊ;

	// Token: 0x04001D16 RID: 7446
	private char ᜋ;

	// Token: 0x04001D17 RID: 7447
	private NumberFormatInfo ᜌ;

	// Token: 0x04001D18 RID: 7448
	private int ᜍ;
}
