using System;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x02000594 RID: 1428
internal class spr\u1D58
{
	// Token: 0x060028DD RID: 10461 RVA: 0x001F93E8 File Offset: 0x001F83E8
	public spr\u1D58(string A_0)
	{
		int num = 0;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\u0a7d\ue57f嬨\uf083", num));
		}
		this.ᜆ = A_0;
	}

	// Token: 0x060028DE RID: 10462 RVA: 0x001F9424 File Offset: 0x001F8424
	public bool ᜃ()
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
		return this.ᜇ == this.ᜆ.Length;
	}

	// Token: 0x060028DF RID: 10463 RVA: 0x001F9474 File Offset: 0x001F8474
	public int ᜆ()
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
		return this.ᜆ.Length;
	}

	// Token: 0x060028E0 RID: 10464 RVA: 0x001F94BC File Offset: 0x001F84BC
	public int ᜅ()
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
		return this.ᜇ;
	}

	// Token: 0x060028E1 RID: 10465 RVA: 0x001F9500 File Offset: 0x001F8500
	public void ᜁ(int A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x060028E2 RID: 10466 RVA: 0x001F9544 File Offset: 0x001F8544
	public static int ᜀ(string A_0, char A_1)
	{
		int num = 18;
		int num2 = 0;
		for (;;)
		{
			int num3;
			int num4;
			switch (num2)
			{
			case 1:
				if (num3 != -1)
				{
					num2 = 4;
					continue;
				}
				return num4;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004C;
				default:
					goto IL_008F;
				}
				break;
			case 3:
				if (num3 == A_0.Length)
				{
					num2 = 6;
					continue;
				}
				goto IL_004C;
			case 4:
				num4++;
				num3++;
				num2 = 3;
				continue;
			case 5:
				goto IL_004C;
			case 6:
				return num4;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num4 = 0;
			num3 = 0;
			num2 = 5;
			continue;
			IL_004C:
			num3 = A_0.IndexOf(A_1, num3);
			num2 = 1;
		}
		IL_008F:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue78f晴ﮓ歹ﶗ캙鍊\ue69d풟", num));
	}

	// Token: 0x060028E3 RID: 10467 RVA: 0x001F9630 File Offset: 0x001F8630
	public static int ᜀ(string A_0, char[] A_1)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						goto IL_0077;
					}
					break;
				case 1:
					goto IL_00EE;
				case 2:
				{
					char c;
					if (spr\u1D58.ᜀ(A_1, c))
					{
						num2 = 3;
						continue;
					}
					goto IL_0120;
				}
				case 3:
				{
					if (true)
					{
					}
					int num3;
					num3++;
					goto IL_008E;
				}
				case 4:
				{
					int num3;
					return num3;
				}
				case 5:
					goto IL_0120;
				case 6:
					goto IL_00EE;
				case 7:
					goto IL_00EC;
				case 8:
				{
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					int num3 = 0;
					num4 = 0;
					int length = A_0.Length;
					num2 = 1;
					continue;
				}
				case 10:
				{
					int length;
					if (num4 >= length)
					{
						num2 = 4;
						continue;
					}
					char c = A_0[num4];
					num2 = 2;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 8;
				continue;
				IL_008E:
				num2 = 5;
				continue;
				IL_00EE:
				num2 = 10;
				continue;
				IL_0120:
				num4++;
				num2 = 6;
			}
			IL_0077:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf681\ue183ﺅﲇ", num));
			IL_00EC:
			throw new ArgumentNullException(PdfNamedAction.b("\uf181ﶃ\ueb85\uea87\ue589\ue08bﶍ", num));
		}
		}
	}

	// Token: 0x060028E4 RID: 10468 RVA: 0x001F97A0 File Offset: 0x001F87A0
	public string ᜇ()
	{
		int num;
		string text;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					num = this.ᜇ;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0132;
						case 1:
							if (this.ᜆ[this.ᜇ] != '\n')
							{
								return text;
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
								num2 = 6;
								continue;
							}
							break;
						case 2:
							goto IL_00FA;
						case 3:
						{
							if (num >= this.ᜆ())
							{
								num2 = 14;
								continue;
							}
							char c = this.ᜆ[num];
							char c2 = c;
							num2 = 4;
							continue;
						}
						case 4:
						{
							char c2;
							if (c2 != '\n')
							{
								num2 = 15;
								continue;
							}
							goto IL_01CC;
						}
						case 5:
							if (num > this.ᜇ)
							{
								num2 = 2;
								continue;
							}
							goto IL_023B;
						case 6:
							this.ᜇ++;
							num2 = 12;
							continue;
						case 7:
						{
							char c;
							if (c == '\r')
							{
								num2 = 9;
								continue;
							}
							return text;
						}
						case 8:
						{
							if (true)
							{
							}
							char c2;
							if (c2 == '\r')
							{
								num2 = 11;
								continue;
							}
							num++;
							num2 = 10;
							continue;
						}
						case 9:
							num2 = 16;
							continue;
						case 10:
							goto IL_0132;
						case 11:
							goto IL_01CC;
						case 12:
							goto IL_009C;
						case 13:
							num2 = 1;
							continue;
						case 14:
							num2 = 5;
							continue;
						case 15:
							num2 = 8;
							continue;
						case 16:
							if (this.ᜇ < this.ᜆ())
							{
								num2 = 13;
								continue;
							}
							return text;
						}
						break;
						IL_0132:
						num2 = 3;
						continue;
						IL_01CC:
						text = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
						this.ᜇ = num + 1;
						num2 = 7;
					}
				}
				break;
			}
		}
		IL_009C:
		return text;
		IL_00FA:
		string text2 = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
		this.ᜇ = num;
		return text2;
		IL_023B:
		return null;
	}

	// Token: 0x060028E5 RID: 10469 RVA: 0x001F99EC File Offset: 0x001F89EC
	public string ᜁ()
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
		int num = this.ᜇ;
		string text = this.ᜇ();
		this.ᜇ = num;
		return text;
	}

	// Token: 0x060028E6 RID: 10470 RVA: 0x001F9A40 File Offset: 0x001F8A40
	public string ᜊ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = this.ᜇ;
				bool flag = false;
				int num2 = 15;
				for (;;)
				{
					char c3;
					int num3;
					Separator separator;
					Separator separator2;
					switch (num2)
					{
					case 0:
						goto IL_026E;
					case 1:
					{
						if (this.ᜆ[this.ᜇ] == '\n')
						{
							num2 = 22;
							continue;
						}
						string text;
						return text;
					}
					case 2:
						num2 = 39;
						continue;
					case 3:
					{
						char c;
						if (spr\u1D58.ᜂ(c) == Separator.Separator)
						{
							num2 = 13;
							continue;
						}
						goto IL_040A;
					}
					case 4:
						goto IL_0150;
					case 5:
						num2 = 1;
						continue;
					case 6:
						num2 = 30;
						continue;
					case 7:
						num2 = 14;
						continue;
					case 8:
						goto IL_03C8;
					case 9:
					{
						string text;
						return text;
					}
					case 10:
						num2 = 35;
						continue;
					case 11:
					{
						char c2;
						switch (c2)
						{
						case '\t':
							goto IL_0492;
						case '\n':
						case '\r':
						{
							string text = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
							this.ᜇ = num + 1;
							num2 = 34;
							continue;
						}
						case '\v':
						case '\f':
							goto IL_03C8;
						default:
							num2 = 26;
							continue;
						}
						break;
					}
					case 12:
						if (num > this.ᜇ)
						{
							num2 = 10;
							continue;
						}
						goto IL_023D;
					case 13:
						num++;
						num2 = 19;
						continue;
					case 14:
					{
						if (this.ᜇ < this.ᜆ())
						{
							num2 = 5;
							continue;
						}
						string text;
						return text;
					}
					case 15:
						goto IL_01EE;
					case 16:
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_023D;
						}
						if (false)
						{
						}
						if (num >= this.ᜆ())
						{
							num2 = 2;
							continue;
						}
						c3 = this.ᜆ[num];
						char c2 = c3;
						num2 = 11;
						continue;
					}
					case 17:
						goto IL_057E;
					case 18:
						goto IL_00F3;
					case 19:
						goto IL_0558;
					case 20:
						if (num3 < this.ᜆ())
						{
							num2 = 38;
							continue;
						}
						goto IL_040A;
					case 21:
						goto IL_01EE;
					case 22:
						this.ᜇ++;
						num2 = 9;
						continue;
					case 23:
						switch (separator)
						{
						case Separator.Separator:
							goto IL_0469;
						case Separator.LineBreakSeparator:
							goto IL_0150;
						case Separator.InitialQuotePunctuation:
							num2 = 28;
							continue;
						case Separator.G7FFLetter:
							num2 = 12;
							continue;
						default:
							num2 = 27;
							continue;
						}
						break;
					case 24:
						flag = false;
						num2 = 0;
						continue;
					case 25:
						if (separator2 != Separator.InitialQuotePunctuation)
						{
							num2 = 24;
							continue;
						}
						goto IL_026E;
					case 26:
						num2 = 33;
						continue;
					case 27:
						num2 = 31;
						continue;
					case 28:
						if (true)
						{
						}
						if (num > this.ᜇ)
						{
							num2 = 6;
							continue;
						}
						flag = true;
						num2 = 4;
						continue;
					case 29:
						if (num == this.ᜇ)
						{
							num2 = 37;
							continue;
						}
						goto IL_0433;
					case 30:
						if (!flag)
						{
							num2 = 18;
							continue;
						}
						goto IL_0150;
					case 31:
						goto IL_0150;
					case 32:
						num2 = 8;
						continue;
					case 33:
					{
						char c2;
						if (c2 != ' ')
						{
							num2 = 32;
							continue;
						}
						goto IL_0492;
					}
					case 34:
					{
						if (c3 == '\r')
						{
							num2 = 7;
							continue;
						}
						string text;
						return text;
					}
					case 35:
						if (!flag)
						{
							num2 = 36;
							continue;
						}
						goto IL_023D;
					case 36:
						goto IL_04D6;
					case 37:
						num++;
						num2 = 40;
						continue;
					case 38:
					{
						char c = this.ᜆ[num3];
						num2 = 3;
						continue;
					}
					case 39:
						if (num > this.ᜇ)
						{
							num2 = 17;
							continue;
						}
						goto IL_0583;
					case 40:
						goto IL_0374;
					}
					break;
					IL_0150:
					num2 = 25;
					continue;
					IL_01EE:
					num2 = 16;
					continue;
					IL_023D:
					num3 = num + 1;
					num2 = 20;
					continue;
					IL_026E:
					num++;
					num2 = 21;
					continue;
					IL_03C8:
					separator2 = spr\u1D58.ᜂ(c3);
					separator = separator2;
					num2 = 23;
					continue;
					IL_0492:
					num2 = 29;
				}
			}
			IL_00F3:
			string text2 = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
			this.ᜇ = num;
			return text2;
			IL_0374:
			goto IL_0433;
			IL_040A:
			num++;
			string text3 = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
			this.ᜇ = num;
			return text3;
			IL_0433:
			string text4 = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
			this.ᜇ = num;
			return text4;
			IL_0469:
			num++;
			string text5 = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
			this.ᜇ = num;
			return text5;
			IL_04D6:
			string text6 = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
			this.ᜇ = num;
			return text6;
			IL_0558:
			goto IL_040A;
			IL_057E:
			string text7 = this.ᜆ.Substring(this.ᜇ, num - this.ᜇ);
			this.ᜇ = num;
			return text7;
			IL_0583:
			return null;
		}
		}
	}

	// Token: 0x060028E7 RID: 10471 RVA: 0x001F9FD4 File Offset: 0x001F8FD4
	public string ᜄ()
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
		int num = this.ᜇ;
		string text = this.ᜊ();
		this.ᜇ = num;
		return text;
	}

	// Token: 0x060028E8 RID: 10472 RVA: 0x001FA028 File Offset: 0x001F9028
	public char ᜂ()
	{
		char c;
		for (;;)
		{
			c = '\0';
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					c = this.ᜆ[this.ᜇ];
					this.ᜇ++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					return c;
				case 2:
					if (!this.ᜃ())
					{
						num = 0;
						continue;
					}
					return c;
				}
				break;
			}
		}
		return c;
	}

	// Token: 0x060028E9 RID: 10473 RVA: 0x001FA0C4 File Offset: 0x001F90C4
	public string ᜀ(int A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			IL_0020:
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005E:
				goto IL_0076;
			default:
				if (false)
				{
				}
				num = 0;
				stringBuilder = new StringBuilder();
				if (true)
				{
				}
				num2 = 4;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
				{
					if (num >= A_0)
					{
						num2 = 3;
						continue;
					}
					char c = this.ᜂ();
					stringBuilder.Append(c);
					num++;
					num2 = 5;
					continue;
				}
				case 2:
					if (!this.ᜃ())
					{
						num2 = 0;
						continue;
					}
					goto IL_00B3;
				case 3:
					goto IL_0074;
				case 4:
					goto IL_005E;
				case 5:
					goto IL_00B1;
				}
				goto IL_0020;
			}
			IL_00B1:
			IL_0076:
			num2 = 2;
			goto IL_0002;
		}
		IL_0074:
		IL_00B3:
		return stringBuilder.ToString();
	}

	// Token: 0x060028EA RID: 10474 RVA: 0x001FA18C File Offset: 0x001F918C
	public string ᜀ(char A_0, bool A_1)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			IL_002C:
			stringBuilder = new StringBuilder();
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00E2:
				num = 8;
				break;
			default:
				if (false)
				{
				}
				num = 3;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00C2;
				case 1:
					goto IL_00C0;
				case 2:
				{
					if (this.ᜃ())
					{
						num = 5;
						continue;
					}
					char c = this.ᜉ();
					num = 7;
					continue;
				}
				case 3:
					if (true)
					{
					}
					goto IL_00C2;
				case 4:
					goto IL_009D;
				case 5:
					goto IL_00E0;
				case 6:
				{
					this.ᜂ();
					char c;
					stringBuilder.Append(c);
					num = 4;
					continue;
				}
				case 7:
				{
					char c;
					if (c == A_0)
					{
						num = 1;
						continue;
					}
					stringBuilder.Append(c);
					this.ᜂ();
					num = 0;
					continue;
				}
				case 8:
					if (A_1)
					{
						num = 6;
						continue;
					}
					goto IL_00FD;
				}
				goto IL_002C;
				IL_00C2:
				num = 2;
			}
			IL_00C0:
			goto IL_00E2;
		}
		IL_009D:
		IL_00E0:
		IL_00FD:
		return stringBuilder.ToString();
	}

	// Token: 0x060028EB RID: 10475 RVA: 0x001FA2A0 File Offset: 0x001F92A0
	public char ᜉ()
	{
		char c;
		for (;;)
		{
			c = '\0';
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					c = this.ᜆ[this.ᜇ];
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 1:
					return c;
				case 2:
					if (!this.ᜃ())
					{
						num = 0;
						continue;
					}
					return c;
				}
				break;
			}
		}
		return c;
	}

	// Token: 0x060028EC RID: 10476 RVA: 0x001FA328 File Offset: 0x001F9328
	public void ᜀ()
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
		this.ᜆ = null;
	}

	// Token: 0x060028ED RID: 10477 RVA: 0x001FA36C File Offset: 0x001F936C
	public string ᜈ()
	{
		int num = 2;
		string text;
		for (;;)
		{
			switch (num)
			{
			case 0:
				text = this.ᜆ;
				goto IL_0090;
			case 1:
				goto IL_0098;
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0090;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0087;
			}
			if (this.ᜇ == 0)
			{
				num = 0;
				continue;
			}
			text = this.ᜆ.Substring(this.ᜇ, this.ᜆ() - this.ᜇ);
			num = 3;
			continue;
			IL_0090:
			num = 1;
		}
		IL_0087:
		IL_0098:
		this.ᜇ = this.ᜆ();
		return text;
	}

	// Token: 0x060028EE RID: 10478 RVA: 0x001FA420 File Offset: 0x001F9420
	internal static Separator ᜂ(char A_0)
	{
		int num = 5;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0 < 'ࠀ')
				{
					num = 4;
					continue;
				}
				return Separator.G7FFLetter;
			case 1:
				num = 7;
				continue;
			case 2:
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
				break;
			case 3:
				goto IL_007D;
			case 4:
				return Separator.None;
			case 6:
			{
				UnicodeCategory unicodeCategory;
				if (unicodeCategory != UnicodeCategory.InitialQuotePunctuation)
				{
					num = 1;
					continue;
				}
				return Separator.InitialQuotePunctuation;
			}
			case 7:
			{
				UnicodeCategory unicodeCategory;
				if (unicodeCategory == UnicodeCategory.OpenPunctuation)
				{
					num = 3;
					continue;
				}
				return Separator.Separator;
			}
			}
			if (char.IsLetterOrDigit(A_0))
			{
				num = 2;
			}
			else
			{
				UnicodeCategory unicodeCategory = char.GetUnicodeCategory(A_0);
				if (true)
				{
				}
				num = 6;
			}
		}
		IL_007D:
		return Separator.InitialQuotePunctuation;
	}

	// Token: 0x060028EF RID: 10479 RVA: 0x001FA4FC File Offset: 0x001F94FC
	internal static bool ᜀ(string A_0)
	{
		for (;;)
		{
			if (A_0 != null)
			{
				try
				{
					return spr\u1D58.ᜅ.Match(A_0).Success;
				}
				catch
				{
					return false;
				}
			}
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_003D;
			}
		}
		IL_003D:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x060028F0 RID: 10480 RVA: 0x001FA56C File Offset: 0x001F956C
	internal static bool ᜁ(char A_0)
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
		return A_0 == ' ';
	}

	// Token: 0x060028F1 RID: 10481 RVA: 0x001FA5B0 File Offset: 0x001F95B0
	internal static bool ᜀ(char A_0)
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
		return A_0 == '\t';
	}

	// Token: 0x060028F2 RID: 10482 RVA: 0x001FA5F4 File Offset: 0x001F95F4
	internal static int ᜀ(string A_0, bool A_1)
	{
		int num = 7;
		int num2 = 8;
		for (;;)
		{
			int num3;
			int num5;
			int num4;
			int num6;
			switch (num2)
			{
			case 0:
				goto IL_019C;
			case 1:
				num2 = 11;
				continue;
			case 2:
				if (true)
				{
				}
				if (!A_1)
				{
					num2 = 1;
					continue;
				}
				num2 = 18;
				continue;
			case 3:
				if (A_0.Length > 0)
				{
					num2 = 20;
					continue;
				}
				return num3;
			case 4:
				goto IL_019C;
			case 5:
			{
				char c;
				if (!spr\u1D58.ᜁ(c))
				{
					num2 = 13;
					continue;
				}
				goto IL_01B8;
			}
			case 6:
				num2 = 15;
				continue;
			case 7:
				goto IL_0098;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A7;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 9:
				num2 = 16;
				continue;
			case 10:
				if (!A_1)
				{
					num2 = 9;
					continue;
				}
				num2 = 17;
				continue;
			case 11:
				num4 = num5 - 1;
				goto IL_00F1;
			case 12:
				goto IL_01B8;
			case 13:
				num2 = 14;
				continue;
			case 14:
			{
				char c;
				if (spr\u1D58.ᜀ(c))
				{
					num2 = 12;
					continue;
				}
				return num3;
			}
			case 15:
			{
				if (num5 >= A_0.Length)
				{
					num2 = 19;
					continue;
				}
				char c = A_0[num5];
				num2 = 5;
				continue;
			}
			case 16:
				num6 = A_0.Length - 1;
				goto IL_0211;
			case 17:
				num6 = 0;
				goto IL_0211;
			case 18:
				num4 = num5 + 1;
				goto IL_00F1;
			case 19:
				return num3;
			case 20:
				num2 = 10;
				continue;
			case 21:
				goto IL_01A7;
			}
			if (A_0 == null)
			{
				num2 = 7;
				continue;
			}
			num3 = 0;
			num2 = 3;
			continue;
			IL_00F1:
			num5 = num4;
			num2 = 4;
			continue;
			IL_019C:
			num2 = 21;
			continue;
			IL_01A7:
			if (num5 >= 0)
			{
				num2 = 6;
				continue;
			}
			return num3;
			IL_01B8:
			num3++;
			num2 = 2;
			continue;
			IL_0211:
			num5 = num6;
			num2 = 0;
		}
		IL_0098:
		throw new ArgumentNullException(PdfNamedAction.b("\ue984\uee86\ue788\uee8a", num));
	}

	// Token: 0x060028F3 RID: 10483 RVA: 0x001FA824 File Offset: 0x001F9824
	private static bool ᜀ(char[] A_0, char A_1)
	{
		int num = 1;
		int num2 = 4;
		for (;;)
		{
			int num3;
			bool flag;
			switch (num2)
			{
			case 0:
				if (num3 < A_0.Length)
				{
					num2 = 7;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006B;
				default:
					if (false)
					{
					}
					num2 = 6;
					continue;
				}
				break;
			case 1:
				goto IL_008F;
			case 2:
				goto IL_0053;
			case 3:
				goto IL_008F;
			case 4:
				if (true)
				{
				}
				break;
			case 5:
				return flag;
			case 6:
				return flag;
			case 7:
				goto IL_006B;
			case 8:
				flag = true;
				num2 = 5;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			flag = false;
			num3 = 0;
			num2 = 3;
			continue;
			IL_006B:
			if (A_0[num3] == A_1)
			{
				num2 = 8;
				continue;
			}
			num3++;
			num2 = 1;
			continue;
			IL_008F:
			num2 = 0;
		}
		IL_0053:
		throw new ArgumentNullException(PdfNamedAction.b("Ṿ\uf380\uf182\ue484ﺆ", num));
	}

	// Token: 0x060028F4 RID: 10484 RVA: 0x001FA928 File Offset: 0x001F9928
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1D58()
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		spr\u1D58.ᜄ = new char[] { ' ', '\t' };
		spr\u1D58.ᜅ = new Regex(PdfNamedAction.b("횇톉겋튍\ue48f쾑뾓늕", num), RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}

	// Token: 0x04002065 RID: 8293
	public const char ᜀ = ' ';

	// Token: 0x04002066 RID: 8294
	public const char ᜁ = '\t';

	// Token: 0x04002067 RID: 8295
	private const RegexOptions ᜂ = RegexOptions.IgnoreCase | RegexOptions.Compiled;

	// Token: 0x04002068 RID: 8296
	private const string ᜃ = "^[ \\t]+$";

	// Token: 0x04002069 RID: 8297
	public static readonly char[] ᜄ;

	// Token: 0x0400206A RID: 8298
	private static Regex ᜅ;

	// Token: 0x0400206B RID: 8299
	private string ᜆ;

	// Token: 0x0400206C RID: 8300
	private int ᜇ;
}
