using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Layouting;

// Token: 0x02000393 RID: 915
internal class sprᴁ
{
	// Token: 0x060033BB RID: 13243 RVA: 0x002F7F00 File Offset: 0x002F6F00
	internal spr\u19E0 ᜄ()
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

	// Token: 0x060033BC RID: 13244 RVA: 0x002F7F44 File Offset: 0x002F6F44
	internal void ᜀ(spr\u19E0 A_0)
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

	// Token: 0x060033BD RID: 13245 RVA: 0x002F7F88 File Offset: 0x002F6F88
	internal void ᜁ(bool A_0)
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

	// Token: 0x060033BE RID: 13246 RVA: 0x002F7FCC File Offset: 0x002F6FCC
	internal void ᜀ(spr\u1AB8 A_0)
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
		this.ᜈ = A_0;
	}

	// Token: 0x060033C0 RID: 13248 RVA: 0x002F8024 File Offset: 0x002F7024
	public spr\u200A ᜁ(string A_0, Graphics A_1, Font A_2, StringFormat A_3, SizeF A_4)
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
		this.ᜀ(A_0, A_1, A_2, A_3, A_4);
		spr\u200A spr_u200A = this.ᜃ();
		this.ᜂ();
		return spr_u200A;
	}

	// Token: 0x060033C1 RID: 13249 RVA: 0x002F807C File Offset: 0x002F707C
	public Size ᜀ(string A_0, Font A_1)
	{
		if (A_0.Length == 0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003E;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return Size.Empty;
		}
		IL_003E:
		CharacterRange[] array = new CharacterRange[]
		{
			new CharacterRange(0, A_0.Length)
		};
		StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
		stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
		stringFormat.FormatFlags |= StringFormatFlags.NoClip;
		stringFormat.Trimming = StringTrimming.Word;
		stringFormat.SetMeasurableCharacterRanges(array);
		Region[] array2 = this.ᜅ.MeasureCharacterRanges(A_0, A_1, new Rectangle(0, 0, int.MaxValue, int.MaxValue), stringFormat);
		RectangleF bounds = array2[0].GetBounds(this.ᜅ);
		bounds.Width += 2f * bounds.X;
		bounds.Height += 2f * bounds.Y;
		return Size.Ceiling(bounds.Size);
	}

	// Token: 0x060033C2 RID: 13250 RVA: 0x002F81A4 File Offset: 0x002F71A4
	internal SizeF ᜀ(Font A_0, string A_1)
	{
		if (A_1.Length == 0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003E;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return SizeF.Empty;
		}
		IL_003E:
		CharacterRange[] array = new CharacterRange[]
		{
			new CharacterRange(0, A_1.Length)
		};
		StringFormat stringFormat = new StringFormat(StringFormat.GenericTypographic);
		stringFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
		stringFormat.FormatFlags |= StringFormatFlags.NoClip;
		stringFormat.Trimming = StringTrimming.Word;
		stringFormat.SetMeasurableCharacterRanges(array);
		Region[] array2 = this.ᜅ.MeasureCharacterRanges(A_1, A_0, new Rectangle(0, 0, int.MaxValue, int.MaxValue), stringFormat);
		RectangleF bounds = array2[0].GetBounds(this.ᜅ);
		bounds.Width += 2f * bounds.X;
		bounds.Height += 2f * bounds.Y;
		return bounds.Size;
	}

	// Token: 0x060033C3 RID: 13251 RVA: 0x002F82C4 File Offset: 0x002F72C4
	private void ᜀ(string A_0, Graphics A_1, Font A_2, StringFormat A_3, SizeF A_4)
	{
		int num = 3;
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
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_008B;
				case 2:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
				case 3:
					goto IL_005A;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_008B:
			if (true)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("ཨѪ\u036c\u1b6e", num));
			IL_00A1:
			this.ᜀ = A_0;
			this.ᜅ = A_1;
			this.ᜁ = A_2;
			this.ᜂ = A_3;
			this.ᜃ = A_4;
			this.ᜄ = new sprᣨ(A_0);
			return;
		}
		}
		IL_005A:
		throw new ArgumentNullException(ClipboardData.b("ᵨ\u0e6aᕬ\u1b6e", num));
	}

	// Token: 0x060033C4 RID: 13252 RVA: 0x002F83A4 File Offset: 0x002F73A4
	private spr\u200A ᜃ()
	{
		switch (0)
		{
		default:
		{
			spr\u200A spr_u200A;
			spr\u200A spr_u200A2;
			List<sprṴ> list;
			for (;;)
			{
				spr_u200A = new spr\u200A();
				spr_u200A2 = new spr\u200A();
				list = new List<sprṴ>();
				string text = this.ᜄ.ᜁ();
				float num = this.ᜀ(true);
				int num2 = 12;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u200A2.ᜁ.Length <= 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0240;
					case 1:
						goto IL_0112;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0112;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0116;
						}
						break;
					case 3:
						goto IL_01A4;
					case 4:
						if (!spr_u200A2.ᜁ())
						{
							num2 = 15;
							continue;
						}
						goto IL_017F;
					case 5:
					{
						int num3;
						this.ᜄ.ᜀ(num3);
						num2 = 8;
						continue;
					}
					case 6:
					{
						bool flag;
						if (!flag)
						{
							num2 = 5;
							continue;
						}
						num2 = 16;
						continue;
					}
					case 7:
						return spr_u200A2;
					case 8:
						goto IL_023E;
					case 9:
						goto IL_01C2;
					case 10:
						if (text == null)
						{
							num2 = 9;
							continue;
						}
						spr_u200A2 = this.ᜀ(text, num);
						num2 = 14;
						continue;
					case 11:
						num2 = 0;
						continue;
					case 12:
						goto IL_01A4;
					case 13:
						if (spr_u200A2.ᜁ != null)
						{
							num2 = 11;
							continue;
						}
						goto IL_0116;
					case 14:
						if (this.ᜄ.ᜆ() == text.Length)
						{
							num2 = 7;
							continue;
						}
						num2 = 4;
						continue;
					case 15:
					{
						int num3 = 0;
						bool flag = this.ᜀ(spr_u200A, spr_u200A2, list, out num3);
						num2 = 6;
						continue;
					}
					case 16:
						if (this.ᜄ.ᜆ() != this.ᜄ.ᜅ())
						{
							num2 = 1;
							continue;
						}
						goto IL_0240;
					}
					break;
					IL_0116:
					this.ᜄ.ᜇ();
					text = this.ᜄ.ᜁ();
					num = this.ᜀ(false);
					num2 = 3;
					continue;
					IL_017F:
					num2 = 13;
					continue;
					IL_0112:
					goto IL_017F;
					IL_01A4:
					num2 = 10;
				}
			}
			return spr_u200A2;
			IL_01C2:
			IL_023E:
			IL_0240:
			this.ᜀ(spr_u200A, list);
			return spr_u200A;
		}
		}
	}

	// Token: 0x060033C5 RID: 13253 RVA: 0x002F85FC File Offset: 0x002F75FC
	private bool ᜀ(spr\u200A A_0, spr\u200A A_1, List<sprṴ> A_2, out int A_3)
	{
		int num = 11;
		switch (0)
		{
		default:
		{
			int num2 = 23;
			for (;;)
			{
				bool flag;
				bool flag2;
				float num4;
				float num3;
				bool flag3;
				int num5;
				float height;
				bool flag4;
				bool flag5;
				switch (num2)
				{
				case 0:
					goto IL_04A6;
				case 1:
					return flag;
				case 2:
					if (flag2)
					{
						num2 = 37;
						continue;
					}
					num3 = num4;
					num2 = 22;
					continue;
				case 3:
					goto IL_04FE;
				case 4:
					num2 = 18;
					continue;
				case 5:
					if (A_1 == null)
					{
						num2 = 36;
						continue;
					}
					num2 = 29;
					continue;
				case 6:
					goto IL_04FE;
				case 7:
					flag3 = false;
					goto IL_0461;
				case 8:
					goto IL_04FE;
				case 9:
					flag3 = this.ᜂ.FormatFlags != StringFormatFlags.LineLimit;
					goto IL_0461;
				case 10:
					goto IL_01BB;
				case 11:
					if (this.ᜂ != null)
					{
						num2 = 40;
						continue;
					}
					if (true)
					{
					}
					num2 = 39;
					continue;
				case 12:
					num5++;
					num2 = 0;
					continue;
				case 13:
					if (num4 > height)
					{
						num2 = 32;
						continue;
					}
					goto IL_03AD;
				case 14:
					goto IL_04A6;
				case 15:
					num2 = 9;
					continue;
				case 16:
					num2 = 11;
					continue;
				case 17:
				{
					int num6;
					if (num5 >= num6)
					{
						num2 = 8;
						continue;
					}
					num4 = num3 + A_1.ᜃ;
					num2 = 13;
					continue;
				}
				case 18:
					if (height > 0f)
					{
						num2 = 31;
						continue;
					}
					goto IL_0399;
				case 19:
				{
					num5 = 0;
					int num6 = A_1.ᜀ.Length;
					num2 = 14;
					continue;
				}
				case 20:
					goto IL_03AD;
				case 21:
					if (flag4)
					{
						num2 = 16;
						continue;
					}
					goto IL_0399;
				case 22:
					goto IL_01BB;
				case 23:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0518;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 24:
					if (A_1.ᜀ != null)
					{
						num2 = 19;
						continue;
					}
					goto IL_04FE;
				case 25:
					goto IL_0394;
				case 26:
					num2 = 38;
					continue;
				case 27:
					goto IL_0102;
				case 28:
					if (num4 >= height)
					{
						num2 = 4;
						continue;
					}
					goto IL_0399;
				case 29:
					if (A_2 == null)
					{
						num2 = 25;
						continue;
					}
					flag = true;
					num2 = 33;
					continue;
				case 30:
					if (num3 != A_0.ᜂ.Height)
					{
						goto IL_0518;
					}
					return flag;
				case 31:
					num2 = 21;
					continue;
				case 32:
					num2 = 35;
					continue;
				case 33:
					if (this.ᜂ != null)
					{
						num2 = 15;
						continue;
					}
					num2 = 7;
					continue;
				case 34:
					flag5 = this.ᜂ.FormatFlags != StringFormatFlags.NoClip;
					goto IL_02DD;
				case 35:
					if (height > 0f)
					{
						num2 = 26;
						continue;
					}
					goto IL_03AD;
				case 36:
					goto IL_0371;
				case 37:
				{
					float num7 = num4 - height;
					float num8 = A_1.ᜃ - num7;
					num3 += num8;
					num2 = 10;
					continue;
				}
				case 38:
					if (flag4)
					{
						num2 = 20;
						continue;
					}
					flag = false;
					num2 = 6;
					continue;
				case 39:
					flag5 = true;
					goto IL_02DD;
				case 40:
					num2 = 34;
					continue;
				case 41:
				{
					SizeF sizeF = A_0.ᜂ;
					sizeF.Height = num3;
					A_0.ᜂ = sizeF;
					num2 = 1;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 27;
					continue;
				}
				num2 = 5;
				continue;
				IL_01BB:
				flag = false;
				num2 = 3;
				continue;
				IL_02DD:
				flag2 = flag5;
				num2 = 2;
				continue;
				IL_0399:
				num3 = num4;
				num2 = 12;
				continue;
				IL_03AD:
				sprṴ sprṴ = A_1.ᜀ[num5];
				A_3 += sprṴ.ᜀ.Length;
				sprṴ = this.ᜀ(sprṴ, A_2.Count == 0);
				A_2.Add(sprṴ);
				SizeF sizeF2 = A_0.ᜂ;
				sizeF2.Width = Math.Max(sizeF2.Width, sprṴ.ᜁ);
				A_0.ᜂ = sizeF2;
				num2 = 28;
				continue;
				IL_0461:
				flag4 = flag3;
				num3 = A_0.ᜂ.Height;
				height = this.ᜃ.Height;
				A_3 = 0;
				num2 = 24;
				continue;
				IL_04A6:
				num2 = 17;
				continue;
				IL_04FE:
				num2 = 30;
				continue;
				IL_0518:
				num2 = 41;
			}
			IL_0102:
			throw new ArgumentNullException(ClipboardData.b("Ͱᙲٴɶᕸ\u0f7a", num));
			IL_0371:
			throw new ArgumentNullException(ClipboardData.b("ᵰ\u1a72᭴ቶ⭸Ṻ\u0e7c\u0a7e\ued80\uf782", num));
			IL_0394:
			throw new ArgumentNullException(ClipboardData.b("ᵰ\u1a72᭴ቶ\u0a78", num));
		}
		}
	}

	// Token: 0x060033C6 RID: 13254 RVA: 0x002F8B30 File Offset: 0x002F7B30
	private void ᜀ(spr\u200A A_0, List<sprṴ> A_1)
	{
		int num = 17;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0055;
			case 1:
				if (!this.ᜄ.ᜃ())
				{
					num2 = 6;
					continue;
				}
				goto IL_0122;
			case 2:
				IL_010C:
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				A_0.ᜀ = A_1.ToArray();
				A_0.ᜃ = this.ᜁ();
				num2 = 1;
				continue;
			case 3:
				goto IL_0122;
			case 4:
				goto IL_011D;
			case 5:
				if (true)
				{
				}
				break;
			case 6:
			{
				int length = A_1[0].ᜀ.Length;
				A_0.ᜁ = this.ᜀ.Substring(length, this.ᜀ.Length - length).TrimStart(sprᣨ.ᜅ);
				num2 = 3;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 2;
			continue;
			IL_0122:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_010C;
			default:
				goto IL_0138;
			}
		}
		IL_0055:
		throw new ArgumentNullException(ClipboardData.b("նᱸࡺࡼ\u137e\uf580", num));
		IL_011D:
		throw new ArgumentNullException(ClipboardData.b("᭶ၸᕺ\u187c౾", num));
		IL_0138:
		if (false)
		{
		}
		A_1.Clear();
	}

	// Token: 0x060033C7 RID: 13255 RVA: 0x002F8C84 File Offset: 0x002F7C84
	private void ᜂ()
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
		this.ᜁ = null;
		this.ᜂ = null;
		this.ᜄ.ᜀ();
		this.ᜄ = null;
		this.ᜀ = null;
	}

	// Token: 0x060033C8 RID: 13256 RVA: 0x002F8CE8 File Offset: 0x002F7CE8
	private float ᜁ()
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
		return (float)this.ᜁ.Height;
	}

	// Token: 0x060033C9 RID: 13257 RVA: 0x002F8D34 File Offset: 0x002F7D34
	internal bool ᜂ(string A_0)
	{
		bool flag;
		for (;;)
		{
			char[] array = A_0.ToCharArray();
			flag = false;
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					goto IL_0085;
				case 1:
					if (array[num] > 'ÿ')
					{
						num2 = 5;
						continue;
					}
					num++;
					num2 = 0;
					continue;
				case 2:
					goto IL_00A3;
				case 3:
					goto IL_0085;
				case 4:
					goto IL_00A3;
				case 5:
					flag = true;
					num2 = 4;
					continue;
				case 6:
				{
					IL_0090:
					if (num >= array.Length)
					{
						num2 = 2;
						continue;
					}
					char c = array[num];
					num2 = 1;
					continue;
				}
				}
				break;
				IL_00A3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0090;
				default:
					goto IL_00B9;
				}
				IL_0085:
				num2 = 6;
			}
		}
		IL_00B9:
		if (false)
		{
		}
		return flag;
	}

	// Token: 0x060033CA RID: 13258 RVA: 0x002F8E04 File Offset: 0x002F7E04
	internal bool ᜁ(string A_0)
	{
		int num = 4;
		for (;;)
		{
			Regex regex = new Regex(ClipboardData.b("ㅩに\u1b6d䑯\u1771䑳䙵啷♹ॻ䝽\ue67f\ue381놃\udb85ꎇ", num));
			int num2 = 0;
			for (;;)
			{
				Regex regex3;
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0091;
					default:
					{
						if (false)
						{
						}
						if (regex.IsMatch(A_0))
						{
							num2 = 2;
							continue;
						}
						Regex regex2 = new Regex(ClipboardData.b("ㅩに\u1b6d䍯䉱䁳䙵啷♹ॻ䵽끿뮁\ue283\udb85ꎇ", num));
						regex3 = new Regex(ClipboardData.b("ㅩに\u1b6d䍯䉱ᕳ䙵啷♹ॻ䵽끿\ue481\ue283\udb85ꎇ", num));
						num2 = 3;
						continue;
					}
					}
					break;
				case 1:
					goto IL_0091;
				case 2:
					goto IL_007C;
				case 3:
				{
					Regex regex2;
					if (!regex2.IsMatch(A_0))
					{
						num2 = 4;
						continue;
					}
					return true;
				}
				case 4:
					num2 = 1;
					continue;
				case 5:
					return true;
				}
				break;
				IL_0091:
				if (!regex3.IsMatch(A_0))
				{
					return false;
				}
				num2 = 5;
			}
		}
		IL_007C:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x060033CB RID: 13259 RVA: 0x002F8F08 File Offset: 0x002F7F08
	private spr\u200A ᜀ(string A_0, float A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 63;
			spr\u200A spr_u200A;
			List<sprṴ> list;
			for (;;)
			{
				StringBuilder stringBuilder;
				StringBuilder stringBuilder2;
				sprᣨ sprᣨ;
				sprᡌ sprᡌ;
				string text;
				int num3;
				string text3;
				bool flag2;
				float num4;
				float width;
				sprᡌ sprᡌ2;
				float num7;
				int length;
				float num11;
				TextLineType textLineType;
				switch (num2)
				{
				case 0:
				{
					bool flag;
					if (flag)
					{
						num2 = 85;
						continue;
					}
					goto IL_0372;
				}
				case 1:
					stringBuilder.Remove(stringBuilder.Length - 1, 1);
					stringBuilder.ToString();
					stringBuilder2 = stringBuilder;
					sprᣨ.ᜁ(stringBuilder.Length);
					num2 = 49;
					continue;
				case 2:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.TopAndBottom)
					{
						num2 = 13;
						continue;
					}
					goto IL_0672;
				case 3:
				{
					string text2;
					text = text2;
					sprᣨ sprᣨ2 = sprᣨ;
					sprᣨ2.ᜁ(sprᣨ2.ᜅ() + num3);
					num2 = 54;
					continue;
				}
				case 4:
				{
					sprᣨ sprᣨ3 = sprᣨ;
					sprᣨ3.ᜁ(sprᣨ3.ᜅ() + 1);
					text3 = ClipboardData.b("偯", num) + sprᣨ.ᜄ();
					num2 = 16;
					continue;
				}
				case 5:
					goto IL_06D5;
				case 6:
					sprᣨ.ᜊ();
					text3 = sprᣨ.ᜄ();
					num2 = 57;
					continue;
				case 7:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Behind)
					{
						num2 = 70;
						continue;
					}
					goto IL_01CF;
				case 8:
					goto IL_01CF;
				case 9:
				{
					RectangleF rectangleF = sprᡌ.ᜀ();
					num2 = 11;
					continue;
				}
				case 10:
					num2 = 34;
					continue;
				case 11:
				{
					RectangleF rectangleF;
					if (!rectangleF.IsEmpty)
					{
						num2 = 19;
						continue;
					}
					goto IL_0672;
				}
				case 12:
					if (this.ᜀ() != StringTrimming.Word)
					{
						num2 = 77;
						continue;
					}
					goto IL_0561;
				case 13:
					goto IL_03C7;
				case 14:
					goto IL_05AB;
				case 15:
					if (flag2)
					{
						num2 = 6;
						continue;
					}
					sprᣨ.ᜂ();
					text3 = sprᣨ.ᜉ().ToString();
					num2 = 32;
					continue;
				case 16:
					goto IL_0B48;
				case 17:
					if (num4 <= width)
					{
						num2 = 43;
						continue;
					}
					goto IL_023C;
				case 18:
				{
					RectangleF rectangleF2 = sprᡌ2.ᜀ();
					num2 = 82;
					continue;
				}
				case 19:
					num2 = 56;
					continue;
				case 20:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.TopAndBottom)
					{
						num2 = 45;
						continue;
					}
					goto IL_01CF;
				case 21:
					num2 = 7;
					continue;
				case 22:
					if (this.ᜀ() == StringTrimming.Character)
					{
						num2 = 66;
						continue;
					}
					goto IL_0B6C;
				case 23:
					if (text3.Length != sprᣨ.ᜆ())
					{
						num2 = 10;
						continue;
					}
					goto IL_0B48;
				case 24:
					goto IL_09BD;
				case 25:
					goto IL_0B48;
				case 26:
					stringBuilder2.Append(A_0.Substring(0, sprᣨ.ᜅ()));
					num2 = 31;
					continue;
				case 27:
					num2 = 60;
					continue;
				case 28:
					num2 = 71;
					continue;
				case 29:
				{
					this.ᜄ().\u171D().ᜀ(true);
					float num5 = (float)((double)sprᡌ.ᜀ().Left + Math.Round((double)sprᡌ.ᜀ().Width, 6));
					this.ᜄ().\u171D().ᜀ(Math.Max(sprᡌ.ᜀ().Right, num5));
					num2 = 8;
					continue;
				}
				case 30:
				{
					int num6;
					if (num6 == 1)
					{
						num2 = 76;
						continue;
					}
					flag2 = false;
					stringBuilder.Length = 0;
					text3 = sprᣨ.ᜉ().ToString();
					num2 = 44;
					continue;
				}
				case 31:
					goto IL_0372;
				case 32:
					goto IL_0B48;
				case 33:
					stringBuilder.Append(text3);
					num2 = 14;
					continue;
				case 34:
					if (text3 == ClipboardData.b("偯", num))
					{
						num2 = 4;
						continue;
					}
					goto IL_0B48;
				case 35:
					if (!flag2)
					{
						num2 = 88;
						continue;
					}
					flag2 = false;
					stringBuilder.Length = 0;
					stringBuilder.Append(stringBuilder2.ToString());
					text3 = sprᣨ.ᜉ().ToString();
					num2 = 25;
					continue;
				case 36:
					if (stringBuilder2.Length <= 0)
					{
						num2 = 27;
						continue;
					}
					goto IL_02B6;
				case 37:
					if (width > 0f)
					{
						num2 = 18;
						continue;
					}
					goto IL_023C;
				case 38:
					if (width > 0f)
					{
						num2 = 52;
						continue;
					}
					goto IL_0A95;
				case 39:
					num2 = 47;
					continue;
				case 40:
					if (num3 != 0)
					{
						num2 = 64;
						continue;
					}
					goto IL_039C;
				case 41:
					goto IL_0BD3;
				case 42:
					if (num7 <= width)
					{
						num2 = 9;
						continue;
					}
					goto IL_03C7;
				case 43:
					goto IL_0A95;
				case 44:
					goto IL_0B48;
				case 45:
					goto IL_0C59;
				case 46:
					if (true)
					{
					}
					if (this.ᜀ() != StringTrimming.None)
					{
						num2 = 86;
						continue;
					}
					goto IL_0372;
				case 47:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.InFrontOfText)
					{
						num2 = 21;
						continue;
					}
					goto IL_01CF;
				case 48:
					if (sprᡌ.ᜂ().ᜀ() == TextWrappingType.Both)
					{
						num2 = 28;
						continue;
					}
					goto IL_01CF;
				case 49:
					goto IL_0372;
				case 50:
				{
					if (text3 == null)
					{
						num2 = 74;
						continue;
					}
					bool flag = this.ᜁ(text3);
					int num8 = 0;
					num2 = 81;
					continue;
				}
				case 51:
				{
					int num6 = A_0.Split(null).Length;
					num2 = 12;
					continue;
				}
				case 52:
					num2 = 17;
					continue;
				case 53:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Behind)
					{
						num2 = 73;
						continue;
					}
					goto IL_0672;
				case 54:
					goto IL_039C;
				case 55:
					goto IL_06D5;
				case 56:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Inline)
					{
						num2 = 58;
						continue;
					}
					goto IL_0672;
				case 57:
					goto IL_0B48;
				case 58:
					num2 = 78;
					continue;
				case 59:
					goto IL_05AB;
				case 60:
					if (this.ᜄ().\u171D().ᜃ())
					{
						num2 = 65;
						continue;
					}
					goto IL_0BC0;
				case 61:
					if (text3.StartsWith(ClipboardData.b("偯", num)))
					{
						num2 = 26;
						continue;
					}
					goto IL_0372;
				case 62:
					goto IL_05AB;
				case 64:
				{
					string text2 = A_0.Substring(0, length + num3);
					float width2 = this.ᜄ().ᜁ(text2, this.ᜁ, null).Width;
					num2 = 87;
					continue;
				}
				case 65:
					goto IL_02B6;
				case 66:
					num2 = 35;
					continue;
				case 67:
				{
					int num9;
					if (num9 < text3.Length)
					{
						stringBuilder.Append(text3.Substring(num9, 1));
						float num10 = this.ᜀ(stringBuilder.ToString());
						num2 = 89;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0C59;
					default:
						if (false)
						{
						}
						num2 = 59;
						continue;
					}
					break;
				}
				case 68:
					goto IL_0BC0;
				case 69:
					num2 = 53;
					continue;
				case 70:
					num2 = 20;
					continue;
				case 71:
					if (num11 < this.ᜄ().ᜆ().ᜇ()
						.Right)
					{
						num2 = 29;
						continue;
					}
					goto IL_01CF;
				case 72:
					this.ᜀ(spr_u200A, list, A_0, num4, TextLineType.NewLineBreak | textLineType);
					num2 = 24;
					continue;
				case 73:
					num2 = 2;
					continue;
				case 74:
					goto IL_0372;
				case 75:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.Inline)
					{
						num2 = 39;
						continue;
					}
					goto IL_01CF;
				case 76:
					goto IL_0561;
				case 77:
					num2 = 30;
					continue;
				case 78:
					if (sprᡌ.ᜂ().ᜁ() != TextWrappingStyle.InFrontOfText)
					{
						num2 = 69;
						continue;
					}
					goto IL_0672;
				case 79:
				{
					int num8;
					if (num8 > 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0372;
				}
				case 80:
				{
					int num9;
					int num8 = num9;
					num2 = 62;
					continue;
				}
				case 81:
				{
					bool flag;
					if (!flag)
					{
						num2 = 33;
						continue;
					}
					int num9 = 0;
					num2 = 55;
					continue;
				}
				case 82:
				{
					RectangleF rectangleF2;
					if (rectangleF2.IsEmpty)
					{
						num2 = 72;
						continue;
					}
					goto IL_023C;
				}
				case 83:
					goto IL_01A6;
				case 84:
					if (stringBuilder.Length == text3.Length)
					{
						num2 = 51;
						continue;
					}
					num2 = 22;
					continue;
				case 85:
					num2 = 79;
					continue;
				case 86:
					num2 = 84;
					continue;
				case 87:
				{
					float width2;
					if (width2 <= width)
					{
						num2 = 3;
						continue;
					}
					goto IL_039C;
				}
				case 88:
					goto IL_0B6C;
				case 89:
				{
					float num10;
					if (num10 > width)
					{
						num2 = 80;
						continue;
					}
					int num9;
					num9++;
					num2 = 5;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 83;
					continue;
				}
				A_0 = A_0.Replace(ClipboardData.b("祯", num), ClipboardData.b("偯剱味噵", num));
				spr_u200A = new spr\u200A();
				spr_u200A.ᜃ = this.ᜁ();
				list = new List<sprṴ>();
				width = this.ᜃ.Width;
				num4 = this.ᜀ(A_0) + A_1;
				textLineType = TextLineType.FirstParagraphLine;
				flag2 = true;
				PointF location = this.ᜄ().ᜆ().ᜇ()
					.Location;
				SizeF sizeF = this.ᜀ(A_0.ToString(), this.ᜁ);
				RectangleF rectangleF3 = new RectangleF(location, sizeF);
				sprᡌ2 = this.ᜄ().\u171D().ᜀ(rectangleF3, this.ᜈ);
				num2 = 38;
				continue;
				IL_01CF:
				num2 = 46;
				continue;
				IL_023C:
				stringBuilder2 = new StringBuilder();
				stringBuilder = new StringBuilder();
				num4 = A_1;
				sprᣨ = new sprᣨ(A_0);
				text3 = sprᣨ.ᜄ();
				num2 = 23;
				continue;
				IL_02B6:
				text = stringBuilder2.ToString();
				length = text.Length;
				num3 = this.ᜄ().ᜂ(A_0, length);
				num2 = 40;
				continue;
				IL_0372:
				num2 = 36;
				continue;
				IL_039C:
				this.ᜀ(spr_u200A, list, text, num4, TextLineType.NewLineBreak | TextLineType.LastParagraphLine);
				spr_u200A.ᜁ = sprᣨ.ᜈ();
				num2 = 68;
				continue;
				IL_03C7:
				num2 = 75;
				continue;
				IL_0561:
				spr_u200A.ᜁ = A_0.Substring(sprᣨ.ᜅ());
				num2 = 61;
				continue;
				IL_05AB:
				PointF location2 = this.ᜄ().ᜆ().ᜇ()
					.Location;
				SizeF sizeF2 = this.ᜀ(stringBuilder.ToString(), this.ᜁ);
				RectangleF rectangleF4 = new RectangleF(location2, new SizeF(sizeF2.Width, sizeF2.Height));
				sprᡌ = this.ᜄ().\u171D().ᜀ(rectangleF4, this.ᜈ);
				num11 = rectangleF4.Right + sprᡌ.ᜀ().Width;
				num7 = this.ᜀ(stringBuilder.ToString());
				num2 = 42;
				continue;
				IL_0672:
				stringBuilder2.Append(text3);
				num4 = num7;
				num2 = 15;
				continue;
				IL_06D5:
				num2 = 67;
				continue;
				IL_0A95:
				num2 = 37;
				continue;
				IL_0B48:
				num2 = 50;
				continue;
				IL_0B6C:
				stringBuilder2.ToString();
				num2 = 0;
				continue;
				IL_0BC0:
				sprᣨ.ᜀ();
				num2 = 41;
				continue;
				IL_0C59:
				num2 = 48;
			}
			IL_01A6:
			throw new ArgumentNullException(ClipboardData.b("ᱯ\u1b71\u1a73፵", num));
			IL_09BD:
			IL_0BD3:
			spr_u200A.ᜀ = list.ToArray();
			list.Clear();
			return spr_u200A;
		}
		}
	}

	// Token: 0x060033CC RID: 13260 RVA: 0x002F9BE4 File Offset: 0x002F8BE4
	private void ᜀ(spr\u200A A_0, List<sprṴ> A_1, string A_2, float A_3, TextLineType A_4)
	{
		int num = 4;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0079;
		}
		if (false)
		{
		}
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				if (A_1 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 1;
				continue;
			case 1:
				if (A_2 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00D8;
			case 2:
				goto IL_0077;
			case 3:
				goto IL_0062;
			case 4:
				goto IL_00D6;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 0;
			}
		}
		IL_0062:
		throw new ArgumentNullException(ClipboardData.b("٩իmᕯⁱᅳյ൷ᙹࡻ", num));
		IL_0077:
		throw new ArgumentNullException(ClipboardData.b("٩իmᕯ", num));
		IL_00D6:
		goto IL_0079;
		IL_00D8:
		A_1.Add(new sprṴ
		{
			ᜀ = A_2,
			ᜁ = A_3,
			ᜂ = A_4
		});
		SizeF sizeF = A_0.ᜂ;
		sizeF.Height += this.ᜁ();
		sizeF.Width = Math.Max(sizeF.Width, A_3);
		A_0.ᜂ = sizeF;
		return;
		IL_0079:
		throw new ArgumentNullException(ClipboardData.b("٩իmᕯű", num));
	}

	// Token: 0x060033CD RID: 13261 RVA: 0x002F9D2C File Offset: 0x002F8D2C
	private sprṴ ᜀ(sprṴ A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			string text;
			float num;
			for (;;)
			{
				text = A_0.ᜀ;
				num = A_0.ᜁ;
				bool flag = (A_0.ᜂ & TextLineType.FirstParagraphLine) == TextLineType.None;
				int num2 = 22;
				for (;;)
				{
					char[] array;
					string text2;
					bool flag2;
					string text3;
					bool flag3;
					bool flag4;
					bool flag5;
					switch (num2)
					{
					case 0:
						goto IL_01AC;
					case 1:
						text2 = text.TrimStart(array);
						goto IL_02FD;
					case 2:
						goto IL_0295;
					case 3:
						if (sprᣨ.ᜀ(text))
						{
							num2 = 11;
							continue;
						}
						goto IL_01D2;
					case 4:
						if ((A_0.ᜂ & TextLineType.FirstParagraphLine) > TextLineType.None)
						{
							num2 = 21;
							continue;
						}
						goto IL_0399;
					case 5:
						IL_0191:
						num2 = 8;
						continue;
					case 6:
						flag2 = true;
						goto IL_0170;
					case 7:
						if (this.ᜂ != null)
						{
							num2 = 31;
							continue;
						}
						num2 = 6;
						continue;
					case 8:
						if ((A_0.ᜂ & TextLineType.FirstParagraphLine) > TextLineType.None)
						{
							num2 = 10;
							continue;
						}
						goto IL_01D2;
					case 9:
						num2 = 13;
						continue;
					case 10:
						num2 = 3;
						continue;
					case 11:
						text = new string(' ', 1);
						num2 = 15;
						continue;
					case 12:
						num2 = 29;
						continue;
					case 13:
						text3 = text.TrimStart(array);
						goto IL_032B;
					case 14:
						if (!flag3)
						{
							num2 = 20;
							continue;
						}
						num2 = 1;
						continue;
					case 15:
						goto IL_0295;
					case 16:
						goto IL_0257;
					case 17:
						text3 = text.TrimEnd(array);
						goto IL_032B;
					case 18:
						if (text.Length != A_0.ᜀ.Length)
						{
							num2 = 25;
							continue;
						}
						goto IL_0399;
					case 19:
						flag2 = this.ᜂ.FormatFlags != StringFormatFlags.MeasureTrailingSpaces;
						goto IL_0170;
					case 20:
						num2 = 28;
						continue;
					case 21:
						num += this.ᜀ(A_1);
						num2 = 0;
						continue;
					case 22:
						if (this.ᜂ != null)
						{
							num2 = 12;
							continue;
						}
						num2 = 30;
						continue;
					case 23:
						if (flag4)
						{
							num2 = 5;
							continue;
						}
						goto IL_0295;
					case 24:
						num2 = 14;
						continue;
					case 25:
						num = this.ᜀ(text);
						num2 = 4;
						continue;
					case 26:
						if (!flag3)
						{
							num2 = 9;
							continue;
						}
						num2 = 17;
						continue;
					case 27:
						if (flag)
						{
							num2 = 24;
							continue;
						}
						goto IL_0257;
					case 28:
						text2 = text.TrimEnd(array);
						goto IL_02FD;
					case 29:
						flag5 = this.ᜂ.FormatFlags != StringFormatFlags.DirectionRightToLeft;
						goto IL_036E;
					case 30:
						flag5 = true;
						goto IL_036E;
					case 31:
						num2 = 19;
						continue;
					}
					break;
					IL_0170:
					flag4 = flag2;
					num2 = 23;
					continue;
					IL_02FD:
					text = text2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0191;
					default:
						if (false)
						{
						}
						num2 = 16;
						continue;
					}
					IL_01D2:
					num2 = 26;
					continue;
					IL_0257:
					num2 = 7;
					continue;
					IL_0295:
					num2 = 18;
					continue;
					IL_032B:
					text = text3;
					num2 = 2;
					continue;
					IL_036E:
					flag3 = flag5;
					array = sprᣨ.ᜅ;
					num2 = 27;
				}
			}
			IL_01AC:
			if (true)
			{
			}
			IL_0399:
			A_0.ᜀ = text;
			A_0.ᜁ = num;
			return A_0;
		}
		}
	}

	// Token: 0x060033CE RID: 13262 RVA: 0x002FA0E4 File Offset: 0x002F90E4
	private float ᜀ(string A_0)
	{
		float num;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				IL_004A:
				num = this.ᜅ.MeasureString(A_0, this.ᜁ, new SizeF(float.MaxValue, float.MaxValue), this.ᜂ).Width;
				int num2 = 2;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							num2 = 6;
							continue;
						case 1:
							num2 = 3;
							continue;
						case 2:
							if ((double)num == 0.0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0101;
						case 3:
							if (!this.ᜇ)
							{
								num2 = 0;
								continue;
							}
							goto IL_0101;
						case 4:
							num = (float)this.ᜀ(A_0, this.ᜁ).Width;
							num2 = 5;
							continue;
						case 5:
							goto IL_00BE;
						case 6:
							if (A_0.Length > 1)
							{
								num2 = 4;
								continue;
							}
							goto IL_0101;
						}
						goto IL_004A;
					}
				}
			}
		}
		IL_00BE:
		IL_0101:
		if (true)
		{
		}
		return num;
	}

	// Token: 0x060033CF RID: 13263 RVA: 0x002FA1FC File Offset: 0x002F91FC
	private float ᜀ(bool A_0)
	{
		float num2;
		float num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0095:
			num = num2;
			goto IL_00BF;
		case 1:
			goto IL_0020;
		default:
			goto IL_0020;
		}
		int num3;
		for (;;)
		{
			IL_0030:
			switch (num3)
			{
			case 0:
				num3 = 1;
				continue;
			case 1:
				goto IL_0095;
			case 2:
				return num2;
			case 3:
				if (this.ᜃ.Width <= 0f)
				{
					num3 = 0;
					continue;
				}
				num3 = 6;
				continue;
			case 4:
				if (this.ᜂ != null)
				{
					num3 = 5;
					continue;
				}
				return num2;
			case 5:
				num3 = 3;
				continue;
			case 6:
				goto IL_007A;
			}
			goto IL_0052;
		}
		IL_007A:
		num = Math.Min(this.ᜃ.Width, num2);
		goto IL_00BF;
		IL_0020:
		if (false)
		{
		}
		if (true)
		{
		}
		IL_0052:
		num2 = 0f;
		num3 = 4;
		goto IL_0030;
		IL_00BF:
		num2 = num;
		num3 = 2;
		goto IL_0030;
	}

	// Token: 0x060033D0 RID: 13264 RVA: 0x002FA2D8 File Offset: 0x002F92D8
	private StringTrimming ᜀ()
	{
		for (;;)
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0044;
				case 1:
					goto IL_007D;
				case 2:
					num = 1;
					continue;
				}
				if (this.ᜂ == null)
				{
					num = 2;
				}
				else
				{
					num = 0;
				}
			}
			IL_0044:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_005A;
			}
		}
		IL_005A:
		if (true)
		{
		}
		if (false)
		{
		}
		return this.ᜂ.Trimming;
		IL_007D:
		return StringTrimming.Word;
	}

	// Token: 0x04002819 RID: 10265
	private string ᜀ;

	// Token: 0x0400281A RID: 10266
	private Font ᜁ;

	// Token: 0x0400281B RID: 10267
	private StringFormat ᜂ;

	// Token: 0x0400281C RID: 10268
	private SizeF ᜃ;

	// Token: 0x0400281D RID: 10269
	private sprᣨ ᜄ;

	// Token: 0x0400281E RID: 10270
	private Graphics ᜅ;

	// Token: 0x0400281F RID: 10271
	private spr\u19E0 ᜆ;

	// Token: 0x04002820 RID: 10272
	private bool ᜇ;

	// Token: 0x04002821 RID: 10273
	private spr\u1AB8 ᜈ;
}
