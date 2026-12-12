using System;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Threading;
using Spire.Xls.Calculation;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200054A RID: 1354
[DefaultMember("Item")]
internal class sprᡒ : IFormulaEngine, IDisposable
{
	// Token: 0x06005234 RID: 21044 RVA: 0x003335B4 File Offset: 0x003325B4
	public sprᡒ()
	{
		int num = 13;
		this.ᜎ = RecordTableEnumerator.b("扂畄晆ࡈ", num);
		this.ᜏ = true;
		this.ᜐ = true;
		base..ctor();
		this.ᜂ(false);
	}

	// Token: 0x06005235 RID: 21045 RVA: 0x003335FC File Offset: 0x003325FC
	public sprᡒ(bool A_0)
	{
		int num = 0;
		this.ᜎ = RecordTableEnumerator.b("᜵࠷\u1b39紻", num);
		this.ᜏ = true;
		this.ᜐ = true;
		base..ctor();
		this.ᜂ(A_0);
	}

	// Token: 0x06005236 RID: 21046 RVA: 0x00333644 File Offset: 0x00332644
	public void ᜀ(ValueChangedEventHandler A_0)
	{
		for (;;)
		{
			ValueChangedEventHandler valueChangedEventHandler = this.\u1712;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					ValueChangedEventHandler valueChangedEventHandler2;
					if (valueChangedEventHandler == valueChangedEventHandler2)
					{
						num = 2;
						continue;
					}
					goto IL_002D;
				}
				case 1:
					IL_002B:
					goto IL_002D;
				case 2:
					return;
				}
				break;
				IL_002D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002B;
				default:
				{
					if (false)
					{
					}
					ValueChangedEventHandler valueChangedEventHandler2 = valueChangedEventHandler;
					ValueChangedEventHandler valueChangedEventHandler3 = (ValueChangedEventHandler)Delegate.Combine(valueChangedEventHandler2, A_0);
					valueChangedEventHandler = Interlocked.CompareExchange<ValueChangedEventHandler>(ref this.\u1712, valueChangedEventHandler3, valueChangedEventHandler2);
					num = 0;
					break;
				}
				}
			}
		}
	}

	// Token: 0x06005237 RID: 21047 RVA: 0x003336DC File Offset: 0x003326DC
	public void ᜁ(ValueChangedEventHandler A_0)
	{
		for (;;)
		{
			ValueChangedEventHandler valueChangedEventHandler = this.\u1712;
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					IL_002B:
					goto IL_002D;
				case 1:
				{
					ValueChangedEventHandler valueChangedEventHandler2;
					if (valueChangedEventHandler == valueChangedEventHandler2)
					{
						num = 2;
						continue;
					}
					goto IL_002D;
				}
				case 2:
					return;
				}
				break;
				IL_002D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002B;
				default:
				{
					if (false)
					{
					}
					ValueChangedEventHandler valueChangedEventHandler2 = valueChangedEventHandler;
					ValueChangedEventHandler valueChangedEventHandler3 = (ValueChangedEventHandler)Delegate.Remove(valueChangedEventHandler2, A_0);
					valueChangedEventHandler = Interlocked.CompareExchange<ValueChangedEventHandler>(ref this.\u1712, valueChangedEventHandler3, valueChangedEventHandler2);
					num = 1;
					break;
				}
				}
			}
		}
	}

	// Token: 0x06005238 RID: 21048 RVA: 0x00333774 File Offset: 0x00332774
	public void ᜀ(spr\u1775 A_0)
	{
		for (;;)
		{
			spr\u1775 spr_u = this.\u1713;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					IL_0023:
					goto IL_0025;
				case 2:
				{
					spr\u1775 spr_u2;
					if (spr_u == spr_u2)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto IL_0025;
				}
				}
				break;
				IL_0025:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0023;
				default:
				{
					if (false)
					{
					}
					spr\u1775 spr_u2 = spr_u;
					spr\u1775 spr_u3 = (spr\u1775)Delegate.Combine(spr_u2, A_0);
					spr_u = Interlocked.CompareExchange<spr\u1775>(ref this.\u1713, spr_u3, spr_u2);
					num = 2;
					break;
				}
				}
			}
		}
	}

	// Token: 0x06005239 RID: 21049 RVA: 0x0033380C File Offset: 0x0033280C
	public void ᜁ(spr\u1775 A_0)
	{
		for (;;)
		{
			spr\u1775 spr_u = this.\u1713;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
				{
					spr\u1775 spr_u2;
					if (spr_u == spr_u2)
					{
						if (true)
						{
						}
						num = 0;
						continue;
					}
					goto IL_0025;
				}
				case 2:
					IL_0023:
					goto IL_0025;
				}
				break;
				IL_0025:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0023;
				default:
				{
					if (false)
					{
					}
					spr\u1775 spr_u2 = spr_u;
					spr\u1775 spr_u3 = (spr\u1775)Delegate.Remove(spr_u2, A_0);
					spr_u = Interlocked.CompareExchange<spr\u1775>(ref this.\u1713, spr_u3, spr_u2);
					num = 1;
					break;
				}
				}
			}
		}
	}

	// Token: 0x0600523A RID: 21050 RVA: 0x003338A4 File Offset: 0x003328A4
	public bool ᜂ()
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
		return this.ᜍ;
	}

	// Token: 0x0600523B RID: 21051 RVA: 0x003338E8 File Offset: 0x003328E8
	public void ᜄ(bool A_0)
	{
		for (;;)
		{
			this.ᜍ = A_0;
			this.ᜌ().ᜀ.ᜄ(!A_0);
			this.ᜌ().ᜀ.ᝡ = !A_0;
			this.ᜌ().ᜀ.ᜇ(A_0);
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					this.ᜏ();
					num = 1;
					continue;
				case 1:
					return;
				case 2:
					while (A_0)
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
							num = 0;
							goto IL_0002;
						}
					}
					return;
				}
				break;
			}
		}
	}

	// Token: 0x0600523C RID: 21052 RVA: 0x003339A4 File Offset: 0x003329A4
	private int ᜀ()
	{
		for (;;)
		{
			this.ᜅ++;
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					goto IL_007E;
				case 1:
					while (this.ᜅ == 2147483647)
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
							num = 2;
							goto IL_0002;
						}
					}
					goto IL_0080;
				case 2:
					this.ᜅ = 1;
					num = 0;
					continue;
				}
				break;
			}
		}
		IL_007E:
		IL_0080:
		return this.ᜅ;
	}

	// Token: 0x0600523D RID: 21053 RVA: 0x00333A38 File Offset: 0x00332A38
	public bool ᜍ()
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
		return this.ᜏ;
	}

	// Token: 0x0600523E RID: 21054 RVA: 0x00333A7C File Offset: 0x00332A7C
	public void ᜁ(bool A_0)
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
		this.ᜏ = A_0;
	}

	// Token: 0x0600523F RID: 21055 RVA: 0x00333AC0 File Offset: 0x00332AC0
	protected Hashtable ᜆ()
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

	// Token: 0x06005240 RID: 21056 RVA: 0x00333B04 File Offset: 0x00332B04
	protected spr\u227A ᜊ()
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
		return this.ᜇ;
	}

	// Token: 0x06005241 RID: 21057 RVA: 0x00333B48 File Offset: 0x00332B48
	public bool ᜈ()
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
		return this.ᜐ;
	}

	// Token: 0x06005242 RID: 21058 RVA: 0x00333B8C File Offset: 0x00332B8C
	public void ᜀ(bool A_0)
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
		this.ᜐ = A_0;
	}

	// Token: 0x06005243 RID: 21059 RVA: 0x00333BD0 File Offset: 0x00332BD0
	public FormulaEngine ᜌ()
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
		return this.ᜈ;
	}

	// Token: 0x06005244 RID: 21060 RVA: 0x00333C14 File Offset: 0x00332C14
	public char ᜃ()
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
		return FormulaEngine.FormulaCharacter;
	}

	// Token: 0x06005245 RID: 21061 RVA: 0x00333C54 File Offset: 0x00332C54
	public void ᜀ(char A_0)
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
		FormulaEngine.FormulaCharacter = A_0;
	}

	// Token: 0x06005246 RID: 21062 RVA: 0x00333C98 File Offset: 0x00332C98
	protected Hashtable ᜅ()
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
		return this.ᜉ;
	}

	// Token: 0x06005247 RID: 21063 RVA: 0x00333CDC File Offset: 0x00332CDC
	protected Hashtable ᜉ()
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
		return this.ᜊ;
	}

	// Token: 0x06005248 RID: 21064 RVA: 0x00333D20 File Offset: 0x00332D20
	protected Hashtable ᜑ()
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

	// Token: 0x06005249 RID: 21065 RVA: 0x00333D64 File Offset: 0x00332D64
	protected Hashtable ᜋ()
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
		return this.ᜌ;
	}

	// Token: 0x0600524A RID: 21066 RVA: 0x00333DA8 File Offset: 0x00332DA8
	public string ᜃ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				A_0 = A_0.ToUpper();
				int num = 10;
				for (;;)
				{
					string text;
					spr\u20D1 spr_u20D;
					switch (num)
					{
					case 0:
						goto IL_00A4;
					case 1:
						goto IL_01B2;
					case 2:
						num = 6;
						continue;
					case 3:
						if (this.ᜉ().ContainsKey(A_0))
						{
							num = 5;
							continue;
						}
						goto IL_014C;
					case 4:
						if (this.\u1713 != null)
						{
							num = 8;
							continue;
						}
						goto IL_013A;
					case 5:
						goto IL_0107;
					case 6:
						if (text[0] == FormulaEngine.FormulaCharacter)
						{
							num = 11;
							continue;
						}
						goto IL_013A;
					case 7:
						if (text.Length > 0)
						{
							num = 2;
							continue;
						}
						goto IL_013A;
					case 8:
						this.\u1713(this, new sprᝩ(A_0, spr_u20D.ᜂ(), FormulaInfoSetAction.CalculatedValueSet));
						num = 0;
						continue;
					case 9:
						goto IL_02F9;
					case 10:
						if (this.ᜊ().ContainsKey(A_0))
						{
							num = 9;
							continue;
						}
						num = 3;
						continue;
					case 11:
						num = 12;
						continue;
					case 12:
						if (spr_u20D.ᜃ != this.ᜌ().ᜀ.ᜟ())
						{
							num = 1;
							continue;
						}
						goto IL_013A;
					case 13:
						try
						{
							spr_u20D.ᜁ(this.ᜌ().ᜀ.\u177B(this.ᜀ(text)));
							goto IL_0152;
						}
						catch (Exception ex)
						{
							if (this.ᜍ())
							{
								spr_u20D.ᜀ(ex.Message);
								spr_u20D.ᜃ = this.ᜌ().ᜀ.ᜟ();
								if (this.\u1713 != null)
								{
									goto IL_0291;
								}
							}
							else
							{
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0291;
								default:
									if (false)
									{
									}
									goto IL_0152;
								}
							}
							IL_0279:
							return this.ᜊ().ᜀ(A_0).ᜂ();
							IL_0291:
							this.\u1713(this, new sprᝩ(A_0, spr_u20D.ᜂ(), FormulaInfoSetAction.CalculatedValueSet));
							goto IL_0279;
						}
						goto IL_02F9;
						try
						{
							IL_0152:
							spr_u20D.ᜀ(this.ᜌ().ᜀ.អ(spr_u20D.ᜀ()));
							goto IL_020E;
						}
						catch (Exception ex2)
						{
							if (this.ᜄ() && ex2.Message.StartsWith(this.ᜌ().ᜀ.\u1759[this.ᜌ().ᜀ.ᝇ]))
							{
								throw ex2;
							}
							goto IL_020E;
						}
						goto IL_01B2;
						IL_020E:
						spr_u20D.ᜃ = this.ᜌ().ᜀ.ᜟ();
						num = 4;
						continue;
					}
					break;
					IL_01B2:
					if (true)
					{
					}
					this.ᜌ().ᜀ.\u173E = this.ᜎ + this.ᜅ()[A_0].ToString();
					text = text.Substring(1);
					num = 13;
					continue;
					IL_02F9:
					spr_u20D = this.ᜊ().ᜀ(A_0);
					text = spr_u20D.ᜁ();
					num = 7;
				}
			}
			IL_00A4:
			goto IL_013A;
			IL_0107:
			return this.ᜉ()[A_0].ToString();
			IL_013A:
			return this.ᜊ().ᜀ(A_0).ᜂ();
			IL_014C:
			return string.Empty;
		}
	}

	// Token: 0x0600524B RID: 21067 RVA: 0x00334114 File Offset: 0x00333114
	public void ᜀ(string A_0, string A_1)
	{
		int num = 1;
		switch (0)
		{
		default:
			for (;;)
			{
				A_0 = A_0.ToUpper();
				string text = A_1.ToString().Trim();
				int num2 = 33;
				for (;;)
				{
					spr\u20D1 spr_u20D;
					int num3;
					string[] array;
					switch (num2)
					{
					case 0:
						if (!this.ᜉ().ContainsKey(A_0))
						{
							num2 = 13;
							continue;
						}
						goto IL_041F;
					case 1:
						goto IL_041F;
					case 2:
						spr_u20D.ᜂ(text);
						num2 = 11;
						continue;
					case 3:
						num2 = 12;
						continue;
					case 4:
						this.ᜉ().Remove(A_0);
						num2 = 25;
						continue;
					case 5:
						if (!this.ᜑ)
						{
							num2 = 23;
							continue;
						}
						goto IL_029D;
					case 6:
						num2 = 41;
						continue;
					case 7:
						return;
					case 8:
						goto IL_029D;
					case 9:
						if (spr_u20D.ᜁ() != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_029D;
					case 10:
						if (text.StartsWith(RecordTableEnumerator.b("䰶", num)))
						{
							num2 = 38;
							continue;
						}
						this.ᜊ().Add(A_0, new spr\u20D1());
						this.ᜅ().Add(A_0, this.ᜅ().Count + 1);
						this.ᜋ().Add(this.ᜋ().Count + 1, A_0);
						num2 = 16;
						continue;
					case 11:
						if (this.\u1713 != null)
						{
							num2 = 27;
							continue;
						}
						goto IL_02C3;
					case 12:
						if (text.StartsWith(RecordTableEnumerator.b("䰶", num)))
						{
							num2 = 26;
							continue;
						}
						goto IL_03BB;
					case 13:
						this.ᜉ().Add(A_0, string.Empty);
						num2 = 1;
						continue;
					case 14:
					{
						if (num3 >= array.Length)
						{
							num2 = 28;
							continue;
						}
						string text2 = array[num3];
						string text3 = string.Format(RecordTableEnumerator.b("昶昸䀺\u0d3c䈾", num), this.ᜅ().Count + 1);
						this.ᜊ().Add(text3, new spr\u20D1());
						this.ᜅ().Add(text3, this.ᜅ().Count + 1);
						this.ᜋ().Add(this.ᜋ().Count + 1, text3);
						spr\u20D1 spr_u20D2 = this.ᜊ().ᜀ(text3);
						spr_u20D2.ᜂ(string.Empty);
						spr_u20D2.ᜁ(string.Empty);
						spr_u20D2.ᜀ(this.ᜅ(text2));
						num3++;
						num2 = 20;
						continue;
					}
					case 15:
						if (this.ᜂ())
						{
							num2 = 35;
							continue;
						}
						return;
					case 16:
						goto IL_03BB;
					case 17:
					{
						if (true)
						{
						}
						object obj;
						if (obj != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_029D;
					}
					case 18:
						goto IL_02C3;
					case 19:
						this.\u1713(this, new sprᝩ(A_0, text, FormulaInfoSetAction.NonFormulaSet));
						num2 = 18;
						continue;
					case 20:
						goto IL_0317;
					case 21:
						goto IL_0545;
					case 22:
						if (spr_u20D.ᜁ() != text)
						{
							num2 = 39;
							continue;
						}
						goto IL_029D;
					case 23:
						num2 = 9;
						continue;
					case 24:
						num2 = 34;
						continue;
					case 25:
						goto IL_0577;
					case 26:
						goto IL_062B;
					case 27:
						this.\u1713(this, new sprᝩ(A_0, text, FormulaInfoSetAction.FormulaSet));
						num2 = 21;
						continue;
					case 28:
						return;
					case 29:
						goto IL_0317;
					case 30:
						if (this.\u1713 != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_02C3;
					case 31:
					{
						string text4;
						this.ᜌ().ᜀ.\u1734(text4);
						num2 = 8;
						continue;
					}
					case 32:
						spr_u20D.ᜂ(string.Empty);
						spr_u20D.ᜁ(string.Empty);
						spr_u20D.ᜀ(text);
						num2 = 30;
						continue;
					case 33:
						if (this.ᜊ().ContainsKey(A_0))
						{
							num2 = 3;
							continue;
						}
						goto IL_062B;
					case 34:
						if (text[0] == FormulaEngine.FormulaCharacter)
						{
							num2 = 2;
							continue;
						}
						goto IL_0239;
					case 35:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0545;
						default:
							if (false)
							{
							}
							this.ᜂ(A_0);
							num2 = 7;
							continue;
						}
						break;
					case 36:
						if (spr_u20D.ᜂ() != text)
						{
							num2 = 32;
							continue;
						}
						goto IL_02C3;
					case 37:
						num2 = 22;
						continue;
					case 38:
						num2 = 0;
						continue;
					case 39:
					{
						string text4 = this.ᜎ + this.ᜅ()[A_0].ToString();
						object obj = this.ᜌ().ᜀ.ᜎ()[text4];
						num2 = 17;
						continue;
					}
					case 40:
						if (text.Length > 0)
						{
							num2 = 24;
							continue;
						}
						goto IL_0239;
					case 41:
						if (spr_u20D.ᜁ().Length > 0)
						{
							num2 = 37;
							continue;
						}
						goto IL_029D;
					case 42:
						if (this.ᜉ().ContainsKey(A_0))
						{
							num2 = 4;
							continue;
						}
						goto IL_0577;
					}
					break;
					IL_0239:
					num2 = 36;
					continue;
					IL_029D:
					num2 = 40;
					continue;
					IL_02C3:
					num2 = 15;
					continue;
					IL_0545:
					goto IL_02C3;
					IL_0317:
					num2 = 14;
					continue;
					IL_03BB:
					num2 = 42;
					continue;
					IL_041F:
					text = text.Substring(1, text.Length - 2);
					int num4 = this.ᜅ().Count + 1;
					string[] array2 = text.Split(new char[] { FormulaEngine.ParseArgumentSeparator });
					string text5 = string.Format(RecordTableEnumerator.b("瘶䈸\u0b3a䀼Ծ@㡂瑄㩆", num), num4, num4 + array2.GetLength(0) - 1);
					this.ᜉ()[A_0] = text5;
					array = array2;
					num3 = 0;
					num2 = 29;
					continue;
					IL_0577:
					spr_u20D = this.ᜊ().ᜀ(A_0);
					num2 = 5;
					continue;
					IL_062B:
					num2 = 10;
				}
			}
			return;
		}
	}

	// Token: 0x0600524C RID: 21068 RVA: 0x003347F4 File Offset: 0x003337F4
	public bool ᜄ()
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
		return this.ᜌ().ᜀ.ᜭ();
	}

	// Token: 0x0600524D RID: 21069 RVA: 0x00334840 File Offset: 0x00333840
	public void ᜃ(bool A_0)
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
		this.ᜌ().ᜀ.ᜉ(A_0);
	}

	// Token: 0x0600524E RID: 21070 RVA: 0x0033488C File Offset: 0x0033388C
	private bool ᜀ(string A_0, string A_1, bool A_2)
	{
		bool flag;
		for (;;)
		{
			flag = true;
			A_0 = A_0.Trim();
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_0.Length > 0)
					{
						num = 2;
						continue;
					}
					goto IL_009A;
				case 1:
					goto IL_0098;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0098;
					default:
						if (false)
						{
						}
						num = 3;
						continue;
					}
					break;
				case 3:
					flag = A_1.IndexOf(A_0[A_2 ? 0 : (A_0.Length - 1)]) > -1;
					num = 1;
					continue;
				}
				break;
			}
		}
		IL_0098:
		IL_009A:
		if (true)
		{
		}
		return flag;
	}

	// Token: 0x0600524F RID: 21071 RVA: 0x0033493C File Offset: 0x0033393C
	public virtual FormulaEngine ᜐ()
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
		return new FormulaEngine(this);
	}

	// Token: 0x06005250 RID: 21072 RVA: 0x00334980 File Offset: 0x00333980
	public void ᜁ()
	{
		for (;;)
		{
			this.ᜇ = null;
			this.ᜌ = null;
			this.ᜉ = null;
			this.ᜊ = null;
			this.ᜆ = null;
			this.ᜋ = null;
			this.ᜁ(new ValueChangedEventHandler(this.ᜈ.ᜀ.ᜀ));
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0098;
				case 1:
					if (this.ᜈ != null)
					{
						num = 2;
						continue;
					}
					goto IL_0098;
				case 2:
					this.ᜈ.Dispose();
					num = 0;
					continue;
				case 3:
					this.ᜈ.ᜀ.ᜎ().Clear();
					this.ᜈ.ᜀ.\u171D().Clear();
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
					break;
				case 4:
					if (this.ᜈ())
					{
						if (true)
						{
						}
						num = 3;
						continue;
					}
					return;
				case 5:
					return;
				}
				break;
				IL_0098:
				this.ᜈ = null;
				num = 5;
			}
		}
	}

	// Token: 0x06005251 RID: 21073 RVA: 0x00334AC0 File Offset: 0x00333AC0
	public string ᜄ(string A_0)
	{
		string text;
		for (;;)
		{
			text = "";
			try
			{
				text = this.ᜅ(A_0);
			}
			catch (Exception ex)
			{
				text = ex.Message;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0032;
			}
		}
		IL_0032:
		if (true)
		{
		}
		if (false)
		{
		}
		return text;
	}

	// Token: 0x06005252 RID: 21074 RVA: 0x00334B28 File Offset: 0x00333B28
	public string ᜁ(string A_0)
	{
		A_0 = A_0.ToUpper();
		if (!this.ᜊ().ContainsKey(A_0))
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
				return string.Empty;
			}
		}
		return this.ᜊ().ᜀ(A_0).ᜁ();
	}

	// Token: 0x06005253 RID: 21075 RVA: 0x00334B94 File Offset: 0x00333B94
	public object ᜀ(int A_0, int A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			string text2;
			for (;;)
			{
				if (true)
				{
				}
				string text = this.ᜋ()[A_0].ToString();
				text2 = this.ᜃ(text).ToString();
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (text2 != null)
						{
							num2 = 2;
							continue;
						}
						return text2;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00DA;
						default:
							goto IL_0158;
						}
						break;
					case 2:
						num2 = 3;
						continue;
					case 3:
						if (text2.EndsWith(RecordTableEnumerator.b("\u1c38", num)))
						{
							num2 = 6;
							continue;
						}
						return text2;
					case 4:
						if (text2.Length > 1)
						{
							goto IL_00DA;
						}
						return text2;
					case 5:
					{
						double num3;
						if (double.TryParse(text2.Substring(0, text2.Length - 1), NumberStyles.Any, null, out num3))
						{
							num2 = 7;
							continue;
						}
						return text2;
					}
					case 6:
						num2 = 4;
						continue;
					case 7:
					{
						double num3;
						text2 = (num3 / 100.0).ToString();
						num2 = 1;
						continue;
					}
					case 8:
						num2 = 5;
						continue;
					}
					break;
					IL_00DA:
					num2 = 8;
				}
			}
			IL_0158:
			if (false)
			{
			}
			return text2;
		}
		}
	}

	// Token: 0x06005254 RID: 21076 RVA: 0x00334D04 File Offset: 0x00333D04
	protected void ᜂ(bool A_0)
	{
		int num = 11;
		if (true)
		{
		}
		for (;;)
		{
			this.ᜇ = new spr\u227A();
			this.ᜌ = new Hashtable();
			this.ᜉ = new Hashtable();
			this.ᜊ = new Hashtable();
			this.ᜆ = new Hashtable();
			this.ᜋ = new Hashtable();
			this.ᜈ = this.ᜐ();
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00E8;
				case 1:
					if (A_0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00EA;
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
						FormulaEngine.ᜀ();
						this.ᜈ.ᜀ.ᜎ().Clear();
						this.ᜈ.ᜀ.\u171D().Clear();
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_00E8:
		IL_00EA:
		int num3 = FormulaEngine.ᜁ();
		this.ᜎ = string.Format(RecordTableEnumerator.b("恀㡂畄㩆案\u0a4a", num), num3);
		this.ᜈ.ᜀ.ᜀ(sprḅ.ᜀ(this.ᜀ()), this, num3);
		this.ᜈ.ᜀ.ᜄ(true);
		this.ᜈ.ᜀ.ᝡ = true;
	}

	// Token: 0x06005255 RID: 21077 RVA: 0x00334E60 File Offset: 0x00333E60
	private string ᜀ(string A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			string text6;
			for (;;)
			{
				IL_00D3:
				int num2;
				int num3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0360:
					num2 = 3;
					break;
				default:
					if (false)
					{
					}
					num3 = A_0.IndexOf('[');
					num2 = 39;
					break;
				}
				for (;;)
				{
					string text;
					string text2;
					string text3;
					string text4;
					string text5;
					string text7;
					string text8;
					string text9;
					switch (num2)
					{
					case 0:
						num2 = 11;
						continue;
					case 1:
						if (this.ᜍ())
						{
							num2 = 27;
							continue;
						}
						goto IL_0245;
					case 2:
						goto IL_02DE;
					case 3:
						text = string.Empty;
						goto IL_048B;
					case 4:
						if (num3 <= 0)
						{
							num2 = 23;
							continue;
						}
						num2 = 15;
						continue;
					case 5:
						if (!this.ᜀ(text2, RecordTableEnumerator.b("湄橆捈摊獌獎汐\u0d52籔策罘", num), true))
						{
							num2 = 24;
							continue;
						}
						goto IL_0109;
					case 6:
						num2 = 29;
						continue;
					case 7:
						num2 = 21;
						continue;
					case 8:
						text3 = A_0.Substring(0, num3);
						goto IL_0461;
					case 9:
						num2 = 13;
						continue;
					case 10:
					{
						int num4;
						text4 = A_0.Substring(num3 + num4 + 2);
						goto IL_031E;
					}
					case 11:
						if (!this.ᜀ(text5, RecordTableEnumerator.b("湄橆捈摊獌獎汐\u0d52絔策罘", num), false))
						{
							num2 = 2;
							continue;
						}
						goto IL_03C3;
					case 12:
						goto IL_0286;
					case 13:
					{
						int num4;
						if (num3 + num4 + 2 >= A_0.Length)
						{
							num2 = 6;
							continue;
						}
						num2 = 10;
						continue;
					}
					case 14:
						if (this.ᜍ())
						{
							num2 = 0;
							continue;
						}
						goto IL_03C3;
					case 15:
						if (true)
						{
						}
						text = A_0.Substring(0, num3);
						goto IL_048B;
					case 16:
						if (this.ᜍ())
						{
							num2 = 30;
							continue;
						}
						goto IL_0109;
					case 17:
						goto IL_0286;
					case 18:
						goto IL_0176;
					case 19:
						if (this.ᜅ().Contains(text6))
						{
							num2 = 22;
							continue;
						}
						goto IL_01E4;
					case 20:
						text3 = string.Empty;
						goto IL_0461;
					case 21:
						if (!this.ᜀ(text7, RecordTableEnumerator.b("湄橆捈摊獌獎汐\u0d52籔策罘", num), true))
						{
							num2 = 18;
							continue;
						}
						goto IL_0440;
					case 22:
						num2 = 40;
						continue;
					case 23:
						goto IL_045C;
					case 24:
						goto IL_054E;
					case 25:
					{
						int num4;
						text6 = A_0.Substring(num3 + 1, num4).ToUpper();
						num2 = 34;
						continue;
					}
					case 26:
						num2 = 20;
						continue;
					case 27:
						num2 = 33;
						continue;
					case 28:
					{
						int num4;
						if (num4 > 0)
						{
							num2 = 25;
							continue;
						}
						num3 = -1;
						num2 = 12;
						continue;
					}
					case 29:
						text4 = string.Empty;
						goto IL_031E;
					case 30:
						num2 = 5;
						continue;
					case 31:
						goto IL_0286;
					case 32:
						if (this.ᜍ())
						{
							num2 = 7;
							continue;
						}
						goto IL_0440;
					case 33:
						if (!this.ᜀ(text8, RecordTableEnumerator.b("湄橆捈摊獌獎汐\u0d52絔策罘", num), false))
						{
							num2 = 35;
							continue;
						}
						goto IL_0245;
					case 34:
						if (this.ᜉ().Contains(text6))
						{
							num2 = 9;
							continue;
						}
						num2 = 19;
						continue;
					case 35:
						goto IL_01AF;
					case 36:
						num2 = 41;
						continue;
					case 37:
					{
						int num4;
						text9 = A_0.Substring(num3 + num4 + 2);
						goto IL_03F8;
					}
					case 38:
					{
						if (num3 <= -1)
						{
							num2 = 42;
							continue;
						}
						int num4 = A_0.Substring(num3).IndexOf(']') - 1;
						text6 = string.Empty;
						num2 = 28;
						continue;
					}
					case 39:
						goto IL_0286;
					case 40:
					{
						int num4;
						if (num3 + num4 + 2 >= A_0.Length)
						{
							num2 = 36;
							continue;
						}
						num2 = 37;
						continue;
					}
					case 41:
						text9 = string.Empty;
						goto IL_03F8;
					case 42:
						return A_0;
					case 43:
						if (num3 <= 0)
						{
							num2 = 26;
							continue;
						}
						num2 = 8;
						continue;
					}
					goto IL_00D3;
					IL_0109:
					num2 = 43;
					continue;
					IL_0245:
					A_0 = text8 + RecordTableEnumerator.b("ф", num) + this.ᜅ()[text6].ToString() + text2;
					num3 = A_0.IndexOf('[');
					num2 = 31;
					continue;
					IL_0286:
					num2 = 38;
					continue;
					IL_031E:
					text7 = text4;
					num2 = 32;
					continue;
					IL_03C3:
					A_0 = text5 + this.ᜉ()[text6].ToString() + text7;
					num3 = A_0.IndexOf('[');
					num2 = 17;
					continue;
					IL_03F8:
					text2 = text9;
					num2 = 16;
					continue;
					IL_0440:
					num2 = 4;
					continue;
					IL_0461:
					text8 = text3;
					num2 = 1;
					continue;
					IL_048B:
					text5 = text;
					num2 = 14;
				}
				IL_045C:
				goto IL_0360;
			}
			IL_0176:
			throw new ArgumentException(string.Format(RecordTableEnumerator.b("Ṅ㱆祈㙊၌潎㽐㱒⅔睖㽘㑚ㅜ㍞\u0e60ᑢd\u0366䥨᭪ὬnŰᙲݴ᭶x", num), text6));
			IL_01AF:
			throw new ArgumentException(string.Format(RecordTableEnumerator.b("Ṅ㱆祈㙊၌潎㽐㱒⅔睖⥘⥚㡜㱞Ѡݢd\u0366䥨᭪ὬnŰᙲݴ᭶x", num), text6));
			IL_01E4:
			throw new ArgumentException(RecordTableEnumerator.b("၄⥆≈╊≌㡎㽐獒㹔㉖⁘慚絜", num) + text6);
			IL_02DE:
			throw new ArgumentException(string.Format(RecordTableEnumerator.b("Ṅ㱆祈㙊၌潎㽐㱒⅔睖⥘⥚㡜㱞Ѡݢd\u0366䥨᭪ὬnŰᙲݴ᭶x", num), text6));
			IL_054E:
			throw new ArgumentException(string.Format(RecordTableEnumerator.b("Ṅ㱆祈㙊၌潎㽐㱒⅔睖㽘㑚ㅜ㍞\u0e60ᑢd\u0366䥨᭪ὬnŰᙲݴ᭶x", num), text6));
		}
		}
	}

	// Token: 0x06005256 RID: 21078 RVA: 0x00335444 File Offset: 0x00334444
	public string ᜅ(string A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0099;
			case 2:
				if (A_0[0] != FormulaEngine.FormulaCharacter)
				{
					goto IL_009B;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0099;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 3:
				goto IL_005A;
			case 4:
				num = 2;
				continue;
			}
			if (true)
			{
			}
			if (A_0.Length > 0)
			{
				num = 4;
				continue;
			}
			break;
			IL_0099:
			A_0 = A_0.Substring(1);
			num = 3;
		}
		IL_005A:
		IL_009B:
		return this.ᜌ().ᜀ.ឥ(this.ᜀ(A_0));
	}

	// Token: 0x06005257 RID: 21079 RVA: 0x00335504 File Offset: 0x00334504
	public void ᜎ()
	{
		for (;;)
		{
			switch (0)
			{
			default:
			{
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						try
						{
							num = 14;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (this.\u1713 != null)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
								{
									string text;
									spr\u20D1 spr_u20D;
									this.\u1713(this, new sprᝩ(text, spr_u20D.ᜂ(), FormulaInfoSetAction.CalculatedValueSet));
									num = 3;
									continue;
								}
								case 2:
									num = 8;
									continue;
								case 4:
									num = 6;
									continue;
								case 5:
								{
									string text2 = text2.Substring(1);
									string text;
									this.ᜌ().ᜀ.\u173E = this.ᜎ + this.ᜅ()[text].ToString();
									spr\u20D1 spr_u20D;
									spr_u20D.ᜁ(this.ᜌ().ᜀ.\u177B(this.ᜀ(text2)));
									spr_u20D.ᜀ(this.ᜌ().ᜀ.អ(spr_u20D.ᜀ()));
									spr_u20D.ᜃ = this.ᜌ().ᜀ.ᜟ();
									num = 12;
									continue;
								}
								case 6:
									goto IL_02B1;
								case 7:
								{
									if (!enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									string text = (string)enumerator.Current;
									spr\u20D1 spr_u20D = this.ᜊ().ᜀ(text);
									string text2 = spr_u20D.ᜁ();
									num = 9;
									continue;
								}
								case 8:
								{
									string text2;
									if (text2[0] == FormulaEngine.FormulaCharacter)
									{
										num = 10;
										continue;
									}
									goto IL_00CE;
								}
								case 9:
								{
									string text2;
									if (text2.Length > 0)
									{
										num = 2;
										continue;
									}
									goto IL_00CE;
								}
								case 10:
									num = 15;
									continue;
								case 11:
									goto IL_00CE;
								case 12:
									if (this.\u1712 != null)
									{
										num = 13;
										continue;
									}
									goto IL_00CE;
								case 13:
								{
									string text;
									spr\u20D1 spr_u20D;
									this.\u1712(this, new ValueChangedEventArgs((int)this.ᜅ()[text], 1, spr_u20D.ᜂ()));
									num = 11;
									continue;
								}
								case 15:
								{
									spr\u20D1 spr_u20D;
									if (spr_u20D.ᜃ != this.ᜌ().ᜀ.ᜟ())
									{
										num = 5;
										continue;
									}
									goto IL_00CE;
								}
								}
								goto IL_00A1;
								IL_00CE:
								num = 0;
								continue;
								IL_00F0:
								num = 7;
								continue;
								IL_00A1:
								goto IL_00F0;
							}
							IL_02B1:
							goto IL_0336;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										disposable.Dispose();
										num = 2;
										continue;
									case 1:
										if (disposable != null)
										{
											if (true)
											{
											}
											num = 0;
											continue;
										}
										goto IL_0305;
									case 2:
										goto IL_0303;
									}
									break;
								}
							}
							IL_0303:
							IL_0305:;
						}
						goto IL_0306;
					case 2:
						return;
					}
					if (!this.ᜂ())
					{
						num = 2;
						continue;
					}
					IL_0306:
					this.ᜏ();
					this.ᜑ = true;
					enumerator = this.ᜊ().Keys.GetEnumerator();
					num = 0;
				}
				IL_0336:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_034C;
				}
				break;
			}
			}
		}
		return;
		IL_034C:
		if (false)
		{
		}
		this.ᜑ = false;
	}

	// Token: 0x06005258 RID: 21080 RVA: 0x00335888 File Offset: 0x00334888
	public void ᜏ()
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
		this.ᜌ().ᜀ.\u1735();
	}

	// Token: 0x06005259 RID: 21081 RVA: 0x003358D4 File Offset: 0x003348D4
	public void ᜀ(object A_0, int A_1, int A_2)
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
	}

	// Token: 0x0600525A RID: 21082 RVA: 0x00335910 File Offset: 0x00334910
	public void ᜂ(string A_0)
	{
		if (true)
		{
		}
		ArrayList arrayList;
		IEnumerator enumerator;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_01A1:
			enumerator = arrayList.GetEnumerator();
			num = 2;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 1;
				break;
			}
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				string text = this.ᜎ + this.ᜅ()[A_0].ToString();
				arrayList = this.ᜌ().ᜀ.\u171D()[text] as ArrayList;
				this.ᜏ();
				num = 4;
				continue;
			}
			case 2:
				goto IL_01B5;
			case 3:
				goto IL_0217;
			case 4:
				if (arrayList != null)
				{
					num = 3;
					continue;
				}
				return;
			}
			if (!this.ᜂ())
			{
				return;
			}
			num = 0;
		}
		IL_01B5:
		try
		{
			num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0153;
				case 2:
				{
					if (!enumerator.MoveNext())
					{
						num = 4;
						continue;
					}
					string text2 = (string)enumerator.Current;
					int num2 = text2.IndexOf('A');
					num = 3;
					continue;
				}
				case 3:
				{
					int num2;
					if (num2 > -1)
					{
						num = 6;
						continue;
					}
					break;
				}
				case 4:
					num = 0;
					continue;
				case 6:
				{
					string text2;
					int num2 = int.Parse(text2.Substring(num2 + 1));
					A_0 = this.ᜋ()[num2].ToString();
					this.ᜑ = true;
					this.ᜀ(A_0, this.ᜃ(A_0));
					this.ᜑ = false;
					num = 5;
					continue;
				}
				}
				IL_00D9:
				num = 2;
				continue;
				goto IL_00D9;
			}
			IL_0153:
			return;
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
						disposable.Dispose();
						num = 1;
						continue;
					case 1:
						goto IL_019E;
					case 2:
						if (disposable != null)
						{
							num = 0;
							continue;
						}
						goto IL_01A0;
					}
					break;
				}
			}
			IL_019E:
			IL_01A0:;
		}
		IL_0217:
		goto IL_01A1;
	}

	// Token: 0x0600525B RID: 21083 RVA: 0x00335B48 File Offset: 0x00334B48
	public void ᜇ()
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
	}

	// Token: 0x040024A5 RID: 9381
	private const string ᜀ = "{";

	// Token: 0x040024A6 RID: 9382
	private const char ᜁ = '[';

	// Token: 0x040024A7 RID: 9383
	private const char ᜂ = ']';

	// Token: 0x040024A8 RID: 9384
	private const string ᜃ = "+-*/><=^(,&";

	// Token: 0x040024A9 RID: 9385
	private const string ᜄ = "+-*/><=^),&";

	// Token: 0x040024AA RID: 9386
	private int ᜅ;

	// Token: 0x040024AB RID: 9387
	private Hashtable ᜆ;

	// Token: 0x040024AC RID: 9388
	private spr\u227A ᜇ;

	// Token: 0x040024AD RID: 9389
	private FormulaEngine ᜈ;

	// Token: 0x040024AE RID: 9390
	private Hashtable ᜉ;

	// Token: 0x040024AF RID: 9391
	private Hashtable ᜊ;

	// Token: 0x040024B0 RID: 9392
	private Hashtable ᜋ;

	// Token: 0x040024B1 RID: 9393
	private Hashtable ᜌ;

	// Token: 0x040024B2 RID: 9394
	private bool ᜍ;

	// Token: 0x040024B3 RID: 9395
	private string ᜎ;

	// Token: 0x040024B4 RID: 9396
	private bool ᜏ;

	// Token: 0x040024B5 RID: 9397
	private bool ᜐ;

	// Token: 0x040024B6 RID: 9398
	protected bool ᜑ;

	// Token: 0x040024B7 RID: 9399
	private ValueChangedEventHandler \u1712;

	// Token: 0x040024B8 RID: 9400
	private spr\u1775 \u1713;
}
