using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields;

// Token: 0x02000391 RID: 913
internal class spr\u208E : spr\u17BA
{
	// Token: 0x06003398 RID: 13208 RVA: 0x002F5BC8 File Offset: 0x002F4BC8
	public spr\u208E(spr\u1C7D A_0, string A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
	}

	// Token: 0x06003399 RID: 13209 RVA: 0x002F5BEC File Offset: 0x002F4BEC
	public spr\u208E(spr\u1C7D A_0, sprᜫ A_1, bool A_2)
	{
		string text = string.Empty;
		text = (A_0 as TextRange).TextToSplit;
		this.ᜀ = A_0;
		string text2 = (A_2 ? text.Substring(0, A_1.ᜂ()) : text.Substring(A_1.ᜁ()));
		this.ᜁ = text2;
	}

	// Token: 0x0600339A RID: 13210 RVA: 0x002F5C44 File Offset: 0x002F4C44
	public string ᜃ()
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

	// Token: 0x0600339B RID: 13211 RVA: 0x002F5C88 File Offset: 0x002F4C88
	public void ᜀ(string A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x0600339C RID: 13212 RVA: 0x002F5CCC File Offset: 0x002F4CCC
	public spr\u1C7D ᜂ()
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
		return this.ᜀ;
	}

	// Token: 0x0600339D RID: 13213 RVA: 0x002F5D10 File Offset: 0x002F4D10
	public string ᜀ()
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
		return this.ᜃ();
	}

	// Token: 0x0600339E RID: 13214 RVA: 0x002F5D54 File Offset: 0x002F4D54
	public spr\u1D30 ᜁ()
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
		return this.ᜀ.ᜀ();
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x002F5D9C File Offset: 0x002F4D9C
	public void ᜀ(spr\u19E0 A_0, sprᦰ A_1)
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00DE;
			case 1:
				num = 2;
				continue;
			case 2:
				if (this.ᜃ() != string.Empty)
				{
					num = 0;
					continue;
				}
				goto IL_0100;
			case 3:
				num = 5;
				continue;
			case 5:
				if (this.ᜃ() != null)
				{
					goto IL_00F3;
				}
				goto IL_0100;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00F3:
				num = 1;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (!(this.ᜀ is Field))
				{
					goto IL_0100;
				}
				num = 3;
				break;
			}
		}
		IL_00DE:
		string text = (this.ᜀ as Field).Text;
		(this.ᜀ as Field).Text = this.ᜃ();
		this.ᜀ.ᜀ(A_0, A_1);
		(this.ᜀ as Field).Text = text;
		return;
		IL_0100:
		this.ᜀ.ᜀ(A_0, A_1, this.ᜃ());
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x002F5EBC File Offset: 0x002F4EBC
	public spr\u17BA[] ᜀ(spr\u19E0 A_0, SizeF A_1, float A_2, float A_3)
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
		return spr\u208E.ᜀ(A_0, (double)A_1.Width, this.ᜀ, this.ᜃ(), A_2, A_3);
	}

	// Token: 0x060033A1 RID: 13217 RVA: 0x002F5F14 File Offset: 0x002F4F14
	public SizeF ᜀ(spr\u19E0 A_0)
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
		return this.ᜀ.ᜀ(A_0, this.ᜀ());
	}

	// Token: 0x060033A2 RID: 13218 RVA: 0x002F5F64 File Offset: 0x002F4F64
	public static spr\u17BA[] ᜀ(spr\u19E0 A_0, double A_1, spr\u1C7D A_2, string A_3, float A_4, float A_5)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			string text;
			spr\u17BA[] array;
			for (;;)
			{
				StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
				stringFormat.Alignment = StringAlignment.Near;
				stringFormat.LineAlignment = StringAlignment.Near;
				stringFormat.Trimming = StringTrimming.Word;
				stringFormat.FormatFlags = StringFormatFlags.FitBlackBox | StringFormatFlags.NoClip;
				int num2 = 35;
				for (;;)
				{
					spr\u200A spr_u200A;
					int num3;
					bool flag;
					Font font;
					bool flag2;
					string text2;
					string text3;
					bool flag3;
					switch (num2)
					{
					case 0:
						goto IL_0365;
					case 1:
						num2 = 11;
						continue;
					case 2:
						if (!(A_2 is Field))
						{
							num2 = 14;
							continue;
						}
						num2 = 15;
						continue;
					case 3:
						if (!(A_2 is Field))
						{
							num2 = 51;
							continue;
						}
						num2 = 20;
						continue;
					case 4:
						if (spr_u200A.ᜀ[num3].ᜀ == ClipboardData.b("啴", num))
						{
							num2 = 22;
							continue;
						}
						text = text + ClipboardData.b("罴", num) + spr_u200A.ᜀ[num3].ᜀ;
						num2 = 31;
						continue;
					case 5:
						goto IL_070F;
					case 6:
						num2 = 19;
						continue;
					case 7:
						if (spr_u200A.ᜀ.Length > 1)
						{
							num2 = 12;
							continue;
						}
						goto IL_0254;
					case 8:
						goto IL_0518;
					case 9:
						if (spr_u200A.ᜀ.Length > 0)
						{
							num2 = 40;
							continue;
						}
						num2 = 43;
						continue;
					case 10:
						if (true)
						{
						}
						num2 = 7;
						continue;
					case 11:
						if (A_2.ᜆ() != string.Empty)
						{
							num2 = 26;
							continue;
						}
						goto IL_0799;
					case 12:
						num3 = 1;
						num2 = 42;
						continue;
					case 13:
						goto IL_0365;
					case 14:
						num2 = 53;
						continue;
					case 15:
						flag = (A_2 as Field).CharacterFormat.AllCaps;
						goto IL_0567;
					case 16:
						if (num3 >= spr_u200A.ᜀ())
						{
							num2 = 37;
							continue;
						}
						num2 = 4;
						continue;
					case 17:
						num2 = 29;
						continue;
					case 18:
						goto IL_0183;
					case 19:
						if (A_2.ᜆ() != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0799;
					case 20:
						font = A_0.ᜂ((A_2 as Field).CharacterFormat);
						goto IL_0666;
					case 21:
						goto IL_06DB;
					case 22:
						text += ClipboardData.b("罴", num);
						num2 = 8;
						continue;
					case 23:
						goto IL_0724;
					case 24:
						flag2 = (A_2 as Field).CharacterFormat.AllCaps;
						goto IL_039C;
					case 25:
						goto IL_0746;
					case 26:
					{
						(A_2 as TextRange).TextToSplit = spr_u200A.ᜁ;
						SizeF sizeF = A_0.ᜀ(A_2 as TextRange, (A_2 as TextRange).TextToSplit);
						num2 = 49;
						continue;
					}
					case 27:
						text2 = A_3;
						goto IL_0770;
					case 28:
						font = A_0.ᜂ((A_2 as TextRange).CharacterFormat);
						goto IL_0666;
					case 29:
						if (text == ClipboardData.b("硴", num))
						{
							num2 = 41;
							continue;
						}
						goto IL_0490;
					case 30:
						if (text != null)
						{
							num2 = 50;
							continue;
						}
						goto IL_0509;
					case 31:
						goto IL_0518;
					case 32:
						if (spr_u200A.ᜁ == null)
						{
							num2 = 10;
							continue;
						}
						goto IL_0254;
					case 33:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_070F;
						default:
							if (false)
							{
							}
							num2 = 52;
							continue;
						}
						break;
					case 34:
						if (!(text == ClipboardData.b("罴", num)))
						{
							num2 = 17;
							continue;
						}
						goto IL_04D4;
					case 35:
						if (A_3 == null)
						{
							num2 = 45;
							continue;
						}
						num2 = 27;
						continue;
					case 36:
						text3 = text3.ToUpper();
						num2 = 56;
						continue;
					case 37:
						num2 = 13;
						continue;
					case 38:
						goto IL_0490;
					case 39:
						text2 = A_2.ᜆ();
						goto IL_0770;
					case 40:
						array = new spr\u17BA[2];
						array[0] = new spr\u208E(A_2, spr_u200A.ᜀ[0].ᜀ);
						text = string.Empty;
						num2 = 32;
						continue;
					case 41:
						goto IL_04D4;
					case 42:
						goto IL_06DB;
					case 43:
						if (A_2 != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0799;
					case 44:
						if (!text.StartsWith(ClipboardData.b("罴", num)))
						{
							num2 = 33;
							continue;
						}
						goto IL_0724;
					case 45:
						num2 = 39;
						continue;
					case 46:
						goto IL_01FC;
					case 47:
						if (flag3)
						{
							num2 = 36;
							continue;
						}
						goto IL_05BF;
					case 48:
						num2 = 5;
						continue;
					case 49:
					{
						SizeF sizeF;
						if ((double)sizeF.Width > A_1)
						{
							num2 = 46;
							continue;
						}
						goto IL_0799;
					}
					case 50:
						num2 = 44;
						continue;
					case 51:
						num2 = 28;
						continue;
					case 52:
						if (text.StartsWith(ClipboardData.b("硴", num)))
						{
							num2 = 23;
							continue;
						}
						goto IL_0509;
					case 53:
						flag = (A_2 as TextRange).CharacterFormat.AllCaps;
						goto IL_0567;
					case 54:
						text3 = text3.ToUpper();
						num2 = 18;
						continue;
					case 55:
						if (!(A_2 is Field))
						{
							num2 = 48;
							continue;
						}
						num2 = 24;
						continue;
					case 56:
						goto IL_05BF;
					}
					break;
					IL_0183:
					num2 = 3;
					continue;
					IL_039C:
					if (flag2)
					{
						num2 = 54;
						continue;
					}
					goto IL_0183;
					IL_070F:
					flag2 = (A_2 as TextRange).CharacterFormat.AllCaps;
					goto IL_039C;
					IL_0254:
					text = spr_u200A.ᜁ;
					num2 = 0;
					continue;
					IL_0365:
					num2 = 34;
					continue;
					IL_0490:
					num2 = 30;
					continue;
					IL_04D4:
					text = ClipboardData.b("啴", num);
					num2 = 38;
					continue;
					IL_0518:
					num3++;
					num2 = 21;
					continue;
					IL_0567:
					flag3 = flag;
					num2 = 47;
					continue;
					IL_05BF:
					num2 = 55;
					continue;
					IL_0666:
					Font font2 = font;
					sprᴁ sprᴁ = new sprᴁ();
					sprᴁ.ᜀ(A_0);
					sprᴁ.ᜁ(A_0.ᜂ(A_2 as TextRange));
					sprᴁ.ᜀ(A_2);
					spr_u200A = sprᴁ.ᜁ(text3, A_0.ᜅ(), font2, stringFormat, new SizeF((float)A_1, float.MaxValue));
					num2 = 9;
					continue;
					IL_06DB:
					num2 = 16;
					continue;
					IL_0724:
					text = text.Remove(0, 1).TrimStart(new char[0]);
					num2 = 25;
					continue;
					IL_0770:
					text3 = text2;
					num2 = 2;
				}
			}
			IL_01FC:
			return spr\u208E.ᜀ(A_0, A_1, A_2, null, A_4, A_5);
			IL_0509:
			array[1] = new spr\u208E(A_2, text);
			return array;
			IL_0746:
			goto IL_0509;
			IL_0799:
			return null;
		}
		}
	}

	// Token: 0x060033A3 RID: 13219 RVA: 0x002F670C File Offset: 0x002F570C
	public static spr\u17BA[] ᜀ(spr\u19E0 A_0, double A_1, spr\u1C7D A_2, sprᜫ A_3, float A_4, float A_5)
	{
		switch (0)
		{
		default:
		{
			int num2;
			spr\u17BA[] array;
			spr\u17BA[] array2;
			for (;;)
			{
				string text = string.Empty;
				text = (A_2 as TextRange).TextToSplit;
				int num = 16;
				for (;;)
				{
					int num3;
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020C;
						default:
							if (false)
							{
							}
							if (num2 < A_3.ᜀ())
							{
								num = 25;
								continue;
							}
							goto IL_0258;
						}
						break;
					case 1:
						array[0] = new spr\u208E(A_2, A_3.ᜁ(num2), true);
						array[1] = new spr\u208E(A_2, A_3.ᜂ(num2), false);
						num = 15;
						continue;
					case 2:
						if (array2[0] == null)
						{
							num = 7;
							continue;
						}
						goto IL_0438;
					case 3:
						num3 = num2 - 1;
						goto IL_03E5;
					case 4:
						A_3 = new sprᜫ(0, text.Length - 1);
						num = 13;
						continue;
					case 5:
						if (num2 >= 0)
						{
							num = 17;
							continue;
						}
						num = 6;
						continue;
					case 6:
						num3 = 0;
						goto IL_03E5;
					case 7:
						array2[0] = new spr\u208E(A_2, A_3.ᜁ(num2), true);
						if (true)
						{
						}
						num = 27;
						continue;
					case 8:
						num = 26;
						continue;
					case 9:
						goto IL_031D;
					case 10:
						if (num2 > 0)
						{
							num = 12;
							continue;
						}
						goto IL_0119;
					case 11:
						if (num2 != text.Length)
						{
							num = 19;
							continue;
						}
						num = 3;
						continue;
					case 12:
					{
						int num4 = A_0.ᜂ(text, num2);
						num2 += num4;
						num = 30;
						continue;
					}
					case 13:
						goto IL_035E;
					case 14:
						num = 29;
						continue;
					case 15:
						goto IL_0195;
					case 16:
						if (A_3 == null)
						{
							num = 4;
							continue;
						}
						goto IL_035E;
					case 17:
						num = 11;
						continue;
					case 18:
					{
						TextRange textRange = new TextRange((A_2 as TextRange).Document);
						textRange.ᜀ((A_2 as TextRange).Owner);
						textRange.CharacterFormat.Font = (A_2 as TextRange).CharacterFormat.Font;
						textRange.CharacterFormat.FontSize = (A_2 as TextRange).CharacterFormat.FontSize;
						array2[0] = new spr\u208E(textRange, string.Empty);
						num = 9;
						continue;
					}
					case 19:
						num = 22;
						continue;
					case 20:
						goto IL_020C;
					case 21:
						if (num2 > -1)
						{
							num = 23;
							continue;
						}
						goto IL_0258;
					case 22:
						num3 = num2;
						goto IL_03E5;
					case 23:
						num = 0;
						continue;
					case 24:
						if (num2 == 0)
						{
							num = 14;
							continue;
						}
						goto IL_031D;
					case 25:
						array = new spr\u17BA[2];
						num = 28;
						continue;
					case 26:
						if ((A_2 as TextRange).Document != null)
						{
							num = 18;
							continue;
						}
						goto IL_031D;
					case 27:
						goto IL_03BA;
					case 28:
						if (text.Length == (A_2 as TextRange).Text.Length)
						{
							num = 1;
							continue;
						}
						array[0] = new spr\u208E(A_2, text.Substring(0, num2));
						array[1] = new spr\u208E(A_2, text.Substring(num2));
						num = 20;
						continue;
					case 29:
						if (A_2 is TextRange)
						{
							num = 8;
							continue;
						}
						goto IL_031D;
					case 30:
						goto IL_0119;
					}
					break;
					IL_0119:
					num = 21;
					continue;
					IL_0258:
					array2 = new spr\u17BA[2];
					num = 5;
					continue;
					IL_031D:
					num = 2;
					continue;
					IL_035E:
					num2 = A_2.ᜀ(A_0, A_1, A_3.ᜀ(text), text, A_4, A_5);
					num = 10;
					continue;
					IL_03E5:
					num2 = num3;
					num = 24;
				}
			}
			IL_0195:
			IL_020C:
			(A_2 as TextRange).TextToSplit = (A_2 as TextRange).TextToSplit.Remove(0, num2);
			return array;
			IL_03BA:
			IL_0438:
			array2[1] = new spr\u208E(A_2, A_3.ᜂ(num2), false);
			return array2;
		}
		}
	}

	// Token: 0x0400280E RID: 10254
	private spr\u1C7D ᜀ;

	// Token: 0x0400280F RID: 10255
	private string ᜁ;
}
