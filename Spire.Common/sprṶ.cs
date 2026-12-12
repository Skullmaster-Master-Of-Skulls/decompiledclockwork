using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using Spire.Xls;
using Spire.Xls.Conversion.Element.HeaderFooter;
using Spire.Xls.Converter;

// Token: 0x0200000D RID: 13
internal class sprṶ : spr\u1DEA
{
	// Token: 0x06000049 RID: 73 RVA: 0x00003CAC File Offset: 0x00001EAC
	private sprṶ()
	{
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00003CC0 File Offset: 0x00001EC0
	[CompilerGenerated]
	internal List<sprḧ> ᜀ()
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

	// Token: 0x0600004B RID: 75 RVA: 0x00003D04 File Offset: 0x00001F04
	[CompilerGenerated]
	private void ᜀ(List<sprḧ> A_0)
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

	// Token: 0x0600004C RID: 76 RVA: 0x00003D48 File Offset: 0x00001F48
	[CompilerGenerated]
	internal Image ᜁ()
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

	// Token: 0x0600004D RID: 77 RVA: 0x00003D8C File Offset: 0x00001F8C
	[CompilerGenerated]
	private void ᜀ(Image A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00003DD0 File Offset: 0x00001FD0
	internal static sprṶ ᜀ(string A_0, Image A_1, Dictionary<HFFieldType, string> A_2)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0032;
			case 2:
				if ((A_0 = A_0.Trim()).Length == 0)
				{
					num = 0;
					continue;
				}
				goto IL_0084;
			case 3:
				goto IL_0050;
			}
			if (!string.IsNullOrEmpty(A_0))
			{
				num = 3;
				continue;
			}
			goto IL_0032;
			IL_0050:
			if (true)
			{
			}
			num = 2;
			continue;
			IL_0032:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			default:
				goto IL_0048;
			}
		}
		IL_0048:
		if (false)
		{
		}
		return null;
		IL_0084:
		sprṶ sprṶ = sprṶ.ᜀ.ᜀ(A_0, A_2);
		sprṶ.ᜀ(A_1);
		return sprṶ;
	}

	// Token: 0x0400001F RID: 31
	[CompilerGenerated]
	private List<sprḧ> ᜀ;

	// Token: 0x04000020 RID: 32
	[CompilerGenerated]
	private Image ᜁ;

	// Token: 0x0200000E RID: 14
	private class ᜀ
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00003E74 File Offset: 0x00002074
		private ᜀ(string A_0, Dictionary<HFFieldType, string> A_1)
		{
			this.ᜁ = A_0;
			this.ᜂ = A_1;
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003E98 File Offset: 0x00002098
		private List<sprḧ> ᜁ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.ᜅ = new List<sprḧ>();
					this.ᜄ = new spr\u1F7F();
					this.ᜃ = new StringBuilder();
					int num = 0;
					int num2 = this.ᜁ.Length - 1;
					int num3 = 21;
					for (;;)
					{
						char c;
						int num5;
						int num6;
						switch (num3)
						{
						case 0:
							num3 = 22;
							continue;
						case 1:
						{
							int num4;
							if (num4 != -1)
							{
								num3 = 52;
								continue;
							}
							goto IL_0572;
						}
						case 2:
							this.ᜀ(c);
							num++;
							num3 = 12;
							continue;
						case 3:
							if (true)
							{
							}
							goto IL_0860;
						case 4:
						{
							if (num >= num2)
							{
								num3 = 43;
								continue;
							}
							char c2 = this.ᜁ[num++];
							c = this.ᜁ[num];
							num3 = 41;
							continue;
						}
						case 5:
						{
							string text = this.ᜁ.Substring(num, num5 - num);
							this.ᜄ.ᜁ(text);
							int num4 = text.LastIndexOf(',');
							num3 = 1;
							continue;
						}
						case 6:
						{
							num++;
							char c3 = c;
							num3 = 28;
							continue;
						}
						case 7:
							num = this.ᜁ.Length;
							num3 = 16;
							continue;
						case 8:
							goto IL_0860;
						case 9:
							goto IL_0860;
						case 10:
							goto IL_0860;
						case 11:
							goto IL_0860;
						case 12:
							goto IL_0860;
						case 13:
							goto IL_0860;
						case 14:
							this.ᜄ.ᜀ((this.ᜄ.ᜅ() == FontUnderlineType.Single) ? FontUnderlineType.None : FontUnderlineType.Single);
							num3 = 13;
							continue;
						case 15:
							goto IL_0860;
						case 16:
							goto IL_0860;
						case 17:
							goto IL_0860;
						case 18:
							goto IL_0860;
						case 19:
							num3 = 35;
							continue;
						case 20:
							if (c >= '0')
							{
								num3 = 0;
								continue;
							}
							goto IL_080C;
						case 21:
							goto IL_0860;
						case 22:
							if (c <= '9')
							{
								num3 = 49;
								continue;
							}
							goto IL_080C;
						case 23:
						{
							char c4 = this.ᜁ[num];
							num3 = 53;
							continue;
						}
						case 24:
						{
							char c3;
							switch (c3)
							{
							case 'A':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.SheetName);
								num3 = 10;
								continue;
							case 'B':
								this.ᜀ(true);
								this.ᜄ.ᜀ(this.ᜄ.ᜂ() ^ FontStyle.Bold);
								num3 = 29;
								continue;
							case 'C':
							case 'H':
							case 'J':
							case 'L':
							case 'M':
							case 'O':
							case 'Q':
							case 'R':
							case 'V':
							case 'W':
								goto IL_0714;
							case 'D':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.Date);
								num3 = 31;
								continue;
							case 'E':
								this.ᜀ(true);
								num3 = 26;
								continue;
							case 'F':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.FileName);
								num3 = 18;
								continue;
							case 'G':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.NumberOfPages);
								num3 = 48;
								continue;
							case 'I':
								this.ᜀ(true);
								this.ᜄ.ᜀ(this.ᜄ.ᜂ() ^ FontStyle.Italic);
								num3 = 11;
								continue;
							case 'K':
								this.ᜀ(true);
								num3 = 50;
								continue;
							case 'N':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.NumberOfPages);
								num3 = 15;
								continue;
							case 'P':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.PageNumber);
								num3 = 36;
								continue;
							case 'S':
								this.ᜀ(true);
								this.ᜄ.ᜀ(this.ᜄ.ᜂ() ^ FontStyle.Strikeout);
								num3 = 30;
								continue;
							case 'T':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.Time);
								num3 = 44;
								continue;
							case 'U':
								this.ᜀ(true);
								num3 = 14;
								continue;
							case 'X':
								this.ᜀ(true);
								this.ᜄ.ᜂ(false);
								this.ᜄ.ᜀ(!this.ᜄ.ᜃ());
								num3 = 27;
								continue;
							case 'Y':
								this.ᜀ(true);
								this.ᜄ.ᜀ(false);
								this.ᜄ.ᜂ(!this.ᜄ.ᜇ());
								num3 = 3;
								continue;
							case 'Z':
								this.ᜀ(true);
								this.ᜀ(HFFieldType.FilePath);
								num3 = 45;
								continue;
							default:
								num3 = 19;
								continue;
							}
							break;
						}
						case 25:
						{
							char c4;
							if (c4 <= '9')
							{
								num3 = 46;
								continue;
							}
							goto IL_07E9;
						}
						case 26:
							this.ᜄ.ᜀ((this.ᜄ.ᜅ() == FontUnderlineType.Double) ? FontUnderlineType.None : FontUnderlineType.Double);
							num3 = 51;
							continue;
						case 27:
							goto IL_0860;
						case 28:
						{
							char c3;
							if (c3 != '"')
							{
								num3 = 34;
								continue;
							}
							this.ᜀ(true);
							num5 = this.ᜁ.IndexOf('"', num);
							num3 = 47;
							continue;
						}
						case 29:
							goto IL_0860;
						case 30:
							goto IL_0860;
						case 31:
							goto IL_0860;
						case 32:
							num3 = 25;
							continue;
						case 33:
							goto IL_0860;
						case 34:
							num3 = 24;
							continue;
						case 35:
							goto IL_0714;
						case 36:
							goto IL_0860;
						case 37:
							if (num < num2)
							{
								num3 = 23;
								continue;
							}
							goto IL_07E9;
						case 38:
							try
							{
								num3 = 5;
								for (;;)
								{
									string text;
									KeyValuePair<FontStyle, string> keyValuePair;
									switch (num3)
									{
									case 0:
										goto IL_050F;
									case 1:
									{
										Dictionary<FontStyle, string>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num3 = 3;
											continue;
										}
										keyValuePair = enumerator.Current;
										num3 = 6;
										continue;
									}
									case 2:
										goto IL_0562;
									case 3:
										goto IL_0556;
									case 4:
										goto IL_0556;
									case 6:
										if (text.EndsWith(keyValuePair.Value))
										{
											num3 = 0;
											continue;
										}
										goto IL_04C2;
									}
									goto IL_04A4;
									IL_04C2:
									num3 = 1;
									continue;
									IL_04A4:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										IL_050F:
										this.ᜄ.ᜀ(keyValuePair.Key);
										this.ᜄ.ᜁ(text.Substring(0, text.Length - keyValuePair.Value.Length));
										num3 = 4;
										continue;
									default:
										if (false)
										{
										}
										goto IL_04C2;
									}
									IL_0556:
									num3 = 2;
								}
								IL_0562:;
							}
							finally
							{
								Dictionary<FontStyle, string>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_0572;
						case 39:
							goto IL_0860;
						case 40:
							if (c != '&')
							{
								num3 = 2;
								continue;
							}
							goto IL_0860;
						case 41:
						{
							char c2;
							if (c2 == '&')
							{
								num3 = 6;
								continue;
							}
							this.ᜀ(c2);
							num3 = 40;
							continue;
						}
						case 42:
							goto IL_07E9;
						case 43:
							goto IL_087F;
						case 44:
							goto IL_0860;
						case 45:
							goto IL_0860;
						case 46:
						{
							char c4;
							num6 = num6 * 10 + (int)c4 - 48;
							num++;
							num3 = 42;
							continue;
						}
						case 47:
							if (num5 != -1)
							{
								num3 = 5;
								continue;
							}
							num = num2;
							num3 = 8;
							continue;
						case 48:
							goto IL_0860;
						case 49:
							num6 = (int)(c - '0');
							num3 = 37;
							continue;
						case 50:
							if (num + 6 > this.ᜁ.Length)
							{
								num3 = 7;
								continue;
							}
							this.ᜄ.ᜀ(this.ᜁ.Substring(num, 6));
							num3 = 17;
							continue;
						case 51:
							goto IL_0860;
						case 52:
						{
							Dictionary<FontStyle, string>.Enumerator enumerator = sprṶ.ᜀ.ᜀ.GetEnumerator();
							num3 = 38;
							continue;
						}
						case 53:
						{
							char c4;
							if (c4 >= '0')
							{
								num3 = 32;
								continue;
							}
							goto IL_07E9;
						}
						}
						break;
						IL_0572:
						num = num5 + 1;
						num3 = 39;
						continue;
						IL_0714:
						num3 = 20;
						continue;
						IL_07E9:
						this.ᜀ(true);
						this.ᜄ.ᜀ((float)num6);
						num3 = 33;
						continue;
						IL_080C:
						this.ᜀ(c);
						num3 = 9;
						continue;
						IL_0860:
						num3 = 4;
					}
				}
				IL_087F:
				this.ᜀ(false);
				return this.ᜅ;
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00004744 File Offset: 0x00002944
		private void ᜀ(bool A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					List<sprḧ> list = this.ᜅ;
					sprᴘ sprᴘ = new sprᴘ();
					sprᴘ.ᜀ(A_0 ? this.ᜄ.ᜀ() : this.ᜄ);
					sprᴘ.ᜀ(HFFieldType.Text);
					sprᴘ.ᜀ(this.ᜃ.ToString());
					list.Add(sprᴘ);
					num = 2;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0043;
					default:
						goto IL_00C0;
					}
					break;
				case 3:
					if (true)
					{
					}
					goto IL_0043;
				}
				if (this.ᜃ.Length > 0)
				{
					num = 3;
					continue;
				}
				goto IL_00C8;
				IL_0043:
				num = 0;
			}
			IL_00C0:
			if (false)
			{
			}
			IL_00C8:
			this.ᜃ.Length = 0;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00004828 File Offset: 0x00002A28
		private void ᜀ(char A_0)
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
			this.ᜃ.Append(A_0);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004870 File Offset: 0x00002A70
		private void ᜀ(HFFieldType A_0)
		{
			sprᴘ sprᴘ2;
			for (;;)
			{
				sprᴘ sprᴘ = new sprᴘ();
				sprᴘ.ᜀ(this.ᜄ.ᜀ());
				sprᴘ.ᜀ(A_0);
				sprᴘ2 = sprᴘ;
				int num = 3;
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
							num = 2;
							continue;
						}
						break;
					case 1:
						sprᴘ2.ᜀ(this.ᜂ[A_0]);
						num = 4;
						continue;
					case 2:
						if (this.ᜂ.ContainsKey(A_0))
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_00C6;
					case 3:
						if (this.ᜂ != null)
						{
							num = 0;
							continue;
						}
						goto IL_00C6;
					case 4:
						goto IL_007A;
					}
					break;
				}
			}
			IL_007A:
			IL_00C6:
			this.ᜅ.Add(sprᴘ2);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00004950 File Offset: 0x00002B50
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
			this.ᜅ.Add(new spr\u21FE());
		}

		// Token: 0x06000055 RID: 85 RVA: 0x0000499C File Offset: 0x00002B9C
		internal static sprṶ ᜀ(string A_0, Dictionary<HFFieldType, string> A_1)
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
			sprṶ.ᜀ ᜀ = new sprṶ.ᜀ(A_0, A_1);
			ᜀ.ᜁ();
			sprṶ sprṶ = new sprṶ();
			sprṶ.ᜀ(ᜀ.ᜁ());
			return sprṶ;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x000049FC File Offset: 0x00002BFC
		// Note: this type is marked as 'beforefieldinit'.
		static ᜀ()
		{
			int num = 6;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			sprṶ.ᜀ.ᜀ = new Dictionary<FontStyle, string>
			{
				{
					FontStyle.Regular,
					SheetFinishedEventHandler.b("醼\uedbe꓀꓂냄ꯆ\ua8c8맊", num)
				},
				{
					FontStyle.Italic,
					SheetFinishedEventHandler.b("醼\uf6be뗀ꋂ꧄껆\uaac8", num)
				},
				{
					FontStyle.Bold,
					SheetFinishedEventHandler.b("醼ﶾ껀꿂ꇄ", num)
				},
				{
					FontStyle.Bold | FontStyle.Italic,
					SheetFinishedEventHandler.b("醼ﶾ껀꿂ꇄ\ue7c6胈뿊곌ꏎ룐냒", num)
				}
			};
		}

		// Token: 0x04000021 RID: 33
		private static Dictionary<FontStyle, string> ᜀ;

		// Token: 0x04000022 RID: 34
		private string ᜁ;

		// Token: 0x04000023 RID: 35
		private Dictionary<HFFieldType, string> ᜂ;

		// Token: 0x04000024 RID: 36
		private StringBuilder ᜃ;

		// Token: 0x04000025 RID: 37
		private spr\u1F7F ᜄ;

		// Token: 0x04000026 RID: 38
		private List<sprḧ> ᜅ;
	}
}
