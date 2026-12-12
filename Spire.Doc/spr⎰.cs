using System;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;

// Token: 0x020001C1 RID: 449
internal class spr\u23B0
{
	// Token: 0x06001305 RID: 4869 RVA: 0x00138AB8 File Offset: 0x00137AB8
	private spr\u23B0()
	{
	}

	// Token: 0x06001306 RID: 4870 RVA: 0x00138ACC File Offset: 0x00137ACC
	internal static Color ᜁ(string A_0)
	{
		int num = 2;
		switch (0)
		{
		default:
		{
			Match match;
			string value2;
			string value3;
			string value4;
			int num3;
			int num4;
			int num5;
			StringBuilder stringBuilder;
			for (;;)
			{
				match = spr\u23B0.ᜈ.Match(A_0);
				string value = match.Groups[2].Value;
				value2 = match.Groups[8].Value;
				value3 = match.Groups[6].Value;
				value4 = match.Groups[10].Value;
				string value5 = match.Groups[12].Value;
				int num2 = 22;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0643;
					case 1:
						num2 = 41;
						continue;
					case 2:
					{
						string value6;
						if ((value6 = match.Groups[4].Value) != null)
						{
							num2 = 21;
							continue;
						}
						goto IL_05C9;
					}
					case 3:
						goto IL_0506;
					case 4:
						num2 = 31;
						continue;
					case 5:
					{
						string value6;
						if (!(value6 == ClipboardData.b("१\u0e69\u086b", num)))
						{
							num2 = 29;
							continue;
						}
						num3 = 3;
						num2 = 44;
						continue;
					}
					case 6:
					{
						string value7;
						if (!(value7 == ClipboardData.b("ѧ\u0369ɫ୭㽯q㉳ήᑷᙹ", num)))
						{
							num2 = 7;
							continue;
						}
						num4 = 241;
						num2 = 16;
						continue;
					}
					case 7:
						num2 = 17;
						continue;
					case 8:
					{
						string value6;
						if (!(value6 == ClipboardData.b("ѧ\u0369୫٭ѯ\u1771\u1a73", num)))
						{
							num2 = 30;
							continue;
						}
						num3 = 2;
						num2 = 0;
						continue;
					}
					case 9:
					{
						string value6;
						if (!(value6 == ClipboardData.b("౧୩ṫխᕯᱱ", num)))
						{
							num2 = 25;
							continue;
						}
						num3 = 1;
						num2 = 15;
						continue;
					}
					case 10:
						if (spr\u1CC6.ᜋ(value3))
						{
							num2 = 37;
							continue;
						}
						num2 = 42;
						continue;
					case 11:
						if (value2 == ClipboardData.b("ὧ\u0369ɫ੭Ὧձ\u2073፵w\u0e79", num))
						{
							num2 = 36;
							continue;
						}
						num2 = 23;
						continue;
					case 12:
						goto IL_05F8;
					case 13:
						num2 = 6;
						continue;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0423;
						default:
							if (false)
							{
							}
							goto IL_0356;
						}
						break;
					case 15:
						goto IL_03DE;
					case 16:
						goto IL_0356;
					case 17:
					{
						string value7;
						if (!(value7 == ClipboardData.b("ѧ\u0369ɫ୭", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_0423;
					}
					case 18:
						goto IL_01A2;
					case 19:
					{
						string value7;
						if (!(value7 == ClipboardData.b("\u0e67\u0369kɭ", num)))
						{
							num2 = 13;
							continue;
						}
						num4 = 240;
						num2 = 24;
						continue;
					}
					case 20:
						if (spr\u1CC6.ᜋ(value5))
						{
							num2 = 33;
							continue;
						}
						goto IL_0676;
					case 21:
						num2 = 9;
						continue;
					case 22:
						if (spr\u1CC6.ᜋ(value))
						{
							num2 = 32;
							continue;
						}
						num2 = 35;
						continue;
					case 23:
						if (value2 == ClipboardData.b("ᱧɩիᵭ", num))
						{
							num2 = 18;
							continue;
						}
						goto IL_0391;
					case 24:
						goto IL_0356;
					case 25:
						num2 = 8;
						continue;
					case 26:
						goto IL_020B;
					case 27:
						goto IL_05D5;
					case 28:
						goto IL_05D5;
					case 29:
						num2 = 40;
						continue;
					case 30:
						num2 = 5;
						continue;
					case 31:
					{
						string value7;
						if (!(value7 == ClipboardData.b("᭧ɩ൫੭Ὧձ", num)))
						{
							num2 = 1;
							continue;
						}
						num4 = 243;
						num2 = 45;
						continue;
					}
					case 32:
						num5 = 239;
						num2 = 46;
						continue;
					case 33:
					{
						stringBuilder = new StringBuilder(6);
						int num6 = 0;
						num2 = 27;
						continue;
					}
					case 34:
					{
						int num6;
						if (num6 >= value5.Length)
						{
							num2 = 12;
							continue;
						}
						char c = value5[num6];
						stringBuilder.Append(c);
						stringBuilder.Append(c);
						num6++;
						num2 = 28;
						continue;
					}
					case 35:
						if (spr\u1CC6.ᜋ(value2))
						{
							num2 = 39;
							continue;
						}
						num2 = 10;
						continue;
					case 36:
						goto IL_057D;
					case 37:
						goto IL_066B;
					case 38:
						if (value2 == ClipboardData.b("ὧ\u0369ɫ੭Ὧձ", num))
						{
							num2 = 3;
							continue;
						}
						num2 = 11;
						continue;
					case 39:
						num2 = 38;
						continue;
					case 40:
						goto IL_02EE;
					case 41:
						goto IL_0351;
					case 42:
						if (spr\u1CC6.ᜋ(value4))
						{
							num2 = 26;
							continue;
						}
						if (true)
						{
						}
						num2 = 20;
						continue;
					case 43:
						num2 = 19;
						continue;
					case 44:
						goto IL_0591;
					case 45:
						goto IL_0356;
					case 46:
					{
						string value7;
						if ((value7 = match.Groups[3].Value) != null)
						{
							num2 = 43;
							continue;
						}
						goto IL_045E;
					}
					}
					break;
					IL_0356:
					num2 = 2;
					continue;
					IL_0423:
					num4 = 242;
					num2 = 14;
					continue;
					IL_05D5:
					num2 = 34;
				}
			}
			IL_01A2:
			return Color.Empty;
			IL_020B:
			return spr\u25D1.ᜄ(value4);
			IL_0266:
			int num7 = sprᜌ.ᜆ(match.Groups[5].Value);
			return Color.FromArgb(num5, num4, num3, num7);
			IL_02EE:
			goto IL_05C9;
			IL_0351:
			goto IL_045E;
			IL_0391:
			return sprᲜ.ᜀ(value2);
			IL_03DE:
			goto IL_0266;
			IL_045E:
			throw new InvalidOperationException(spr\u23B0.ᜀ(A_0));
			IL_0506:
			return Color.FromArgb(239, 17, 0, 0);
			IL_057D:
			return Color.Black;
			IL_0591:
			goto IL_0266;
			IL_05C9:
			throw new InvalidOperationException(spr\u23B0.ᜀ(A_0));
			IL_05F8:
			return spr\u25D1.ᜄ(stringBuilder.ToString());
			IL_0643:
			goto IL_0266;
			IL_066B:
			return spr\u25D1.ᜄ(value3);
			IL_0676:
			throw new InvalidOperationException(spr\u23B0.ᜀ(A_0));
		}
		}
	}

