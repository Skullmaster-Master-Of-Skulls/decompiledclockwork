using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x0200077E RID: 1918
internal abstract class spr\u1AAE
{
	// Token: 0x060039E4 RID: 14820 RVA: 0x002EF418 File Offset: 0x002EE418
	protected spr\u1AAE(string A_0, sprά A_1)
	{
		int num = 1;
		this.ᜀ = new Hashtable();
		this.ᜁ = new StringBuilder();
		this.ᜂ = new Hashtable();
		this.ᜃ = new spr\u177C();
		this.ᜄ = new Hashtable();
		this.ᜆ = new Hashtable();
		this.ᜊ = new spr\u204A();
		base..ctor();
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("ࡾ\ue080\uf182\ueb84\uee86\ue788\uec8a캌\uee8e\ufd90ﾒ\uf794\uf696滛\uf09a", num));
		}
		this.ᜇ = A_0;
		this.ᜈ = A_1;
		this.ᜅ = new spr\u1AE0(100, A_1, WarningSourceCore.Xps);
	}

	// Token: 0x060039E5 RID: 14821 RVA: 0x002EF4B8 File Offset: 0x002EE4B8
	internal spr\u204A ᜄ()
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

	// Token: 0x060039E6 RID: 14822 RVA: 0x002EF4FC File Offset: 0x002EE4FC
	internal void ᜀ(spr\u204A A_0)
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
		this.ᜊ = A_0;
	}

	// Token: 0x060039E7 RID: 14823 RVA: 0x002EF540 File Offset: 0x002EE540
	internal spr\u177C ᜆ()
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
		return this.ᜃ;
	}

	// Token: 0x060039E8 RID: 14824 RVA: 0x002EF584 File Offset: 0x002EE584
	internal spr\u1AE0 ᜇ()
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

	// Token: 0x060039E9 RID: 14825 RVA: 0x002EF5C8 File Offset: 0x002EE5C8
	protected Hashtable ᜅ()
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

	// Token: 0x060039EA RID: 14826 RVA: 0x002EF60C File Offset: 0x002EE60C
	internal virtual string ᜀ(spr\u24A2 A_0)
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
		return this.ᜁ(A_0);
	}

	// Token: 0x060039EB RID: 14827 RVA: 0x002EF650 File Offset: 0x002EE650
	internal virtual spr\u235B ᜀ(byte[] A_0, sprᢕ A_1)
	{
		spr\u235B spr_u235B;
		for (;;)
		{
			A_0 = this.ᜁ(A_0);
			int num = sprᢕ.ᜀ(A_0, A_1);
			spr_u235B = (spr\u235B)this.ᜆ[num];
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr_u235B == null)
					{
						num2 = 1;
						continue;
					}
					return spr_u235B;
				case 1:
					for (;;)
					{
						A_0 = this.ᜅ.ᜀ(A_0, A_1);
						spr_u235B = new spr\u235B(this.ᜀ(A_0), spr\u2075.\u171A(A_0), A_0);
						this.ᜆ[num] = spr_u235B;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00AE;
						}
					}
					IL_00AE:
					if (false)
					{
					}
					num2 = 2;
					continue;
				case 2:
					return spr_u235B;
				}
				break;
			}
		}
		return spr_u235B;
	}

	// Token: 0x060039EC RID: 14828 RVA: 0x002EF720 File Offset: 0x002EE720
	internal virtual void ᜁ()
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

	// Token: 0x060039ED RID: 14829 RVA: 0x002EF75C File Offset: 0x002EE75C
	internal string ᜁ(string A_0)
	{
		int num = 16;
		string text = (string)this.ᜀ[A_0];
		if (text != null)
		{
			if (true)
			{
			}
		}
		else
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
				text = string.Format(PdfNamedAction.b("\uec8dﾏ\ufd91ﾓﮕ聯\ue899\uf79b솝\udb9f銡\ud9a3", num), this.ᜉ++);
				this.ᜀ[A_0] = text;
				return text;
			}
		}
		return text;
	}

	// Token: 0x060039EE RID: 14830 RVA: 0x002EF7F4 File Offset: 0x002EE7F4
	internal string ᜀ(spr\u24A2 A_0, string A_1)
	{
		switch (0)
		{
		default:
		{
			spr\u1BA2 spr_u1BA = this.ᜂ(A_0);
			this.ᜁ.Length = 0;
			IEnumerator enumerator = new spr\u2333(A_1).ᜂ();
			try
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00F1;
					case 3:
					{
						int num2;
						if (spr_u1BA.ᜁ(num2) >= 0)
						{
							num = 5;
							continue;
						}
						break;
					}
					case 4:
						num = 0;
						continue;
					case 5:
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
							int num2;
							this.ᜁ.Append(sprᝅ.ᜂ(num2));
							num = 2;
							continue;
						}
						}
						break;
					case 6:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						int num2 = (int)enumerator.Current;
						num = 3;
						continue;
					}
					}
					IL_00A6:
					num = 6;
					continue;
					goto IL_00A6;
				}
				IL_00F1:;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							disposable.Dispose();
							num = 1;
							continue;
						case 1:
							goto IL_0135;
						case 2:
							if (disposable != null)
							{
								num = 0;
								continue;
							}
							goto IL_0137;
						}
						break;
					}
				}
				IL_0135:
				IL_0137:;
			}
			if (true)
			{
			}
			return this.ᜁ.ToString();
		}
		}
	}

	// Token: 0x060039EF RID: 14831 RVA: 0x002EF968 File Offset: 0x002EE968
	internal string ᜁ(spr\u24A2 A_0, string A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			StringBuilder stringBuilder;
			for (;;)
			{
				spr\u1BA2 spr_u1BA = this.ᜂ(A_0);
				stringBuilder = new StringBuilder();
				bool flag = false;
				IEnumerator enumerator = new spr\u2333(A_1).ᜂ();
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						stringBuilder.Length--;
						num2 = 2;
						continue;
					case 1:
						goto IL_008A;
					case 2:
						goto IL_0072;
					case 3:
						goto IL_00AF;
						try
						{
							for (;;)
							{
								IL_00AF:
								num2 = 6;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01AE;
									case 1:
										num2 = 0;
										continue;
									case 3:
									{
										if (!enumerator.MoveNext())
										{
											num2 = 1;
											continue;
										}
										int num3 = (int)enumerator.Current;
										num2 = 4;
										continue;
									}
									case 4:
									{
										int num3;
										if (sprᝅ.ᜀ(num3))
										{
											num2 = 7;
											continue;
										}
										goto IL_0160;
									}
									case 5:
										goto IL_0160;
									case 7:
									{
										int num3;
										stringBuilder.AppendFormat(PdfNamedAction.b("\ua980놂뾄뚆ꂈ\uf08a붌\uf28e", num), spr_u1BA.ᜁ(num3));
										flag = true;
										num2 = 5;
										continue;
									}
									}
									IL_00E3:
									num2 = 3;
									continue;
									goto IL_00E3;
									IL_0160:
									stringBuilder.Append(PdfNamedAction.b("몀", num));
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00AF;
									default:
										if (false)
										{
										}
										num2 = 2;
										break;
									}
								}
							}
							IL_01AE:
							goto IL_008F;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_01F9;
									case 1:
										if (disposable != null)
										{
											num2 = 2;
											continue;
										}
										goto IL_01FB;
									case 2:
										disposable.Dispose();
										num2 = 0;
										continue;
									}
									break;
								}
							}
							IL_01F9:
							IL_01FB:;
						}
						goto IL_01FC;
						IL_008F:
						num2 = 4;
						continue;
					case 4:
						if (stringBuilder.Length > 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0072;
					case 5:
						if (!flag)
						{
							num2 = 1;
							continue;
						}
						goto IL_0221;
					}
					break;
					IL_0072:
					num2 = 5;
				}
			}
			IL_008A:
			IL_01FC:
			return "";
			IL_0221:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x060039F0 RID: 14832 RVA: 0x002EFBB8 File Offset: 0x002EEBB8
	internal void ᜀ(WarningTypeCore A_0, string A_1)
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
		this.ᜈ.ᜀ(A_0, WarningSourceCore.Xps, A_1);
	}

	// Token: 0x060039F1 RID: 14833 RVA: 0x002EFC04 File Offset: 0x002EEC04
	private byte[] ᜁ(byte[] A_0)
	{
		byte[] array;
		for (;;)
		{
			IL_001E:
			int hashCode = A_0.GetHashCode();
			array = (byte[])this.ᜄ[hashCode];
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					array = this.ᜅ.ᜄ(A_0);
					this.ᜄ[hashCode] = array;
					num = 2;
					continue;
				case 1:
					if (array == null)
					{
						num = 0;
						continue;
					}
					goto IL_0082;
				case 2:
					goto IL_0080;
				}
				goto IL_001E;
			}
			IL_0082:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_0098;
			}
			IL_0080:
			goto IL_0082;
		}
		IL_0098:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x060039F2 RID: 14834 RVA: 0x002EFCB0 File Offset: 0x002EECB0
	private spr\u1BA2 ᜂ(spr\u24A2 A_0)
	{
		spr\u1BA2 spr_u1BA;
		for (;;)
		{
			IL_001E:
			string text = this.ᜁ(A_0);
			spr_u1BA = (spr\u1BA2)this.ᜃ[text];
			if (true)
			{
			}
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u1BA = A_0.ᜃ(false);
					this.ᜃ[text] = spr_u1BA;
					num = 1;
					continue;
				case 1:
					goto IL_0072;
				case 2:
					if (spr_u1BA == null)
					{
						num = 0;
						continue;
					}
					goto IL_0074;
				}
				goto IL_001E;
			}
			IL_0074:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			default:
				goto IL_008A;
			}
			IL_0072:
			goto IL_0074;
		}
		IL_008A:
		if (false)
		{
		}
		return spr_u1BA;
	}

	// Token: 0x060039F3 RID: 14835 RVA: 0x002EFD50 File Offset: 0x002EED50
	private string ᜀ(byte[] A_0)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		FileFormat fileFormat = spr\u2075.\u171B(A_0);
		string text = string.Format(PdfNamedAction.b("\uec84\uea86\ue888\uec8a\ue88c\uf48eꆐ\uee92뮔\uec96ꢘ\ue69a", num), this.ᜀ(), spr\u17D1.ᜁ(fileFormat));
		return this.ᜀ(text);
	}

	// Token: 0x060039F4 RID: 14836 RVA: 0x002EFDC8 File Offset: 0x002EEDC8
	private string ᜁ(spr\u24A2 A_0)
	{
		int num = 5;
		string text;
		for (;;)
		{
			IL_0009:
			if (true)
			{
			}
			switch (0)
			{
			default:
				for (;;)
				{
					text = (string)this.ᜂ[A_0.\u171D()];
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (text != null)
							{
								return text;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 1:
						{
							string text2 = sprᜅ.ᜀ(new object[]
							{
								A_0.\u171D(),
								A_0.ᜟ()
							}).ToString(PdfNamedAction.b("잂", num));
							text = this.ᜀ(string.Format(PdfNamedAction.b("\uf882떄惘ꞈ\uf08a벌\uf28e", num), text2, PdfNamedAction.b("\uec82\ue184\uf386ﶈ\ued8a", num)));
							this.ᜂ.Add(A_0.\u171D(), text);
							num2 = 2;
							continue;
						}
						case 2:
							return text;
						}
						break;
					}
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x060039F5 RID: 14837 RVA: 0x002EFEE8 File Offset: 0x002EEEE8
	private string ᜀ(string A_0)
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
		return spr\u1A74.ᜁ(this.ᜇ, A_0);
	}

	// Token: 0x060039F6 RID: 14838 RVA: 0x002EFF30 File Offset: 0x002EEF30
	private int ᜀ()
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
		return ++this.ᜋ;
	}

	// Token: 0x04002AE4 RID: 10980
	private readonly Hashtable ᜀ;

	// Token: 0x04002AE5 RID: 10981
	private readonly StringBuilder ᜁ;

	// Token: 0x04002AE6 RID: 10982
	private readonly Hashtable ᜂ;

	// Token: 0x04002AE7 RID: 10983
	private readonly spr\u177C ᜃ;

	// Token: 0x04002AE8 RID: 10984
	private readonly Hashtable ᜄ;

	// Token: 0x04002AE9 RID: 10985
	private readonly spr\u1AE0 ᜅ;

	// Token: 0x04002AEA RID: 10986
	private readonly Hashtable ᜆ;

	// Token: 0x04002AEB RID: 10987
	private readonly string ᜇ;

	// Token: 0x04002AEC RID: 10988
	private readonly sprά ᜈ;

	// Token: 0x04002AED RID: 10989
	private int ᜉ;

	// Token: 0x04002AEE RID: 10990
	private spr\u204A ᜊ;

	// Token: 0x04002AEF RID: 10991
	private int ᜋ;
}
