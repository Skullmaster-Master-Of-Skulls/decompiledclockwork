using System;
using System.Xml;
using Spire.Pdf.Actions;
using Spire.Pdf.Xmp;

// Token: 0x020009A9 RID: 2473
internal abstract class spr\u19E2 : XmpType
{
	// Token: 0x06004C33 RID: 19507 RVA: 0x003D4404 File Offset: 0x003D3404
	internal spr\u19E2(XmpMetadata A_0, XmlNode A_1, string A_2, string A_3, string A_4)
		: base(A_0, A_1, A_2, A_3, A_4)
	{
	}

	// Token: 0x06004C34 RID: 19508 RVA: 0x003D4420 File Offset: 0x003D3420
	public int ᜅ()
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
		return this.ᜀ();
	}

	// Token: 0x06004C35 RID: 19509
	protected abstract XmpArrayType ᜁ();

	// Token: 0x06004C36 RID: 19510 RVA: 0x003D4464 File Offset: 0x003D3464
	protected XmlElement ᜆ()
	{
		int num = 18;
		XmlNode xmlNode;
		for (;;)
		{
			string text = PdfNamedAction.b("뺏붑\ue693\uf295ﺗꂙ", num) + this.ᜂ();
			xmlNode = base.XmlData.SelectSingleNode(text, base.Xmp.NamespaceManager);
			if (xmlNode == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_007C;
			}
		}
		if (true)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("ﺏ\ufd91\uf093\uf395", num));
		IL_007C:
		if (false)
		{
		}
		return xmlNode as XmlElement;
	}

	// Token: 0x06004C37 RID: 19511 RVA: 0x003D44FC File Offset: 0x003D34FC
	protected virtual void ᜃ()
	{
		int num = 3;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				base.CreateEntity();
				string text = this.ᜂ();
				XmlElement xmlElement = base.Xmp.ᜀ(PdfNamedAction.b("\uf380\ue782\ue384", num), text, PdfNamedAction.b("\ue980\uf782\uf184\uf786뎈ꒊꊌ\uf88e\ue690\ue492뮔\ue096ꪘ떚\uf29c\ued9e욠貢钤麦邨銪芬龮莰鲲螴薶钸즺\ud9bc\ud9be\uecc0냂별꧆뷈\uaaca뗌\ue2ce뿐ꃒ\uf6d4", num));
				base.XmlData.AppendChild(xmlElement);
				num2 = 1;
				continue;
			}
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					goto IL_0098;
				}
				break;
			}
			if (this.ᜁ() == XmpArrayType.Unknown)
			{
				return;
			}
			num2 = 0;
		}
		IL_0098:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x06004C38 RID: 19512 RVA: 0x003D45BC File Offset: 0x003D35BC
	protected XmlNodeList ᜇ()
	{
		int num = 12;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		string text = PdfNamedAction.b("ꒉꎋﲍ\uf48f\uf491꺓歹\uf197", num);
		return this.ᜆ().SelectNodes(text, base.Xmp.NamespaceManager);
	}

	// Token: 0x06004C39 RID: 19513 RVA: 0x003D4628 File Offset: 0x003D3628
	private string ᜂ()
	{
		int num = 19;
		string text;
		for (;;)
		{
			text = XmpArrayType.Bag.ToString();
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					text = XmpArrayType.Seq.ToString();
					num2 = 4;
					continue;
				case 1:
					text = XmpArrayType.Alt.ToString();
					num2 = 3;
					continue;
				case 2:
					goto IL_00AE;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AE;
					default:
						goto IL_009B;
					}
					break;
				case 4:
					return text;
				case 5:
					if (base.XmlData.InnerXml.Contains(PdfNamedAction.b("\ue390\uf792\uf394궖쪘ﺚ\uec9c", num)))
					{
						num2 = 0;
						continue;
					}
					num2 = 2;
					continue;
				}
				break;
				IL_00AE:
				if (true)
				{
				}
				if (!base.XmlData.InnerXml.Contains(PdfNamedAction.b("\ue390\uf792\uf394궖\ud898\uf79a\ue99c", num)))
				{
					return text;
				}
				num2 = 1;
			}
		}
		IL_009B:
		if (false)
		{
		}
		return text;
	}

	// Token: 0x06004C3A RID: 19514 RVA: 0x003D4734 File Offset: 0x003D3734
	private int ᜀ()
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
		XmlNodeList xmlNodeList = this.ᜇ();
		return xmlNodeList.Count;
	}

	// Token: 0x04003632 RID: 13874
	protected new const string ᜀ = "li";
}