	// Token: 0x06001307 RID: 4871 RVA: 0x0013915C File Offset: 0x0013815C
	internal static string ᜁ(Color A_0)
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
		return spr\u23B0.ᜀ(A_0, true, false);
	}

	// Token: 0x06001308 RID: 4872 RVA: 0x001391A0 File Offset: 0x001381A0
	internal static string ᜀ(Color A_0, bool A_1, bool A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 29;
			StringBuilder stringBuilder;
			string text2;
			for (;;)
			{
				byte g;
				switch (num2)
				{
				case 0:
					if (A_0.A == 255)
					{
						num2 = 36;
						continue;
					}
					goto IL_052F;
				case 1:
				{
					byte r;
					if (r == 17)
					{
						num2 = 38;
						continue;
					}
					goto IL_017F;
				}
				case 2:
					goto IL_03F9;
				case 3:
					switch (g)
					{
					case 1:
						stringBuilder.Append(ClipboardData.b("\u1772ᑴնቸṺ፼", num));
						num2 = 34;
						continue;
					case 2:
						stringBuilder.Append(ClipboardData.b("ὲᱴၶᅸ\u0f7a\u187cᅾ", num));
						num2 = 11;
						continue;
					case 3:
						stringBuilder.Append(ClipboardData.b("ቲᅴ፶", num));
						num2 = 5;
						continue;
					default:
						num2 = 26;
						continue;
					}
					break;
				case 4:
				{
					string text;
					if (text != "")
					{
						num2 = 21;
						continue;
					}
					num2 = 33;
					continue;
				}
				case 5:
					goto IL_01C3;
				case 6:
					goto IL_02E4;
				case 7:
				{
					if (A_0.R >= 240)
					{
						num2 = 32;
						continue;
					}
					byte r = A_0.R;
					num2 = 35;
					continue;
				}
				case 8:
					goto IL_00E0;
				case 9:
					num2 = 0;
					continue;
				case 10:
					goto IL_03F9;
				case 11:
					goto IL_01C3;
				case 12:
					num2 = 24;
					continue;
				case 13:
				{
					if (A_0.A == 239)
					{
						num2 = 15;
						continue;
					}
					string text = sprᲜ.ᜀ(A_0);
					num2 = 4;
					continue;
				}
				case 14:
					num2 = 37;
					continue;
				case 15:
					stringBuilder = new StringBuilder();
					num2 = 7;
					continue;
				case 16:
					goto IL_01F0;
				case 17:
					goto IL_0358;
				case 18:
					if (A_2)
					{
						num2 = 27;
						continue;
					}
					return text2;
				case 19:
					if (spr\u23B0.ᜀ((int)A_0.R))
					{
						num2 = 14;
						continue;
					}
					goto IL_052F;
				case 20:
					goto IL_03F9;
				case 21:
				{
					string text;
					return text;
				}
				case 22:
				{
					byte r2;
					switch (r2)
					{
					case 240:
						stringBuilder.Append(ClipboardData.b("ᕲᱴ᭶ᕸ孺", num));
						num2 = 20;
						continue;
					case 241:
						stringBuilder.Append(ClipboardData.b("ὲᱴ\u1976ᱸ㑺\u0f7c㥾\ue880\uef82\ue984Ꞇ", num));
						num2 = 10;
						continue;
					case 242:
						stringBuilder.Append(ClipboardData.b("ὲᱴ\u1976ᱸ孺", num));
						num2 = 2;
						continue;
					case 243:
						stringBuilder.Append(ClipboardData.b("rᵴᙶᵸᑺ\u0a7c彾", num));
						num2 = 30;
						continue;
					case 244:
						goto IL_0434;
					case 245:
					case 246:
						goto IL_035D;
					case 247:
						goto IL_02B9;
					default:
						num2 = 28;
						continue;
					}
					break;
				}
				case 23:
					goto IL_017A;
				case 24:
					if (spr\u23B0.ᜀ((int)A_0.B))
					{
						num2 = 6;
						continue;
					}
					goto IL_052F;
				case 25:
					num2 = 1;
					continue;
				case 26:
					num2 = 31;
					continue;
				case 27:
					goto IL_0582;
				case 28:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_045E;
					default:
						if (false)
						{
						}
						num2 = 23;
						continue;
					}
					break;
				case 30:
					goto IL_03F9;
				case 31:
					goto IL_0259;
				case 32:
				{
					byte r2 = A_0.R;
					num2 = 22;
					continue;
				}
				case 33:
					if (A_1)
					{
						num2 = 9;
						continue;
					}
					goto IL_052F;
				case 34:
					goto IL_01C3;
				case 35:
				{
					byte r;
					if (r != 1)
					{
						num2 = 25;
						continue;
					}
					goto IL_045C;
				}
				case 36:
					if (true)
					{
					}
					num2 = 19;
					continue;
				case 37:
					if (spr\u23B0.ᜀ((int)A_0.G))
					{
						num2 = 12;
						continue;
					}
					goto IL_052F;
				case 38:
					stringBuilder.Append(ClipboardData.b("Ѳᱴ\u1976ᵸᑺ\u0a7c", num));
					num2 = 17;
					continue;
				}
				if (A_0.IsEmpty)
				{
					num2 = 8;
					continue;
				}
				goto IL_045E;
				IL_01C3:
				stringBuilder.AppendFormat(ClipboardData.b("孲\u0e74䝶Ѹ剺", num), A_0.B);
				num2 = 16;
				continue;
				IL_03F9:
				g = A_0.G;
				num2 = 3;
				continue;
				IL_045E:
				num2 = 13;
				continue;
				IL_052F:
				text2 = string.Format(ClipboardData.b("偲\u0e74䝶Ѹz䱼ɾ婢놂\uf884", num), spr\u23B0.ᜂ((int)A_0.R), spr\u23B0.ᜂ((int)A_0.G), spr\u23B0.ᜂ((int)A_0.B));
				num2 = 18;
			}
			IL_00E0:
			return ClipboardData.b("ݲᵴṶ\u0a78", num);
			IL_00E5:
			return stringBuilder.ToString();
			IL_017A:
			goto IL_035D;
			IL_017F:
			throw new InvalidOperationException(spr\u23B0.ᜀ(A_0));
			IL_01F0:
			goto IL_00E5;
			IL_0259:
			throw new InvalidOperationException(spr\u23B0.ᜀ(A_0));
			IL_02B9:
			return null;
			IL_02E4:
			return string.Format(ClipboardData.b("偲\u0e74䝶Ѹz䱼ɾ婢놂\uf884", num), spr\u23B0.ᜁ((int)A_0.R), spr\u23B0.ᜁ((int)A_0.G), spr\u23B0.ᜁ((int)A_0.B));
			IL_0358:
			goto IL_00E5;
			IL_035D:
			throw new InvalidOperationException(spr\u23B0.ᜀ(A_0));
			IL_0434:
			return null;
			IL_045C:
			return null;
			IL_0582:
			return text2.ToUpper();
		}
		}
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x0013976C File Offset: 0x0013876C
	private static string ᜀ(Color A_0)
	{
		int num = 7;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return string.Format(ClipboardData.b("㡬Ů\u1a70ᵲ\u1a74v\u1778孺Ṽၾ\ued80\uec82\uf784Ꞇﶈ\uf28aﶌ\uea8e놐\uf692ﮔ\uf496\uf698\uee9a\uf39c\ueb9e쒠톢삤쎦覨쾪\ud8ac\uddae\ud8b0\uddb2튴鞶\ueeb8풺쾼\udbbe賀迂\ue5c4ꋆ뇈믊ꋌ뷎ꗐ\uf3d2\uf8d4\uf7d6ꋘ\uebdaꃜ\uf1de", num), A_0.ToString());
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x001397D0 File Offset: 0x001387D0
	private static string ᜀ(string A_0)
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		return string.Format(ClipboardData.b("❱\u1a73ᵵᙷᕹ\u0b7bၽꁿ\ue181\ueb83\uea85\ue787\uf889겋揄\ue98f\ue291\uf193뚕ﶗ\uf499ﾛ\uf19d햟첡킣쎥\udaa7쾩좫躭풯잱욳\udfb5횷\uddb9鲻\ue9bd꾿냁ꃃ诅蓇\ueac9ꗋꏍꃏ뷑ꛓꋕ\uf8d7\uf7d9ﳛꗝ탟鿡쫣", num), A_0);
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x00139828 File Offset: 0x00138828
	private static string ᜂ(int A_0)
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
		return sprᜌ.ᜃ(A_0);
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x0013986C File Offset: 0x0013886C
	private static string ᜁ(int A_0)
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
		return sprᜌ.ᜅ(A_0 % 16);
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x001398B0 File Offset: 0x001388B0
	private static bool ᜀ(int A_0)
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
		return A_0 / 16 == A_0 % 16;
	}

	// Token: 0x0600130E RID: 4878 RVA: 0x001398F8 File Offset: 0x001388F8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u23B0()
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u23B0.ᜈ = new Regex(ClipboardData.b("⩳幵偷剹❻ώ굿\uf881\ud983궅ꆇꪉꒋ햍\uf18f뾑\uee93쮕뎗뎙삛뚝袟ﺡ삣趥膧\uf6a9薫螭첯骱\uefb3蚵閷莹\uddbb鎽ꚿ鿁뿃\uf0c5뗇\ue3c9냋\ue6cd\uf8cf觑뗓ﯕꋗ蟙\uf7db\uf7dd컟죡췣髥샧짩쓫뗭샯\udff1췳韵헷鳹ꇻ藽㛿缁ⴃ⠅∇⌉瀋☍㌏㨑伓☕㔗⌙紛㌝䘟缡弣ᔥ唧\u0329ȫЭ\u192fᬱ\u1033", num), RegexOptions.IgnoreCase | RegexOptions.Compiled);
	}

	// Token: 0x0400189B RID: 6299
	private const int ᜀ = 2;

	// Token: 0x0400189C RID: 6300
	private const int ᜁ = 3;

	// Token: 0x0400189D RID: 6301
	private const int ᜂ = 4;

	// Token: 0x0400189E RID: 6302
	private const int ᜃ = 5;

	// Token: 0x0400189F RID: 6303
	private const int ᜄ = 6;

	// Token: 0x040018A0 RID: 6304
	private const int ᜅ = 8;

	// Token: 0x040018A1 RID: 6305
	private const int ᜆ = 10;

	// Token: 0x040018A2 RID: 6306
	private const int ᜇ = 12;

	// Token: 0x040018A3 RID: 6307
	private static readonly Regex ᜈ;
}
