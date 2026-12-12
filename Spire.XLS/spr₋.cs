using System;
using System.Drawing;
using System.Xml;
using Spire.Xls.Core;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;

// Token: 0x0200023D RID: 573
internal class spr\u208B
{
	// Token: 0x060022A5 RID: 8869 RVA: 0x001369EC File Offset: 0x001359EC
	public void ᜁ(XmlWriter A_0, GradientStops A_1, IWorkbook A_2)
	{
		int num = 13;
		int num2 = 1;
		for (;;)
		{
			IL_001D:
			switch (num2)
			{
			case 0:
				goto IL_0046;
			case 2:
				if (A_1 == null)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A1;
			case 3:
				goto IL_008B;
			}
			while (A_0 != null)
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
					num2 = 2;
					goto IL_001D;
				}
			}
			if (true)
			{
			}
			num2 = 0;
		}
		IL_0046:
		throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⑂㝄♆ⵈ≊⡌ⅎ═R⅔㡖⥘⡚", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("⑂㝄♆ⵈ\u0d4a\u244c⍎㵐", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
		this.ᜀ(A_0, A_1, A_2);
		A_0.WriteEndElement();
	}

	// Token: 0x060022A6 RID: 8870 RVA: 0x00136ACC File Offset: 0x00135ACC
	private void ᜀ(XmlWriter A_0, GradientStops A_1, IWorkbook A_2)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			int num2 = 5;
			for (;;)
			{
				int top;
				int left;
				Rectangle fillToRect;
				switch (num2)
				{
				case 0:
					goto IL_0319;
				case 1:
					goto IL_0319;
				case 2:
					goto IL_0314;
				case 3:
					goto IL_009C;
				case 4:
					if (top != 0)
					{
						if (true)
						{
						}
						num2 = 6;
						continue;
					}
					goto IL_02BA;
				case 6:
					A_0.WriteAttributeString(RecordTableEnumerator.b("㝂", num), top.ToString());
					num2 = 10;
					continue;
				case 7:
					goto IL_0181;
				case 8:
					if (left != 0)
					{
						num2 = 18;
						continue;
					}
					goto IL_012F;
				case 9:
				{
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("⑂㙄\u0b46㩈㽊", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
					int num3 = 0;
					int count = A_1.Count;
					num2 = 0;
					continue;
				}
				case 10:
					goto IL_02BA;
				case 11:
					num2 = 19;
					continue;
				case 12:
					goto IL_012F;
				case 13:
					goto IL_017C;
				case 14:
					goto IL_0392;
				case 15:
					A_0.WriteEndElement();
					num2 = 17;
					continue;
				case 16:
					num2 = 20;
					continue;
				case 17:
				{
					if (A_1.GradientType == GradientType.Liniar)
					{
						num2 = 14;
						continue;
					}
					A_0.WriteStartElement(RecordTableEnumerator.b("㍂⑄㍆ⅈ", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
					string text = A_1.GradientType.ToString().ToLower();
					A_0.WriteAttributeString(RecordTableEnumerator.b("㍂⑄㍆ⅈ", num), text);
					fillToRect = A_1.FillToRect;
					num2 = 24;
					continue;
				}
				case 18:
					A_0.WriteAttributeString(RecordTableEnumerator.b("⽂", num), left.ToString());
					num2 = 12;
					continue;
				case 19:
					if (fillToRect.Top == 0)
					{
						num2 = 21;
						continue;
					}
					goto IL_0181;
				case 20:
					if (fillToRect.Bottom != 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_0459;
				case 21:
					num2 = 22;
					continue;
				case 22:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0138;
					default:
						if (false)
						{
						}
						if (fillToRect.Right == 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_0181;
					}
					break;
				case 23:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 15;
						continue;
					}
					this.ᜀ(A_0, A_1[num3], A_2);
					num3++;
					num2 = 1;
					continue;
				}
				case 24:
					if (fillToRect.Left == 0)
					{
						num2 = 11;
						continue;
					}
					goto IL_0181;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 9;
				continue;
				IL_0138:
				num2 = 4;
				continue;
				IL_012F:
				top = fillToRect.Top;
				goto IL_0138;
				IL_0181:
				A_0.WriteStartElement(RecordTableEnumerator.b("╂ⱄ⭆╈Ὂ≌ᵎ㑐げ⅔", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
				left = fillToRect.Left;
				num2 = 8;
				continue;
				IL_02BA:
				A_0.WriteAttributeString(RecordTableEnumerator.b("ㅂ", num), fillToRect.Right.ToString());
				A_0.WriteAttributeString(RecordTableEnumerator.b("⅂", num), fillToRect.Bottom.ToString());
				A_0.WriteEndElement();
				num2 = 2;
				continue;
				IL_0319:
				num2 = 23;
			}
			IL_009C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
			IL_017C:
			throw new ArgumentNullException(RecordTableEnumerator.b("⑂㝄♆ⵈ≊⡌ⅎ═R⅔㡖⥘⡚", num));
			IL_0314:
			goto IL_0459;
			IL_0392:
			A_0.WriteStartElement(RecordTableEnumerator.b("⽂ⱄ⥆", num), RecordTableEnumerator.b("⭂ㅄ㍆㥈煊扌恎≐げ㵔㉖㑘㩚⹜煞\u0e60።d०ᅨ٪Ŭ८ṰŲᡴᙶ൸ࡺ卼ၾ\uf380\ue482ꪄ\ue386ﮈ\uea8a戴\ue68eﾐ\uf492\uf894ﮖ뚘ꦚ궜꾞鞠貢좤욦삨얪", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("≂⭄⁆", num), A_1.Angle.ToString());
			A_0.WriteAttributeString(RecordTableEnumerator.b("あ♄♆╈⹊⥌", num), RecordTableEnumerator.b("牂", num));
			A_0.WriteEndElement();
			return;
			IL_0459:
			A_0.WriteEndElement();
			return;
		}
		}
	}

	// Token: 0x060022A7 RID: 8871 RVA: 0x00136F38 File Offset: 0x00135F38
	private void ᜀ(XmlWriter A_0, XlsGradientStop A_1, IWorkbook A_2)
	{
		int num = 17;
		int num2 = 3;
		for (;;)
		{
			IL_001D:
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			case 1:
				goto IL_008B;
			case 2:
				goto IL_003E;
			}
			while (A_0 != null)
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
					num2 = 0;
					goto IL_001D;
				}
			}
			num2 = 2;
		}
		IL_003E:
		throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
		IL_008B:
		throw new ArgumentNullException(RecordTableEnumerator.b("⁆㭈⩊⥌♎㑐㵒⅔іⵘ㑚ⵜ", num));
		IL_00A1:
		A_0.WriteStartElement(RecordTableEnumerator.b("⁆㩈", num), RecordTableEnumerator.b("⽆㵈㽊㵌畎繐籒♔㑖ㅘ㹚ぜ㹞በ䵢\u0a64ᝦ౨ժᕬɮᵰᕲ\u1a74նᑸ\u1a7aॼ౾꾀\uec82\uf784\ue086Ꚉ\uef8aﾌ\uee8e\ue690朗ﮔ\uf096\uf498\uf79a늜궞醠鎢鎤袦쒨쪪쒬솮", num));
		A_0.WriteAttributeString(RecordTableEnumerator.b("㝆♈㡊", num), A_1.Position.ToString());
		spr\u1CFF.ᜀ(A_0, A_1.OColor.ᜁ(A_2), A_1.Transparency, A_1.Tint, A_1.Shade);
		A_0.WriteEndElement();
	}
}
