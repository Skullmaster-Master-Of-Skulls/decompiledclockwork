using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using Spire.Xls;
using Spire.Xls.Core.FormatParser.FormatTokens;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004B2 RID: 1202
[DefaultMember("Item")]
internal class sprᨠ : XlsObject
{
	// Token: 0x06004A40 RID: 19008 RVA: 0x002CE0A4 File Offset: 0x002CD0A4
	private sprᨠ(spr\u2158 A_0, object A_1)
	{
		this.ᜊ = -1;
		this.ᜋ = -1;
		this.ᜌ = -1;
		this.ᜐ = -1;
		this.\u1715 = -1;
		this.\u1716 = -1;
		base..ctor(A_0, A_1);
	}

	// Token: 0x06004A41 RID: 19009 RVA: 0x002CE0E4 File Offset: 0x002CD0E4
	public sprᨠ(spr\u2158 A_0, object A_1, List<sprἏ> A_2)
	{
		int num = 11;
		this.ᜊ = -1;
		this.ᜋ = -1;
		this.ᜌ = -1;
		this.ᜐ = -1;
		this.\u1715 = -1;
		this.\u1716 = -1;
		base..ctor(A_0, A_1);
		if (A_2 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("㕀ⱂ⹄≆❈㡊", num));
		}
		this.ᜈ = new List<sprἏ>(A_2);
		this.ᜊ();
	}

	// Token: 0x06004A42 RID: 19010 RVA: 0x002CE158 File Offset: 0x002CD158
	public void ᜊ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00F6:
			goto IL_0325;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			IL_0030:
			switch (num)
			{
			case 0:
			{
				sprᲸ sprᲸ;
				this.\u171C = sprᲸ.ᜁ();
				num = 19;
				continue;
			}
			case 1:
				this.\u171A = this.ᜈ();
				num = 20;
				continue;
			case 3:
				goto IL_021D;
			case 4:
			{
				sprᲸ sprᲸ = this.ᜈ[0] as sprᲸ;
				num = 16;
				continue;
			}
			case 5:
				if (this.ᜊ > 0)
				{
					num = 18;
					continue;
				}
				goto IL_01A7;
			case 6:
				this.ᜎ = this.ᜄ();
				this.ᜏ = this.ᜃ();
				this.ᜂ();
				num = 11;
				continue;
			case 7:
				goto IL_01A7;
			case 8:
				if (this.ᜈ.Count > 0)
				{
					num = 4;
					continue;
				}
				return;
			case 9:
				if (this.ᜑ() == CellFormatType.Number)
				{
					num = 1;
					continue;
				}
				goto IL_0122;
			case 10:
				if (this.ᜑ() == CellFormatType.Number)
				{
					num = 6;
					continue;
				}
				num = 17;
				continue;
			case 11:
				goto IL_02C5;
			case 12:
				goto IL_02C5;
			case 13:
				goto IL_02C5;
			case 14:
				return;
			case 15:
				goto IL_00F6;
			case 16:
			{
				sprᲸ sprᲸ;
				if (sprᲸ != null)
				{
					num = 0;
					continue;
				}
				return;
			}
			case 17:
				if (this.ᜑ() == CellFormatType.DateTime)
				{
					num = 21;
					continue;
				}
				this.ᜎ = -1;
				this.ᜏ = -1;
				num = 13;
				continue;
			case 18:
				this.\u1715 = this.ᜊ - 1;
				num = 7;
				continue;
			case 19:
				return;
			case 20:
				goto IL_0122;
			case 21:
				this.ᜀ();
				this.ᜊ = -1;
				this.ᜑ = false;
				num = 12;
				continue;
			case 22:
				this.ᜂ();
				this.\u1715 = this.\u1712 - 1;
				num = 15;
				continue;
			case 23:
				if (this.ᜋ > 0)
				{
					num = 24;
					continue;
				}
				num = 25;
				continue;
			case 24:
				this.\u1715 = (this.\u1716 = this.ᜋ - 1);
				num = 3;
				continue;
			case 25:
				if (this.ᜑ)
				{
					num = 22;
					continue;
				}
				goto IL_0325;
			}
			if (this.ᜉ)
			{
				num = 14;
				continue;
			}
			this.ᜇ();
			this.ᜌ = this.ᜅ();
			this.ᜍ = this.ᜁ(this.ᜌ + 1);
			num = 10;
			continue;
			IL_0122:
			this.ᜉ = true;
			if (true)
			{
			}
			num = 8;
			continue;
			IL_01A7:
			num = 9;
			continue;
			IL_02C5:
			int num2 = this.\u1712();
			this.\u1716 = num2 - 1;
			this.\u1715 = num2 - 1;
			num = 23;
		}
		return;
		IL_021D:
		IL_0325:
		num = 5;
		goto IL_0030;
	}

	// Token: 0x06004A43 RID: 19011 RVA: 0x002CE4B4 File Offset: 0x002CD4B4
	private bool ᜈ()
	{
		for (;;)
		{
			IL_0030:
			int num = 0;
			int num2 = this.\u1715 - 1;
			for (;;)
			{
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (this.ᜂ(num + 1) is spr\u20C6)
						{
							num3 = 8;
							continue;
						}
						goto IL_0045;
					case 1:
						num3 = 6;
						continue;
					case 2:
						return false;
					case 3:
						goto IL_00C1;
					case 4:
						goto IL_00C1;
					case 5:
						if (num >= num2)
						{
							num3 = 2;
							continue;
						}
						num3 = 9;
						continue;
					case 6:
						if (this.ᜂ(num - 1) is spr\u20C6)
						{
							num3 = 7;
							continue;
						}
						goto IL_0045;
					case 7:
						if (true)
						{
						}
						num3 = 0;
						continue;
					case 8:
						goto IL_007B;
					case 9:
						if (this.ᜂ(num).ᜀ() == TokenType.ThousandsSeparator)
						{
							num3 = 1;
							continue;
						}
						goto IL_0045;
					}
					goto IL_0030;
					IL_0045:
					num++;
					num3 = 3;
					continue;
					IL_00C1:
					num3 = 5;
				}
				IL_007B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0091;
				}
			}
		}
		IL_0091:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x06004A44 RID: 19012 RVA: 0x002CE5DC File Offset: 0x002CD5DC
	private void ᜇ()
	{
		int num = 16;
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				this.\u171B = false;
				int num2 = 0;
				int num3 = this.\u1712();
				int num4 = 29;
				for (;;)
				{
					sprᩆ sprᩆ;
					switch (num4)
					{
					case 0:
						num4 = 15;
						continue;
					case 1:
						if (this.ᜊ < 0)
						{
							num4 = 16;
							continue;
						}
						this.\u171B = true;
						num4 = 24;
						continue;
					case 2:
					{
						spr\u20C6 spr_u20C;
						spr_u20C.ᜁ(true);
						flag = true;
						num4 = 25;
						continue;
					}
					case 3:
					{
						if (num2 >= num3)
						{
							num4 = 22;
							continue;
						}
						sprἏ sprἏ = this.ᜂ(num2);
						TokenType tokenType = sprἏ.ᜀ();
						num4 = 23;
						continue;
					}
					case 4:
						goto IL_0186;
					case 5:
						goto IL_0280;
					case 6:
					{
						if (this.\u1717 != null)
						{
							num4 = 4;
							continue;
						}
						sprἏ sprἏ;
						this.\u1717 = (spr\u262F)sprἏ;
						num4 = 9;
						continue;
					}
					case 7:
						goto IL_018B;
					case 8:
						goto IL_018B;
					case 9:
						goto IL_018B;
					case 10:
						goto IL_02EC;
					case 11:
						goto IL_018B;
					case 12:
						num4 = 18;
						continue;
					case 13:
						goto IL_018B;
					case 14:
						goto IL_01E7;
					case 15:
					{
						TokenType tokenType;
						switch (tokenType)
						{
						case TokenType.AmPm:
							sprᩆ = this.ᜃ(num2);
							num4 = 21;
							continue;
						case TokenType.Color:
						case TokenType.Text:
						case TokenType.Percent:
						case TokenType.General:
						case TokenType.ThousandsSeparator:
						case TokenType.Asterix:
						case TokenType.MilliSecond:
							goto IL_018B;
						case TokenType.Condition:
							num4 = 6;
							continue;
						case TokenType.SignificantDigit:
						case TokenType.InsignificantDigit:
						case TokenType.PlaceReservedDigit:
						{
							if (true)
							{
							}
							sprἏ sprἏ;
							spr\u20C6 spr_u20C = (spr\u20C6)sprἏ;
							num4 = 20;
							continue;
						}
						case TokenType.Scientific:
							this.ᜀ(ref this.ᜋ, num2);
							num4 = 30;
							continue;
						case TokenType.DecimalPoint:
							num4 = 1;
							continue;
						case TokenType.Fraction:
							num4 = 26;
							continue;
						case TokenType.Culture:
							num4 = 27;
							continue;
						default:
							num4 = 12;
							continue;
						}
						break;
					}
					case 16:
						this.ᜀ(ref this.ᜊ, num2);
						num4 = 17;
						continue;
					case 17:
						goto IL_018B;
					case 18:
						goto IL_018B;
					case 19:
						goto IL_018B;
					case 20:
						if (!flag)
						{
							num4 = 2;
							continue;
						}
						goto IL_018B;
					case 21:
						if (sprᩆ != null)
						{
							num4 = 5;
							continue;
						}
						goto IL_018B;
					case 22:
						goto IL_0206;
					case 23:
					{
						TokenType tokenType;
						if (tokenType != TokenType.Minute)
						{
							num4 = 0;
							continue;
						}
						this.ᜀ(num2);
						num4 = 7;
						continue;
					}
					case 24:
						goto IL_018B;
					case 25:
						goto IL_018B;
					case 26:
						if (this.ᜐ < 0)
						{
							num4 = 28;
							continue;
						}
						this.ᜑ = false;
						num4 = 13;
						continue;
					case 27:
					{
						if (this.\u1718 != null)
						{
							num4 = 10;
							continue;
						}
						sprἏ sprἏ;
						this.\u1718 = (sprᲸ)sprἏ;
						num4 = 19;
						continue;
					}
					case 28:
						this.ᜐ = num2;
						this.ᜑ = true;
						num4 = 11;
						continue;
					case 29:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0280;
						}
						if (false)
						{
						}
						goto IL_01E7;
					case 30:
						goto IL_018B;
					}
					break;
					IL_018B:
					num2++;
					num4 = 14;
					continue;
					IL_01E7:
					num4 = 3;
					continue;
					IL_0280:
					sprᩆ.ᜀ(true);
					num4 = 8;
				}
			}
			IL_0186:
			throw new FormatException(RecordTableEnumerator.b("Ʌ㵇㩉⁋❍㍏㍑⁓㍕㱗穙㽛ㅝ\u0e5f١\u0d63ብŧթɫ乭ݯ፱ݳ噵ṷᕹॻၽ\ue47fꊁ\ued83\ue885ꢇﺉ\ue48b\ueb8d낏\ue191\uf193\uf595\uec97\uf399\uf39b\uf09d躟", num));
			IL_0206:
			this.ᜆ();
			return;
			IL_02EC:
			throw new FormatException(RecordTableEnumerator.b("Ʌ㵇㩉⁋❍㍏㍑⁓㍕㱗穙㽛⭝\u0c5fᙡᅣᑥ൧䩩իmᙯᵱٳ᭵\u1977\u0e79ᕻᅽ\uee7fꊁ\uf383\ue785ﮇꪉ\uea8b\ue18d\ue58fﲑ\uf093뚕\uf197\uf499벛\uea9d좟잡蒣향춧즩\ud8ab잭\udfaf\udcb1骳", num));
		}
	}

	// Token: 0x06004A45 RID: 19013 RVA: 0x002CE9EC File Offset: 0x002CD9EC
	private void ᜆ()
	{
		int num = 5;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				num2 = this.\u1712() - 1;
				num = 3;
				continue;
			case 1:
			{
				spr\u20C6 spr_u20C;
				if (spr_u20C != null)
				{
					if (true)
					{
					}
					num = 10;
					continue;
				}
				goto IL_0052;
			}
			case 2:
			{
				sprẪ sprẪ;
				sprẪ.ᜀ(true);
				num = 8;
				continue;
			}
			case 3:
				goto IL_0098;
			case 4:
				return;
			case 6:
				goto IL_0098;
			case 7:
			{
				sprẪ sprẪ;
				if (sprẪ != null)
				{
					num = 2;
					continue;
				}
				return;
			}
			case 8:
				goto IL_0052;
			case 9:
				if (num2 <= this.ᜊ)
				{
					num = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0056;
				default:
				{
					if (false)
					{
					}
					spr\u20C6 spr_u20C = this.ᜈ[num2] as spr\u20C6;
					num = 1;
					continue;
				}
				}
				break;
			case 10:
			{
				spr\u20C6 spr_u20C;
				sprẪ sprẪ = spr_u20C as sprẪ;
				num = 7;
				continue;
			}
			}
			if (this.ᜊ >= 0)
			{
				num = 0;
				continue;
			}
			break;
			IL_0056:
			num = 6;
			continue;
			IL_0052:
			num2--;
			goto IL_0056;
			IL_0098:
			num = 9;
		}
	}

	// Token: 0x06004A46 RID: 19014 RVA: 0x002CEB2C File Offset: 0x002CDB2C
	public sprᩆ ᜃ(int A_0)
	{
		sprἏ sprἏ;
		for (;;)
		{
			int num = A_0;
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0066;
				case 1:
					goto IL_00C0;
				case 2:
					goto IL_0045;
				case 3:
					num += this.\u1712();
					num2 = 2;
					continue;
				case 4:
					if (sprἏ.ᜀ() == TokenType.Hour)
					{
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 5:
					if (num < 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0045;
				case 6:
					if (num == A_0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0068;
				case 7:
					goto IL_0068;
				}
				break;
				IL_0045:
				sprἏ = this.ᜂ(num);
				num2 = 4;
				continue;
				IL_0068:
				num--;
				num2 = 5;
			}
		}
		IL_0066:
		return (sprᩆ)sprἏ;
		IL_00C0:
		IL_00DB:
		return null;
	}

	// Token: 0x06004A47 RID: 19015 RVA: 0x002CEC18 File Offset: 0x002CDC18
	public string ᜂ(double A_0)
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
		return this.ᜀ(A_0, false);
	}

	// Token: 0x06004A48 RID: 19016 RVA: 0x002CEC5C File Offset: 0x002CDC5C
	public string ᜀ(string A_0)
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
		return this.ᜀ(A_0, false);
	}

	// Token: 0x06004A49 RID: 19017 RVA: 0x002CECA0 File Offset: 0x002CDCA0
	public string ᜀ(double A_0, bool A_1)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				this.ᜊ();
				this.ᜀ(ref A_0, A_1);
				int num = 20;
				for (;;)
				{
					double num5;
					bool flag;
					string text;
					int num7;
					switch (num)
					{
					case 0:
						if (this.ᜊ > 0)
						{
							num = 23;
							continue;
						}
						goto IL_02CC;
					case 1:
					{
						int num2 = this.ᜏ - 1;
						double num3;
						num3 *= Math.Pow(10.0, (double)num2);
						double num4;
						num4 -= (double)num2;
						A_0 = num3;
						num = 26;
						continue;
					}
					case 2:
						goto IL_02A3;
					case 3:
						num5 = A_0;
						num = 19;
						continue;
					case 4:
						goto IL_0263;
					case 5:
						if (flag)
						{
							num = 18;
							continue;
						}
						A_0 += 1.0;
						num = 2;
						continue;
					case 6:
						goto IL_0382;
					case 7:
						flag &= num5 > 0.0;
						num = 4;
						continue;
					case 8:
						goto IL_02CC;
					case 9:
						return text;
					case 10:
					{
						A_0 = sprᨠ.ᜀ(A_0, out num5);
						double num6 = Math.Pow(10.0, (double)this.ᜎ);
						num5 *= num6;
						num5 = sprᨠ.ᜀ(num5);
						num = 13;
						continue;
					}
					case 11:
						return text;
					case 12:
						if (this.ᜋ > 0)
						{
							num = 28;
							continue;
						}
						num = 29;
						continue;
					case 13:
					{
						double num6;
						if (num5 >= num6)
						{
							num = 16;
							continue;
						}
						goto IL_02A3;
					}
					case 14:
						num5 -= ((A_0 > 0.0) ? Math.Floor(A_0) : Math.Ceiling(A_0));
						num5 = Math.Abs(num5);
						num = 6;
						continue;
					case 15:
						num = 22;
						continue;
					case 16:
					{
						double num6;
						num5 -= num6;
						num = 5;
						continue;
					}
					case 17:
						goto IL_02A3;
					case 18:
						A_0 -= 1.0;
						num = 17;
						continue;
					case 19:
						if (this.ᜀ(0, this.\u1715))
						{
							num = 21;
							continue;
						}
						goto IL_0382;
					case 20:
					{
						if (this.\u171C)
						{
							num = 30;
							continue;
						}
						num7 = this.\u1712();
						num5 = 0.0;
						double num4 = Math.Floor(Math.Log10(Math.Abs(A_0)));
						double num3 = A_0 / Math.Pow(10.0, num4);
						num = 25;
						continue;
					}
					case 21:
						num = 14;
						continue;
					case 22:
						if (!this.ᜑ)
						{
							num = 10;
							continue;
						}
						goto IL_02A3;
					case 23:
						text += this.ᜀ(num5, A_1, this.ᜊ, this.\u1716, false);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0263;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					case 24:
						if (A_0 == 0.0)
						{
							num = 7;
							continue;
						}
						goto IL_0263;
					case 25:
						if (this.ᜋ > 0)
						{
							num = 1;
							continue;
						}
						goto IL_041E;
					case 26:
						goto IL_041E;
					case 27:
						if (this.\u1719 == CellFormatType.Number)
						{
							num = 15;
							continue;
						}
						goto IL_02A3;
					case 28:
					{
						double num4;
						text += this.ᜀ(num4, A_1, this.\u1716 + 1, num7 - 1, false, false, num4 < 0.0);
						num = 11;
						continue;
					}
					case 29:
						if (this.ᜑ)
						{
							num = 3;
							continue;
						}
						return text;
					case 30:
						goto IL_00C8;
					}
					break;
					IL_0263:
					text = this.ᜀ(A_0, A_1, 0, this.\u1715, false, this.\u171A, flag);
					num = 0;
					continue;
					IL_02A3:
					num = 24;
					continue;
					IL_02CC:
					if (true)
					{
					}
					num = 12;
					continue;
					IL_0382:
					spr\u228A spr_u228A = spr\u228A.ᜀ(num5, this.\u1714);
					long num8 = (long)spr_u228A.ᜂ();
					long num9 = (long)spr_u228A.ᜄ();
					text += this.ᜀ((double)num8, A_1, this.\u1715 + 1, this.ᜐ, false);
					text += this.ᜀ((double)num9, A_1, this.ᜐ + 1, this.\u1713, false);
					text += this.ᜀ(0.0, A_1, this.\u1713 + 1, num7 - 1, false);
					num = 9;
					continue;
					IL_041E:
					flag = A_0 < 0.0;
					num = 27;
				}
			}
			IL_00C8:
			return DateTime.FromOADate(A_0).ToLongDateString();
		}
	}

	// Token: 0x06004A4A RID: 19018 RVA: 0x002CF1BC File Offset: 0x002CE1BC
	public string ᜀ(string A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			string text;
			for (;;)
			{
				this.ᜊ();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_01B2;
					case 1:
						if (this.\u1719 != CellFormatType.Text)
						{
							num = 6;
							continue;
						}
						goto IL_00D3;
					case 2:
						goto IL_016B;
					case 3:
						goto IL_00D3;
					case 4:
					{
						if (this.\u171C)
						{
							num = 15;
							continue;
						}
						int count = this.ᜈ.Count;
						text = string.Empty;
						num = 9;
						continue;
					}
					case 5:
						goto IL_008D;
					case 6:
						num = 12;
						continue;
					case 7:
					{
						int count;
						if (count != 1)
						{
							return text;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return A_0;
						default:
							if (false)
							{
							}
							num = 8;
							continue;
						}
						break;
					}
					case 8:
					{
						sprἏ sprἏ = this.ᜈ[0];
						text = sprἏ.ᜀ(A_0, A_1);
						num = 0;
						continue;
					}
					case 9:
					{
						int count;
						if (count > 1)
						{
							num = 14;
							continue;
						}
						num = 7;
						continue;
					}
					case 10:
					{
						int num2;
						if (num2 < 0)
						{
							num = 13;
							continue;
						}
						if (true)
						{
						}
						sprἏ sprἏ = this.ᜈ[num2];
						string text2 = sprἏ.ᜀ(A_0, A_1);
						StringBuilder stringBuilder;
						stringBuilder.Insert(0, text2);
						num2--;
						num = 2;
						continue;
					}
					case 11:
						goto IL_016B;
					case 12:
						if (this.\u1719 == CellFormatType.General)
						{
							num = 3;
							continue;
						}
						return A_0;
					case 13:
					{
						StringBuilder stringBuilder;
						text = stringBuilder.ToString();
						num = 5;
						continue;
					}
					case 14:
					{
						StringBuilder stringBuilder = new StringBuilder();
						int count;
						int num2 = count - 1;
						num = 11;
						continue;
					}
					case 15:
						goto IL_00F6;
					}
					break;
					IL_00D3:
					num = 4;
					continue;
					IL_016B:
					num = 10;
				}
			}
			IL_008D:
			return text;
			IL_00F6:
			return A_0;
			IL_01B2:
			return text;
		}
		}
	}

	// Token: 0x06004A4B RID: 19019 RVA: 0x002CF3D0 File Offset: 0x002CE3D0
	private void ᜀ(ref int A_0, int A_1)
	{
		while (A_0 >= 0)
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
				throw new FormatException();
			}
		}
		A_0 = A_1;
	}

	// Token: 0x06004A4C RID: 19020 RVA: 0x002CF41B File Offset: 0x002CE41B
	private string ᜀ(double A_0, bool A_1, int A_2, int A_3, bool A_4)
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
		return this.ᜀ(A_0, A_1, A_2, A_3, A_4, false, false);
	}

	// Token: 0x06004A4D RID: 19021 RVA: 0x002CF45C File Offset: 0x002CE45C
	private string ᜀ(double A_0, bool A_1, int A_2, int A_3, bool A_4, bool A_5, bool A_6)
	{
		int num = 1;
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num2 = 27;
				for (;;)
				{
					int num3;
					int num4;
					int num5;
					int num6;
					double num8;
					CultureInfo cultureInfo;
					int num10;
					int num11;
					int num9;
					int num12;
					switch (num2)
					{
					case 0:
						num2 = 14;
						continue;
					case 1:
						num2 = 5;
						continue;
					case 2:
						num3 = A_2;
						goto IL_010B;
					case 3:
						num3 = A_3;
						goto IL_010B;
					case 4:
						num2 = 12;
						continue;
					case 5:
						if (num4 >= 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_0389;
					case 6:
						goto IL_015C;
					case 7:
						if (A_6)
						{
							num2 = 10;
							continue;
						}
						goto IL_015C;
					case 8:
						num5 = 1;
						goto IL_0269;
					case 9:
						goto IL_015C;
					case 10:
						this.ᜀ(stringBuilder, A_4, RecordTableEnumerator.b("ᨶ", num));
						A_6 = false;
						num2 = 9;
						continue;
					case 11:
						goto IL_0178;
					case 12:
						if (A_6)
						{
							num2 = 19;
							continue;
						}
						goto IL_0389;
					case 13:
						num6 = A_3;
						goto IL_030C;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0176;
						default:
							if (false)
							{
							}
							num6 = A_2;
							goto IL_030C;
						}
						break;
					case 15:
						goto IL_015C;
					case 16:
						if (!A_4)
						{
							num2 = 0;
							continue;
						}
						num2 = 13;
						continue;
					case 17:
						if (!A_4)
						{
							num2 = 25;
							continue;
						}
						num2 = 2;
						continue;
					case 18:
					{
						spr\u20C6 spr_u20C;
						if (spr_u20C != null)
						{
							num2 = 23;
							continue;
						}
						double num7 = num8;
						sprἏ sprἏ;
						string text = sprἏ.ᜀ(ref num7, A_1, cultureInfo, this);
						this.ᜀ(stringBuilder, A_4, text);
						num2 = 6;
						continue;
					}
					case 19:
						stringBuilder.Insert(stringBuilder.Length - num4, RecordTableEnumerator.b("ᨶ", num));
						num2 = 20;
						continue;
					case 20:
						goto IL_0375;
					case 21:
						if (A_4)
						{
							num2 = 28;
							continue;
						}
						num4 = stringBuilder.Length;
						num2 = 15;
						continue;
					case 22:
						num5 = -1;
						goto IL_0269;
					case 23:
					{
						spr\u20C6 spr_u20C;
						spr_u20C.ᜀ(num8);
						num9 = this.ᜀ(spr_u20C, num10, num11, ref A_0, num9, stringBuilder, A_4, A_1, A_5);
						num2 = 21;
						continue;
					}
					case 24:
						num2 = 22;
						continue;
					case 25:
						num2 = 3;
						continue;
					case 26:
					{
						if (!this.ᜀ(num12, A_4, num10))
						{
							num2 = 1;
							continue;
						}
						sprἏ sprἏ = this.ᜈ[num10];
						spr\u20C6 spr_u20C = sprἏ as spr\u20C6;
						num2 = 18;
						continue;
					}
					case 27:
						if (!A_4)
						{
							num2 = 24;
							continue;
						}
						num2 = 8;
						continue;
					case 28:
						num2 = 7;
						continue;
					case 29:
						goto IL_0176;
					}
					break;
					IL_010B:
					num11 = num3;
					num2 = 16;
					continue;
					IL_015C:
					int num13;
					num10 += num13;
					if (true)
					{
					}
					num2 = 29;
					continue;
					IL_0178:
					num2 = 26;
					continue;
					IL_0176:
					goto IL_0178;
					IL_0269:
					num13 = num5;
					num2 = 17;
					continue;
					IL_030C:
					num12 = num6;
					num9 = 0;
					cultureInfo = this.ᜍ();
					num4 = -1;
					num8 = A_0;
					num10 = num11;
					num2 = 11;
				}
			}
			IL_0375:
			IL_0389:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x06004A4E RID: 19022 RVA: 0x002CF7F8 File Offset: 0x002CE7F8
	private int ᜀ(spr\u20C6 A_0, int A_1, int A_2, ref double A_3, int A_4, StringBuilder A_5, bool A_6, bool A_7, bool A_8)
	{
		int num = 13;
		int num2 = 10;
		for (;;)
		{
			CultureInfo cultureInfo;
			string text;
			switch (num2)
			{
			case 0:
				return A_4;
			case 1:
				return A_4;
			case 2:
				num2 = 6;
				continue;
			case 3:
				goto IL_0078;
			case 4:
				if (A_3 < 1.0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0078;
			case 5:
				goto IL_0050;
			case 6:
			{
				bool flag;
				if (flag)
				{
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				return A_4;
			}
			case 7:
				if (A_0.ᜆ())
				{
					num2 = 9;
					continue;
				}
				text = A_0.ᜀ(ref A_3, A_7, cultureInfo, this);
				A_4 = this.ᜀ(A_1, A_2, A_4, text, A_5, A_6, A_8);
				num2 = 1;
				continue;
			case 8:
				A_3 = -A_3;
				num2 = 0;
				continue;
			case 9:
			{
				bool flag = A_3 < 0.0;
				A_3 = Math.Abs(A_3);
				num2 = 3;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			default:
				if (false)
				{
				}
				cultureInfo = this.ᜍ();
				num2 = 7;
				continue;
			}
			IL_0078:
			text = A_0.ᜀ(ref A_3, A_7, cultureInfo, this);
			A_4 = this.ᜀ(A_1, A_2, A_4, text, A_5, A_6, A_8);
			num2 = 4;
		}
		IL_0050:
		throw new ArgumentNullException(RecordTableEnumerator.b("❂ⱄ⁆⁈㽊᥌⁎㩐㙒㭔", num));
	}

	// Token: 0x06004A4F RID: 19023 RVA: 0x002CF994 File Offset: 0x002CE994
	private int ᜀ(int A_0, int A_1, int A_2, string A_3, StringBuilder A_4, bool A_5, bool A_6)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_0 != A_1)
				{
					num2 = 6;
					continue;
				}
				goto IL_013F;
			case 2:
				num2 = 3;
				continue;
			case 3:
				if (A_3.Length <= 0)
				{
					goto IL_013F;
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
					num2 = 7;
					continue;
				}
				break;
			case 4:
				goto IL_0054;
			case 5:
				if (true)
				{
				}
				this.ᜀ(A_4, A_5, base.ReservedHandle.ᜎ());
				A_2 = 1;
				num2 = 8;
				continue;
			case 6:
				num2 = 10;
				continue;
			case 7:
				num2 = 1;
				continue;
			case 8:
				goto IL_00EC;
			case 9:
				if (this.\u171A)
				{
					num2 = 2;
					continue;
				}
				goto IL_013F;
			case 10:
				if (A_2 == 4)
				{
					num2 = 5;
					continue;
				}
				goto IL_013F;
			}
			IL_0045:
			if (A_3 == null)
			{
				num2 = 4;
				continue;
			}
			A_2++;
			num2 = 9;
			continue;
			goto IL_0045;
		}
		IL_0054:
		throw new ArgumentNullException(RecordTableEnumerator.b("㕀ⱂ⹄≆❈᥊⡌㱎\u2450㽒⅔", num));
		IL_00EC:
		IL_013F:
		this.ᜀ(A_4, A_5, A_3);
		return A_2;
	}

	// Token: 0x06004A50 RID: 19024 RVA: 0x002CFAF0 File Offset: 0x002CEAF0
	private void ᜀ(StringBuilder A_0, bool A_1, string A_2)
	{
		int num = 1;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_1)
				{
					num2 = 4;
					continue;
				}
				goto IL_00CD;
			case 2:
				if (A_2 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 1;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_007B;
				}
				break;
			case 4:
				goto IL_005B;
			case 5:
				goto IL_0046;
			}
			IL_003B:
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			num2 = 2;
			continue;
			goto IL_003B;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("唶䰸刺儼嬾⑀ㅂ", num));
		IL_005B:
		if (true)
		{
		}
		A_0.Append(A_2);
		return;
		IL_007B:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("愶堸场䠼娾", num));
		IL_00CD:
		A_0.Insert(0, A_2);
	}

	// Token: 0x06004A51 RID: 19025 RVA: 0x002CFBD4 File Offset: 0x002CEBD4
	private bool ᜀ(int A_0, bool A_1, int A_2)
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
			if (!A_1)
			{
				return A_2 >= A_0;
			}
			break;
		}
		return A_2 <= A_0;
	}

	// Token: 0x06004A52 RID: 19026 RVA: 0x002CFC24 File Offset: 0x002CEC24
	private int ᜅ()
	{
		switch (0)
		{
		default:
		{
			int num;
			for (;;)
			{
				num = -1;
				int num2 = this.\u1712();
				int num3 = 0;
				for (;;)
				{
					int num4;
					int num5;
					switch (num3)
					{
					case 0:
						if (this.ᜋ <= 0)
						{
							num3 = 8;
							continue;
						}
						num3 = 13;
						continue;
					case 1:
					{
						if (num4 < 0)
						{
							num3 = 2;
							continue;
						}
						sprἏ sprἏ = this.ᜂ(num4);
						spr\u20C6 spr_u20C = sprἏ as spr\u20C6;
						num3 = 18;
						continue;
					}
					case 2:
						goto IL_00D0;
					case 3:
						num5 = num2 - 1;
						goto IL_01C9;
					case 4:
						if (this.ᜋ > 0)
						{
							num3 = 5;
							continue;
						}
						return num;
					case 5:
					{
						int num6 = this.ᜋ;
						num3 = 17;
						continue;
					}
					case 6:
						return num;
					case 7:
					{
						int num6;
						if (num6 >= num2)
						{
							num3 = 19;
							continue;
						}
						spr\u20C6 spr_u20C2 = this.ᜂ(num6) as spr\u20C6;
						num3 = 16;
						continue;
					}
					case 8:
						num3 = 3;
						continue;
					case 9:
						goto IL_0129;
					case 10:
						goto IL_0191;
					case 11:
						goto IL_014A;
					case 12:
						goto IL_0129;
					case 13:
						num5 = this.ᜋ - 1;
						goto IL_01C9;
					case 14:
					{
						spr\u20C6 spr_u20C2;
						spr_u20C2.ᜁ(true);
						num3 = 6;
						continue;
					}
					case 15:
						goto IL_00D0;
					case 16:
					{
						spr\u20C6 spr_u20C2;
						if (spr_u20C2 != null)
						{
							num3 = 14;
							continue;
						}
						int num6;
						num6++;
						if (true)
						{
						}
						num3 = 10;
						continue;
					}
					case 17:
						goto IL_0191;
					case 18:
					{
						spr\u20C6 spr_u20C;
						if (spr_u20C != null)
						{
							num3 = 11;
							continue;
						}
						num4--;
						num3 = 12;
						continue;
					}
					case 19:
						return num;
					}
					break;
					IL_00D0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_014A:
						int num7 = this.ᜊ;
						num = num4;
						num3 = 15;
						continue;
					}
					default:
						if (false)
						{
						}
						num3 = 4;
						continue;
					}
					IL_0129:
					num3 = 1;
					continue;
					IL_0191:
					num3 = 7;
					continue;
					IL_01C9:
					int num8 = num5;
					num4 = num8;
					num3 = 9;
				}
			}
			return num;
		}
		}
	}

	// Token: 0x06004A53 RID: 19027 RVA: 0x002CFE74 File Offset: 0x002CEE74
	private bool ᜁ(int A_0)
	{
		for (;;)
		{
			A_0 = Math.Max(this.ᜊ, A_0);
			A_0 = Math.Max(0, A_0);
			int num = this.\u1712();
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0081;
				case 1:
					return false;
				case 2:
				{
					if (A_0 >= num)
					{
						num2 = 1;
						continue;
					}
					spr\u2595 spr_u = this.ᜈ[A_0] as spr\u2595;
					bool flag = spr_u != null;
					num2 = 6;
					continue;
				}
				case 3:
				{
					spr\u2595 spr_u = this.ᜈ[A_0] as spr\u2595;
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				case 4:
				{
					bool flag;
					return flag;
				}
				case 5:
				{
					if (A_0 < num)
					{
						num2 = 3;
						continue;
					}
					bool flag;
					return flag;
				}
				case 6:
					goto IL_00B7;
				case 7:
				{
					spr\u2595 spr_u;
					if (spr_u != null)
					{
						spr_u.ᜀ(true);
						A_0++;
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0081;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				}
				}
				break;
				IL_00B7:
				num2 = 7;
				continue;
				IL_0081:
				goto IL_00B7;
			}
		}
		return false;
	}

	// Token: 0x06004A54 RID: 19028 RVA: 0x002CFF98 File Offset: 0x002CEF98
	private void ᜁ(ref double A_0, bool A_1)
	{
		int num = 2;
		for (;;)
		{
			int num2;
			int num3;
			spr\u2595 spr_u;
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				default:
					goto IL_00C2;
				}
				break;
			case 1:
				if (num2 >= num3)
				{
					num = 0;
					continue;
				}
				goto IL_005D;
			case 3:
				return;
			case 4:
				return;
			case 5:
				goto IL_0092;
			case 6:
				goto IL_0092;
			case 7:
				if (spr_u == null)
				{
					num = 4;
					continue;
				}
				A_0 = spr_u.ᜀ(A_0);
				num2++;
				num = 6;
				continue;
			}
			if (!this.ᜍ)
			{
				num = 3;
				continue;
			}
			num2 = this.ᜌ + 1;
			num3 = this.\u1712();
			num = 5;
			continue;
			IL_005D:
			spr_u = this.ᜈ[num2] as spr\u2595;
			num = 7;
			continue;
			IL_0092:
			num = 1;
		}
		return;
		IL_00C2:
		if (false)
		{
		}
		if (true)
		{
		}
	}

	// Token: 0x06004A55 RID: 19029 RVA: 0x002D0098 File Offset: 0x002CF098
	private void ᜀ(ref double A_0, bool A_1)
	{
		for (;;)
		{
			if (true)
			{
			}
			this.ᜁ(ref A_0, A_1);
			int num = 0;
			int num2 = this.\u1712();
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_00BA;
				case 1:
				{
					if (num >= num2)
					{
						num3 = 3;
						continue;
					}
					sprἏ sprἏ = this.ᜂ(num);
					num3 = 4;
					continue;
				}
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						A_0 *= 100.0;
						num3 = 5;
						continue;
					}
					break;
				case 3:
					return;
				case 4:
				{
					sprἏ sprἏ;
					if (sprἏ.ᜀ() == TokenType.Percent)
					{
						num3 = 2;
						continue;
					}
					goto IL_0047;
				}
				case 5:
					goto IL_0047;
				case 6:
					goto IL_00BA;
				}
				break;
				IL_0047:
				num++;
				num3 = 6;
				continue;
				IL_00BA:
				num3 = 1;
			}
		}
	}

	// Token: 0x06004A56 RID: 19030 RVA: 0x002D017C File Offset: 0x002CF17C
	private int ᜄ()
	{
		int num;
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
			if (this.ᜊ > 0)
			{
				if (true)
				{
				}
				return this.ᜁ(this.ᜊ, this.ᜌ);
			}
			break;
		}
		return num;
	}

	// Token: 0x06004A57 RID: 19031 RVA: 0x002D01D8 File Offset: 0x002CF1D8
	private int ᜃ()
	{
		int num;
		for (;;)
		{
			num = this.\u1712() - 1;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜋ > 0)
					{
						num2 = 4;
						continue;
					}
					goto IL_00B8;
				case 1:
					if (true)
					{
					}
					num = this.ᜊ;
					num2 = 3;
					continue;
				case 2:
					if (this.ᜊ > 0)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 3:
					goto IL_00B6;
				case 4:
					num = this.ᜋ;
					num2 = 5;
					continue;
				case 5:
					goto IL_005D;
				}
				break;
			}
		}
		IL_005D:
		IL_00B6:
		IL_00B8:
		return this.ᜁ(0, num);
	}

	// Token: 0x06004A58 RID: 19032 RVA: 0x002D02A8 File Offset: 0x002CF2A8
	private int ᜁ(int A_0, int A_1)
	{
		int num = 5;
		for (;;)
		{
			IL_004D:
			if (true)
			{
			}
			int num2 = this.\u1712();
			for (;;)
			{
				IL_005C:
				int num3 = 7;
				for (;;)
				{
					int num5;
					switch (num3)
					{
					case 0:
					{
						int num4;
						return num4;
					}
					case 1:
					{
						if (A_1 > num2)
						{
							num3 = 6;
							continue;
						}
						int num4 = 0;
						num5 = A_0;
						num3 = 3;
						continue;
					}
					case 2:
					{
						int num4;
						num4++;
						num3 = 5;
						continue;
					}
					case 3:
						goto IL_0130;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005C;
						default:
							if (false)
							{
							}
							if (A_0 > num2)
							{
								num3 = 11;
								continue;
							}
							num3 = 14;
							continue;
						}
						break;
					case 5:
						goto IL_00B6;
					case 6:
						goto IL_0173;
					case 7:
						if (A_0 >= 0)
						{
							num3 = 9;
							continue;
						}
						goto IL_0094;
					case 8:
						goto IL_0130;
					case 9:
						num3 = 4;
						continue;
					case 10:
						if (this.ᜈ[num5] is spr\u20C6)
						{
							num3 = 2;
							continue;
						}
						goto IL_00B6;
					case 11:
						goto IL_0100;
					case 12:
						num3 = 1;
						continue;
					case 13:
						if (num5 > A_1)
						{
							num3 = 0;
							continue;
						}
						num3 = 10;
						continue;
					case 14:
						if (A_1 >= 0)
						{
							num3 = 12;
							continue;
						}
						goto IL_0191;
					}
					goto IL_004D;
					IL_00B6:
					num5++;
					num3 = 8;
					continue;
					IL_0130:
					num3 = 13;
				}
			}
		}
		IL_0094:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䠺䤼帾㍀㝂\u0c44⥆ⵈ⹊㕌", num), RecordTableEnumerator.b("䠺䤼帾㍀㝂\u0c44⥆ⵈ⹊㕌潎㵐㙒♔\u2456祘⽚㕜㹞འ䍢啤䝦ࡨժ६佮ᙰŲ\u1074ᙶ൸Ṻ\u0f7c彾\uf580\ueb82\ue484\ue986ꦈ\ue88a\ue28c搜ﾐ\ue792뮔", num));
		IL_0100:
		goto IL_0094;
		IL_0173:
		IL_0191:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("帺匼嬾ࡀⵂ⅄≆ㅈ", num), RecordTableEnumerator.b("帺匼嬾ࡀⵂ⅄≆ㅈ歊⅌⩎≐⁒畔⍖ㅘ㩚㍜罞兠䍢Ѥ०൨䭪੬ᵮᑰቲŴቶ\u0b78孺ॼ\u177e\ue080\ued82ꖄ\ue486\ue688ﺊ\ue38cﮎ뾐", num));
	}

	// Token: 0x06004A59 RID: 19033 RVA: 0x002D046C File Offset: 0x002CF46C
	private void ᜂ()
	{
		int num = 12;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00DB;
				default:
					goto IL_0104;
				}
				break;
			case 1:
				if (this.\u1712 >= 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0119;
			case 2:
				goto IL_005F;
			case 3:
				if (this.ᜑ() != CellFormatType.Number)
				{
					goto IL_00DB;
				}
				num2 = 1;
				continue;
			case 4:
				return;
			}
			if (!this.ᜑ)
			{
				num2 = 4;
				continue;
			}
			this.\u1712 = this.ᜀ(this.ᜐ, false);
			this.\u1713 = this.ᜀ(this.ᜐ, true);
			this.\u1714 = this.\u1713 - this.ᜀ(this.\u1713, false) + 1;
			num2 = 3;
			continue;
			IL_00DB:
			if (true)
			{
			}
			num2 = 0;
		}
		return;
		IL_005F:
		spr\u20C6 spr_u20C = (spr\u20C6)this.ᜈ[this.\u1712];
		spr_u20C.ᜁ(true);
		return;
		IL_0104:
		if (false)
		{
		}
		return;
		IL_0119:
		throw new ArgumentException(RecordTableEnumerator.b("с㙃❅⭇㹉╋⅍㹏牑こ㽕㽗㍙⡛ⵝ䁟šգࡥ٧թᡫ乭ቯ\u1771味ၵ\u1777\u0f79ቻ\u1a7d깿", num));
	}

	// Token: 0x06004A5A RID: 19034 RVA: 0x002D05A8 File Offset: 0x002CF5A8
	private int ᜀ(int A_0, bool A_1)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			int num3;
			int num5;
			for (;;)
			{
				int num2;
				int num4;
				bool flag;
				switch (num)
				{
				case 0:
					goto IL_0194;
				case 2:
					goto IL_0201;
				case 3:
					goto IL_021E;
				case 4:
					num2 = -1;
					goto IL_01C4;
				case 5:
					if (num3 >= num4)
					{
						num = 2;
						continue;
					}
					num = 14;
					continue;
				case 6:
					return -1;
				case 7:
					if (num3 >= 0)
					{
						num = 12;
						continue;
					}
					goto IL_0251;
				case 8:
					goto IL_0194;
				case 9:
					goto IL_0201;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0082;
					default:
						if (false)
						{
						}
						flag = true;
						num = 9;
						continue;
					}
					break;
				case 11:
					num = 4;
					continue;
				case 12:
					if (true)
					{
					}
					num = 16;
					continue;
				case 13:
					goto IL_015C;
				case 14:
					if (this.ᜈ[num3] is spr\u20C6)
					{
						num = 10;
						continue;
					}
					num3 += num5;
					num = 8;
					continue;
				case 15:
					num = 18;
					continue;
				case 16:
					if (num3 < num4)
					{
						num = 15;
						continue;
					}
					goto IL_0251;
				case 17:
					num2 = 1;
					goto IL_01C4;
				case 18:
					if (!(this.ᜈ[num3] is spr\u20C6))
					{
						num = 13;
						continue;
					}
					num3 += num5;
					num = 20;
					continue;
				case 19:
					num = 5;
					continue;
				case 20:
					goto IL_021E;
				case 21:
					if (num3 >= 0)
					{
						num = 19;
						continue;
					}
					goto IL_0201;
				case 22:
					if (!flag)
					{
						num = 6;
						continue;
					}
					num3 += num5;
					num = 3;
					continue;
				}
				goto IL_007C;
				IL_0082:
				num = 11;
				continue;
				IL_007C:
				if (!A_1)
				{
					goto IL_0082;
				}
				num = 17;
				continue;
				IL_0194:
				num = 21;
				continue;
				IL_01C4:
				num5 = num2;
				num3 = A_0;
				num4 = this.\u1712();
				flag = false;
				num = 0;
				continue;
				IL_0201:
				num = 22;
				continue;
				IL_021E:
				num = 7;
			}
			IL_015C:
			IL_0251:
			return num3 - num5;
		}
		}
	}

	// Token: 0x06004A5B RID: 19035 RVA: 0x002D080C File Offset: 0x002CF80C
	private bool ᜀ(int A_0, int A_1)
	{
		for (;;)
		{
			int num = this.\u1712();
			A_0 = Math.Max(A_0, 0);
			A_1 = Math.Min(A_1, num - 1);
			int num2 = A_0;
			int num3 = 1;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					return true;
				case 1:
					goto IL_00A5;
				case 2:
					goto IL_00A5;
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
						if (this.ᜈ[num2] is spr\u20C6)
						{
							num3 = 0;
							continue;
						}
						num2++;
						num3 = 2;
						continue;
					}
					break;
				case 4:
					if (num2 >= A_1)
					{
						if (true)
						{
						}
						num3 = 5;
						continue;
					}
					num3 = 3;
					continue;
				case 5:
					return false;
				}
				break;
				IL_00A5:
				num3 = 4;
			}
		}
		return true;
	}

	// Token: 0x06004A5C RID: 19036 RVA: 0x002D08E4 File Offset: 0x002CF8E4
	public bool ᜁ(double A_0)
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
			if (this.ᜌ())
			{
				return this.\u1717.ᜀ(A_0);
			}
			break;
		}
		return false;
	}

	// Token: 0x06004A5D RID: 19037 RVA: 0x002D0938 File Offset: 0x002CF938
	private void ᜁ()
	{
		switch (0)
		{
		default:
		{
			CellFormatType cellFormatType;
			for (;;)
			{
				for (;;)
				{
					this.\u1719 = CellFormatType.Unknown;
					int num = 0;
					int num2 = sprᨠ.ᜃ.Length;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0088;
						case 1:
							goto IL_00E3;
						case 2:
						{
							TokenType[] array;
							if (this.ᜀ(array))
							{
								num3 = 0;
								continue;
							}
							goto IL_005E;
						}
						case 3:
							goto IL_00E3;
						case 4:
							num3 = 6;
							continue;
						case 5:
						{
							if (true)
							{
							}
							if (num >= num2)
							{
								num3 = 8;
								continue;
							}
							TokenType[] array = (TokenType[])sprᨠ.ᜃ[num];
							cellFormatType = (CellFormatType)sprᨠ.ᜃ[num + 1];
							num3 = 9;
							continue;
						}
						case 6:
							if (!this.\u171B)
							{
								num3 = 7;
								continue;
							}
							goto IL_005E;
						case 7:
							goto IL_006D;
						case 8:
							return;
						case 9:
							if (cellFormatType == CellFormatType.Number)
							{
								num3 = 4;
								continue;
							}
							goto IL_006D;
						}
						break;
						IL_005E:
						num += 2;
						num3 = 3;
						continue;
						IL_006D:
						num3 = 2;
						continue;
						IL_00E3:
						num3 = 5;
					}
				}
				IL_0088:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009E;
				}
			}
			IL_009E:
			if (false)
			{
			}
			this.\u1719 = cellFormatType;
			return;
		}
		}
	}

	// Token: 0x06004A5E RID: 19038 RVA: 0x002D0A88 File Offset: 0x002CFA88
	private bool ᜀ(TokenType[] A_0)
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 7;
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				switch (num2)
				{
				case 0:
					return false;
				case 1:
					goto IL_0065;
				case 2:
					if (num3 == 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_0069;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						goto IL_015D;
					}
					break;
				case 4:
					goto IL_00FF;
				case 5:
					goto IL_00FF;
				case 6:
					return true;
				case 8:
				{
					sprἏ sprἏ;
					if (!sprᨠ.ᜀ(A_0, sprἏ.ᜀ()))
					{
						num2 = 0;
						continue;
					}
					num4++;
					num2 = 4;
					continue;
				}
				case 9:
				{
					if (num4 >= num5)
					{
						num2 = 6;
						continue;
					}
					sprἏ sprἏ = this.ᜂ(num4);
					num2 = 8;
					continue;
				}
				case 10:
					num2 = 11;
					continue;
				case 11:
					if (true)
					{
					}
					if (A_0.Length == 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_0069;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num3 = this.\u1712();
				num2 = 2;
				continue;
				IL_0069:
				num4 = 0;
				num5 = num3;
				num2 = 5;
				continue;
				IL_00FF:
				num2 = 9;
			}
			IL_0065:
			throw new ArgumentNullException(RecordTableEnumerator.b("伺刼吾⑀ⵂ㙄", num));
			IL_015D:
			if (false)
			{
			}
			return true;
		}
		}
	}

	// Token: 0x06004A5F RID: 19039 RVA: 0x002D0BFC File Offset: 0x002CFBFC
	private void ᜀ(int A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
			for (;;)
			{
				sprἏ sprἏ = this.ᜂ(A_0);
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num2)
					{
					case 0:
						if (sprἏ.ᜀ() != TokenType.Minute)
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 1:
						if (!flag)
						{
							num2 = 6;
							continue;
						}
						return;
					case 2:
						num2 = 8;
						continue;
					case 3:
						goto IL_0072;
					case 4:
						return;
					case 5:
						if (this.ᜀ(A_0 - 1, sprᨠ.ᜄ, false, new TokenType[]
						{
							TokenType.Hour,
							TokenType.Hour24
						}) == -1)
						{
							num2 = 2;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B0;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 6:
					{
						sprᣌ sprᣌ = new sprᣌ();
						sprᣌ.ᜁ(sprἏ.ᜈ());
						this.ᜈ[A_0] = sprᣌ;
						num2 = 4;
						continue;
					}
					case 7:
						flag2 = true;
						goto IL_00EF;
					case 8:
						goto IL_00B0;
					}
					break;
					IL_00EF:
					flag = flag2;
					num2 = 1;
					continue;
					IL_00B0:
					flag2 = this.ᜀ(A_0 + 1, sprᨠ.ᜅ, true, new TokenType[]
					{
						TokenType.Second,
						TokenType.SecondTotal
					}) != -1;
					goto IL_00EF;
				}
			}
			IL_0072:
			throw new ArgumentException(RecordTableEnumerator.b("焻圽㌿ㅁ⅃≅桇㹉⍋╍㕏㱑瑓≕⅗⩙㥛灝", num));
		}
	}

	// Token: 0x06004A60 RID: 19040 RVA: 0x002D0D90 File Offset: 0x002CFD90
	private int ᜀ(int A_0, TokenType[] A_1, bool A_2, params TokenType[] A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = this.\u1712();
					break;
				}
				int num2 = 4;
				for (;;)
				{
					if (true)
					{
					}
					int num3;
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_00DB;
					case 1:
						num2 = 5;
						continue;
					case 2:
						num3 = 1;
						goto IL_0161;
					case 3:
						return A_0;
					case 4:
						if (!A_2)
						{
							num2 = 1;
							continue;
						}
						num2 = 2;
						continue;
					case 5:
						num3 = -1;
						goto IL_0161;
					case 6:
						num2 = 7;
						continue;
					case 7:
					{
						TokenType tokenType;
						if (Array.IndexOf<TokenType>(A_3, tokenType) != -1)
						{
							num2 = 3;
							continue;
						}
						A_0 += num4;
						num2 = 0;
						continue;
					}
					case 8:
					{
						if (A_0 >= num)
						{
							num2 = 9;
							continue;
						}
						sprἏ sprἏ = this.ᜂ(A_0);
						TokenType tokenType = sprἏ.ᜀ();
						num2 = 13;
						continue;
					}
					case 9:
						return -1;
					case 10:
						if (A_0 >= 0)
						{
							num2 = 11;
							continue;
						}
						return -1;
					case 11:
						num2 = 8;
						continue;
					case 12:
						goto IL_00DB;
					case 13:
					{
						TokenType tokenType;
						if (Array.IndexOf<TokenType>(A_1, tokenType) == -1)
						{
							num2 = 6;
							continue;
						}
						return -1;
					}
					}
					break;
					IL_00DB:
					num2 = 10;
					continue;
					IL_0161:
					num4 = num3;
					num2 = 12;
				}
			}
			return A_0;
		}
	}

	// Token: 0x06004A61 RID: 19041 RVA: 0x002D0F1C File Offset: 0x002CFF1C
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = true;
				int num = this.\u1712();
				int num2 = 0;
				int num3 = 16;
				for (;;)
				{
					int num4;
					switch (num3)
					{
					case 0:
					{
						if (Array.IndexOf<TokenType>(sprᨠ.ᜆ, this.ᜂ(num2).ᜀ()) == -1)
						{
							num3 = 15;
							continue;
						}
						string text;
						text += this.ᜂ(num2).ᜈ();
						num2++;
						num3 = 19;
						continue;
					}
					case 1:
						goto IL_00D5;
					case 2:
						goto IL_0134;
					case 3:
						num3 = 8;
						continue;
					case 4:
						goto IL_0195;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0257;
						default:
						{
							if (false)
							{
							}
							sprἏ sprἏ;
							if (sprἏ.ᜀ() == TokenType.DecimalPoint)
							{
								num3 = 22;
								continue;
							}
							goto IL_0156;
						}
						}
						break;
					case 6:
						if (num2 < num)
						{
							num3 = 18;
							continue;
						}
						goto IL_01DA;
					case 7:
					{
						if (num2 >= num)
						{
							num3 = 3;
							continue;
						}
						sprἏ sprἏ = this.ᜂ(num2);
						num3 = 5;
						continue;
					}
					case 8:
						if (flag)
						{
							num3 = 11;
							continue;
						}
						num4 = 0;
						num3 = 2;
						continue;
					case 9:
					{
						sprᦚ sprᦚ = new sprᦚ();
						string text;
						sprᦚ.ᜁ(text);
						int num6;
						int num5 = num2 - num6;
						this.ᜈ.RemoveRange(num6, num5);
						this.ᜈ.Insert(num6, sprᦚ);
						num -= num5 - 1;
						flag = false;
						num3 = 13;
						continue;
					}
					case 10:
					{
						sprἏ sprἏ2;
						((spr\u173F)sprἏ2).ᜀ(false);
						num3 = 4;
						continue;
					}
					case 11:
						return;
					case 12:
						goto IL_0134;
					case 13:
						goto IL_0156;
					case 14:
					{
						if (num4 >= num)
						{
							num3 = 21;
							continue;
						}
						sprἏ sprἏ2 = this.ᜂ(num4);
						num3 = 20;
						continue;
					}
					case 15:
						goto IL_01DA;
					case 16:
						goto IL_00B1;
					case 17:
					{
						int num6;
						if (num2 != num6 + 1)
						{
							num3 = 9;
							continue;
						}
						goto IL_0156;
					}
					case 18:
						goto IL_0257;
					case 19:
						goto IL_00D5;
					case 20:
					{
						sprἏ sprἏ2;
						if (sprἏ2.ᜀ() == TokenType.Second)
						{
							num3 = 10;
							continue;
						}
						goto IL_0195;
					}
					case 21:
						return;
					case 22:
					{
						int num6 = num2;
						string text = string.Empty;
						num2++;
						num3 = 1;
						continue;
					}
					case 23:
						goto IL_00B1;
					}
					break;
					IL_00B1:
					num3 = 7;
					continue;
					IL_00D5:
					num3 = 6;
					continue;
					IL_0134:
					num3 = 14;
					continue;
					IL_0156:
					num2++;
					num3 = 23;
					continue;
					IL_0195:
					num4++;
					num3 = 12;
					continue;
					IL_01DA:
					if (true)
					{
					}
					num3 = 17;
					continue;
					IL_0257:
					num3 = 0;
				}
			}
			return;
		}
	}

	// Token: 0x06004A62 RID: 19042 RVA: 0x002D122C File Offset: 0x002D022C
	internal bool ᜋ()
	{
		int num = 0;
		for (;;)
		{
			bool flag;
			List<sprἏ>.Enumerator enumerator;
			switch (num)
			{
			case 1:
				goto IL_003D;
				try
				{
					for (;;)
					{
						IL_003D:
						num = 6;
						for (;;)
						{
							switch (num)
							{
							case 0:
								flag = false;
								num = 1;
								continue;
							case 1:
								goto IL_00E1;
							case 2:
								if (enumerator.MoveNext())
								{
									sprἏ sprἏ = enumerator.Current;
									num = 3;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003D;
								default:
									if (false)
									{
									}
									num = 4;
									continue;
								}
								break;
							case 3:
							{
								sprἏ sprἏ;
								if (Array.IndexOf<TokenType>(sprᨠ.ᜇ, sprἏ.ᜀ()) >= 0)
								{
									num = 0;
									continue;
								}
								break;
							}
							case 4:
								goto IL_00E1;
							case 5:
								goto IL_00EC;
							}
							IL_0098:
							num = 2;
							continue;
							goto IL_0098;
							IL_00E1:
							num = 5;
						}
					}
					IL_00EC:
					return flag;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_00FC;
			case 2:
				return false;
			}
			if (true)
			{
			}
			if (this.ᜑ() != CellFormatType.DateTime)
			{
				num = 2;
				continue;
			}
			IL_00FC:
			flag = true;
			enumerator = this.ᜈ.GetEnumerator();
			num = 1;
		}
		return false;
	}

	// Token: 0x06004A63 RID: 19043 RVA: 0x002D1370 File Offset: 0x002D0370
	public sprἏ ᜂ(int A_0)
	{
		int num = 9;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 > this.\u1712() - 1)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A4;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_009C;
				}
				break;
			case 3:
				if (true)
				{
				}
				num2 = 0;
				continue;
			}
			if (A_0 < 0)
			{
				break;
			}
			num2 = 3;
		}
		IL_0041:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾⽀❂⁄㽆", num), RecordTableEnumerator.b("瘾⽀❂⁄㽆楈❊⡌㱎≐獒⅔㽖㡘㕚絜潞䅠\u0c62ᝤ䝦\u0e68ᥪ\u086c\u0e6eհᙲݴ坶൸፺ᱼᅾꆀ\ue082\uea84\uf286\ue788ﾊꎌ", num));
		IL_009C:
		if (false)
		{
		}
		goto IL_0041;
		IL_00A4:
		return this.ᜈ[A_0];
	}

	// Token: 0x06004A64 RID: 19044 RVA: 0x002D1430 File Offset: 0x002D0430
	public int \u1712()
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
		return this.ᜈ.Count;
	}

	// Token: 0x06004A65 RID: 19045 RVA: 0x002D1478 File Offset: 0x002D0478
	public bool ᜌ()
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
		return this.\u1717 != null;
	}

	// Token: 0x06004A66 RID: 19046 RVA: 0x002D14C0 File Offset: 0x002D04C0
	public CellFormatType ᜑ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006A;
			case 1:
				goto IL_005C;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005C;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (true)
			{
			}
			if (this.\u1719 == CellFormatType.Unknown)
			{
				num = 1;
				continue;
			}
			break;
			IL_005C:
			this.ᜁ();
			num = 0;
		}
		IL_006A:
		return this.\u1719;
	}

	// Token: 0x06004A67 RID: 19047 RVA: 0x002D1540 File Offset: 0x002D0540
	public CultureInfo ᜍ()
	{
		if (true)
		{
		}
		if (this.\u1718 == null)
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
				return CultureInfo.CurrentCulture;
			}
		}
		return this.\u1718.ᜂ();
	}

	// Token: 0x06004A68 RID: 19048 RVA: 0x002D1598 File Offset: 0x002D0598
	public bool ᜏ()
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
		return this.ᜑ;
	}

	// Token: 0x06004A69 RID: 19049 RVA: 0x002D15DC File Offset: 0x002D05DC
	public bool ᜎ()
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
		return this.ᜋ >= 0;
	}

	// Token: 0x06004A6A RID: 19050 RVA: 0x002D1624 File Offset: 0x002D0624
	public bool ᜉ()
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
		return this.\u171A;
	}

	// Token: 0x06004A6B RID: 19051 RVA: 0x002D1668 File Offset: 0x002D0668
	public int ᜐ()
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
		return this.ᜎ;
	}

	// Token: 0x06004A6C RID: 19052 RVA: 0x002D16AC File Offset: 0x002D06AC
	private static bool ᜀ(TokenType[] A_0, TokenType A_1)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 8;
			int num3;
			for (;;)
			{
				int num5;
				switch (num2)
				{
				case 0:
					goto IL_00F0;
				case 1:
				{
					TokenType tokenType;
					if (tokenType < A_1)
					{
						num2 = 5;
						continue;
					}
					goto IL_00F0;
				}
				case 2:
				{
					int num4;
					if (num3 != num4)
					{
						num2 = 13;
						continue;
					}
					goto IL_00B9;
				}
				case 3:
				{
					int num4;
					if (num5 != num4)
					{
						num2 = 14;
						continue;
					}
					goto IL_00B9;
				}
				case 4:
					num2 = 2;
					continue;
				case 5:
					num2 = 3;
					continue;
				case 6:
					goto IL_0079;
				case 7:
				{
					TokenType tokenType;
					if (tokenType >= A_1)
					{
						num2 = 4;
						continue;
					}
					num2 = 1;
					continue;
				}
				case 9:
					goto IL_00F0;
				case 10:
					goto IL_00B9;
				case 11:
					goto IL_00F0;
				case 12:
					if (A_0[num5] != A_1)
					{
						num2 = 15;
						continue;
					}
					return true;
				case 13:
				{
					if (true)
					{
					}
					int num4;
					num3 = num4;
					num2 = 11;
					continue;
				}
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
					{
						if (false)
						{
						}
						int num4;
						num5 = num4;
						num2 = 9;
						continue;
					}
					}
					break;
				case 15:
					goto IL_00DA;
				case 16:
				{
					if (num3 == num5)
					{
						num2 = 10;
						continue;
					}
					int num4 = (num3 + num5) / 2;
					TokenType tokenType = A_0[num4];
					num2 = 7;
					continue;
				}
				}
				goto IL_006D;
				IL_0070:
				num2 = 6;
				continue;
				IL_006D:
				if (A_0 == null)
				{
					goto IL_0070;
				}
				num5 = 0;
				num3 = A_0.Length - 1;
				num2 = 0;
				continue;
				IL_00B9:
				num2 = 12;
				continue;
				IL_00F0:
				num2 = 16;
			}
			IL_0079:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴸吺嘼娾⽀あ", num));
			IL_00DA:
			return A_0[num3] == A_1;
		}
		}
	}

	// Token: 0x06004A6D RID: 19053 RVA: 0x002D1880 File Offset: 0x002D0880
	private static double ᜀ(double A_0, out double A_1)
	{
		switch (0)
		{
		default:
		{
			double num2;
			for (;;)
			{
				bool flag = A_0 > 0.0;
				int length = A_0.ToString().Length;
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (!flag)
						{
							num = 4;
							continue;
						}
						return num2;
					case 1:
					{
						int num3;
						if (num3 < 15)
						{
							num = 5;
							continue;
						}
						goto IL_00E3;
					}
					case 2:
						goto IL_00CE;
					case 3:
					{
						int num3;
						if (num3 < length)
						{
							num = 6;
							continue;
						}
						goto IL_00E3;
					}
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 5:
					{
						int num3;
						A_1 = Math.Round(A_1, num3);
						num = 8;
						continue;
					}
					case 6:
						num = 1;
						continue;
					case 7:
					{
						A_1 = Math.Abs(A_0 - (flag ? Math.Floor(A_0) : Math.Ceiling(A_0)));
						num2 = Math.Abs(A_0) - A_1;
						int num3 = length - num2.ToString().Length + 1;
						num = 3;
						continue;
					}
					case 8:
						goto IL_00E3;
					}
					break;
					IL_00E3:
					num = 0;
				}
			}
			IL_00CE:
			return -num2;
		}
		}
	}

	// Token: 0x06004A6E RID: 19054 RVA: 0x002D19D4 File Offset: 0x002D09D4
	internal static double ᜀ(double A_0)
	{
		switch (0)
		{
		default:
		{
			double num3;
			for (;;)
			{
				for (;;)
				{
					bool flag = A_0 >= 0.0;
					int num = 6;
					for (;;)
					{
						double num2;
						int num4;
						double num5;
						double num6;
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
							if (num2 >= 0.49999999999995)
							{
								num = 2;
								continue;
							}
							return num3;
						case 2:
							num3 += (double)num4;
							if (true)
							{
							}
							num = 8;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num5 = Math.Ceiling(A_0);
								goto IL_0119;
							}
							break;
						case 4:
							num5 = Math.Floor(A_0);
							goto IL_0119;
						case 5:
							num6 = num3 - A_0;
							goto IL_00F2;
						case 6:
							if (!flag)
							{
								num = 0;
								continue;
							}
							num = 4;
							continue;
						case 7:
							if (!flag)
							{
								num = 9;
								continue;
							}
							num = 10;
							continue;
						case 8:
							return num3;
						case 9:
							num = 5;
							continue;
						case 10:
							num6 = A_0 - num3;
							goto IL_00F2;
						}
						break;
						IL_00F2:
						num2 = num6;
						num = 1;
						continue;
						IL_0119:
						num3 = num5;
						num4 = Math.Sign(A_0);
						num = 7;
					}
				}
			}
			return num3;
		}
		}
	}

	// Token: 0x06004A6F RID: 19055 RVA: 0x002D1B28 File Offset: 0x002D0B28
	public object ᜀ(object A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0116:
			num = 6;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				goto IL_005F;
			}
			break;
		}
		sprᨠ sprᨠ;
		int num2;
		int count;
		for (;;)
		{
			IL_002C:
			switch (num)
			{
			case 0:
			{
				TokenType tokenType;
				if (tokenType != TokenType.Condition)
				{
					num = 5;
					continue;
				}
				sprἏ sprἏ;
				sprᨠ.\u1717 = (spr\u262F)sprἏ;
				if (true)
				{
				}
				num = 8;
				continue;
			}
			case 1:
				goto IL_017A;
			case 2:
				goto IL_0106;
			case 3:
			{
				if (num2 >= count)
				{
					goto IL_0116;
				}
				sprἏ sprἏ = this.ᜈ[num2];
				sprἏ = (sprἏ)sprἏ.ᜇ();
				sprᨠ.ᜈ.Add(sprἏ);
				TokenType tokenType = sprἏ.ᜀ();
				num = 0;
				continue;
			}
			case 4:
			{
				TokenType tokenType;
				if (tokenType != TokenType.Culture)
				{
					num = 7;
					continue;
				}
				sprἏ sprἏ;
				sprᨠ.\u1718 = (sprᲸ)sprἏ;
				num = 9;
				continue;
			}
			case 5:
				num = 4;
				continue;
			case 6:
				return sprᨠ;
			case 7:
				num = 1;
				continue;
			case 8:
				goto IL_017A;
			case 9:
				goto IL_017A;
			case 10:
				goto IL_0106;
			}
			goto IL_005F;
			IL_0106:
			num = 3;
			continue;
			IL_017A:
			num2++;
			num = 2;
		}
		return sprᨠ;
		IL_005F:
		sprᨠ = (sprᨠ)base.MemberwiseClone();
		sprᨠ.SetParent(A_0);
		sprᨠ.ᜈ = new List<sprἏ>(this.ᜈ.Count);
		num2 = 0;
		count = this.ᜈ.Count;
		num = 10;
		goto IL_002C;
	}

	// Token: 0x06004A70 RID: 19056 RVA: 0x002D1CE0 File Offset: 0x002D0CE0
	// Note: this type is marked as 'beforefieldinit'.
	static sprᨠ()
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
		sprᨠ.ᜃ = new object[]
		{
			new TokenType[]
			{
				TokenType.Unknown,
				TokenType.String,
				TokenType.ReservedPlace,
				TokenType.Character,
				TokenType.Color
			},
			CellFormatType.Unknown,
			new TokenType[]
			{
				TokenType.General,
				TokenType.Culture
			},
			CellFormatType.General,
			new TokenType[]
			{
				TokenType.Unknown,
				TokenType.String,
				TokenType.ReservedPlace,
				TokenType.Character,
				TokenType.Color,
				TokenType.Condition,
				TokenType.Text,
				TokenType.Asterix,
				TokenType.Culture
			},
			CellFormatType.Text,
			new TokenType[]
			{
				TokenType.Unknown,
				TokenType.String,
				TokenType.ReservedPlace,
				TokenType.Character,
				TokenType.Color,
				TokenType.Condition,
				TokenType.SignificantDigit,
				TokenType.InsignificantDigit,
				TokenType.PlaceReservedDigit,
				TokenType.Percent,
				TokenType.Scientific,
				TokenType.ThousandsSeparator,
				TokenType.DecimalPoint,
				TokenType.Asterix,
				TokenType.Fraction,
				TokenType.Culture
			},
			CellFormatType.Number,
			new TokenType[]
			{
				TokenType.Unknown,
				TokenType.Day,
				TokenType.String,
				TokenType.ReservedPlace,
				TokenType.Character,
				TokenType.Color,
				TokenType.Condition,
				TokenType.SignificantDigit,
				TokenType.InsignificantDigit,
				TokenType.PlaceReservedDigit,
				TokenType.Percent,
				TokenType.Scientific,
				TokenType.ThousandsSeparator,
				TokenType.DecimalPoint,
				TokenType.Asterix,
				TokenType.Fraction,
				TokenType.Culture
			},
			CellFormatType.Number,
			new TokenType[]
			{
				TokenType.Unknown,
				TokenType.Hour,
				TokenType.Hour24,
				TokenType.Minute,
				TokenType.MinuteTotal,
				TokenType.Second,
				TokenType.SecondTotal,
				TokenType.Year,
				TokenType.Month,
				TokenType.Day,
				TokenType.String,
				TokenType.ReservedPlace,
				TokenType.Character,
				TokenType.AmPm,
				TokenType.Color,
				TokenType.Condition,
				TokenType.SignificantDigit,
				TokenType.DecimalPoint,
				TokenType.Asterix,
				TokenType.Fraction,
				TokenType.Culture
			},
			CellFormatType.DateTime
		};
		sprᨠ.ᜄ = new TokenType[] { TokenType.Minute };
		sprᨠ.ᜅ = new TokenType[]
		{
			TokenType.Minute,
			TokenType.Hour,
			TokenType.Day,
			TokenType.Month,
			TokenType.Year
		};
		sprᨠ.ᜆ = new TokenType[] { TokenType.SignificantDigit };
		sprᨠ.ᜇ = new TokenType[]
		{
			TokenType.Day,
			TokenType.Month,
			TokenType.Year
		};
	}

	// Token: 0x040021A3 RID: 8611
	private const int ᜀ = -1;

	// Token: 0x040021A4 RID: 8612
	private const string ᜁ = ",";

	// Token: 0x040021A5 RID: 8613
	private const string ᜂ = "-";

	// Token: 0x040021A6 RID: 8614
	private static readonly object[] ᜃ;

	// Token: 0x040021A7 RID: 8615
	private static readonly TokenType[] ᜄ;

	// Token: 0x040021A8 RID: 8616
	private static readonly TokenType[] ᜅ;

	// Token: 0x040021A9 RID: 8617
	private static readonly TokenType[] ᜆ;

	// Token: 0x040021AA RID: 8618
	private static readonly TokenType[] ᜇ;

	// Token: 0x040021AB RID: 8619
	private List<sprἏ> ᜈ;

	// Token: 0x040021AC RID: 8620
	private bool ᜉ;

	// Token: 0x040021AD RID: 8621
	private int ᜊ;

	// Token: 0x040021AE RID: 8622
	private int ᜋ;

	// Token: 0x040021AF RID: 8623
	private int ᜌ;

	// Token: 0x040021B0 RID: 8624
	private bool ᜍ;

	// Token: 0x040021B1 RID: 8625
	private int ᜎ;

	// Token: 0x040021B2 RID: 8626
	private int ᜏ;

	// Token: 0x040021B3 RID: 8627
	private int ᜐ;

	// Token: 0x040021B4 RID: 8628
	private bool ᜑ;

	// Token: 0x040021B5 RID: 8629
	private int \u1712;

	// Token: 0x040021B6 RID: 8630
	private int \u1713;

	// Token: 0x040021B7 RID: 8631
	private int \u1714;

	// Token: 0x040021B8 RID: 8632
	private int \u1715;

	// Token: 0x040021B9 RID: 8633
	private int \u1716;

	// Token: 0x040021BA RID: 8634
	private spr\u262F \u1717;

	// Token: 0x040021BB RID: 8635
	private sprᲸ \u1718;

	// Token: 0x040021BC RID: 8636
	private CellFormatType \u1719;

	// Token: 0x040021BD RID: 8637
	private bool \u171A;

	// Token: 0x040021BE RID: 8638
	private bool \u171B;

	// Token: 0x040021BF RID: 8639
	private bool \u171C;
}
