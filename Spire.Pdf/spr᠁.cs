using System;
using System.Reflection;
using System.Xml;
using Spire.Pdf.Actions;
using Spire.Pdf.Xmp;

// Token: 0x02000B57 RID: 2903
[DefaultMember("Item")]
internal class spr\u1801 : spr\u19E2
{
	// Token: 0x06005B23 RID: 23331 RVA: 0x0048F178 File Offset: 0x0048E178
	internal spr\u1801(XmpMetadata A_0, XmlNode A_1, string A_2, string A_3, string A_4)
		: base(A_0, A_1, A_2, A_3, A_4)
	{
	}

	// Token: 0x06005B24 RID: 23332 RVA: 0x0048F194 File Offset: 0x0048E194
	public new string ᜀ()
	{
		int num = 2;
		int num2 = 4;
		XmlElement xmlElement;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0090;
			case 1:
				xmlElement = this.ᜀ(PdfNamedAction.b("\uf87f꾁\ue083\ue385\uee87\ueb89曆\ue28d\ue48f", num));
				num2 = 3;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0050;
				default:
					if (false)
					{
					}
					xmlElement = this.ᜁ(PdfNamedAction.b("\uf87f꾁\ue083\ue385\uee87\ueb89曆\ue28d\ue48f", num));
					num2 = 0;
					continue;
				}
				break;
			case 3:
				if (xmlElement == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_006C;
			}
			goto IL_002D;
			IL_0050:
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_002D:
			if (base.XmlData.InnerXml.Contains(PdfNamedAction.b("\uf27f\ue681\ue283", num)))
			{
				goto IL_0050;
			}
			goto IL_00DE;
		}
		IL_006C:
		return xmlElement.InnerXml;
		IL_0090:
		goto IL_006C;
		IL_00DE:
		return base.XmlData.InnerText;
	}

	// Token: 0x06005B25 RID: 23333 RVA: 0x0048F28C File Offset: 0x0048E28C
	public void ᜃ(string A_0)
	{
		int num = 2;
		int num2 = 0;
		XmlElement xmlElement;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0069;
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				default:
					goto IL_00AB;
				}
				break;
			case 3:
				if (xmlElement == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00C5;
			case 4:
				xmlElement = this.ᜁ(PdfNamedAction.b("\uf87f꾁\ue083\ue385\uee87\ueb89曆\ue28d\ue48f", num));
				num2 = 1;
				continue;
			}
			goto IL_002D;
			IL_0030:
			num2 = 2;
			continue;
			IL_002D:
			if (A_0 == null)
			{
				goto IL_0030;
			}
			xmlElement = this.ᜀ(PdfNamedAction.b("\uf87f꾁\ue083\ue385\uee87\ueb89曆\ue28d\ue48f", num));
			num2 = 3;
		}
		IL_0069:
		goto IL_00C5;
		IL_00AB:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("쑿\ue781\ue283\ue785ﶇ\ue689\uf88b\uda8d\uf58f\uea91\ue093", num));
		IL_00C5:
		spr\u1DE0.ᜀ(xmlElement, A_0);
	}

	// Token: 0x06005B26 RID: 23334 RVA: 0x0048F368 File Offset: 0x0048E368
	public string ᜂ(string A_0)
	{
		string text;
		for (;;)
		{
			text = null;
			XmlElement xmlElement = this.ᜀ(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					text = xmlElement.InnerXml;
					if (true)
					{
					}
					num = 1;
					continue;
				case 1:
					return text;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return text;
					default:
						if (false)
						{
						}
						if (xmlElement != null)
						{
							num = 0;
							continue;
						}
						return text;
					}
					break;
				}
				break;
			}
		}
		return text;
	}

	// Token: 0x06005B27 RID: 23335 RVA: 0x0048F3E8 File Offset: 0x0048E3E8
	public new void ᜀ(string A_0, string A_1)
	{
		int num = 7;
		int num2 = 2;
		XmlElement xmlElement;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0054;
			case 1:
				if (xmlElement == null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00AB;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0030;
				default:
					goto IL_0089;
				}
				break;
			case 4:
				xmlElement = this.ᜁ(A_0);
				num2 = 0;
				continue;
			}
			goto IL_002D;
			IL_0030:
			num2 = 3;
			continue;
			IL_002D:
			if (A_1 == null)
			{
				goto IL_0030;
			}
			xmlElement = this.ᜀ(A_0);
			num2 = 1;
		}
		IL_0054:
		goto IL_00AB;
		IL_0089:
		if (true)
		{
		}
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf384\ue686\ue588ﺊ\ue88c", num));
		IL_00AB:
		spr\u1DE0.ᜀ(xmlElement, A_1);
	}

	// Token: 0x06005B28 RID: 23336 RVA: 0x0048F4A8 File Offset: 0x0048E4A8
	protected override XmpArrayType ᜁ()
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
		return XmpArrayType.Alt;
	}

	// Token: 0x06005B29 RID: 23337 RVA: 0x0048F4E4 File Offset: 0x0048E4E4
	public void ᜁ(string A_0, string A_1)
	{
		int num = 16;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_008B;
			case 2:
				goto IL_0062;
			case 3:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_00A1;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_00A1;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
				break;
			}
		}
		IL_0062:
		throw new ArgumentNullException(PdfNamedAction.b("\ue28d\uf18fﲑ\uf393", num));
		IL_008B:
		throw new ArgumentNullException(PdfNamedAction.b("\uf88d\uf18fﺑ\ue193\uf395", num));
		IL_00A1:
		XmlElement xmlElement = this.ᜁ(A_0);
		spr\u1DE0.ᜀ(xmlElement, A_1);
	}

	// Token: 0x06005B2A RID: 23338 RVA: 0x0048F5A4 File Offset: 0x0048E5A4
	protected override void ᜃ()
	{
		int num = 4;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		base.ᜃ();
		this.ᜁ(PdfNamedAction.b("嬨\ua983\ue285\ued87\uec89\ued8bﮍﲏ\ue691", num));
	}

	// Token: 0x06005B2B RID: 23339 RVA: 0x0048F604 File Offset: 0x0048E604
	private XmlElement ᜁ(string A_0)
	{
		int num = 10;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			if (A_0 != null)
			{
				XmlElement xmlElement = base.Xmp.ᜀ(PdfNamedAction.b("慎\uee89\uea8b", num), PdfNamedAction.b("\ue487\ue389", num), PdfNamedAction.b("\ue087ﺉ\uf88bﺍꪏ붑뮓\ue195\uef97\ued99늛\ue99d鎟財쮣풥쾧薩鶫鞭覯讱鮳蚵誷閹躻貽\uedbf냁ꃃꃅ\ue5c7막뗋ꃍ\ua4cf돑곓ﯕ뛗꧙ￛ", num));
				base.ᜆ().AppendChild(xmlElement);
				XmlAttribute xmlAttribute = base.Xmp.ᜀ(PdfNamedAction.b("\uf087\ue789\ue08b", num), PdfNamedAction.b("\ue487\ueb89\ue28b\ue98d", num), PdfNamedAction.b("\ue087ﺉ\uf88bﺍꪏ붑뮓\ue195\uef97\ued99늛\ue99d鎟財쮣풥쾧薩\uf4ab\ue3adﲯ鶱薳辵膷芹鎻킽ꆿ꿁ꇃ뗅룇ꯉ꿋ꯍ", num), A_0);
				xmlElement.Attributes.Append(xmlAttribute);
				return xmlElement;
			}
			break;
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue487\ueb89\ue28b\ue98d", num));
	}

	// Token: 0x06005B2C RID: 23340 RVA: 0x0048F6EC File Offset: 0x0048E6EC
	private new XmlElement ᜀ(string A_0)
	{
		int num = 3;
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
			if (A_0 != null)
			{
				string text = PdfNamedAction.b("꾀겂\uf784\ue386\uef88놊\ue18c\ue68e쪐펒\ued94殺\uf598ꆚ\uf19cﺞ쾠쒢颤薦", num) + A_0 + PdfNamedAction.b("ꎀ\ude82", num);
				XmlNode xmlNode = base.ᜆ().SelectSingleNode(text, base.Xmp.NamespaceManager);
				return xmlNode as XmlElement;
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ued80\ue282\ueb84\ue086", num));
	}

	// Token: 0x04003F8E RID: 16270
	private new const string ᜀ = "x-default";

	// Token: 0x04003F8F RID: 16271
	private const string ᜁ = "lang";
}
