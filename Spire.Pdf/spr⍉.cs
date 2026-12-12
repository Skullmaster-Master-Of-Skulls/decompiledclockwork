using System;
using System.Collections;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;

// Token: 0x0200098E RID: 2446
internal class spr\u2349
{
	// Token: 0x06004B52 RID: 19282 RVA: 0x003C1B58 File Offset: 0x003C0B58
	public ArrayList ᜀ(spr\u20DC A_0)
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜀ = new ArrayList();
				sprᢲ[] array = A_0.ᜀ();
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AF;
					case 1:
					{
						sprᢲ sprᢲ;
						if (sprᢲ is spr\u2444)
						{
							num2 = 9;
							continue;
						}
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					case 2:
					{
						sprᢲ sprᢲ;
						if (sprᢲ is spr\u239A)
						{
							num2 = 8;
							continue;
						}
						goto IL_004E;
					}
					case 3:
						goto IL_004E;
					case 4:
					{
						if (num >= array.Length)
						{
							num2 = 6;
							continue;
						}
						sprᢲ sprᢲ = array[num];
						num2 = 1;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							goto IL_004E;
						}
						break;
					case 6:
						goto IL_00CB;
					case 7:
						goto IL_00AF;
					case 8:
						this.ᜀ();
						num2 = 3;
						continue;
					case 9:
					{
						sprᢲ sprᢲ;
						this.ᜀ((spr\u2444)sprᢲ);
						num2 = 5;
						continue;
					}
					}
					break;
					IL_004E:
					num++;
					num2 = 0;
					continue;
					IL_00AF:
					num2 = 4;
				}
			}
		}
		IL_00CB:
		return this.ᜀ;
	}

	// Token: 0x06004B53 RID: 19283 RVA: 0x003C1C88 File Offset: 0x003C0C88
	private void ᜀ()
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
		this.ᜀ.Add(new spr\u2534());
	}

	// Token: 0x06004B54 RID: 19284 RVA: 0x003C1CD4 File Offset: 0x003C0CD4
	private void ᜀ(spr\u2444 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				sprᱟ sprᱟ = null;
				int num = 1;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						sprᱟ = (sprᱟ)this.ᜀ[this.ᜀ.Count - 1];
						num = 3;
						continue;
					case 1:
						if (this.ᜀ.Count > 0)
						{
							num = 0;
							continue;
						}
						goto IL_017A;
					case 2:
						goto IL_005B;
						try
						{
							for (;;)
							{
								IL_005B:
								num = 3;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_00D5;
									case 1:
										goto IL_012D;
									case 2:
									{
										spr\u207C spr_u207C;
										if (this.ᜀ(spr_u207C, sprᱟ))
										{
											num = 5;
											continue;
										}
										goto IL_00D5;
									}
									case 5:
									{
										spr\u207C spr_u207C;
										sprᱟ = this.ᜀ(spr_u207C);
										num = 0;
										continue;
									}
									case 6:
										num = 1;
										continue;
									case 7:
									{
										if (!enumerator.MoveNext())
										{
											num = 6;
											continue;
										}
										spr\u207C spr_u207C = (spr\u207C)enumerator.Current;
										num = 2;
										continue;
									}
									}
									IL_00B9:
									num = 7;
									continue;
									goto IL_00B9;
									IL_00D5:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_005B;
									default:
									{
										if (false)
										{
										}
										spr\u207C spr_u207C;
										((sprẾ)sprᱟ).ᜀ(spr_u207C);
										num = 4;
										break;
									}
									}
								}
							}
							IL_012D:
							return;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_0179;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0177;
									}
									break;
								}
							}
							IL_0177:
							IL_0179:;
						}
						goto IL_017A;
					case 3:
						goto IL_017A;
					}
					break;
					IL_017A:
					ArrayList arrayList = spr\u25FE.ᜂ(A_0);
					enumerator = arrayList.GetEnumerator();
					num = 2;
				}
			}
			return;
		}
	}

	// Token: 0x06004B55 RID: 19285 RVA: 0x003C1EC0 File Offset: 0x003C0EC0
	private bool ᜀ(spr\u207C A_0, sprᱟ A_1)
	{
		int num = 6;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (A_0.ᜂ() != TextTokenType.Space)
				{
					num = 8;
					continue;
				}
				return false;
			case 1:
				if (A_0.ᜂ() != TextTokenType.Word)
				{
					num = 4;
					continue;
				}
				goto IL_0050;
			case 2:
				num = 0;
				continue;
			case 3:
				goto IL_00B9;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B9;
				default:
					goto IL_009C;
				}
				break;
			case 5:
				if (A_1.ᜇ() == BasicLayoutSpanType.Space)
				{
					num = 2;
					continue;
				}
				return false;
			case 7:
				return true;
			case 8:
				return true;
			case 9:
				num = 1;
				continue;
			case 10:
				return true;
			case 11:
				if (A_1.ᜇ() == BasicLayoutSpanType.Word)
				{
					num = 9;
					continue;
				}
				goto IL_0050;
			}
			if (A_1 == null)
			{
				num = 10;
				continue;
			}
			num = 3;
			continue;
			IL_0050:
			num = 5;
			continue;
			IL_00B9:
			if (A_1.ᜇ() == BasicLayoutSpanType.BreakLine)
			{
				num = 7;
			}
			else
			{
				if (true)
				{
				}
				num = 11;
			}
		}
		return true;
		IL_009C:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x06004B56 RID: 19286 RVA: 0x003C1FF4 File Offset: 0x003C0FF4
	private sprẾ ᜀ(spr\u207C A_0)
	{
		sprẾ sprẾ;
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00AC:
			sprẾ = new spr\u23CD();
			num = 2;
			break;
		default:
			if (false)
			{
			}
			goto IL_003C;
		}
		TextTokenType textTokenType;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				switch (textTokenType)
				{
				case TextTokenType.Word:
					goto IL_00AC;
				case TextTokenType.Space:
					sprẾ = new sprᶌ();
					num = 1;
					continue;
				case TextTokenType.SpecialSymbols:
					sprẾ = new sprᶌ();
					num = 5;
					continue;
				default:
					num = 4;
					continue;
				}
				break;
			case 1:
				goto IL_008F;
			case 2:
				goto IL_00BD;
			case 3:
				goto IL_00A4;
			case 4:
				num = 3;
				continue;
			case 5:
				goto IL_007F;
			}
			goto IL_003C;
		}
		IL_007F:
		goto IL_00BF;
		IL_008F:
		if (true)
		{
		}
		goto IL_00BF;
		IL_00A4:
		throw new ArgumentOutOfRangeException();
		IL_00BD:
		IL_00BF:
		this.ᜀ.Add(sprẾ);
		return sprẾ;
		IL_003C:
		textTokenType = A_0.ᜂ();
		num = 0;
		goto IL_001E;
	}

	// Token: 0x040035C0 RID: 13760
	private ArrayList ᜀ;
}
