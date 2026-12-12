using System;
using System.Collections;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc.Fields.Shape;

// Token: 0x020001EC RID: 492
internal class spr\u21DA
{
	// Token: 0x06001587 RID: 5511 RVA: 0x0015DBD4 File Offset: 0x0015CBD4
	public virtual bool ᜀ(object A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A1;
				default:
					if (false)
					{
					}
					if (A_0.GetType() != typeof(spr\u21DA))
					{
						num = 0;
						continue;
					}
					goto IL_00B7;
				}
				break;
			case 3:
				return true;
			case 4:
				goto IL_0039;
			case 5:
				goto IL_00A1;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 4;
				continue;
			}
			num = 5;
			continue;
			IL_00A1:
			if (object.ReferenceEquals(this, A_0))
			{
				num = 3;
			}
			else
			{
				num = 1;
			}
		}
		IL_0039:
		if (true)
		{
		}
		return false;
		IL_00B7:
		return this.Equals((spr\u21DA)A_0);
	}

	// Token: 0x06001588 RID: 5512 RVA: 0x0015DCA4 File Offset: 0x0015CCA4
	public virtual int ᜃ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_007D;
			case 2:
				goto IL_004C;
			case 3:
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
			}
			if (true)
			{
			}
			if (this.ᜉ == null)
			{
				num = 3;
			}
			else
			{
				num = 2;
			}
		}
		IL_004C:
		int num2 = this.ᜉ.GetHashCode();
		goto IL_0080;
		IL_007D:
		num2 = 0;
		IL_0080:
		int num3 = num2;
		num3 = (num3 * 397) ^ (int)this.ᜊ;
		return (num3 * 397) ^ (int)this.ᜋ;
	}

	// Token: 0x06001589 RID: 5513 RVA: 0x0015DD54 File Offset: 0x0015CD54
	internal static spr\u21DA ᜈ(string A_0)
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
		return new spr\u21DA(A_0, CssValueType.Identifier, CssUnitType.None);
	}

	// Token: 0x0600158A RID: 5514 RVA: 0x0015DD98 File Offset: 0x0015CD98
	internal static spr\u21DA ᜇ(string A_0)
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
		return new spr\u21DA(A_0, CssValueType.String, CssUnitType.None);
	}

	// Token: 0x0600158B RID: 5515 RVA: 0x0015DDDC File Offset: 0x0015CDDC
	internal static spr\u21DA ᜁ(double A_0)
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
		return new spr\u21DA(A_0, CssValueType.Number, CssUnitType.None);
	}

	// Token: 0x0600158C RID: 5516 RVA: 0x0015DE24 File Offset: 0x0015CE24
	internal static spr\u21DA ᜀ(double A_0)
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
		return new spr\u21DA(A_0, CssValueType.Percentage, CssUnitType.None);
	}

	// Token: 0x0600158D RID: 5517 RVA: 0x0015DE6C File Offset: 0x0015CE6C
	internal static spr\u21DA ᜂ(double A_0, CssUnitType A_1)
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
		return new spr\u21DA(A_0, CssValueType.Length, A_1);
	}

	// Token: 0x0600158E RID: 5518 RVA: 0x0015DEB4 File Offset: 0x0015CEB4
	internal static spr\u21DA ᜁ(sprᨢ A_0)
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
		return new spr\u21DA(A_0, CssValueType.Complex, CssUnitType.None);
	}

	// Token: 0x0600158F RID: 5519 RVA: 0x0015DEF8 File Offset: 0x0015CEF8
	internal static spr\u21DA ᜀ(double A_0, double A_1, double A_2, double A_3, CssUnitType A_4)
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
		return spr\u21DA.ᜀ(new sprᨢ(4)
		{
			spr\u21DA.ᜂ(A_0, A_4),
			spr\u21DA.ᜂ(A_1, A_4),
			spr\u21DA.ᜂ(A_2, A_4),
			spr\u21DA.ᜂ(A_3, A_4)
		});
	}

	// Token: 0x06001590 RID: 5520 RVA: 0x0015DF7C File Offset: 0x0015CF7C
	internal static spr\u21DA ᜀ(sprᨢ A_0)
	{
		sprᨢ sprᨢ;
		for (;;)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0191:
				num = 12;
				break;
			default:
				if (false)
				{
				}
				sprᨢ = new sprᨢ(A_0);
				num = 2;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0108;
				case 1:
					num = 8;
					continue;
				case 2:
					if (sprᨢ.Count == 4)
					{
						num = 16;
						continue;
					}
					goto IL_01A6;
				case 3:
					goto IL_00E6;
				case 4:
					sprᨢ.RemoveAt(3);
					num = 6;
					continue;
				case 5:
					num = 15;
					continue;
				case 6:
					goto IL_01A6;
				case 7:
					if (sprᨢ.Count == 3)
					{
						num = 1;
						continue;
					}
					goto IL_00A4;
				case 8:
					if (sprᨢ.ᜀ(0).Equals(sprᨢ.ᜀ(2)))
					{
						goto IL_0191;
					}
					goto IL_00A4;
				case 9:
					sprᨢ.RemoveAt(1);
					num = 3;
					continue;
				case 10:
					if (sprᨢ.Count != 1)
					{
						num = 0;
						continue;
					}
					goto IL_01E1;
				case 11:
					goto IL_00A4;
				case 12:
					if (true)
					{
					}
					sprᨢ.RemoveAt(2);
					num = 11;
					continue;
				case 13:
					if (sprᨢ.ᜀ(1).Equals(sprᨢ.ᜀ(3)))
					{
						num = 4;
						continue;
					}
					goto IL_01A6;
				case 14:
					if (sprᨢ.Count == 2)
					{
						num = 5;
						continue;
					}
					goto IL_00E6;
				case 15:
					if (sprᨢ.ᜀ(0).Equals(sprᨢ.ᜀ(1)))
					{
						num = 9;
						continue;
					}
					goto IL_00E6;
				case 16:
					num = 13;
					continue;
				}
				break;
				IL_00A4:
				num = 14;
				continue;
				IL_00E6:
				num = 10;
				continue;
				IL_01A6:
				num = 7;
			}
		}
		IL_0108:
		return spr\u21DA.ᜁ(sprᨢ);
		IL_01E1:
		return new spr\u21DA(sprᨢ.ᜀ(0).ᜈ(), sprᨢ.ᜀ(0).ᜆ(), sprᨢ.ᜀ(0).ᜅ());
	}

	// Token: 0x06001591 RID: 5521 RVA: 0x0015E194 File Offset: 0x0015D194
	internal static spr\u21DA ᜀ(string A_0, string A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num2 = 1;
			sprᨢ sprᨢ;
			for (;;)
			{
				IEnumerator enumerator;
				Regex regex;
				switch (num2)
				{
				case 0:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 3;
								continue;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								Match match = (Match)enumerator.Current;
								sprᨢ.Add(new spr\u21DA(match.Value));
								num2 = 4;
								continue;
							}
							case 3:
								goto IL_00E8;
							}
							IL_00C2:
							num2 = 2;
							continue;
							goto IL_00C2;
						}
						IL_00E8:
						goto IL_0146;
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
									disposable.Dispose();
									num2 = 2;
									continue;
								case 1:
									if (disposable != null)
									{
										num2 = 0;
										continue;
									}
									goto IL_0132;
								case 2:
									goto IL_0130;
								}
								break;
							}
						}
						IL_0130:
						IL_0132:;
					}
					goto IL_0133;
				case 2:
					if (!spr\u1CC6.ᜀ(A_0, ClipboardData.b("ཨѪ\u036c\u1b6e屰ᕲᑴ\u1a76ၸ\u177aѼ", num)))
					{
						num2 = 6;
						continue;
					}
					num2 = 4;
					continue;
				case 3:
					IL_013F:
					regex = spr\u21DA.ᜍ;
					goto IL_0190;
				case 4:
					regex = spr\u21DA.ᜎ;
					goto IL_0190;
				case 5:
					num2 = 2;
					continue;
				case 6:
					goto IL_0133;
				}
				if (spr\u21DA.ᜀ(A_0))
				{
					num2 = 5;
					continue;
				}
				goto IL_01DA;
				IL_0133:
				num2 = 3;
				continue;
				IL_0190:
				Regex regex2 = regex;
				MatchCollection matchCollection = regex2.Matches(A_1);
				sprᨢ = new sprᨢ(matchCollection.Count);
				enumerator = matchCollection.GetEnumerator();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_013F;
				default:
					if (false)
					{
					}
					num2 = 0;
					break;
				}
			}
			IL_0146:
			return spr\u21DA.ᜁ(sprᨢ);
			IL_01DA:
			return new spr\u21DA(A_1);
		}
		}
	}

	// Token: 0x06001592 RID: 5522 RVA: 0x0015E394 File Offset: 0x0015D394
	private spr\u21DA(object A_0, CssValueType A_1, CssUnitType A_2)
	{
		this.ᜉ = A_0;
		this.ᜊ = A_1;
		this.ᜋ = A_2;
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x0015E3BC File Offset: 0x0015D3BC
	private spr\u21DA(string A_0)
	{
		if (this.ᜆ(A_0))
		{
			return;
		}
		string text = A_0.ToLower();
		if (this.ᜅ(text))
		{
			return;
		}
		if (this.ᜃ(text))
		{
			return;
		}
		if (this.ᜂ(text))
		{
			return;
		}
		if (this.ᜁ(text))
		{
			return;
		}
		this.ᜉ = A_0;
		this.ᜊ = CssValueType.Identifier;
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x0015E420 File Offset: 0x0015D420
	private bool ᜆ(string A_0)
	{
		int num = 7;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				num2 = 2;
				continue;
			case 1:
				goto IL_00B9;
			case 2:
				if (A_0.StartsWith(ClipboardData.b("佬", num)))
				{
					goto IL_00DC;
				}
				return false;
			case 3:
				goto IL_0081;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DC;
				default:
					if (false)
					{
					}
					if (A_0.Length > 1)
					{
						num2 = 1;
						continue;
					}
					return false;
				}
				break;
			}
			if (!A_0.StartsWith(ClipboardData.b("䩬", num)))
			{
				num2 = 0;
				continue;
			}
			IL_0081:
			num2 = 4;
			continue;
			IL_00DC:
			num2 = 3;
		}
		IL_00B9:
		this.ᜉ = A_0.Substring(1, A_0.Length - 2);
		this.ᜊ = CssValueType.String;
		return true;
	}

	// Token: 0x06001595 RID: 5525 RVA: 0x0015E518 File Offset: 0x0015D518
	private bool ᜅ(string A_0)
	{
		Color color;
		for (;;)
		{
			color = spr\u21DA.ᜄ(A_0);
			if (!color.IsEmpty)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_004F;
			}
		}
		if (true)
		{
		}
		this.ᜉ = color;
		this.ᜊ = CssValueType.Color;
		return true;
		IL_004F:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06001596 RID: 5526 RVA: 0x0015E57C File Offset: 0x0015D57C
	internal static Color ᜄ(string A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			Match match;
			string value;
			for (;;)
			{
				A_0 = A_0.ToLower();
				match = spr\u21DA.ᜇ.Match(A_0);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0245;
						}
						if (true)
						{
						}
						if (false)
						{
						}
						Group group = match.Groups[1];
						num2 = 3;
						continue;
					}
					case 1:
						if (match.Success)
						{
							num2 = 0;
							continue;
						}
						num2 = 4;
						continue;
					case 2:
						goto IL_01DB;
					case 3:
					{
						Group group;
						if (group.Success)
						{
							num2 = 7;
							continue;
						}
						goto IL_00A8;
					}
					case 4:
						if (A_0.EndsWith(ClipboardData.b("ᕱٳ፵ŷ", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_0257;
					case 5:
						A_0 = A_0.Substring(0, A_0.Length - ClipboardData.b("ᕱٳ፵ŷ", num).Length) + ClipboardData.b("ᕱٳ\u1775ŷ", num);
						num2 = 2;
						continue;
					case 6:
						if (value.Length == 6)
						{
							num2 = 8;
							continue;
						}
						goto IL_012F;
					case 7:
					{
						Group group;
						value = group.Value;
						num2 = 6;
						continue;
					}
					case 8:
						goto IL_0194;
					}
					break;
				}
			}
			IL_00A8:
			int num3 = spr\u21DA.ᜀ(match.Groups[2].Value, match.Groups[3].Success);
			int num4 = spr\u21DA.ᜀ(match.Groups[4].Value, match.Groups[5].Success);
			int num5 = spr\u21DA.ᜀ(match.Groups[6].Value, match.Groups[7].Success);
			return Color.FromArgb(num3, num4, num5);
			IL_012F:
			int num6 = spr\u1CC6.ᜂ(value[0]);
			int num7 = spr\u1CC6.ᜂ(value[1]);
			int num8 = spr\u1CC6.ᜂ(value[2]);
			return Color.FromArgb(num6 * 17, num7 * 17, num8 * 17);
			IL_0194:
			goto IL_0245;
			IL_01DB:
			goto IL_0257;
			IL_0245:
			return Color.FromArgb(-16777216 + sprᜌ.ᜄ(value));
			IL_0257:
			return Color.FromName(A_0);
		}
		}
	}

	// Token: 0x06001597 RID: 5527 RVA: 0x0015E7E8 File Offset: 0x0015D7E8
	private static int ᜀ(string A_0, bool A_1)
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
		double num = sprᜌ.ᜏ(A_0) * (A_1 ? 2.55 : 1.0);
		return spr\u2109.ᜂ(spr\u2109.ᜁ(num, 0.0, 255.0));
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x0015E864 File Offset: 0x0015D864
	private bool ᜃ(string A_0)
	{
		int num = 12;
		int num2 = 7;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				return true;
			case 1:
				if (this.ᜀ(A_0, ClipboardData.b("ɱs", num), CssUnitType.Pt))
				{
					num2 = 5;
					continue;
				}
				num2 = 3;
				continue;
			case 2:
				if (this.ᜀ(A_0, ClipboardData.b("ᅱᥳ", num), CssUnitType.Cm))
				{
					num2 = 11;
					continue;
				}
				goto IL_016E;
			case 3:
				if (!this.ᜀ(A_0, ClipboardData.b("ɱ\u1773", num), CssUnitType.Pc))
				{
					num2 = 10;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_016E;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 4:
				return true;
			case 5:
				return true;
			case 6:
				if (this.ᜀ(A_0, ClipboardData.b("άᥳ", num), CssUnitType.Mm))
				{
					num2 = 0;
					continue;
				}
				num2 = 1;
				continue;
			case 8:
				return true;
			case 9:
				return true;
			case 10:
				if (this.ᜀ(A_0, ClipboardData.b("ɱ\u0c73", num), CssUnitType.Px))
				{
					num2 = 8;
					continue;
				}
				return false;
			case 11:
				return true;
			}
			if (this.ᜀ(A_0, ClipboardData.b("\u1b71\u1a73", num), CssUnitType.In))
			{
				num2 = 9;
				continue;
			}
			num2 = 2;
			continue;
			IL_016E:
			num2 = 6;
		}
		return true;
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x0015EA14 File Offset: 0x0015DA14
	private bool ᜀ(string A_0, string A_1, CssUnitType A_2)
	{
		int num = 3;
		double num2;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				if (!double.IsNaN(num2))
				{
					num = 1;
					continue;
				}
				return false;
			case 1:
				goto IL_00BA;
			case 2:
			{
				string text = A_0.Substring(0, A_0.Length - A_1.Length);
				num2 = sprᜌ.ᜍ(text);
				num = 0;
				continue;
			}
			}
			while (A_0.EndsWith(A_1))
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
					goto IL_000A;
				}
			}
			return false;
		}
		IL_00BA:
		this.ᜉ = num2;
		this.ᜊ = CssValueType.Length;
		this.ᜋ = A_2;
		return true;
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x0015EAE0 File Offset: 0x0015DAE0
	private bool ᜂ(string A_0)
	{
		int num = 1;
		int num2 = 1;
		double num3;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				if (!double.IsNaN(num3))
				{
					num2 = 2;
					continue;
				}
				return false;
			case 2:
				goto IL_00C4;
			case 3:
			{
				string text = A_0.Substring(0, A_0.Length - 1);
				num3 = sprᜌ.ᜍ(text);
				num2 = 0;
				continue;
			}
			}
			while (A_0.EndsWith(ClipboardData.b("䉦", num)))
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
					num2 = 3;
					goto IL_0013;
				}
			}
			return false;
		}
		IL_00C4:
		this.ᜉ = num3;
		this.ᜊ = CssValueType.Percentage;
		return true;
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x0015EBB4 File Offset: 0x0015DBB4
	private bool ᜁ(string A_0)
	{
		double num;
		for (;;)
		{
			num = sprᜌ.ᜍ(A_0);
			if (!double.IsNaN(num))
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0046;
			}
		}
		this.ᜉ = num;
		this.ᜊ = CssValueType.Number;
		return true;
		IL_0046:
		if (false)
		{
		}
		if (true)
		{
		}
		return false;
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x0015EC18 File Offset: 0x0015DC18
	internal void ᜀ(StringBuilder A_0)
	{
		int num = 0;
		string text;
		for (;;)
		{
			if (true)
			{
			}
			CssValueType cssValueType = this.ᜊ;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0194;
				case 1:
					if (text.IndexOf(' ') >= 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_0113;
				case 2:
					return;
				case 3:
					switch (cssValueType)
					{
					case CssValueType.Identifier:
						goto IL_0148;
					case CssValueType.Complex:
						goto IL_00E9;
					case CssValueType.ComplexCommaSeparated:
						goto IL_0156;
					case CssValueType.String:
						text = this.ᜂ();
						num2 = 1;
						continue;
					case CssValueType.Color:
						goto IL_006B;
					case CssValueType.Number:
						goto IL_00FF;
					case CssValueType.Length:
						goto IL_011C;
					case CssValueType.Percentage:
						goto IL_0199;
					default:
						num2 = 2;
						continue;
					}
					break;
				}
				break;
			}
		}
		return;
		IL_006B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00FF:
			A_0.Append(sprᜌ.ᜁ(this.ᜉ()));
			return;
		default:
		{
			if (false)
			{
			}
			Color color = this.ᜄ();
			A_0.AppendFormat(ClipboardData.b("䕥፧婩噫᙭䉯\u0f71\u0f73䝵䉷ɹ乻ͽﭿ낁뺃ﺅ몇\uf789", num), color.R, color.G, color.B);
			return;
		}
		}
		IL_00E9:
		this.ᜀ(A_0, ClipboardData.b("䙥", num));
		return;
		IL_0113:
		A_0.Append(text);
		return;
		IL_011C:
		A_0.AppendFormat(ClipboardData.b("ᵥ塧ᝩᝫ彭൯", num), sprᜌ.ᜁ(this.ᜉ()), spr\u21DA.ᜀ(this.ᜋ));
		return;
		IL_0148:
		A_0.Append(this.ᜉ);
		return;
		IL_0156:
		this.ᜀ(A_0, ClipboardData.b("䩥䡧", num));
		return;
		IL_0194:
		A_0.AppendFormat(ClipboardData.b("䅥፧婩ᅫ䥭", num), text);
		return;
		IL_0199:
		A_0.AppendFormat(ClipboardData.b("ᵥ塧ᝩ䥫", num), sprᜌ.ᜁ(this.ᜉ()));
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x0015EDE0 File Offset: 0x0015DDE0
	private void ᜀ(StringBuilder A_0, string A_1)
	{
		for (;;)
		{
			sprᨢ sprᨢ = this.ᜀ();
			int num = 5;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					goto IL_0061;
				case 1:
					sprᨢ.ᜀ(0).ᜀ(A_0);
					num2 = 1;
					num = 0;
					continue;
				case 2:
					goto IL_0069;
				case 3:
					goto IL_0061;
				case 4:
					goto IL_007A;
				case 5:
					if (sprᨢ.Count <= 0)
					{
						return;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0069;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				}
				break;
				IL_0061:
				num = 2;
				continue;
				IL_0069:
				if (num2 >= sprᨢ.Count)
				{
					num = 4;
				}
				else
				{
					A_0.Append(A_1);
					sprᨢ.ᜀ(num2).ᜀ(A_0);
					num2++;
					num = 3;
				}
			}
		}
		IL_007A:
		if (true)
		{
		}
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x0015EEC0 File Offset: 0x0015DEC0
	private static string ᜀ(CssUnitType A_0)
	{
		int num = 6;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00BC;
				case 1:
					switch (A_0)
					{
					case CssUnitType.In:
						goto IL_0093;
					case CssUnitType.Cm:
						goto IL_00FD;
					case CssUnitType.Mm:
						goto IL_00EE;
					case CssUnitType.Pt:
						goto IL_0084;
					case CssUnitType.Pc:
						goto IL_00BE;
					case CssUnitType.Px:
						goto IL_0075;
					case CssUnitType.Em:
						goto IL_00A2;
					case CssUnitType.Ex:
						goto IL_00CD;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0084;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					}
					break;
				case 2:
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_0075:
		return ClipboardData.b("ᱫ᙭", num);
		IL_0084:
		return ClipboardData.b("ᱫ\u1a6d", num);
		IL_0093:
		return ClipboardData.b("իm", num);
		IL_00A2:
		return ClipboardData.b("५\u036d", num);
		IL_00BC:
		return "";
		IL_00BE:
		return ClipboardData.b("ᱫ൭", num);
		IL_00CD:
		if (true)
		{
		}
		return ClipboardData.b("५᙭", num);
		IL_00EE:
		return ClipboardData.b("ū\u036d", num);
		IL_00FD:
		return ClipboardData.b("ཫ\u036d", num);
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x0015EFE0 File Offset: 0x0015DFE0
	internal string ᜂ()
	{
		int num = 2;
		for (;;)
		{
			IL_0012:
			switch (num)
			{
			case 0:
				while (this.ᜊ == CssValueType.String)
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
						num = 1;
						goto IL_0012;
					}
				}
				goto IL_0087;
			case 1:
				goto IL_0085;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				num = 0;
				continue;
			}
			if (this.ᜊ == CssValueType.Identifier)
			{
				break;
			}
			num = 3;
		}
		IL_003A:
		return (string)this.ᜉ;
		IL_0085:
		goto IL_003A;
		IL_0087:
		return string.Empty;
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x0015F07C File Offset: 0x0015E07C
	internal sprᨢ ᜀ()
	{
		int num = 2;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 0:
				while (this.ᜊ == CssValueType.ComplexCommaSeparated)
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
						num = 1;
						goto IL_000A;
					}
				}
				goto IL_0088;
			case 1:
				goto IL_0086;
			case 3:
				num = 0;
				continue;
			}
			if (this.ᜊ == CssValueType.Complex)
			{
				break;
			}
			num = 3;
		}
		IL_0033:
		return (sprᨢ)this.ᜉ;
		IL_0086:
		goto IL_0033;
		IL_0088:
		return null;
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x0015F114 File Offset: 0x0015E114
	internal double ᜉ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜊ == CssValueType.Percentage)
				{
					goto IL_003B;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0031;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			case 2:
				goto IL_006A;
			case 3:
				num = 4;
				continue;
			case 4:
				if (this.ᜊ == CssValueType.Length)
				{
					num = 2;
					continue;
				}
				goto IL_00A6;
			case 5:
				num = 0;
				continue;
			}
			goto IL_0028;
			IL_0031:
			num = 5;
			continue;
			IL_0028:
			if (this.ᜊ != CssValueType.Number)
			{
				goto IL_0031;
			}
			break;
		}
		IL_003B:
		return (double)this.ᜉ;
		IL_006A:
		goto IL_003B;
		IL_00A6:
		if (true)
		{
		}
		return 0.0;
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x0015F1D8 File Offset: 0x0015E1D8
	internal double ᜁ(CssUnitType A_0)
	{
		for (;;)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0031;
				case 2:
					if (this.ᜊ == CssValueType.Number)
					{
						num = 3;
						continue;
					}
					goto IL_00B8;
				case 3:
					goto IL_008F;
				}
				if (this.ᜊ == CssValueType.Length)
				{
					num = 0;
				}
				else
				{
					num = 2;
				}
			}
			IL_0031:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0051;
			}
		}
		IL_0051:
		if (false)
		{
		}
		double num2 = spr\u21DA.ᜁ((double)this.ᜉ, this.ᜋ);
		return spr\u21DA.ᜀ(num2, A_0);
		IL_008F:
		if (true)
		{
		}
		double num3 = spr\u21DA.ᜁ((double)this.ᜉ, CssUnitType.Px);
		return spr\u21DA.ᜀ(num3, A_0);
		IL_00B8:
		return 0.0;
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x0015F2A8 File Offset: 0x0015E2A8
	internal double ᜀ(CssUnitType A_0, double A_1)
	{
		if (this.ᜊ != CssValueType.Percentage)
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
				if (false)
				{
				}
				return this.ᜁ(A_0);
			}
		}
		return (double)this.ᜉ * A_1 / 100.0;
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x0015F310 File Offset: 0x0015E310
	internal Color ᜄ()
	{
		if (this.ᜊ == CssValueType.Color)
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
				if (true)
				{
				}
				return (Color)this.ᜉ;
			}
		}
		return Color.Black;
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x0015F368 File Offset: 0x0015E368
	internal object ᜈ()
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

	// Token: 0x060015A6 RID: 5542 RVA: 0x0015F3AC File Offset: 0x0015E3AC
	internal CssValueType ᜆ()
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
		return this.ᜊ;
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x0015F3F0 File Offset: 0x0015E3F0
	internal CssUnitType ᜅ()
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
		return this.ᜋ;
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x0015F434 File Offset: 0x0015E434
	internal bool ᜇ()
	{
		if (this.ᜊ != CssValueType.Length)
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
				if (true)
				{
				}
				return this.ᜊ == CssValueType.Number;
			}
		}
		return true;
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x0015F488 File Offset: 0x0015E488
	internal bool ᜁ()
	{
		int num = 1;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 0:
				while (this.ᜊ != CssValueType.Number)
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
						num = 3;
						goto IL_000A;
					}
				}
				return true;
			case 2:
				num = 0;
				continue;
			case 3:
				goto IL_0084;
			}
			if (true)
			{
			}
			if (this.ᜊ == CssValueType.Length)
			{
				return true;
			}
			num = 2;
		}
		IL_0084:
		return this.ᜊ == CssValueType.Percentage;
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x0015F51C File Offset: 0x0015E51C
	private static double ᜁ(double A_0, CssUnitType A_1)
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
		return A_0 / spr\u21DA.ᜈ[(int)A_1];
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x0015F560 File Offset: 0x0015E560
	private static double ᜀ(double A_0, CssUnitType A_1)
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
		return A_0 * spr\u21DA.ᜈ[(int)A_1];
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x0015F5A4 File Offset: 0x0015E5A4
	private static bool ᜀ(string A_0)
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
		return spr\u21DA.ᜌ.Contains(A_0);
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x0015F5EC File Offset: 0x0015E5EC
	static spr\u21DA()
	{
		int num = 0;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u21DA.ᜇ = new Regex(ClipboardData.b("㡥䁧啩噫䙭佯䡱坳幵⍷䩹养䝽\ue17f꾁\ue283\udb85\uf387릉\uf18bꚍ꾏ꢑ쾓ꚕ떗ꎙﶛ뎝욟ﾡ\udfa3閥햧莩鎫螭馯캱鲳覵芷좹\udbbb\udcbd鲿\ueac1飃뗅\ue2c7\ue2c9韋\ue3cd\ufbcf近\uebd3諕볗\uf1d9\uf4db\ue1dd\udadf뻡쫣뫥賧샩엫퇭\ud9ef\udaf1퇳\udff5쟷\ua6f9迻퓽⳿币眃Ⰵ\u2007儉ℋ┍䴏ⴑ䠓爕㌗㈙⌛␝簟డ砣䈥ȧ\u0329ጫܭᠯᜱᴳव搷䤹ᘻሽ᰿ㅁ湃湅ፇ杉杋ፍ潏๑こ絕灗教晛ɝ也㹡c䱥䅧啩䕫䙭啯孱䭳⩵୷偹⁻坽\ua97fꮁꂃ", num), RegexOptions.Compiled);
		spr\u21DA.ᜈ = new double[] { 1.0, 1.0, 2.54, 25.4, 72.0, 6.0, 96.0 };
		spr\u21DA.ᜍ = new Regex(ClipboardData.b("ᑥཧࡩに䙭⭯ⱱ⡳彵╷偹⁻坽ﱿ\uf781\uf683\uea85풇ꊉ힋킍첏뮑즓법쒗뎙\ue09b벝ﮟﲡ蚣ﮥ芧袩킫覭\uebaf\uecb1鎳\uebb5銷鶹삻\ue5bd麿黁럃\ueac5\ue7c7韉\ue7cb", num), RegexOptions.IgnoreCase);
		spr\u21DA.ᜎ = new Regex(ClipboardData.b("䑥㍧㑩乫㍭婯偱ࡳ兵⍷⑹孻⍽ꩿꖁ\uf883\udd85횇ꚉ톋ꖍ", num));
		spr\u21DA.ᜌ = sprᡕ.ᜀ();
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥ१३ݫ७ɯᵱųᡵᱷ坹౻ᅽ\uf37f\ueb81\uf083\uef85\ue787\ue489", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥ१३ݫ७ɯᵱųᡵᱷ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影\u1773\u1975ᑷᕹ\u0e7b", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影ݳٵ\u1977\u1979ᕻၽ\ue77f", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影ݳɵŷᙹ\u197b", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影s\u1975ࡷ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影ٳήίቹࡻ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影ᙳ\u1975౷\u0e79፻\u137d", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影ᡳ፵ṷ\u0e79", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ影ͳήᱷ\u0e79ᑻ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ѥݧᡩ\u086b୭ɯ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("եݧѩᡫ୭ṯٱ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("եݧὩɫ\u1a6dᕯq女ήᙷ\u1979\u0e7b᭽\ued7f\ue781\uea83\uf285", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("եݧὩɫ\u1a6dᕯq女ѵᵷॹ\u197b\u0a7d", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("եᵧཀྵ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("եᵧᡩὫŭɯ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("eݧѩᡫ䍭ᙯ፱ᥳήᑷ\u0379", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("eݧѩᡫ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("\u0a65ŧᥩᡫ䍭\u036fٱ൳\u1a75ᵷ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("\u0b65१ᡩ୫ݭṯ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("॥ᵧṩkݭṯ\u1771", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ᙥ१\u0e69\u086bݭṯᕱ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ᙥ१ὩὫ୭", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ᙥѧ୩ᕫ䍭ᑯݱٳήᙷᵹ", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ᝥᵧթᡫ୭\u036f", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ᕥŧ\u1069५", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ብ൧ቩᡫ䍭ᑯ\u1771\u1773\u1975\u0a77᭹ࡻ\u177d\uef7f\uec81", num), null);
		spr\u21DA.ᜌ.Add(ClipboardData.b("ၥݧ\u0369ཫ୭嵯ᑱᕳ᭵ᅷᙹջ", num), null);
	}

	// Token: 0x040019CC RID: 6604
	private const int ᜀ = 1;

	// Token: 0x040019CD RID: 6605
	private const int ᜁ = 2;

	// Token: 0x040019CE RID: 6606
	private const int ᜂ = 3;

	// Token: 0x040019CF RID: 6607
	private const int ᜃ = 4;

	// Token: 0x040019D0 RID: 6608
	private const int ᜄ = 5;

	// Token: 0x040019D1 RID: 6609
	private const int ᜅ = 6;

	// Token: 0x040019D2 RID: 6610
	private const int ᜆ = 7;

	// Token: 0x040019D3 RID: 6611
	private static readonly Regex ᜇ;

	// Token: 0x040019D4 RID: 6612
	private static readonly double[] ᜈ;

	// Token: 0x040019D5 RID: 6613
	private object ᜉ;

	// Token: 0x040019D6 RID: 6614
	private CssValueType ᜊ;

	// Token: 0x040019D7 RID: 6615
	private CssUnitType ᜋ;

	// Token: 0x040019D8 RID: 6616
	private static readonly IDictionary ᜌ;

	// Token: 0x040019D9 RID: 6617
	private static readonly Regex ᜍ;

	// Token: 0x040019DA RID: 6618
	private static readonly Regex ᜎ;
}
