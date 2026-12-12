using System;
using System.Collections.Generic;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields.Shape;

// Token: 0x02000354 RID: 852
internal class spr\u2311
{
	// Token: 0x06002DAA RID: 11690 RVA: 0x002BAB18 File Offset: 0x002B9B18
	private spr\u2311()
	{
	}

	// Token: 0x06002DAB RID: 11691 RVA: 0x002BAB2C File Offset: 0x002B9B2C
	internal static BaselineAlignment ᜋ(string A_0)
	{
		int num = 19;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0158:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 6;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				goto IL_0097;
			case 2:
				if (!(A_0 == ClipboardData.b("᭸ᑺॼ\u0b7e\uee80\uee82", num)))
				{
					num2 = 9;
					continue;
				}
				return BaselineAlignment.Bottom;
			case 3:
				if (!(A_0 == ClipboardData.b("᭸\u1a7a\u0e7c\u1a7e\ued80\uea82\ueb84\ue286", num)))
				{
					num2 = 11;
					continue;
				}
				return BaselineAlignment.Baseline;
			case 4:
				if (!(A_0 == ClipboardData.b("ᡸ\u0e7aॼၾ", num)))
				{
					num2 = 12;
					continue;
				}
				return BaselineAlignment.Auto;
			case 5:
				if (!(A_0 == ClipboardData.b("൸ᑺർ", num)))
				{
					num2 = 7;
					continue;
				}
				return BaselineAlignment.Top;
			case 7:
				num2 = 8;
				continue;
			case 8:
				if (!(A_0 == ClipboardData.b("\u1a78Ṻ፼\u0b7e\ue480\uf182", num)))
				{
					num2 = 0;
					continue;
				}
				return BaselineAlignment.Center;
			case 9:
				num2 = 4;
				continue;
			case 10:
				num2 = 5;
				continue;
			case 11:
				goto IL_0158;
			case 12:
				if (true)
				{
				}
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				return BaselineAlignment.Auto;
			}
			num2 = 10;
		}
		return BaselineAlignment.Center;
		IL_0097:
		return BaselineAlignment.Auto;
	}

	// Token: 0x06002DAC RID: 11692 RVA: 0x002BACCC File Offset: 0x002B9CCC
	internal static string ᜀ(BaselineAlignment A_0)
	{
		int num = 3;
		for (;;)
		{
			for (;;)
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0079;
					case 1:
						num2 = 0;
						continue;
					case 2:
						switch (A_0)
						{
						case BaselineAlignment.Top:
							goto IL_00B0;
						case BaselineAlignment.Center:
							goto IL_0062;
						case BaselineAlignment.Baseline:
							goto IL_00BF;
						case BaselineAlignment.Bottom:
							goto IL_0053;
						case BaselineAlignment.Auto:
							goto IL_007B;
						default:
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_007B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			goto Block_2;
		}
		IL_0053:
		return ClipboardData.b("୨Ѫᥬ\u1b6eṰṲ", num);
		IL_0062:
		return ClipboardData.b("੨\u0e6a\u036c\u1b6eᑰŲ", num);
		IL_0079:
		return "";
		Block_2:
		if (false)
		{
		}
		return ClipboardData.b("ࡨṪᥬn", num);
		IL_00B0:
		return ClipboardData.b("ᵨѪᵬ", num);
		IL_00BF:
		return ClipboardData.b("୨੪Ṭ੮ᵰ\u1a72᭴ቶ", num);
	}

	// Token: 0x06002DAD RID: 11693 RVA: 0x002BADAC File Offset: 0x002B9DAC
	internal static PsopCapPosition ᜊ(string A_0)
	{
		int num = 12;
		for (;;)
		{
			IL_0009:
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (!(A_0 == ClipboardData.b("ᱱ\u1b73ᡵᵷ", num)))
					{
						num2 = 6;
						continue;
					}
					return PsopCapPosition.None;
				case 2:
					num2 = 7;
					continue;
				case 3:
					num2 = 1;
					continue;
				case 4:
					if (true)
					{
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
						num2 = 5;
						continue;
					}
					break;
				case 5:
					goto IL_0063;
				case 6:
					num2 = 8;
					continue;
				case 7:
					if (!(A_0 == ClipboardData.b("άᕳѵί፹ቻ", num)))
					{
						num2 = 4;
						continue;
					}
					return PsopCapPosition.Margin;
				case 8:
					if (!(A_0 == ClipboardData.b("ᙱٳ\u1975ࡷ", num)))
					{
						num2 = 2;
						continue;
					}
					return PsopCapPosition.Normal;
				}
				if (A_0 == null)
				{
					return PsopCapPosition.None;
				}
				num2 = 3;
			}
		}
		return PsopCapPosition.None;
		IL_0063:
		return PsopCapPosition.None;
	}

	// Token: 0x06002DAE RID: 11694 RVA: 0x002BAED4 File Offset: 0x002B9ED4
	internal static string ᜀ(PsopCapPosition A_0)
	{
		int num = 12;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			for (;;)
			{
				IL_0027:
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case PsopCapPosition.None:
						goto IL_0078;
					case PsopCapPosition.Normal:
						goto IL_0069;
					case PsopCapPosition.Margin:
						goto IL_0099;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_008F;
				case 2:
					num2 = 1;
					continue;
				}
				goto IL_0039;
			}
			IL_0069:
			return ClipboardData.b("ᙱٳ\u1975ࡷ", num);
			IL_0078:
			return ClipboardData.b("ᱱ\u1b73ᡵᵷ", num);
			IL_008F:
			if (true)
			{
			}
			return "";
			IL_0099:
			return ClipboardData.b("άᕳѵί፹ቻ", num);
		default:
			if (false)
			{
			}
			break;
		}
		IL_0039:
		num2 = 0;
		goto IL_0027;
	}

	// Token: 0x06002DAF RID: 11695 RVA: 0x002BAF90 File Offset: 0x002B9F90
	internal static VerticalPosition ᜉ(string A_0)
	{
		int num = 12;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0131;
			case 1:
				spr᧓.ឮ = new Dictionary<string, int>(6)
				{
					{
						ClipboardData.b("\u1b71\u1a73\u1a75ᅷᑹ\u197b", num),
						0
					},
					{
						ClipboardData.b("ٱ\u1b73ٵ", num),
						1
					},
					{
						ClipboardData.b("ᅱᅳᡵ౷ό\u0e7b", num),
						2
					},
					{
						ClipboardData.b("\u1071\u1b73ɵ౷ᕹᅻ", num),
						3
					},
					{
						ClipboardData.b("\u1b71\u1a73յᅷṹ\u197b", num),
						4
					},
					{
						ClipboardData.b("ᵱųɵ୷፹\u187b᭽", num),
						5
					}
				};
				num2 = 2;
				continue;
			case 2:
				goto IL_0136;
			case 3:
			{
				int num3;
				if (spr᧓.ឮ.TryGetValue(A_0, out num3))
				{
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				return VerticalPosition.None;
			}
			case 4:
				num2 = 8;
				continue;
			case 6:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return VerticalPosition.Inside;
				default:
				{
					if (false)
					{
					}
					int num3;
					switch (num3)
					{
					case 0:
						return VerticalPosition.Inline;
					case 1:
						return VerticalPosition.Top;
					case 2:
						return VerticalPosition.Center;
					case 3:
						return VerticalPosition.Bottom;
					case 4:
						return VerticalPosition.Inside;
					case 5:
						return VerticalPosition.Outside;
					default:
						num2 = 7;
						continue;
					}
					break;
				}
				}
				break;
			case 7:
				num2 = 0;
				continue;
			case 8:
				if (spr᧓.ឮ == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_0136;
			case 9:
				num2 = 6;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 4;
				continue;
			}
			return VerticalPosition.None;
			IL_0136:
			num2 = 3;
		}
		return VerticalPosition.Center;
		IL_0131:
		return VerticalPosition.None;
	}

	// Token: 0x06002DB0 RID: 11696 RVA: 0x002BB15C File Offset: 0x002BA15C
	internal static string ᜀ(VerticalPosition A_0)
	{
		int num = 13;
		for (;;)
		{
			for (;;)
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (A_0)
						{
						case VerticalPosition.Inline:
							goto IL_0085;
						case VerticalPosition.None:
							goto IL_00EA;
						case VerticalPosition.Top:
							goto IL_00BF;
						case VerticalPosition.Center:
							goto IL_0076;
						case VerticalPosition.Bottom:
							goto IL_0067;
						case VerticalPosition.Inside:
							goto IL_00B0;
						case VerticalPosition.Outside:
							goto IL_0094;
						default:
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_00AE;
					}
					break;
				}
			}
			IL_00BF:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00D5;
			}
		}
		IL_0067:
		return ClipboardData.b("ᅲ\u1a74Ͷ൸ᑺၼ", num);
		IL_0076:
		return ClipboardData.b("\u1072\u1074\u1976൸Ṻ\u0f7c", num);
		IL_0085:
		return ClipboardData.b("\u1a72᭴᭶ၸᕺ\u187c", num);
		IL_0094:
		return ClipboardData.b("ᱲtͶ\u0a78ቺ\u197c\u1a7e", num);
		IL_00AE:
		goto IL_00EA;
		IL_00B0:
		return ClipboardData.b("\u1a72᭴Ѷၸὺ\u187c", num);
		IL_00D5:
		if (false)
		{
		}
		return ClipboardData.b("ݲ\u1a74ݶ", num);
		IL_00EA:
		return "";
	}

	// Token: 0x06002DB1 RID: 11697 RVA: 0x002BB258 File Offset: 0x002BA258
	internal static HorizontalPosition ᜈ(string A_0)
	{
		int num = 9;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0158:
			num2 = 0;
			break;
		default:
			if (false)
			{
			}
			num2 = 11;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("ٮὰrᱴ፶ᱸ", num)))
				{
					num2 = 3;
					continue;
				}
				return HorizontalPosition.Inside;
			case 1:
				goto IL_0158;
			case 2:
				if (!(A_0 == ClipboardData.b("ᵮᡰᑲᵴͶ", num)))
				{
					num2 = 1;
					continue;
				}
				return HorizontalPosition.Right;
			case 3:
				num2 = 10;
				continue;
			case 4:
				if (true)
				{
				}
				num2 = 7;
				continue;
			case 5:
				num2 = 2;
				continue;
			case 6:
				if (!(A_0 == ClipboardData.b("౮ᑰᵲŴቶ\u0b78", num)))
				{
					num2 = 5;
					continue;
				}
				return HorizontalPosition.Center;
			case 7:
				goto IL_0097;
			case 8:
				num2 = 6;
				continue;
			case 9:
				if (!(A_0 == ClipboardData.b("\u036eᑰᕲŴ", num)))
				{
					num2 = 8;
					continue;
				}
				return HorizontalPosition.Left;
			case 10:
				if (!(A_0 == ClipboardData.b("nѰݲٴṶᵸṺ", num)))
				{
					num2 = 4;
					continue;
				}
				return HorizontalPosition.Outside;
			case 12:
				num2 = 9;
				continue;
			}
			if (A_0 == null)
			{
				return HorizontalPosition.None;
			}
			num2 = 12;
		}
		return HorizontalPosition.Center;
		IL_0097:
		return HorizontalPosition.None;
	}

	// Token: 0x06002DB2 RID: 11698 RVA: 0x002BB3F8 File Offset: 0x002BA3F8
	internal static string ᜀ(HorizontalPosition A_0)
	{
		int num = 8;
		for (;;)
		{
			for (;;)
			{
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch (A_0)
						{
						case HorizontalPosition.Left:
							goto IL_00B2;
						case HorizontalPosition.Center:
							goto IL_005C;
						case HorizontalPosition.Right:
							goto IL_00C1;
						case HorizontalPosition.Inside:
							goto IL_004D;
						case HorizontalPosition.Outside:
							goto IL_007D;
						default:
							num2 = 1;
							continue;
						}
						break;
					case 1:
						num2 = 2;
						continue;
					case 2:
						goto IL_0073;
					}
					break;
				}
			}
			IL_007D:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			goto Block_2;
		}
		IL_004D:
		return ClipboardData.b("ݭṯűᵳትᵷ", num);
		IL_005C:
		return ClipboardData.b("൭ᕯᱱs፵\u0a77", num);
		IL_0073:
		if (true)
		{
		}
		return "";
		Block_2:
		if (false)
		{
		}
		return ClipboardData.b("ŭկٱݳήᱷό", num);
		IL_00B2:
		return ClipboardData.b("ɭᕯᑱs", num);
		IL_00C1:
		return ClipboardData.b("ᱭ\u196fᕱᱳɵ", num);
	}

	// Token: 0x06002DB3 RID: 11699 RVA: 0x002BB4DC File Offset: 0x002BA4DC
	internal static RelativeHorizontalPosition ᜇ(string A_0)
	{
		int num = 13;
		for (;;)
		{
			IL_0009:
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!(A_0 == ClipboardData.b("ݲ\u1074\u0f76൸", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0059;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					break;
				case 2:
					if (!(A_0 == ClipboardData.b("Ͳᑴၶᱸ", num)))
					{
						num2 = 1;
						continue;
					}
					return RelativeHorizontalPosition.Page;
				case 4:
					if (!(A_0 == ClipboardData.b("ṲᑴնṸቺ፼", num)))
					{
						num2 = 7;
						continue;
					}
					return RelativeHorizontalPosition.Margin;
				case 5:
					goto IL_006B;
				case 6:
					num2 = 4;
					continue;
				case 7:
					num2 = 2;
					continue;
				case 8:
					num2 = 0;
					continue;
				}
				if (A_0 == null)
				{
					return RelativeHorizontalPosition.Column;
				}
				num2 = 8;
			}
		}
		IL_0059:
		if (true)
		{
		}
		return RelativeHorizontalPosition.Column;
		IL_006B:
		return RelativeHorizontalPosition.Column;
	}

	// Token: 0x06002DB4 RID: 11700 RVA: 0x002BB604 File Offset: 0x002BA604
	internal static string ᜀ(RelativeHorizontalPosition A_0)
	{
		int num = 12;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			for (;;)
			{
				IL_0027:
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case RelativeHorizontalPosition.Margin:
						goto IL_0069;
					case RelativeHorizontalPosition.Page:
						goto IL_0099;
					case RelativeHorizontalPosition.Column:
						goto IL_0078;
					default:
						num2 = 1;
						continue;
					}
					break;
				case 1:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 2:
					goto IL_0097;
				}
				goto IL_0039;
			}
			IL_0069:
			return ClipboardData.b("άᕳѵί፹ቻ", num);
			IL_0078:
			return ClipboardData.b("ٱᅳ\u0e75౷", num);
			IL_0097:
			return "";
			IL_0099:
			return ClipboardData.b("ɱᕳᅵᵷ", num);
		default:
			if (false)
			{
			}
			break;
		}
		IL_0039:
		num2 = 0;
		goto IL_0027;
	}

	// Token: 0x06002DB5 RID: 11701 RVA: 0x002BB6C0 File Offset: 0x002BA6C0
	internal static RelativeVerticalPosition ᜆ(string A_0)
	{
		int num = 0;
		for (;;)
		{
			IL_0009:
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 4;
					continue;
				case 1:
					num2 = 8;
					continue;
				case 2:
					if (!(A_0 == ClipboardData.b("ᙥ१൩५", num)))
					{
						num2 = 6;
						continue;
					}
					return RelativeVerticalPosition.Page;
				case 3:
					if (true)
					{
					}
					break;
				case 4:
					if (!(A_0 == ClipboardData.b("\u0b65१ᡩ୫ݭṯ", num)))
					{
						num2 = 5;
						continue;
					}
					return RelativeVerticalPosition.Margin;
				case 5:
					num2 = 2;
					continue;
				case 6:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				case 7:
					goto IL_006B;
				case 8:
					if (!(A_0 == ClipboardData.b("ብ൧ቩᡫ", num)))
					{
						num2 = 0;
						continue;
					}
					return RelativeVerticalPosition.Paragraph;
				}
				if (A_0 == null)
				{
					return RelativeVerticalPosition.Margin;
				}
				num2 = 1;
			}
		}
		return RelativeVerticalPosition.Paragraph;
		IL_006B:
		return RelativeVerticalPosition.Margin;
	}

	// Token: 0x06002DB6 RID: 11702 RVA: 0x002BB7E8 File Offset: 0x002BA7E8
	internal static string ᜀ(RelativeVerticalPosition A_0)
	{
		int num = 4;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			for (;;)
			{
				IL_0027:
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					goto IL_0097;
				case 2:
					switch (A_0)
					{
					case RelativeVerticalPosition.Margin:
						goto IL_0071;
					case RelativeVerticalPosition.Page:
						goto IL_0099;
					case RelativeVerticalPosition.Paragraph:
						goto IL_0080;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				goto IL_0039;
			}
			IL_0071:
			return ClipboardData.b("ݩ൫ᱭᝯ\u1b71\u1a73", num);
			IL_0080:
			return ClipboardData.b("ṩ५᙭ѯ", num);
			IL_0097:
			return "";
			IL_0099:
			return ClipboardData.b("\u1a69൫७ᕯ", num);
		default:
			if (false)
			{
			}
			break;
		}
		IL_0039:
		if (true)
		{
		}
		num2 = 2;
		goto IL_0027;
	}

	// Token: 0x06002DB7 RID: 11703 RVA: 0x002BB8A4 File Offset: 0x002BA8A4
	internal static TextWrappingStyle ᜅ(string A_0)
	{
		int num = 2;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_01CC:
			num2 = 8;
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0088;
			case 1:
				if (true)
				{
				}
				num2 = 7;
				continue;
			case 2:
				goto IL_01AA;
			case 4:
				spr᧓.ឯ = new Dictionary<string, int>(7)
				{
					{
						ClipboardData.b("१Ὡᡫŭ", num),
						0
					},
					{
						ClipboardData.b("٧թᡫⱭᕯűᵳትᵷ", num),
						1
					},
					{
						ClipboardData.b("٧թᡫ䍭ቯ\u1771ݳήᱷό", num),
						2
					},
					{
						ClipboardData.b("१ᡩ\u036b\u1b6dṯᙱ", num),
						3
					},
					{
						ClipboardData.b("ᱧ\u0369୫٭ѯ", num),
						4
					},
					{
						ClipboardData.b("ᱧɩṫŭկᕱᱳ", num),
						5
					},
					{
						ClipboardData.b("٧թɫ୭", num),
						6
					}
				};
				num2 = 0;
				continue;
			case 5:
				num2 = 2;
				continue;
			case 6:
				if (spr᧓.ឯ.TryGetValue(A_0, out num3))
				{
					num2 = 5;
					continue;
				}
				return TextWrappingStyle.InFrontOfText;
			case 7:
				if (spr᧓.ឯ == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_0088;
			case 8:
				num2 = 9;
				continue;
			case 9:
				goto IL_0172;
			}
			if (A_0 != null)
			{
				num2 = 1;
				continue;
			}
			break;
			IL_0088:
			num2 = 6;
		}
		IL_0172:
		return TextWrappingStyle.InFrontOfText;
		IL_01AA:
		switch (num3)
		{
		case 0:
			return TextWrappingStyle.Inline;
		case 1:
			return TextWrappingStyle.TopAndBottom;
		case 2:
			return TextWrappingStyle.TopAndBottom;
		case 3:
			return TextWrappingStyle.Square;
		case 4:
			return TextWrappingStyle.Tight;
		case 5:
			return TextWrappingStyle.Through;
		case 6:
			return TextWrappingStyle.InFrontOfText;
		}
		goto IL_01CC;
	}

	// Token: 0x06002DB8 RID: 11704 RVA: 0x002BBA8C File Offset: 0x002BAA8C
	internal static string ᜀ(TextWrappingStyle A_0, bool A_1)
	{
		int num = 9;
		for (;;)
		{
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					goto IL_006E;
				case 2:
					goto IL_00C2;
				case 3:
					goto IL_0117;
				case 4:
					switch (A_0)
					{
					case TextWrappingStyle.Inline:
						goto IL_0099;
					case TextWrappingStyle.TopAndBottom:
						num2 = 1;
						continue;
					case TextWrappingStyle.Square:
						goto IL_00C4;
					case TextWrappingStyle.InFrontOfText:
						goto IL_00D3;
					case TextWrappingStyle.Tight:
						goto IL_0057;
					case TextWrappingStyle.Through:
						goto IL_00A8;
					default:
						num2 = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		IL_0057:
		if (true)
		{
		}
		return ClipboardData.b("\u1b6eᡰᑲᵴͶ", num);
		IL_006E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00EC:
			return ClipboardData.b("ŮṰݲ塴ᕶᱸࡺᑼ᭾\ue480", num);
		default:
			if (false)
			{
			}
			return ClipboardData.b("ŮṰݲ㝴ቶ\u0a78ቺ\u197c\u1a7e", num);
		}
		IL_0099:
		return ClipboardData.b("\u0e6eѰݲ\u1a74", num);
		IL_00A8:
		return ClipboardData.b("\u1b6eᥰŲ\u1a74ɶṸ፺", num);
		IL_00C2:
		return "";
		IL_00C4:
		return ClipboardData.b("\u0e6eͰᱲt\u1976ᵸ", num);
		IL_00D3:
		return ClipboardData.b("ŮṰᵲ\u1074", num);
		IL_0117:
		goto IL_00EC;
	}

	// Token: 0x06002DB9 RID: 11705 RVA: 0x002BBBB8 File Offset: 0x002BABB8
	internal static HeightRule ᜄ(string A_0)
	{
		int num = 16;
		int num2 = 1;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0087;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					if (!(A_0 == ClipboardData.b("፵w᭹ύ\u0a7d", num)))
					{
						if (true)
						{
						}
						num2 = 5;
						continue;
					}
					return HeightRule.Exactly;
				case 2:
					num2 = 3;
					continue;
				case 3:
					goto IL_0087;
				case 4:
					if (!(A_0 == ClipboardData.b("\u1775౷坹ၻ᭽\ue17f\uf181\uf083", num)))
					{
						num2 = 2;
						continue;
					}
					return HeightRule.AtLeast;
				case 5:
					num2 = 8;
					continue;
				case 6:
					num2 = 7;
					continue;
				case 7:
					if (!(A_0 == ClipboardData.b("\u1775൷\u0e79፻", num)))
					{
						num2 = 9;
						continue;
					}
					return HeightRule.Auto;
				case 8:
					if (!(A_0 == ClipboardData.b("\u1775౷㙹\u197bώ\uf37f\uf681", num)))
					{
						num2 = 10;
						continue;
					}
					return HeightRule.AtLeast;
				case 9:
					num2 = 0;
					continue;
				case 10:
					num2 = 4;
					continue;
				}
				if (A_0 == null)
				{
					return HeightRule.Auto;
				}
				num2 = 6;
				break;
			}
		}
		return HeightRule.Exactly;
		IL_0087:
		return HeightRule.Auto;
	}

	// Token: 0x06002DBA RID: 11706 RVA: 0x002BBD1C File Offset: 0x002BAD1C
	internal static string ᜀ(HeightRule A_0, bool A_1)
	{
		int num = 18;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008D:
			num2 = 0;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_0049;
		}
		for (;;)
		{
			IL_002F:
			switch (num2)
			{
			case 0:
				goto IL_0095;
			case 1:
				if (!A_1)
				{
					num2 = 4;
					continue;
				}
				goto IL_0097;
			case 2:
				goto IL_006D;
			case 3:
				switch (A_0)
				{
				case HeightRule.AtLeast:
					num2 = 1;
					continue;
				case HeightRule.Exactly:
					goto IL_007E;
				case HeightRule.Auto:
					goto IL_00A6;
				default:
					num2 = 2;
					continue;
				}
				break;
			case 4:
				goto IL_00D8;
			}
			goto IL_0049;
		}
		IL_006D:
		goto IL_008D;
		IL_007E:
		return ClipboardData.b("ᵷɹᵻᵽ\uf47f", num);
		IL_0095:
		return "";
		IL_0097:
		return ClipboardData.b("\u1977\u0e79ほ᭽\ue17f\uf181\uf083", num);
		IL_00A6:
		return ClipboardData.b("\u1977\u0f79ࡻᅽ", num);
		IL_00D8:
		return ClipboardData.b("\u1977\u0e79养ች\ue57f\ue381\uf783\uf285", num);
		IL_0049:
		num2 = 3;
		goto IL_002F;
	}

	// Token: 0x06002DBB RID: 11707 RVA: 0x002BBE08 File Offset: 0x002BAE08
	internal static LineSpacingRule ᜃ(string A_0)
	{
		int num = 1;
		int num2 = 0;
		for (;;)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0087;
			default:
				if (false)
				{
				}
				switch (num2)
				{
				case 1:
					if (!(A_0 == ClipboardData.b("٦ᵨ❪\u086c\u0e6eɰݲ", num)))
					{
						num2 = 6;
						continue;
					}
					return LineSpacingRule.AtLeast;
				case 2:
					num2 = 1;
					continue;
				case 3:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 4:
					num2 = 10;
					continue;
				case 5:
					goto IL_0087;
				case 6:
					num2 = 8;
					continue;
				case 7:
					num2 = 9;
					continue;
				case 8:
					if (!(A_0 == ClipboardData.b("٦ᵨ䙪Ŭ੮ၰrŴ", num)))
					{
						num2 = 3;
						continue;
					}
					return LineSpacingRule.AtLeast;
				case 9:
					if (!(A_0 == ClipboardData.b("٦ᱨὪɬ", num)))
					{
						num2 = 4;
						continue;
					}
					return LineSpacingRule.Multiple;
				case 10:
					if (!(A_0 == ClipboardData.b("ɦᅨ੪\u0e6c\u1b6e", num)))
					{
						num2 = 2;
						continue;
					}
					return LineSpacingRule.Exactly;
				}
				if (A_0 == null)
				{
					return LineSpacingRule.AtLeast;
				}
				num2 = 7;
				break;
			}
		}
		return LineSpacingRule.Exactly;
		IL_0087:
		return LineSpacingRule.AtLeast;
	}

	// Token: 0x06002DBC RID: 11708 RVA: 0x002BBF6C File Offset: 0x002BAF6C
	internal static string ᜀ(LineSpacingRule A_0, bool A_1)
	{
		int num = 8;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_008D:
			num2 = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0041;
		}
		for (;;)
		{
			IL_0027:
			switch (num2)
			{
			case 0:
				goto IL_006D;
			case 1:
				goto IL_0095;
			case 2:
				switch (A_0)
				{
				case LineSpacingRule.AtLeast:
					num2 = 4;
					continue;
				case LineSpacingRule.Exactly:
					goto IL_007E;
				case LineSpacingRule.Multiple:
					goto IL_00A6;
				default:
					num2 = 0;
					continue;
				}
				break;
			case 3:
				goto IL_00D8;
			case 4:
				if (!A_1)
				{
					num2 = 3;
					continue;
				}
				goto IL_0097;
			}
			goto IL_0041;
		}
		IL_006D:
		goto IL_008D;
		IL_007E:
		return ClipboardData.b("୭\u086f፱\u1773ɵ", num);
		IL_0095:
		return "";
		IL_0097:
		return ClipboardData.b("\u0f6dѯ㹱ᅳ\u1775୷\u0e79", num);
		IL_00A6:
		return ClipboardData.b("\u0f6dկٱ\u1b73", num);
		IL_00D8:
		return ClipboardData.b("\u0f6dѯ影ᡳ፵\u1977ॹࡻ", num);
		IL_0041:
		if (true)
		{
		}
		num2 = 2;
		goto IL_0027;
	}

	// Token: 0x06002DBD RID: 11709 RVA: 0x002BC058 File Offset: 0x002BB058
	internal static Spire.Doc.Documents.HorizontalAlignment ᜂ(string A_0)
	{
		int num = 3;
		int num2 = 6;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_014E;
			case 1:
				goto IL_005A;
			case 2:
				num2 = 0;
				continue;
			case 3:
				goto IL_019A;
			case 4:
				spr᧓.ឰ = new Dictionary<string, int>(7)
				{
					{
						ClipboardData.b("\u1a68Ὢ౬ᵮհ", num),
						0
					},
					{
						ClipboardData.b("ը\u0e6a୬\u1b6e", num),
						1
					},
					{
						ClipboardData.b("੨\u0e6a\u036c\u1b6eᑰŲ", num),
						2
					},
					{
						ClipboardData.b("᭨ɪ੬ݮհ", num),
						3
					},
					{
						ClipboardData.b("౨ժ६", num),
						4
					},
					{
						ClipboardData.b("୨Ѫᥬݮ", num),
						5
					},
					{
						ClipboardData.b("൨ɪṬ\u1b6eͰ\u1a72\u1774ɶ൸Ṻ", num),
						6
					}
				};
				num2 = 1;
				continue;
			case 5:
				if (spr᧓.ឰ != null)
				{
					goto IL_005A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019A;
				default:
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			case 7:
				num2 = 5;
				continue;
			case 8:
			{
				int num3;
				if (spr᧓.ឰ.TryGetValue(A_0, out num3))
				{
					num2 = 3;
					continue;
				}
				goto IL_01D7;
			}
			case 9:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return Spire.Doc.Documents.HorizontalAlignment.Left;
				case 1:
					return Spire.Doc.Documents.HorizontalAlignment.Left;
				case 2:
					return Spire.Doc.Documents.HorizontalAlignment.Center;
				case 3:
					return Spire.Doc.Documents.HorizontalAlignment.Right;
				case 4:
					return Spire.Doc.Documents.HorizontalAlignment.Right;
				case 5:
					return Spire.Doc.Documents.HorizontalAlignment.Justify;
				case 6:
					return Spire.Doc.Documents.HorizontalAlignment.Distributed;
				default:
					num2 = 2;
					continue;
				}
				break;
			}
			}
			if (A_0 != null)
			{
				num2 = 7;
				continue;
			}
			goto IL_01D7;
			IL_005A:
			num2 = 8;
			continue;
			IL_019A:
			num2 = 9;
		}
		return Spire.Doc.Documents.HorizontalAlignment.Right;
		IL_014E:
		IL_01D7:
		if (true)
		{
		}
		return Spire.Doc.Documents.HorizontalAlignment.Left;
	}

	// Token: 0x06002DBE RID: 11710 RVA: 0x002BC248 File Offset: 0x002BB248
	internal static string ᜀ(Spire.Doc.Documents.HorizontalAlignment A_0)
	{
		int num = 0;
		for (;;)
		{
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					for (;;)
					{
						switch (A_0)
						{
						case Spire.Doc.Documents.HorizontalAlignment.Left:
							goto IL_00B3;
						case Spire.Doc.Documents.HorizontalAlignment.Center:
							goto IL_0088;
						case Spire.Doc.Documents.HorizontalAlignment.Right:
							goto IL_00C2;
						case Spire.Doc.Documents.HorizontalAlignment.Justify:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_0073;
							}
							break;
						case Spire.Doc.Documents.HorizontalAlignment.Distributed:
							goto IL_00A4;
						}
						break;
					}
					num2 = 0;
					continue;
				case 2:
					goto IL_00A2;
				}
				break;
			}
		}
		IL_0073:
		if (false)
		{
		}
		return ClipboardData.b("ѥݧṩѫ", num);
		IL_0088:
		return ClipboardData.b("ե൧ѩᡫ୭ɯ", num);
		IL_00A2:
		return "";
		IL_00A4:
		return ClipboardData.b("ɥŧᥩᡫᱭ\u196f\u1071ųɵᵷ", num);
		IL_00B3:
		return ClipboardData.b("\u0a65൧౩ᡫ", num);
		IL_00C2:
		return ClipboardData.b("ᑥŧ൩ѫ\u1a6d", num);
	}

	// Token: 0x06002DBF RID: 11711 RVA: 0x002BC32C File Offset: 0x002BB32C
	internal static TabLeader ᜁ(string A_0)
	{
		int num = 12;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 8;
				continue;
			case 2:
				num2 = 7;
				continue;
			case 3:
			{
				int num3;
				if (spr᧓.ឱ.TryGetValue(A_0, out num3))
				{
					num2 = 9;
					continue;
				}
				return TabLeader.NoLeader;
			}
			case 4:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return TabLeader.NoLeader;
				case 1:
					return TabLeader.Dotted;
				case 2:
					return TabLeader.Hyphenated;
				case 3:
					return TabLeader.Single;
				case 4:
					return TabLeader.Heavy;
				case 5:
					return TabLeader.MiddleDot;
				case 6:
					return TabLeader.MiddleDot;
				default:
					num2 = 2;
					continue;
				}
				break;
			}
			case 5:
				spr᧓.ឱ = new Dictionary<string, int>(7)
				{
					{
						ClipboardData.b("ᱱ\u1b73ᡵᵷ", num),
						0
					},
					{
						ClipboardData.b("ᙱ\u1b73ɵ", num),
						1
					},
					{
						ClipboardData.b("\u1a71൳ٵၷόቻ", num),
						2
					},
					{
						ClipboardData.b("ݱ\u1a73ትᵷࡹ\u0f7bᵽ\uef7f\uf081\ue183", num),
						3
					},
					{
						ClipboardData.b("\u1a71ᅳ\u1775\u0e77\u0379", num),
						4
					},
					{
						ClipboardData.b("άᵳትᱷᙹ\u197b㩽\uef7f\uf681", num),
						5
					},
					{
						ClipboardData.b("άᵳትᱷᙹ\u197b卽\ue47f\ued81\uf083", num),
						6
					}
				};
				num2 = 6;
				continue;
			case 6:
				goto IL_005A;
			case 7:
				goto IL_014E;
			case 8:
				if (true)
				{
				}
				if (spr᧓.ឱ != null)
				{
					goto IL_005A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A2;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 9:
				goto IL_01A2;
			}
			if (A_0 != null)
			{
				num2 = 0;
				continue;
			}
			return TabLeader.NoLeader;
			IL_005A:
			num2 = 3;
			continue;
			IL_01A2:
			num2 = 4;
		}
		return TabLeader.Single;
		IL_014E:
		return TabLeader.NoLeader;
	}

	// Token: 0x06002DC0 RID: 11712 RVA: 0x002BC51C File Offset: 0x002BB51C
	internal static string ᜀ(TabLeader A_0, bool A_1)
	{
		int num = 10;
		for (;;)
		{
			IL_0041:
			int num2 = 1;
			for (;;)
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
					switch (num2)
					{
					case 0:
						goto IL_0085;
					case 1:
						switch (A_0)
						{
						case TabLeader.NoLeader:
							goto IL_00A4;
						case TabLeader.Dotted:
							goto IL_0104;
						case TabLeader.Hyphenated:
							goto IL_00F5;
						case TabLeader.Single:
							goto IL_0095;
						case TabLeader.Heavy:
							goto IL_00CF;
						case TabLeader.MiddleDot:
							num2 = 0;
							continue;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 2:
						num2 = 4;
						continue;
					case 3:
						goto IL_0093;
					case 4:
						goto IL_00CD;
					}
					goto IL_0041;
				}
				IL_0085:
				if (A_1)
				{
					goto IL_00E6;
				}
				num2 = 3;
			}
		}
		IL_0093:
		return ClipboardData.b("ᵯ\u1b71\u1073ትᑷό养\u1a7d\uef7f\uf681", num);
		IL_0095:
		return ClipboardData.b("կᱱ\u1073፵\u0a77ॹύᅽ\uf27f\ue781", num);
		IL_00A4:
		return ClipboardData.b("ṯᵱ\u1a73፵", num);
		IL_00CD:
		return "";
		IL_00CF:
		if (true)
		{
		}
		return ClipboardData.b("ᡯ\u1771ᕳuŷ", num);
		IL_00E6:
		return ClipboardData.b("ᵯ\u1b71\u1073ትᑷό㡻ᅽ\uf47f", num);
		IL_00F5:
		return ClipboardData.b("ᡯୱѳṵᵷᑹ", num);
		IL_0104:
		return ClipboardData.b("ᑯᵱs", num);
	}

	// Token: 0x06002DC1 RID: 11713 RVA: 0x002BC644 File Offset: 0x002BB644
	internal static TabJustification ᜀ(string A_0)
	{
		int num = 5;
		int num2 = 8;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				num2 = 2;
				continue;
			case 1:
				goto IL_01FF;
			case 2:
			{
				int num3;
				switch (num3)
				{
				case 0:
					return TabJustification.Clear;
				case 1:
					return TabJustification.Left;
				case 2:
					return TabJustification.Left;
				case 3:
					return TabJustification.Centered;
				case 4:
					return TabJustification.Right;
				case 5:
					return TabJustification.Right;
				case 6:
					return TabJustification.Decimal;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01E4;
					default:
						goto IL_00A1;
					}
					break;
				case 8:
					return TabJustification.List;
				case 9:
					return TabJustification.List;
				default:
					num2 = 5;
					continue;
				}
				break;
			}
			case 3:
				num2 = 4;
				continue;
			case 4:
				if (spr᧓.ឲ == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0062;
			case 5:
				goto IL_01E4;
			case 6:
			{
				int num3;
				if (spr᧓.ឲ.TryGetValue(A_0, out num3))
				{
					num2 = 0;
					continue;
				}
				return TabJustification.Clear;
			}
			case 7:
				spr᧓.ឲ = new Dictionary<string, int>(10)
				{
					{
						ClipboardData.b("ࡪŬ੮ၰŲ", num),
						0
					},
					{
						ClipboardData.b("ݪ\u086c८հ", num),
						1
					},
					{
						ClipboardData.b("ᡪᥬ\u0e6eͰݲ", num),
						2
					},
					{
						ClipboardData.b("ࡪ\u086cŮհᙲݴ", num),
						3
					},
					{
						ClipboardData.b("ᥪѬ\u086eᥰݲ", num),
						4
					},
					{
						ClipboardData.b("\u0e6a\u036c୮", num),
						5
					},
					{
						ClipboardData.b("ཪ\u086c౮ᡰṲᑴ᭶", num),
						6
					},
					{
						ClipboardData.b("४౬ᵮ", num),
						7
					},
					{
						ClipboardData.b("ժᡬɮ", num),
						8
					},
					{
						ClipboardData.b("ݪѬᱮհ", num),
						9
					}
				};
				num2 = 9;
				continue;
			case 9:
				goto IL_0062;
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			return TabJustification.Clear;
			IL_0062:
			num2 = 6;
			continue;
			IL_01E4:
			num2 = 1;
		}
		return TabJustification.Right;
		IL_00A1:
		if (false)
		{
		}
		return TabJustification.Bar;
		IL_01FF:
		return TabJustification.Clear;
	}

	// Token: 0x06002DC2 RID: 11714 RVA: 0x002BC880 File Offset: 0x002BB880
	internal static string ᜀ(TabJustification A_0, bool A_1)
	{
		int num = 12;
		for (;;)
		{
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!A_1)
					{
						goto IL_006A;
					}
					goto IL_00E1;
				case 1:
					num2 = 3;
					continue;
				case 2:
					switch (A_0)
					{
					case TabJustification.Left:
						goto IL_0109;
					case TabJustification.Centered:
						goto IL_00F0;
					case TabJustification.Right:
						goto IL_0118;
					case TabJustification.Decimal:
						goto IL_0074;
					case TabJustification.Bar:
						goto IL_00CA;
					case (TabJustification)5:
						goto IL_0127;
					case TabJustification.List:
						num2 = 0;
						continue;
					case TabJustification.Clear:
						goto IL_0083;
					default:
						num2 = 1;
						continue;
					}
					break;
				case 3:
					goto IL_00C8;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006A;
					default:
						goto IL_00A8;
					}
					break;
				}
				break;
				IL_006A:
				num2 = 4;
			}
		}
		IL_0074:
		return ClipboardData.b("ᙱᅳᕵᅷ\u1779ᵻች", num);
		IL_0083:
		return ClipboardData.b("ᅱᡳ፵\u1977ࡹ", num);
		IL_00A8:
		if (false)
		{
		}
		return ClipboardData.b("ṱᵳյ౷", num);
		IL_00C8:
		goto IL_0127;
		IL_00CA:
		if (true)
		{
		}
		return ClipboardData.b("\u1071ᕳѵ", num);
		IL_00E1:
		return ClipboardData.b("ᱱų᭵", num);
		IL_00F0:
		return ClipboardData.b("ᅱᅳᡵ౷ό\u0e7b", num);
		IL_0109:
		return ClipboardData.b("ṱᅳၵ౷", num);
		IL_0118:
		return ClipboardData.b("qᵳᅵၷ\u0e79", num);
		IL_0127:
		return "";
	}
}
