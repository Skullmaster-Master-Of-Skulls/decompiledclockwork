using System;
using System.Collections;
using System.IO;
using System.Xml;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x02000565 RID: 1381
internal class spr\u20C4
{
	// Token: 0x060025B4 RID: 9652 RVA: 0x001D0358 File Offset: 0x001CF358
	public spr\u20C4(Stream A_0)
	{
		A_0.Position = 0L;
		this.ᜀ = sprល.ᜀ(A_0);
		this.ᜀ.MoveToContent();
	}

	// Token: 0x060025B5 RID: 9653 RVA: 0x001D038C File Offset: 0x001CF38C
	public spr\u20C4(string A_0, Hashtable A_1)
	{
		this.ᜀ = sprល.ᜀ(A_0, A_1);
		this.ᜀ.MoveToContent();
	}

	// Token: 0x060025B6 RID: 9654 RVA: 0x001D03B8 File Offset: 0x001CF3B8
	public string \u1715()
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
		return this.ᜀ.Prefix;
	}

	// Token: 0x060025B7 RID: 9655 RVA: 0x001D0400 File Offset: 0x001CF400
	public string ᜟ()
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
		return this.ᜀ.LocalName;
	}

	// Token: 0x060025B8 RID: 9656 RVA: 0x001D0448 File Offset: 0x001CF448
	private bool ᜀ()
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
		return this.ᜀ.IsEmptyElement;
	}

	// Token: 0x060025B9 RID: 9657 RVA: 0x001D0490 File Offset: 0x001CF490
	public string \u1717()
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
		return this.ᜀ.Value;
	}

	// Token: 0x060025BA RID: 9658 RVA: 0x001D04D8 File Offset: 0x001CF4D8
	public int \u171B()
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
		return sprᜌ.ᜐ(this.\u1717());
	}

	// Token: 0x060025BB RID: 9659 RVA: 0x001D0520 File Offset: 0x001CF520
	public double \u1716()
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
		return sprᜌ.ᜏ(this.\u1717());
	}

	// Token: 0x060025BC RID: 9660 RVA: 0x001D0568 File Offset: 0x001CF568
	internal virtual bool ᜂ()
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
		return this.ᜀ(this.\u1717());
	}

	// Token: 0x060025BD RID: 9661 RVA: 0x001D05B0 File Offset: 0x001CF5B0
	public int \u1713()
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
		return (int)(sprᜌ.ᜅ(this.ᜀ.Value) & (long)((ulong)(-1)));
	}

	// Token: 0x060025BE RID: 9662 RVA: 0x001D0600 File Offset: 0x001CF600
	public string \u1718()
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
		return this.ᜀ.NamespaceURI;
	}

	// Token: 0x060025BF RID: 9663 RVA: 0x001D0648 File Offset: 0x001CF648
	internal XmlReader ᜠ()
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
		return this.ᜀ;
	}

	// Token: 0x060025C0 RID: 9664 RVA: 0x001D068C File Offset: 0x001CF68C
	public bool ᜃ(string A_0)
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
		return this.ᜀ(A_0, XmlDoccumentTextHandling.None);
	}

	// Token: 0x060025C1 RID: 9665 RVA: 0x001D06D0 File Offset: 0x001CF6D0
	public bool ᜀ(string A_0, XmlDoccumentTextHandling A_1)
	{
		for (;;)
		{
			this.ᜀ.MoveToElement();
			int num = 17;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 12;
					continue;
				case 1:
				{
					XmlNodeType nodeType;
					switch (nodeType)
					{
					case XmlNodeType.Element:
						return true;
					case XmlNodeType.Attribute:
						goto IL_0135;
					case XmlNodeType.Text:
					case XmlNodeType.CDATA:
						num = 2;
						continue;
					default:
						num = 6;
						continue;
					}
					break;
				}
				case 2:
					if ((A_1 & XmlDoccumentTextHandling.Text) != XmlDoccumentTextHandling.None)
					{
						num = 4;
						continue;
					}
					goto IL_0135;
				case 3:
					return true;
				case 4:
					return true;
				case 5:
					goto IL_0135;
				case 6:
					num = 10;
					continue;
				case 7:
					return false;
				case 8:
					if (this.ᜅ(A_0))
					{
						num = 7;
						continue;
					}
					goto IL_0135;
				case 9:
					if ((A_1 & XmlDoccumentTextHandling.SignificantWhitespace) != XmlDoccumentTextHandling.None)
					{
						num = 15;
						continue;
					}
					goto IL_0135;
				case 10:
				{
					XmlNodeType nodeType;
					switch (nodeType)
					{
					case XmlNodeType.Whitespace:
						num = 14;
						continue;
					case XmlNodeType.SignificantWhitespace:
						num = 9;
						continue;
					case XmlNodeType.EndElement:
						num = 8;
						continue;
					default:
						num = 18;
						continue;
					}
					break;
				}
				case 11:
					return false;
				case 12:
					if (this.ᜟ() == A_0)
					{
						num = 16;
						continue;
					}
					goto IL_0135;
				case 13:
				{
					if (!this.ᜀ.Read())
					{
						num = 11;
						continue;
					}
					XmlNodeType nodeType = this.ᜀ.NodeType;
					if (true)
					{
					}
					num = 1;
					continue;
				}
				case 14:
					if ((A_1 & XmlDoccumentTextHandling.Whitespace) != XmlDoccumentTextHandling.None)
					{
						num = 3;
						continue;
					}
					goto IL_0135;
				case 15:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
					default:
						goto IL_01C9;
					}
					break;
				case 16:
					return false;
				case 17:
					goto IL_0068;
				case 18:
					num = 5;
					continue;
				}
				break;
				IL_0068:
				if (this.ᜀ())
				{
					num = 0;
					continue;
				}
				IL_0135:
				num = 13;
			}
		}
		return true;
		IL_01C9:
		if (false)
		{
		}
		return true;
	}

	// Token: 0x060025C2 RID: 9666 RVA: 0x001D08F0 File Offset: 0x001CF8F0
	public virtual void ᜁ()
	{
		for (;;)
		{
			IL_0028:
			this.ᜀ.MoveToElement();
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜀ.Skip();
					num = 6;
					continue;
				case 1:
					goto IL_004F;
				case 2:
				{
					string text;
					if (this.ᜅ(text))
					{
						num = 3;
						continue;
					}
					this.ᜀ.Read();
					num = 7;
					continue;
				}
				case 3:
					return;
				case 4:
				{
					if (this.ᜀ())
					{
						num = 1;
						continue;
					}
					string text = this.ᜟ();
					num = 5;
					continue;
				}
				case 5:
					goto IL_00C4;
				case 6:
					goto IL_00C4;
				case 7:
					if (this.ᜀ.NodeType == XmlNodeType.Element)
					{
						num = 0;
						continue;
					}
					goto IL_00C4;
				}
				goto IL_0028;
				IL_00C4:
				num = 2;
			}
			IL_004F:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00BD;
			}
		}
		IL_00BD:
		if (false)
		{
		}
	}

	// Token: 0x060025C3 RID: 9667 RVA: 0x001D09F8 File Offset: 0x001CF9F8
	public bool ᜅ(string A_0)
	{
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003D;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (this.ᜀ.NodeType != XmlNodeType.EndElement)
		{
			return false;
		}
		IL_003D:
		return this.ᜟ() == A_0;
	}

	// Token: 0x060025C4 RID: 9668 RVA: 0x001D0A54 File Offset: 0x001CFA54
	public string ᜀ(string A_0, string A_1)
	{
		string text;
		for (;;)
		{
			text = A_1;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜟ() == A_0)
						{
							num = 2;
							continue;
						}
						goto IL_0052;
					case 1:
						goto IL_0090;
					case 2:
						text = this.ᜀ.Value;
						num = 1;
						continue;
					case 3:
						goto IL_0077;
					case 4:
						goto IL_0052;
					case 5:
						if (!this.ᜀ.MoveToNextAttribute())
						{
							num = 3;
							continue;
						}
						num = 0;
						continue;
					}
					break;
					IL_0052:
					if (true)
					{
					}
					num = 5;
				}
				break;
			}
			}
		}
		IL_0077:
		IL_0090:
		this.ᜀ.MoveToElement();
		return text;
	}

	// Token: 0x060025C5 RID: 9669 RVA: 0x001D0B28 File Offset: 0x001CFB28
	public int ᜀ(string A_0, int A_1)
	{
		string text;
		for (;;)
		{
			if (true)
			{
			}
			text = this.ᜀ(A_0, null);
			if (text == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002E;
			}
		}
		return A_1;
		IL_002E:
		if (false)
		{
		}
		return sprᜌ.ᜐ(text);
	}

	// Token: 0x060025C6 RID: 9670 RVA: 0x001D0B7C File Offset: 0x001CFB7C
	public double ᜀ(string A_0, double A_1)
	{
		string text;
		for (;;)
		{
			text = this.ᜀ(A_0, null);
			if (text == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0026;
			}
		}
		return A_1;
		IL_0026:
		if (true)
		{
		}
		if (false)
		{
		}
		return sprᜌ.ᜏ(text);
	}

	// Token: 0x060025C7 RID: 9671 RVA: 0x001D0BD0 File Offset: 0x001CFBD0
	public bool ᜀ(string A_0, bool A_1)
	{
		string text;
		for (;;)
		{
			text = this.ᜀ(A_0, null);
			if (text == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002E;
			}
		}
		if (true)
		{
		}
		return A_1;
		IL_002E:
		if (false)
		{
		}
		return this.ᜀ(text);
	}

	// Token: 0x060025C8 RID: 9672 RVA: 0x001D0C24 File Offset: 0x001CFC24
	private bool ᜀ(string A_0)
	{
		int num = 11;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00AD;
			case 2:
				if (!(A_0 == PdfNamedAction.b("ﶈ力\uf88c\uea8e", num)))
				{
					num2 = 0;
					continue;
				}
				goto IL_00AF;
			case 3:
				num2 = 2;
				continue;
			}
			IL_0029:
			if (A_0 == PdfNamedAction.b("뢈", num))
			{
				goto IL_00AF;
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
				num2 = 3;
				continue;
			}
			goto IL_0029;
		}
		IL_00AD:
		return A_0 == PdfNamedAction.b("ﶈ", num);
		IL_00AF:
		if (true)
		{
		}
		return true;
	}

	// Token: 0x060025C9 RID: 9673 RVA: 0x001D0CEC File Offset: 0x001CFCEC
	public Guid ᜀ(string A_0, Guid A_1)
	{
		string text;
		for (;;)
		{
			text = this.ᜀ(A_0, null);
			if (text == null)
			{
				break;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_002E;
			}
		}
		if (true)
		{
		}
		return A_1;
		IL_002E:
		if (false)
		{
		}
		return new Guid(text);
	}

	// Token: 0x060025CA RID: 9674 RVA: 0x001D0D40 File Offset: 0x001CFD40
	public bool \u171C()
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
		return this.ᜀ.MoveToElement();
	}

	// Token: 0x060025CB RID: 9675 RVA: 0x001D0D88 File Offset: 0x001CFD88
	public bool \u171A()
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
		return this.ᜁ(true);
	}

	// Token: 0x060025CC RID: 9676 RVA: 0x001D0DCC File Offset: 0x001CFDCC
	public bool ᜁ(bool A_0)
	{
		int num = 19;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(this.ᜀ.Prefix != PdfNamedAction.b("\ue990ﺒ璉練\uea98", num)))
				{
					num2 = 4;
					continue;
				}
				return true;
			case 1:
				return false;
			case 2:
				if (!this.ᜀ.MoveToNextAttribute())
				{
					num2 = 1;
					continue;
				}
				num2 = 0;
				continue;
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				num2 = 6;
				continue;
			case 5:
				goto IL_007A;
			case 6:
				if (!A_0)
				{
					num2 = 5;
					continue;
				}
				goto IL_00B1;
			}
			goto IL_0047;
			IL_00B1:
			num2 = 2;
			continue;
			IL_0047:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return true;
			default:
				if (false)
				{
				}
				goto IL_00B1;
			}
		}
		return true;
		IL_007A:
		return true;
	}

	// Token: 0x060025CD RID: 9677 RVA: 0x001D0EB0 File Offset: 0x001CFEB0
	public string \u1714()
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
		return this.ᜀ.ReadString();
	}

	// Token: 0x060025CE RID: 9678 RVA: 0x001D0EF8 File Offset: 0x001CFEF8
	public int \u1719()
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
		return sprᜌ.ᜐ(this.\u1714());
	}

	// Token: 0x060025CF RID: 9679 RVA: 0x001D0F40 File Offset: 0x001CFF40
	public bool \u171D()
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
		return sprᜌ.ᜂ(this.\u1714());
	}

	// Token: 0x060025D0 RID: 9680 RVA: 0x001D0F88 File Offset: 0x001CFF88
	public string \u171E()
	{
		string text;
		for (;;)
		{
			text = this.ᜀ.ReadOuterXml();
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					return text;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E8;
					default:
						if (false)
						{
						}
						if (this.ᜀ.NodeType != XmlNodeType.Text)
						{
							num = 7;
							continue;
						}
						goto IL_00B6;
					}
					break;
				case 3:
					if (this.ᜀ.NodeType != XmlNodeType.Whitespace)
					{
						num = 0;
						continue;
					}
					goto IL_00B6;
				case 4:
					goto IL_008F;
				case 5:
					goto IL_008F;
				case 6:
					if (this.ᜀ.NodeType != XmlNodeType.Comment)
					{
						goto IL_00E8;
					}
					goto IL_00B6;
				case 7:
					num = 6;
					continue;
				}
				break;
				IL_008F:
				num = 3;
				continue;
				IL_00B6:
				this.ᜀ.Read();
				num = 5;
				continue;
				IL_00E8:
				num = 1;
			}
		}
		return text;
	}

	// Token: 0x060025D1 RID: 9681 RVA: 0x001D108C File Offset: 0x001D008C
	public string ᜄ(string A_0)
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
		return this.ᜀ.LookupNamespace(A_0);
	}

	// Token: 0x04001EFD RID: 7933
	private readonly XmlTextReader ᜀ;
}
