using System;
using System.Xml;
using Spire.Pdf.Actions;
using Spire.Pdf.Xmp;

// Token: 0x02000A14 RID: 2580
internal class spr\u17D2 : spr\u19E2
{
	// Token: 0x06004FBF RID: 20415 RVA: 0x00404664 File Offset: 0x00403664
	internal spr\u17D2(XmpMetadata A_0, XmlNode A_1, string A_2, string A_3, string A_4, XmpArrayType A_5)
		: base(A_0, A_1, A_2, A_3, A_4)
	{
		this.ᜁ = A_5;
		this.Initialize();
	}

	// Token: 0x06004FC0 RID: 20416 RVA: 0x0040468C File Offset: 0x0040368C
	public string[] ᜄ()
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

	// Token: 0x06004FC1 RID: 20417 RVA: 0x004046D0 File Offset: 0x004036D0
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
		return this.ᜁ;
	}

	// Token: 0x06004FC2 RID: 20418 RVA: 0x00404714 File Offset: 0x00403714
	public new void ᜀ(string A_0)
	{
		int num = 11;
		while (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("ﾈ\uea8a\ue18c搜\uf490", num));
			}
		}
		XmlElement xmlElement = this.ᜂ();
		spr\u1DE0.ᜀ(xmlElement, A_0);
	}

	// Token: 0x06004FC3 RID: 20419 RVA: 0x00404780 File Offset: 0x00403780
	public new void ᜀ(int A_0)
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
		XmlElement xmlElement = this.ᜂ();
		spr\u1DE0.ᜀ(xmlElement, A_0);
	}

	// Token: 0x06004FC4 RID: 20420 RVA: 0x004047CC File Offset: 0x004037CC
	public new void ᜀ(float A_0)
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
		XmlElement xmlElement = this.ᜂ();
		spr\u1DE0.ᜀ(xmlElement, A_0);
	}

	// Token: 0x06004FC5 RID: 20421 RVA: 0x00404818 File Offset: 0x00403818
	public new void ᜀ(DateTime A_0)
	{
		int num = 15;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = A_0.ToString(PdfNamedAction.b("\uf48c\uf68e\ue890\uea92뢔\uda96풘뚚列ﮞ蚠\uf7a2芤\uefa6\ue1a8醪사슮记삲운馶\udfb8\uddba잼얾므", num));
		this.ᜀ(text);
	}

	// Token: 0x06004FC6 RID: 20422 RVA: 0x0040487C File Offset: 0x0040387C
	public new void ᜀ(DateTime A_0, string A_1)
	{
		int num = 13;
		while (A_1 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\ued8a\ue28cﶎﲐ\uf292\ue194", num));
			}
		}
		string text = A_0.ToString(A_1);
		this.ᜀ(text);
	}

	// Token: 0x06004FC7 RID: 20423 RVA: 0x004048EC File Offset: 0x004038EC
	public new void ᜀ(XmpStructure A_0)
	{
		int num = 10;
		while (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("ﮇﺉﺋﮍ\uf38f\ue691\ue193\ue495ﶗ", num));
			}
		}
		XmlElement xmlElement = this.ᜂ();
		spr\u1DE0.ᜀ(xmlElement, A_0.XmlData);
		this.ᜀ(xmlElement, A_0);
	}

	// Token: 0x06004FC8 RID: 20424 RVA: 0x00404964 File Offset: 0x00403964
	private XmlElement ᜂ()
	{
		int num = 2;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		XmlElement xmlElement = base.Xmp.ᜀ(PdfNamedAction.b("\uf27f\ue681\ue283", num), PdfNamedAction.b("\uec7f\ueb81", num), PdfNamedAction.b("\ue87f\uf681\uf083\uf685늇ꖉꎋ轢\ue78f\ue591몓\ue195ꮗ뒙\uf39b\uec9d잟趡閣龥醧鎩莫麭芯鶱蚳蒵閷좹\ud8bb\ud8bd\uedbf뇁뷃\ua8c5볇ꯉ듋\ue3cd뻏ꇑ\uf7d3", num));
		base.ᜆ().AppendChild(xmlElement);
		return xmlElement;
	}

	// Token: 0x06004FC9 RID: 20425 RVA: 0x004049EC File Offset: 0x004039EC
	private new string[] ᜀ()
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			string[] array;
			for (;;)
			{
				array = new string[1];
				int num2 = 4;
				for (;;)
				{
					XmlNodeList xmlNodeList;
					switch (num2)
					{
					case 0:
						goto IL_0137;
					case 1:
						return array;
					case 2:
						goto IL_00A9;
					case 3:
						return array;
					case 4:
						if (!base.XmlData.InnerXml.Contains(PdfNamedAction.b("\uf182\ue184\ue186", num)))
						{
							array[0] = base.XmlData.InnerText;
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0137;
						default:
							if (false)
							{
							}
							num2 = 10;
							continue;
						}
						break;
					case 5:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 9;
							continue;
						}
						XmlNode xmlNode = xmlNodeList[num3];
						array[num3] = xmlNode.InnerXml;
						num3++;
						num2 = 8;
						continue;
					}
					case 6:
						return array;
					case 7:
						if (true)
						{
						}
						array[0] = string.Empty;
						num2 = 6;
						continue;
					case 8:
						goto IL_00A9;
					case 9:
						num2 = 1;
						continue;
					case 10:
						xmlNodeList = base.ᜇ();
						num2 = 0;
						continue;
					}
					break;
					IL_00A9:
					num2 = 5;
					continue;
					IL_0137:
					if (xmlNodeList.Count == 0)
					{
						num2 = 7;
					}
					else
					{
						array = new string[xmlNodeList.Count];
						int num3 = 0;
						int count = xmlNodeList.Count;
						num2 = 2;
					}
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06004FCA RID: 20426 RVA: 0x00404B90 File Offset: 0x00403B90
	private new void ᜀ(XmlNode A_0, XmpEntityBase A_1)
	{
		int num = 0;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0062;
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
				if (A_0 == null)
				{
					num2 = 0;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0062:
			throw new ArgumentNullException(PdfNamedAction.b("\u0e7d\ue17f\uf081\ue183\ue885ﲇ", num));
			IL_008B:
			break;
			IL_00A1:
			A_1.ᜀ(A_0);
			return;
		}
		}
		throw new ArgumentNullException(PdfNamedAction.b("᭽\uee7f\uf681\ued83\uf285\uf187", num));
	}

	// Token: 0x04003985 RID: 14725
	internal new const string ᜀ = "yyyy-MM-dd'T'HH:mm:ss.ffzzz";

	// Token: 0x04003986 RID: 14726
	private XmpArrayType ᜁ;
}
