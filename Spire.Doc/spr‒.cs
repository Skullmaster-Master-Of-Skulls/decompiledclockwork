using System;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Fields.Shape;

// Token: 0x0200043D RID: 1085
internal class spr\u2012
{
	// Token: 0x06003C8E RID: 15502 RVA: 0x0038814C File Offset: 0x0038714C
	internal static TableAlignment ᜃ(string A_0)
	{
		int num = 12;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("ᅱᅳᡵ౷ό\u0e7b", num)))
				{
					num2 = 5;
					continue;
				}
				return TableAlignment.Center;
			case 1:
				num2 = 3;
				continue;
			case 2:
				num2 = 0;
				continue;
			case 3:
				goto IL_0073;
			case 4:
				num2 = 9;
				continue;
			case 5:
				num2 = 7;
				continue;
			case 6:
				if (true)
				{
				}
				if (!(A_0 == ClipboardData.b("űs\u1775\u0a77\u0e79", num)))
				{
					num2 = 2;
					continue;
				}
				return TableAlignment.Left;
			case 7:
				if (!(A_0 == ClipboardData.b("qᵳᅵၷ\u0e79", num)))
				{
					num2 = 8;
					continue;
				}
				return TableAlignment.Right;
			case 8:
				num2 = 11;
				continue;
			case 9:
				if (!(A_0 == ClipboardData.b("ṱᅳၵ౷", num)))
				{
					num2 = 12;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0100;
				default:
					goto IL_0154;
				}
				break;
			case 11:
				if (!(A_0 == ClipboardData.b("\u1771\u1a73ት", num)))
				{
					goto IL_0100;
				}
				return TableAlignment.Right;
			case 12:
				num2 = 6;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 4;
				continue;
			}
			return TableAlignment.Left;
			IL_0100:
			num2 = 1;
		}
		return TableAlignment.Left;
		IL_0073:
		return TableAlignment.Left;
		IL_0154:
		if (false)
		{
		}
		return TableAlignment.Left;
	}

	// Token: 0x06003C8F RID: 15503 RVA: 0x003882EC File Offset: 0x003872EC
	internal static string ᜀ(TableAlignment A_0)
	{
		int num = 8;
		for (;;)
		{
			IL_0039:
			if (true)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0067;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 0:
						switch (A_0)
						{
						case TableAlignment.Left:
							goto IL_0076;
						case TableAlignment.Center:
							goto IL_0067;
						case TableAlignment.Right:
							goto IL_0092;
						default:
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_0090;
					case 2:
						num2 = 1;
						continue;
					}
					goto IL_0039;
				}
			}
		}
		IL_0067:
		return ClipboardData.b("൭ᕯᱱs፵\u0a77", num);
		IL_0076:
		return ClipboardData.b("ɭᕯᑱs", num);
		IL_0090:
		return "";
		IL_0092:
		return ClipboardData.b("ᱭ\u196fᕱᱳɵ", num);
	}

	// Token: 0x06003C90 RID: 15504 RVA: 0x003883AC File Offset: 0x003873AC
	internal static HeightRule ᜂ(string A_0)
	{
		int num = 2;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_0 == ClipboardData.b("१ṩ䅫ɭᕯ፱ݳɵ", num)))
				{
					num2 = 8;
					continue;
				}
				return HeightRule.AtLeast;
			case 1:
				if (!(A_0 == ClipboardData.b("१ṩ\u206b୭ᅯűs", num)))
				{
					num2 = 7;
					continue;
				}
				return HeightRule.AtLeast;
			case 2:
				num2 = 1;
				continue;
			case 4:
				if (!(A_0 == ClipboardData.b("१Ὡᡫŭ", num)))
				{
					num2 = 6;
					continue;
				}
				return HeightRule.Auto;
			case 5:
				if (!(A_0 == ClipboardData.b("൧ቩ൫൭ѯ", num)))
				{
					num2 = 2;
					continue;
				}
				return HeightRule.Exactly;
			case 6:
				num2 = 5;
				continue;
			case 7:
				num2 = 0;
				continue;
			case 8:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return HeightRule.Auto;
				default:
					if (false)
					{
					}
					num2 = 10;
					continue;
				}
				break;
			case 9:
				num2 = 4;
				continue;
			case 10:
				goto IL_007D;
			}
			if (A_0 == null)
			{
				return HeightRule.Auto;
			}
			num2 = 9;
		}
		return HeightRule.Auto;
		IL_007D:
		return HeightRule.Auto;
	}

	// Token: 0x06003C91 RID: 15505 RVA: 0x00388510 File Offset: 0x00387510
	internal static string ᜀ(HeightRule A_0, bool A_1)
	{
		int num = 17;
		for (;;)
		{
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DB;
				case 1:
					switch (A_0)
					{
					case HeightRule.AtLeast:
						num2 = 4;
						continue;
					case HeightRule.Exactly:
						goto IL_0076;
					case HeightRule.Auto:
						goto IL_00A1;
					default:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0092;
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
					num2 = 3;
					continue;
				case 3:
					goto IL_0090;
				case 4:
					if (true)
					{
					}
					if (!A_1)
					{
						num2 = 0;
						continue;
					}
					goto IL_0092;
				}
				break;
			}
		}
		IL_0076:
		return ClipboardData.b("ቶŸ\u1a7aṼ\u0b7e", num);
		IL_0090:
		return "";
		IL_0092:
		return ClipboardData.b("ᙶ൸㝺\u187cṾ\uf280\uf782", num);
		IL_00A1:
		return ClipboardData.b("ᙶ౸\u0f7aቼ", num);
		IL_00DB:
		return ClipboardData.b("ᙶ൸噺ᅼ\u1a7e\ue080\uf082\uf184", num);
	}

	// Token: 0x06003C92 RID: 15506 RVA: 0x00388600 File Offset: 0x00387600
	internal static CellMerge ᜁ(string A_0)
	{
		int num = 15;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 1:
				if (!(A_0 == ClipboardData.b("ᙴᡶ\u1778\u0f7aᑼᅾ\uf480\ue682", num)))
				{
					if (true)
					{
					}
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00AA;
				default:
					goto IL_005D;
				}
				break;
			case 3:
				num2 = 1;
				continue;
			case 4:
				goto IL_0077;
			case 5:
				goto IL_00AA;
			case 6:
				if (!(A_0 == ClipboardData.b("ݴቶ\u0a78\u0f7aᱼൾ\uf580", num)))
				{
					num2 = 0;
					continue;
				}
				return CellMerge.Start;
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			return CellMerge.None;
			IL_00AA:
			num2 = 6;
		}
		IL_005D:
		if (false)
		{
		}
		return CellMerge.Continue;
		IL_0077:
		return CellMerge.None;
	}

	// Token: 0x06003C93 RID: 15507 RVA: 0x003886EC File Offset: 0x003876EC
	internal static string ᜀ(CellMerge A_0)
	{
		int num = 18;
		for (;;)
		{
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					switch (A_0)
					{
					case CellMerge.Start:
						goto IL_0053;
					case CellMerge.Continue:
						goto IL_0062;
					}
					goto IL_0049;
				case 1:
					goto IL_0098;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0049;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				}
				break;
				IL_0049:
				num2 = 2;
			}
		}
		IL_0053:
		return ClipboardData.b("\u0a77ό\u0f7b\u0a7d\ue17f\uf081\uf083", num);
		IL_0062:
		return ClipboardData.b("᭷ᕹቻ\u0a7d\ue97f\uec81\uf183\ue385", num);
		IL_0098:
		return "";
	}

	// Token: 0x06003C94 RID: 15508 RVA: 0x00388798 File Offset: 0x00387798
	internal static CellVerticalAlignment ᜀ(string A_0)
	{
		int num = 19;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0110;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 1:
				if (!(A_0 == ClipboardData.b("൸ᑺർ", num)))
				{
					num2 = 2;
					continue;
				}
				return CellVerticalAlignment.Top;
			case 2:
				num2 = 8;
				continue;
			case 3:
				num2 = 1;
				continue;
			case 5:
				goto IL_0087;
			case 6:
				num2 = 7;
				continue;
			case 7:
				if (!(A_0 == ClipboardData.b("᭸ᑺॼ\u0b7e\uee80\uee82", num)))
				{
					goto IL_0110;
				}
				return CellVerticalAlignment.Bottom;
			case 8:
				if (!(A_0 == ClipboardData.b("\u1a78Ṻ፼\u0b7e\ue480\uf182", num)))
				{
					num2 = 6;
					continue;
				}
				return CellVerticalAlignment.Center;
			}
			if (A_0 != null)
			{
				num2 = 3;
				continue;
			}
			return CellVerticalAlignment.Top;
			IL_0110:
			num2 = 0;
		}
		return CellVerticalAlignment.Top;
		IL_0087:
		return CellVerticalAlignment.Top;
	}

	// Token: 0x06003C95 RID: 15509 RVA: 0x003888C8 File Offset: 0x003878C8
	internal static string ᜀ(CellVerticalAlignment A_0)
	{
		int num = 18;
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
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 1:
						goto IL_009A;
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
							switch (A_0)
							{
							case CellVerticalAlignment.Top:
								goto IL_0080;
							case CellVerticalAlignment.Center:
								goto IL_0071;
							case CellVerticalAlignment.Bottom:
								goto IL_009C;
							default:
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
					break;
				}
			}
		}
		IL_0071:
		return ClipboardData.b("᭷όቻ\u0a7d\ue57f\uf081", num);
		IL_0080:
		return ClipboardData.b("౷ᕹ౻", num);
		IL_009A:
		return "";
		IL_009C:
		return ClipboardData.b("\u1a77ᕹࡻ\u0a7d\uef7f\uef81", num);
	}
}
