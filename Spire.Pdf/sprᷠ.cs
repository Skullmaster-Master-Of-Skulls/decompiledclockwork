using System;
using System.Globalization;
using System.Xml;
using Spire.Pdf.Actions;

// Token: 0x02000830 RID: 2096
internal class spr\u1DE0
{
	// Token: 0x06004021 RID: 16417 RVA: 0x00337014 File Offset: 0x00336014
	private spr\u1DE0()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06004022 RID: 16418 RVA: 0x0033702C File Offset: 0x0033602C
	public static void ᜀ(XmlElement A_0, string A_1)
	{
		int num = 15;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_0062;
			case 2:
				goto IL_008B;
			case 3:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A1;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0064;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
			}
			else
			{
				num2 = 3;
			}
		}
		IL_0062:
		throw new ArgumentNullException(PdfNamedAction.b("ﶌ\uee8e\ue390\uf692ﮔ\ue396", num));
		IL_0064:
		throw new ArgumentNullException(PdfNamedAction.b("ﮌ\uee8e\ufd90\ue692\uf094", num));
		IL_008B:
		goto IL_0064;
		IL_00A1:
		spr\u1DE0.ᜀ(A_0);
		XmlText xmlText = A_0.OwnerDocument.CreateTextNode(A_1);
		A_0.AppendChild(xmlText);
	}

	// Token: 0x06004023 RID: 16419 RVA: 0x003370F8 File Offset: 0x003360F8
	public static void ᜀ(XmlElement A_0, bool A_1)
	{
		int num = 11;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 4;
				continue;
			case 2:
				goto IL_006A;
			case 3:
				goto IL_00BB;
			case 4:
				goto IL_0074;
			case 5:
				if (!A_1)
				{
					num2 = 0;
					continue;
				}
				num2 = 3;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006A;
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
					num2 = 5;
				}
				break;
			}
		}
		IL_006A:
		throw new ArgumentNullException(PdfNamedAction.b("麗\uea8aﾌ\uea8eﾐ\ue792", num));
		IL_0074:
		string text = PdfNamedAction.b("쾈\uea8a\ue18cﲎ\uf490", num);
		goto IL_00CB;
		IL_00BB:
		text = PdfNamedAction.b("\udd88力\uf88c\uea8e", num);
		IL_00CB:
		string text2 = text;
		spr\u1DE0.ᜀ(A_0, text2);
	}

	// Token: 0x06004024 RID: 16420 RVA: 0x003371D8 File Offset: 0x003361D8
	public static bool ᜄ(string A_0)
	{
		int num = 2;
		int num2 = 4;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!A_0.Equals(PdfNamedAction.b("푿\uf081\uf183\ue385", num)))
				{
					num2 = 5;
					continue;
				}
				num2 = 3;
				continue;
			case 1:
				goto IL_0050;
			case 2:
				goto IL_0046;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0053;
				default:
					goto IL_00B0;
				}
				break;
			case 5:
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_0053:
			num2 = 0;
		}
		IL_0046:
		throw new ArgumentNullException(PdfNamedAction.b("\uf67f\ue381\ue883\uf385\ued87", num));
		IL_0050:
		return false;
		IL_00B0:
		if (true)
		{
		}
		if (false)
		{
		}
		return true;
	}

	// Token: 0x06004025 RID: 16421 RVA: 0x003372A8 File Offset: 0x003362A8
	public static void ᜀ(XmlElement A_0, float A_1)
	{
		int num = 7;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686ﮈ\uee8a\ue38cﮎ", num));
			}
		}
		string text = A_1.ToString(CultureInfo.InvariantCulture);
		spr\u1DE0.ᜀ(A_0, text);
	}

	// Token: 0x06004026 RID: 16422 RVA: 0x0033731C File Offset: 0x0033631C
	public static float ᜃ(string A_0)
	{
		int num = 19;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\ue790\uf292璉\ue296ﲘ", num));
			}
		}
		double num2 = 0.0;
		double.TryParse(A_0, NumberStyles.Float, CultureInfo.InvariantCulture, out num2);
		return (float)num2;
	}

	// Token: 0x06004027 RID: 16423 RVA: 0x00337398 File Offset: 0x00336398
	public static void ᜀ(XmlElement A_0, int A_1)
	{
		int num = 18;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\ue08f\uf391\ue693\uf395\uf697\uee99", num));
			}
		}
		string text = A_1.ToString(CultureInfo.InvariantCulture);
		spr\u1DE0.ᜀ(A_0, text);
	}

	// Token: 0x06004028 RID: 16424 RVA: 0x0033740C File Offset: 0x0033640C
	public static int ᜂ(string A_0)
	{
		int num = 0;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("ࡽ\ue17f\uee81\uf183\ue385", num));
			}
		}
		double num2 = 0.0;
		double.TryParse(A_0, NumberStyles.Integer, CultureInfo.InvariantCulture, out num2);
		return (int)num2;
	}

	// Token: 0x06004029 RID: 16425 RVA: 0x00337484 File Offset: 0x00336484
	public static void ᜀ(XmlElement A_0, Uri A_1)
	{
		int num = 15;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("ﶌ\uee8e\ue390\uf692ﮔ\ue396", num));
			}
		}
		string text = A_1.ToString();
		spr\u1DE0.ᜀ(A_0, text);
	}

	// Token: 0x0600402A RID: 16426 RVA: 0x003374F0 File Offset: 0x003364F0
	public static Uri ᜁ(string A_0)
	{
		int num = 18;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\ue68f\uf391\uf893\ue395ﶗ", num));
			}
		}
		return new Uri(A_0);
	}

	// Token: 0x0600402B RID: 16427 RVA: 0x00337558 File Offset: 0x00336558
	public static void ᜀ(XmlElement A_0, DateTime A_1)
	{
		int num = 17;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090\ue192\uf094練\ued98", num));
			}
		}
		string text = A_1.ToString(PdfNamedAction.b("\uf68e\ue890\uea92\uec94몖풘횚난ﮞ얠蒢\uf1a4肦\ue1a8\ue3aa鞬슮\udcb0覲운쒶鞸\uddba\udbbc얾므맂", num));
		spr\u1DE0.ᜀ(A_0, text);
	}

	// Token: 0x0600402C RID: 16428 RVA: 0x003375D4 File Offset: 0x003365D4
	public static DateTime ᜀ(string A_0)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			DateTime dateTime;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_009A;
				default:
					goto IL_0064;
				}
				break;
			case 1:
				return dateTime;
			case 2:
				return dateTime;
			case 3:
				if (true)
				{
				}
				break;
			case 4:
				goto IL_009A;
			case 5:
				if (A_0 != string.Empty)
				{
					num2 = 4;
					continue;
				}
				dateTime = DateTime.Now;
				num2 = 1;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			num2 = 5;
			continue;
			IL_009A:
			dateTime = DateTime.Parse(A_0);
			num2 = 2;
		}
		IL_0064:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\uf481\ue583\uea85ﶇ\uef89", num));
	}

	// Token: 0x0600402D RID: 16429 RVA: 0x003376A8 File Offset: 0x003366A8
	public static void ᜀ(XmlElement A_0, XmlElement A_1)
	{
		int num = 10;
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
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					goto IL_008B;
				case 2:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A1;
				case 3:
					goto IL_0062;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 3;
			}
			else
			{
				num2 = 2;
			}
		}
		IL_0062:
		throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89ﺋ\ueb8dﺏ\ue691", num));
		IL_008B:
		throw new ArgumentNullException(PdfNamedAction.b("\ueb87\ue289\ue58b\ue28d\uf48f", num));
		IL_00A1:
		spr\u1DE0.ᜀ(A_0);
		A_0.AppendChild(A_1);
	}

	// Token: 0x0600402E RID: 16430 RVA: 0x00337764 File Offset: 0x00336764
	private static void ᜀ(XmlNode A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			int num2 = 3;
			for (;;)
			{
				XmlNodeList childNodes;
				int num3;
				int count;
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
					switch (num2)
					{
					case 0:
						goto IL_00DA;
					case 1:
						return;
					case 2:
						goto IL_00CE;
					case 4:
						goto IL_00CE;
					case 5:
						goto IL_007B;
					}
					if (A_0 == null)
					{
						num2 = 5;
						continue;
					}
					childNodes = A_0.ChildNodes;
					num3 = 0;
					count = childNodes.Count;
					num2 = 2;
					continue;
					IL_00CE:
					num2 = 0;
					continue;
				}
				IL_00DA:
				if (num3 >= count)
				{
					num2 = 1;
				}
				else
				{
					XmlNode xmlNode = childNodes[0];
					A_0.RemoveChild(xmlNode);
					num3++;
					num2 = 4;
				}
			}
			IL_007B:
			throw new ArgumentNullException(PdfNamedAction.b("\uec81\ueb83\ue285\ued87", num));
		}
		}
	}

	// Token: 0x04002DC4 RID: 11716
	private const string ᜀ = "False";

	// Token: 0x04002DC5 RID: 11717
	private const string ᜁ = "True";

	// Token: 0x04002DC6 RID: 11718
	private const string ᜂ = "^[+-]?[\\d]+([.]?[\\d])*$";

	// Token: 0x04002DC7 RID: 11719
	private const string ᜃ = "yyyy-MM-dd'T'HH:mm:ss.ffzzz";
}
