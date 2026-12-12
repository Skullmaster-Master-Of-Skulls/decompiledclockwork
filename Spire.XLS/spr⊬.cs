using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Xml;
using Spire.Xls;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Shapes;
using Spire.Xls.Core.Spreadsheet.XmlSerialization;

// Token: 0x0200023C RID: 572
internal class spr\u22AC : spr᠙
{
	// Token: 0x0600229F RID: 8863 RVA: 0x00136390 File Offset: 0x00135390
	public override void ᜀ(XmlWriter A_0, XlsShape A_1, sprᡟ A_2, RelationsCollection A_3)
	{
		int num = 18;
		for (;;)
		{
			A_0.WriteStartElement(RecordTableEnumerator.b("㭇≉ⵋ㹍㕏", num), RecordTableEnumerator.b("㵇㡉≋瑍⍏ㅑ㱓㍕㕗㭙⽛獝ൟୡݣᑥݧᥩ\u036b\u086dѯ影\u1773\u1975ᕷ䁹\u0a7b\u137d\uec7f", num));
			string text = '#' + string.Format(RecordTableEnumerator.b("ᝇ㉉籋繍恏扑\u0b53≕⍗橙⅛", num), A_1.InnerSpRecord.\u1714());
			string text2 = string.Format(RecordTableEnumerator.b("ᝇ㉉籋繍恏扑\u0b53╕⍗橙⅛", num), A_1.ShapeId);
			A_0.WriteAttributeString(RecordTableEnumerator.b("ⅇ⹉", num), text2);
			A_0.WriteAttributeString(RecordTableEnumerator.b("㱇㍉㱋⭍", num), text);
			List<string> list = new List<string>();
			this.ᜀ(list, A_1);
			spr\u1A65.ᜀ(A_0, list);
			A_0.WriteAttributeString(RecordTableEnumerator.b("⹇⍉⁋≍㕏㙑", num), RecordTableEnumerator.b("㱇", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("⹇⍉⁋≍㍏㵑㡓㥕⩗", num), RecordTableEnumerator.b("㽇⍉≋⩍㽏║瑓ൕ湗潙ś", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑こ", num), RecordTableEnumerator.b("㱇", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("㭇㹉㹋⅍㭏㝑㝓㥕㑗㕙⹛", num), RecordTableEnumerator.b("㽇⍉≋⩍㽏║S㍕⁗⹙籛՝噟噡㥣", num));
			A_0.WriteAttributeString(RecordTableEnumerator.b("❇灉╋⁍⍏㝑⁓㭕㝗㹙㥛", num), RecordTableEnumerator.b("⥇㽉㡋⅍", num));
			A_0.WriteStartElement(RecordTableEnumerator.b("㹇", num), RecordTableEnumerator.b("၇♉㽋ࡍ㥏㹑㡓", num), null);
			A_0.WriteAttributeString(RecordTableEnumerator.b("⭇╉⁋⅍≏恑", num), RecordTableEnumerator.b("㽇⍉≋⩍㽏║瑓ൕ湗潙ś", num));
			if (true)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_021B;
				case 1:
					if (!A_1.HasBorder)
					{
						goto IL_021D;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021B;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
					A_0.WriteEndElement();
					num2 = 0;
					continue;
				}
				break;
			}
		}
		IL_021B:
		IL_021D:
		base.ᜀ(A_0, A_1, A_2, string.Empty, true, A_3);
		base.ᜀ(A_0, A_1, RecordTableEnumerator.b("ᡇ⍉⽋㩍", num));
		A_0.WriteEndElement();
	}

	// Token: 0x060022A0 RID: 8864 RVA: 0x001365E8 File Offset: 0x001355E8
	protected override void ᜀ(XmlWriter A_0, XlsShape A_1)
	{
		int num = 14;
		for (;;)
		{
			base.ᜀ(A_0, A_1);
			A_0.WriteElementString(RecordTableEnumerator.b("\u0743E", num), RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num), RecordTableEnumerator.b("ᑃ⽅⭇㹉", num));
			A_0.WriteElementString(RecordTableEnumerator.b("Ճ㍅㱇╉\u1c4b❍㍏♑", num), RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num), string.Empty);
			XlsBitmapShape xlsBitmapShape = A_1 as XlsBitmapShape;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (xlsBitmapShape.IsCamera)
					{
						num2 = 5;
						continue;
					}
					return;
				case 1:
					if (!xlsBitmapShape.IsDDE)
					{
						goto IL_0103;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
					A_0.WriteElementString(RecordTableEnumerator.b("CɅ\u0d47", num), RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num), null);
					num2 = 3;
					continue;
				case 3:
					goto IL_0103;
				case 4:
					return;
				case 5:
					A_0.WriteElementString(RecordTableEnumerator.b("\u0743❅╇⽉㹋⽍", num), RecordTableEnumerator.b("ㅃ㑅♇灉㽋ⵍ㡏㝑㥓㝕⭗睙ㅛ㝝\u035fၡ\u0b63ᕥݧ౩ᡫ䍭፯ᵱᥳ䱵\u1777ᱹ\u1a7b\u177d\ue37f\ue781뺃\ue385\uf087\ue989\ue98b\ue28d", num), null);
					num2 = 4;
					continue;
				}
				break;
				IL_0103:
				num2 = 0;
			}
		}
	}

	// Token: 0x060022A1 RID: 8865 RVA: 0x00136754 File Offset: 0x00135754
	private new void ᜀ(List<string> A_0, XlsShape A_1)
	{
		int num = 9;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		A_0.Add(RecordTableEnumerator.b("伾⹀あⱄ㍆⁈⑊⍌畎ぐㅒ♔㡖㕘⹚⥜㩞", num));
		this.ᜀ(A_0, RecordTableEnumerator.b("刾\u2040ㅂ≄⹆❈晊⅌⩎㝐❒", num), A_1.Left);
		this.ᜀ(A_0, RecordTableEnumerator.b("刾\u2040ㅂ≄⹆❈晊㥌⁎⅐", num), A_1.Top);
		this.ᜀ(A_0, RecordTableEnumerator.b("䠾⡀❂ㅄ⽆", num), A_1.Width);
		this.ᜀ(A_0, RecordTableEnumerator.b("圾⑀⩂≄⽆㵈", num), A_1.Height);
	}

	// Token: 0x060022A2 RID: 8866 RVA: 0x00136818 File Offset: 0x00135818
	private new void ᜀ(List<string> A_0, string A_1, int A_2)
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		double num2 = Math.Round(spr\u17FF.ᜀ((double)A_2, MeasureUnits.Point), 2);
		A_0.Add(string.Format(RecordTableEnumerator.b("䄹\u0c3b䌽稿㥁畃㭅㡇㹉", num), A_1, num2));
	}

	// Token: 0x060022A3 RID: 8867 RVA: 0x0013688C File Offset: 0x0013588C
	protected override string ᜀ(XlsShape A_0, sprᡟ A_1, bool A_2, RelationsCollection A_3)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			Image picture;
			int blipId;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_004D;
				case 1:
					goto IL_0058;
				case 2:
					num2 = 1;
					continue;
				case 4:
					if (true)
					{
					}
					if (!A_2)
					{
						num2 = 2;
						continue;
					}
					num2 = 5;
					continue;
				case 5:
					goto IL_00DF;
				}
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					XlsBitmapShape xlsBitmapShape = A_0 as XlsBitmapShape;
					picture = xlsBitmapShape.Picture;
					blipId = (int)xlsBitmapShape.BlipId;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BF;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
			}
			IL_004D:
			goto IL_00BF;
			IL_0058:
			ImageFormat imageFormat = ImageFormat.Png;
			goto IL_00E7;
			IL_00BF:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔵倷嬹䰻嬽", num));
			IL_00DF:
			imageFormat = picture.RawFormat;
			IL_00E7:
			ImageFormat imageFormat2 = imageFormat;
			sprវ sprវ = A_1.ᜋ();
			A_1.ᜋ().ᜁ(imageFormat2);
			string text = sprវ.ᜃ(blipId - 1);
			string text2 = A_3.GenerateRelationId();
			A_3[text2] = new sprᦨ('/' + text, RecordTableEnumerator.b("帵䰷丹䰻н漿流㝃╅⁇⽉⅋⽍⍏籑㭓♕㵗㑙\u245b㍝\u0c5fѡ\u0b63ᑥէ୩ᡫᵭ幯ᵱٳᅵ坷ᕹ\u1a7b\u187d\ue97f\ue181\ue183슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093릕ꪗꪙ겛ꢝ辟킡솣쪥즧\udea9얫솭\udeaf솱\udcb3\udfb5좷즹鎻ힽ궿ꏁꏃꏅ", num));
			return text2;
		}
		}
	}
}
