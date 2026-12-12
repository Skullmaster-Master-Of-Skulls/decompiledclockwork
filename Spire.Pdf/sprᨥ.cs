using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.IO;

// Token: 0x020007B1 RID: 1969
internal class sprᨥ
{
	// Token: 0x06003C1E RID: 15390 RVA: 0x0030FA68 File Offset: 0x0030EA68
	public sprᨥ(spr\u25FF A_0, spr\u239C A_1, spr\u202B A_2)
	{
		int num = 1;
		this.ᜄ = new Queue<int>();
		base..ctor();
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ൾ\ue480\ue282\ue184\ue286ﮈ", num));
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("᱾햀\ue282\ue784\ueb86\uec88", num));
		}
		if (A_2 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("᱾\uf380\uec82\uf684\uf486\udd88\uea8a\uef8c\ue38e\uf490", num));
		}
		this.ᜁ = A_1;
		this.ᜀ = A_0;
		this.ᜅ = A_2;
		this.ᜂ = new spr\u1C29(A_1);
	}

	// Token: 0x06003C1F RID: 15391 RVA: 0x0030FAFC File Offset: 0x0030EAFC
	internal bool ᜑ()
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
		return this.ᜆ;
	}

	// Token: 0x06003C20 RID: 15392 RVA: 0x0030FB40 File Offset: 0x0030EB40
	internal void ᜀ(bool A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06003C21 RID: 15393 RVA: 0x0030FB84 File Offset: 0x0030EB84
	public spr\u23E2 ᜁ(long A_0)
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
		this.ᜀ(A_0);
		this.ᜋ();
		return this.ᜏ();
	}

	// Token: 0x06003C22 RID: 15394 RVA: 0x0030FBD4 File Offset: 0x0030EBD4
	public spr\u23E2 ᜏ()
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			this.ᜀ(this.ᜃ, TokenType.Number);
			this.ᜐ();
			this.ᜐ();
			this.ᜀ(this.ᜃ, TokenType.ObjectStart);
			this.ᜋ();
			spr_u23E = this.ᜐ();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜃ == TokenType.ObjectEnd)
					{
						goto IL_00B3;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00EE;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 1:
					return spr_u23E;
				case 2:
					if (true)
					{
					}
					goto IL_00B3;
				case 3:
					if (!this.ᜂ.ᜏ())
					{
						num = 4;
						continue;
					}
					this.ᜂ.ᜀ(false);
					num = 1;
					continue;
				case 4:
					this.ᜋ();
					num = 5;
					continue;
				case 5:
					return spr_u23E;
				case 6:
					this.ᜃ = TokenType.ObjectEnd;
					goto IL_00EE;
				}
				break;
				IL_00B3:
				this.ᜀ(this.ᜃ, TokenType.ObjectEnd);
				num = 3;
				continue;
				IL_00EE:
				num = 2;
			}
		}
		return spr_u23E;
	}

	// Token: 0x06003C23 RID: 15395 RVA: 0x0030FD00 File Offset: 0x0030ED00
	public spr\u23E2 ᜂ(long A_0)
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
		this.ᜀ(A_0);
		return this.ᜍ();
	}

	// Token: 0x06003C24 RID: 15396 RVA: 0x0030FD48 File Offset: 0x0030ED48
	public spr\u23E2 ᜍ()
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
		this.ᜀ(this.ᜃ, TokenType.Trailer);
		this.ᜋ();
		return this.ᜁ();
	}

	// Token: 0x06003C25 RID: 15397 RVA: 0x0030FDA0 File Offset: 0x0030EDA0
	public long \u1712()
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
		this.ᜋ();
		this.ᜀ(this.ᜃ, TokenType.StartXRef);
		this.ᜋ();
		spr\u22BC spr_u22BC = this.ᜅ() as spr\u22BC;
		return (long)spr_u22BC.ᜀ();
	}

	// Token: 0x06003C26 RID: 15398 RVA: 0x0030FE08 File Offset: 0x0030EE08
	public void ᜀ(long A_0)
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
		this.ᜁ.ᜀ(A_0);
		this.ᜂ.ᜉ();
	}

	// Token: 0x06003C27 RID: 15399 RVA: 0x0030FE5C File Offset: 0x0030EE5C
	public spr\u23E2 ᜀ(Dictionary<long, spr\u25FF.ᜃ> A_0, spr\u25FF A_1)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			spr\u23E2 spr_u23E;
			for (;;)
			{
				spr_u23E = null;
				this.ᜋ();
				int num2 = 10;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					spr\u1C3E spr_u1C3E;
					switch (num2)
					{
					case 0:
						if (num3 < num4 + num5)
						{
							num2 = 8;
							continue;
						}
						return spr_u23E;
					case 1:
					{
						int num6 = num4 + num5 - num3;
						Dictionary<long, spr\u25FF.ᜃ> dictionary = new Dictionary<long, spr\u25FF.ᜃ>();
						Dictionary<long, spr\u25FF.ᜃ>.Enumerator enumerator = A_0.GetEnumerator();
						num2 = 7;
						continue;
					}
					case 2:
						return spr_u23E;
					case 3:
						return spr_u23E;
					case 4:
						this.ᜀ(A_1, A_0);
						spr_u23E = this.ᜍ();
						spr_u1C3E = spr_u23E as spr\u1C3E;
						num2 = 5;
						continue;
					case 5:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("\uda88\ue28a\uf78c\uea8e", num)))
						{
							num2 = 9;
							continue;
						}
						return spr_u23E;
					case 6:
						if (num4 > 0)
						{
							num2 = 1;
							continue;
						}
						return spr_u23E;
					case 7:
					{
						goto IL_0082;
						Dictionary<long, spr\u25FF.ᜃ> dictionary;
						try
						{
							for (;;)
							{
								IL_0082:
								num2 = 0;
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0082;
									default:
										if (false)
										{
										}
										switch (num2)
										{
										case 2:
											num2 = 3;
											continue;
										case 3:
											goto IL_0127;
										case 4:
										{
											Dictionary<long, spr\u25FF.ᜃ>.Enumerator enumerator;
											if (!enumerator.MoveNext())
											{
												if (true)
												{
												}
												num2 = 2;
												continue;
											}
											KeyValuePair<long, spr\u25FF.ᜃ> keyValuePair = enumerator.Current;
											int num6;
											dictionary.Add(keyValuePair.Key - (long)num6, keyValuePair.Value);
											num2 = 1;
											continue;
										}
										}
										IL_00F3:
										num2 = 4;
										break;
										goto IL_00F3;
									}
								}
							}
							IL_0127:
							goto IL_0202;
						}
						finally
						{
							Dictionary<long, spr\u25FF.ᜃ>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_013A;
						IL_0202:
						A_0 = dictionary;
						A_1.ᜃ = dictionary;
						num2 = 3;
						continue;
					}
					case 8:
						num2 = 6;
						continue;
					case 9:
						goto IL_013A;
					case 10:
						if (this.ᜃ == TokenType.XRef)
						{
							num2 = 4;
							continue;
						}
						spr_u23E = this.ᜏ();
						A_1.ᜀ(spr_u23E as sprᩏ, A_0);
						num2 = 2;
						continue;
					}
					break;
					IL_013A:
					num3 = (spr_u1C3E.ᜈ(PdfNamedAction.b("\uda88\ue28a\uf78c\uea8e", num)) as spr\u22BC).ᜀ();
					num4 = (int)A_1.ᜋ;
					num5 = (int)A_1.ᜌ;
					num2 = 0;
				}
			}
			return spr_u23E;
		}
		}
	}

	// Token: 0x06003C28 RID: 15400 RVA: 0x003100DC File Offset: 0x0030F0DC
	internal spr\u23E2 ᜐ()
	{
		int num = 1;
		spr\u23E2 spr_u23E;
		for (;;)
		{
			TokenType tokenType;
			switch (num)
			{
			case 0:
				return spr_u23E;
			case 2:
				spr_u23E = this.ᜅ();
				num = 14;
				continue;
			case 3:
				return spr_u23E;
			case 4:
				goto IL_018A;
			case 5:
				return spr_u23E;
			case 6:
				return spr_u23E;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009F;
				default:
					if (false)
					{
					}
					if (tokenType != TokenType.Null)
					{
						num = 18;
						continue;
					}
					spr_u23E = new spr\u23C6();
					this.ᜋ();
					num = 9;
					continue;
				}
				break;
			case 8:
				return spr_u23E;
			case 9:
				return spr_u23E;
			case 10:
				num = 7;
				continue;
			case 11:
				return spr_u23E;
			case 12:
				return spr_u23E;
			case 13:
				return spr_u23E;
			case 14:
				return spr_u23E;
			case 15:
				switch (tokenType)
				{
				case TokenType.DictionaryStart:
					spr_u23E = this.ᜁ();
					num = 3;
					continue;
				case TokenType.DictionaryEnd:
				case TokenType.StreamStart:
				case TokenType.StreamEnd:
				case TokenType.HexStringEnd:
				case TokenType.ArrayEnd:
				case TokenType.Reference:
				case TokenType.ObjectStart:
				case TokenType.ObjectEnd:
					goto IL_018A;
				case TokenType.HexStringStart:
					spr_u23E = this.ᜆ();
					num = 17;
					continue;
				case TokenType.String:
					spr_u23E = this.ᜇ();
					num = 16;
					continue;
				case TokenType.UnicodeString:
					spr_u23E = this.ᜈ();
					goto IL_009F;
				case TokenType.Number:
					spr_u23E = this.ᜅ();
					num = 12;
					continue;
				case TokenType.Real:
					spr_u23E = this.ᜃ();
					num = 11;
					continue;
				case TokenType.Name:
					spr_u23E = this.ᜊ();
					num = 6;
					continue;
				case TokenType.ArrayStart:
					spr_u23E = this.ᜂ();
					num = 0;
					continue;
				case TokenType.Boolean:
					spr_u23E = this.ᜉ();
					num = 8;
					continue;
				default:
					num = 10;
					continue;
				}
				break;
			case 16:
				return spr_u23E;
			case 17:
				return spr_u23E;
			case 18:
				num = 4;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜄ.Count != 0)
			{
				num = 2;
				continue;
			}
			tokenType = this.ᜃ;
			num = 15;
			continue;
			IL_009F:
			num = 13;
			continue;
			IL_018A:
			spr_u23E = null;
			num = 5;
		}
		return spr_u23E;
	}

	// Token: 0x06003C29 RID: 15401 RVA: 0x00310334 File Offset: 0x0030F334
	internal char ᜎ()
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
		this.ᜀ(this.ᜃ, TokenType.ObjectType);
		char c = this.ᜂ.ᜈ()[0];
		this.ᜋ();
		return c;
	}

	// Token: 0x06003C2A RID: 15402 RVA: 0x00310398 File Offset: 0x0030F398
	internal void ᜃ(long A_0)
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
		this.ᜀ(A_0);
		this.ᜋ();
	}

	// Token: 0x06003C2B RID: 15403 RVA: 0x003103E0 File Offset: 0x0030F3E0
	private void ᜀ(spr\u25FF A_0, Dictionary<long, spr\u25FF.ᜃ> A_1)
	{
		for (;;)
		{
			for (;;)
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
					this.ᜋ();
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!this.ᜌ())
							{
								num = 1;
								continue;
							}
							A_0.ᜀ(this, A_1);
							num = 2;
							continue;
						case 1:
							return;
						case 2:
							goto IL_0056;
						case 3:
							goto IL_0056;
						}
						break;
						IL_0056:
						num = 0;
					}
					break;
				}
				}
			}
		}
	}

	// Token: 0x06003C2C RID: 15404 RVA: 0x00310470 File Offset: 0x0030F470
	private bool ᜌ()
	{
		int num = 10;
		bool flag;
		for (;;)
		{
			flag = false;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜃ == TokenType.Number)
					{
						num2 = 4;
						continue;
					}
					goto IL_00AF;
				case 1:
					goto IL_007F;
				case 2:
					if (true)
					{
					}
					flag = false;
					num2 = 5;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AD;
					default:
						if (false)
						{
						}
						if (this.ᜃ == TokenType.Trailer)
						{
							num2 = 2;
							continue;
						}
						num2 = 0;
						continue;
					}
					break;
				case 4:
					flag = true;
					num2 = 1;
					continue;
				case 5:
					goto IL_00AD;
				}
				break;
			}
		}
		IL_007F:
		IL_00AD:
		return flag;
		IL_00AF:
		throw new PdfDocumentException(PdfNamedAction.b("솇\ue489懲\uef8dﲏﮑ\uf093릕춗\uf499\uf79b\uf09d쾟햡쪣覥ﶧ쒩\udfab\udbad삯슱\udbb3쒵첷\udfb9\ud8bb麽ꚿ귁뛃ꯅ꧇뻉", num));
	}

	// Token: 0x06003C2D RID: 15405 RVA: 0x00310544 File Offset: 0x0030F544
	private void ᜀ(sprᨥ.ErrorType A_0, string A_1)
	{
		int num = 15;
		string text;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case sprᨥ.ErrorType.None:
					case sprᨥ.ErrorType.BadlyFormedHexString:
						goto IL_0089;
					case sprᨥ.ErrorType.Unexpected:
						text = PdfNamedAction.b("\ud88c\ue18e\uf490\ueb92\ue594\uf296滛\uef9a\uf89cﮞ膠힢쪤첦첨얪趬", num);
						num2 = 2;
						continue;
					case sprᨥ.ErrorType.BadlyFormedReal:
						text = PdfNamedAction.b("쾌\uee8e\uf590ﾒ\uec94랖ﾘ\uf49a\uef9c\uf29e쒠잢薤햦첨쪪솬辮\udfb0욲\ud8b4햶\udcb8즺鶼", num);
						num2 = 5;
						continue;
					case sprᨥ.ErrorType.BadlyFormedInteger:
						text = PdfNamedAction.b("쾌\uee8e\uf590ﾒ\uec94랖ﾘ\uf49a\uef9c\uf29e쒠잢薤캦잨\udfaa좬좮풰솲閴\ud9b6첸횺\udfbc\udabe돀\ue3c2", num);
						num2 = 11;
						continue;
					case sprᨥ.ErrorType.BadlyFormedDictionary:
						text = PdfNamedAction.b("쾌\uee8e\uf590ﾒ\uec94랖ﾘ\uf49a\uef9c\uf29e쒠잢薤쎦삨좪\ud9ac욮\udeb0\uddb2풴얶삸鮺", num);
						num2 = 7;
						continue;
					case sprᨥ.ErrorType.UnknownStreamLength:
						text = PdfNamedAction.b("\ud88c\ue18e敖ﶒ杖\ue096\uf798뮚\uee9c\ueb9e펠욢쒤쪦覨잪좬솮횰잲\uddb4", num);
						num2 = 8;
						continue;
					default:
						num2 = 3;
						continue;
					}
					break;
				case 1:
					text = string.Concat(new object[]
					{
						text,
						A_1,
						PdfNamedAction.b("권\ued8e\uf490\uf592杖\ue596ﲘ뮚", num),
						this.ᜂ.ᜌ()
					});
					num2 = 4;
					continue;
				case 2:
					goto IL_00DD;
				case 3:
					num2 = 6;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E8;
					default:
						goto IL_017F;
					}
					break;
				case 5:
					goto IL_00DD;
				case 6:
					goto IL_0089;
				case 7:
					goto IL_00DD;
				case 8:
					goto IL_00DD;
				case 9:
					goto IL_00DD;
				case 10:
					goto IL_00E8;
				case 11:
					goto IL_00DD;
				}
				break;
				IL_0089:
				text = PdfNamedAction.b("쒌\ue18e\ue590\uf692\ue794練\uf898\uf79a붜爵펠톢쪤햦螨", num);
				num2 = 9;
				continue;
				IL_00DD:
				num2 = 10;
				continue;
				IL_00E8:
				if (A_1 == null)
				{
					goto IL_01C5;
				}
				num2 = 1;
			}
		}
		IL_017F:
		if (false)
		{
		}
		IL_01C5:
		throw new PdfException(text);
	}

	// Token: 0x06003C2E RID: 15406 RVA: 0x0031071C File Offset: 0x0030F71C
	private void ᜀ(TokenType A_0, TokenType A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0042;
		default:
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 1:
				goto IL_0072;
			case 2:
				this.ᜀ(sprᨥ.ErrorType.Unexpected, A_0.ToString());
				if (true)
				{
				}
				num = 1;
				continue;
			}
			goto IL_0042;
		}
		IL_0072:
		return;
		IL_0042:
		if (A_0 != A_1)
		{
			num = 2;
			goto IL_0030;
		}
	}

	// Token: 0x06003C2F RID: 15407 RVA: 0x003107A0 File Offset: 0x0030F7A0
	private void ᜋ()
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
		this.ᜃ = this.ᜂ.ᜋ();
	}

	// Token: 0x06003C30 RID: 15408 RVA: 0x003107EC File Offset: 0x0030F7EC
	private spr\u23E2 ᜊ()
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
		this.ᜀ(this.ᜃ, TokenType.Name);
		string text = this.ᜂ.ᜈ().Substring(1);
		spr\u2017 spr_u = new spr\u2017(text);
		this.ᜋ();
		return spr_u;
	}

	// Token: 0x06003C31 RID: 15409 RVA: 0x00310858 File Offset: 0x0030F858
	private spr\u23E2 ᜉ()
	{
		int num = 1;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜀ(this.ᜃ, TokenType.Boolean);
		bool flag = this.ᜂ.ᜈ() == PdfNamedAction.b("\u0b7e\uf380\uf682\ue084", num);
		spr\u1DD5 spr_u1DD = new spr\u1DD5(flag);
		this.ᜋ();
		return spr_u1DD;
	}

	// Token: 0x06003C32 RID: 15410 RVA: 0x003108D8 File Offset: 0x0030F8D8
	private spr\u23E2 ᜈ()
	{
		switch (0)
		{
		default:
		{
			sprᡧ sprᡧ;
			for (;;)
			{
				char[] array = this.ᜂ.ᜈ().ToCharArray();
				string text = new string(array, 1, array.Length - 2);
				byte[] preamble = Encoding.BigEndianUnicode.GetPreamble();
				string text2 = sprᡧ.ᜂ(preamble);
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_015C;
					case 1:
						goto IL_015C;
					case 2:
						this.ᜋ();
						num = 1;
						continue;
					case 3:
						if (array.Length > 1)
						{
							num = 7;
							continue;
						}
						text = this.ᜂ(text);
						num = 6;
						continue;
					case 4:
						if (!this.ᜂ.ᜏ())
						{
							num = 2;
							continue;
						}
						this.ᜃ = TokenType.DictionaryEnd;
						num = 0;
						continue;
					case 5:
						this.ᜀ(ref text);
						goto IL_00DA;
					case 6:
						goto IL_008D;
					case 7:
						if (true)
						{
						}
						num = 10;
						continue;
					case 8:
						goto IL_008D;
					case 9:
						goto IL_008D;
					case 10:
						if (text.Substring(0, 2).Equals(text2))
						{
							num = 5;
							continue;
						}
						text = this.ᜂ(text);
						num = 9;
						continue;
					}
					break;
					IL_008D:
					sprᡧ = new sprᡧ(text);
					num = 4;
					continue;
					IL_00DA:
					num = 8;
					continue;
					IL_015C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DA;
					default:
						goto IL_0172;
					}
				}
			}
			IL_0172:
			if (false)
			{
			}
			return sprᡧ;
		}
		}
	}

	// Token: 0x06003C33 RID: 15411 RVA: 0x00310A6C File Offset: 0x0030FA6C
	private string ᜂ(string A_0)
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(A_0.Length / 2);
				bool flag = true;
				char c = '\0';
				int num = 0;
				int num2 = 8;
				for (;;)
				{
					char c2;
					switch (num2)
					{
					case 0:
						goto IL_010F;
					case 1:
						num2 = 7;
						continue;
					case 2:
						c = '\0';
						c += c2;
						stringBuilder.Append(c);
						num2 = 11;
						continue;
					case 3:
						goto IL_010F;
					case 4:
						goto IL_00BA;
					case 5:
						if (c2 != '\\')
						{
							num2 = 1;
							continue;
						}
						goto IL_01D0;
					case 6:
						goto IL_010F;
					case 7:
						if (c2 != '\r')
						{
							num2 = 17;
							continue;
						}
						goto IL_01D0;
					case 8:
						goto IL_0170;
					case 9:
						if (flag)
						{
							num2 = 18;
							continue;
						}
						num2 = 5;
						continue;
					case 10:
						if (stringBuilder.Length > 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_010F;
					case 11:
						goto IL_010F;
					case 12:
						goto IL_010F;
					case 13:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BA;
						default:
							if (false)
							{
							}
							stringBuilder.Append(c2);
							flag = !flag;
							num2 = 6;
							continue;
						}
						break;
					case 14:
						goto IL_0193;
					case 15:
						goto IL_0170;
					case 16:
						c += c2;
						stringBuilder.Append(c);
						num2 = 12;
						continue;
					case 17:
						num2 = 4;
						continue;
					case 18:
						num2 = 20;
						continue;
					case 19:
						if (num >= A_0.Length)
						{
							num2 = 14;
							continue;
						}
						if (true)
						{
						}
						c2 = A_0[num];
						num2 = 9;
						continue;
					case 20:
						if (c2 == ' ')
						{
							num2 = 13;
							continue;
						}
						c = c2 << 8;
						num2 = 3;
						continue;
					}
					break;
					IL_00BA:
					if (c + c2 <= 'ā')
					{
						num2 = 16;
						continue;
					}
					num2 = 10;
					continue;
					IL_010F:
					flag = !flag;
					num++;
					num2 = 15;
					continue;
					IL_0170:
					num2 = 19;
					continue;
					IL_01D0:
					flag = !flag;
					num2 = 0;
				}
			}
			IL_0193:
			return this.ᜀ(stringBuilder.ToString());
		}
		}
	}

	// Token: 0x06003C34 RID: 15412 RVA: 0x00310CF0 File Offset: 0x0030FCF0
	private spr\u23E2 ᜇ()
	{
		int num = 0;
		sprᡧ sprᡧ;
		for (;;)
		{
			if (true)
			{
			}
			this.ᜀ(this.ᜃ, TokenType.String);
			string text = this.ᜂ.ᜎ().ToString();
			bool flag = false;
			int num2 = 8;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜀ(ref text);
					flag = true;
					num2 = 11;
					continue;
				case 1:
					goto IL_0127;
				case 2:
					goto IL_0127;
				case 3:
					sprᡧ.ᜀ(sprᡧ.ForceEncoding.ASCII);
					num2 = 9;
					continue;
				case 4:
					this.ᜀ(ref text);
					flag = true;
					num2 = 1;
					continue;
				case 5:
					if (!flag)
					{
						num2 = 3;
						continue;
					}
					goto IL_017F;
				case 6:
					num2 = 10;
					continue;
				case 7:
					if (this.ᜁ(text))
					{
						num2 = 0;
						continue;
					}
					goto IL_0127;
				case 8:
					if (this.ᜇ)
					{
						text = PdfNamedAction.b("㵽\uef7f\uee81\ueb83\uf485캇\ue589曆\ue08d\uf48f", num) + text;
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_017F;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 9:
					goto IL_0104;
				case 10:
					if (this.ᜁ(text))
					{
						num2 = 4;
						continue;
					}
					text = this.ᜀ(text);
					num2 = 7;
					continue;
				case 11:
					goto IL_0127;
				}
				break;
				IL_0127:
				sprᡧ = new sprᡧ(text);
				num2 = 5;
			}
		}
		IL_0104:
		IL_017F:
		this.ᜋ();
		return sprᡧ;
	}

	// Token: 0x06003C35 RID: 15413 RVA: 0x00310E84 File Offset: 0x0030FE84
	private bool ᜁ(string A_0)
	{
		for (;;)
		{
			IL_0018:
			int num;
			string text;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0057:
				num = 2;
				break;
			default:
			{
				if (false)
				{
				}
				byte[] preamble = Encoding.BigEndianUnicode.GetPreamble();
				text = sprᡧ.ᜂ(preamble);
				num = 0;
				break;
			}
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_004E;
				case 1:
					return true;
				case 2:
					num = 3;
					continue;
				case 3:
					if (true)
					{
					}
					if (A_0.Substring(0, 2).Equals(text))
					{
						num = 1;
						continue;
					}
					return false;
				}
				goto IL_0018;
			}
			IL_004E:
			if (A_0.Length > 1)
			{
				goto IL_0057;
			}
			return false;
		}
		return true;
	}

	// Token: 0x06003C36 RID: 15414 RVA: 0x00310F2C File Offset: 0x0030FF2C
	private string ᜀ(string A_0)
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder(A_0.Length);
				bool flag = false;
				int num = 0;
				int length = A_0.Length;
				int num2 = 43;
				for (;;)
				{
					int num3;
					char c;
					switch (num2)
					{
					case 0:
						if (num3 < 256)
						{
							num2 = 10;
							continue;
						}
						goto IL_01BC;
					case 1:
						if (c == '\\')
						{
							num2 = 32;
							continue;
						}
						num2 = 2;
						continue;
					case 2:
						if (c != '\0')
						{
							num2 = 19;
							continue;
						}
						num2 = 26;
						continue;
					case 3:
						goto IL_01BC;
					case 4:
					{
						char c2;
						if (c2 != '\\')
						{
							num2 = 20;
							continue;
						}
						goto IL_00FA;
					}
					case 5:
						goto IL_02EA;
					case 6:
						num2 = 4;
						continue;
					case 7:
						goto IL_01BC;
					case 8:
						goto IL_04BE;
					case 9:
					{
						char c2;
						switch (c2)
						{
						case 'r':
							stringBuilder.Append('\r');
							num2 = 3;
							continue;
						case 's':
							goto IL_0317;
						case 't':
							stringBuilder.Append('\t');
							num2 = 22;
							continue;
						default:
							num2 = 33;
							continue;
						}
						break;
					}
					case 10:
						stringBuilder.Append(c);
						num2 = 16;
						continue;
					case 11:
						goto IL_04BE;
					case 12:
						num2 = 9;
						continue;
					case 13:
						goto IL_01BC;
					case 14:
						goto IL_0317;
					case 15:
						goto IL_01BC;
					case 16:
						goto IL_01BC;
					case 17:
					{
						char c2;
						if (c2 <= 'b')
						{
							num2 = 37;
							continue;
						}
						num2 = 45;
						continue;
					}
					case 18:
					{
						char c2;
						if (c2 != 'b')
						{
							num2 = 30;
							continue;
						}
						stringBuilder.Append('\b');
						num2 = 28;
						continue;
					}
					case 19:
						stringBuilder.Append(c);
						num2 = 41;
						continue;
					case 20:
						num2 = 18;
						continue;
					case 21:
						IL_03EB:
						if (c >= '0')
						{
							num2 = 27;
							continue;
						}
						goto IL_02EA;
					case 22:
						goto IL_01BC;
					case 23:
						goto IL_0240;
					case 24:
						if (c <= '7')
						{
							num2 = 29;
							continue;
						}
						goto IL_02EA;
					case 25:
					{
						char c2;
						if (c2 != 'n')
						{
							num2 = 12;
							continue;
						}
						stringBuilder.Append('\n');
						num2 = 7;
						continue;
					}
					case 26:
						if (this.ᜑ())
						{
							num2 = 44;
							continue;
						}
						goto IL_04BE;
					case 27:
						c = this.ᜀ(A_0, ref num);
						num--;
						num2 = 5;
						continue;
					case 28:
						goto IL_01BC;
					case 29:
						num2 = 21;
						continue;
					case 30:
						num2 = 14;
						continue;
					case 31:
						goto IL_0221;
					case 32:
						flag = true;
						num2 = 11;
						continue;
					case 33:
						num2 = 34;
						continue;
					case 34:
						goto IL_0317;
					case 35:
						goto IL_04BE;
					case 36:
						num2 = 25;
						continue;
					case 37:
						num2 = 39;
						continue;
					case 38:
						if (num >= length)
						{
							num2 = 23;
							continue;
						}
						c = A_0[num];
						num2 = 42;
						continue;
					case 39:
					{
						char c2;
						switch (c2)
						{
						case '(':
						case ')':
							goto IL_00FA;
						default:
							num2 = 6;
							continue;
						}
						break;
					}
					case 40:
						num2 = 1;
						continue;
					case 41:
						goto IL_04BE;
					case 42:
					{
						if (!flag)
						{
							num2 = 40;
							continue;
						}
						char c2 = c;
						num2 = 17;
						continue;
					}
					case 43:
						goto IL_0221;
					case 44:
						stringBuilder.Append(c);
						num2 = 35;
						continue;
					case 45:
					{
						char c2;
						if (c2 != 'f')
						{
							num2 = 36;
							continue;
						}
						stringBuilder.Append('\f');
						num2 = 15;
						continue;
					}
					}
					break;
					IL_00FA:
					stringBuilder.Append(c);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03EB;
					default:
						if (false)
						{
						}
						num2 = 13;
						continue;
					}
					IL_01BC:
					flag = false;
					num2 = 8;
					continue;
					IL_0221:
					num2 = 38;
					continue;
					IL_02EA:
					num3 = (int)c;
					num2 = 0;
					continue;
					IL_0317:
					num2 = 24;
					continue;
					IL_04BE:
					if (true)
					{
					}
					num++;
					num2 = 31;
				}
			}
			IL_0240:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06003C37 RID: 15415 RVA: 0x0031141C File Offset: 0x0031041C
	private char ᜀ(string A_0, ref int A_1)
	{
		string text;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
				for (;;)
				{
					int length = A_0.Length;
					int num = 0;
					text = string.Empty;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							char c;
							if (c >= '0')
							{
								num2 = 7;
								continue;
							}
							goto IL_010C;
						}
						case 1:
							num2 = 0;
							continue;
						case 2:
							goto IL_005F;
						case 3:
							goto IL_005F;
						case 4:
							goto IL_010C;
						case 5:
							if (A_1 < length)
							{
								num2 = 6;
								continue;
							}
							goto IL_014B;
						case 6:
							num2 = 8;
							continue;
						case 7:
						{
							char c;
							text += c.ToString();
							num2 = 4;
							continue;
						}
						case 8:
						{
							if (num >= 3)
							{
								num2 = 9;
								continue;
							}
							char c = A_0[A_1];
							num2 = 10;
							continue;
						}
						case 9:
							goto IL_00DD;
						case 10:
						{
							char c;
							if (c <= '7')
							{
								num2 = 1;
								continue;
							}
							goto IL_010C;
						}
						}
						break;
						IL_005F:
						num2 = 5;
						continue;
						IL_010C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							A_1++;
							num++;
							num2 = 3;
							break;
						}
					}
				}
				break;
			}
		}
		IL_00DD:
		IL_014B:
		int num3 = Convert.ToInt32(text, 8);
		return (char)num3;
	}

	// Token: 0x06003C38 RID: 15416 RVA: 0x00311580 File Offset: 0x00310580
	private spr\u23E2 ᜆ()
	{
		string text;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00C8:
			text = this.ᜂ.ᜈ();
			num = 9;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_005B;
			}
			break;
		}
		bool flag;
		StringBuilder stringBuilder;
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
				flag = false;
				num = 6;
				continue;
			case 1:
				goto IL_0123;
			case 2:
				flag = false;
				text = text.Substring(1);
				num = 8;
				continue;
			case 3:
				if (this.ᜃ == TokenType.HexStringWeirdEscape)
				{
					num = 2;
					continue;
				}
				goto IL_008B;
			case 4:
				goto IL_0102;
			case 5:
				if (true)
				{
				}
				goto IL_0102;
			case 6:
				goto IL_008B;
			case 7:
				if (this.ᜃ == TokenType.HexStringEnd)
				{
					num = 1;
					continue;
				}
				goto IL_00C8;
			case 8:
				goto IL_008B;
			case 9:
				if (this.ᜃ == TokenType.HexStringWeird)
				{
					num = 0;
					continue;
				}
				num = 3;
				continue;
			}
			goto IL_005B;
			IL_008B:
			stringBuilder.Append(text);
			this.ᜋ();
			num = 4;
			continue;
			IL_0102:
			num = 7;
		}
		IL_0123:
		this.ᜀ(this.ᜃ, TokenType.HexStringEnd);
		this.ᜋ();
		return new sprᡧ(stringBuilder.ToString(), !flag);
		IL_005B:
		this.ᜀ(this.ᜃ, TokenType.HexStringStart);
		this.ᜋ();
		stringBuilder = new StringBuilder(100);
		flag = true;
		num = 5;
		goto IL_002C;
	}

	// Token: 0x06003C39 RID: 15417 RVA: 0x00311704 File Offset: 0x00310704
	private spr\u23E2 ᜅ()
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
			{
				int num = 3;
				for (;;)
				{
					spr\u22BC spr_u22BC2;
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
						{
							if (false)
							{
							}
							if (this.ᜃ == TokenType.Reference)
							{
								num = 5;
								continue;
							}
							spr\u22BC spr_u22BC;
							this.ᜄ.Enqueue(spr_u22BC.ᜀ());
							num = 1;
							continue;
						}
						}
						break;
					case 1:
						return spr_u23E;
					case 2:
						goto IL_0098;
					case 4:
						return spr_u23E;
					case 5:
					{
						spr\u22BC spr_u22BC;
						spr\u1A7C spr_u1A7C = new spr\u1A7C((long)spr_u22BC2.ᜀ(), spr_u22BC.ᜀ());
						spr_u23E = new spr\u1736(spr_u1A7C, this.ᜅ);
						this.ᜋ();
						num = 4;
						continue;
					}
					case 6:
						spr_u22BC2 = new spr\u22BC(this.ᜄ.Dequeue());
						num = 2;
						continue;
					case 7:
						goto IL_0098;
					case 8:
					{
						if (true)
						{
						}
						spr\u22BC spr_u22BC = this.ᜄ();
						num = 0;
						continue;
					}
					case 9:
						if (this.ᜃ == TokenType.Number)
						{
							num = 8;
							continue;
						}
						return spr_u23E;
					}
					if (this.ᜄ.Count > 0)
					{
						num = 6;
						continue;
					}
					this.ᜀ(this.ᜃ, TokenType.Number);
					spr_u22BC2 = this.ᜄ();
					num = 7;
					continue;
					IL_0098:
					spr_u23E = spr_u22BC2;
					num = 9;
				}
				break;
			}
			}
		}
		return spr_u23E;
	}

	// Token: 0x06003C3A RID: 15418 RVA: 0x0031189C File Offset: 0x0031089C
	private spr\u22BC ᜄ()
	{
		spr\u22BC spr_u22BC;
		for (;;)
		{
			IL_0018:
			double num;
			bool flag = double.TryParse(this.ᜂ.ᜈ(), NumberStyles.Integer, CultureInfo.InvariantCulture, out num);
			spr_u22BC = null;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0080:
				if (true)
				{
				}
				spr_u22BC = new spr\u22BC((long)num);
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007E;
				case 1:
					if (flag)
					{
						num2 = 2;
						continue;
					}
					this.ᜀ(sprᨥ.ErrorType.BadlyFormedInteger, this.ᜂ.ᜈ());
					num2 = 0;
					continue;
				case 2:
					goto IL_0062;
				case 3:
					goto IL_00A5;
				}
				goto IL_0018;
			}
			IL_0062:
			goto IL_0080;
		}
		IL_007E:
		IL_00A5:
		this.ᜋ();
		return spr_u22BC;
	}

	// Token: 0x06003C3B RID: 15419 RVA: 0x00311958 File Offset: 0x00310958
	private spr\u23E2 ᜃ()
	{
		spr\u22BC spr_u22BC;
		for (;;)
		{
			IL_0018:
			if (true)
			{
			}
			this.ᜀ(this.ᜃ, TokenType.Real);
			double num;
			bool flag = double.TryParse(this.ᜂ.ᜈ(), NumberStyles.Float, CultureInfo.InvariantCulture, out num);
			spr_u22BC = null;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00A7:
				spr_u22BC = new spr\u22BC((float)num);
				num2 = 3;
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
				switch (num2)
				{
				case 0:
					goto IL_007C;
				case 1:
					goto IL_009B;
				case 2:
					if (flag)
					{
						num2 = 0;
						continue;
					}
					this.ᜀ(sprᨥ.ErrorType.BadlyFormedReal, this.ᜂ.ᜈ());
					num2 = 1;
					continue;
				case 3:
					goto IL_00BA;
				}
				goto IL_0018;
			}
			IL_007C:
			goto IL_00A7;
		}
		IL_009B:
		IL_00BA:
		this.ᜋ();
		return spr_u22BC;
	}

	// Token: 0x06003C3C RID: 15420 RVA: 0x00311A28 File Offset: 0x00310A28
	private spr\u23E2 ᜂ()
	{
		int num = 0;
		spr\u2077 spr_u;
		for (;;)
		{
			IL_0035:
			this.ᜀ(this.ᜃ, TokenType.ArrayStart);
			this.ᜋ();
			spr_u = new spr\u2077();
			for (;;)
			{
				IL_004F:
				int num2 = 1;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_00DA;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004F;
						default:
							if (false)
							{
							}
							goto IL_00DA;
						}
						break;
					case 2:
						goto IL_00DA;
					case 3:
						if (spr_u.ᜂ(0).ToString() == PdfNamedAction.b("兽쥿\uec81\ue083\ue385\uf087\uef89\ue88b", num))
						{
							num2 = 5;
							continue;
						}
						this.ᜇ = false;
						num2 = 2;
						continue;
					case 4:
						goto IL_0104;
					case 5:
						this.ᜇ = true;
						num2 = 0;
						continue;
					case 6:
					{
						spr\u23E2 spr_u23E;
						if ((spr_u23E = this.ᜐ()) == null)
						{
							num2 = 4;
							continue;
						}
						spr_u.ᜃ(spr_u23E);
						num2 = 3;
						continue;
					}
					}
					goto IL_0035;
					IL_00DA:
					num2 = 6;
				}
			}
		}
		IL_0104:
		this.ᜀ(this.ᜃ, TokenType.ArrayEnd);
		this.ᜋ();
		spr_u.ᜀ(this);
		return spr_u;
	}

	// Token: 0x06003C3D RID: 15421 RVA: 0x00311B58 File Offset: 0x00310B58
	private spr\u23E2 ᜁ()
	{
		spr\u23E2 spr_u23E;
		for (;;)
		{
			this.ᜀ(this.ᜃ, TokenType.DictionaryStart);
			this.ᜋ();
			spr\u1C3E spr_u1C3E = new spr\u1C3E();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜃ != TokenType.DictionaryEnd)
					{
						num = 9;
						continue;
					}
					goto IL_01A3;
				case 1:
					num = 0;
					continue;
				case 2:
					if (this.ᜃ == TokenType.StreamStart)
					{
						num = 10;
						continue;
					}
					spr_u23E = spr_u1C3E;
					num = 6;
					continue;
				case 3:
					goto IL_009D;
				case 4:
					goto IL_010A;
				case 5:
					this.ᜋ();
					num = 8;
					continue;
				case 6:
					goto IL_016C;
				case 7:
					if (!this.ᜂ.ᜏ())
					{
						num = 5;
						continue;
					}
					this.ᜃ = TokenType.ObjectEnd;
					this.ᜂ.ᜀ(false);
					num = 11;
					continue;
				case 8:
					goto IL_0067;
				case 9:
					this.ᜃ = TokenType.DictionaryEnd;
					num = 12;
					continue;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_016C;
					}
					if (false)
					{
					}
					spr_u23E = this.ᜀ(spr_u1C3E);
					num = 4;
					continue;
				case 11:
					if (true)
					{
					}
					goto IL_0067;
				case 12:
					goto IL_01A3;
				case 13:
				{
					sprᨥ.ᜀ ᜀ;
					if (!sprᨥ.ᜀ.ᜀ(ᜀ = this.ᜀ(), sprᨥ.ᜀ.ᜀ))
					{
						num = 1;
						continue;
					}
					spr_u1C3E.ᜀ(ᜀ.ᜁ, ᜀ.ᜂ);
					num = 14;
					continue;
				}
				case 14:
					goto IL_009D;
				}
				break;
				IL_0067:
				spr_u23E = null;
				num = 2;
				continue;
				IL_009D:
				num = 13;
				continue;
				IL_01A3:
				this.ᜀ(this.ᜃ, TokenType.DictionaryEnd);
				num = 7;
			}
		}
		IL_010A:
		IL_016C:
		(spr_u23E as sprᠶ).ᜀ(this);
		return spr_u23E;
	}

	// Token: 0x06003C3E RID: 15422 RVA: 0x00311D50 File Offset: 0x00310D50
	private spr\u23E2 ᜀ(spr\u1C3E A_0)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			sprᩏ sprᩏ2;
			for (;;)
			{
				this.ᜀ(this.ᜃ, TokenType.StreamStart);
				this.ᜂ.ᜐ();
				this.ᜂ.ᜍ();
				spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("\udd90\uf692ﮔ\uf096\ued98\uf39a", num));
				spr\u22BC spr_u22BC = spr_u23E as spr\u22BC;
				spr\u1736 spr_u = spr_u23E as spr\u1736;
				int num2 = 14;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						spr\u1C29 spr_u1C = this.ᜂ;
						long num3 = this.ᜁ.ᜆ();
						this.ᜂ = new spr\u1C29(this.ᜁ);
						long num4 = this.ᜁ.ᜀ(PdfNamedAction.b("\ue290\ue792\ue794\uf296\uf898\uf69a", num));
						long num5 = this.ᜁ.ᜁ(PdfNamedAction.b("\uf490ﶒ\uf194\ue496\ued98\ue99a\uf89cﺞ철", num));
						long num6 = num5 - num4;
						this.ᜁ.ᜀ(num3);
						this.ᜂ = spr_u1C;
						byte[] array = this.ᜂ.ᜀ((int)num6);
						sprᩏ sprᩏ = new sprᩏ(A_0, array);
						this.ᜋ();
						num2 = 8;
						continue;
					}
					case 1:
						goto IL_00D5;
					case 2:
						num2 = 13;
						continue;
					case 3:
						goto IL_0172;
					case 4:
						if (this.ᜃ != TokenType.ObjectEnd)
						{
							num2 = 5;
							continue;
						}
						return sprᩏ2;
					case 5:
						this.ᜃ = TokenType.ObjectEnd;
						num2 = 12;
						continue;
					case 6:
						this.ᜃ = TokenType.ObjectEnd;
						num2 = 17;
						continue;
					case 7:
						if (this.ᜃ != TokenType.StreamEnd)
						{
							num2 = 9;
							continue;
						}
						goto IL_0172;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013F;
						default:
							if (false)
							{
							}
							if (this.ᜃ != TokenType.StreamEnd)
							{
								num2 = 10;
								continue;
							}
							goto IL_0362;
						}
						break;
					case 9:
						this.ᜃ = TokenType.StreamEnd;
						num2 = 3;
						continue;
					case 10:
						this.ᜃ = TokenType.StreamEnd;
						num2 = 18;
						continue;
					case 11:
					{
						spr\u1C29 spr_u1C2 = this.ᜂ;
						long num7 = this.ᜁ.ᜆ();
						this.ᜂ = new spr\u1C29(this.ᜁ);
						spr_u23E = this.ᜀ.ᜀ(spr_u.ᜁ());
						spr_u22BC = spr_u23E as spr\u22BC;
						this.ᜁ.ᜀ(num7);
						this.ᜂ = spr_u1C2;
						num2 = 1;
						continue;
					}
					case 12:
						goto IL_0303;
					case 13:
						if (spr\u1736.ᜁ(spr_u, null))
						{
							num2 = 0;
							continue;
						}
						goto IL_0122;
					case 14:
						if (spr_u22BC == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0122;
					case 15:
					{
						if (this.ᜃ != TokenType.ObjectEnd)
						{
							num2 = 6;
							continue;
						}
						sprᩏ sprᩏ;
						return sprᩏ;
					}
					case 16:
						if (true)
						{
						}
						if (spr\u1736.ᜀ(spr_u, null))
						{
							goto IL_013F;
						}
						goto IL_00D5;
					case 17:
					{
						sprᩏ sprᩏ;
						return sprᩏ;
					}
					case 18:
						goto IL_0362;
					}
					break;
					IL_00D5:
					int num8 = spr_u22BC.ᜀ();
					byte[] array2 = this.ᜂ.ᜀ(num8);
					sprᩏ2 = new sprᩏ(A_0, array2);
					this.ᜋ();
					num2 = 7;
					continue;
					IL_0122:
					num2 = 16;
					continue;
					IL_013F:
					num2 = 11;
					continue;
					IL_0172:
					this.ᜀ(this.ᜃ, TokenType.StreamEnd);
					this.ᜋ();
					num2 = 4;
					continue;
					IL_0362:
					this.ᜀ(this.ᜃ, TokenType.StreamEnd);
					this.ᜋ();
					num2 = 15;
				}
			}
			IL_0303:
			return sprᩏ2;
		}
		}
	}

	// Token: 0x06003C3F RID: 15423 RVA: 0x003120FC File Offset: 0x003110FC
	private sprᨥ.ᜀ ᜀ()
	{
		int num = 17;
		spr\u23E2 spr_u23E;
		spr\u2017 spr_u;
		for (;;)
		{
			spr_u23E = this.ᜐ();
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr_u23E == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_0084;
				case 1:
					goto IL_003F;
				case 2:
					if (spr\u2017.ᜁ(spr_u, null))
					{
						num2 = 3;
						continue;
					}
					goto IL_00BC;
				case 3:
					this.ᜀ(sprᨥ.ErrorType.BadlyFormedDictionary, PdfNamedAction.b("\ue18e\uf490\ueb92\ue194랖\uea98\uf39a\uf29c\uea9e춠잢薤얦첨讪첬辮\udfb0튲\ud8b4튶鞸", num));
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0084;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 4:
					goto IL_0082;
				}
				break;
				IL_0084:
				spr_u = spr_u23E as spr\u2017;
				num2 = 2;
			}
		}
		IL_003F:
		return sprᨥ.ᜀ.ᜀ;
		IL_0082:
		IL_00BC:
		spr_u23E = this.ᜐ();
		return new sprᨥ.ᜀ(spr_u, spr_u23E);
	}

	// Token: 0x06003C40 RID: 15424 RVA: 0x003121D4 File Offset: 0x003111D4
	private void ᜀ(ref string A_0)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			byte[] array;
			int num2;
			string text;
			int num8;
			for (;;)
			{
				array = sprᡧ.ᜀ(A_0.Substring(2));
				num2 = 0;
				text = null;
				bool flag = false;
				int num3 = 0;
				int num4 = 0;
				for (;;)
				{
					int num5;
					switch (num4)
					{
					case 0:
						goto IL_0201;
					case 1:
						if (array[num3 + 1] == 114)
						{
							num4 = 14;
							continue;
						}
						goto IL_0392;
					case 2:
						goto IL_04E3;
					case 3:
						num4 = 18;
						continue;
					case 4:
						goto IL_0245;
					case 5:
						if (num5 >= array.Length - 1)
						{
							num4 = 22;
							continue;
						}
						array[num5] = array[num5 + 1];
						num5++;
						num4 = 16;
						continue;
					case 6:
						if (array[num3] == 92)
						{
							num4 = 13;
							continue;
						}
						goto IL_0392;
					case 7:
						num4 = 41;
						continue;
					case 8:
					{
						flag = true;
						int num6 = num3 - 1 - num2;
						text += Encoding.BigEndianUnicode.GetString(array, num2, num6);
						text += PdfNamedAction.b("獽詿", num);
						num2 = num3 + 2;
						num3 += 2;
						num4 = 34;
						continue;
					}
					case 9:
						if (array[num3 + 1] != 92)
						{
							num4 = 4;
							continue;
						}
						goto IL_032A;
					case 10:
						if (array[num3] == 92)
						{
							num4 = 20;
							continue;
						}
						goto IL_0245;
					case 11:
						num4 = 23;
						continue;
					case 12:
						goto IL_0466;
					case 13:
						num4 = 1;
						continue;
					case 14:
					{
						MemoryStream memoryStream = new MemoryStream();
						int num7 = 0;
						num4 = 19;
						continue;
					}
					case 15:
						if (array[num3 + 1] != 41)
						{
							num4 = 7;
							continue;
						}
						goto IL_032A;
					case 16:
						if (true)
						{
						}
						goto IL_0466;
					case 17:
						goto IL_026D;
					case 18:
						if (array[num3 + 1] == 110)
						{
							num4 = 8;
							continue;
						}
						goto IL_026D;
					case 19:
						goto IL_04E3;
					case 20:
						num4 = 36;
						continue;
					case 21:
						goto IL_026D;
					case 22:
					{
						byte[] array2 = new byte[array.Length - 1];
						Buffer.BlockCopy(array, 0, array2, 0, array.Length - 1);
						array = array2;
						num3--;
						num4 = 17;
						continue;
					}
					case 23:
						if (array[num3 + 1] != 62)
						{
							num4 = 39;
							continue;
						}
						goto IL_032A;
					case 24:
						if (array[num3] == 92)
						{
							num4 = 3;
							continue;
						}
						goto IL_026D;
					case 25:
						goto IL_04B4;
					case 26:
						if (num3 >= array.Length - 1)
						{
							num4 = 28;
							continue;
						}
						num4 = 10;
						continue;
					case 27:
					{
						MemoryStream memoryStream;
						array = sprᩏ.ᜁ(memoryStream);
						memoryStream.Dispose();
						num4 = 21;
						continue;
					}
					case 28:
						num8 = array.Length - num2;
						num4 = 32;
						continue;
					case 29:
						goto IL_00F7;
					case 30:
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0436;
							}
						}
						IL_0436:
						if (false)
						{
						}
						num4 = 15;
						continue;
					case 31:
						goto IL_00F7;
					case 32:
						if (flag)
						{
							num4 = 25;
							continue;
						}
						goto IL_052B;
					case 33:
						goto IL_032A;
					case 34:
						goto IL_026D;
					case 35:
						if (array[num3] == 13)
						{
							num4 = 33;
							continue;
						}
						num4 = 6;
						continue;
					case 36:
						if (array[num3 + 1] != 40)
						{
							num4 = 30;
							continue;
						}
						goto IL_032A;
					case 37:
						goto IL_0201;
					case 38:
					{
						int num9;
						if (num9 >= array.Length)
						{
							num4 = 27;
							continue;
						}
						MemoryStream memoryStream;
						memoryStream.WriteByte(array[num9]);
						num9++;
						num4 = 31;
						continue;
					}
					case 39:
						num4 = 9;
						continue;
					case 40:
					{
						MemoryStream memoryStream;
						memoryStream.WriteByte(13);
						int num9 = num3 + 2;
						num4 = 29;
						continue;
					}
					case 41:
						if (array[num3 + 1] != 13)
						{
							num4 = 11;
							continue;
						}
						goto IL_032A;
					case 42:
					{
						int num7;
						if (num7 >= num3)
						{
							num4 = 40;
							continue;
						}
						MemoryStream memoryStream;
						memoryStream.WriteByte(array[num7]);
						num7++;
						num4 = 2;
						continue;
					}
					}
					break;
					IL_00F7:
					num4 = 38;
					continue;
					IL_0201:
					num4 = 26;
					continue;
					IL_0245:
					num4 = 35;
					continue;
					IL_026D:
					num3++;
					num4 = 37;
					continue;
					IL_032A:
					num5 = num3;
					num4 = 12;
					continue;
					IL_0392:
					num4 = 24;
					continue;
					IL_0466:
					num4 = 5;
					continue;
					IL_04E3:
					num4 = 42;
				}
			}
			IL_04B4:
			A_0 = text;
			A_0 += Encoding.BigEndianUnicode.GetString(array, num2, num8);
			return;
			IL_052B:
			A_0 = Encoding.BigEndianUnicode.GetString(array, num2, num8);
			return;
		}
		}
	}

	// Token: 0x04002B8D RID: 11149
	private spr\u25FF ᜀ;

	// Token: 0x04002B8E RID: 11150
	private spr\u239C ᜁ;

	// Token: 0x04002B8F RID: 11151
	private spr\u1C29 ᜂ;

	// Token: 0x04002B90 RID: 11152
	private TokenType ᜃ;

	// Token: 0x04002B91 RID: 11153
	private Queue<int> ᜄ;

	// Token: 0x04002B92 RID: 11154
	private spr\u202B ᜅ;

	// Token: 0x04002B93 RID: 11155
	private bool ᜆ;

	// Token: 0x04002B94 RID: 11156
	private bool ᜇ;

	// Token: 0x020007B2 RID: 1970
	private enum ErrorType
	{
		// Token: 0x04002B96 RID: 11158
		None,
		// Token: 0x04002B97 RID: 11159
		Unexpected,
		// Token: 0x04002B98 RID: 11160
		BadlyFormedReal,
		// Token: 0x04002B99 RID: 11161
		BadlyFormedInteger,
		// Token: 0x04002B9A RID: 11162
		BadlyFormedHexString,
		// Token: 0x04002B9B RID: 11163
		BadlyFormedDictionary,
		// Token: 0x04002B9C RID: 11164
		UnknownStreamLength
	}

	// Token: 0x020007B3 RID: 1971
	private struct ᜀ
	{
		// Token: 0x06003C41 RID: 15425 RVA: 0x0031271C File Offset: 0x0031171C
		public static bool ᜁ(sprᨥ.ᜀ A_0, object A_1)
		{
			bool flag;
			for (;;)
			{
				IL_0030:
				flag = false;
				for (;;)
				{
					IL_0032:
					int num = 9;
					for (;;)
					{
						bool flag2;
						switch (num)
						{
						case 0:
							return flag;
						case 1:
							if (true)
							{
							}
							flag2 = false;
							goto IL_00B8;
						case 2:
							num = 5;
							continue;
						case 3:
							return flag;
						case 4:
						{
							if (!(A_1 is sprᨥ.ᜀ))
							{
								num = 7;
								continue;
							}
							sprᨥ.ᜀ ᜀ = (sprᨥ.ᜀ)A_1;
							num = 6;
							continue;
						}
						case 5:
						{
							sprᨥ.ᜀ ᜀ;
							flag2 = A_0.ᜂ == ᜀ.ᜂ;
							goto IL_00B8;
						}
						case 6:
						{
							sprᨥ.ᜀ ᜀ;
							if (spr\u2017.ᜁ(ᜀ.ᜁ, A_0.ᜁ))
							{
								num = 2;
								continue;
							}
							num = 1;
							continue;
						}
						case 7:
							goto IL_00E2;
						case 8:
							num = 4;
							continue;
						case 9:
							if (A_1 != null)
							{
								num = 8;
								continue;
							}
							goto IL_00E2;
						}
						goto IL_0030;
						IL_00B8:
						flag = flag2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0032;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						IL_00E2:
						flag = false;
						num = 0;
					}
				}
			}
			return flag;
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x00312838 File Offset: 0x00311838
		public static bool ᜀ(sprᨥ.ᜀ A_0, object A_1)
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
			return !sprᨥ.ᜀ.ᜁ(A_0, A_1);
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x00312880 File Offset: 0x00311880
		public ᜀ(spr\u2017 A_0, spr\u23E2 A_1)
		{
			this.ᜁ = A_0;
			this.ᜂ = A_1;
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x0031289C File Offset: 0x0031189C
		public bool ᜀ(object A_0)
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
			return sprᨥ.ᜀ.ᜁ(this, A_0);
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x003128E4 File Offset: 0x003118E4
		public int ᜀ()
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
			return base.GetHashCode();
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x00312930 File Offset: 0x00311930
		// Note: this type is marked as 'beforefieldinit'.
		static ᜀ()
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
			sprᨥ.ᜀ.ᜀ = new sprᨥ.ᜀ(null, null);
		}

		// Token: 0x04002B9D RID: 11165
		public static readonly sprᨥ.ᜀ ᜀ;

		// Token: 0x04002B9E RID: 11166
		public spr\u2017 ᜁ;

		// Token: 0x04002B9F RID: 11167
		public spr\u23E2 ᜂ;
	}
}
