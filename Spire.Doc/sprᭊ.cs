using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Converters;
using Spire.Doc.Documents;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

// Token: 0x0200021F RID: 543
internal class sprᭊ
{
	// Token: 0x06001964 RID: 6500 RVA: 0x0018B94C File Offset: 0x0018A94C
	internal string \u171C()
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
		return this.ឥ;
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x0018B990 File Offset: 0x0018A990
	internal void ᜍ(string A_0)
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
		this.ឥ = A_0;
	}

	// Token: 0x06001966 RID: 6502 RVA: 0x0018B9D4 File Offset: 0x0018A9D4
	public int \u1718()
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
		return this.ᝤ;
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x0018BA18 File Offset: 0x0018AA18
	public int ᜧ()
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
		return this.ᝣ;
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x0018BA5C File Offset: 0x0018AA5C
	public Body \u171A()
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
		return this.ᝢ;
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x0018BAA0 File Offset: 0x0018AAA0
	protected Paragraph ᜣ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				IL_0008:
				break;
			case 1:
				goto IL_005B;
			case 2:
				this.ᜡ = new Paragraph(this.ᜣ);
				num = 1;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜡ == null)
			{
				num = 2;
				continue;
			}
			IL_005B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			default:
				goto IL_0071;
			}
		}
		IL_0071:
		if (false)
		{
		}
		return this.ᜡ as Paragraph;
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x0018BB30 File Offset: 0x0018AB30
	protected void ᜀ(Paragraph A_0)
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
		this.ᜡ = A_0;
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x0018BB74 File Offset: 0x0018AB74
	protected Column ᜡ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				IL_0008:
				break;
			case 1:
				goto IL_0065;
			case 2:
				this.ᝮ = this.ᜟ().AddColumn(0f, 0f);
				if (true)
				{
				}
				num = 1;
				continue;
			}
			if (this.ᝮ == null)
			{
				num = 2;
				continue;
			}
			IL_0065:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0008;
			default:
				goto IL_007B;
			}
		}
		IL_007B:
		if (false)
		{
		}
		return this.ᝮ;
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x0018BC08 File Offset: 0x0018AC08
	protected void ᜀ(Column A_0)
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
		this.ᝮ = A_0;
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x0018BC4C File Offset: 0x0018AC4C
	protected ISection ᜟ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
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
					this.ᜢ = this.ᜣ.AddSection();
					this.ᜢ.PageSetup.EqualColumnWidth = true;
					this.ᝢ = this.ᜢ.Body;
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
			if (this.ᜢ != null)
			{
				break;
			}
			num = 2;
		}
		IL_009A:
		return this.ᜢ;
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x0018BCFC File Offset: 0x0018ACFC
	protected ListStyle ᜨ()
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
		return this.ᝅ;
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x0018BD40 File Offset: 0x0018AD40
	protected void ᜀ(ListStyle A_0)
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
		this.ᝅ = A_0;
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x0018BD84 File Offset: 0x0018AD84
	protected ListLevel \u1719()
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
		return this.ᝆ;
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x0018BDC8 File Offset: 0x0018ADC8
	protected void ᜀ(ListLevel A_0)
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
		this.ᝆ = A_0;
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x0018BE0C File Offset: 0x0018AE0C
	public spr\u2165 \u171E()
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
		return this.ᜯ;
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x0018BE50 File Offset: 0x0018AE50
	public void ᜁ(spr\u2165 A_0)
	{
		if (true)
		{
		}
		for (;;)
		{
			IL_0042:
			this.ᜯ = A_0;
			int num = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						return;
					case 1:
						this.ᜄ(this.ᜯ.ᜂ());
						num = 0;
						continue;
					case 2:
						if (this.ᜯ.ᜂ() >= 0)
						{
							num = 1;
							continue;
						}
						return;
					}
					goto IL_0042;
				}
			}
		}
	}

	// Token: 0x06001974 RID: 6516 RVA: 0x0018BEE4 File Offset: 0x0018AEE4
	public sprḬ ᜪ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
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
					this.ᜱ = new sprḬ();
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (this.ᜱ != null)
			{
				break;
			}
			num = 2;
		}
		IL_006F:
		return this.ᜱ;
	}

	// Token: 0x06001975 RID: 6517 RVA: 0x0018BF68 File Offset: 0x0018AF68
	public void ᜁ(sprḬ A_0)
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
		this.ᜱ = A_0;
	}

	// Token: 0x06001976 RID: 6518 RVA: 0x0018BFAC File Offset: 0x0018AFAC
	public ITable \u171D()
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
		return this.ᝎ;
	}

	// Token: 0x06001977 RID: 6519 RVA: 0x0018BFF0 File Offset: 0x0018AFF0
	public void ᜀ(ITable A_0)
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
		this.ᝎ = A_0;
	}

	// Token: 0x06001978 RID: 6520 RVA: 0x0018C034 File Offset: 0x0018B034
	public RtfTableType ᜥ()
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
		return this.\u1718;
	}

	// Token: 0x06001979 RID: 6521 RVA: 0x0018C078 File Offset: 0x0018B078
	public void ᜀ(RtfTableType A_0)
	{
		for (;;)
		{
			this.\u1718 = A_0;
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					if (this.ᜋ != null)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					return;
				case 2:
					this.ᜋ.ᜀ(A_0);
					if (true)
					{
					}
					num = 1;
					continue;
				}
				break;
			}
		}
	}

	// Token: 0x0600197A RID: 6522 RVA: 0x0018C100 File Offset: 0x0018B100
	public TableRow ᜤ()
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
		return this.ᝏ;
	}

	// Token: 0x0600197B RID: 6523 RVA: 0x0018C144 File Offset: 0x0018B144
	public void ᜀ(TableRow A_0)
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
		this.ᝏ = A_0;
	}

	// Token: 0x0600197C RID: 6524 RVA: 0x0018C188 File Offset: 0x0018B188
	public TableCell ᜩ()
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
		return this.ᝐ;
	}

	// Token: 0x0600197D RID: 6525 RVA: 0x0018C1CC File Offset: 0x0018B1CC
	public void ᜀ(TableCell A_0)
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
		this.ᝐ = A_0;
	}

	// Token: 0x0600197E RID: 6526 RVA: 0x0018C210 File Offset: 0x0018B210
	public CellFormat \u171B()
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
		return this.\u1756;
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x0018C254 File Offset: 0x0018B254
	public void ᜀ(CellFormat A_0)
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
		this.\u1756 = A_0;
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x0018C298 File Offset: 0x0018B298
	internal RowFormat ᜫ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					this.\u1757 = new RowFormat();
					if (true)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			if (this.\u1757 != null)
			{
				break;
			}
			num = 1;
		}
		IL_006F:
		return this.\u1757;
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x0018C31C File Offset: 0x0018B31C
	internal void ᜀ(RowFormat A_0)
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
		this.\u1757 = A_0;
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x0018C360 File Offset: 0x0018B360
	internal spr\u21B7 ᜠ()
	{
		if (true)
		{
		}
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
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
					this.\u1774 = new spr\u21B7();
					num = 0;
					continue;
				}
				break;
			}
			if (this.\u1774 != null)
			{
				break;
			}
			num = 2;
		}
		IL_006F:
		return this.\u1774;
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x0018C3E4 File Offset: 0x0018B3E4
	internal void ᜀ(spr\u21B7 A_0)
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
		this.\u1774 = A_0;
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x0018C428 File Offset: 0x0018B428
	internal Dictionary<string, object> ᜦ()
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
		return this.ឈ.Peek();
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x0018C470 File Offset: 0x0018B470
	public sprᭊ(Document A_0, Stream A_1, Encoding A_2)
	{
		int num = 11;
		this.\u1718 = RtfTableType.None;
		this.\u171B = new Dictionary<string, spr\u2165>();
		this.\u171C = new Dictionary<int, sprḬ>();
		this.\u171D = new Dictionary<int, CellFormat>();
		this.ᜧ = new Stack<int>();
		this.ᜨ = new Stack<string>();
		this.ᜩ = new Stack<string>();
		this.ᜪ = new Stack<string>();
		this.ᜫ = new Stack<string>();
		this.ᜬ = new Stack<Dictionary<int, CellFormat>>();
		this.ᜭ = new Stack<Dictionary<int, CellFormat>>();
		this.ᜮ = new Stack<sprᭊ.ᜀ>();
		this.ᝇ = -1;
		this.ᝈ = new Dictionary<string, ListStyle>();
		this.ᝉ = new Dictionary<string, string>();
		this.ᝊ = new Dictionary<string, ParagraphStyle>();
		this.ᝑ = -1;
		this.\u1752 = -1;
		this.\u1753 = -1;
		this.ᝪ = new Stack<Body>();
		this.ᝫ = new Stack<Table>();
		this.\u1773 = new Dictionary<int, spr\u21B7>();
		this.\u177E = new Stack<RowFormat>();
		this.\u177F = new Stack<RowFormat>();
		this.ឆ = new Stack<string>();
		this.ជ = new Stack<string>();
		this.ឈ = new Stack<Dictionary<string, object>>();
		this.ធ = new Stack<string>();
		this.ម = -1;
		this.ល = 1;
		this.វ = 1;
		this.ឝ = 1;
		this.ឞ = new Stack<int>();
		this.អ = new List<byte>();
		this.ឤ = new string[]
		{
			ClipboardData.b("ⅰ㉲㉴㉶", num),
			ClipboardData.b("㽰♲㡴❶㡸㱺㡼Ȿ", num),
			ClipboardData.b("㥰⩲╴㉶⭸㝺㑼ㅾ쪀", num),
			ClipboardData.b("㱰㙲❴ぶ㱸㵺㑼㩾춀잂", num),
			ClipboardData.b("㽰㙲\u2d74⍶", num),
			ClipboardData.b("㽰㙲\u2d74⍶へ㵺", num),
			ClipboardData.b("ⅰⅲ㱴㥶\u2d78㽺㱼⭾쒀", num),
			ClipboardData.b("㉰ⅲぴ㙶\u2d78㹺㥼㹾햀욂", num),
			ClipboardData.b("ば♲ⅴ㽶㙸⥺", num),
			ClipboardData.b("㉰㱲㡴㩶㱸㕺⥼Ȿ", num),
			ClipboardData.b("㩰㙲ⱴ⁶㙸⥺㥼Ȿ", num),
			ClipboardData.b("ば♲ⅴ㡶㝸\u2e7aぼ", num),
			ClipboardData.b("㽰♲㡴⁶㙸⥺㥼Ȿ", num),
			ClipboardData.b("㡰㵲㍴㡶", num),
			ClipboardData.b("ば♲ⅴ㡶\u2d78㹺╼⭾", num),
			ClipboardData.b("≰㉲⍴㉶㵸㩺⥼㩾", num),
			ClipboardData.b("㡰㕲", num),
			ClipboardData.b("㕰㉲ⅴ㉶", num),
			ClipboardData.b("㝰㱲❴㩶㩸㍺㡼㱾쪀솂쪄\udf86", num),
			ClipboardData.b("㝰㱲❴㩶\u2d78㹺╼⭾", num),
			ClipboardData.b("㝰㱲❴㩶㵸⥺㉼⽾얀첂튄즆", num),
			ClipboardData.b("≰⩲㡴㕶㙸㝺", num),
			ClipboardData.b("㡰㵲㙴㭶ⱸ㽺㡼⽾좀삂톄튆\udb88캊", num)
		};
		this.ឥ = string.Empty;
		base..ctor();
		sprẸ sprẸ = new sprẸ(A_1, A_2);
		this.ᜀ(A_0, sprẸ);
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x0018C7A0 File Offset: 0x0018B7A0
	public sprᭊ(Document A_0, TextReader A_1)
	{
		int num = 14;
		this.\u1718 = RtfTableType.None;
		this.\u171B = new Dictionary<string, spr\u2165>();
		this.\u171C = new Dictionary<int, sprḬ>();
		this.\u171D = new Dictionary<int, CellFormat>();
		this.ᜧ = new Stack<int>();
		this.ᜨ = new Stack<string>();
		this.ᜩ = new Stack<string>();
		this.ᜪ = new Stack<string>();
		this.ᜫ = new Stack<string>();
		this.ᜬ = new Stack<Dictionary<int, CellFormat>>();
		this.ᜭ = new Stack<Dictionary<int, CellFormat>>();
		this.ᜮ = new Stack<sprᭊ.ᜀ>();
		this.ᝇ = -1;
		this.ᝈ = new Dictionary<string, ListStyle>();
		this.ᝉ = new Dictionary<string, string>();
		this.ᝊ = new Dictionary<string, ParagraphStyle>();
		this.ᝑ = -1;
		this.\u1752 = -1;
		this.\u1753 = -1;
		this.ᝪ = new Stack<Body>();
		this.ᝫ = new Stack<Table>();
		this.\u1773 = new Dictionary<int, spr\u21B7>();
		this.\u177E = new Stack<RowFormat>();
		this.\u177F = new Stack<RowFormat>();
		this.ឆ = new Stack<string>();
		this.ជ = new Stack<string>();
		this.ឈ = new Stack<Dictionary<string, object>>();
		this.ធ = new Stack<string>();
		this.ម = -1;
		this.ល = 1;
		this.វ = 1;
		this.ឝ = 1;
		this.ឞ = new Stack<int>();
		this.អ = new List<byte>();
		this.ឤ = new string[]
		{
			ClipboardData.b("⑳㝵㽷㽹", num),
			ClipboardData.b("㩳⍵㕷⩹㵻㥽앿톁", num),
			ClipboardData.b("㱳⽵⡷㽹\u2e7b㉽쥿첁쾃", num),
			ClipboardData.b("㥳㍵⩷㵹㥻㡽쥿잁좃슅", num),
			ClipboardData.b("㩳㍵⁷\u2e79", num),
			ClipboardData.b("㩳㍵⁷\u2e79㕻㡽", num),
			ClipboardData.b("⑳⑵ㅷ㑹⡻㩽셿횁솃", num),
			ClipboardData.b("㝳⑵㵷㭹⡻㭽쑿쎁킃쎅", num),
			ClipboardData.b("㕳⍵ⱷ㉹㍻ⱽ", num),
			ClipboardData.b("㝳㥵㕷㝹㥻ぽ푿톁", num),
			ClipboardData.b("㽳㍵ⅷ\u2d79㍻ⱽ쑿톁", num),
			ClipboardData.b("㕳⍵ⱷ㕹㉻⭽쵿", num),
			ClipboardData.b("㩳⍵㕷\u2d79㍻ⱽ쑿톁", num),
			ClipboardData.b("㵳㡵㹷㕹", num),
			ClipboardData.b("㕳⍵ⱷ㕹⡻㭽\ud87f횁", num),
			ClipboardData.b("❳㝵\u2e77㽹㡻㽽푿잁", num),
			ClipboardData.b("㵳ふ", num),
			ClipboardData.b("び㝵ⱷ㽹", num),
			ClipboardData.b("㉳㥵⩷㝹㽻㙽앿솁쾃쒅잇튉", num),
			ClipboardData.b("㉳㥵⩷㝹⡻㭽\ud87f횁", num),
			ClipboardData.b("㉳㥵⩷㝹㡻ⱽ콿튁삃즅\udf87쒉", num),
			ClipboardData.b("❳⽵㕷㡹㍻㉽", num),
			ClipboardData.b("㵳㡵㭷㙹⥻㩽앿튁춃얅\udc87\udf89\ude8b쮍", num)
		};
		this.ឥ = string.Empty;
		base..ctor();
		sprẸ sprẸ = new sprẸ(A_1);
		this.ᜀ(A_0, sprẸ);
	}

	// Token: 0x06001987 RID: 6535 RVA: 0x0018CACC File Offset: 0x0018BACC
	private void ᜀ(Document A_0, sprẸ A_1)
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
		this.ᜌ = A_1;
		this.ᜋ = new spr\u1A5E(this.ᜌ);
		this.ᜣ = A_0;
		this.ᜤ = this.ᜀ();
		this.ᝄ = new sprᭊ.ᜂ();
		this.ᜄ(1252);
		this.ឣ = 0;
		this.ᜀ(null);
		this.ᝏ = null;
		this.ᝐ = null;
	}

	// Token: 0x06001988 RID: 6536 RVA: 0x0018CB64 File Offset: 0x0018BB64
	private static bool ᜅ(int A_0)
	{
		int num = 9;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00D1;
			case 1:
				goto IL_00B4;
			case 2:
				if (A_0 > 102)
				{
					num = 0;
					continue;
				}
				return true;
			case 3:
				if (A_0 >= 97)
				{
					num = 8;
					continue;
				}
				goto IL_00D1;
			case 4:
				num = 5;
				continue;
			case 5:
				if (A_0 <= 57)
				{
					return true;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E1;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 6:
				if (A_0 >= 65)
				{
					goto IL_00E1;
				}
				return false;
			case 7:
				goto IL_00EC;
			case 8:
				num = 2;
				continue;
			}
			if (A_0 >= 48)
			{
				num = 4;
				continue;
			}
			IL_00B4:
			num = 3;
			continue;
			IL_00D1:
			num = 6;
			continue;
			IL_00E1:
			num = 7;
		}
		return false;
		IL_00EC:
		return A_0 <= 70;
	}

	// Token: 0x06001989 RID: 6537 RVA: 0x0018CC64 File Offset: 0x0018BC64
	public void ᜢ()
	{
		int num = 3;
		for (;;)
		{
			this.ᜣ.ᜇ = true;
			this.ᜍ = this.ᜋ.ᜀ();
			int num2 = 90;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 5;
					continue;
				case 1:
					goto IL_0C60;
				case 2:
					num2 = 22;
					continue;
				case 3:
					goto IL_09EE;
				case 4:
					if (this.ᜥ() == RtfTableType.FontTable)
					{
						num2 = 85;
						continue;
					}
					num2 = 27;
					continue;
				case 5:
					if (this.ᜑ == ClipboardData.b("ᵨ੪ཬ", num))
					{
						num2 = 83;
						continue;
					}
					goto IL_0237;
				case 6:
					goto IL_09B5;
				case 7:
					this.ឋ = true;
					num2 = 105;
					continue;
				case 8:
					goto IL_0340;
				case 9:
					if (!(this.ᜍ == ClipboardData.b("捨", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_0539;
				case 10:
					if (this.ᜍ == ClipboardData.b("㕨\u0e6al८፰ὲᱴݶ", num))
					{
						num2 = 67;
						continue;
					}
					goto IL_0315;
				case 11:
					num2 = 19;
					continue;
				case 12:
					goto IL_0340;
				case 13:
					num2 = 71;
					continue;
				case 14:
					num2 = 48;
					continue;
				case 15:
					this.ᜰ = RtfTokenType.ControlWord;
					this.\u1714();
					num2 = 92;
					continue;
				case 16:
					goto IL_0539;
				case 17:
					if (!this.ᜟ().Paragraphs.Contains(this.ᜣ()))
					{
						num2 = 75;
						continue;
					}
					goto IL_0CD0;
				case 18:
					goto IL_0340;
				case 19:
					if (this.ᜎ == ClipboardData.b("᭨Ѫ\u1a6c", num))
					{
						num2 = 24;
						continue;
					}
					goto IL_0C60;
				case 20:
					num2 = 80;
					continue;
				case 21:
					num2 = 53;
					continue;
				case 22:
					if (this.ᜍ == ClipboardData.b("㕨٪౬౮Ű\u1a72ᙴͶ", num))
					{
						num2 = 86;
						continue;
					}
					goto IL_09B5;
				case 23:
					goto IL_0A66;
				case 24:
					num2 = 9;
					continue;
				case 25:
					this.រ = new spr\u17DF();
					num2 = 3;
					continue;
				case 26:
					this.ᜁ(0);
					num2 = 69;
					continue;
				case 27:
					if (this.ᜥ() == RtfTableType.StyleSheet)
					{
						num2 = 37;
						continue;
					}
					this.ᜊ(this.ᜍ);
					num2 = 12;
					continue;
				case 28:
					if (this.ᜍ == ClipboardData.b("捨", num))
					{
						num2 = 16;
						continue;
					}
					goto IL_03DD;
				case 29:
					goto IL_0340;
				case 30:
					if (!(this.ᜍ == ClipboardData.b("㕨४ŬٮŰٲᱴ፶", num)))
					{
						num2 = 91;
						continue;
					}
					goto IL_0A4A;
				case 31:
					if (this.ᜍ == ClipboardData.b("剨", num))
					{
						num2 = 20;
						continue;
					}
					num2 = 32;
					continue;
				case 32:
					if (this.ᜍ.StartsWith(ClipboardData.b("㕨", num)))
					{
						num2 = 15;
						continue;
					}
					num2 = 89;
					continue;
				case 33:
					num2 = 82;
					continue;
				case 34:
					if (this.ᜍ != null)
					{
						num2 = 58;
						continue;
					}
					goto IL_0B88;
				case 35:
					goto IL_0340;
				case 36:
					goto IL_01ED;
				case 37:
					this.\u1715();
					num2 = 103;
					continue;
				case 38:
					num2 = 88;
					continue;
				case 39:
					num2 = 96;
					continue;
				case 40:
					num2 = 30;
					continue;
				case 41:
					num2 = 79;
					continue;
				case 42:
					this.ᜰ = RtfTokenType.GroupStart;
					this.\u1712();
					num2 = 59;
					continue;
				case 43:
					num2 = 54;
					continue;
				case 44:
					num2 = 10;
					continue;
				case 45:
					goto IL_02A2;
				case 46:
					this.ᜍ = this.ᜍ.Substring(1);
					num2 = 74;
					continue;
				case 47:
					if (this.ᜍ != null)
					{
						num2 = 43;
						continue;
					}
					goto IL_01ED;
				case 48:
					if (!(this.ᜍ == ClipboardData.b("㕨\u0e6al८፰ὲᱴݶ", num)))
					{
						num2 = 2;
						continue;
					}
					goto IL_0A4A;
				case 49:
					num2 = 78;
					continue;
				case 50:
					if (true)
					{
					}
					num2 = 17;
					continue;
				case 51:
					if (this.ᜍ != ClipboardData.b("捨", num))
					{
						num2 = 106;
						continue;
					}
					goto IL_0B88;
				case 52:
					goto IL_0C5E;
				case 53:
					goto IL_068B;
				case 54:
					if (this.ᜰ == RtfTokenType.ControlWord)
					{
						num2 = 39;
						continue;
					}
					goto IL_01ED;
				case 55:
					this.ᜰ = RtfTokenType.GroupEnd;
					this.ᜑ();
					num2 = 93;
					continue;
				case 56:
					if (!(this.ᜍ == ClipboardData.b("㕨ᱪl੮հቲ፴ṶᕸṺ䕼", num)))
					{
						num2 = 44;
						continue;
					}
					goto IL_037C;
				case 57:
					this.ᜎ = this.ᜍ;
					num2 = 36;
					continue;
				case 58:
					num2 = 65;
					continue;
				case 59:
					goto IL_0340;
				case 60:
					if (this.ᜍ.Contains(ClipboardData.b("㕨൪ɬᵮᱰᕲᱴቶᕸὺ", num)))
					{
						num2 = 25;
						continue;
					}
					goto IL_09EE;
				case 61:
					if (this.ᜍ == string.Empty)
					{
						num2 = 70;
						continue;
					}
					num2 = 72;
					continue;
				case 62:
					this.ᜋ();
					this.ᝠ = false;
					num2 = 45;
					continue;
				case 63:
					if (!(this.ᜍ == ClipboardData.b("㕨᭪\u036c\u086e፰ὲᱴݶ", num)))
					{
						num2 = 14;
						continue;
					}
					goto IL_0A4A;
				case 64:
					this.\u1716();
					num2 = 23;
					continue;
				case 65:
					if (this.ᜍ != ClipboardData.b("摨", num))
					{
						num2 = 66;
						continue;
					}
					goto IL_0B88;
				case 66:
					num2 = 51;
					continue;
				case 67:
					goto IL_037C;
				case 68:
					if (this.ᜥ() == RtfTableType.ColorTable)
					{
						num2 = 41;
						continue;
					}
					num2 = 4;
					continue;
				case 69:
					goto IL_0CAD;
				case 70:
					goto IL_0BE7;
				case 71:
					if (this.ᝎ != null)
					{
						num2 = 26;
						continue;
					}
					goto IL_0CAD;
				case 72:
					if (!(this.ᜑ == ClipboardData.b("ᥨ੪Ὤ", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_0BAE;
				case 73:
					if (this.ᜎ == ClipboardData.b("੨ѪŬnͰݲ\u1774᭶", num))
					{
						num2 = 77;
						continue;
					}
					goto IL_0340;
				case 74:
					goto IL_0237;
				case 75:
					this.ᜟ().Paragraphs.Add(this.ᜣ());
					num2 = 52;
					continue;
				case 76:
					if (this.ᜌ.ᜁ())
					{
						num2 = 13;
						continue;
					}
					num2 = 84;
					continue;
				case 77:
					this.\u1716();
					num2 = 101;
					continue;
				case 78:
					if (!(this.ᜍ == ClipboardData.b("㕨ᱪl੮հቲ፴ṶᕸṺ䕼", num)))
					{
						num2 = 40;
						continue;
					}
					goto IL_0A4A;
				case 79:
					if (this.ᜏ == ClipboardData.b("୨ݪᡬ੮", num))
					{
						num2 = 64;
						continue;
					}
					goto IL_0A66;
				case 80:
					if (this.ᝠ)
					{
						num2 = 62;
						continue;
					}
					goto IL_02A2;
				case 81:
					if (!(this.ᜍ == ClipboardData.b("㕨Ūᵬ੮ᙰᅲᥴṶॸ", num)))
					{
						num2 = 49;
						continue;
					}
					goto IL_0A4A;
				case 82:
					if (!(this.ᜍ == ClipboardData.b("捨", num)))
					{
						num2 = 97;
						continue;
					}
					goto IL_0BE7;
				case 83:
					goto IL_0BAE;
				case 84:
					if (!(this.ᜍ == ClipboardData.b("ቨ", num)))
					{
						num2 = 95;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_068B;
					default:
						if (false)
						{
						}
						num2 = 42;
						continue;
					}
					break;
				case 85:
					this.\u1717();
					num2 = 29;
					continue;
				case 86:
					goto IL_0A4A;
				case 87:
					if (this.ᜣ() != null)
					{
						num2 = 50;
						continue;
					}
					goto IL_0CD0;
				case 88:
					if (this.ᜎ == ClipboardData.b("᭨Ѫ\u1a6c", num))
					{
						num2 = 98;
						continue;
					}
					goto IL_03DD;
				case 89:
					if (this.ᝎ != null)
					{
						num2 = 11;
						continue;
					}
					goto IL_0C60;
				case 90:
					goto IL_0315;
				case 91:
					num2 = 63;
					continue;
				case 92:
					goto IL_0340;
				case 93:
					goto IL_0340;
				case 94:
					if (this.ᜍ.StartsWith(ClipboardData.b("䥨", num)))
					{
						num2 = 21;
						continue;
					}
					goto IL_0237;
				case 95:
					if (this.ᜍ == ClipboardData.b("ᑨ", num))
					{
						num2 = 55;
						continue;
					}
					num2 = 31;
					continue;
				case 96:
					if (this.ᜍ != ClipboardData.b("䥨", num))
					{
						num2 = 57;
						continue;
					}
					goto IL_01ED;
				case 97:
					num2 = 61;
					continue;
				case 98:
					num2 = 28;
					continue;
				case 99:
					if (this.ᝃ)
					{
						num2 = 7;
						continue;
					}
					goto IL_0315;
				case 100:
					if (!(this.ᜍ == ClipboardData.b("摨", num)))
					{
						num2 = 33;
						continue;
					}
					goto IL_0BE7;
				case 101:
					goto IL_0340;
				case 102:
					if (this.ᝎ != null)
					{
						num2 = 38;
						continue;
					}
					goto IL_03DD;
				case 103:
					goto IL_0340;
				case 104:
					goto IL_0B88;
				case 105:
					goto IL_0315;
				case 106:
					this.ᜑ = this.ᜍ;
					num2 = 104;
					continue;
				}
				break;
				IL_01ED:
				this.ᜍ = this.ᜋ.ᜀ();
				num2 = 60;
				continue;
				IL_0237:
				this.ᜊ(this.ᜍ);
				num2 = 35;
				continue;
				IL_068B:
				if (this.ᜍ.Length > 1)
				{
					num2 = 46;
					continue;
				}
				goto IL_0237;
				IL_02A2:
				this.ᜰ = RtfTokenType.Unknown;
				this.ᜋ.ᜀ(RtfTokenType.Unknown);
				num2 = 68;
				continue;
				IL_0315:
				num2 = 76;
				continue;
				IL_0340:
				num2 = 34;
				continue;
				IL_037C:
				num2 = 99;
				continue;
				IL_03DD:
				num2 = 100;
				continue;
				IL_0539:
				this.ᜰ = RtfTokenType.Unknown;
				this.ᜆ();
				num2 = 8;
				continue;
				IL_09B5:
				num2 = 56;
				continue;
				IL_09EE:
				num2 = 81;
				continue;
				IL_0A4A:
				this.ᜋ.ᜁ(true);
				num2 = 6;
				continue;
				IL_0A66:
				num2 = 73;
				continue;
				IL_0B88:
				num2 = 47;
				continue;
				IL_0BAE:
				num2 = 94;
				continue;
				IL_0BE7:
				this.ᜰ = RtfTokenType.Unknown;
				num2 = 18;
				continue;
				IL_0C60:
				num2 = 102;
				continue;
				IL_0CAD:
				num2 = 87;
			}
		}
		IL_0C5E:
		IL_0CD0:
		this.ᜀ(this.ᜟ());
		this.ᜁ();
		this.ᜣ.ᜇ = false;
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x0018D960 File Offset: 0x0018C960
	private void \u1717()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0191:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			goto IL_0044;
		}
		bool flag;
		Dictionary<string, spr\u2165>.Enumerator enumerator;
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				goto IL_00A2;
			case 1:
				if (this.ᜯ.ᜃ() != null)
				{
					num = 6;
					continue;
				}
				return;
			case 2:
				if (!flag)
				{
					num = 0;
					continue;
				}
				return;
			case 3:
				goto IL_014D;
			case 4:
				try
				{
					num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 5;
							continue;
						case 1:
						{
							KeyValuePair<string, spr\u2165> keyValuePair;
							if (keyValuePair.Key == this.ᜯ.ᜀ())
							{
								num = 2;
								continue;
							}
							break;
						}
						case 2:
							flag = true;
							num = 4;
							continue;
						case 3:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							KeyValuePair<string, spr\u2165> keyValuePair = enumerator.Current;
							num = 1;
							continue;
						}
						case 5:
							goto IL_013A;
						}
						IL_00D5:
						num = 3;
						continue;
						goto IL_00D5;
					}
					IL_013A:
					goto IL_0081;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_014D;
				IL_0081:
				if (true)
				{
				}
				num = 2;
				continue;
			case 5:
				if (this.ᜯ.ᜀ() != null)
				{
					num = 3;
					continue;
				}
				return;
			case 6:
				num = 5;
				continue;
			case 7:
				return;
			}
			goto IL_0044;
			IL_014D:
			this.ᜯ.ᜀ(this.ᜯ.ᜃ().Trim());
			this.\u171B.Add(this.ᜯ.ᜀ(), this.ᜯ);
			num = 7;
		}
		IL_00A2:
		goto IL_0191;
		IL_0044:
		flag = false;
		enumerator = this.\u171B.GetEnumerator();
		num = 4;
		goto IL_001E;
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x0018DB40 File Offset: 0x0018CB40
	private void \u1716()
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
		int num = this.\u171C.Count;
		this.\u171C.Add(num, this.ᜱ);
		num++;
		this.ᜱ = new sprḬ();
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x0018DBA8 File Offset: 0x0018CBA8
	private void \u1715()
	{
		int num = 5;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				Style style;
				if (style == null)
				{
					num2 = 14;
					continue;
				}
				this.ᜀ(style.CharacterFormat, this.ᜤ);
				num2 = 4;
				continue;
			}
			case 2:
				if (this.ទ != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_021A;
			case 3:
				if (true)
				{
				}
				if (this.ទ.Length == 0)
				{
					goto IL_010A;
				}
				goto IL_021A;
			case 4:
			{
				Style style;
				if (style is ParagraphStyle)
				{
					num2 = 9;
					continue;
				}
				goto IL_02A2;
			}
			case 5:
			{
				this.ᝯ.Name = this.ទ;
				Style style = this.ᜣ.Styles.FindByName(this.ᝯ.Name);
				num2 = 0;
				continue;
			}
			case 6:
				this.ᝊ.Add(this.ᝰ, this.ᝯ);
				num2 = 12;
				continue;
			case 7:
				num2 = 2;
				continue;
			case 8:
				goto IL_021A;
			case 9:
			{
				Style style;
				this.ᜀ(this.ᜡ.Format, (style as ParagraphStyle).ParagraphFormat);
				num2 = 10;
				continue;
			}
			case 10:
				goto IL_0215;
			case 11:
				goto IL_025C;
			case 12:
				goto IL_0097;
			case 13:
				num2 = 3;
				continue;
			case 14:
			{
				this.ᜀ(this.ᜡ.Format, this.ᝯ.ParagraphFormat);
				IParagraphStyle paragraphStyle = this.ᜣ.AddParagraphStyle(this.ᝯ.Name);
				this.ᜀ(paragraphStyle.CharacterFormat, this.ᜤ);
				num2 = 15;
				continue;
			}
			case 15:
				if (!this.ᝊ.ContainsKey(this.ᝰ))
				{
					num2 = 6;
					continue;
				}
				goto IL_02A2;
			case 16:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010A;
				default:
					if (false)
					{
					}
					if (this.ᝯ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_02A2;
				}
				break;
			}
			if (this.ទ != null)
			{
				num2 = 7;
				continue;
			}
			goto IL_025C;
			IL_010A:
			num2 = 11;
			continue;
			IL_021A:
			num2 = 16;
			continue;
			IL_025C:
			this.ទ = ClipboardData.b("㡪ᥬ᙮ᵰᙲ", num) + Guid.NewGuid().ToString();
			num2 = 8;
		}
		IL_0097:
		IL_0215:
		IL_02A2:
		this.ទ = string.Empty;
		this.ᝯ = null;
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x0018DE6C File Offset: 0x0018CE6C
	private bool ᜌ(string A_0)
	{
		switch (0)
		{
		default:
		{
			IEnumerator enumerator = this.ᜣ.Styles.GetEnumerator();
			bool flag;
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 1;
							continue;
						}
						Style style = (Style)enumerator.Current;
						num = 6;
						continue;
					}
					case 1:
						num = 2;
						continue;
					case 2:
						goto IL_00C0;
					case 3:
						goto IL_00B2;
					case 5:
						flag = true;
						num = 3;
						continue;
					case 6:
					{
						Style style;
						if (style.Name == A_0)
						{
							num = 5;
							continue;
						}
						break;
					}
					}
					IL_005D:
					num = 0;
					continue;
					goto IL_005D;
				}
				IL_00B2:
				goto IL_0126;
				IL_00C0:
				return false;
			}
			finally
			{
				for (;;)
				{
					IDisposable disposable = enumerator as IDisposable;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0123;
						case 1:
							if (disposable != null)
							{
								num = 2;
								continue;
							}
							goto IL_0125;
						case 2:
							disposable.Dispose();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0123;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0123:
				IL_0125:;
			}
			IL_0126:
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x0018DFB8 File Offset: 0x0018CFB8
	private void \u1714()
	{
		int num = 18;
		string[] array;
		for (;;)
		{
			this.\u1778 = false;
			this.ᜋ.ᜀ(RtfTokenType.ControlWord);
			int num2 = 18;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					num2 = 20;
					continue;
				case 2:
					if (this.ᜍ == ClipboardData.b("շ", num))
					{
						num2 = 5;
						continue;
					}
					goto IL_00D2;
				case 3:
					goto IL_0297;
				case 4:
					if (true)
					{
					}
					num2 = 26;
					continue;
				case 5:
					goto IL_01DF;
				case 6:
					num2 = 13;
					continue;
				case 7:
					goto IL_014C;
				case 8:
					goto IL_01FB;
				case 9:
					if (this.ᜍ == ClipboardData.b("剷", num))
					{
						num2 = 1;
						continue;
					}
					goto IL_01FB;
				case 10:
					if (this.ᜍ.Length > 1)
					{
						num2 = 6;
						continue;
					}
					goto IL_031C;
				case 11:
					this.ᜍ = this.ᜍ.TrimEnd(new char[] { '?' });
					num2 = 32;
					continue;
				case 12:
					if (this.យ)
					{
						num2 = 28;
						continue;
					}
					goto IL_0241;
				case 13:
					if (this.ᜍ[1] != '\'')
					{
						num2 = 25;
						continue;
					}
					goto IL_014C;
				case 14:
					goto IL_00D2;
				case 15:
					if (this.ᜍ[1] == '~')
					{
						num2 = 7;
						continue;
					}
					goto IL_031C;
				case 16:
					if (this.ᜍ == ClipboardData.b("ࡷ፹ύ\u0a7d", num))
					{
						num2 = 23;
						continue;
					}
					goto IL_0468;
				case 17:
					num2 = 10;
					continue;
				case 18:
					if (this.ᜥ() == RtfTableType.None)
					{
						num2 = 17;
						continue;
					}
					goto IL_031C;
				case 19:
					this.ᜪ.Push(ClipboardData.b("ͷ", num));
					num2 = 21;
					continue;
				case 20:
					if (!this.ᝁ)
					{
						num2 = 19;
						continue;
					}
					goto IL_02CB;
				case 21:
					goto IL_02CB;
				case 22:
					if (!(this.ᜍ == ClipboardData.b("⑷", num)))
					{
						num2 = 4;
						continue;
					}
					goto IL_01DF;
				case 23:
					this.ᜦ()[ClipboardData.b("ࡷ፹ύ\u0a7d", num)] = string.Empty;
					this.ᜋ.ᜀ(false);
					num2 = 30;
					continue;
				case 24:
					goto IL_0241;
				case 25:
					num2 = 15;
					continue;
				case 26:
					if (!(this.ᜍ == ClipboardData.b("ͷ", num)))
					{
						num2 = 0;
						continue;
					}
					goto IL_01DF;
				case 27:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0297;
					default:
						if (false)
						{
						}
						this.ᝁ = false;
						num2 = 31;
						continue;
					}
					break;
				case 28:
					num2 = 3;
					continue;
				case 29:
					if (this.ᜍ.EndsWith(ClipboardData.b("䝷", num)))
					{
						num2 = 11;
						continue;
					}
					goto IL_0447;
				case 30:
					goto IL_0317;
				case 31:
					goto IL_0241;
				case 32:
					goto IL_0447;
				}
				break;
				IL_00D2:
				num2 = 9;
				continue;
				IL_014C:
				this.ᜋ.ᜀ(RtfTokenType.Text);
				num2 = 12;
				continue;
				IL_01DF:
				this.ᜊ(this.ᜍ);
				num2 = 14;
				continue;
				IL_01FB:
				array = this.ᜁ(this.ᜍ);
				num2 = 16;
				continue;
				IL_0241:
				this.ᜍ = this.ᜍ.Substring(1);
				num2 = 22;
				continue;
				IL_0297:
				if (this.ᝁ)
				{
					num2 = 27;
					continue;
				}
				goto IL_0241;
				IL_02CB:
				this.ᝁ = true;
				num2 = 8;
				continue;
				IL_031C:
				num2 = 29;
				continue;
				IL_0447:
				this.ᜍ = this.ᜍ.Trim();
				num2 = 24;
			}
		}
		IL_0317:
		IL_0468:
		this.ᜋ(this.ᜍ, array[0], array[1]);
		this.ᜏ = array[0];
		this.ᜐ = array[1];
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x0018E454 File Offset: 0x0018D454
	private bool \u1713()
	{
		for (;;)
		{
			IL_0000:
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 1:
					if (this.ᝥ)
					{
						num = 3;
						continue;
					}
					return false;
				case 2:
					if (!this.ᝌ)
					{
						num = 0;
						continue;
					}
					return true;
				case 3:
					return true;
				case 5:
					if (!this.ᝂ)
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					return true;
				case 6:
					num = 2;
					continue;
				case 7:
					num = 1;
					continue;
				}
				if (this.ᜥ() != RtfTableType.None)
				{
					return true;
				}
				num = 6;
			}
		}
		return true;
	}

	// Token: 0x06001990 RID: 6544 RVA: 0x0018E52C File Offset: 0x0018D52C
	private void \u1712()
	{
		int num = 19;
		for (;;)
		{
			this.ᜋ.ᜀ(RtfTokenType.GroupStart);
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0239;
				case 1:
					goto IL_02C9;
				case 2:
					goto IL_02D4;
				case 3:
					if (this.ញ)
					{
						num2 = 9;
						continue;
					}
					goto IL_0315;
				case 4:
					num2 = 15;
					continue;
				case 5:
					this.ᜨ.Push(ClipboardData.b("ɸ", num));
					num2 = 20;
					continue;
				case 6:
					goto IL_01CB;
				case 7:
					goto IL_02A6;
				case 8:
					if (true)
					{
					}
					this.ធ.Push(ClipboardData.b("╸", num));
					num2 = 11;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02D4;
					default:
						if (false)
						{
						}
						this.ជ.Push(ClipboardData.b("╸", num));
						num2 = 0;
						continue;
					}
					break;
				case 10:
					this.ឆ.Push(ClipboardData.b("ɸ", num));
					num2 = 6;
					continue;
				case 11:
					goto IL_015C;
				case 12:
					if (this.\u1713())
					{
						num2 = 5;
						continue;
					}
					goto IL_01A8;
				case 13:
					this.ᜧ.Push((this.ហ == null) ? 0 : this.ហ.CodePage);
					num2 = 12;
					continue;
				case 14:
					if (this.ᝁ)
					{
						num2 = 21;
						continue;
					}
					goto IL_02C9;
				case 15:
					if (this.\u175B)
					{
						num2 = 19;
						continue;
					}
					goto IL_009B;
				case 16:
					this.ᜩ.Push(ClipboardData.b("ɸ", num));
					num2 = 7;
					continue;
				case 17:
					if (this.ន)
					{
						num2 = 8;
						continue;
					}
					goto IL_015C;
				case 18:
					if (this.\u1736)
					{
						num2 = 16;
						continue;
					}
					goto IL_02A6;
				case 19:
					goto IL_02EC;
				case 20:
					goto IL_01A8;
				case 21:
					this.ᜪ.Push(ClipboardData.b("ɸ", num));
					num2 = 1;
					continue;
				case 22:
					if (this.ក)
					{
						num2 = 10;
						continue;
					}
					goto IL_01CB;
				case 23:
					goto IL_009B;
				}
				break;
				IL_009B:
				num2 = 22;
				continue;
				IL_015C:
				num2 = 3;
				continue;
				IL_01A8:
				num2 = 18;
				continue;
				IL_01CB:
				num2 = 17;
				continue;
				IL_02A6:
				num2 = 14;
				continue;
				IL_02C9:
				num2 = 2;
				continue;
				IL_02D4:
				if (!this.\u175A)
				{
					num2 = 4;
					continue;
				}
				IL_02EC:
				this.ᜫ.Push(ClipboardData.b("ɸ", num));
				num2 = 23;
			}
		}
		IL_0239:
		IL_0315:
		this.ᜮ.Push(this.ᜤ.ᜀ());
		this.ឈ.Push(new Dictionary<string, object>());
	}

	// Token: 0x06001991 RID: 6545 RVA: 0x0018E874 File Offset: 0x0018D874
	private void ᜑ()
	{
		int num = 8;
		for (;;)
		{
			this.ᜋ.ᜀ(RtfTokenType.GroupEnd);
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᝌ = false;
					this.ᜀ(this.ᜣ().Format, this.ព);
					this.ᜀ(this.ភ, this.ᜤ);
					this.ᜀ(this.ប);
					this.ᜤ = this.ផ;
					num2 = 48;
					continue;
				case 1:
					if (this.ᜨ.Count == 0)
					{
						num2 = 33;
						continue;
					}
					goto IL_0364;
				case 2:
					goto IL_0726;
				case 3:
					this.ᜀ(this.ᜥ, this.ᜤ);
					num2 = 28;
					continue;
				case 4:
					if (this.ឞ.Count > 0)
					{
						num2 = 20;
						continue;
					}
					goto IL_0600;
				case 5:
					if (this.ᝁ)
					{
						num2 = 21;
						continue;
					}
					goto IL_050F;
				case 6:
					num2 = 47;
					continue;
				case 7:
					this.ធ.Pop();
					num2 = 55;
					continue;
				case 8:
					this.ᜌ();
					this.ឌ = false;
					this.រ = null;
					num2 = 29;
					continue;
				case 9:
					goto IL_0532;
				case 10:
					num2 = 31;
					continue;
				case 11:
					if (this.ᜥ != null)
					{
						num2 = 58;
						continue;
					}
					goto IL_0751;
				case 12:
					if (this.ក)
					{
						num2 = 34;
						continue;
					}
					goto IL_0696;
				case 13:
					if (!this.\u175A)
					{
						num2 = 25;
						continue;
					}
					goto IL_04B7;
				case 14:
					this.ᜀ(this.ᜣ().Format, this.\u1719().ParagraphFormat);
					this.ᜀ(this.\u1719().CharacterFormat, this.ᜤ);
					this.ᜀ(null);
					this.ᜤ = this.ᜀ();
					this.ន = false;
					num2 = 45;
					continue;
				case 15:
					goto IL_050F;
				case 16:
					num2 = 37;
					continue;
				case 17:
					goto IL_04B7;
				case 18:
					goto IL_02C4;
				case 19:
					if (this.ជ.Count == 0)
					{
						num2 = 35;
						continue;
					}
					goto IL_025B;
				case 20:
					this.ឞ.Pop();
					num2 = 53;
					continue;
				case 21:
					this.ᜪ.Pop();
					goto IL_0180;
				case 22:
					if (this.\u1736)
					{
						num2 = 6;
						continue;
					}
					goto IL_0532;
				case 23:
					this.ᝁ = false;
					num2 = 15;
					continue;
				case 24:
					if (this.ជ.Count > 0)
					{
						num2 = 50;
						continue;
					}
					goto IL_02C4;
				case 25:
					num2 = 27;
					continue;
				case 26:
					if (this.ន)
					{
						num2 = 10;
						continue;
					}
					goto IL_063E;
				case 27:
					if (this.\u175B)
					{
						num2 = 17;
						continue;
					}
					goto IL_0434;
				case 28:
					goto IL_030C;
				case 29:
					goto IL_0664;
				case 30:
					goto IL_025B;
				case 31:
					if (this.ធ.Count > 0)
					{
						num2 = 7;
						continue;
					}
					goto IL_05D8;
				case 32:
					goto IL_0434;
				case 33:
					this.\u1736 = false;
					num2 = 41;
					continue;
				case 34:
					this.ឆ.Pop();
					num2 = 43;
					continue;
				case 35:
					this.ញ = false;
					num2 = 30;
					continue;
				case 36:
					if (this.ᜩ.Count == 0)
					{
						num2 = 38;
						continue;
					}
					goto IL_0532;
				case 37:
					if (this.ឌ)
					{
						num2 = 8;
						continue;
					}
					goto IL_0664;
				case 38:
					this.\u1736 = false;
					this.ᜋ.ᜁ(false);
					num2 = 9;
					continue;
				case 39:
					if (this.ធ.Count == 0)
					{
						num2 = 14;
						continue;
					}
					goto IL_063E;
				case 40:
					if (this.ᜫ.Count == 0)
					{
						num2 = 56;
						continue;
					}
					goto IL_0434;
				case 41:
					if (this.ᝌ)
					{
						num2 = 0;
						continue;
					}
					goto IL_038A;
				case 42:
					if (this.ᜪ.Count == 0)
					{
						num2 = 23;
						continue;
					}
					goto IL_050F;
				case 43:
					if (this.ឆ.Count == 0)
					{
						num2 = 16;
						continue;
					}
					goto IL_0696;
				case 44:
					goto IL_0696;
				case 45:
					goto IL_063E;
				case 46:
					this.ᜩ.Pop();
					num2 = 2;
					continue;
				case 47:
					if (this.ᜩ.Count > 0)
					{
						num2 = 46;
						continue;
					}
					goto IL_0726;
				case 48:
					goto IL_038A;
				case 49:
					if (this.\u1713())
					{
						num2 = 57;
						continue;
					}
					goto IL_0364;
				case 50:
					this.ជ.Pop();
					num2 = 18;
					continue;
				case 51:
					if (this.ᜑ.StartsWith(ClipboardData.b("൭ᡯ፱ٳѵ୷፹\u187b", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_0751;
				case 52:
					if (this.ញ)
					{
						num2 = 59;
						continue;
					}
					goto IL_025B;
				case 53:
					goto IL_0600;
				case 54:
					goto IL_0364;
				case 55:
					goto IL_05D8;
				case 56:
					this.\u175A = false;
					this.\u175B = false;
					this.ᝢ = null;
					num2 = 32;
					continue;
				case 57:
					this.ᜨ.Pop();
					num2 = 1;
					continue;
				case 58:
					num2 = 51;
					continue;
				case 59:
					num2 = 24;
					continue;
				}
				break;
				IL_0180:
				num2 = 42;
				continue;
				IL_04B7:
				this.ᜫ.Pop();
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0180;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num2 = 40;
					continue;
				}
				IL_025B:
				num2 = 11;
				continue;
				IL_02C4:
				num2 = 19;
				continue;
				IL_0364:
				num2 = 5;
				continue;
				IL_038A:
				this.ᝂ = false;
				this.ᝥ = false;
				this.ᜀ(RtfTableType.None);
				num2 = 54;
				continue;
				IL_0434:
				num2 = 12;
				continue;
				IL_050F:
				num2 = 13;
				continue;
				IL_0532:
				num2 = 52;
				continue;
				IL_05D8:
				num2 = 39;
				continue;
				IL_0600:
				this.ស = 0;
				this.ᜄ(this.ᜧ.Pop());
				num2 = 49;
				continue;
				IL_063E:
				num2 = 22;
				continue;
				IL_0664:
				this.ក = false;
				this.ឃ = false;
				num2 = 44;
				continue;
				IL_0696:
				num2 = 26;
				continue;
				IL_0726:
				num2 = 36;
			}
		}
		IL_030C:
		IL_0751:
		this.ᜤ = this.ᜮ.Pop();
		this.ឈ.Pop();
	}

	// Token: 0x06001992 RID: 6546 RVA: 0x0018EFF0 File Offset: 0x0018DFF0
	private string ᜋ(string A_0)
	{
		int num = 8;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜋ.ᜄ() == RtfTokenType.Text)
				{
					num2 = 1;
					continue;
				}
				if (true)
				{
				}
				num2 = 3;
				continue;
			case 1:
				goto IL_00C7;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0082;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 3:
				goto IL_0082;
			case 4:
				num2 = 0;
				continue;
			case 5:
				goto IL_0098;
			}
			if (!(this.ᜑ == ClipboardData.b("፭", num)))
			{
				num2 = 4;
				continue;
			}
			return A_0;
			IL_0082:
			if (this.ᜍ.Length <= 1)
			{
				goto IL_00DC;
			}
			num2 = 5;
		}
		IL_0098:
		A_0 = A_0.Substring(1, A_0.Length - 1);
		return A_0;
		IL_00C7:
		return A_0;
		IL_00DC:
		return null;
	}

	// Token: 0x06001993 RID: 6547 RVA: 0x0018F0DC File Offset: 0x0018E0DC
	private bool ᜐ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0068;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				num = 3;
				continue;
			case 2:
				if (this.ᝃ)
				{
					num = 1;
					continue;
				}
				return false;
			case 3:
				goto IL_0068;
			case 4:
				num = 2;
				continue;
			case 5:
				return true;
			}
			if (this.\u1736)
			{
				if (true)
				{
				}
				num = 4;
				continue;
			}
			return false;
			IL_0068:
			if (!this.ᜋ.ᜃ())
			{
				return false;
			}
			num = 5;
		}
		return true;
	}

	// Token: 0x06001994 RID: 6548 RVA: 0x0018F190 File Offset: 0x0018E190
	private void ᜊ(string A_0)
	{
		int num = 7;
		int num2 = 58;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0674;
				default:
					if (false)
					{
					}
					num2 = 86;
					continue;
				}
				break;
			case 1:
			{
				spr\u2165 spr_u = this.ᜯ;
				spr_u.ᜀ(spr_u.ᜃ() + A_0);
				num2 = 57;
				continue;
			}
			case 2:
				num2 = 31;
				continue;
			case 3:
				goto IL_0709;
			case 4:
				num2 = 29;
				continue;
			case 5:
				goto IL_0512;
			case 6:
				goto IL_02E1;
			case 7:
				if (this.\u1719() == null)
				{
					num2 = 24;
					continue;
				}
				goto IL_0946;
			case 8:
				num2 = 49;
				continue;
			case 9:
				goto IL_0207;
			case 10:
				num2 = 7;
				continue;
			case 11:
				goto IL_08F8;
			case 12:
				if (!this.ឌ)
				{
					num2 = 83;
					continue;
				}
				goto IL_020C;
			case 13:
				if (!this.ញ)
				{
					num2 = 56;
					continue;
				}
				goto IL_026A;
			case 14:
				if (!((this.ᜣ().ChildObjects.LastItem as BookmarkEnd).Name == A_0))
				{
					num2 = 66;
					continue;
				}
				goto IL_0517;
			case 15:
				if (!this.ᝁ)
				{
					num2 = 1;
					continue;
				}
				goto IL_0409;
			case 16:
				if (this.ᝌ)
				{
					num2 = 38;
					continue;
				}
				return;
			case 17:
				num2 = 69;
				continue;
			case 18:
				if (A_0.Length > 0)
				{
					num2 = 46;
					continue;
				}
				goto IL_08FA;
			case 19:
				num2 = 15;
				continue;
			case 20:
				if (this.ក)
				{
					num2 = 2;
					continue;
				}
				goto IL_04A6;
			case 21:
				num2 = 47;
				continue;
			case 22:
				num2 = 36;
				continue;
			case 23:
				if (!this.ᝂ)
				{
					num2 = 85;
					continue;
				}
				goto IL_020C;
			case 24:
				this.ᜀ(new ListLevel(this.ᜣ));
				num2 = 26;
				continue;
			case 25:
				num2 = 62;
				continue;
			case 26:
				goto IL_0946;
			case 27:
				if (!this.ᜐ())
				{
					num2 = 21;
					continue;
				}
				goto IL_0584;
			case 28:
				num2 = 12;
				continue;
			case 29:
				if (!A_0.StartsWith(ClipboardData.b("䵬", num)))
				{
					goto IL_0674;
				}
				goto IL_08FA;
			case 30:
				goto IL_0458;
			case 31:
				if (!this.ឍ)
				{
					num2 = 54;
					continue;
				}
				goto IL_04A6;
			case 32:
				if (this.ᜐ())
				{
					num2 = 75;
					continue;
				}
				num2 = 51;
				continue;
			case 33:
				num2 = 20;
				continue;
			case 34:
				if (this.ᝥ)
				{
					num2 = 6;
					continue;
				}
				num2 = 80;
				continue;
			case 35:
				num2 = 72;
				continue;
			case 36:
				if (!this.ឍ)
				{
					num2 = 4;
					continue;
				}
				goto IL_0584;
			case 37:
				if (A_0 != null)
				{
					num2 = 10;
					continue;
				}
				return;
			case 38:
				num2 = 37;
				continue;
			case 39:
				if (this.គ)
				{
					num2 = 8;
					continue;
				}
				goto IL_0584;
			case 40:
				num2 = 23;
				continue;
			case 41:
				if (char.IsNumber(A_0, 0))
				{
					num2 = 79;
					continue;
				}
				goto IL_08FA;
			case 42:
				num2 = 52;
				continue;
			case 43:
				num2 = 50;
				continue;
			case 44:
				num2 = 13;
				continue;
			case 45:
				goto IL_05AA;
			case 46:
				num2 = 41;
				continue;
			case 47:
				if (this.ក)
				{
					num2 = 22;
					continue;
				}
				goto IL_0584;
			case 48:
				num2 = 14;
				continue;
			case 49:
				if (this.ᜎ != ClipboardData.b("६\u0e6eհቲ፴Ṷᱸ\u177a\u197c", num))
				{
					num2 = 78;
					continue;
				}
				goto IL_0584;
			case 50:
				if (!this.ᝁ)
				{
					num2 = 40;
					continue;
				}
				goto IL_020C;
			case 51:
				if (this.\u1758)
				{
					num2 = 3;
					continue;
				}
				num2 = 77;
				continue;
			case 52:
				if (this.\u1778)
				{
					num2 = 65;
					continue;
				}
				goto IL_051F;
			case 53:
				if (this.ឃ)
				{
					num2 = 17;
					continue;
				}
				goto IL_04A6;
			case 54:
				num2 = 59;
				continue;
			case 55:
				if (this.គ)
				{
					num2 = 0;
					continue;
				}
				goto IL_076A;
			case 56:
				this.ᜰ = RtfTokenType.Text;
				this.ᜋ.ᜀ(RtfTokenType.Text);
				num2 = 32;
				continue;
			case 57:
				if (this.\u171A == this.ᜯ)
				{
					num2 = 64;
					continue;
				}
				return;
			case 59:
				if (this.ឌ)
				{
					num2 = 11;
					continue;
				}
				goto IL_04A6;
			case 60:
				num2 = 18;
				continue;
			case 61:
				if (this.ᜎ != null)
				{
					num2 = 25;
					continue;
				}
				goto IL_051F;
			case 62:
				if (this.ᜎ.StartsWith(ClipboardData.b("䩬", num)))
				{
					num2 = 42;
					continue;
				}
				goto IL_051F;
			case 63:
				goto IL_095D;
			case 64:
				goto IL_081B;
			case 65:
				A_0 = ClipboardData.b("䵬", num) + A_0;
				this.\u1778 = false;
				num2 = 30;
				continue;
			case 66:
				goto IL_01EF;
			case 67:
				goto IL_042B;
			case 68:
				if (A_0 != null)
				{
					num2 = 44;
					continue;
				}
				goto IL_026A;
			case 69:
				if (!this.ᜐ())
				{
					num2 = 33;
					continue;
				}
				goto IL_04A6;
			case 70:
				if (this.ᜥ() == RtfTableType.FontTable)
				{
					num2 = 19;
					continue;
				}
				goto IL_0409;
			case 71:
				num2 = 68;
				continue;
			case 72:
				if (this.ᜣ().ChildObjects.LastItem is BookmarkEnd)
				{
					num2 = 48;
					continue;
				}
				goto IL_01EF;
			case 73:
				goto IL_0404;
			case 74:
				if (true)
				{
				}
				if (this.ᜥ() == RtfTableType.None)
				{
					num2 = 43;
					continue;
				}
				goto IL_020C;
			case 75:
				goto IL_0765;
			case 76:
				if (!this.ᝌ)
				{
					num2 = 71;
					continue;
				}
				goto IL_026A;
			case 77:
				if (this.\u1759)
				{
					num2 = 35;
					continue;
				}
				num2 = 34;
				continue;
			case 78:
				num2 = 27;
				continue;
			case 79:
				goto IL_09A7;
			case 80:
				if (this.ᝂ)
				{
					num2 = 73;
					continue;
				}
				num2 = 55;
				continue;
			case 81:
				this.ᜋ.ᜀ(true);
				num2 = 45;
				continue;
			case 82:
				if (!this.\u1736)
				{
					num2 = 28;
					continue;
				}
				goto IL_020C;
			case 83:
				num2 = 61;
				continue;
			case 84:
				if (this.ᜥ() == RtfTableType.StyleSheet)
				{
					num2 = 67;
					continue;
				}
				return;
			case 85:
				num2 = 82;
				continue;
			case 86:
				if (this.រ != null)
				{
					num2 = 5;
					continue;
				}
				goto IL_076A;
			}
			if (this.ᜦ().ContainsKey(ClipboardData.b("ᵬٮተݲ", num)))
			{
				num2 = 81;
				continue;
			}
			goto IL_05AA;
			IL_01EF:
			this.ᜣ().AppendBookmarkEnd(A_0);
			num2 = 9;
			continue;
			IL_020C:
			num2 = 70;
			continue;
			IL_026A:
			num2 = 16;
			continue;
			IL_0409:
			num2 = 84;
			continue;
			IL_04A6:
			num2 = 74;
			continue;
			IL_0584:
			num2 = 53;
			continue;
			IL_05AA:
			num2 = 76;
			continue;
			IL_0674:
			num2 = 60;
			continue;
			IL_076A:
			num2 = 39;
			continue;
			IL_0946:
			this.\u1719().BulletCharacter = A_0;
			num2 = 63;
		}
		IL_0207:
		goto IL_0517;
		IL_02E1:
		this.ᜎ();
		return;
		IL_0404:
		this.ᜍ();
		return;
		IL_042B:
		this.ទ += A_0;
		return;
		IL_0458:
		goto IL_051F;
		IL_0512:
		this.ᜉ(A_0);
		return;
		IL_0517:
		this.\u1759 = false;
		return;
		IL_051F:
		this.ᝀ = this.ᜣ().AppendText(A_0);
		this.ᜀ(this.ᝀ.CharacterFormat, this.ᜤ);
		this.\u1759 = false;
		return;
		IL_0709:
		this.ᜣ().AppendBookmarkStart(A_0);
		this.\u1758 = false;
		return;
		IL_0765:
		this.ᜏ();
		return;
		IL_081B:
		Style style = this.ᜣ.AddStyle(BuiltinStyle.Normal);
		style.CharacterFormat.FontName = this.ᜯ.ᜃ();
		style.CharacterFormat.FontSize = 12f;
		return;
		IL_08F8:
		this.ង += A_0;
		return;
		IL_08FA:
		this.ខ += A_0;
		return;
		IL_095D:
		return;
		IL_09A7:
		this.ខ = this.ខ + ClipboardData.b("䵬", num) + A_0;
	}

	// Token: 0x06001995 RID: 6549 RVA: 0x0018FB70 File Offset: 0x0018EB70
	private void ᜉ(string A_0)
	{
		int num = 2;
		for (;;)
		{
			this.ᜍ = this.ᜍ.TrimStart(new char[0]);
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (spr᧓.\u1732 == null)
					{
						num2 = 9;
						continue;
					}
					goto IL_0094;
				case 1:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_01CE;
					case 1:
						goto IL_0087;
					case 2:
						goto IL_0226;
					case 3:
						goto IL_0195;
					case 4:
						goto IL_007A;
					case 5:
						goto IL_0219;
					case 6:
						goto IL_00C3;
					case 7:
						this.រ.ᜍ.Add(A_0);
						num2 = 5;
						continue;
					default:
						num2 = 3;
						continue;
					}
					break;
				}
				case 2:
					goto IL_0094;
				case 3:
					return;
				case 4:
				{
					int num3;
					string text;
					if (spr᧓.\u1732.TryGetValue(text, out num3))
					{
						num2 = 8;
						continue;
					}
					return;
				}
				case 5:
					goto IL_01C9;
				case 6:
				{
					string text;
					if ((text = this.ᜎ) != null)
					{
						num2 = 7;
						continue;
					}
					return;
				}
				case 7:
					if (true)
					{
					}
					num2 = 0;
					continue;
				case 8:
					num2 = 1;
					continue;
				case 9:
					spr᧓.\u1732 = new Dictionary<string, int>(8)
					{
						{
							ClipboardData.b("\u0e67౩ɫ\u0f6dᵯ\u1771", num),
							0
						},
						{
							ClipboardData.b("\u0e67౩\u086b୭ᙯٱᅳ\u0e75౷", num),
							1
						},
						{
							ClipboardData.b("\u0e67౩੫ŭɯάᕳɵ", num),
							2
						},
						{
							ClipboardData.b("\u0e67౩ѫ୭ᱯɱs፵w\u0e79", num),
							3
						},
						{
							ClipboardData.b("\u0e67౩Ὣ\u1a6dᅯٱs፵w\u0e79", num),
							4
						},
						{
							ClipboardData.b("\u0e67౩५mѯq൳᭵᭷ࡹ", num),
							5
						},
						{
							ClipboardData.b("\u0e67౩५᙭\u196fٱᥳᕵ\u0a77", num),
							6
						},
						{
							ClipboardData.b("\u0e67౩k", num),
							7
						}
					};
					num2 = 2;
					continue;
				}
				break;
				IL_0094:
				num2 = 4;
			}
		}
		IL_007A:
		this.រ.ᜀ(A_0);
		return;
		IL_0087:
		this.រ.ᜄ(A_0);
		return;
		IL_00C3:
		this.រ.ᜆ(A_0);
		return;
		IL_0195:
		this.រ.ᜅ(A_0);
		return;
		IL_01C9:
		return;
		IL_01CE:
		this.រ.ᜂ(A_0);
		return;
		IL_0219:
		this.រ.ᜁ(A_0);
		return;
		IL_0226:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_0087;
		default:
			if (false)
			{
			}
			this.រ.ᜃ(A_0);
			return;
		}
	}

	// Token: 0x06001996 RID: 6550 RVA: 0x0018FDF4 File Offset: 0x0018EDF4
	private void ᜏ()
	{
		int num = 2;
		int num2 = 14;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(this.ᜎ == ClipboardData.b("ὧݩ५\u1a6dᅯᑱᵳ\u1a75ᵷ䉹", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_007D;
			case 1:
				goto IL_013C;
			case 2:
				if (!(this.ᜎ == ClipboardData.b("൧ݩ੫౭ᱯ\u1b71ѳ", num)))
				{
					num2 = 6;
					continue;
				}
				goto IL_007D;
			case 3:
				num2 = 0;
				continue;
			case 4:
				this.ច = this.ᜆ(this.ᜍ);
				this.ដ = new DocPicture(this.ᜣ);
				this.ដ.LoadImage(this.ច);
				this.ᜀ(this.ដ, this.ᜦ);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0070;
				default:
					if (false)
					{
					}
					num2 = 16;
					continue;
				}
				break;
			case 5:
				if (!(this.ᜎ == ClipboardData.b("ɧ\u1a69५७ቯṱᵳٵ", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_007D;
			case 6:
				num2 = 9;
				continue;
			case 7:
				if (this.ᜑ == ClipboardData.b("ᕧ", num))
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				return;
			case 8:
				goto IL_0175;
			case 9:
				if (this.ᜎ == ClipboardData.b("է୩ཫṭ\u196fᅱs", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_0258;
			case 10:
				num2 = 17;
				continue;
			case 11:
				num2 = 2;
				continue;
			case 12:
				num2 = 13;
				continue;
			case 13:
				if (this.ᜎ == ClipboardData.b("੧٩իṭկ\u1b71\u1073", num))
				{
					num2 = 18;
					continue;
				}
				num2 = 5;
				continue;
			case 15:
				if (this.ᜑ == ClipboardData.b("ᕧ", num))
				{
					num2 = 4;
					continue;
				}
				return;
			case 16:
				goto IL_01E7;
			case 17:
				if (!(this.ᜎ == ClipboardData.b("ᡧѩ୫౭ᱯ\u1b71ѳ", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_007D;
			case 18:
				num2 = 7;
				continue;
			}
			goto IL_0065;
			IL_0070:
			num2 = 12;
			continue;
			IL_0065:
			if (!this.ឃ)
			{
				goto IL_0070;
			}
			num2 = 15;
		}
		IL_007D:
		this.ᜇ(this.ᜍ);
		return;
		IL_013C:
		this.ᜇ(this.ᜍ);
		return;
		IL_0175:
		goto IL_007D;
		IL_01E7:
		return;
		IL_0258:
		this.ᜇ(this.ᜍ);
	}

	// Token: 0x06001997 RID: 6551 RVA: 0x001900E4 File Offset: 0x0018F0E4
	private void ᜎ()
	{
		int num = 10;
		int num2 = 11;
		for (;;)
		{
			string text;
			switch (num2)
			{
			case 0:
				goto IL_02A2;
			case 1:
				goto IL_0377;
			case 2:
			{
				Spire.CompoundFile.Doc.PropertyType propertyType;
				switch (propertyType)
				{
				case Spire.CompoundFile.Doc.PropertyType.Int16:
				case Spire.CompoundFile.Doc.PropertyType.Int32:
					goto IL_03C5;
				case (Spire.CompoundFile.Doc.PropertyType)4:
					goto IL_00DF;
				case Spire.CompoundFile.Doc.PropertyType.Double:
					this.ᝧ = Convert.ToDouble(this.ᜍ);
					num2 = 22;
					continue;
				default:
					num2 = 12;
					continue;
				}
				break;
			}
			case 3:
				if (true)
				{
				}
				if (this.ᝦ != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_02A2;
			case 4:
			{
				Spire.CompoundFile.Doc.PropertyType propertyType;
				if (propertyType != Spire.CompoundFile.Doc.PropertyType.Int)
				{
					num2 = 15;
					continue;
				}
				goto IL_03C5;
			}
			case 5:
			{
				Spire.CompoundFile.Doc.PropertyType propertyType;
				if (propertyType != Spire.CompoundFile.Doc.PropertyType.DateTime)
				{
					num2 = 24;
					continue;
				}
				this.ᝧ = Convert.ToDateTime(this.ᜍ);
				num2 = 25;
				continue;
			}
			case 6:
			{
				Spire.CompoundFile.Doc.PropertyType propertyType;
				if (propertyType != Spire.CompoundFile.Doc.PropertyType.Bool)
				{
					num2 = 8;
					continue;
				}
				this.ᝧ = Convert.ToBoolean(Convert.ToInt32(this.ᜍ));
				num2 = 31;
				continue;
			}
			case 7:
			{
				if (!(text == ClipboardData.b("\u036fٱᕳɵᅷ\u1979\u0a7bώ\uec7f", num)))
				{
					num2 = 14;
					continue;
				}
				Spire.CompoundFile.Doc.PropertyType propertyType = this.ᝨ;
				num2 = 29;
				continue;
			}
			case 8:
				num2 = 16;
				continue;
			case 9:
				goto IL_00DF;
			case 10:
				this.ᜣ.CustomDocumentProperties.Add(this.ᝦ, this.ᝧ);
				this.ᜣ.CustomDocumentProperties[this.ᝦ].PropertyType = this.ᝨ;
				num2 = 0;
				continue;
			case 11:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01A5;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 12:
				num2 = 6;
				continue;
			case 13:
				num2 = 28;
				continue;
			case 14:
				return;
			case 15:
				num2 = 5;
				continue;
			case 16:
				goto IL_00DF;
			case 17:
				num2 = 27;
				continue;
			case 18:
				goto IL_0377;
			case 19:
				num2 = 2;
				continue;
			case 20:
				num2 = 7;
				continue;
			case 21:
				if (!(text == ClipboardData.b("oq\u1b73ٵᙷ᭹ᅻ᭽", num)))
				{
					num2 = 20;
					continue;
				}
				goto IL_0314;
			case 22:
				goto IL_0377;
			case 23:
				num2 = 21;
				continue;
			case 24:
				num2 = 9;
				continue;
			case 25:
				goto IL_01A5;
			case 26:
				goto IL_02BB;
			case 27:
			{
				if (!this.ᜣ.CustomDocumentProperties.CustomHash.ContainsKey(this.ᝦ))
				{
					num2 = 10;
					continue;
				}
				DocumentProperty documentProperty = new DocumentProperty(this.ᝦ, this.ᝧ, DocumentProperty.ᜀ(this.ᝧ));
				this.ᜣ.CustomDocumentProperties.CustomHash[this.ᝦ] = documentProperty;
				this.ᜣ.CustomDocumentProperties[this.ᝦ].PropertyType = this.ᝨ;
				num2 = 30;
				continue;
			}
			case 28:
				if (this.ᝧ != null)
				{
					num2 = 17;
					continue;
				}
				goto IL_02A2;
			case 29:
			{
				Spire.CompoundFile.Doc.PropertyType propertyType;
				if (propertyType <= Spire.CompoundFile.Doc.PropertyType.Bool)
				{
					num2 = 19;
					continue;
				}
				num2 = 4;
				continue;
			}
			case 30:
				goto IL_02A2;
			case 31:
				goto IL_0377;
			}
			if ((text = this.ᜎ) != null)
			{
				num2 = 23;
				continue;
			}
			break;
			IL_00DF:
			this.ᝧ = this.ᜍ;
			num2 = 1;
			continue;
			IL_02A2:
			this.ᝦ = null;
			this.ᝧ = null;
			num2 = 26;
			continue;
			IL_0377:
			num2 = 3;
			continue;
			IL_01A5:
			goto IL_0377;
			IL_03C5:
			this.ᝧ = Convert.ToInt32(this.ᜍ);
			num2 = 18;
		}
		IL_02BB:
		return;
		IL_0314:
		this.ᝦ = this.ᜍ;
	}

	// Token: 0x06001998 RID: 6552 RVA: 0x00190538 File Offset: 0x0018F538
	private void ᜍ()
	{
		int num = 19;
		int num2 = 2;
		for (;;)
		{
			string text;
			int num3;
			switch (num2)
			{
			case 0:
				num2 = 5;
				continue;
			case 1:
				return;
			case 3:
				goto IL_01EF;
			case 4:
				num2 = 9;
				continue;
			case 5:
				goto IL_0216;
			case 6:
				if (spr᧓.\u1733.TryGetValue(text, out num3))
				{
					num2 = 0;
					continue;
				}
				return;
			case 7:
				spr᧓.\u1733 = new Dictionary<string, int>(8)
				{
					{
						ClipboardData.b("൸ቺॼ\u137e\ue480", num),
						0
					},
					{
						ClipboardData.b("\u1a78\u1a7aॼ\u1a7e\ue680\uec82\uf784ﺆ", num),
						1
					},
					{
						ClipboardData.b("ᵸᑺṼ᱾\uee80\uee82\ue884", num),
						2
					},
					{
						ClipboardData.b("ᙸ\u0b7a\u187cൾ\ue080\uf782\uea84\uf586", num),
						3
					},
					{
						ClipboardData.b("ᑸ\u1a7a፼Ṿ\ue680\ue682\uf784", num),
						4
					},
					{
						ClipboardData.b("\u1a78ᑺၼ\u0f7e\ue080\ued82ﲄ", num),
						5
					},
					{
						ClipboardData.b("ቸṺѼࡾ\uee80\uf182\ue184\uf486", num),
						6
					},
					{
						ClipboardData.b("\u0a78\u0e7aὼᕾ\ue480\ue082\uf184", num),
						7
					}
				};
				num2 = 8;
				continue;
			case 8:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0216;
				default:
					if (false)
					{
					}
					goto IL_0089;
				}
				break;
			case 9:
				if (true)
				{
				}
				if (spr᧓.\u1733 == null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0089;
			}
			if ((text = this.ᜎ) != null)
			{
				num2 = 4;
				continue;
			}
			return;
			IL_0089:
			num2 = 6;
			continue;
			IL_0216:
			switch (num3)
			{
			case 0:
				goto IL_01F4;
			case 1:
				goto IL_0072;
			case 2:
				goto IL_0260;
			case 3:
				goto IL_01B7;
			case 4:
				goto IL_005B;
			case 5:
				goto IL_0249;
			case 6:
				goto IL_00BF;
			case 7:
				this.ᜣ.BuiltinDocumentProperties.Subject = this.ᜍ;
				num2 = 3;
				break;
			default:
				num2 = 1;
				break;
			}
		}
		IL_005B:
		this.ᜣ.BuiltinDocumentProperties.Manager = this.ᜍ;
		return;
		IL_0072:
		this.ᜣ.BuiltinDocumentProperties.Category = this.ᜍ;
		return;
		IL_00BF:
		this.ᜣ.BuiltinDocumentProperties.Keywords = this.ᜍ;
		return;
		IL_01B7:
		this.ᜣ.BuiltinDocumentProperties.Author = this.ᜍ;
		return;
		IL_01EF:
		return;
		IL_01F4:
		this.ᜣ.BuiltinDocumentProperties.Title = this.ᜍ;
		return;
		IL_0249:
		this.ᜣ.BuiltinDocumentProperties.Company = this.ᜍ;
		return;
		IL_0260:
		this.ᜣ.BuiltinDocumentProperties.Comments = this.ᜍ;
	}

	// Token: 0x06001999 RID: 6553 RVA: 0x001907EC File Offset: 0x0018F7EC
	private string ᜈ(string A_0)
	{
		int num = 12;
		int num2 = 1;
		string text;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return text;
			case 2:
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
					int num3 = A_0.IndexOf(ClipboardData.b("剱", num));
					text = A_0.Substring(0, num3);
					num2 = 3;
					continue;
				}
				}
				break;
			case 3:
				return text;
			}
			if (A_0.Contains(ClipboardData.b("剱", num)))
			{
				num2 = 2;
			}
			else
			{
				text = A_0;
				num2 = 0;
			}
		}
		return text;
	}

	// Token: 0x0600199A RID: 6554 RVA: 0x001908A8 File Offset: 0x0018F8A8
	private void ᜌ()
	{
		int num = 5;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = this.ខ.Trim();
				string text2 = this.ង;
				IField field = null;
				string text3 = this.ᜈ(text);
				int num2 = 2;
				for (;;)
				{
					Image image;
					int num3;
					TextFormField textFormField;
					DropDownFormField dropDownFormField;
					int num4;
					int num5;
					CheckBoxFormField checkBoxFormField;
					switch (num2)
					{
					case 0:
					{
						if (true)
						{
						}
						string text4;
						if (File.Exists(text4))
						{
							num2 = 110;
							continue;
						}
						string text5 = ClipboardData.b("㡪ᵬٮͰᙲ孴㍶ᙸ\u187a卼\u2d7e\ue480\uf082\uea84\uf286ﮈ\ue88a\ue88cﲎ뾐\ue392ﲔ\uf496\ued98\uee9a\uef9c爵ﺠ춢쪤펦쾨쒪\ud8ac솮햰鶲\udfb4잶\udeb8", num);
						Assembly callingAssembly = Assembly.GetCallingAssembly();
						Stream manifestResourceStream = callingAssembly.GetManifestResourceStream(text5);
						image = Image.FromStream(manifestResourceStream);
						num2 = 24;
						continue;
					}
					case 1:
						if (this.រ.ᜎ() != null)
						{
							num2 = 7;
							continue;
						}
						goto IL_0477;
					case 2:
					{
						string text6;
						if ((text6 = text3) != null)
						{
							num2 = 118;
							continue;
						}
						goto IL_0C74;
					}
					case 3:
						num2 = 93;
						continue;
					case 4:
					{
						string[] array;
						if (num3 >= array.Length)
						{
							num2 = 13;
							continue;
						}
						num2 = 41;
						continue;
					}
					case 5:
						goto IL_0E36;
					case 6:
						goto IL_0EA7;
					case 7:
						num2 = 40;
						continue;
					case 8:
						goto IL_06E3;
					case 9:
						goto IL_1002;
					case 10:
						goto IL_1002;
					case 11:
						num2 = 65;
						continue;
					case 12:
						goto IL_1002;
					case 13:
					{
						Symbol symbol;
						this.ᜀ(symbol.CharacterFormat, this.ᜤ);
						symbol.CharacterFormat.FontName = symbol.FontName;
						num2 = 9;
						continue;
					}
					case 14:
						spr᧓.\u1734 = new Dictionary<string, int>(23)
						{
							{
								ClipboardData.b("㭪ⱬ⡮㑰", num),
								0
							},
							{
								ClipboardData.b("╪㡬≮ⅰ㉲㉴㉶⩸", num),
								1
							},
							{
								ClipboardData.b("⍪㑬㽮㑰ⅲ㥴㹶㝸ぺ", num),
								2
							},
							{
								ClipboardData.b("♪⡬㵮㙰㙲㍴㹶㱸㝺㥼", num),
								3
							},
							{
								ClipboardData.b("╪⡬㝮╰", num),
								4
							},
							{
								ClipboardData.b("╪⡬㝮╰㩲㍴", num),
								5
							},
							{
								ClipboardData.b("㭪㽬♮㽰❲ㅴ㙶\u2d78㹺", num),
								6
							},
							{
								ClipboardData.b("⡪㽬⩮ば❲ぴ㍶㡸⽺㡼", num),
								7
							},
							{
								ClipboardData.b("⩪㡬㭮㥰㱲❴", num),
								8
							},
							{
								ClipboardData.b("⡪≬≮㱰㙲㭴⍶⩸", num),
								9
							},
							{
								ClipboardData.b("\u206a⡬㙮♰㱲❴㍶⩸", num),
								10
							},
							{
								ClipboardData.b("⩪㡬㭮㹰㵲⁴㩶", num),
								11
							},
							{
								ClipboardData.b("╪㡬≮♰㱲❴㍶⩸", num),
								12
							},
							{
								ClipboardData.b("≪⍬⥮㹰", num),
								13
							},
							{
								ClipboardData.b("⩪㡬㭮㹰❲ぴ⽶\u2d78", num),
								14
							},
							{
								ClipboardData.b("㡪ⱬ㥮㑰㝲㑴⍶㱸", num),
								15
							},
							{
								ClipboardData.b("≪⭬", num),
								16
							},
							{
								ClipboardData.b("⽪ⱬ㭮㑰", num),
								17
							},
							{
								ClipboardData.b("㡪㑬≮㍰㱲㥴", num),
								18
							},
							{
								ClipboardData.b("\u2d6a≬㵮㱰ひ㵴㉶㩸ぺ㽼ま\ud980", num),
								19
							},
							{
								ClipboardData.b("\u2d6a≬㵮㱰❲ぴ⽶\u2d78", num),
								20
							},
							{
								ClipboardData.b("\u2d6a≬㵮㱰㝲❴㡶⥸㽺㉼⡾쾀", num),
								21
							},
							{
								ClipboardData.b("≪⍬Ɱ㵰♲ㅴ㉶⥸㉺㹼⭾풀톂삄", num),
								22
							}
						};
						num2 = 8;
						continue;
					case 15:
						if ((field as Field).NextSibling != null)
						{
							num2 = 64;
							continue;
						}
						return;
					case 16:
						textFormField = this.ᜣ().AppendTextFormField(this.រ.ᜎ(), (this.រ.ᜊ() != null) ? this.រ.ᜊ() : ClipboardData.b("楊潌济獐煒", num));
						num2 = 31;
						continue;
					case 17:
						textFormField = this.ᜣ().AppendTextFormField(this.រ.ᜎ(), (this.រ.ᜊ() != null) ? this.រ.ᜊ() : ClipboardData.b("楊潌济獐煒", num));
						num2 = 32;
						continue;
					case 18:
						this.ᜀ(dropDownFormField.CharacterFormat, this.ᜤ);
						this.ᜀ(dropDownFormField.ParaItemCharFormat, this.ᜤ);
						this.ᜀ(dropDownFormField);
						this.ᜀ(dropDownFormField);
						num2 = 48;
						continue;
					case 19:
					{
						string[] array;
						Symbol symbol;
						symbol.CharacterFormat.FontSize = float.Parse(array[num3], NumberStyles.Float);
						num2 = 89;
						continue;
					}
					case 20:
						goto IL_0962;
					case 21:
					{
						string[] array;
						if (array[num4].StartsWith(ClipboardData.b("䥪", num)))
						{
							num2 = 70;
							continue;
						}
						goto IL_0C09;
					}
					case 22:
						num2 = 72;
						continue;
					case 23:
						this.ᜣ().ChildObjects.RemoveAt(this.ᜣ().ChildObjects.Count - 1);
						num2 = 82;
						continue;
					case 24:
						goto IL_0962;
					case 25:
						if (num5 >= this.រ.ᜍ.Count)
						{
							num2 = 18;
							continue;
						}
						num2 = 51;
						continue;
					case 26:
						num2 = 129;
						continue;
					case 27:
						goto IL_1002;
					case 28:
						goto IL_1002;
					case 29:
						if (field != null)
						{
							num2 = 109;
							continue;
						}
						return;
					case 30:
					{
						string[] array2;
						string text4 = Path.GetDirectoryName(this.ᜣ.FileName) + ClipboardData.b("㝪", num) + array2[1];
						num2 = 59;
						continue;
					}
					case 31:
						goto IL_0344;
					case 32:
						goto IL_0344;
					case 33:
						goto IL_0560;
					case 34:
						dropDownFormField = this.ᜣ().AppendDropDownFormField(this.រ.ᜎ());
						num2 = 81;
						continue;
					case 35:
						this.ᜣ().ChildObjects.RemoveAt(this.ᜣ().ChildObjects.Count - 1);
						num2 = 80;
						continue;
					case 36:
						goto IL_02BC;
					case 37:
						num2 = 128;
						continue;
					case 38:
						goto IL_1002;
					case 39:
						if (text2 != string.Empty)
						{
							num2 = 96;
							continue;
						}
						goto IL_0F1C;
					case 40:
						if (this.ᜣ.Bookmarks[this.រ.ᜎ()] == null)
						{
							num2 = 84;
							continue;
						}
						goto IL_0477;
					case 41:
					{
						string[] array;
						if (array[num4] == ClipboardData.b("㡪㑬≮㍰㱲㥴", num))
						{
							num2 = 62;
							continue;
						}
						goto IL_0F55;
					}
					case 42:
						goto IL_08DC;
					case 43:
						if (this.ᜣ().ChildObjects.LastItem is BookmarkStart)
						{
							num2 = 50;
							continue;
						}
						goto IL_041B;
					case 44:
						goto IL_0D44;
					case 45:
						return;
					case 46:
					{
						string[] array;
						if (array[num4].EndsWith(ClipboardData.b("䥪", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_0C09;
					}
					case 47:
					{
						string[] array;
						if (array[num4] == ClipboardData.b("㝪୬", num))
						{
							num2 = 77;
							continue;
						}
						goto IL_02BC;
					}
					case 48:
						goto IL_1002;
					case 49:
					{
						DocPicture docPicture;
						if (docPicture.Width > 1584f)
						{
							num2 = 130;
							continue;
						}
						goto IL_1002;
					}
					case 50:
						this.ᜣ().ChildObjects.RemoveAt(this.ᜣ().ChildObjects.Count - 1);
						num2 = 88;
						continue;
					case 51:
						if (this.រ.ᜍ[num5].Text != null)
						{
							num2 = 6;
							continue;
						}
						goto IL_0872;
					case 52:
						num2 = 94;
						continue;
					case 53:
						num2 = 63;
						continue;
					case 54:
						if ((field as Field).NextSibling.DocumentObjectType == DocumentObjectType.FieldMark)
						{
							num2 = 121;
							continue;
						}
						return;
					case 55:
						if (text3 == ClipboardData.b("⽪ⱬ㭮㑰", num))
						{
							num2 = 116;
							continue;
						}
						goto IL_0D44;
					case 56:
						if (this.ᜣ.Bookmarks[this.រ.ᜎ()] == null)
						{
							num2 = 34;
							continue;
						}
						goto IL_117F;
					case 57:
						goto IL_1002;
					case 58:
						if (text2 != null)
						{
							num2 = 90;
							continue;
						}
						goto IL_0F1C;
					case 59:
						goto IL_05A8;
					case 60:
						if (this.រ.ᜎ() != null)
						{
							num2 = 103;
							continue;
						}
						goto IL_117F;
					case 61:
						goto IL_1002;
					case 62:
					{
						string[] array;
						Symbol symbol = this.ᜣ().AppendSymbol(Convert.ToByte(array[num3]));
						num2 = 73;
						continue;
					}
					case 63:
						goto IL_0C74;
					case 64:
						num2 = 54;
						continue;
					case 65:
					{
						Symbol symbol;
						if (symbol != null)
						{
							num2 = 104;
							continue;
						}
						goto IL_0C09;
					}
					case 66:
						goto IL_1002;
					case 67:
						if ((field as Field).NextSibling.NextSibling != null)
						{
							num2 = 26;
							continue;
						}
						return;
					case 68:
						goto IL_1002;
					case 69:
					{
						string text4 = string.Empty;
						num2 = 113;
						continue;
					}
					case 70:
						num2 = 46;
						continue;
					case 71:
						goto IL_0C09;
					case 72:
					{
						Symbol symbol;
						if (symbol != null)
						{
							num2 = 19;
							continue;
						}
						goto IL_0F8F;
					}
					case 73:
						goto IL_0F55;
					case 74:
						if (spr᧓.\u1734 == null)
						{
							num2 = 14;
							continue;
						}
						goto IL_06E3;
					case 75:
						goto IL_1002;
					case 76:
						if (this.ᜣ().ChildObjects.LastItem is BookmarkStart)
						{
							num2 = 35;
							continue;
						}
						goto IL_0C26;
					case 77:
						num2 = 101;
						continue;
					case 78:
					{
						string text6;
						int num6;
						if (spr᧓.\u1734.TryGetValue(text6, out num6))
						{
							num2 = 52;
							continue;
						}
						goto IL_0C74;
					}
					case 79:
						goto IL_1002;
					case 80:
						goto IL_0C26;
					case 81:
						goto IL_0560;
					case 82:
						goto IL_14C7;
					case 83:
					{
						string[] array;
						Symbol symbol;
						symbol.FontName = array[num3].Replace(ClipboardData.b("䥪", num), string.Empty);
						num2 = 36;
						continue;
					}
					case 84:
						num2 = 17;
						continue;
					case 85:
						goto IL_1002;
					case 86:
						goto IL_1002;
					case 87:
						goto IL_1002;
					case 88:
						goto IL_041B;
					case 89:
						goto IL_0F8F;
					case 90:
						num2 = 39;
						continue;
					case 91:
						this.ᜀ(((field as Field).NextSibling.NextSibling as TextRange).CharacterFormat, this.ᜤ);
						num2 = 45;
						continue;
					case 92:
						goto IL_1002;
					case 93:
						if (this.ᜣ.Bookmarks[this.រ.ᜎ()] == null)
						{
							num2 = 126;
							continue;
						}
						goto IL_0682;
					case 94:
					{
						int num6;
						switch (num6)
						{
						case 0:
							field = this.ᜣ().AppendField(text2, FieldType.FieldPage);
							num2 = 75;
							continue;
						case 1:
							field = this.ᜣ().AppendField(text2, FieldType.FieldNumPages);
							num2 = 87;
							continue;
						case 2:
							this.ᜁ(text, text2);
							num2 = 133;
							continue;
						case 3:
							this.ᜂ(text, text2);
							num2 = 105;
							continue;
						case 4:
							field = this.ᜣ().AppendField(text2, FieldType.FieldNext);
							num2 = 68;
							continue;
						case 5:
							field = this.ᜣ().AppendField(text2, FieldType.FieldNextIf);
							num2 = 115;
							continue;
						case 6:
							field = this.ᜣ().AppendField(text2, FieldType.FieldPrintDate);
							num2 = 108;
							continue;
						case 7:
							field = this.ᜣ().AppendField(text2, FieldType.FieldCreateDate);
							num2 = 117;
							continue;
						case 8:
							field = this.ᜣ().AppendField(text2, FieldType.FieldAuthor);
							num2 = 38;
							continue;
						case 9:
							field = this.ᜣ().AppendField(text2, FieldType.FieldComments);
							num2 = 79;
							continue;
						case 10:
							field = this.ᜣ().AppendField(text2, FieldType.FieldKeyWord);
							num2 = 61;
							continue;
						case 11:
							field = this.ᜣ().AppendField(text2, FieldType.FieldAutoNum);
							num2 = 114;
							continue;
						case 12:
							field = this.ᜣ().AppendField(text2, FieldType.FieldNumWords);
							num2 = 28;
							continue;
						case 13:
							field = this.ᜣ().AppendField(text2, FieldType.FieldInfo);
							num2 = 10;
							continue;
						case 14:
							field = this.ᜣ().AppendField(text2, FieldType.FieldAutoText);
							num2 = 27;
							continue;
						case 15:
							field = this.ᜣ().AppendField(text2, FieldType.FieldSaveDate);
							num2 = 66;
							continue;
						case 16:
							field = this.ᜣ().AppendField(text2, FieldType.FieldIf);
							num2 = 92;
							continue;
						case 17:
							field = this.ᜣ().AppendField(text2, FieldType.FieldData);
							num2 = 57;
							continue;
						case 18:
						{
							string[] array = text.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
							Symbol symbol = null;
							num4 = 0;
							num3 = 1;
							num2 = 132;
							continue;
						}
						case 19:
							num2 = 76;
							continue;
						case 20:
							num2 = 131;
							continue;
						case 21:
							num2 = 43;
							continue;
						case 22:
						{
							string[] array2 = text.Split(new char[] { '"' }, StringSplitOptions.RemoveEmptyEntries);
							num2 = 120;
							continue;
						}
						default:
							num2 = 53;
							continue;
						}
						break;
					}
					case 95:
						goto IL_08DC;
					case 96:
						textFormField.TextRange.Text = text2;
						num2 = 97;
						continue;
					case 97:
						goto IL_0F1C;
					case 98:
					{
						DocPicture docPicture = this.ᜣ().AppendPicture(image);
						num2 = 49;
						continue;
					}
					case 99:
						goto IL_05A8;
					case 100:
						goto IL_1152;
					case 101:
					{
						Symbol symbol;
						if (symbol != null)
						{
							num2 = 83;
							continue;
						}
						goto IL_02BC;
					}
					case 102:
						if (this.រ.ᜍ[num5].Text != string.Empty)
						{
							num2 = 123;
							continue;
						}
						goto IL_0872;
					case 103:
						num2 = 56;
						continue;
					case 104:
					{
						string[] array;
						Symbol symbol;
						symbol.FontName = array[num4].Replace(ClipboardData.b("䥪", num), string.Empty);
						symbol.CharacterFormat.FontSize = float.Parse(array[num3], NumberStyles.Float);
						num2 = 71;
						continue;
					}
					case 105:
						goto IL_1002;
					case 106:
						goto IL_1002;
					case 107:
					{
						string[] array;
						if (!(array[num4] == ClipboardData.b("㝪Ṭ", num)))
						{
							goto IL_0F8F;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0EA7;
						default:
							if (false)
							{
							}
							num2 = 22;
							continue;
						}
						break;
					}
					case 108:
						goto IL_1002;
					case 109:
						(field as Field).Code = text;
						(field as Field).FormattingString = this.ᜃ(text, text3);
						num2 = 55;
						continue;
					case 110:
					{
						string text4;
						image = Image.FromFile(text4);
						num2 = 20;
						continue;
					}
					case 111:
						if (this.រ.ᜎ() != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0682;
					case 112:
						if (image != null)
						{
							num2 = 98;
							continue;
						}
						goto IL_1002;
					case 113:
					{
						string[] array2;
						if (!array2[1].Contains(ClipboardData.b("兪", num)))
						{
							num2 = 30;
							continue;
						}
						string text4 = array2[1];
						num2 = 99;
						continue;
					}
					case 114:
						goto IL_1002;
					case 115:
						goto IL_1002;
					case 116:
						(field as Field).ᜎ();
						num2 = 44;
						continue;
					case 117:
						goto IL_1002;
					case 118:
						num2 = 74;
						continue;
					case 119:
						if (((field as Field).NextSibling as FieldMark).Type == FieldMarkType.FieldSeparator)
						{
							num2 = 134;
							continue;
						}
						return;
					case 120:
					{
						string[] array2;
						if (array2.Length > 1)
						{
							num2 = 69;
							continue;
						}
						goto IL_1002;
					}
					case 121:
						num2 = 119;
						continue;
					case 122:
						goto IL_11FF;
					case 123:
						dropDownFormField.DropDownItems.Add(this.រ.ᜍ[num5].Text);
						num2 = 124;
						continue;
					case 124:
						goto IL_0872;
					case 125:
						if (field.Type != FieldType.FieldPage)
						{
							num2 = 37;
							continue;
						}
						goto IL_1152;
					case 126:
						checkBoxFormField = this.ᜣ().AppendCheckBox(this.រ.ᜎ(), false);
						num2 = 5;
						continue;
					case 127:
						goto IL_0E36;
					case 128:
						if (field.Type == FieldType.FieldNumPages)
						{
							num2 = 100;
							continue;
						}
						return;
					case 129:
						if ((field as Field).NextSibling.NextSibling.DocumentObjectType == DocumentObjectType.TextRange)
						{
							num2 = 91;
							continue;
						}
						return;
					case 130:
					{
						DocPicture docPicture;
						float num7 = this.ᜟ().PageSetup.ClientWidth / docPicture.Width * 100f;
						docPicture.WidthScale = num7;
						docPicture.HeightScale = num7;
						num2 = 85;
						continue;
					}
					case 131:
						if (this.ᜣ().ChildObjects.LastItem is BookmarkStart)
						{
							num2 = 23;
							continue;
						}
						goto IL_14C7;
					case 132:
						goto IL_11FF;
					case 133:
						goto IL_1002;
					case 134:
						num2 = 67;
						continue;
					}
					break;
					IL_02BC:
					num2 = 107;
					continue;
					IL_0344:
					num2 = 58;
					continue;
					IL_041B:
					dropDownFormField = null;
					num2 = 60;
					continue;
					IL_0477:
					this.រ.ᜂ(this.រ.ᜎ() + this.ឝ++.ToString());
					num2 = 16;
					continue;
					IL_0560:
					num5 = 0;
					num2 = 95;
					continue;
					IL_05A8:
					image = null;
					num2 = 0;
					continue;
					IL_0682:
					this.រ.ᜂ(this.រ.ᜎ() + this.ល++.ToString());
					checkBoxFormField = this.ᜣ().AppendCheckBox(this.រ.ᜎ(), false);
					num2 = 127;
					continue;
					IL_06E3:
					num2 = 78;
					continue;
					IL_0872:
					num5++;
					num2 = 42;
					continue;
					IL_08DC:
					num2 = 25;
					continue;
					IL_0962:
					num2 = 112;
					continue;
					IL_0C09:
					num4 += 2;
					num3 += 2;
					num2 = 122;
					continue;
					IL_0C26:
					checkBoxFormField = null;
					num2 = 111;
					continue;
					IL_0C74:
					TextRange textRange = this.ᜣ().AppendText(text2);
					this.ᜀ(textRange.CharacterFormat, this.ᜤ);
					num2 = 86;
					continue;
					IL_0D44:
					this.ᜀ(field.CharacterFormat, this.ᜤ);
					num2 = 125;
					continue;
					IL_0E36:
					this.ᜀ(checkBoxFormField.CharacterFormat, this.ᜤ);
					this.ᜀ(checkBoxFormField);
					this.ᜀ(checkBoxFormField);
					num2 = 106;
					continue;
					IL_0EA7:
					num2 = 102;
					continue;
					IL_0F1C:
					this.ᜀ(textFormField.TextRange.CharacterFormat, this.ᜤ);
					this.ᜀ(textFormField);
					this.ᜀ(textFormField);
					num2 = 12;
					continue;
					IL_0F55:
					num2 = 47;
					continue;
					IL_0F8F:
					num2 = 21;
					continue;
					IL_1002:
					num2 = 29;
					continue;
					IL_1152:
					num2 = 15;
					continue;
					IL_117F:
					this.រ.ᜂ(this.រ.ᜎ() + this.វ++.ToString());
					dropDownFormField = this.ᜣ().AppendDropDownFormField(this.រ.ᜎ());
					num2 = 33;
					continue;
					IL_11FF:
					num2 = 4;
					continue;
					IL_14C7:
					textFormField = null;
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x0600199B RID: 6555 RVA: 0x00191ECC File Offset: 0x00190ECC
	private string ᜃ(string A_0, string A_1)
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
		string text = string.Empty;
		text = A_0.Replace(A_1, string.Empty);
		return text.Trim();
	}

	// Token: 0x0600199C RID: 6556 RVA: 0x00191F20 File Offset: 0x00190F20
	private void ᜀ(DropDownFormField A_0)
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
		A_0.DefaultDropDownValue = this.រ.ᜐ;
	}

	// Token: 0x0600199D RID: 6557 RVA: 0x00191F6C File Offset: 0x00190F6C
	private void ᜀ(TextFormField A_0)
	{
		int num = 5;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0195;
			case 1:
				A_0.DefaultText = ((this.រ.ᜊ() != null) ? this.រ.ᜊ() : ClipboardData.b("楊潌济獐煒", num));
				num2 = 12;
				continue;
			case 2:
				if (this.រ.ᜋ() < ClipboardData.b("楊潌济獐煒", num).Length)
				{
					num2 = 5;
					continue;
				}
				goto IL_0107;
			case 3:
				num2 = 2;
				continue;
			case 4:
				if (this.រ.ᜋ() > 0)
				{
					num2 = 9;
					continue;
				}
				goto IL_0195;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E5;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 6:
				goto IL_0151;
			case 8:
				goto IL_01A0;
			case 9:
				A_0.MaximumLength = this.រ.ᜋ();
				num2 = 0;
				continue;
			case 10:
				goto IL_00E5;
			case 11:
				if (this.រ.ᜋ() != 0)
				{
					num2 = 10;
					continue;
				}
				goto IL_0107;
			case 12:
				goto IL_0151;
			}
			if (this.រ.ᜊ() == null)
			{
				num2 = 3;
				continue;
			}
			goto IL_0107;
			IL_00E5:
			A_0.DefaultText = string.Empty;
			if (true)
			{
			}
			num2 = 6;
			continue;
			IL_0107:
			num2 = 1;
			continue;
			IL_0151:
			num2 = 4;
			continue;
			IL_0195:
			num2 = 8;
		}
		IL_01A0:
		A_0.StringFormat = ((this.រ.ᜂ() != null) ? this.រ.ᜂ() : string.Empty);
	}

	// Token: 0x0600199E RID: 6558 RVA: 0x00192144 File Offset: 0x00191144
	private void ᜀ(CheckBoxFormField A_0)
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
		A_0.SizeType = this.រ.ᜀ();
		A_0.CheckBoxSize = this.រ.ᜃ();
		A_0.Checked = this.រ.ᜄ();
	}

	// Token: 0x0600199F RID: 6559 RVA: 0x001921B4 File Offset: 0x001911B4
	private void ᜀ(FormField A_0)
	{
		if (true)
		{
		}
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_0.Name = this.រ.ᜎ();
				num = 1;
				continue;
			case 1:
				goto IL_009A;
			case 2:
				if (this.ᜣ.Bookmarks[this.រ.ᜎ()] == null)
				{
					num = 0;
					continue;
				}
				goto IL_009A;
			case 3:
				num = 2;
				continue;
			}
			if (this.រ.ᜎ() != null)
			{
				num = 3;
				continue;
			}
			IL_009A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00B0;
			}
		}
		IL_00B0:
		if (false)
		{
		}
		A_0.Help = this.រ.ᜆ();
		A_0.StatusBarHelp = this.រ.ᜌ();
		A_0.MacroOnStart = this.រ.ᜍ();
		A_0.MacroOnEnd = this.រ.ᜈ();
		A_0.Enabled = this.រ.ᜁ();
		A_0.CalculateOnExit = this.រ.ᜅ();
	}

	// Token: 0x060019A0 RID: 6560 RVA: 0x001922E0 File Offset: 0x001912E0
	private void ᜂ(string A_0, string A_1)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		MergeField mergeField = this.ᜣ().AppendField(A_1, FieldType.FieldMergeField) as MergeField;
		mergeField.Text = A_1;
		mergeField.Code = A_0;
		mergeField.FormattingString = this.ᜃ(A_0, ClipboardData.b("㵯㝱♳ㅵ㵷㱹㕻㭽챿욁", num));
		this.ᜀ(mergeField.CharacterFormat, this.ᜤ);
	}

	// Token: 0x060019A1 RID: 6561 RVA: 0x00192374 File Offset: 0x00191374
	private void ᜁ(string A_0, string A_1)
	{
		int num = 18;
		switch (0)
		{
		default:
		{
			Hyperlink hyperlink;
			for (;;)
			{
				int num2 = A_0.IndexOf(ClipboardData.b("婷", num)) + 1;
				int num3 = A_0.LastIndexOf(ClipboardData.b("婷", num));
				string text = null;
				int num4 = 23;
				for (;;)
				{
					IDocumentObject documentObject;
					switch (num4)
					{
					case 0:
						documentObject = documentObject.NextSibling.NextSibling;
						num4 = 31;
						continue;
					case 1:
						if (documentObject.DocumentObjectType == DocumentObjectType.FieldMark)
						{
							num4 = 25;
							continue;
						}
						goto IL_020E;
					case 2:
					{
						TextRange textRange = documentObject as TextRange;
						this.ᜀ(textRange.CharacterFormat, this.ᜤ);
						num4 = 9;
						continue;
					}
					case 3:
						goto IL_0385;
					case 4:
						if (!text.StartsWith(ClipboardData.b("\u0f77൹\u0b7b", num)))
						{
							num4 = 13;
							continue;
						}
						goto IL_02E9;
					case 5:
						goto IL_02E9;
					case 6:
						if (!A_0.Substring(0, num2 + 1).Contains(ClipboardData.b("⑷ᙹ", num)))
						{
							num4 = 36;
							continue;
						}
						goto IL_0153;
					case 7:
						goto IL_04DA;
					case 8:
						if (this.ដ != null)
						{
							num4 = 15;
							continue;
						}
						goto IL_04DA;
					case 9:
						goto IL_029A;
					case 10:
						if ((documentObject.NextSibling as FieldMark).Type == FieldMarkType.FieldSeparator)
						{
							num4 = 0;
							continue;
						}
						goto IL_05C6;
					case 11:
						goto IL_04DA;
					case 12:
						num4 = 10;
						continue;
					case 13:
						num4 = 27;
						continue;
					case 14:
						num4 = 4;
						continue;
					case 15:
						hyperlink.PictureToDisplay = this.ដ;
						num4 = 11;
						continue;
					case 16:
						if ((documentObject as FieldMark).Type != FieldMarkType.FieldEnd)
						{
							num4 = 19;
							continue;
						}
						goto IL_05C6;
					case 17:
						goto IL_02E4;
					case 18:
						if (!text.StartsWith(ClipboardData.b("ၷ\u0e79ࡻ\u0e7d", num)))
						{
							num4 = 14;
							continue;
						}
						goto IL_02E9;
					case 19:
						goto IL_020E;
					case 20:
						goto IL_04DA;
					case 21:
						if (A_0.Substring(0, num2 + 1).Contains(ClipboardData.b("⑷ᕹ", num)))
						{
							num4 = 42;
							continue;
						}
						hyperlink.Type = HyperlinkType.FileLink;
						hyperlink.FilePath = text;
						num4 = 7;
						continue;
					case 22:
						num4 = 35;
						continue;
					case 23:
						if (num2 == 0)
						{
							num4 = 22;
							continue;
						}
						goto IL_01C2;
					case 24:
						if (documentObject.NextSibling != null)
						{
							num4 = 38;
							continue;
						}
						goto IL_05C6;
					case 25:
						num4 = 16;
						continue;
					case 26:
						if (text.StartsWith(ClipboardData.b("ၷ\u0e79ࡻ\u0e7d\uf37f", num)))
						{
							num4 = 5;
							continue;
						}
						num4 = 6;
						continue;
					case 27:
						if (!text.StartsWith(ClipboardData.b("ṷ\u0e79౻", num)))
						{
							num4 = 40;
							continue;
						}
						goto IL_02E9;
					case 28:
						goto IL_04DA;
					case 29:
						if (documentObject.NextSibling.DocumentObjectType == DocumentObjectType.FieldMark)
						{
							num4 = 12;
							continue;
						}
						goto IL_05C6;
					case 30:
						goto IL_0385;
					case 31:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03E0;
						default:
							if (false)
							{
							}
							goto IL_02C5;
						}
						break;
					case 32:
						goto IL_02C5;
					case 33:
						if (documentObject.DocumentObjectType == DocumentObjectType.TextRange)
						{
							num4 = 2;
							continue;
						}
						goto IL_029A;
					case 34:
						hyperlink.Type = HyperlinkType.EMailLink;
						hyperlink.Uri = text;
						num4 = 20;
						continue;
					case 35:
						if (num3 == -1)
						{
							num4 = 37;
							continue;
						}
						goto IL_01C2;
					case 36:
						num4 = 21;
						continue;
					case 37:
						text = A_0.Replace(ClipboardData.b("ぷ⍹ⱻ㭽퉿캁춃종쎇", num), string.Empty).Trim();
						num4 = 3;
						continue;
					case 38:
						num4 = 29;
						continue;
					case 39:
						if (text.StartsWith(ClipboardData.b("ᕷ᭹ᕻች\uf47f\ued81뺃", num)))
						{
							num4 = 34;
							continue;
						}
						num4 = 18;
						continue;
					case 40:
						goto IL_03E0;
					case 41:
						if (documentObject == null)
						{
							num4 = 17;
							continue;
						}
						num4 = 33;
						continue;
					case 42:
						goto IL_0153;
					}
					break;
					IL_0153:
					hyperlink.Type = HyperlinkType.Bookmark;
					hyperlink.BookmarkName = text;
					num4 = 28;
					continue;
					IL_01C2:
					text = A_0.Substring(num2, num3 - num2);
					num4 = 30;
					continue;
					IL_020E:
					documentObject = documentObject.NextSibling;
					num4 = 32;
					continue;
					IL_029A:
					num4 = 1;
					continue;
					IL_02C5:
					num4 = 41;
					continue;
					IL_02E9:
					hyperlink.Type = HyperlinkType.WebLink;
					hyperlink.Uri = text;
					num4 = 8;
					continue;
					IL_0385:
					IField field = this.ᜣ().AppendField(A_1, FieldType.FieldHyperlink);
					(field as Field).Code = A_0;
					hyperlink = new Hyperlink(field as Field);
					num4 = 39;
					continue;
					IL_03E0:
					num4 = 26;
					continue;
					IL_04DA:
					if (true)
					{
					}
					documentObject = hyperlink.Field;
					num4 = 24;
				}
			}
			IL_02E4:
			IL_05C6:
			this.ᜀ(hyperlink.Field.CharacterFormat, this.ᜤ);
			return;
		}
		}
	}

	// Token: 0x060019A2 RID: 6562 RVA: 0x00192960 File Offset: 0x00191960
	private void ᜇ(string A_0)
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
		byte[] array = this.ᜆ(A_0);
		this.\u173D = this.ᜣ().AppendPicture(array);
		this.ᜀ(this.\u173D, this.ᜦ);
		this.ឋ = false;
	}

	// Token: 0x060019A3 RID: 6563 RVA: 0x001929D0 File Offset: 0x001919D0
	private byte[] ᜆ(string A_0)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			byte[] array;
			for (;;)
			{
				A_0 = A_0.Replace(ClipboardData.b("罱", num), "");
				A_0 = A_0.Replace(ClipboardData.b("硱", num), "");
				A_0 = A_0.Replace(ClipboardData.b("剱", num), "");
				array = new byte[A_0.Length / 2];
				int num2 = 0;
				int num3 = 0;
				int num4 = 0;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						goto IL_00A1;
					case 1:
						goto IL_00A1;
					case 2:
						if (num2 >= A_0.Length / 2)
						{
							num4 = 3;
							continue;
						}
						goto IL_00EA;
					case 3:
						goto IL_00E8;
					}
					break;
					IL_00A1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_00EA:
						string text = A_0.Substring(num2 * 2, 2);
						int num5 = int.Parse(text, NumberStyles.HexNumber);
						array[num3++] = Convert.ToByte(num5);
						num2++;
						num4 = 1;
						break;
					}
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num4 = 2;
						break;
					}
				}
			}
			IL_00E8:
			this.ᜋ.ᜁ(false);
			return array;
		}
		}
	}

	// Token: 0x060019A4 RID: 6564 RVA: 0x00192B1C File Offset: 0x00191B1C
	private void ᜀ(IPicture A_0, sprᭊ.ᜁ A_1)
	{
		int num = 10;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_03B5;
			case 1:
				goto IL_0190;
			case 2:
				goto IL_0340;
			case 3:
				goto IL_02AD;
			case 4:
				A_0.Width = A_1.ᜁ;
				num = 31;
				continue;
			case 5:
				A_0.WidthScale = A_1.ᜃ;
				num = 1;
				continue;
			case 6:
				goto IL_0340;
			case 7:
				num = 20;
				continue;
			case 8:
				goto IL_00D6;
			case 9:
				if (A_1.ᜁ == 0f)
				{
					num = 22;
					continue;
				}
				goto IL_03B5;
			case 11:
				if (A_1.ᜅ > 0f)
				{
					num = 16;
					continue;
				}
				goto IL_0422;
			case 12:
				if (A_1.ᜀ > 0f)
				{
					num = 15;
					continue;
				}
				goto IL_038A;
			case 13:
				if (A_1.ᜂ > 0f)
				{
					num = 14;
					continue;
				}
				goto IL_0124;
			case 14:
				A_0.HeightScale = A_1.ᜂ;
				if (true)
				{
				}
				num = 21;
				continue;
			case 15:
				A_0.Height = A_1.ᜀ;
				num = 28;
				continue;
			case 16:
				A_0.HorizontalPosition = A_1.ᜅ;
				num = 3;
				continue;
			case 17:
				A_1.ᜀ = (float)A_1.ᜎ / 35.3f;
				num = 6;
				continue;
			case 18:
				if (A_1.ᜃ > 0f)
				{
					num = 5;
					continue;
				}
				goto IL_0190;
			case 19:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_024F;
				default:
					if (false)
					{
					}
					if (A_1.ᜀ == 0f)
					{
						num = 30;
						continue;
					}
					goto IL_0340;
				}
				break;
			case 20:
				if (A_1.ᜁ == 0f)
				{
					num = 24;
					continue;
				}
				goto IL_014C;
			case 21:
				goto IL_0124;
			case 22:
				A_1.ᜁ = (float)(A_1.ᜍ * 72 / 96);
				num = 0;
				continue;
			case 23:
				A_1 = this.ᜀ(A_1);
				num = 8;
				continue;
			case 24:
				A_1.ᜁ = (float)A_1.ᜍ / 35.3f;
				num = 27;
				continue;
			case 25:
				if (A_1.ᜀ == 0f)
				{
					num = 17;
					continue;
				}
				goto IL_0340;
			case 26:
				if (A_1.ᜁ > 0f)
				{
					num = 4;
					continue;
				}
				goto IL_00AE;
			case 27:
				goto IL_014C;
			case 28:
				goto IL_038A;
			case 29:
				if (this.ឋ)
				{
					num = 23;
					continue;
				}
				goto IL_00D6;
			case 30:
				A_1.ᜀ = (float)(A_1.ᜎ * 72 / 96);
				num = 2;
				continue;
			case 31:
				goto IL_00AE;
			}
			if (this.ឋ)
			{
				num = 7;
				continue;
			}
			goto IL_024F;
			IL_00AE:
			num = 13;
			continue;
			IL_00D6:
			num = 12;
			continue;
			IL_0124:
			num = 18;
			continue;
			IL_014C:
			num = 25;
			continue;
			IL_0190:
			HorizontalOrigin horizontalOrigin = A_1.ᜌ;
			A_0.HorizontalOrigin = A_1.ᜌ;
			VerticalOrigin verticalOrigin = A_1.ᜋ;
			A_0.VerticalOrigin = A_1.ᜋ;
			ShapeHorizontalAlignment shapeHorizontalAlignment = A_1.ᜄ;
			A_0.HorizontalAlignment = A_1.ᜄ;
			ShapeVerticalAlignment shapeVerticalAlignment = A_1.ᜊ;
			A_0.VerticalAlignment = A_1.ᜊ;
			TextWrappingStyle textWrappingStyle = A_1.ᜈ;
			A_0.TextWrappingStyle = A_1.ᜈ;
			TextWrappingType textWrappingType = A_1.ᜉ;
			A_0.TextWrappingType = A_1.ᜉ;
			A_0.VerticalPosition = A_1.ᜆ;
			num = 11;
			continue;
			IL_024F:
			num = 9;
			continue;
			IL_0340:
			num = 29;
			continue;
			IL_038A:
			num = 26;
			continue;
			IL_03B5:
			num = 19;
		}
		IL_02AD:
		IL_0422:
		A_0.IsUnderText = A_1.ᜇ;
		this.ឋ = false;
	}

	// Token: 0x060019A5 RID: 6565 RVA: 0x00192F60 File Offset: 0x00191F60
	private sprᭊ.ᜁ ᜀ(sprᭊ.ᜁ A_0)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008A;
				case 2:
					goto IL_0065;
				case 3:
					goto IL_007A;
				}
				if (this.ឋ)
				{
					num = 3;
					continue;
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
					num = 2;
					continue;
				}
				IL_0065:
				num = 0;
			}
			IL_007A:
			int num2 = 16910;
			goto IL_0091;
			IL_008A:
			num2 = 12689;
			IL_0091:
			int num3 = num2;
			float num4 = A_0.ᜁ * A_0.ᜃ / 100f;
			float num5 = A_0.ᜀ * A_0.ᜂ / 100f;
			float num6 = 914400f * num4 / 72f;
			A_0.ᜃ = num6 / (float)num3 * 100f / A_0.ᜁ;
			float num7 = 914400f * num5 / 72f;
			A_0.ᜂ = num7 / (float)num3 * 100f / A_0.ᜀ;
			return A_0;
		}
		}
	}

	// Token: 0x060019A6 RID: 6566 RVA: 0x00193074 File Offset: 0x00192074
	private void ᜀ(ParagraphFormat A_0, ParagraphFormat A_1)
	{
		int num = 92;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0498;
			case 1:
				goto IL_05F5;
			case 2:
				if (A_0.HasValue(56))
				{
					num = 65;
					continue;
				}
				goto IL_0854;
			case 3:
				num = 88;
				continue;
			case 4:
				A_1.IsColumnBreakAfter = true;
				num = 0;
				continue;
			case 5:
				num = 84;
				continue;
			case 6:
				if (A_0.HasValue(2))
				{
					num = 72;
					continue;
				}
				goto IL_054A;
			case 7:
				if (A_0.HasValue(22))
				{
					num = 60;
					continue;
				}
				goto IL_0498;
			case 8:
				if (A_0.HasValue(21))
				{
					num = 25;
					continue;
				}
				goto IL_09B9;
			case 9:
				A_1.HorizontalAlignment = A_0.HorizontalAlignment;
				num = 79;
				continue;
			case 10:
				return;
			case 11:
				if (A_0.PageBreakAfter)
				{
					num = 91;
					continue;
				}
				goto IL_075A;
			case 12:
				A_1.WrapFrameAround = true;
				num = 54;
				continue;
			case 13:
				if (A_0.HasValue(33))
				{
					num = 81;
					continue;
				}
				goto IL_03CD;
			case 14:
				num = 50;
				continue;
			case 15:
				if (A_0.HasValue(31))
				{
					num = 95;
					continue;
				}
				goto IL_081B;
			case 16:
				goto IL_021B;
			case 17:
				goto IL_06FA;
			case 18:
				A_1.FirstLineIndent = A_0.FirstLineIndent;
				num = 82;
				continue;
			case 19:
				if (A_0.HasValue(32))
				{
					num = 42;
					continue;
				}
				goto IL_0962;
			case 20:
				goto IL_054A;
			case 21:
				if (A_0.IsColumnBreakAfter)
				{
					num = 4;
					continue;
				}
				goto IL_0498;
			case 22:
				if (A_0.HasValue(54))
				{
					num = 90;
					continue;
				}
				goto IL_061D;
			case 23:
				num = 86;
				continue;
			case 24:
				goto IL_03CD;
			case 25:
				A_1.BackColor = A_0.BackColor;
				num = 93;
				continue;
			case 26:
				if (!A_0.HasValue(5))
				{
					goto IL_04E3;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_08A7;
				default:
					if (false)
					{
					}
					num = 18;
					continue;
				}
				break;
			case 27:
				A_1.RightIndent = A_0.RightIndent;
				num = 98;
				continue;
			case 28:
				num = 11;
				continue;
			case 29:
				return;
			case 30:
				if (A_0.OutlineLevel != OutlineLevel.Body)
				{
					num = 75;
					continue;
				}
				goto IL_0854;
			case 31:
				goto IL_0243;
			case 32:
				if (this.\u1777)
				{
					num = 68;
					continue;
				}
				goto IL_02A8;
			case 33:
				goto IL_06AF;
			case 34:
				if (A_0.HasValue(9))
				{
					num = 35;
					continue;
				}
				goto IL_0243;
			case 35:
				A_1.AfterSpacing = A_0.AfterSpacing;
				num = 31;
				continue;
			case 36:
				A_1.IsWidowControl = true;
				if (true)
				{
				}
				num = 67;
				continue;
			case 37:
				A_1.IsContextualSpacing = true;
				num = 89;
				continue;
			case 38:
				num = 62;
				continue;
			case 39:
				A_1.TextureStyle = A_0.TextureStyle;
				num = 10;
				continue;
			case 40:
				A_1.LeftIndentBi = A_0.LeftIndentBi;
				A_1.RightIndentBi = A_0.RightIndentBi;
				num = 17;
				continue;
			case 41:
				goto IL_075A;
			case 42:
				A_1.ForeColor = A_0.ForeColor;
				num = 56;
				continue;
			case 43:
				A_1.IsSpacingAfterAuto = true;
				num = 16;
				continue;
			case 44:
				if (A_0.HasValue(8))
				{
					num = 49;
					continue;
				}
				goto IL_08A9;
			case 45:
				goto IL_08A7;
			case 46:
				goto IL_0913;
			case 47:
				goto IL_061D;
			case 48:
				if (A_0.IsSpacingAfterAuto)
				{
					num = 43;
					continue;
				}
				goto IL_021B;
			case 49:
				A_1.BeforeSpacing = A_0.BeforeSpacing;
				num = 76;
				continue;
			case 50:
				if (A_0.IsWidowControl)
				{
					num = 36;
					continue;
				}
				goto IL_0689;
			case 51:
				if (A_0.HasValue(13))
				{
					num = 28;
					continue;
				}
				goto IL_075A;
			case 52:
				goto IL_081B;
			case 53:
				if (A_1.IsBidi)
				{
					num = 40;
					continue;
				}
				goto IL_06FA;
			case 54:
				goto IL_0303;
			case 55:
				if (A_0.IsSpacingBeforeAuto)
				{
					num = 85;
					continue;
				}
				goto IL_061D;
			case 56:
				goto IL_0962;
			case 57:
				if (A_0.IsBidi)
				{
					num = 83;
					continue;
				}
				goto IL_081B;
			case 58:
				A_1.FirstLineIndentBi = A_0.FirstLineIndentBi;
				num = 33;
				continue;
			case 59:
				A_1.Keep = true;
				num = 1;
				continue;
			case 60:
				num = 21;
				continue;
			case 61:
				if (A_0.HasValue(33))
				{
					num = 39;
					continue;
				}
				return;
			case 62:
				if (A_0.PageBreakBefore)
				{
					num = 71;
					continue;
				}
				goto IL_01B5;
			case 63:
				if (A_0.HasValue(3))
				{
					num = 27;
					continue;
				}
				goto IL_07BF;
			case 64:
				if (A_0.HasValue(70))
				{
					num = 58;
					continue;
				}
				goto IL_06AF;
			case 65:
				num = 30;
				continue;
			case 66:
				if (A_0.HasValue(0))
				{
					num = 9;
					continue;
				}
				goto IL_041B;
			case 67:
				goto IL_0689;
			case 68:
				A_1.LineSpacing = A_0.LineSpacing;
				A_1.LineSpacingRule = A_0.LineSpacingRule;
				num = 70;
				continue;
			case 69:
				A_1.KeepFollow = true;
				num = 46;
				continue;
			case 70:
				goto IL_02A8;
			case 71:
				A_1.PageBreakBefore = true;
				num = 87;
				continue;
			case 72:
				A_1.LeftIndent = A_0.LeftIndent;
				num = 20;
				continue;
			case 73:
				if (A_0.HasValue(55))
				{
					num = 74;
					continue;
				}
				goto IL_021B;
			case 74:
				num = 48;
				continue;
			case 75:
				A_1.OutlineLevel = A_0.OutlineLevel;
				num = 45;
				continue;
			case 76:
				goto IL_08A9;
			case 77:
				if (A_0.WrapFrameAround)
				{
					num = 12;
					continue;
				}
				goto IL_0303;
			case 78:
				if (A_0.HasValue(12))
				{
					num = 38;
					continue;
				}
				goto IL_01B5;
			case 79:
				goto IL_041B;
			case 80:
				if (A_0.HasValue(6))
				{
					num = 5;
					continue;
				}
				goto IL_05F5;
			case 81:
				A_1.TextureStyle = A_0.TextureStyle;
				num = 24;
				continue;
			case 82:
				goto IL_04E3;
			case 83:
				A_1.IsBidi = true;
				num = 52;
				continue;
			case 84:
				if (A_0.Keep)
				{
					num = 59;
					continue;
				}
				goto IL_05F5;
			case 85:
				A_1.IsSpacingBeforeAuto = true;
				num = 47;
				continue;
			case 86:
				if (A_0.IsContextualSpacing)
				{
					num = 37;
					continue;
				}
				goto IL_038A;
			case 87:
				goto IL_01B5;
			case 88:
				if (A_0.KeepFollow)
				{
					num = 69;
					continue;
				}
				goto IL_0913;
			case 89:
				goto IL_038A;
			case 90:
				num = 55;
				continue;
			case 91:
				A_1.PageBreakAfter = true;
				num = 41;
				continue;
			case 93:
				goto IL_09B9;
			case 94:
				if (A_0.HasValue(71))
				{
					num = 23;
					continue;
				}
				goto IL_038A;
			case 95:
				num = 57;
				continue;
			case 96:
				if (A_0.HasValue(10))
				{
					num = 3;
					continue;
				}
				goto IL_0913;
			case 97:
				if (A_0.HasValue(11))
				{
					num = 14;
					continue;
				}
				goto IL_0689;
			case 98:
				goto IL_07BF;
			}
			if (A_0 == null)
			{
				num = 29;
				continue;
			}
			num = 8;
			continue;
			IL_01B5:
			num = 63;
			continue;
			IL_021B:
			num = 22;
			continue;
			IL_0243:
			num = 15;
			continue;
			IL_02A8:
			num = 2;
			continue;
			IL_0303:
			num = 61;
			continue;
			IL_038A:
			num = 26;
			continue;
			IL_03CD:
			num = 97;
			continue;
			IL_041B:
			num = 80;
			continue;
			IL_0498:
			num = 94;
			continue;
			IL_04E3:
			num = 64;
			continue;
			IL_054A:
			A_1.FirstLineIndent = A_0.FirstLineIndent;
			num = 32;
			continue;
			IL_05F5:
			num = 96;
			continue;
			IL_061D:
			num = 13;
			continue;
			IL_0689:
			num = 77;
			continue;
			IL_06AF:
			num = 19;
			continue;
			IL_06FA:
			num = 73;
			continue;
			IL_075A:
			num = 78;
			continue;
			IL_07BF:
			num = 53;
			continue;
			IL_081B:
			A_1.Borders.ImportContainer(A_0.Borders);
			num = 7;
			continue;
			IL_0854:
			num = 51;
			continue;
			IL_08A7:
			goto IL_0854;
			IL_08A9:
			num = 34;
			continue;
			IL_0913:
			num = 6;
			continue;
			IL_0962:
			num = 66;
			continue;
			IL_09B9:
			num = 44;
		}
	}

	// Token: 0x060019A7 RID: 6567 RVA: 0x00193A88 File Offset: 0x00192A88
	private void ᜋ(string A_0, string A_1, string A_2)
	{
		int num = 4;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				if (true)
				{
				}
				int num3;
				if (spr᧓.\u1735.TryGetValue(A_1, out num3))
				{
					num2 = 12;
					continue;
				}
				goto IL_039C;
			}
			case 1:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_0333;
				case 1:
					goto IL_012F;
				case 2:
					goto IL_006A;
				case 3:
					goto IL_0312;
				case 4:
					goto IL_00F4;
				case 5:
					goto IL_01B2;
				case 6:
					goto IL_0150;
				case 7:
					goto IL_01D3;
				default:
					num2 = 9;
					continue;
				}
				break;
			}
			case 2:
				if (A_1 != null)
				{
					num2 = 13;
					continue;
				}
				goto IL_039C;
			case 3:
				goto IL_0171;
			case 4:
			{
				RtfTableType rtfTableType;
				switch (rtfTableType)
				{
				case RtfTableType.FontTable:
					goto IL_0120;
				case RtfTableType.ListTable:
				case RtfTableType.ListOverrideTable:
					goto IL_023D;
				case RtfTableType.ColorTable:
					goto IL_00E5;
				case RtfTableType.StyleSheet:
					goto IL_01A8;
				default:
					num2 = 5;
					continue;
				}
				break;
			}
			case 5:
				return;
			case 6:
			{
				RtfTableType rtfTableType = this.ᜥ();
				num2 = 4;
				continue;
			}
			case 7:
				if (spr᧓.\u1735 == null)
				{
					num2 = 10;
					continue;
				}
				goto IL_0171;
			case 8:
				goto IL_0397;
			case 9:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_023D;
				default:
					if (false)
					{
					}
					num2 = 8;
					continue;
				}
				break;
			case 10:
				spr᧓.\u1735 = new Dictionary<string, int>(8)
				{
					{
						ClipboardData.b("౩\u036bmѯٱᙳ\u1a75", num),
						0
					},
					{
						ClipboardData.b("ᥩᡫ\u176dᱯ\u1771ݳṵᵷόࡻ", num),
						1
					},
					{
						ClipboardData.b("٩իᵭѯٱᕳᑵᑷό", num),
						2
					},
					{
						ClipboardData.b("٩իᵭѯᵱɳ፵\u0a77ࡹᕻ\u1a7d\ue57f\uf681\ue583\ue485\ue487\uef89", num),
						3
					},
					{
						ClipboardData.b("३\u036bɭὯqsᑵᑷ", num),
						4
					},
					{
						ClipboardData.b("\u0369ɫ\u086dὯ", num),
						5
					},
					{
						ClipboardData.b("ὩὫ୭ɯɱٳ\u1975ࡷॹ", num),
						6
					},
					{
						ClipboardData.b("\u0e69५\u086dᙯ", num),
						7
					}
				};
				num2 = 3;
				continue;
			case 12:
				num2 = 1;
				continue;
			case 13:
				num2 = 7;
				continue;
			}
			if (this.ᜥ() != RtfTableType.None)
			{
				num2 = 6;
				continue;
			}
			num2 = 2;
			continue;
			IL_0171:
			num2 = 0;
		}
		IL_006A:
		this.ᜀ(RtfTableType.ListTable);
		this.ᜨ.Push(ClipboardData.b("ᅩ", num));
		return;
		IL_00E5:
		this.ᜆ(this.ᜍ, A_1, A_2);
		return;
		IL_00F4:
		this.ᜀ(RtfTableType.ColorTable);
		this.ᜱ = new sprḬ();
		this.ᜨ.Push(ClipboardData.b("ᅩ", num));
		return;
		IL_0120:
		this.ᜇ(this.ᜍ, A_1, A_2);
		return;
		IL_012F:
		this.ᜀ(RtfTableType.StyleSheet);
		this.ᜨ.Push(ClipboardData.b("ᅩ", num));
		return;
		IL_0150:
		this.ᝥ = true;
		this.ᜨ.Push(ClipboardData.b("ᅩ", num));
		return;
		IL_01A8:
		this.ᜅ(A_0, A_1, A_2);
		return;
		IL_01B2:
		this.ᝂ = true;
		this.ᜨ.Push(ClipboardData.b("ᅩ", num));
		return;
		IL_01D3:
		this.\u1719 = int.Parse(A_2);
		return;
		IL_023D:
		this.ᜊ(this.ᜍ, A_1, A_2);
		return;
		IL_0312:
		this.ᜀ(RtfTableType.ListOverrideTable);
		this.ᜨ.Push(ClipboardData.b("ᅩ", num));
		return;
		IL_0333:
		this.ᜯ = new spr\u2165();
		this.ᜀ(RtfTableType.FontTable);
		this.ᜨ.Push(ClipboardData.b("ᅩ", num));
		return;
		IL_0397:
		IL_039C:
		this.ᜅ(A_0, A_1, A_2);
	}

	// Token: 0x060019A8 RID: 6568 RVA: 0x00193E3C File Offset: 0x00192E3C
	private void ᜋ()
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			List<string> list;
			StringBuilder stringBuilder;
			for (;;)
			{
				if (true)
				{
				}
				list = (List<string>)this.ᜦ()[ClipboardData.b("ᱯ\u1771ɳ፵ᑷ\u0e79\u197bٽ\uf47f", num)];
				int num2 = 12;
				for (;;)
				{
					bool flag;
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_027D;
					case 1:
						goto IL_01B5;
					case 2:
						num2 = 10;
						continue;
					case 3:
						if (stringBuilder.Length > 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_0115;
					case 4:
						if (flag)
						{
							num2 = 16;
							continue;
						}
						this.\u1719().NumberPrefix = stringBuilder.ToString();
						num2 = 20;
						continue;
					case 5:
						goto IL_00F0;
					case 6:
						num2 = 4;
						continue;
					case 7:
						this.\u1719().NumberPrefix = stringBuilder.ToString();
						stringBuilder.Length = 0;
						num2 = 14;
						continue;
					case 8:
					{
						if (num3 >= list.Count)
						{
							num2 = 2;
							continue;
						}
						int num4 = int.Parse(list[num3]);
						num2 = 23;
						continue;
					}
					case 9:
						goto IL_00F0;
					case 10:
						if (stringBuilder.Length > 0)
						{
							num2 = 6;
							continue;
						}
						return;
					case 11:
						goto IL_01B5;
					case 12:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B5;
						default:
							if (false)
							{
							}
							if (list.Count > 0)
							{
								num2 = 18;
								continue;
							}
							return;
						}
						break;
					case 13:
						goto IL_01B0;
					case 14:
						goto IL_0115;
					case 15:
						if (this.\u1719().PatternType == ListPatternType.Bullet)
						{
							num2 = 24;
							continue;
						}
						stringBuilder = new StringBuilder();
						flag = false;
						num2 = 19;
						continue;
					case 16:
						goto IL_0184;
					case 17:
						stringBuilder.Append(list[1]);
						num2 = 0;
						continue;
					case 18:
						num2 = 15;
						continue;
					case 19:
						if (list[1].Length > 0)
						{
							num2 = 17;
							continue;
						}
						goto IL_027D;
					case 20:
						return;
					case 21:
						if (list[1].Length > 0)
						{
							num2 = 13;
							continue;
						}
						return;
					case 22:
						num2 = 3;
						continue;
					case 23:
					{
						int num4;
						if (num4 == this.\u1719().LevelNumber)
						{
							num2 = 22;
							continue;
						}
						stringBuilder.Append(list[num3]);
						num2 = 9;
						continue;
					}
					case 24:
						num2 = 21;
						continue;
					}
					break;
					IL_00F0:
					stringBuilder.Append(list[num3 + 1]);
					num3 += 2;
					num2 = 11;
					continue;
					IL_0115:
					flag = true;
					num2 = 5;
					continue;
					IL_01B5:
					num2 = 8;
					continue;
					IL_027D:
					num3 = 2;
					num2 = 1;
				}
			}
			IL_0184:
			this.\u1719().NumberSufix = stringBuilder.ToString();
			return;
			IL_01B0:
			this.\u1719().BulletCharacter = list[1];
			return;
		}
		}
	}

	// Token: 0x060019A9 RID: 6569 RVA: 0x001941A0 File Offset: 0x001931A0
	private void ᜊ(string A_0, string A_1, string A_2)
	{
		int num = 0;
		switch (0)
		{
		default:
		{
			int num4;
			float num8;
			for (;;)
			{
				int num2 = 18;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0482;
					case 1:
					{
						int num3;
						switch (num3)
						{
						case 0:
							goto IL_03F4;
						case 1:
							goto IL_0506;
						case 2:
							return;
						case 3:
							goto IL_0513;
						default:
							num2 = 3;
							continue;
						}
						break;
					}
					case 2:
						if (A_1 != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0BCD;
					case 3:
						return;
					case 4:
						num2 = 25;
						continue;
					case 5:
						if (spr᧓.\u1736 == null)
						{
							num2 = 16;
							continue;
						}
						goto IL_06C7;
					case 6:
						goto IL_04EF;
					case 7:
						goto IL_081C;
					case 8:
						num2 = 29;
						continue;
					case 9:
						if (!this.ᝈ.ContainsKey(A_0))
						{
							num2 = 43;
							continue;
						}
						goto IL_0BBA;
					case 10:
						if (A_2 == ClipboardData.b("坥", num))
						{
							num2 = 34;
							continue;
						}
						return;
					case 11:
					{
						if (num4 == 23)
						{
							num2 = 0;
							continue;
						}
						this.ᜨ().ListType = ListType.Numbered;
						int num5 = num4;
						num2 = 35;
						continue;
					}
					case 12:
					{
						List<string> list;
						Match match;
						list.Add(match.Groups[1].Value);
						list.Add(match.Groups[2].Value);
						num2 = 45;
						continue;
					}
					case 13:
						goto IL_06C7;
					case 14:
						num2 = 5;
						continue;
					case 15:
					{
						Match match;
						if (match.Success)
						{
							num2 = 12;
							continue;
						}
						goto IL_077E;
					}
					case 16:
						spr᧓.\u1736 = new Dictionary<string, int>(24)
						{
							{
								ClipboardData.b("\u0a65ŧᥩᡫ", num),
								0
							},
							{
								ClipboardData.b("\u0a65᭧", num),
								1
							},
							{
								ClipboardData.b("\u0a65ŧᥩᡫɭᕯѱᅳ\u1a75", num),
								2
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭᙯᵱᡳ\u1a75\u1777൹", num),
								3
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭ\u036fٱᕳѵ౷᭹ࡻ", num),
								4
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭṯᑱ\u1773ᡵ", num),
								5
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭṯᑱ\u1773", num),
								6
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭ\u1a6fᅱ", num),
								7
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭṯᵱٳ፵୷\u0e79ᵻ౽\uf47f", num),
								8
							},
							{
								ClipboardData.b("\u0a65ŧѩ", num),
								9
							},
							{
								ClipboardData.b("\u0a65ŧ", num),
								10
							},
							{
								ClipboardData.b("eŧ", num),
								11
							},
							{
								ClipboardData.b("eŧ䝩", num),
								12
							},
							{
								ClipboardData.b("\u0a65ŧᥩᡫݭᑯ影", num),
								13
							},
							{
								ClipboardData.b("\u0a65ŧᥩᡫݭᑯ", num),
								14
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭὯṱ\u1073", num),
								15
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭ\u036fɱᕳᕵᵷ", num),
								16
							},
							{
								ClipboardData.b("ብ\u1067", num),
								17
							},
							{
								ClipboardData.b("ݥ\u0e67", num),
								18
							},
							{
								ClipboardData.b("፥", num),
								19
							},
							{
								ClipboardData.b("፥䕧", num),
								20
							},
							{
								ClipboardData.b("\u0a65൧ᱩ५ɭѯ\u1771\u0c73ɵ", num),
								21
							},
							{
								ClipboardData.b("\u0a65ŧᥩᡫᵭ\u196fάѳ\u1a75ᵷ", num),
								22
							},
							{
								ClipboardData.b("\u0a65ŧᥩᡫ٭९\u1071ٳήᱷ", num),
								23
							}
						};
						num2 = 13;
						continue;
					case 17:
						if (num4 == 1)
						{
							num2 = 23;
							continue;
						}
						num2 = 33;
						continue;
					case 18:
						if (this.ᝠ)
						{
							num2 = 8;
							continue;
						}
						goto IL_077E;
					case 19:
						if (this.ថ)
						{
							num2 = 6;
							continue;
						}
						return;
					case 20:
					{
						int num6;
						if (spr᧓.\u1736.TryGetValue(A_1, out num6))
						{
							num2 = 46;
							continue;
						}
						goto IL_0BCD;
					}
					case 21:
						goto IL_0841;
					case 22:
					{
						int num7;
						switch (num7)
						{
						case 0:
							goto IL_0582;
						case 1:
							goto IL_0520;
						case 2:
							goto IL_0BAD;
						default:
							if (true)
							{
							}
							num2 = 36;
							continue;
						}
						break;
					}
					case 23:
						goto IL_0B9A;
					case 24:
						if (this.ᜥ() == RtfTableType.ListOverrideTable)
						{
							num2 = 30;
							continue;
						}
						return;
					case 25:
						goto IL_059B;
					case 26:
					{
						int num6;
						switch (num6)
						{
						case 0:
							goto IL_039C;
						case 1:
							num2 = 42;
							continue;
						case 2:
							goto IL_0129;
						case 3:
						{
							int num3 = Convert.ToInt32(A_2);
							num2 = 1;
							continue;
						}
						case 4:
							goto IL_04F4;
						case 5:
						case 6:
							num4 = Convert.ToInt32(A_2);
							num2 = 11;
							continue;
						case 7:
						{
							int num7 = Convert.ToInt32(A_2);
							num2 = 22;
							continue;
						}
						case 8:
							num4 = Convert.ToInt32(A_2);
							num2 = 17;
							continue;
						case 9:
						case 10:
							goto IL_0AA5;
						case 11:
							goto IL_043F;
						case 12:
							goto IL_0C2E;
						case 13:
						case 14:
							num2 = 37;
							continue;
						case 15:
							goto IL_0776;
						case 16:
							num8 = this.ᜂ(A_2);
							num2 = 19;
							continue;
						case 17:
							goto IL_0846;
						case 18:
						{
							Dictionary<string, spr\u2165>.Enumerator enumerator = this.\u171B.GetEnumerator();
							num2 = 7;
							continue;
						}
						case 19:
							goto IL_0401;
						case 20:
							goto IL_01F0;
						case 21:
							goto IL_0859;
						case 22:
							num2 = 10;
							continue;
						case 23:
							goto IL_0341;
						default:
							num2 = 39;
							continue;
						}
						break;
					}
					case 27:
						goto IL_0BE2;
					case 28:
						goto IL_0BCD;
					case 29:
						if (A_0.Length > 0)
						{
							num2 = 31;
							continue;
						}
						goto IL_077E;
					case 30:
					{
						this.ᝇ = -1;
						Dictionary<string, ListStyle>.Enumerator enumerator2 = this.ᝈ.GetEnumerator();
						num2 = 21;
						continue;
					}
					case 31:
						num2 = 41;
						continue;
					case 32:
					{
						List<string> list = (List<string>)this.ᜦ()[ClipboardData.b("\u0a65൧ᱩ५ɭѯ\u1771\u0c73ɵ", num)];
						Match match = sprᭊ.ᜊ.Match(A_0);
						num2 = 15;
						continue;
					}
					case 33:
						if (num4 == 0)
						{
							num2 = 40;
							continue;
						}
						return;
					case 34:
						goto IL_0752;
					case 35:
					{
						int num5;
						switch (num5)
						{
						case 0:
							goto IL_0432;
						case 1:
							goto IL_0425;
						case 2:
							goto IL_07F6;
						case 3:
							goto IL_034E;
						case 4:
							goto IL_06BA;
						default:
							num2 = 4;
							continue;
						}
						break;
					}
					case 36:
						return;
					case 37:
						if (this.ᜥ() == RtfTableType.ListTable)
						{
							num2 = 38;
							continue;
						}
						num2 = 24;
						continue;
					case 38:
						num2 = 9;
						continue;
					case 39:
						num2 = 28;
						continue;
					case 40:
						goto IL_0232;
					case 41:
						if (A_0[0] == '\'')
						{
							num2 = 32;
							continue;
						}
						goto IL_077E;
					case 42:
						if (this.ᜥ() == RtfTableType.ListOverrideTable)
						{
							num2 = 44;
							continue;
						}
						return;
					case 43:
						goto IL_01EB;
					case 44:
						goto IL_07C8;
					case 45:
						goto IL_077E;
					case 46:
						num2 = 26;
						continue;
					}
					break;
					IL_06C7:
					num2 = 20;
					continue;
					IL_077E:
					num2 = 2;
					continue;
					IL_0BCD:
					this.ᜅ(A_0, A_1, A_2);
					num2 = 27;
				}
			}
			IL_0129:
			this.ᜊ();
			return;
			IL_01EB:
			this.ᝈ.Add(A_0, this.ᜨ());
			return;
			IL_01F0:
			num4 = 65536 - Convert.ToInt32(A_2);
			char c = (char)num4;
			this.\u1719().BulletCharacter = c.ToString();
			return;
			IL_0232:
			this.\u1719().NoRestartByHigher = false;
			return;
			IL_0341:
			this.ᜨ().IsHybrid = true;
			return;
			IL_034E:
			this.\u1719().PatternType = ListPatternType.UpLetter;
			return;
			IL_039C:
			this.ᜀ(new ListStyle(this.ᜣ));
			string text = Guid.NewGuid().ToString();
			string text2 = ClipboardData.b("⩥ŧᥩᡫ㵭ѯୱᡳ፵", num) + text;
			this.ᝋ = text2;
			this.ᜨ().Name = text2;
			this.ᝇ = -1;
			return;
			IL_03F4:
			this.\u1719().FollowCharacter = FollowCharacterType.Tab;
			return;
			IL_0401:
			num4 = 65536 + Convert.ToInt32(A_2);
			c = (char)num4;
			this.\u1719().BulletCharacter = c.ToString();
			return;
			IL_0425:
			this.\u1719().PatternType = ListPatternType.UpRoman;
			return;
			IL_0432:
			this.\u1719().PatternType = ListPatternType.Arabic;
			return;
			IL_043F:
			float num9 = this.ᜂ(A_2);
			this.\u1719().ParagraphFormat.FirstLineIndent = num9;
			return;
			IL_0482:
			this.\u1719().PatternType = ListPatternType.Bullet;
			return;
			IL_04EF:
			this.\u1719().TabSpaceAfter = num8;
			return;
			IL_04F4:
			this.\u1719().StartAt = Convert.ToInt32(A_2);
			return;
			IL_0506:
			this.\u1719().FollowCharacter = FollowCharacterType.Space;
			return;
			IL_0513:
			this.\u1719().FollowCharacter = FollowCharacterType.Nothing;
			return;
			IL_0520:
			this.\u1719().NumberAlignment = ListNumberAlignment.Center;
			return;
			IL_0582:
			this.\u1719().NumberAlignment = ListNumberAlignment.Left;
			return;
			IL_059B:
			this.\u1719().PatternType = ListPatternType.Arabic;
			return;
			IL_06BA:
			this.\u1719().PatternType = ListPatternType.LowLetter;
			return;
			IL_0752:
			this.ᜨ().IsSimple = true;
			return;
			IL_0776:
			this.ថ = true;
			return;
			IL_07C8:
			this.ᝉ.Add(A_0, this.ᜨ().Name);
			return;
			IL_07F6:
			this.\u1719().PatternType = ListPatternType.LowRoman;
			return;
			IL_081C:
			try
			{
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						KeyValuePair<string, spr\u2165> keyValuePair;
						this.ᜁ(keyValuePair.Value);
						this.\u1719().CharacterFormat.FontName = this.\u171E().ᜃ();
						num2 = 6;
						continue;
					}
					case 2:
						goto IL_032E;
					case 3:
					{
						string[] array;
						if (array[1] == A_2)
						{
							num2 = 0;
							continue;
						}
						break;
					}
					case 4:
						num2 = 2;
						continue;
					case 5:
					{
						Dictionary<string, spr\u2165>.Enumerator enumerator;
						if (!enumerator.MoveNext())
						{
							num2 = 4;
							continue;
						}
						KeyValuePair<string, spr\u2165> keyValuePair = enumerator.Current;
						string key = keyValuePair.Key;
						string[] array = this.ᜁ(key);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_032E;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					}
					IL_02FF:
					num2 = 5;
					continue;
					goto IL_02FF;
				}
				IL_032E:
				return;
			}
			finally
			{
				Dictionary<string, spr\u2165>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			goto IL_0341;
			IL_0841:
			try
			{
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						Dictionary<string, ListStyle>.Enumerator enumerator2;
						if (!enumerator2.MoveNext())
						{
							num2 = 6;
							continue;
						}
						KeyValuePair<string, ListStyle> keyValuePair2 = enumerator2.Current;
						num2 = 4;
						continue;
					}
					case 1:
					{
						text2 = ClipboardData.b("⩥\u0e67թ㽫\u1a6d९ṱᅳ⥵", num) + Guid.NewGuid().ToString();
						KeyValuePair<string, ListStyle> keyValuePair2;
						this.ᜀ(this.ᜣ.AddListStyle(keyValuePair2.Value.ListType, text2));
						this.ᜀ(keyValuePair2.Value, this.ᜨ());
						this.ᜨ().Name = text2;
						num2 = 3;
						continue;
					}
					case 4:
					{
						KeyValuePair<string, ListStyle> keyValuePair2;
						if (keyValuePair2.Key == A_0)
						{
							num2 = 1;
							continue;
						}
						break;
					}
					case 5:
						goto IL_06A7;
					case 6:
						num2 = 5;
						continue;
					}
					IL_0675:
					num2 = 0;
					continue;
					goto IL_0675;
				}
				IL_06A7:
				return;
			}
			finally
			{
				Dictionary<string, ListStyle>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			goto IL_06BA;
			IL_0846:
			this.\u1719().TabSpaceAfter = this.ᜂ(A_2);
			return;
			IL_0859:
			this.ᝠ = true;
			this.ᜦ()[ClipboardData.b("\u0a65൧ᱩ५ɭѯ\u1771\u0c73ɵ", num)] = new List<string>();
			return;
			IL_0AA5:
			float num10 = this.ᜂ(A_2);
			this.\u1719().ParagraphFormat.LeftIndent = num10;
			this.\u1719().TextPosition = num10;
			return;
			IL_0B9A:
			this.\u1719().NoRestartByHigher = true;
			return;
			IL_0BAD:
			this.\u1719().NumberAlignment = ListNumberAlignment.Right;
			return;
			IL_0BBA:
			this.ᝈ[A_0] = this.ᜨ();
			return;
			IL_0BE2:
			return;
			IL_0C2E:
			float num11 = this.ᜂ(A_2);
			this.\u1719().ParagraphFormat.FirstLineIndent = -num11;
			return;
		}
		}
	}

	// Token: 0x060019AA RID: 6570 RVA: 0x00194E7C File Offset: 0x00193E7C
	private void ᜊ()
	{
		int num = 17;
		for (;;)
		{
			this.ធ.Push(ClipboardData.b("\u0c76", num));
			this.ន = true;
			this.ᝇ++;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0122;
				case 1:
					this.ᜀ(new ListLevel(this.ᜨ()));
					this.ᝇ = this.ᜨ().Levels.ᜁ(this.\u1719());
					num2 = 0;
					continue;
				case 2:
					this.ᜀ(this.ᜨ().Levels[this.ᝇ]);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0124;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					goto IL_00B5;
				case 4:
					if (this.ᜥ() == RtfTableType.ListOverrideTable)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					goto IL_0124;
				case 5:
					if (this.ᜥ() == RtfTableType.ListTable)
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
				}
				break;
			}
		}
		IL_00B5:
		IL_0122:
		IL_0124:
		this.ᝠ = false;
		this.ថ = false;
		this.ᜀ(new Paragraph(this.ᜣ));
		this.ᜤ = this.ᜀ();
	}

	// Token: 0x060019AB RID: 6571 RVA: 0x00194FD8 File Offset: 0x00193FD8
	private void ᜀ(CharacterFormat A_0, CharacterFormat A_1)
	{
		int num = 0;
		int num2 = 27;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_062B;
			case 1:
				if (A_0.HasValue(14))
				{
					num2 = 18;
					continue;
				}
				goto IL_017C;
			case 2:
				A_1.Hidden = A_0.Hidden;
				num2 = 20;
				continue;
			case 3:
				goto IL_06CB;
			case 4:
				goto IL_01A4;
			case 5:
				if (A_0.HasValue(52))
				{
					num2 = 15;
					continue;
				}
				goto IL_0750;
			case 6:
				A_1.TextBackgroundColor = A_0.TextBackgroundColor;
				num2 = 3;
				continue;
			case 7:
				num2 = 21;
				continue;
			case 8:
				if (A_0.HasValue(50))
				{
					num2 = 65;
					continue;
				}
				goto IL_05ED;
			case 9:
				goto IL_05ED;
			case 10:
				if (A_0.HasValue(9))
				{
					num2 = 6;
					continue;
				}
				goto IL_06CB;
			case 11:
				A_1.Italic = A_0.Italic;
				num2 = 42;
				continue;
			case 12:
				A_1.FontSize = A_0.FontSize;
				num2 = 0;
				continue;
			case 13:
				if (A_0.HasValue(10))
				{
					num2 = 39;
					continue;
				}
				goto IL_0154;
			case 14:
				A_1.CharacterSpacing = A_0.CharacterSpacing;
				num2 = 55;
				continue;
			case 15:
				A_1.Engrave = A_0.Engrave;
				num2 = 26;
				continue;
			case 16:
				return;
			case 17:
				if (A_0.HasValue(63))
				{
					num2 = 19;
					continue;
				}
				goto IL_040C;
			case 18:
				A_1.DoubleStrike = A_0.DoubleStrike;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_03CB;
				default:
					if (false)
					{
					}
					num2 = 41;
					continue;
				}
				break;
			case 19:
				A_1.HighlightColor = A_0.HighlightColor;
				num2 = 30;
				continue;
			case 20:
				goto IL_066B;
			case 21:
				if (A_0.UnderlineStyle != UnderlineStyle.None)
				{
					num2 = 48;
					continue;
				}
				goto IL_03E7;
			case 22:
				if (A_0.HasValue(51))
				{
					num2 = 57;
					continue;
				}
				goto IL_070F;
			case 23:
				if (A_0.HasValue(3))
				{
					num2 = 12;
					continue;
				}
				goto IL_062B;
			case 24:
				num2 = 45;
				continue;
			case 25:
				if (A_0.HasValue(54))
				{
					num2 = 51;
					continue;
				}
				goto IL_05C7;
			case 26:
				goto IL_0750;
			case 28:
				if (!(A_0.FontName == ClipboardData.b("⭥ݧѩ\u036b\u1a6d९ɱᅳ噵㭷ᕹ\u0e7bൽ\ue97f\uf481\ue583", num)))
				{
					num2 = 24;
					continue;
				}
				goto IL_01A4;
			case 29:
				if (A_0.FontName != ClipboardData.b("㉥ŧݩ५ᵭ偯㱱ᅳŵ塷⡹፻\u137d\ue17f\uec81", num))
				{
					num2 = 60;
					continue;
				}
				goto IL_0286;
			case 30:
				goto IL_040C;
			case 31:
				goto IL_0286;
			case 32:
				goto IL_0226;
			case 33:
				A_1.FieldVanish = A_0.FieldVanish;
				num2 = 32;
				continue;
			case 34:
				A_1.Bidi = true;
				A_1.FontNameBidi = A_0.FontNameBidi;
				A_1.FontSizeBidi = A_0.FontSizeBidi;
				num2 = 50;
				continue;
			case 35:
				if (A_0.HasValue(59))
				{
					num2 = 58;
					continue;
				}
				goto IL_02AD;
			case 36:
				goto IL_02AD;
			case 37:
				goto IL_0388;
			case 38:
				if (A_0.HasValue(18))
				{
					num2 = 14;
					continue;
				}
				goto IL_0586;
			case 39:
				A_1.SubSuperScript = A_0.SubSuperScript;
				num2 = 40;
				continue;
			case 40:
				goto IL_0154;
			case 41:
				goto IL_017C;
			case 42:
				goto IL_0450;
			case 43:
				goto IL_05C7;
			case 44:
				goto IL_03E7;
			case 45:
				if (A_0.FontName == ClipboardData.b("⑥\u1a67ὩὫ٭偯ⅱ\u1773ѵᅷ\u0a79ࡻ幽쵿횁", num))
				{
					num2 = 4;
					continue;
				}
				goto IL_0286;
			case 46:
				if (A_0.HasValue(1))
				{
					num2 = 59;
					continue;
				}
				goto IL_01E3;
			case 47:
				if (true)
				{
				}
				A_1.IsSmallCaps = A_0.IsSmallCaps;
				num2 = 69;
				continue;
			case 48:
				A_1.UnderlineStyle = A_0.UnderlineStyle;
				num2 = 44;
				continue;
			case 49:
				if (A_0.HasValue(109))
				{
					num2 = 33;
					continue;
				}
				goto IL_0226;
			case 50:
				goto IL_01BB;
			case 51:
				goto IL_03CB;
			case 52:
				if (A_0.Bidi)
				{
					num2 = 34;
					continue;
				}
				goto IL_01BB;
			case 53:
				if (A_0.HasValue(7))
				{
					num2 = 7;
					continue;
				}
				goto IL_03E7;
			case 54:
				goto IL_070F;
			case 55:
				goto IL_0586;
			case 56:
				if (A_0.HasValue(5))
				{
					num2 = 11;
					continue;
				}
				goto IL_0450;
			case 57:
				A_1.Emboss = A_0.Emboss;
				num2 = 54;
				continue;
			case 58:
				A_1.BoldBidi = A_0.BoldBidi;
				num2 = 36;
				continue;
			case 59:
				A_1.TextColor = A_0.TextColor;
				num2 = 62;
				continue;
			case 60:
				A_1.FontName = A_0.FontName;
				num2 = 28;
				continue;
			case 61:
				A_1.Bold = A_0.Bold;
				num2 = 37;
				continue;
			case 62:
				goto IL_01E3;
			case 63:
				if (A_0.HasValue(4))
				{
					num2 = 61;
					continue;
				}
				goto IL_0388;
			case 64:
				if (A_0.HasValue(2))
				{
					num2 = 66;
					continue;
				}
				goto IL_0286;
			case 65:
				A_1.IsShadow = A_0.IsShadow;
				num2 = 9;
				continue;
			case 66:
				num2 = 29;
				continue;
			case 67:
				if (A_0.HasValue(53))
				{
					num2 = 2;
					continue;
				}
				goto IL_066B;
			case 68:
				if (A_0.HasValue(55))
				{
					num2 = 47;
					continue;
				}
				return;
			case 69:
				return;
			}
			if (A_0 == null)
			{
				num2 = 16;
				continue;
			}
			num2 = 23;
			continue;
			IL_0154:
			num2 = 10;
			continue;
			IL_017C:
			num2 = 22;
			continue;
			IL_01A4:
			A_1.Italic = true;
			num2 = 31;
			continue;
			IL_01BB:
			num2 = 35;
			continue;
			IL_01E3:
			num2 = 64;
			continue;
			IL_0226:
			num2 = 67;
			continue;
			IL_0286:
			num2 = 63;
			continue;
			IL_02AD:
			num2 = 49;
			continue;
			IL_0388:
			num2 = 56;
			continue;
			IL_03CB:
			A_1.AllCaps = A_0.AllCaps;
			num2 = 43;
			continue;
			IL_03E7:
			num2 = 17;
			continue;
			IL_040C:
			num2 = 8;
			continue;
			IL_0450:
			num2 = 53;
			continue;
			IL_0586:
			num2 = 1;
			continue;
			IL_05C7:
			num2 = 52;
			continue;
			IL_05ED:
			num2 = 38;
			continue;
			IL_062B:
			num2 = 46;
			continue;
			IL_066B:
			num2 = 68;
			continue;
			IL_06CB:
			num2 = 25;
			continue;
			IL_070F:
			num2 = 5;
			continue;
			IL_0750:
			num2 = 13;
		}
	}

	// Token: 0x060019AC RID: 6572 RVA: 0x0019577C File Offset: 0x0019477C
	private void ᜀ(ListStyle A_0, ListStyle A_1)
	{
		for (;;)
		{
			A_1.ListType = A_0.ListType;
			A_1.Name = A_0.Name;
			int num = 0;
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0186;
				case 1:
					A_1.Levels[num].NoRestartByHigher = A_0.Levels[num].NoRestartByHigher;
					num2 = 5;
					continue;
				case 2:
					if (A_0.Levels[num].NumberSufix != null)
					{
						num2 = 13;
						continue;
					}
					goto IL_0186;
				case 3:
					goto IL_007B;
				case 4:
					goto IL_02BC;
				case 5:
					goto IL_00AC;
				case 6:
					A_1.Levels[num].NoLevelText = A_0.Levels[num].NoLevelText;
					goto IL_045E;
				case 7:
					return;
				case 8:
					goto IL_0121;
				case 9:
					goto IL_02BC;
				case 10:
					A_1.Levels[num].BulletCharacter = A_0.Levels[num].BulletCharacter;
					num2 = 8;
					continue;
				case 11:
					if (A_0.Levels[num].NoRestartByHigher)
					{
						num2 = 1;
						continue;
					}
					goto IL_00AC;
				case 12:
					if (A_0.Levels[num].NoLevelText)
					{
						num2 = 6;
						continue;
					}
					goto IL_02E8;
				case 13:
					A_1.Levels[num].NumberSufix = A_0.Levels[num].NumberSufix;
					num2 = 0;
					continue;
				case 14:
					if (A_0.Levels[num].BulletCharacter != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_0121;
				case 15:
					if (num >= A_0.Levels.Count)
					{
						num2 = 7;
						continue;
					}
					A_1.Levels[num].ParagraphFormat.LeftIndent = A_0.Levels[num].ParagraphFormat.LeftIndent;
					A_1.Levels[num].ParagraphFormat.FirstLineIndent = A_0.Levels[num].ParagraphFormat.FirstLineIndent;
					A_1.Levels[num].CharacterFormat.FontName = A_0.Levels[num].CharacterFormat.FontName;
					num2 = 14;
					continue;
				case 16:
					A_1.Levels[num].NumberPrefix = A_0.Levels[num].NumberPrefix;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_045E;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 17:
					goto IL_02E8;
				case 18:
					if (A_0.Levels[num].NumberPrefix != null)
					{
						num2 = 16;
						continue;
					}
					goto IL_007B;
				}
				break;
				IL_007B:
				num2 = 2;
				continue;
				IL_00AC:
				A_1.Levels[num].NumberAlignment = A_0.Levels[num].NumberAlignment;
				A_1.Levels[num].NumberPosition = A_0.Levels[num].NumberPosition;
				num2 = 18;
				continue;
				IL_0121:
				FollowCharacterType followCharacter = A_0.Levels[num].FollowCharacter;
				A_1.Levels[num].FollowCharacter = A_0.Levels[num].FollowCharacter;
				num2 = 12;
				continue;
				IL_0186:
				ListPatternType patternType = A_0.Levels[num].PatternType;
				A_1.Levels[num].PatternType = A_0.Levels[num].PatternType;
				A_1.Levels[num].StartAt = A_0.Levels[num].StartAt;
				A_1.Levels[num].TabSpaceAfter = A_0.Levels[num].TabSpaceAfter;
				A_1.Levels[num].TextPosition = A_0.Levels[num].TextPosition;
				num++;
				num2 = 4;
				continue;
				IL_02BC:
				num2 = 15;
				continue;
				IL_02E8:
				num2 = 11;
				continue;
				IL_045E:
				num2 = 17;
			}
		}
	}

	// Token: 0x060019AD RID: 6573 RVA: 0x00195BF8 File Offset: 0x00194BF8
	private void ᜉ(string A_0, string A_1, string A_2)
	{
		int num = 14;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				int num3;
				if (spr᧓.\u1737.TryGetValue(A_1, out num3))
				{
					goto IL_00C6;
				}
				goto IL_026B;
			}
			case 1:
				goto IL_008B;
			case 2:
				num2 = 8;
				continue;
			case 3:
				num2 = 5;
				continue;
			case 4:
				if (spr᧓.\u1737 == null)
				{
					num2 = 6;
					continue;
				}
				goto IL_008B;
			case 5:
				goto IL_01D1;
			case 6:
				spr᧓.\u1737 = new Dictionary<string, int>(7)
				{
					{
						ClipboardData.b("ѳᅵᙷॹࡻώ\uf27f\uf681\uf783", num),
						0
					},
					{
						ClipboardData.b("ѳᅵᙷࡹ\u197bൽ\uf47f\ue381\uf683\uf285", num),
						1
					},
					{
						ClipboardData.b("ѳᅵᙷṹ\u197bᵽ", num),
						2
					},
					{
						ClipboardData.b("ѳᅵᙷ\u0f79ύ౽\ued7f", num),
						3
					},
					{
						ClipboardData.b("ѳᅵᙷᙹύ౽\ued7f", num),
						4
					},
					{
						ClipboardData.b("ѳᅵᙷ\u0f79ύች\uf47f\uf081", num),
						5
					},
					{
						ClipboardData.b("ѳᅵᙷᙹύች\uf47f\uf081", num),
						6
					}
				};
				num2 = 1;
				continue;
			case 8:
			{
				int num3;
				switch (num3)
				{
				case 0:
					goto IL_0217;
				case 1:
					goto IL_0068;
				case 2:
					goto IL_0198;
				case 3:
					goto IL_0056;
				case 4:
					goto IL_01FD;
				case 5:
					goto IL_00D6;
				case 6:
					goto IL_01B4;
				default:
					num2 = 3;
					continue;
				}
				break;
			}
			case 9:
				num2 = 4;
				continue;
			}
			if (A_1 != null)
			{
				num2 = 9;
				continue;
			}
			goto IL_026B;
			IL_008B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C6:
				num2 = 2;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
		}
		IL_0056:
		this.ᜟ().PageSetup.PageNumberStyle = PageNumberStyle.RomanUpper;
		return;
		IL_0068:
		this.ᜟ().PageSetup.RestartPageNumbering = true;
		this.ᜟ().PageSetup.PageStartingNumber = 1;
		return;
		IL_00D6:
		this.ᜟ().PageSetup.PageNumberStyle = PageNumberStyle.LetterUpper;
		return;
		IL_0198:
		this.ᜟ().PageSetup.PageNumberStyle = PageNumberStyle.Arabic;
		return;
		IL_01B4:
		this.ᜟ().PageSetup.PageNumberStyle = PageNumberStyle.LetterLower;
		return;
		IL_01D1:
		goto IL_026B;
		IL_01FD:
		if (true)
		{
		}
		this.ᜟ().PageSetup.PageNumberStyle = PageNumberStyle.RomanLower;
		return;
		IL_0217:
		this.ᜟ().PageSetup.PageStartingNumber = Convert.ToInt32(A_2);
		return;
		IL_026B:
		this.ᜟ().PageSetup.PageNumberStyle = PageNumberStyle.Arabic;
	}

	// Token: 0x060019AE RID: 6574 RVA: 0x00195E84 File Offset: 0x00194E84
	private void ᜈ(string A_0, string A_1, string A_2)
	{
		int num = 2;
		if (true)
		{
		}
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (!(A_1 == ClipboardData.b("ѧ\u0369ɫ୭\u036fٱᕳѵ౷ॹ", num)))
				{
					num2 = 12;
					continue;
				}
				goto IL_0067;
			case 2:
				num2 = 1;
				continue;
			case 3:
				goto IL_0181;
			case 4:
				num2 = 9;
				continue;
			case 5:
				num2 = 8;
				continue;
			case 6:
				return;
			case 7:
				if (!(A_1 == ClipboardData.b("ѧ\u0369ɫ୭", num)))
				{
					num2 = 6;
					continue;
				}
				this.ᜣ().AppendBreak(BreakType.LineBreak);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0181;
				default:
					if (false)
					{
					}
					num2 = 11;
					continue;
				}
				break;
			case 8:
				if (!(A_1 == ClipboardData.b("ѧ\u0369ɫ୭\u086f", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_01A7;
			case 9:
				if (!(A_1 == ClipboardData.b("ѧ\u0369ɫ୭፯ᵱ\u1a73ɵ", num)))
				{
					num2 = 10;
					continue;
				}
				goto IL_00B7;
			case 10:
				num2 = 7;
				continue;
			case 11:
				goto IL_0140;
			case 12:
				num2 = 3;
				continue;
			}
			if (A_1 != null)
			{
				num2 = 5;
				continue;
			}
			return;
			IL_0181:
			if (A_1 == ClipboardData.b("ѧ\u0369ɫ୭oɱᕳᅵᵷ", num))
			{
				goto IL_00FA;
			}
			num2 = 4;
		}
		IL_0067:
		this.ᜟ().PageSetup.LineNumberingStartValue = Convert.ToInt32(A_2);
		return;
		IL_00B7:
		this.ᜟ().PageSetup.LineNumberingRestartMode = LineNumberingRestartMode.Continuous;
		return;
		IL_00FA:
		this.ᜟ().PageSetup.LineNumberingRestartMode = LineNumberingRestartMode.RestartPage;
		return;
		IL_0140:
		return;
		IL_01A7:
		this.ᜟ().PageSetup.LineNumberingDistanceFromText = Convert.ToSingle(A_2);
	}

	// Token: 0x060019AF RID: 6575 RVA: 0x00196084 File Offset: 0x00195084
	private void ᜇ(string A_0, string A_1, string A_2)
	{
		int num = 15;
		int num2 = 5;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_017E;
				default:
					if (false)
					{
					}
					this.ᜯ.ᜀ(RtfSpec.GetCodePage(Convert.ToInt32(A_2)));
					this.ᜄ(this.ᜯ.ᜂ());
					num2 = 4;
					continue;
				}
				break;
			case 1:
				goto IL_0179;
			case 2:
				if (this.ᜯ != null)
				{
					num2 = 0;
					continue;
				}
				return;
			case 3:
				num2 = 7;
				continue;
			case 4:
				goto IL_0119;
			case 6:
				num2 = 2;
				continue;
			case 7:
				if (A_1 == ClipboardData.b("ᑴᅶ", num))
				{
					num2 = 8;
					continue;
				}
				goto IL_017E;
			case 8:
				goto IL_011E;
			case 9:
				if (A_1 == ClipboardData.b("፴ᑶᅸ\u1a7a\u0f7c౾\ue480\uf782", num))
				{
					num2 = 6;
					continue;
				}
				return;
			case 10:
				if (this.\u1719 == this.ᜯ.ᜁ())
				{
					num2 = 1;
					continue;
				}
				return;
			}
			if (!(A_1 == ClipboardData.b("፴", num)))
			{
				num2 = 3;
				continue;
			}
			IL_011E:
			this.ᜯ = new spr\u2165();
			this.ᜯ.ᜁ(A_0);
			this.ᜯ.ᜁ(Convert.ToInt32(A_2));
			num2 = 10;
			continue;
			IL_017E:
			num2 = 9;
		}
		IL_0119:
		return;
		IL_0179:
		this.\u171A = this.ᜯ;
	}

	// Token: 0x060019B0 RID: 6576 RVA: 0x00196240 File Offset: 0x00195240
	private void ᜄ(int A_0)
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ឡ = this.ហ.GetDecoder();
				num = 4;
				continue;
			case 1:
				goto IL_013C;
			case 2:
				if (A_0 != 42)
				{
					num = 6;
					continue;
				}
				goto IL_013C;
			case 3:
				if (A_0 == 1252)
				{
					num = 1;
					continue;
				}
				this.ហ = Encoding.GetEncoding(A_0);
				num = 10;
				continue;
			case 4:
				goto IL_00C5;
			case 5:
				goto IL_010F;
			case 6:
				num = 3;
				continue;
			case 8:
				if (A_0 != this.ហ.CodePage)
				{
					num = 9;
					continue;
				}
				goto IL_010F;
			case 9:
				goto IL_0084;
			case 10:
				goto IL_005A;
			case 11:
				goto IL_005A;
			case 12:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005A;
				default:
					if (false)
					{
					}
					num = 8;
					continue;
				}
				break;
			case 13:
				if (this.ឡ == null)
				{
					num = 0;
					continue;
				}
				goto IL_017A;
			}
			if (this.ហ != null)
			{
				num = 12;
				continue;
			}
			goto IL_0084;
			IL_005A:
			this.ឡ = null;
			num = 5;
			continue;
			IL_0084:
			num = 2;
			continue;
			IL_010F:
			num = 13;
			continue;
			IL_013C:
			this.ហ = RtfSpec.AnsiEncoding;
			num = 11;
		}
		IL_00C5:
		IL_017A:
		if (true)
		{
		}
	}

	// Token: 0x060019B1 RID: 6577 RVA: 0x001963D0 File Offset: 0x001953D0
	private void ᜆ(string A_0, string A_1, string A_2)
	{
		int num = 19;
		int num2 = 6;
		for (;;)
		{
			if (true)
			{
			}
			switch (num2)
			{
			case 0:
				if (!(A_1 == ClipboardData.b("\u0b78Ṻ\u197c", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_0057;
			case 1:
				if (!(A_1 == ClipboardData.b("Ṹॺ\u187c\u1a7e\uef80", num)))
				{
					num2 = 2;
					continue;
				}
				goto IL_00EE;
			case 2:
				num2 = 3;
				continue;
			case 3:
				if (A_1 == ClipboardData.b("᭸\u177aࡼ\u1a7e", num))
				{
					this.ᜱ.ᜀ(Convert.ToInt32(A_2));
					num2 = 8;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00B3;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				break;
			case 4:
				goto IL_00B3;
			case 5:
				return;
			case 7:
				num2 = 1;
				continue;
			case 8:
				goto IL_00AE;
			}
			if (A_1 != null)
			{
				num2 = 4;
				continue;
			}
			return;
			IL_00B3:
			num2 = 0;
		}
		IL_0057:
		this.ᜱ.ᜂ(Convert.ToInt32(A_2));
		return;
		IL_00AE:
		return;
		IL_00EE:
		this.ᜱ.ᜁ(Convert.ToInt32(A_2));
	}

	// Token: 0x060019B2 RID: 6578 RVA: 0x00196530 File Offset: 0x00195530
	private void ᜀ(string A_0, string A_1)
	{
		int num = 15;
		int num2 = 10;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0128;
			case 1:
				if (!(A_0 == ClipboardData.b("մᑶᡸ", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_00AC;
			case 2:
				if (!(A_0 == ClipboardData.b("ᑴ\u1976\u0a78ቺ", num)))
				{
					num2 = 7;
					continue;
				}
				goto IL_018F;
			case 3:
				num2 = 9;
				continue;
			case 4:
				if (!(A_0 == ClipboardData.b("ᑴ\u1976\u0a78ቺṼ\u0f7e\ue680", num)))
				{
					num2 = 8;
					continue;
				}
				this.ᜄ(Convert.ToInt32(A_1));
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0169;
				default:
					if (false)
					{
					}
					num2 = 0;
					continue;
				}
				break;
			case 5:
				num2 = 1;
				continue;
			case 6:
				if (!(A_0 == ClipboardData.b("ᡴᙶ\u1a78", num)))
				{
					num2 = 3;
					continue;
				}
				goto IL_005F;
			case 7:
				if (true)
				{
				}
				num2 = 6;
				continue;
			case 8:
				return;
			case 9:
				goto IL_0169;
			case 11:
				num2 = 4;
				continue;
			case 12:
				num2 = 2;
				continue;
			}
			if (A_0 != null)
			{
				num2 = 12;
				continue;
			}
			return;
			IL_0169:
			if (A_0 == ClipboardData.b("մᑶ", num))
			{
				goto IL_00E9;
			}
			num2 = 5;
		}
		IL_005F:
		this.ᜄ(10000);
		return;
		IL_00AC:
		this.ᜄ(850);
		return;
		IL_00E9:
		this.ᜄ(437);
		return;
		IL_0128:
		return;
		IL_018F:
		this.ᜄ(1252);
	}

	// Token: 0x060019B3 RID: 6579 RVA: 0x0019670C File Offset: 0x0019570C
	private void ᜅ(string A_0, string A_1, string A_2)
	{
		int num = 17;
		switch (0)
		{
		default:
		{
			float num2;
			float num8;
			float num15;
			float num20;
			float num21;
			for (;;)
			{
				num2 = 0f;
				int num3 = 402;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						num3 = 333;
						continue;
					case 1:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 14;
							continue;
						}
						return;
					case 2:
					{
						int num4 = Convert.ToInt32(A_2);
						Dictionary<int, sprḬ>.Enumerator enumerator = this.\u171C.GetEnumerator();
						num3 = 217;
						continue;
					}
					case 3:
						num3 = 194;
						continue;
					case 4:
						goto IL_3779;
					case 5:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 8;
							continue;
						}
						return;
					case 6:
						goto IL_1459;
					case 7:
						goto IL_19FC;
					case 8:
						goto IL_1A4C;
					case 9:
						if (this.ᜣ() != null)
						{
							num3 = 431;
							continue;
						}
						return;
					case 10:
						goto IL_51CD;
					case 11:
						goto IL_3EB9;
					case 12:
						num3 = 258;
						continue;
					case 13:
						goto IL_158E;
					case 14:
						goto IL_0FC5;
					case 15:
						if (!this.ន)
						{
							num3 = 12;
							continue;
						}
						return;
					case 16:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 58;
							continue;
						}
						return;
					case 17:
						goto IL_400E;
					case 18:
					{
						int num5 = Convert.ToInt32(A_2);
						num3 = 345;
						continue;
					}
					case 19:
						if (!this.ᝌ)
						{
							num3 = 271;
							continue;
						}
						return;
					case 20:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 272;
							continue;
						}
						return;
					case 21:
						if (!this.ᝁ)
						{
							num3 = 77;
							continue;
						}
						return;
					case 22:
						if (!this.\u1736)
						{
							num3 = 377;
							continue;
						}
						return;
					case 23:
						num3 = 349;
						continue;
					case 24:
						if (this.រ != null)
						{
							num3 = 178;
							continue;
						}
						return;
					case 25:
						goto IL_2CF7;
					case 26:
						if (this.ᝊ.ContainsKey(this.ᜍ))
						{
							num3 = 74;
							continue;
						}
						return;
					case 27:
						num3 = 175;
						continue;
					case 28:
						goto IL_3832;
					case 29:
					{
						float num6;
						this.ᜤ.ᜊ += Math.Abs(num6);
						num3 = 321;
						continue;
					}
					case 30:
						if (!this.ន)
						{
							num3 = 454;
							continue;
						}
						return;
					case 31:
						goto IL_0FFC;
					case 32:
						goto IL_4531;
					case 33:
						num3 = 265;
						continue;
					case 34:
						goto IL_5008;
					case 35:
						num3 = 270;
						continue;
					case 36:
						this.ᜀ(this.ᜩ().CharacterFormat, this.ᜤ);
						num3 = 72;
						continue;
					case 37:
					{
						float num6;
						if (num6 >= 0f)
						{
							num3 = 102;
							continue;
						}
						num3 = 251;
						continue;
					}
					case 38:
						num3 = 390;
						continue;
					case 39:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 200;
							continue;
						}
						return;
					case 40:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 104;
							continue;
						}
						return;
					case 41:
						spr᧓.\u1738 = new Dictionary<string, int>(299)
						{
							{
								ClipboardData.b("Ѷ", num),
								0
							},
							{
								ClipboardData.b("ᑶᙸ\u177a\u0e7c", num),
								1
							},
							{
								ClipboardData.b("ᑶᙸ\u177a፼ၾ", num),
								2
							},
							{
								ClipboardData.b("ᑶᙸ\u177a\u0e7cݾ", num),
								3
							},
							{
								ClipboardData.b("ᑶᙸ\u177a\u0e7cൾ", num),
								4
							},
							{
								ClipboardData.b("ᑶᙸ\u177a\u0a7c", num),
								5
							},
							{
								ClipboardData.b("ŶၸṺ\u0a7cᑾ\ue880\ued82\ue184", num),
								6
							},
							{
								ClipboardData.b("ŶၸṺ\u0a7c౾\ue280\ue282\ue984\ue286", num),
								7
							},
							{
								ClipboardData.b("ŶၸṺ\u0a7cվ\uea80", num),
								8
							},
							{
								ClipboardData.b("ᅶᡸ\u187aᑼᅾ\ue680\uf382", num),
								9
							},
							{
								ClipboardData.b("᭶\u1778ὺ\u0e7c᱾\uf180\uf082ﶄ\ue986", num),
								10
							},
							{
								ClipboardData.b("Ͷၸ\u0f7aᅼ\u1a7e\uf180\ue482", num),
								11
							},
							{
								ClipboardData.b("ὶᱸ\u1a7a\u197c\u1a7e\uf380", num),
								12
							},
							{
								ClipboardData.b("ὶᱸ\u1a7a\u197c\u1a7e\uf380\uf182", num),
								13
							},
							{
								ClipboardData.b("ὶᱸ\u1a7a\u197c\u1a7e\uf380\uef82", num),
								14
							},
							{
								ClipboardData.b("ὶᱸ\u1a7a\u197c\u1a7e\uf380\ue582", num),
								15
							},
							{
								ClipboardData.b("ᅶᙸᑺॼ\u1a7e\uf380\uef82", num),
								16
							},
							{
								ClipboardData.b("ᅶᙸᑺॼ\u1a7e\uf380\ue582", num),
								17
							},
							{
								ClipboardData.b("ᅶᙸᑺॼ\u1a7e\uf380", num),
								18
							},
							{
								ClipboardData.b("ᅶᙸᑺॼ\u1a7e\uf380\uf182", num),
								19
							},
							{
								ClipboardData.b("ݶᡸॺ\u197c", num),
								20
							},
							{
								ClipboardData.b("ݶᕸ\u1a7aᑼᅾ", num),
								21
							},
							{
								ClipboardData.b("ݶᡸॺ", num),
								22
							},
							{
								ClipboardData.b("ն൸\u177aṼ\u177e", num),
								23
							},
							{
								ClipboardData.b("᭶൸ॺṼ\u177e", num),
								24
							},
							{
								ClipboardData.b("Ѷᅸ\u1a7a\u197c", num),
								25
							},
							{
								ClipboardData.b("Ѷᡸ", num),
								26
							},
							{
								ClipboardData.b("Ѷᡸ\u1a7aࡼ\u0b7e\uee80", num),
								27
							},
							{
								ClipboardData.b("Ѷ᭸", num),
								28
							},
							{
								ClipboardData.b("Ѷ᭸\u1a7aࡼ\u0b7e\uee80", num),
								29
							},
							{
								ClipboardData.b("ᅶ\u0a78", num),
								30
							},
							{
								ClipboardData.b("ɶॸ", num),
								31
							},
							{
								ClipboardData.b("፶\u1778", num),
								32
							},
							{
								ClipboardData.b("Ѷᕸ", num),
								33
							},
							{
								ClipboardData.b("Ѷᕸᙺࡼ\u137e\uf580", num),
								34
							},
							{
								ClipboardData.b("ᅶ", num),
								35
							},
							{
								ClipboardData.b("ᑶὸ", num),
								36
							},
							{
								ClipboardData.b("ᑶᅸ\u187aὼ\u0f7e\ue080\uf782", num),
								37
							},
							{
								ClipboardData.b("ɶ", num),
								38
							},
							{
								ClipboardData.b("ɶ呸", num),
								39
							},
							{
								ClipboardData.b("ɶ\u1a78", num),
								40
							},
							{
								ClipboardData.b("ٶ\u1a78", num),
								41
							},
							{
								ClipboardData.b("ٶ፸", num),
								42
							},
							{
								ClipboardData.b("ٶᕸ", num),
								43
							},
							{
								ClipboardData.b("ٶ\u0b78", num),
								44
							},
							{
								ClipboardData.b("ͶŸ", num),
								45
							},
							{
								ClipboardData.b("Ͷࡸ\u187a", num),
								46
							},
							{
								ClipboardData.b("Ͷࡸॺ", num),
								47
							},
							{
								ClipboardData.b("Ͷࡸὺ\u187c᱾", num),
								48
							},
							{
								ClipboardData.b("Ͷ᭸", num),
								49
							},
							{
								ClipboardData.b("Ͷᕸᙺ\u197cၾ\uf580", num),
								50
							},
							{
								ClipboardData.b("Ͷᕸὺቼ\u0b7e", num),
								51
							},
							{
								ClipboardData.b("ͶᕸṺ౼", num),
								52
							},
							{
								ClipboardData.b("Ͷᕸ፺Ѽ\u0f7e\ue980", num),
								53
							},
							{
								ClipboardData.b("Ͷᕸ\u0e7aᅼ", num),
								54
							},
							{
								ClipboardData.b("Ͷᕸ\u0f7aᕼ", num),
								55
							},
							{
								ClipboardData.b("Ͷᡸ\u197a", num),
								56
							},
							{
								ClipboardData.b("ᅶၸ噺", num),
								57
							},
							{
								ClipboardData.b("ᅶၸ", num),
								58
							},
							{
								ClipboardData.b("ᑶ౸ᵺᑼ", num),
								59
							},
							{
								ClipboardData.b("᭶ၸ", num),
								60
							},
							{
								ClipboardData.b("᭶ၸ噺", num),
								61
							},
							{
								ClipboardData.b("ᑶ౸\u177aᑼ", num),
								62
							},
							{
								ClipboardData.b("նၸ", num),
								63
							},
							{
								ClipboardData.b("նၸ噺", num),
								64
							},
							{
								ClipboardData.b("ᑶ౸ॺᑼ", num),
								65
							},
							{
								ClipboardData.b("ᱶᱸṺർ", num),
								66
							},
							{
								ClipboardData.b("ᱶᱸṺർᅾ", num),
								67
							},
							{
								ClipboardData.b("ᡶ౸\u0f7aᅼᙾ\uef80\ue682\ue984\ue286ﾈ\uee8a\ue18c", num),
								68
							},
							{
								ClipboardData.b("᭶ᱸൺ\u187c\u137e", num),
								69
							},
							{
								ClipboardData.b("ݶᡸᱺ\u187cᵾ\ue380", num),
								70
							},
							{
								ClipboardData.b("ᑶᙸᕺॼ\u1a7e呂\uf782\uf084\ue686\ue588\uf88aﶌ\uee8e\uf290\uf692", num),
								71
							},
							{
								ClipboardData.b("vၸὺṼ\u0b7e\ued80\uf382\ue484\uf586", num),
								72
							},
							{
								ClipboardData.b("ݶᡸᱺ\u187c", num),
								73
							},
							{
								ClipboardData.b("v\u0b78\u1a7aർṾ\uf380\uec82\uf084\ue986\ued88", num),
								74
							},
							{
								ClipboardData.b("Ѷᅸ\u1a7a\u197cᙾ\uef80\ue482", num),
								75
							},
							{
								ClipboardData.b("ᕶṸ\u187a\u0f7cၾ\uf280\uf082", num),
								76
							},
							{
								ClipboardData.b("ᕶṸὺᙼ᱾\uf380\uec82\uf684\uf486", num),
								77
							},
							{
								ClipboardData.b("ᕶṸὺᙼ᭾\ue280\uf182\uea84\uf486愈", num),
								78
							},
							{
								ClipboardData.b("ᕶṸὺᙼᵾ\ue580\uea82\ue484\ue086", num),
								79
							},
							{
								ClipboardData.b("ᕶṸὺᙼ\u197e\ue580\uea82\ue484\ue086", num),
								80
							},
							{
								ClipboardData.b("ᕶṸὺᙼ\u177e\uee80\uf182\uec84ﶆ", num),
								81
							},
							{
								ClipboardData.b("ᕶṸὺᙼॾ\ue480\uf182\uf184", num),
								82
							},
							{
								ClipboardData.b("ᕶṸὺṼൾ\uee80\uf082\uf684", num),
								83
							},
							{
								ClipboardData.b("ᕶṸ\u197a\u197cᙾ\ue080\ue482", num),
								84
							},
							{
								ClipboardData.b("ᕶṸᵺ\u197cᙾ\ue080\ue482", num),
								85
							},
							{
								ClipboardData.b("ᕶṸ፺ቼൾ\ue880廬", num),
								86
							},
							{
								ClipboardData.b("ᕶṸൺ\u187cൾ\uf580", num),
								87
							},
							{
								ClipboardData.b("ᕶ", num),
								88
							},
							{
								ClipboardData.b("Ṷ", num),
								89
							},
							{
								ClipboardData.b("ɶᕸ", num),
								90
							},
							{
								ClipboardData.b("ɶᕸᕺቼᅾ\ue480", num),
								91
							},
							{
								ClipboardData.b("ɶᕸὺὼ", num),
								92
							},
							{
								ClipboardData.b("Ѷ൸ॺᑼᑾ\ue480", num),
								93
							},
							{
								ClipboardData.b("Ѷᱸ\u187aॼ᭾", num),
								94
							},
							{
								ClipboardData.b("Ѷ᭸ၺ፼ၾ\uef80\ue682", num),
								95
							},
							{
								ClipboardData.b("Ѷ᭸ၺṼၾ\ued80", num),
								96
							},
							{
								ClipboardData.b("Ѷ᭸ၺർṾ\ue680\ue682", num),
								97
							},
							{
								ClipboardData.b("Ѷ᭸ၺ\u187cॾ\ue480\ued82", num),
								98
							},
							{
								ClipboardData.b("Ѷ᭸ၺቼ᭾\ue580", num),
								99
							},
							{
								ClipboardData.b("Ѷᱸ\u187aॼ", num),
								100
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7c\u137e\uf280ﮂ\ueb84", num),
								101
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7c\u137e", num),
								102
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7c\u0b7e\uf280ﮂ\ueb84", num),
								103
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7c\u0b7e", num),
								104
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7cൾ\uf280ﮂ\ueb84", num),
								105
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7cൾ", num),
								106
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7cᵾ\uf280ﮂ\ueb84", num),
								107
							},
							{
								ClipboardData.b("\u1a76ᡸॺ\u1a7cᵾ", num),
								108
							},
							{
								ClipboardData.b("ݶṸ౺\u0e7cݾ\uef80", num),
								109
							},
							{
								ClipboardData.b("ݶᡸ\u0b7a\u187cൾ\uf680", num),
								110
							},
							{
								ClipboardData.b("ݶṸ፺\u0e7cݾ\uef80", num),
								111
							},
							{
								ClipboardData.b("ݶᡸ\u0b7a\u187cൾ\ue980", num),
								112
							},
							{
								ClipboardData.b("ὶᱸ\u1a7a\u197c\u1a7e\uf380廒", num),
								113
							},
							{
								ClipboardData.b("ᅶᙸᑺॼ\u1a7e\uf380廒", num),
								114
							},
							{
								ClipboardData.b("፶ᱸᵺॼṾ\ue380", num),
								115
							},
							{
								ClipboardData.b("նࡸ\u0e7aቼ\u0b7e\ue480", num),
								116
							},
							{
								ClipboardData.b("᭶ࡸ\u0e7aቼ\u0b7e\ue480", num),
								117
							},
							{
								ClipboardData.b("նᵸ\u197aᅼ\u0e7e\uf480\uec82\uf184\ue286", num),
								118
							},
							{
								ClipboardData.b("᭶ᵸ\u197aᅼ\u0e7e\uf480\uec82\uf184\ue286", num),
								119
							},
							{
								ClipboardData.b("ቶ\u1778ὺᱼ౾\ue980", num),
								120
							},
							{
								ClipboardData.b("ὶၸᱺᕼ\u137e\ue880\ue482\ued84\uf386", num),
								121
							},
							{
								ClipboardData.b("\u1976ᙸᕺ\u0e7c\u177e\uf180\uf382\uec84\ue486ﶈ", num),
								122
							},
							{
								ClipboardData.b("Ѷᅸ\u0b7aർᙾ\ue280\uf782", num),
								123
							},
							{
								ClipboardData.b("Ѷᅸ\u0b7a", num),
								124
							},
							{
								ClipboardData.b("ݶၸ\u187aॼ", num),
								125
							},
							{
								ClipboardData.b("ᕶቸᙺᙼ౾\uf580\ue282\uf784\uf386", num),
								126
							},
							{
								ClipboardData.b("ᕶቸᙺᙼ\u1a7e\uef80\ue782", num),
								127
							},
							{
								ClipboardData.b("ݶ\u1778\u0f7a\u187cݾ\uf580", num),
								128
							},
							{
								ClipboardData.b("᭶ၸࡺॼ\u0b7e\ue480ﮂ\uf184", num),
								129
							},
							{
								ClipboardData.b("᭶\u0a78", num),
								130
							},
							{
								ClipboardData.b("ն൸\u177aർṾ\uf380", num),
								131
							},
							{
								ClipboardData.b("᭶ၸᕺ", num),
								132
							},
							{
								ClipboardData.b("նၸᕺ", num),
								133
							},
							{
								ClipboardData.b("Ṷᕸൺᅼ", num),
								134
							},
							{
								ClipboardData.b("ݶ\u1778", num),
								135
							},
							{
								ClipboardData.b("ᕶ౸\u177aᅼ\u1a7e\uf580", num),
								136
							},
							{
								ClipboardData.b("ݶ\u1778\u177a\u0b7c\u137e\ue380\uef82\uf184", num),
								137
							},
							{
								ClipboardData.b("ݶ\u1778ᵺ", num),
								138
							},
							{
								ClipboardData.b("ݶ\u1778\u177a\u0b7c\u137e\ue380\uec82\ue184ﺆ", num),
								139
							},
							{
								ClipboardData.b("ݶ\u1778\u177a\u0b7c\u137e", num),
								140
							},
							{
								ClipboardData.b("ݶ\u1778ࡺॼṾ\uf380\uf782", num),
								141
							},
							{
								ClipboardData.b("ݶ\u1778ὺ\u187c᱾", num),
								142
							},
							{
								ClipboardData.b("ݶ\u1778\u177aṼൾ\uec80", num),
								143
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aṼൾ\uec80", num),
								144
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aṼ\u137e\uf580\uf182", num),
								145
							},
							{
								ClipboardData.b("ݶ\u1778\u177aṼ\u137e\uf580\uf182", num),
								146
							},
							{
								ClipboardData.b("ݶ\u1778ᑺ\u0f7c᭾", num),
								147
							},
							{
								ClipboardData.b("ݶ\u1778ᑺ\u0f7c᭾\uf580", num),
								148
							},
							{
								ClipboardData.b("ݶ\u1778\u0f7aռ\u0b7e\ue080궂", num),
								149
							},
							{
								ClipboardData.b("ݶ\u1778ቺ፼᭾\ue480\ued82\uf184", num),
								150
							},
							{
								ClipboardData.b("ݶ\u1778ࡺർ", num),
								151
							},
							{
								ClipboardData.b("ݶ\u1778\u197a坼", num),
								152
							},
							{
								ClipboardData.b("ݶ\u1778\u197a", num),
								153
							},
							{
								ClipboardData.b("ݶ\u1778ቺ坼", num),
								154
							},
							{
								ClipboardData.b("ݶ\u1778ቺ", num),
								155
							},
							{
								ClipboardData.b("ݶ\u1778\u187aᱼ\u0f7e\uf280\ua982", num),
								156
							},
							{
								ClipboardData.b("ݶ\u1778\u187aᱼ\u0f7e\uf280", num),
								157
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ啾", num),
								158
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ", num),
								159
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ᭾ꮀ", num),
								160
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ᭾", num),
								161
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ᭾\ue080\uf082\ued84궆", num),
								162
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ᭾\ue080\uf082\ued84", num),
								163
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼࡾ\ue080\uf582\ue084궆", num),
								164
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼࡾ\ue080\uf582\ue084", num),
								165
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ᭾\ue380\ua982", num),
								166
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ᭾\ue380", num),
								167
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ\u0b7e\ue980\ua982", num),
								168
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼ\u0b7e\ue980", num),
								169
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼᅾ\uee80\ued82\ue084궆", num),
								170
							},
							{
								ClipboardData.b("ݶ\u1778\u0e7aᅼᅾ\uee80\ued82\ue084", num),
								171
							},
							{
								ClipboardData.b("ݶ\u1778ᵺ\u0e7c", num),
								172
							},
							{
								ClipboardData.b("ݶ\u1778\u0a7aṼ", num),
								173
							},
							{
								ClipboardData.b("ݶ\u1778\u0a7aᅼ", num),
								174
							},
							{
								ClipboardData.b("ݶ\u1778\u0a7a\u0f7c", num),
								175
							},
							{
								ClipboardData.b("ݶ\u1778\u177a\u0b7c\u137e\ue280\uec82\ueb84\uf386", num),
								176
							},
							{
								ClipboardData.b("ᕶᡸ\u187aᙼ\u187e\uf380\uec82\uf084\ue986\ued88", num),
								177
							},
							{
								ClipboardData.b("Ͷ\u0b78ᑺ\u0a7c᭾", num),
								178
							},
							{
								ClipboardData.b("᭶൸ॺ\u0f7cၾ\uf680", num),
								179
							},
							{
								ClipboardData.b("նᙸ౺", num),
								180
							},
							{
								ClipboardData.b("\u1976ᱸࡺॼൾ\uee80\uf482", num),
								181
							},
							{
								ClipboardData.b("ᑶᱸ\u177aᅼݾ", num),
								182
							},
							{
								ClipboardData.b("ᑶᱸ\u177aᅼ", num),
								183
							},
							{
								ClipboardData.b("\u1976ᱸࡺॼ᱾\ue480\uef82\ue984", num),
								184
							},
							{
								ClipboardData.b("Ṷ\u1778\u0f7aὼ\u137e", num),
								185
							},
							{
								ClipboardData.b("Ṷ൸\u1a7aർ", num),
								186
							},
							{
								ClipboardData.b("᭶ᡸࡺॼൾ\uee80\uf482", num),
								187
							},
							{
								ClipboardData.b("Ͷᡸ\u0b7a\u0f7c\u0b7e\ued80", num),
								188
							},
							{
								ClipboardData.b("Ͷ\u0b78፺\u197cൾ", num),
								189
							},
							{
								ClipboardData.b("Ͷ\u0b78ၺ\u187c\u1a7e\uf180", num),
								190
							},
							{
								ClipboardData.b("Ͷ\u0b78ॺᕼ", num),
								191
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\ue182", num),
								192
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\uef82", num),
								193
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\uf182", num),
								194
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\uf782", num),
								195
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\ue582\ue784", num),
								196
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\ue582\uf184", num),
								197
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\ue582\uf784", num),
								198
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0b7aᱼ᭾\ue580\ue582\ue984", num),
								199
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\ue380", num),
								200
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\ued80", num),
								201
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\uf380", num),
								202
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\uf580", num),
								203
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\ue780\ue182", num),
								204
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\ue780\uf782", num),
								205
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\ue780\uef82", num),
								206
							},
							{
								ClipboardData.b("Ͷ\u0b78ࡺർ᭾\ue780\uf182", num),
								207
							},
							{
								ClipboardData.b("Ͷ\u0b78\u177a\u187c\u197e\uf580", num),
								208
							},
							{
								ClipboardData.b("Ͷ\u0b78\u177a\u187c\u197e\uf580꺂", num),
								209
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0a7aṼ", num),
								210
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0a7aᅼ", num),
								211
							},
							{
								ClipboardData.b("Ͷ\u0b78\u0a7a\u0f7c", num),
								212
							},
							{
								ClipboardData.b("Ͷ\u0b78ᵺॼ౾횀\uea82\ue184\uf386\ue188", num),
								213
							},
							{
								ClipboardData.b("Ͷ\u0b78౺⩼ᙾ\ue580\uf782\ued84", num),
								214
							},
							{
								ClipboardData.b("ᑶᕸ㵺ᑼ\u0b7e햀\ue682ﶄ\uf386", num),
								215
							},
							{
								ClipboardData.b("ᑶᕸ㕺ቼ⡾\uf380\ue282\uf584", num),
								216
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\ued80", num),
								217
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\uf580", num),
								218
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\ue380", num),
								219
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\uf380", num),
								220
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\ue780\uef82", num),
								221
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\ue780\uf782", num),
								222
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\ue780\ue182", num),
								223
							},
							{
								ClipboardData.b("ᑶᕸ\u0b7aᱼ᭾\ue780\uf182", num),
								224
							},
							{
								ClipboardData.b("ᑶᕸᵺॼ౾횀\uea82\ue184\uf386\ue188", num),
								225
							},
							{
								ClipboardData.b("ᑶᕸ౺⩼ᙾ\ue580\uf782\ued84", num),
								226
							},
							{
								ClipboardData.b("ᑶᕸൺ\u187cൾ\uf580\ue282\ue984\uf386", num),
								227
							},
							{
								ClipboardData.b("ᑶᕸൺ\u187cൾ\uf580\ue282\ue984\ue486", num),
								228
							},
							{
								ClipboardData.b("ᑶᕸൺ\u187cൾ\uf580\ue282\ue984\ue586", num),
								229
							},
							{
								ClipboardData.b("ᑶᕸ\u0f7aռ\u137e\uf380\uf782\ue784", num),
								230
							},
							{
								ClipboardData.b("ᑶᕸ\u0f7aռ\u0b7e\ue380\uf182\ue984", num),
								231
							},
							{
								ClipboardData.b("ᑶᕸ\u0f7aռᵾ\uf580\uef82\uf784", num),
								232
							},
							{
								ClipboardData.b("ᑶᕸ\u0f7aռ\u137e\uf380\uf782\ue784\uf186", num),
								233
							},
							{
								ClipboardData.b("ᑶᕸ\u0f7aռ\u0b7e\ue380\uf182\ue984\uf186", num),
								234
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u0f7c᭾\uf380\uf782", num),
								235
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u0f7c᭾\uf380\uf182", num),
								236
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u0f7c᭾\uf380\uef82", num),
								237
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u0f7c᭾\uf380\ue182", num),
								238
							},
							{
								ClipboardData.b("Ͷ\u0b78\u197a\u0f7c᭾\uf380\ueb82", num),
								239
							},
							{
								ClipboardData.b("Ͷ\u0b78\u197a\u0f7c᭾\uf380\uf582", num),
								240
							},
							{
								ClipboardData.b("ᑶᕸ\u187aὼ\u0f7e\ue080\uf782", num),
								241
							},
							{
								ClipboardData.b("ᑶᕸࡺᕼ᭾\uef80\ue482\uf784\ue686ﺈ", num),
								242
							},
							{
								ClipboardData.b("ᑶᕸࡺᕼ᭾\uef80\ue482", num),
								243
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c\u177e\uee80\uf182\uec84ﶆ", num),
								244
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ued84\ue886ﮈ\ue28a\uf78c", num),
								245
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7cॾ\ue480\uf182\uf184", num),
								246
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\uf384\ue286ﮈﾊ", num),
								247
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c\u197e\ue580\uea82\ue484\ue086", num),
								248
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue384\ue386\ue088\uea8a\uea8c", num),
								249
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7cᵾ\ue580\uea82\ue484\ue086", num),
								250
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue784\ue386\ue088\uea8a\uea8c", num),
								251
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᱾\uf380\uec82\uf684\uf486", num),
								252
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue684\uf586\ue688\uf88aﺌ", num),
								253
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᭾\ue280\uf182\uea84\uf486愈", num),
								254
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue184\ue486ﮈ\ue48aﺌﲎ", num),
								255
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᭾\uea80\ueb82\uea84\uf586", num),
								256
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue184\uec86\ue188\ue48aﾌ", num),
								257
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᭾\uea80\uf582\ue084\uf586ﶈ", num),
								258
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue184\uec86ﾈ\uee8aﾌﮎ", num),
								259
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᭾\uea80\ue582\ue184\uee86\ue888\uec8a", num),
								260
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue184\uec86\uef88\uef8a\ue48c\uee8e\uf690", num),
								261
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᭾\uea80\ue182\ue184\uee86\ue888\uec8a", num),
								262
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue184\uec86\ueb88\uef8a\ue48c\uee8e\uf690", num),
								263
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᭾\uea80\ue082\uf784\ue886愈\uf88a", num),
								264
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue184\uec86\uea88力\ue28cﲎ\ue290", num),
								265
							},
							{
								ClipboardData.b("ᑶᕸ\u197a\u1a7c᭾\uea80\ue782\ue684\uf586\ue688\uf88aﺌ", num),
								266
							},
							{
								ClipboardData.b("նᡸ౺Ṽ\u137e\ue380\ue482\ue184\uec86\ued88\ue88aﾌ\ue08e\ue290\ue092", num),
								267
							},
							{
								ClipboardData.b("ᑶᕸൺၼ\u187e\ue780", num),
								268
							},
							{
								ClipboardData.b("ᑶᕸൺၼൾ\ue680", num),
								269
							},
							{
								ClipboardData.b("ᑶᕸᙺ\u1a7c\u197e", num),
								270
							},
							{
								ClipboardData.b("ᑶᕸᙺ\u0f7c\u187e", num),
								271
							},
							{
								ClipboardData.b("ᅶၸṺᅼ᭾", num),
								272
							},
							{
								ClipboardData.b("ᅶᕸὺᑼᅾ\uf280\uf782", num),
								273
							},
							{
								ClipboardData.b("ᅶᕸὺ\u0f7c౾\ued80\uf782", num),
								274
							},
							{
								ClipboardData.b("Ŷ", num),
								275
							},
							{
								ClipboardData.b("ᅶὸ\u0f7aѼ\u0f7e\ue480", num),
								276
							},
							{
								ClipboardData.b("ᅶὸ\u0b7a\u0f7cၾ\uf580", num),
								277
							},
							{
								ClipboardData.b("ᅶὸࡺᑼվ\ue480", num),
								278
							},
							{
								ClipboardData.b("ᅶὸॺ\u187c᱾\ue080\uef82\ue684", num),
								279
							},
							{
								ClipboardData.b("ᅶὸ፺ᱼ౾\ued80\uea82\uf684\uf386\ueb88\ue48a\uf58c", num),
								280
							},
							{
								ClipboardData.b("ᅶὸᙺᱼݾ\ued80\ue682\ueb84", num),
								281
							},
							{
								ClipboardData.b("ᅶὸ፺ർ౾", num),
								282
							},
							{
								ClipboardData.b("ᅶὸॺ\u187c౾", num),
								283
							},
							{
								ClipboardData.b("ᅶὸὺ\u187c\u197e\uf380\ue682\uf684", num),
								284
							},
							{
								ClipboardData.b("ݶᅸᙺ\u0f7c\u187e", num),
								285
							},
							{
								ClipboardData.b("ݶᅸ\u0b7a\u1a7c", num),
								286
							},
							{
								ClipboardData.b("ݶᅸ\u187aቼ\u137e", num),
								287
							},
							{
								ClipboardData.b("ݶ\u0f78ᙺ\u0f7c\u187e", num),
								288
							},
							{
								ClipboardData.b("ݶ\u0f78\u0b7a\u1a7c", num),
								289
							},
							{
								ClipboardData.b("ݶ\u0f78\u0b7aᱼൾ\ue080", num),
								290
							},
							{
								ClipboardData.b("ݶᙸࡺռൾ", num),
								291
							},
							{
								ClipboardData.b("ݶᙸࡺռ\u137e", num),
								292
							},
							{
								ClipboardData.b("ݶᙸࡺռ᱾", num),
								293
							},
							{
								ClipboardData.b("ݶᙸࡺռ", num),
								294
							},
							{
								ClipboardData.b("ݶᙸࡺѼ", num),
								295
							},
							{
								ClipboardData.b("ᙶ᭸ࡺ\u0a7c", num),
								296
							},
							{
								ClipboardData.b("ᙶ᭸ࡺᕼ", num),
								297
							},
							{
								ClipboardData.b("ᑶ᭸\u0b7aᱼ\u0b7e", num),
								298
							}
						};
						num3 = 252;
						continue;
					case 42:
						num3 = 165;
						continue;
					case 43:
						if (this.ᜣ().Format.IsBidi)
						{
							num3 = 355;
							continue;
						}
						goto IL_0A9E;
					case 44:
						goto IL_4E63;
					case 45:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 455;
							continue;
						}
						goto IL_0AE8;
					case 46:
						num3 = 163;
						continue;
					case 47:
						if (A_2 == ClipboardData.b("䙶", num))
						{
							num3 = 277;
							continue;
						}
						goto IL_0826;
					case 48:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 69;
							continue;
						}
						return;
					case 49:
						goto IL_265F;
					case 50:
						this.ស = this.ឞ.Peek();
						num3 = 44;
						continue;
					case 51:
						goto IL_4034;
					case 52:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 300;
							continue;
						}
						return;
					case 53:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 445;
							continue;
						}
						return;
					case 54:
						num3 = 406;
						continue;
					case 55:
						if (this.ᜣ() != null)
						{
							num3 = 184;
							continue;
						}
						return;
					case 56:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 28;
							continue;
						}
						return;
					case 57:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 166;
							continue;
						}
						return;
					case 58:
						goto IL_31D0;
					case 59:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 257;
							continue;
						}
						return;
					case 60:
						num3 = 443;
						continue;
					case 61:
						goto IL_516C;
					case 62:
						num3 = 246;
						continue;
					case 63:
						num3 = 364;
						continue;
					case 64:
						num3 = 307;
						continue;
					case 65:
						goto IL_312C;
					case 66:
						if (this.រ.ᜀ() == CheckBoxSizeType.Exactly)
						{
							num3 = 123;
							continue;
						}
						return;
					case 67:
					{
						int num7;
						switch (num7)
						{
						case 0:
							goto IL_490C;
						case 1:
							goto IL_4E68;
						case 2:
							goto IL_3C24;
						case 3:
							goto IL_30C1;
						case 4:
							goto IL_41F7;
						case 5:
							goto IL_0B73;
						default:
							num3 = 458;
							continue;
						}
						break;
					}
					case 68:
						num3 = 146;
						continue;
					case 69:
						num3 = 244;
						continue;
					case 70:
						if (this.ᝥ)
						{
							num3 = 42;
							continue;
						}
						num3 = 255;
						continue;
					case 71:
					{
						string text;
						if (Array.IndexOf<string>(this.ឤ, text) >= 0)
						{
							num3 = 238;
							continue;
						}
						goto IL_3A40;
					}
					case 72:
						goto IL_133C;
					case 73:
						if (this.ᜣ() != null)
						{
							num3 = 437;
							continue;
						}
						return;
					case 74:
						goto IL_1307;
					case 75:
						if (A_0.StartsWith(ClipboardData.b("Ͷ\u0b78\u197a\u0f7c᭾\uf380", num)))
						{
							num3 = 10;
							continue;
						}
						num3 = 424;
						continue;
					case 76:
						num3 = 415;
						continue;
					case 77:
						num3 = 335;
						continue;
					case 78:
						if (this.ᜣ() != null)
						{
							num3 = 440;
							continue;
						}
						return;
					case 79:
						num8 = float.Parse(A_2) / 2f;
						num3 = 211;
						continue;
					case 80:
						if (this.ᜣ().Format.IsBidi)
						{
							num3 = 370;
							continue;
						}
						goto IL_3E77;
					case 81:
						return;
					case 82:
						goto IL_0C2F;
					case 83:
					{
						float num9;
						if (num9 != 0f)
						{
							num3 = 242;
							continue;
						}
						goto IL_3F76;
					}
					case 84:
						if (this.ᜣ() != null)
						{
							num3 = 93;
							continue;
						}
						return;
					case 85:
						if (!this.ន)
						{
							num3 = 275;
							continue;
						}
						return;
					case 86:
						if (this.ᜣ().Format.IsBidi)
						{
							num3 = 185;
							continue;
						}
						goto IL_191D;
					case 87:
						num3 = 170;
						continue;
					case 88:
						num3 = 218;
						continue;
					case 89:
						goto IL_17C6;
					case 90:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 149;
							continue;
						}
						return;
					case 91:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 306;
							continue;
						}
						return;
					case 92:
						goto IL_0807;
					case 93:
						goto IL_33FA;
					case 94:
						num3 = 136;
						continue;
					case 95:
					{
						int num10;
						if (num10 == 0)
						{
							num3 = 65;
							continue;
						}
						return;
					}
					case 96:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 60;
							continue;
						}
						return;
					case 97:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 187;
							continue;
						}
						return;
					case 98:
						num3 = 319;
						continue;
					case 99:
						goto IL_4FD6;
					case 100:
						goto IL_4F2C;
					case 101:
						num3 = 15;
						continue;
					case 102:
						goto IL_0952;
					case 103:
						if (A_2 != null)
						{
							num3 = 105;
							continue;
						}
						goto IL_0AE8;
					case 104:
						goto IL_1391;
					case 105:
						num3 = 45;
						continue;
					case 106:
						if (A_2 != null)
						{
							num3 = 141;
							continue;
						}
						goto IL_3A5A;
					case 107:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 109;
							continue;
						}
						return;
					case 108:
						goto IL_12BC;
					case 109:
						num3 = 57;
						continue;
					case 110:
						if (!this.ន)
						{
							num3 = 395;
							continue;
						}
						return;
					case 111:
						num3 = 281;
						continue;
					case 112:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 129;
							continue;
						}
						return;
					case 113:
						num3 = 85;
						continue;
					case 114:
						num3 = 110;
						continue;
					case 115:
						num3 = 66;
						continue;
					case 116:
						if (this.\u1773.Count != 0)
						{
							num3 = 183;
							continue;
						}
						goto IL_1EE0;
					case 117:
						num3 = 259;
						continue;
					case 118:
						goto IL_3BB0;
					case 119:
						num3 = 330;
						continue;
					case 120:
						num3 = 91;
						continue;
					case 121:
						num3 = 428;
						continue;
					case 122:
						num3 = 362;
						continue;
					case 123:
						goto IL_4817;
					case 124:
						num3 = 374;
						continue;
					case 125:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 108;
							continue;
						}
						return;
					case 126:
						goto IL_38AF;
					case 127:
						goto IL_34F8;
					case 128:
						num3 = 391;
						continue;
					case 129:
						num3 = 161;
						continue;
					case 130:
						if (this.ᜣ().Format.IsBidi)
						{
							num3 = 240;
							continue;
						}
						goto IL_1C62;
					case 131:
						num3 = 219;
						continue;
					case 132:
						num3 = 159;
						continue;
					case 133:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 427;
							continue;
						}
						return;
					case 134:
						return;
					case 135:
						num3 = 403;
						continue;
					case 136:
						if (!this.ន)
						{
							num3 = 188;
							continue;
						}
						return;
					case 137:
						if (this.រ.ᜇ() == FormFieldType.CheckBox)
						{
							num3 = 292;
							continue;
						}
						goto IL_3F9F;
					case 138:
						if (!this.ᝌ)
						{
							num3 = 405;
							continue;
						}
						return;
					case 139:
						goto IL_0FED;
					case 140:
					{
						float num9;
						if (num9 >= 0f)
						{
							num3 = 413;
							continue;
						}
						goto IL_4170;
					}
					case 141:
						num3 = 278;
						continue;
					case 142:
						goto IL_427D;
					case 143:
						goto IL_14EB;
					case 144:
						goto IL_41C2;
					case 145:
						goto IL_3108;
					case 146:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 231;
							continue;
						}
						return;
					case 147:
						if (this.ᜤ() != null)
						{
							num3 = 366;
							continue;
						}
						return;
					case 148:
						this.ᜀ(this.ᜥ, this.ᜤ);
						num3 = 221;
						continue;
					case 149:
						num3 = 56;
						continue;
					case 150:
						if (A_0.StartsWith(ClipboardData.b("ݶṸᕺ", num)))
						{
							num3 = 439;
							continue;
						}
						num3 = 262;
						continue;
					case 151:
						if (Convert.ToInt32(A_2) == 1)
						{
							num3 = 205;
							continue;
						}
						return;
					case 152:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 154;
							continue;
						}
						return;
					case 153:
					{
						if (this.\u1775 > this.\u1773.Count)
						{
							num3 = 49;
							continue;
						}
						Dictionary<int, spr\u21B7>.Enumerator enumerator2 = this.\u1773.GetEnumerator();
						num3 = 186;
						continue;
					}
					case 154:
						goto IL_2C96;
					case 155:
						goto IL_252E;
					case 156:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 68;
							continue;
						}
						return;
					case 157:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 367;
							continue;
						}
						return;
					case 158:
						goto IL_1ECD;
					case 159:
						if (A_2 != string.Empty)
						{
							num3 = 237;
							continue;
						}
						return;
					case 160:
						goto IL_08B9;
					case 161:
						if (!this.ន)
						{
							num3 = 234;
							continue;
						}
						return;
					case 162:
						num3 = 285;
						continue;
					case 163:
						if (A_2 != null)
						{
							num3 = 35;
							continue;
						}
						goto IL_17B9;
					case 164:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 190;
							continue;
						}
						return;
					case 165:
						if (this.ᜍ.StartsWith(ClipboardData.b("ݶ\u0b78ᑺർ\u0b7e\uf880\uf382\ue084", num)))
						{
							num3 = 158;
							continue;
						}
						return;
					case 166:
						goto IL_414C;
					case 167:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 114;
							continue;
						}
						return;
					case 168:
						goto IL_11D5;
					case 169:
						num3 = 47;
						continue;
					case 170:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 227;
							continue;
						}
						return;
					case 171:
						if (!this.ᝌ)
						{
							num3 = 189;
							continue;
						}
						return;
					case 172:
						if (this.រ != null)
						{
							num3 = 162;
							continue;
						}
						return;
					case 173:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 139;
							continue;
						}
						return;
					case 174:
						goto IL_3D52;
					case 175:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 142;
							continue;
						}
						goto IL_0DE1;
					case 176:
						goto IL_1742;
					case 177:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 118;
							continue;
						}
						return;
					case 178:
						num3 = 352;
						continue;
					case 179:
						goto IL_09D8;
					case 180:
						if (this.ម >= 9)
						{
							num3 = 155;
							continue;
						}
						return;
					case 181:
					{
						int num11;
						if (spr᧓.\u1738.TryGetValue(A_1, out num11))
						{
							num3 = 230;
							continue;
						}
						goto IL_3779;
					}
					case 182:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 119;
							continue;
						}
						return;
					case 183:
						num3 = 153;
						continue;
					case 184:
						goto IL_15E9;
					case 185:
						goto IL_474C;
					case 186:
						goto IL_2BFA;
					case 187:
						num3 = 40;
						continue;
					case 188:
						num3 = 339;
						continue;
					case 189:
						goto IL_0883;
					case 190:
						goto IL_11AD;
					case 191:
						if (A_2 != string.Empty)
						{
							num3 = 347;
							continue;
						}
						return;
					case 192:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 94;
							continue;
						}
						return;
					case 193:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 226;
							continue;
						}
						return;
					case 194:
						if (A_2 != null)
						{
							num3 = 430;
							continue;
						}
						return;
					case 195:
						if (A_2 != null)
						{
							num3 = 222;
							continue;
						}
						goto IL_4DC0;
					case 196:
						num3 = 16;
						continue;
					case 197:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 144;
							continue;
						}
						return;
					case 198:
						if (this.ឞ.Count > 0)
						{
							num3 = 353;
							continue;
						}
						goto IL_0BC4;
					case 199:
						goto IL_3CB6;
					case 200:
						num3 = 282;
						continue;
					case 201:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 32;
							continue;
						}
						return;
					case 202:
						if (this.ᜣ() != null)
						{
							num3 = 438;
							continue;
						}
						return;
					case 203:
						goto IL_4B58;
					case 204:
					{
						int num12;
						switch (num12)
						{
						case 0:
							goto IL_3A2E;
						case 1:
							goto IL_1472;
						case 2:
							goto IL_4E27;
						case 3:
							goto IL_1AEB;
						default:
							num3 = 423;
							continue;
						}
						break;
					}
					case 205:
						goto IL_0EC5;
					case 206:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 121;
							continue;
						}
						return;
					case 207:
						if (this.\u177D)
						{
							num3 = 54;
							continue;
						}
						goto IL_295E;
					case 208:
						return;
					case 209:
						this.ᜀ(A_1, A_2);
						num3 = 31;
						continue;
					case 210:
						goto IL_40E4;
					case 211:
						goto IL_44A8;
					case 212:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 7;
							continue;
						}
						goto IL_4BC3;
					case 213:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 312;
							continue;
						}
						return;
					case 214:
						num3 = 288;
						continue;
					case 215:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 291;
							continue;
						}
						return;
					case 216:
						goto IL_292C;
					case 217:
						try
						{
							num3 = 4;
							for (;;)
							{
								switch (num3)
								{
								case 0:
									num3 = 1;
									continue;
								case 1:
									goto IL_28CD;
								case 2:
								{
									Dictionary<int, sprḬ>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num3 = 0;
										continue;
									}
									KeyValuePair<int, sprḬ> keyValuePair = enumerator.Current;
									num3 = 5;
									continue;
								}
								case 5:
								{
									int num4;
									KeyValuePair<int, sprḬ> keyValuePair;
									if (keyValuePair.Key == num4)
									{
										num3 = 6;
										continue;
									}
									break;
								}
								case 6:
								{
									KeyValuePair<int, sprḬ> keyValuePair;
									this.ᜤ.ᜈ = sprḬ.ᜀ(keyValuePair.Value);
									num3 = 3;
									continue;
								}
								}
								IL_287F:
								num3 = 2;
								continue;
								goto IL_287F;
							}
							IL_28CD:
							return;
						}
						finally
						{
							Dictionary<int, sprḬ>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_28E0;
					case 218:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 399;
							continue;
						}
						goto IL_4844;
					case 219:
						if (spr᧓.\u1738 == null)
						{
							num3 = 41;
							continue;
						}
						goto IL_2992;
					case 220:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 232;
							continue;
						}
						return;
					case 221:
						goto IL_3D02;
					case 222:
					{
						float num6 = float.Parse(A_2) / 2f;
						num3 = 283;
						continue;
					}
					case 223:
						num3 = 1;
						continue;
					case 224:
						if (A_2 != null)
						{
							num3 = 422;
							continue;
						}
						goto IL_3EB9;
					case 225:
						goto IL_368D;
					case 226:
						goto IL_494B;
					case 227:
						goto IL_1527;
					case 228:
						num3 = 182;
						continue;
					case 229:
						goto IL_1062;
					case 230:
						num3 = 434;
						continue;
					case 231:
						goto IL_52C2;
					case 232:
						num3 = 193;
						continue;
					case 233:
						if (A_2 != null)
						{
							num3 = 358;
							continue;
						}
						goto IL_0EF0;
					case 234:
						num3 = 408;
						continue;
					case 235:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 376;
							continue;
						}
						return;
					case 236:
						goto IL_3AA0;
					case 237:
						goto IL_4A07;
					case 238:
						this.ឌ = true;
						num3 = 450;
						continue;
					case 239:
						if (A_2 != string.Empty)
						{
							num3 = 115;
							continue;
						}
						return;
					case 240:
						goto IL_48A9;
					case 241:
						if (!this.ន)
						{
							num3 = 453;
							continue;
						}
						return;
					case 242:
					{
						float num9;
						this.ᜤ.ᜊ += Math.Abs(num9);
						num3 = 316;
						continue;
					}
					case 243:
						if (this.ᜥ() == RtfTableType.StyleSheet)
						{
							num3 = 433;
							continue;
						}
						num3 = 26;
						continue;
					case 244:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 27;
							continue;
						}
						return;
					case 245:
						return;
					case 246:
						if (A_2 != null)
						{
							num3 = 169;
							continue;
						}
						goto IL_0826;
					case 247:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 301;
							continue;
						}
						return;
					case 248:
						goto IL_3C8E;
					case 249:
						goto IL_0C61;
					case 250:
						num3 = 75;
						continue;
					case 251:
					{
						float num6;
						if (num6 < 0f)
						{
							num3 = 61;
							continue;
						}
						return;
					}
					case 252:
						goto IL_2992;
					case 253:
						if (!this.ᝌ)
						{
							num3 = 225;
							continue;
						}
						return;
					case 254:
						goto IL_3436;
					case 255:
						if (A_1 != null)
						{
							num3 = 131;
							continue;
						}
						goto IL_3779;
					case 256:
						if (this.រ != null)
						{
							num3 = 266;
							continue;
						}
						return;
					case 257:
						num3 = 20;
						continue;
					case 258:
						if (!this.ᝌ)
						{
							num3 = 168;
							continue;
						}
						return;
					case 259:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 356;
							continue;
						}
						goto IL_4318;
					case 260:
						goto IL_0DC4;
					case 261:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 179;
							continue;
						}
						return;
					case 262:
						if (!A_0.StartsWith(ClipboardData.b("ᕶ\u0b78ὺ\u0f7c", num)))
						{
							num3 = 250;
							continue;
						}
						goto IL_2F76;
					case 263:
						if (this.ᜣ() != null)
						{
							num3 = 351;
							continue;
						}
						return;
					case 264:
					{
						int num13;
						switch (num13)
						{
						case 0:
							goto IL_0AC8;
						case 1:
							goto IL_4C8E;
						case 2:
							goto IL_1CBA;
						case 3:
							goto IL_4151;
						default:
							num3 = 134;
							continue;
						}
						break;
					}
					case 265:
						if (A_2 != string.Empty)
						{
							num3 = 447;
							continue;
						}
						return;
					case 266:
						num3 = 334;
						continue;
					case 267:
						if (this.\u171B.ContainsKey(A_0))
						{
							num3 = 310;
							continue;
						}
						return;
					case 268:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 432;
							continue;
						}
						return;
					case 269:
						goto IL_0BBF;
					case 270:
						if (A_2 == ClipboardData.b("䙶", num))
						{
							num3 = 236;
							continue;
						}
						goto IL_17B9;
					case 271:
						goto IL_49AD;
					case 272:
						goto IL_1918;
					case 273:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 317;
							continue;
						}
						return;
					case 274:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 210;
							continue;
						}
						return;
					case 275:
						num3 = 138;
						continue;
					case 276:
						num3 = 274;
						continue;
					case 277:
						goto IL_48EC;
					case 278:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 280;
							continue;
						}
						goto IL_3A5A;
					case 279:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 120;
							continue;
						}
						return;
					case 280:
						goto IL_1BEC;
					case 281:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 341;
							continue;
						}
						goto IL_1E6F;
					case 282:
						if (!this.ន)
						{
							num3 = 124;
							continue;
						}
						return;
					case 283:
						goto IL_4DC0;
					case 284:
						if (A_2 != null)
						{
							num3 = 117;
							continue;
						}
						goto IL_4318;
					case 285:
						if (A_2 != null)
						{
							num3 = 62;
							continue;
						}
						goto IL_5179;
					case 286:
						if (A_2 != null)
						{
							num3 = 371;
							continue;
						}
						goto IL_142B;
					case 287:
						if (this.រ != null)
						{
							num3 = 63;
							continue;
						}
						return;
					case 288:
						if (A_2 == ClipboardData.b("䙶", num))
						{
							num3 = 160;
							continue;
						}
						return;
					case 289:
						if (A_2 != null)
						{
							num3 = 79;
							continue;
						}
						goto IL_2C65;
					case 290:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 113;
							continue;
						}
						return;
					case 291:
						goto IL_2D8C;
					case 292:
					{
						int num14 = Convert.ToInt32(A_2);
						num3 = 322;
						continue;
					}
					case 293:
						if (this.រ != null)
						{
							num3 = 214;
							continue;
						}
						return;
					case 294:
					{
						WidthType widthType;
						switch (widthType)
						{
						case WidthType.Percentage:
							goto IL_33FF;
						case WidthType.Twip:
							goto IL_2F98;
						default:
							num3 = 337;
							continue;
						}
						break;
					}
					case 295:
						if (this.\u177D)
						{
							num3 = 148;
							continue;
						}
						goto IL_524C;
					case 296:
						goto IL_0929;
					case 297:
						if (A_2 != null)
						{
							num3 = 46;
							continue;
						}
						goto IL_36D0;
					case 298:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 382;
							continue;
						}
						return;
					case 299:
						if (this.ᜣ() != null)
						{
							num3 = 414;
							continue;
						}
						return;
					case 300:
						goto IL_3218;
					case 301:
						num3 = 212;
						continue;
					case 302:
						goto IL_2F35;
					case 303:
						if (this.ᜣ() != null)
						{
							num3 = 304;
							continue;
						}
						return;
					case 304:
						goto IL_4313;
					case 305:
						return;
					case 306:
						goto IL_0F81;
					case 307:
						if (A_2 == ClipboardData.b("䙶", num))
						{
							num3 = 325;
							continue;
						}
						goto IL_4B10;
					case 308:
						this.\u1775++;
						num3 = 116;
						continue;
					case 309:
						if (this.ᜤ != null)
						{
							num3 = 2;
							continue;
						}
						return;
					case 310:
						goto IL_2DBA;
					case 311:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 411;
							continue;
						}
						return;
					case 312:
						num3 = 449;
						continue;
					case 313:
						goto IL_17C6;
					case 314:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 340;
							continue;
						}
						return;
					case 315:
						goto IL_0E9C;
					case 316:
						goto IL_3F76;
					case 317:
						goto IL_1DA2;
					case 318:
						num3 = 261;
						continue;
					case 319:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 34;
							continue;
						}
						return;
					case 320:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 452;
							continue;
						}
						return;
					case 321:
						goto IL_092E;
					case 322:
					{
						int num14;
						switch (num14)
						{
						case 0:
							goto IL_41EA;
						case 1:
							goto IL_2A1E;
						default:
							num3 = 245;
							continue;
						}
						break;
					}
					case 323:
						num3 = 207;
						continue;
					case 324:
						if (A_0.StartsWith(ClipboardData.b("᭶ၸᕺ\u187c", num)))
						{
							num3 = 296;
							continue;
						}
						num3 = 150;
						continue;
					case 325:
						goto IL_411A;
					case 326:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 336;
							continue;
						}
						return;
					case 327:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 23;
							continue;
						}
						return;
					case 328:
						if (this.ᜟ().Columns.Count > 1)
						{
							num3 = 17;
							continue;
						}
						return;
					case 329:
						if (A_2 != null)
						{
							num3 = 111;
							continue;
						}
						goto IL_1E6F;
					case 330:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 13;
							continue;
						}
						return;
					case 331:
						goto IL_2754;
					case 332:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 38;
							continue;
						}
						return;
					case 333:
						if (!this.ᝌ)
						{
							num3 = 308;
							continue;
						}
						return;
					case 334:
						if (A_2 != null)
						{
							num3 = 33;
							continue;
						}
						return;
					case 335:
						if (Convert.ToInt32(A_2) >= 9)
						{
							num3 = 122;
							continue;
						}
						goto IL_2810;
					case 336:
						num3 = 215;
						continue;
					case 337:
						return;
					case 338:
						goto IL_378C;
					case 339:
						if (!this.ᝌ)
						{
							num3 = 419;
							continue;
						}
						return;
					case 340:
						num3 = 241;
						continue;
					case 341:
						goto IL_2FE2;
					case 342:
						goto IL_4A71;
					case 343:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 76;
							continue;
						}
						return;
					case 344:
					{
						WidthType widthType2;
						switch (widthType2)
						{
						case WidthType.Percentage:
							goto IL_3257;
						case WidthType.Twip:
							goto IL_1707;
						default:
							num3 = 208;
							continue;
						}
						break;
					}
					case 345:
					{
						int num5;
						switch (num5)
						{
						case 0:
							goto IL_42E3;
						case 1:
							goto IL_4F5F;
						case 2:
							goto IL_48AE;
						default:
							num3 = 81;
							continue;
						}
						break;
					}
					case 346:
						if (this.ᜑ == ClipboardData.b("\u0c76", num))
						{
							num3 = 323;
							continue;
						}
						goto IL_4ECF;
					case 347:
						goto IL_4FB0;
					case 348:
					{
						int count = this.ᝫ.Count;
						num3 = 127;
						continue;
					}
					case 349:
						if (!this.ន)
						{
							num3 = 0;
							continue;
						}
						return;
					case 350:
						if (this.\u1719() != null)
						{
							num3 = 228;
							continue;
						}
						return;
					case 351:
						goto IL_47E9;
					case 352:
						if (A_2 != null)
						{
							num3 = 360;
							continue;
						}
						return;
					case 353:
						this.ស = this.ឞ.Peek();
						num3 = 448;
						continue;
					case 354:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 276;
							continue;
						}
						return;
					case 355:
						goto IL_3298;
					case 356:
						goto IL_4CCA;
					case 357:
						num3 = 389;
						continue;
					case 358:
						num15 = this.ᜂ(A_2);
						num3 = 92;
						continue;
					case 359:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 196;
							continue;
						}
						return;
					case 360:
						num3 = 191;
						continue;
					case 361:
						goto IL_3B23;
					case 362:
						if (Convert.ToInt32(A_2) <= 12)
						{
							num3 = 305;
							continue;
						}
						goto IL_2810;
					case 363:
						if (this.រ != null)
						{
							num3 = 18;
							continue;
						}
						return;
					case 364:
						if (A_2 != null)
						{
							num3 = 128;
							continue;
						}
						goto IL_152C;
					case 365:
						if (this.រ != null)
						{
							num3 = 3;
							continue;
						}
						return;
					case 366:
						goto IL_116E;
					case 367:
						num3 = 197;
						continue;
					case 368:
						goto IL_29FE;
					case 369:
						if (this.រ != null)
						{
							num3 = 378;
							continue;
						}
						return;
					case 370:
						goto IL_3DEF;
					case 371:
						num3 = 442;
						continue;
					case 372:
						if (this.ឞ.Count > 0)
						{
							num3 = 50;
							continue;
						}
						goto IL_4C0E;
					case 373:
						goto IL_2CC5;
					case 374:
						if (!this.ᝌ)
						{
							num3 = 199;
							continue;
						}
						return;
					case 375:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 87;
							continue;
						}
						return;
					case 376:
						num3 = 177;
						continue;
					case 377:
						goto IL_505E;
					case 378:
						num3 = 397;
						continue;
					case 379:
						if (this.រ != null)
						{
							num3 = 386;
							continue;
						}
						return;
					case 380:
						goto IL_1BC4;
					case 381:
						if (this.ᜥ() != RtfTableType.StyleSheet)
						{
							num3 = 101;
							continue;
						}
						return;
					case 382:
						goto IL_1C5D;
					case 383:
						goto IL_17EA;
					case 384:
						goto IL_101F;
					case 385:
						if (true)
						{
						}
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 98;
							continue;
						}
						return;
					case 386:
						num3 = 297;
						continue;
					case 387:
					{
						int num16;
						if (num16 >= Convert.ToInt32(A_2))
						{
							num3 = 383;
							continue;
						}
						float num17;
						this.ᜟ().AddColumn(num17, 36f);
						num16++;
						num3 = 89;
						continue;
					}
					case 388:
						if (!this.ᝌ)
						{
							num3 = 254;
							continue;
						}
						return;
					case 389:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 25;
							continue;
						}
						return;
					case 390:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 176;
							continue;
						}
						return;
					case 391:
						if (A_2 != null)
						{
							num3 = 64;
							continue;
						}
						goto IL_4B10;
					case 392:
						if (!this.\u1736)
						{
							num3 = 229;
							continue;
						}
						return;
					case 393:
						if (Convert.ToInt32(A_2) == 1)
						{
							num3 = 203;
							continue;
						}
						return;
					case 394:
						if (this.ᜣ() != null)
						{
							num3 = 331;
							continue;
						}
						return;
					case 395:
						num3 = 388;
						continue;
					case 396:
						goto IL_272C;
					case 397:
						if (A_2 != null)
						{
							num3 = 132;
							continue;
						}
						return;
					case 398:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 361;
							continue;
						}
						return;
					case 399:
						goto IL_385A;
					case 400:
						if (this.ᝪ.Count != 0)
						{
							num3 = 348;
							continue;
						}
						goto IL_1BF1;
					case 401:
						if (!this.ᝁ)
						{
							num3 = 260;
							continue;
						}
						return;
					case 402:
						if (this.ឣ < 4)
						{
							num3 = 209;
							continue;
						}
						goto IL_0FFC;
					case 403:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 380;
							continue;
						}
						return;
					case 404:
						if (!this.ឍ)
						{
							num3 = 435;
							continue;
						}
						goto IL_3A40;
					case 405:
						goto IL_155C;
					case 406:
						if (this.ᜥ == null)
						{
							num3 = 126;
							continue;
						}
						goto IL_295E;
					case 407:
						num3 = 4;
						continue;
					case 408:
						if (!this.ᝌ)
						{
							num3 = 145;
							continue;
						}
						return;
					case 409:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 135;
							continue;
						}
						return;
					case 410:
						if (!this.\u1736)
						{
							num3 = 373;
							continue;
						}
						return;
					case 411:
						num3 = 247;
						continue;
					case 412:
						if (this.ក)
						{
							num3 = 342;
							continue;
						}
						return;
					case 413:
						goto IL_3F9A;
					case 414:
						goto IL_3730;
					case 415:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 368;
							continue;
						}
						return;
					case 416:
						if (!this.ᝌ)
						{
							num3 = 315;
							continue;
						}
						return;
					case 417:
						if (this.ᜟ().Columns.Count >= Convert.ToInt32(A_2))
						{
							num3 = 100;
							continue;
						}
						return;
					case 418:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 357;
							continue;
						}
						return;
					case 419:
						goto IL_3059;
					case 420:
						if (!this.ក)
						{
							num3 = 396;
							continue;
						}
						num3 = 412;
						continue;
					case 421:
						goto IL_34C8;
					case 422:
					{
						float num9 = float.Parse(A_2) / 2f;
						num3 = 11;
						continue;
					}
					case 423:
						return;
					case 424:
						if (A_0.StartsWith(ClipboardData.b("Ŷᱸॺॼ", num)))
						{
							num3 = 302;
							continue;
						}
						num3 = 70;
						continue;
					case 425:
						if (this.ᜩ() != null)
						{
							num3 = 36;
							continue;
						}
						goto IL_3E89;
					case 426:
						if (this.ᜣ() != null)
						{
							num3 = 421;
							continue;
						}
						return;
					case 427:
						num3 = 398;
						continue;
					case 428:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 249;
							continue;
						}
						return;
					case 429:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 223;
							continue;
						}
						return;
					case 430:
						num3 = 239;
						continue;
					case 431:
						goto IL_198D;
					case 432:
						num3 = 201;
						continue;
					case 433:
						goto IL_4600;
					case 434:
					{
						int num11;
						switch (num11)
						{
						case 0:
							num3 = 243;
							continue;
						case 1:
						{
							float num17 = this.ᜃ(Convert.ToInt32(A_2));
							int num16 = 0;
							num3 = 313;
							continue;
						}
						case 2:
							num3 = 417;
							continue;
						case 3:
						case 4:
							goto IL_145F;
						case 5:
							this.ᜡ().Width = this.ᜂ(A_2);
							num3 = 328;
							continue;
						case 6:
						{
							int num7 = Convert.ToInt32(A_2);
							num3 = 67;
							continue;
						}
						case 7:
							goto IL_269F;
						case 8:
						{
							int num12 = Convert.ToInt32(A_2);
							num3 = 204;
							continue;
						}
						case 9:
							goto IL_5033;
						case 10:
							goto IL_4712;
						case 11:
							goto IL_6F66;
						case 12:
						case 13:
							goto IL_2FF8;
						case 14:
							goto IL_3692;
						case 15:
							goto IL_1834;
						case 16:
							goto IL_4282;
						case 17:
							goto IL_359A;
						case 18:
						case 19:
							goto IL_4536;
						case 20:
							num3 = 416;
							continue;
						case 21:
							num3 = 19;
							continue;
						case 22:
							goto IL_4C4C;
						case 23:
							num3 = 346;
							continue;
						case 24:
							goto IL_1EFB;
						case 25:
							goto IL_1B5D;
						case 26:
							num15 = 0f;
							num3 = 233;
							continue;
						case 27:
							num3 = 393;
							continue;
						case 28:
							goto IL_1770;
						case 29:
							num3 = 151;
							continue;
						case 30:
							num8 = 0f;
							num3 = 289;
							continue;
						case 31:
						{
							float num6 = 0f;
							num3 = 195;
							continue;
						}
						case 32:
						{
							float num9 = 0f;
							num3 = 224;
							continue;
						}
						case 33:
							goto IL_6F4A;
						case 34:
						{
							this.\u1777 = true;
							int num10 = Convert.ToInt32(A_2);
							num3 = 436;
							continue;
						}
						case 35:
							num3 = 267;
							continue;
						case 36:
						{
							int num18 = Convert.ToInt32(A_2);
							Dictionary<int, sprḬ>.Enumerator enumerator3 = this.\u171C.GetEnumerator();
							num3 = 51;
							continue;
						}
						case 37:
							num3 = 309;
							continue;
						case 38:
							num3 = 372;
							continue;
						case 39:
							num3 = 198;
							continue;
						case 40:
							goto IL_09F7;
						case 41:
							goto IL_4EBD;
						case 42:
							goto IL_3945;
						case 43:
							num3 = 80;
							continue;
						case 44:
							num3 = 130;
							continue;
						case 45:
							num3 = 52;
							continue;
						case 46:
							num3 = 314;
							continue;
						case 47:
							num3 = 192;
							continue;
						case 48:
							num3 = 290;
							continue;
						case 49:
							num3 = 53;
							continue;
						case 50:
						case 51:
							goto IL_28E0;
						case 52:
						case 53:
							num3 = 381;
							continue;
						case 54:
							num3 = 112;
							continue;
						case 55:
							num3 = 167;
							continue;
						case 56:
							num3 = 327;
							continue;
						case 57:
							goto IL_1872;
						case 58:
							goto IL_09DD;
						case 59:
						case 62:
						case 65:
						case 221:
						case 222:
						case 223:
						case 224:
							return;
						case 60:
							goto IL_4F6C;
						case 61:
							goto IL_2A03;
						case 63:
							goto IL_4CCF;
						case 64:
							goto IL_50DE;
						case 66:
							goto IL_0AB6;
						case 67:
							goto IL_0C66;
						case 68:
						case 69:
							goto IL_49D5;
						case 70:
							goto IL_3906;
						case 71:
							goto IL_1074;
						case 72:
							goto IL_0F86;
						case 73:
							goto IL_1ED2;
						case 74:
							goto IL_3AC8;
						case 75:
							goto IL_0F03;
						case 76:
							goto IL_2EF1;
						case 77:
							goto IL_2461;
						case 78:
							goto IL_3D1C;
						case 79:
							goto IL_305E;
						case 80:
							goto IL_39EE;
						case 81:
							goto IL_11DA;
						case 82:
							goto IL_1695;
						case 83:
							goto IL_0AD5;
						case 84:
							goto IL_26DF;
						case 85:
							goto IL_2F3A;
						case 86:
							goto IL_34FD;
						case 87:
							goto IL_1418;
						case 88:
							num3 = 329;
							continue;
						case 89:
							num3 = 106;
							continue;
						case 90:
							num3 = 284;
							continue;
						case 91:
							goto IL_5026;
						case 92:
							goto IL_39D0;
						case 93:
							num3 = 286;
							continue;
						case 94:
							goto IL_24E2;
						case 95:
							goto IL_1067;
						case 96:
							goto IL_099E;
						case 97:
							goto IL_0991;
						case 98:
							goto IL_3ABB;
						case 99:
							goto IL_0D0E;
						case 100:
							goto IL_43E3;
						case 101:
						case 102:
							goto IL_0D3E;
						case 103:
						case 104:
							goto IL_4EAA;
						case 105:
						case 106:
							goto IL_6F89;
						case 107:
						case 108:
							goto IL_46D7;
						case 109:
						case 110:
							goto IL_46BF;
						case 111:
						case 112:
							goto IL_0DC9;
						case 113:
							goto IL_4E14;
						case 114:
							goto IL_4C27;
						case 115:
							goto IL_2B2B;
						case 116:
						case 117:
							goto IL_16A8;
						case 118:
						case 119:
							goto IL_3539;
						case 120:
							goto IL_3F1C;
						case 121:
						{
							int num19 = Convert.ToInt32(A_2);
							Dictionary<int, sprḬ>.Enumerator enumerator4 = this.\u171C.GetEnumerator();
							num3 = 99;
							continue;
						}
						case 122:
							this.ᝃ = false;
							num3 = 392;
							continue;
						case 123:
							this.ᝃ = true;
							num3 = 410;
							continue;
						case 124:
							goto IL_3DF4;
						case 125:
							num3 = 22;
							continue;
						case 126:
							goto IL_3A67;
						case 127:
							goto IL_2DE2;
						case 128:
						case 129:
							goto IL_1CB3;
						case 130:
							num3 = 401;
							continue;
						case 131:
							goto IL_08E6;
						case 132:
							num3 = 86;
							continue;
						case 133:
							num3 = 43;
							continue;
						case 134:
							num3 = 21;
							continue;
						case 135:
							this.ម++;
							num3 = 180;
							continue;
						case 136:
							goto IL_1CC7;
						case 137:
							this.ᝍ = true;
							this.ᜣ().ListFormat.ApplyBulletStyle();
							this.ᜣ().ListFormat.ListLevelNumber = this.ម;
							num3 = 350;
							continue;
						case 138:
						{
							Dictionary<string, spr\u2165>.Enumerator enumerator5 = this.\u171B.GetEnumerator();
							num3 = 248;
							continue;
						}
						case 139:
							goto IL_25ED;
						case 140:
							num3 = 429;
							continue;
						case 141:
							num3 = 156;
							continue;
						case 142:
							num3 = 235;
							continue;
						case 143:
							num3 = 385;
							continue;
						case 144:
							num3 = 220;
							continue;
						case 145:
							num3 = 375;
							continue;
						case 146:
							num3 = 326;
							continue;
						case 147:
							num3 = 97;
							continue;
						case 148:
							num3 = 343;
							continue;
						case 149:
							num3 = 418;
							continue;
						case 150:
							num3 = 354;
							continue;
						case 151:
							num3 = 332;
							continue;
						case 152:
						case 153:
							num3 = 311;
							continue;
						case 154:
						case 155:
							num3 = 48;
							continue;
						case 156:
						case 157:
							num3 = 157;
							continue;
						case 158:
						case 159:
							num3 = 96;
							continue;
						case 160:
						case 161:
							num3 = 59;
							continue;
						case 162:
						case 163:
							num3 = 213;
							continue;
						case 164:
						case 165:
							num3 = 206;
							continue;
						case 166:
						case 167:
							num3 = 409;
							continue;
						case 168:
						case 169:
							num3 = 107;
							continue;
						case 170:
						case 171:
							num3 = 359;
							continue;
						case 172:
							num3 = 279;
							continue;
						case 173:
							num3 = 133;
							continue;
						case 174:
							num3 = 90;
							continue;
						case 175:
							num3 = 268;
							continue;
						case 176:
							num3 = 451;
							continue;
						case 177:
							goto IL_2B55;
						case 178:
							goto IL_4BDF;
						case 179:
							goto IL_4EE3;
						case 180:
						case 181:
							goto IL_0F4D;
						case 182:
							goto IL_14F0;
						case 183:
						case 184:
							this.ᜂ();
							this.ᜁ(this.ᜣ());
							num3 = 425;
							continue;
						case 185:
							goto IL_1229;
						case 186:
							num3 = 400;
							continue;
						case 187:
							goto IL_4EA2;
						case 188:
							goto IL_424D;
						case 189:
							num3 = 147;
							continue;
						case 190:
							goto IL_4950;
						case 191:
							goto IL_405A;
						case 192:
							goto IL_11ED;
						case 193:
							goto IL_4A0C;
						case 194:
							goto IL_080C;
						case 195:
							goto IL_13FE;
						case 196:
							num3 = 152;
							continue;
						case 197:
							num3 = 125;
							continue;
						case 198:
							num3 = 273;
							continue;
						case 199:
							num3 = 320;
							continue;
						case 200:
							goto IL_4DE9;
						case 201:
							goto IL_3D07;
						case 202:
							goto IL_2C50;
						case 203:
							goto IL_3E62;
						case 204:
							num3 = 298;
							continue;
						case 205:
							num3 = 5;
							continue;
						case 206:
							num3 = 164;
							continue;
						case 207:
							num3 = 173;
							continue;
						case 208:
							goto IL_1D5E;
						case 209:
							goto IL_4751;
						case 210:
							goto IL_3EE2;
						case 211:
							goto IL_1AFD;
						case 212:
							goto IL_18A8;
						case 213:
						{
							int num13 = Convert.ToInt32(A_2);
							num3 = 264;
							continue;
						}
						case 214:
						{
							num20 = (float)Convert.ToInt32(A_2);
							WidthType widthType2 = this.ᜫ().TableWidthType;
							num3 = 344;
							continue;
						}
						case 215:
							goto IL_4616;
						case 216:
							goto IL_0CCF;
						case 217:
							goto IL_2474;
						case 218:
							goto IL_4B95;
						case 219:
							goto IL_2ED9;
						case 220:
							goto IL_442A;
						case 225:
							goto IL_24E9;
						case 226:
						{
							num21 = (float)Convert.ToInt32(A_2);
							WidthType widthType = this.\u171B().TableCellWidthType;
							num3 = 294;
							continue;
						}
						case 227:
							goto IL_29C4;
						case 228:
							goto IL_1AAC;
						case 229:
							goto IL_48F1;
						case 230:
							goto IL_0B66;
						case 231:
							goto IL_3791;
						case 232:
							goto IL_0DFD;
						case 233:
							goto IL_10CB;
						case 234:
							goto IL_4C53;
						case 235:
							goto IL_1F4A;
						case 236:
							goto IL_112E;
						case 237:
							goto IL_1F2D;
						case 238:
							goto IL_1D2D;
						case 239:
							goto IL_1A8B;
						case 240:
							goto IL_2BAB;
						case 241:
						{
							int num22 = Convert.ToInt32(A_2);
							Dictionary<int, sprḬ>.Enumerator enumerator6 = this.\u171C.GetEnumerator();
							num3 = 143;
							continue;
						}
						case 242:
						case 243:
							goto IL_417D;
						case 244:
						case 245:
							goto IL_1E7C;
						case 246:
						case 247:
							goto IL_48FE;
						case 248:
						case 249:
							goto IL_50AD;
						case 250:
						case 251:
							goto IL_07E4;
						case 252:
						case 253:
							goto IL_2664;
						case 254:
						case 255:
							goto IL_1B37;
						case 256:
						case 257:
							goto IL_387E;
						case 258:
						case 259:
							goto IL_3B28;
						case 260:
						case 261:
							goto IL_18B5;
						case 262:
						case 263:
							goto IL_0A09;
						case 264:
						case 265:
							goto IL_0BE3;
						case 266:
						case 267:
							goto IL_1999;
						case 268:
							goto IL_121C;
						case 269:
							goto IL_4E39;
						case 270:
							goto IL_324A;
						case 271:
							goto IL_0BF2;
						case 272:
							num3 = 420;
							continue;
						case 273:
							goto IL_34CD;
						case 274:
							num3 = 404;
							continue;
						case 275:
							num3 = 103;
							continue;
						case 276:
							num3 = 363;
							continue;
						case 277:
							num3 = 293;
							continue;
						case 278:
							num3 = 287;
							continue;
						case 279:
							num3 = 379;
							continue;
						case 280:
							num3 = 172;
							continue;
						case 281:
							num3 = 24;
							continue;
						case 282:
							num3 = 365;
							continue;
						case 283:
							num3 = 369;
							continue;
						case 284:
							num3 = 256;
							continue;
						case 285:
							num3 = 426;
							continue;
						case 286:
							num3 = 9;
							continue;
						case 287:
							num3 = 84;
							continue;
						case 288:
							num3 = 55;
							continue;
						case 289:
							num3 = 263;
							continue;
						case 290:
							num3 = 73;
							continue;
						case 291:
							num3 = 299;
							continue;
						case 292:
							num3 = 202;
							continue;
						case 293:
							num3 = 303;
							continue;
						case 294:
							num3 = 78;
							continue;
						case 295:
							num3 = 446;
							continue;
						case 296:
							num3 = 441;
							continue;
						case 297:
							num3 = 394;
							continue;
						case 298:
						{
							int num23 = Convert.ToInt32(A_2);
							Dictionary<int, sprḬ>.Enumerator enumerator7 = this.\u171C.GetEnumerator();
							num3 = 6;
							continue;
						}
						default:
							num3 = 407;
							continue;
						}
						break;
					}
					case 435:
					{
						string text = this.ᜈ(this.ខ.Trim());
						num3 = 71;
						continue;
					}
					case 436:
					{
						int num10;
						if (num10 == 1)
						{
							num3 = 82;
							continue;
						}
						num3 = 95;
						continue;
					}
					case 437:
						goto IL_46BA;
					case 438:
						goto IL_08E1;
					case 439:
						goto IL_52F8;
					case 440:
						goto IL_1AE6;
					case 441:
						if (this.ᜣ() != null)
						{
							num3 = 216;
							continue;
						}
						return;
					case 442:
						if (Convert.ToInt32(A_2) == 0)
						{
							num3 = 174;
							continue;
						}
						goto IL_142B;
					case 443:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 88;
							continue;
						}
						return;
					case 444:
					{
						float num6;
						if (num6 != 0f)
						{
							num3 = 29;
							continue;
						}
						goto IL_092E;
					}
					case 445:
						num3 = 30;
						continue;
					case 446:
						if (this.ᜣ() != null)
						{
							num3 = 456;
							continue;
						}
						return;
					case 447:
						num3 = 137;
						continue;
					case 448:
						goto IL_07DF;
					case 449:
						if (this.ᜣ().ListFormat.CurrentListLevel != null)
						{
							num3 = 269;
							continue;
						}
						return;
					case 450:
						goto IL_12D4;
					case 451:
						if (this.ᜣ().ListFormat != null)
						{
							num3 = 318;
							continue;
						}
						return;
					case 452:
						goto IL_07A1;
					case 453:
						num3 = 171;
						continue;
					case 454:
						num3 = 253;
						continue;
					case 455:
						goto IL_4C09;
					case 456:
						goto IL_3C00;
					case 457:
						if (this.\u1736)
						{
							num3 = 384;
							continue;
						}
						num3 = 324;
						continue;
					case 458:
						return;
					}
					break;
					IL_092E:
					num3 = 37;
					continue;
					IL_0FFC:
					num3 = 457;
					continue;
					IL_17C6:
					num3 = 387;
					continue;
					IL_28E0:
					num3 = 39;
					continue;
					IL_295E:
					this.ᜤ = this.ᜀ();
					num3 = 295;
					continue;
					IL_2992:
					num3 = 181;
					continue;
					IL_3779:
					this.ᜅ(A_0);
					num3 = 338;
					continue;
					IL_3EB9:
					num3 = 83;
					continue;
					IL_3F76:
					num3 = 140;
					continue;
					IL_4DC0:
					num3 = 444;
				}
			}
			IL_07A1:
			this.ᜫ().Paddings.Left = 0f;
			return;
			IL_07DF:
			goto IL_0BC4;
			IL_07E4:
			this.\u171B().TextureStyle = TextureStyle.TextureDiagonalUp;
			return;
			IL_0807:
			goto IL_0EF0;
			IL_080C:
			num2 = this.ᜂ(A_2);
			this.ᜫ().Paddings.Right = num2;
			return;
			IL_0826:
			this.រ.ᜂ(false);
			return;
			IL_0883:
			this.ᜠ().ᜀ(TabJustification.Centered);
			return;
			IL_08B9:
			this.រ.ᜀ(false);
			return;
			IL_08E1:
			this.ᜣ().Format.FrameX = 0;
			return;
			IL_08E6:
			this.ᜣ().Format.IsBidi = true;
			return;
			IL_0929:
			this.ᜈ(A_0, A_1, A_2);
			return;
			IL_0952:
			this.ᜤ.\u1717 = SubSuperScript.SuperScript;
			return;
			IL_0991:
			this.ᜟ().BreakCode = SectionBreakType.NewPage;
			return;
			IL_099E:
			this.ᜟ().BreakCode = SectionBreakType.NewColumn;
			return;
			IL_09D8:
			this.ᜣ().ListFormat.ContinueListNumbering();
			this.ᜣ().ListFormat.CurrentListLevel.NoLevelText = true;
			return;
			IL_09DD:
			num2 = this.ᜂ(A_2);
			this.ᜣ().Format.FirstLineIndent = num2;
			return;
			IL_09F7:
			this.ឞ.Push(Convert.ToInt32(A_2));
			return;
			IL_0A09:
			this.\u171B().TextureStyle = TextureStyle.TextureDarkDiagonalUp;
			return;
			IL_0A9E:
			this.ᜣ().Format.RightIndent = this.ᜂ(A_2);
			return;
			IL_0AB6:
			this.ᜣ().Format.Keep = true;
			return;
			IL_0AC8:
			this.ᜫ().TableWidthType = WidthType.None;
			return;
			IL_0AD5:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDiagonalCross;
			return;
			IL_0AE8:
			this.ᜤ.\u1716 = true;
			return;
			IL_0B66:
			this.\u171B().TextDirection = TextDirection.LeftToRight;
			return;
			IL_0B73:
			this.ᜣ.ViewSetup.DocumentViewType = DocumentViewType.OutlineLayout;
			return;
			IL_0BBF:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.Dash;
			return;
			IL_0BC4:
			string text2 = ((char)(65536 - Convert.ToInt32(A_2))).ToString();
			this.ᜊ(text2);
			return;
			IL_0BE3:
			this.\u171B().TextureStyle = TextureStyle.TextureDarkCross;
			return;
			IL_0BF2:
			this.\u171B().HorizontalMerge = CellMerge.Continue;
			return;
			IL_0C2F:
			this.ᜣ().Format.LineSpacingRule = LineSpacingRule.Multiple;
			return;
			IL_0C61:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.Wavy;
			return;
			IL_0C66:
			this.ᜣ().Format.KeepFollow = true;
			return;
			IL_0CCF:
			this.\u171B().TextWrap = false;
			return;
			IL_0D0E:
			this.ᜟ().BreakCode = SectionBreakType.Oddpage;
			return;
			IL_0D3E:
			this.ᝄ.ᜀ(this.ᜂ(A_2));
			return;
			IL_0DC4:
			this.ᜀ(A_0, A_1, A_2, this.ᜣ().ListFormat);
			this.ᝍ = true;
			return;
			IL_0DC9:
			this.ᝄ.ᜋ.Height = this.ᜂ(A_2);
			return;
			IL_0DE1:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.Italic = true;
			return;
			IL_0DFD:
			this.\u171B().TextDirection = TextDirection.TopToBottomRotated;
			return;
			IL_0E9C:
			this.ᜆ();
			return;
			IL_0EC5:
			this.ᜣ().Format.IsSpacingBeforeAuto = true;
			return;
			IL_0EF0:
			this.ᜣ().Format.AfterSpacing = num15;
			return;
			IL_0F03:
			this.ᜣ().Format.TextureStyle = this.ᜂ(Convert.ToInt32(A_2));
			return;
			IL_0F4D:
			this.ᜃ();
			return;
			IL_0F81:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.FontSize = (float)(Convert.ToInt32(A_2) / 2);
			return;
			IL_0F86:
			this.ᜣ().Format.IsWidowControl = true;
			return;
			IL_0FC5:
			this.ᜣ().ListFormat.ListLevelNumber = Convert.ToInt32(A_2);
			return;
			IL_0FED:
			this.ᜫ().CellSpacing = 0f;
			return;
			IL_101F:
			this.ᜃ(A_0, A_1, A_2);
			return;
			IL_1062:
			this.ᜩ.Push(ClipboardData.b("\u0c76", num));
			this.\u1736 = true;
			this.ᜦ = new sprᭊ.ᜁ();
			return;
			IL_1067:
			this.ᜟ().BreakCode = SectionBreakType.NoBreak;
			return;
			IL_1074:
			this.ᜣ().Format.IsContextualSpacing = true;
			return;
			IL_10CB:
			this.\u171B().TextDirection = TextDirection.LeftToRightRotated;
			return;
			IL_112E:
			this.\u1735 = true;
			this.\u1732 = false;
			this.\u1733 = false;
			this.\u1734 = false;
			return;
			IL_116E:
			this.ᜤ().IsHeader = true;
			return;
			IL_11AD:
			this.ᜫ().CellSpacing = 0f;
			return;
			IL_11D5:
			this.ᜠ().ᜀ(TabLeader.Hyphenated);
			return;
			IL_11DA:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDarkHorizontal;
			return;
			IL_11ED:
			this.ᜫ().Paddings.Bottom = num2;
			return;
			IL_121C:
			this.\u171B().VerticalMerge = CellMerge.Start;
			return;
			IL_1229:
			this.ᝩ = true;
			this.\u1754 = true;
			this.ᝤ = 1;
			return;
			IL_12BC:
			this.ᜫ().Paddings.Top = 0f;
			return;
			IL_12D4:
			goto IL_3A40;
			IL_1307:
			this.ᜣ().ApplyStyle(this.ᝊ[this.ᜍ].Name);
			return;
			IL_133C:
			goto IL_3E89;
			IL_1391:
			this.ᜣ().ListFormat.CurrentListLevel.PatternType = ListPatternType.Ordinal;
			return;
			IL_13FE:
			num2 = this.ᜂ(A_2);
			this.ᜫ().Paddings.Top = num2;
			return;
			IL_1418:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureVertical;
			return;
			IL_142B:
			this.ᜤ.ᜆ = sprᭊ.ThreeState.True;
			return;
			IL_1459:
			try
			{
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						Dictionary<int, sprḬ>.Enumerator enumerator7;
						if (!enumerator7.MoveNext())
						{
							num3 = 5;
							continue;
						}
						KeyValuePair<int, sprḬ> keyValuePair2 = enumerator7.Current;
						num3 = 6;
						continue;
					}
					case 1:
					{
						KeyValuePair<int, sprḬ> keyValuePair2;
						this.ᜣ().Format.BackColor = sprḬ.ᜀ(keyValuePair2.Value);
						num3 = 4;
						continue;
					}
					case 3:
						goto IL_43D0;
					case 5:
						num3 = 3;
						continue;
					case 6:
					{
						int num23;
						KeyValuePair<int, sprḬ> keyValuePair2;
						if (keyValuePair2.Key == num23)
						{
							num3 = 1;
							continue;
						}
						break;
					}
					}
					IL_43A4:
					num3 = 0;
					continue;
					goto IL_43A4;
				}
				IL_43D0:
				return;
			}
			finally
			{
				Dictionary<int, sprḬ>.Enumerator enumerator7;
				((IDisposable)enumerator7).Dispose();
			}
			goto IL_43E3;
			IL_145F:
			this.ᜡ().Space = this.ᜂ(A_2);
			return;
			IL_1472:
			this.ᜣ.ViewSetup.ZoomType = ZoomType.FullPage;
			return;
			IL_14EB:
			try
			{
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_1E5C;
					case 1:
					{
						Dictionary<int, sprḬ>.Enumerator enumerator6;
						if (!enumerator6.MoveNext())
						{
							num3 = 2;
							continue;
						}
						KeyValuePair<int, sprḬ> keyValuePair3 = enumerator6.Current;
						num3 = 6;
						continue;
					}
					case 2:
						goto IL_1E50;
					case 4:
						goto IL_1E50;
					case 5:
					{
						KeyValuePair<int, sprḬ> keyValuePair3;
						this.ᜁ(keyValuePair3.Value);
						this.\u171B().BackColor = this.ᜪ().ᜃ();
						num3 = 4;
						continue;
					}
					case 6:
					{
						int num22;
						KeyValuePair<int, sprḬ> keyValuePair3;
						if (keyValuePair3.Key == num22)
						{
							num3 = 5;
							continue;
						}
						break;
					}
					}
					IL_1DD7:
					num3 = 1;
					continue;
					goto IL_1DD7;
					IL_1E50:
					num3 = 0;
				}
				IL_1E5C:
				return;
			}
			finally
			{
				Dictionary<int, sprḬ>.Enumerator enumerator6;
				((IDisposable)enumerator6).Dispose();
			}
			goto IL_1E6F;
			IL_14F0:
			this.ᜄ(A_0, A_1, A_2);
			return;
			IL_1527:
			this.ᜣ().ListFormat.CurrentListLevel.PatternType = ListPatternType.UpLetter;
			return;
			IL_152C:
			this.រ.ᜀ(CheckBoxSizeType.Exactly);
			return;
			IL_155C:
			this.ᜠ().ᜀ(TabJustification.Decimal);
			return;
			IL_158E:
			this.ᜣ().ListFormat.CurrentListLevel.BulletCharacter = this.\u1719().BulletCharacter;
			return;
			IL_15E9:
			this.ᜣ().Format.FrameVerticalPos = 0;
			this.ᜣ().Format.IsFrame = true;
			return;
			IL_1695:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDarkVertical;
			return;
			IL_16A8:
			this.ᝀ = this.ᜣ().AppendText(ClipboardData.b("偶", num));
			this.ᜀ(this.ᝀ.CharacterFormat, this.ᜤ);
			return;
			IL_1707:
			this.ᜫ().TableWidth = num20;
			return;
			IL_1742:
			this.ᜣ().ListFormat.CurrentListLevel.TabSpaceAfter = this.ᜂ(A_2);
			return;
			IL_1770:
			float num24 = this.ᜂ(A_2);
			this.ᜣ().Format.BeforeSpacing = num24;
			return;
			IL_17B9:
			this.រ.ᜃ(false);
			return;
			IL_17EA:
			this.ᜀ(this.ᜟ().Columns[0]);
			return;
			IL_1834:
			this.\u175A = true;
			this.ᜫ.Push(ClipboardData.b("\u0c76", num));
			this.\u175C = HeaderFooterType.HeaderFirstPage;
			this.ᝢ = this.ᜟ().HeadersFooters.FirstPageHeader;
			return;
			IL_1872:
			num2 = this.ᜂ(A_2);
			this.ᜣ().Format.FirstLineIndent = -num2;
			return;
			IL_18A8:
			this.ᜫ().HorizontalAlignment = RowAlignment.Right;
			return;
			IL_18B5:
			this.\u171B().TextureStyle = TextureStyle.TextureDarkDiagonalDown;
			return;
			IL_1918:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.Dotted;
			return;
			IL_191D:
			this.ᜣ().Format.LeftIndent = this.ᜂ(A_2);
			return;
			IL_198D:
			this.ᜣ().Format.FrameHorizontalPos = 2;
			this.ᜣ().Format.IsFrame = true;
			return;
			IL_1999:
			this.\u171B().TextureStyle = TextureStyle.TextureDarkDiagonalCross;
			return;
			IL_19FC:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.Bold = false;
			return;
			IL_1A4C:
			this.ᜫ().CellSpacing = 0f;
			return;
			IL_1A8B:
			this.\u1737 = true;
			this.\u1738 = false;
			return;
			IL_1AAC:
			this.\u171B().VerticalAlignment = VerticalAlignment.Middle;
			return;
			IL_1AE6:
			this.ᜣ().Format.FrameX = (short)int.Parse(A_2);
			return;
			IL_1AEB:
			this.ᜣ.ViewSetup.ZoomType = ZoomType.TextFit;
			return;
			IL_1AFD:
			this.ᜫ().HorizontalAlignment = RowAlignment.Left;
			return;
			IL_1B37:
			this.\u171B().TextureStyle = TextureStyle.TextureDiagonalCross;
			return;
			IL_1B5D:
			this.ᜤ.\u1715 = true;
			return;
			IL_1BC4:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.Double;
			return;
			IL_1BEC:
			this.ᜤ.ᜄ = sprᭊ.ThreeState.False;
			return;
			IL_1BF1:
			this.ᝤ = Convert.ToInt32(A_2);
			return;
			IL_1C5D:
			this.ᜫ().CellSpacing = 0f;
			return;
			IL_1C62:
			this.ᜣ().Format.HorizontalAlignment = HorizontalAlignment.Right;
			return;
			IL_1CB3:
			this.ᜈ();
			return;
			IL_1CBA:
			this.ᜫ().TableWidthType = WidthType.Percentage;
			return;
			IL_1CC7:
			this.ᜡ.ListFormat.ApplyBulletStyle();
			return;
			IL_1D2D:
			this.\u1733 = true;
			this.\u1734 = false;
			this.\u1735 = false;
			this.\u1732 = false;
			return;
			IL_1D5E:
			num2 = this.ᜂ(A_2);
			this.\u177B = Convert.ToInt32(A_2);
			this.ᜫ().LeftIndent = num2;
			return;
			IL_1DA2:
			this.ᜫ().Paddings.Right = 0f;
			return;
			IL_1E6F:
			this.ᜤ.ᜃ = sprᭊ.ThreeState.True;
			return;
			IL_1E7C:
			this.\u171B().TextureStyle = TextureStyle.TextureHorizontal;
			return;
			IL_1ECD:
			this.ᝨ = (Spire.CompoundFile.Doc.PropertyType)Convert.ToInt64(A_2);
			return;
			IL_1ED2:
			this.ᜣ().AppendBreak(BreakType.PageBreak);
			return;
			IL_1EE0:
			this.ᜣ().AppendText(ClipboardData.b("繶", num));
			return;
			IL_1EFB:
			this.ᜤ.\u1713 = sprᭊ.ThreeState.False;
			return;
			IL_1F2D:
			this.\u1734 = true;
			this.\u1735 = false;
			this.\u1732 = false;
			this.\u1733 = false;
			return;
			IL_1F4A:
			this.\u1732 = true;
			this.\u1733 = false;
			this.\u1734 = false;
			this.\u1735 = false;
			return;
			IL_2461:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDarkCross;
			return;
			IL_2474:
			this.\u171B().Paddings.Left = this.ᜂ(A_2);
			return;
			IL_24E2:
			this.ᜅ();
			return;
			IL_24E9:
			this.\u171B().TableCellWidthType = (WidthType)Convert.ToInt32(A_2);
			return;
			IL_252E:
			this.ម = 0;
			return;
			IL_25ED:
			this.ᝍ = true;
			this.ᜣ().ListFormat.ApplyNumberedStyle();
			this.ᜣ().ListFormat.ListLevelNumber = this.ម;
			this.ᜣ().ListFormat.CurrentListLevel.NumberSufix = null;
			return;
			IL_265F:
			goto IL_1EE0;
			IL_2664:
			this.\u171B().TextureStyle = TextureStyle.TextureCross;
			return;
			IL_269F:
			this.ᜣ.ViewSetup.ZoomPercent = Convert.ToInt32(A_2);
			return;
			IL_26DF:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDiagonalDown;
			return;
			IL_272C:
			this.ឆ.Clear();
			this.ក = true;
			this.ច = null;
			this.ឆ.Push(ClipboardData.b("\u0c76", num));
			return;
			IL_2754:
			this.ᜣ().Format.FrameHeight = (short)int.Parse(A_2);
			return;
			IL_2810:
			this.ᜣ().ListFormat.ListLevelNumber = Convert.ToInt32(A_2);
			return;
			IL_292C:
			this.ᜣ().Format.FrameWidth = (short)int.Parse(A_2);
			return;
			IL_29C4:
			this.\u171B().VerticalAlignment = VerticalAlignment.Top;
			return;
			IL_29FE:
			this.ᜣ().ListFormat.CurrentListLevel.PatternType = ListPatternType.OrdinalText;
			return;
			IL_2A03:
			num2 = this.ᜂ(A_2);
			this.ᜣ().Format.LeftIndent = -num2;
			return;
			IL_2A1E:
			this.រ.ᜁ(true);
			return;
			IL_2B2B:
			this.ᝄ.ᜉ = this.ᜂ(A_2);
			return;
			IL_2B55:
			this.ញ = true;
			this.ជ.Push(ClipboardData.b("\u0c76", num));
			return;
			IL_2BAB:
			this.\u1738 = true;
			this.\u1737 = false;
			return;
			IL_2BFA:
			try
			{
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 1:
					{
						Dictionary<int, spr\u21B7>.Enumerator enumerator2;
						if (!enumerator2.MoveNext())
						{
							num3 = 2;
							continue;
						}
						KeyValuePair<int, spr\u21B7> keyValuePair4 = enumerator2.Current;
						num3 = 3;
						continue;
					}
					case 2:
						num3 = 6;
						continue;
					case 3:
					{
						KeyValuePair<int, spr\u21B7> keyValuePair4;
						if (keyValuePair4.Key == this.\u1775)
						{
							num3 = 4;
							continue;
						}
						break;
					}
					case 4:
					{
						KeyValuePair<int, spr\u21B7> keyValuePair4;
						this.ᜣ().Format.Tabs.AddTab(keyValuePair4.Value.ᜀ(), keyValuePair4.Value.ᜂ(), keyValuePair4.Value.ᜁ());
						this.ᜣ().AppendText(ClipboardData.b("繶", num));
						num3 = 5;
						continue;
					}
					case 6:
						goto IL_2B18;
					}
					IL_2A5B:
					num3 = 1;
					continue;
					goto IL_2A5B;
				}
				IL_2B18:
				return;
			}
			finally
			{
				Dictionary<int, spr\u21B7>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			goto IL_2B2B;
			IL_2C50:
			num2 = this.ᜂ(A_2);
			this.ᜫ().CellSpacing = num2;
			return;
			IL_2C65:
			this.ᜤ.ᜊ = num8;
			return;
			IL_2C96:
			this.ᜫ().Paddings.Bottom = 0f;
			return;
			IL_2CC5:
			this.ᜩ.Push(ClipboardData.b("\u0c76", num));
			this.\u1736 = true;
			this.ᜦ = new sprᭊ.ᜁ();
			return;
			IL_2CF7:
			this.ᜣ().ListFormat.CurrentListLevel.NumberSufix = ClipboardData.b("奶", num);
			return;
			IL_2D8C:
			this.ᜣ().ListFormat.CurrentListLevel.PatternType = ListPatternType.LowLetter;
			return;
			IL_2DBA:
			this.ᜁ(this.\u171B[A_0]);
			this.ᜤ.ᜉ = this.\u171E().ᜃ();
			this.ᜤ.\u1718 = this.\u171E().ᜂ();
			return;
			IL_2DE2:
			this.\u1759 = true;
			return;
			IL_2ED9:
			this.\u171B().Paddings.Bottom = this.ᜂ(A_2);
			return;
			IL_2EF1:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureCross;
			return;
			IL_2F35:
			this.ᜂ(A_0, A_1, A_2);
			return;
			IL_2F3A:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDiagonalUp;
			return;
			IL_2F76:
			this.ᜀ(A_0, A_1, A_2);
			return;
			IL_2F98:
			this.\u177C = true;
			this.\u171B().CellWidth = this.ᜂ(A_2);
			this.\u171B().TableCellWidth = num21;
			return;
			IL_2FE2:
			this.ᜤ.ᜃ = sprᭊ.ThreeState.False;
			return;
			IL_2FF8:
			this.\u175A = true;
			this.ᜫ.Push(ClipboardData.b("\u0c76", num));
			this.\u175C = HeaderFooterType.HeaderOdd;
			this.ᝢ = this.ᜟ().HeadersFooters.OddHeader;
			return;
			IL_3059:
			this.ᜠ().ᜀ(TabJustification.Right);
			return;
			IL_305E:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDarkDiagonalDown;
			return;
			IL_30C1:
			this.ᜣ.ViewSetup.DocumentViewType = DocumentViewType.PrintLayout;
			return;
			IL_3108:
			this.ᜠ().ᜀ(TabLeader.Single);
			return;
			IL_312C:
			this.ᜣ().Format.LineSpacingRule = LineSpacingRule.AtLeast;
			return;
			IL_31D0:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.None;
			return;
			IL_3218:
			this.ᜠ().ᜀ(this.ᜂ(A_2));
			this.\u1773.Add(++this.\u1776, this.\u1774);
			this.ᜀ(new spr\u21B7());
			return;
			IL_324A:
			this.\u171B().HorizontalMerge = CellMerge.Start;
			return;
			IL_3257:
			this.ᜫ().TableWidth = num20 / 50f;
			return;
			IL_3298:
			this.ᜣ().Format.LeftIndent = this.ᜂ(A_2);
			return;
			IL_3398:
			this.ᜀ(this.ᜪ());
			return;
			IL_33FA:
			this.ᜣ().Format.FrameHorizontalPos = 0;
			this.ᜣ().Format.IsFrame = true;
			return;
			IL_33FF:
			this.\u171B().TableCellWidth = num21 / 50f;
			return;
			IL_3436:
			this.ᜠ().ᜀ(TabLeader.Heavy);
			return;
			IL_34C8:
			this.ᜣ().Format.FrameHorizontalPos = 1;
			this.ᜣ().Format.IsFrame = true;
			return;
			IL_34CD:
			this.គ = true;
			this.ខ = string.Empty;
			return;
			IL_34F8:
			goto IL_1BF1;
			IL_34FD:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureHorizontal;
			return;
			IL_3539:
			this.ᝀ = this.ᜣ().AppendText(ClipboardData.b("啶", num));
			this.ᜀ(this.ᝀ.CharacterFormat, this.ᜤ);
			return;
			IL_359A:
			this.\u175B = true;
			this.ᜫ.Push(ClipboardData.b("\u0c76", num));
			this.\u175C = HeaderFooterType.FooterFirstPage;
			this.ᝢ = this.ᜟ().HeadersFooters.FirstPageFooter;
			return;
			IL_368D:
			this.ᜠ().ᜀ(TabJustification.Bar);
			this.ᜠ().ᜀ(this.ᜂ(A_2));
			return;
			IL_3692:
			this.\u175A = true;
			this.ᜫ.Push(ClipboardData.b("\u0c76", num));
			this.\u175C = HeaderFooterType.HeaderEven;
			this.ᝢ = this.ᜟ().HeadersFooters.EvenHeader;
			return;
			IL_36D0:
			this.រ.ᜃ(true);
			return;
			IL_3730:
			this.ᜣ().Format.FrameX = -8;
			return;
			IL_378C:
			return;
			IL_3791:
			this.\u171B().TextDirection = TextDirection.RightToLeft;
			return;
			IL_3832:
			this.ᜣ().ListFormat.CurrentListLevel.ParagraphFormat.HorizontalAlignment = HorizontalAlignment.Left;
			return;
			IL_385A:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.None;
			return;
			IL_387E:
			this.\u171B().TextureStyle = TextureStyle.TextureDarkHorizontal;
			return;
			IL_38AF:
			this.ᜥ = this.ᜀ();
			this.ᜀ(this.ᜤ, this.ᜥ);
			return;
			IL_3906:
			this.ᜣ().Format.PageBreakBefore = true;
			return;
			IL_3945:
			this.ᜣ().Format.HorizontalAlignment = HorizontalAlignment.Justify;
			return;
			IL_39D0:
			this.ᜤ.\u1714 = UnderlineStyle.Double;
			return;
			IL_39EE:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDarkDiagonalUp;
			return;
			IL_3A2E:
			this.ᜣ.ViewSetup.ZoomType = ZoomType.None;
			return;
			IL_3A40:
			this.ឃ = true;
			this.គ = false;
			this.ង = string.Empty;
			return;
			IL_3A5A:
			this.ᜤ.ᜄ = sprᭊ.ThreeState.True;
			return;
			IL_3A67:
			this.\u1758 = true;
			return;
			IL_3AA0:
			goto IL_36D0;
			IL_3ABB:
			this.ᜟ().BreakCode = SectionBreakType.EvenPage;
			return;
			IL_3AC8:
			this.ᜣ().Format.WrapFrameAround = true;
			return;
			IL_3B23:
			this.ᜣ().ListFormat.CurrentListLevel.ParagraphFormat.HorizontalAlignment = HorizontalAlignment.Center;
			return;
			IL_3B28:
			this.\u171B().TextureStyle = TextureStyle.TextureDarkVertical;
			return;
			IL_3BB0:
			this.ᜣ().ListFormat.CurrentListLevel.PatternType = ListPatternType.Arabic;
			return;
			IL_3C00:
			this.ᜣ().Format.FrameY = (short)int.Parse(A_2);
			return;
			IL_3C24:
			this.ᜣ.ViewSetup.DocumentViewType = DocumentViewType.OutlineLayout;
			return;
			IL_3C8E:
			try
			{
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						KeyValuePair<string, spr\u2165> keyValuePair5;
						if (keyValuePair5.Key == A_0)
						{
							num3 = 4;
							continue;
						}
						break;
					}
					case 1:
						num3 = 6;
						continue;
					case 2:
					{
						Dictionary<string, spr\u2165>.Enumerator enumerator5;
						if (!enumerator5.MoveNext())
						{
							num3 = 1;
							continue;
						}
						KeyValuePair<string, spr\u2165> keyValuePair5 = enumerator5.Current;
						num3 = 0;
						continue;
					}
					case 4:
					{
						KeyValuePair<string, spr\u2165> keyValuePair5;
						this.ᜁ(keyValuePair5.Value);
						this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.FontName = this.\u171E().ᜃ();
						num3 = 5;
						continue;
					}
					case 6:
						goto IL_3385;
					}
					IL_331C:
					num3 = 2;
					continue;
					goto IL_331C;
				}
				IL_3385:
				return;
			}
			finally
			{
				Dictionary<string, spr\u2165>.Enumerator enumerator5;
				((IDisposable)enumerator5).Dispose();
			}
			goto IL_3398;
			IL_3CB6:
			this.ᜠ().ᜀ(TabLeader.Dotted);
			return;
			IL_3D02:
			goto IL_524C;
			IL_3D07:
			num2 = this.ᜂ(A_2);
			this.ᜫ().CellSpacing = num2;
			return;
			IL_3D1C:
			this.ᜣ().Format.TextureStyle = TextureStyle.TextureDarkDiagonalCross;
			return;
			IL_3D52:
			this.ᜤ.ᜆ = sprᭊ.ThreeState.False;
			return;
			IL_3DEF:
			this.ᜣ().Format.HorizontalAlignment = HorizontalAlignment.Right;
			return;
			IL_3DF4:
			this.ᜩ.Push(ClipboardData.b("\u0c76", num));
			this.ᝃ = true;
			this.\u1736 = true;
			this.ᜦ = new sprᭊ.ᜁ();
			return;
			IL_3E62:
			num2 = this.ᜂ(A_2);
			this.ᜫ().CellSpacing = num2;
			return;
			IL_3E77:
			this.ᜣ().Format.HorizontalAlignment = HorizontalAlignment.Left;
			return;
			IL_3E89:
			this.ᝬ = true;
			this.ᜡ = new Paragraph(this.ᜣ);
			this.ᜀ(this.\u173E, this.ᜡ.Format);
			return;
			IL_3EE2:
			this.ᜫ().HorizontalAlignment = RowAlignment.Center;
			return;
			IL_3F1C:
			this.ᝀ = this.ᜣ().AppendText(ClipboardData.b("婶", num));
			this.ᜀ(this.ᝀ.CharacterFormat, this.ᜤ);
			return;
			IL_3F9A:
			this.ᜤ.\u1717 = SubSuperScript.SubScript;
			return;
			IL_3F9F:
			this.រ.ᜐ = Convert.ToInt32(A_2);
			return;
			IL_400E:
			this.ᜟ().PageSetup.EqualColumnWidth = false;
			return;
			IL_4034:
			try
			{
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
					{
						Dictionary<int, sprḬ>.Enumerator enumerator3;
						if (!enumerator3.MoveNext())
						{
							num3 = 5;
							continue;
						}
						KeyValuePair<int, sprḬ> keyValuePair6 = enumerator3.Current;
						num3 = 2;
						continue;
					}
					case 2:
					{
						int num18;
						KeyValuePair<int, sprḬ> keyValuePair6;
						if (keyValuePair6.Key == num18)
						{
							num3 = 6;
							continue;
						}
						break;
					}
					case 4:
						goto IL_4DA0;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num3 = 4;
							continue;
						}
						break;
					case 6:
					{
						KeyValuePair<int, sprḬ> keyValuePair6;
						this.ᜁ(keyValuePair6.Value);
						num3 = 1;
						continue;
					}
					}
					IL_4D43:
					num3 = 0;
					continue;
					goto IL_4D43;
				}
				IL_4DA0:
				goto IL_3398;
			}
			finally
			{
				Dictionary<int, sprḬ>.Enumerator enumerator3;
				((IDisposable)enumerator3).Dispose();
			}
			goto IL_4DB3;
			IL_405A:
			num2 = this.ᜂ(A_2);
			this.ᜫ().Height = num2;
			return;
			IL_40E4:
			this.ᜣ().ListFormat.CurrentListLevel.ParagraphFormat.LeftIndent = this.ᜂ(A_2);
			this.ᜣ().ListFormat.CurrentListLevel.TextPosition = this.ᜂ(A_2);
			return;
			IL_411A:
			goto IL_152C;
			IL_414C:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.Thick;
			return;
			IL_4151:
			this.ᜫ().TableWidthType = WidthType.Twip;
			return;
			IL_4170:
			this.ᜤ.\u1717 = SubSuperScript.SuperScript;
			return;
			IL_417D:
			this.\u171B().TextureStyle = this.ᜂ(Convert.ToInt32(A_2));
			return;
			IL_41C2:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.AllCaps = true;
			return;
			IL_41EA:
			this.រ.ᜁ(false);
			return;
			IL_41F7:
			this.ᜣ.ViewSetup.DocumentViewType = DocumentViewType.WebLayout;
			return;
			IL_424D:
			this.ᜫ().Bidi = true;
			return;
			IL_427D:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.Italic = false;
			return;
			IL_4282:
			this.\u175B = true;
			this.ᜫ.Push(ClipboardData.b("\u0c76", num));
			this.\u175C = HeaderFooterType.FooterEven;
			this.ᝢ = this.ᜟ().HeadersFooters.EvenFooter;
			return;
			IL_42E3:
			this.រ.ᜀ(FormFieldType.TextInput);
			return;
			IL_4313:
			this.ᜣ().Format.FrameX = -4;
			return;
			IL_4318:
			this.ᜤ.ᜅ = sprᭊ.ThreeState.True;
			return;
			IL_43E3:
			this.ᜂ();
			this.ᜁ(this.ᜣ());
			this.ᜀ(this.ᜟ());
			this.ᜁ();
			this.ᜢ = new Section(this.ᜣ);
			this.ᜢ.PageSetup.EqualColumnWidth = true;
			return;
			IL_442A:
			this.\u171B().Paddings.Right = this.ᜂ(A_2);
			return;
			IL_44A8:
			goto IL_2C65;
			IL_4531:
			this.ᜣ().ListFormat.CurrentListLevel.ParagraphFormat.HorizontalAlignment = HorizontalAlignment.Right;
			return;
			IL_4536:
			this.\u175B = true;
			this.ᜫ.Push(ClipboardData.b("\u0c76", num));
			this.\u175C = HeaderFooterType.FooterOdd;
			this.ᝢ = this.ᜟ().HeadersFooters.OddFooter;
			return;
			IL_4600:
			this.ᝰ = this.ᜍ;
			this.ᝯ = new ParagraphStyle(this.ᜣ);
			this.ᜡ = new Paragraph(this.ᜣ);
			this.ᜤ = this.ᜀ();
			this.ទ = string.Empty;
			return;
			IL_4616:
			this.\u171B().FitText = true;
			return;
			IL_46BA:
			this.ᜣ().Format.FrameVerticalPos = 2;
			this.ᜣ().Format.IsFrame = true;
			return;
			IL_46BF:
			this.ᝄ.ᜋ.Width = this.ᜂ(A_2);
			return;
			IL_46D7:
			this.ᝄ.ᜃ(this.ᜂ(A_2));
			return;
			IL_4712:
			this.ᝄ.ᜌ = PageOrientation.Landscape;
			return;
			IL_474C:
			this.ᜣ().Format.RightIndent = this.ᜂ(A_2);
			return;
			IL_4751:
			num2 = this.ᜂ(A_2);
			this.\u177B = -Convert.ToInt32(A_2);
			this.ᜫ().LeftIndent = -num2;
			return;
			IL_47E9:
			this.ᜣ().Format.FrameVerticalPos = 1;
			this.ᜣ().Format.IsFrame = true;
			return;
			IL_4817:
			this.រ.ᜁ(Convert.ToInt32(A_2) / 2);
			return;
			IL_4844:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.UnderlineStyle = UnderlineStyle.Single;
			return;
			IL_48A9:
			this.ᜣ().Format.HorizontalAlignment = HorizontalAlignment.Left;
			return;
			IL_48AE:
			this.រ.ᜀ(FormFieldType.DropDown);
			return;
			IL_48EC:
			goto IL_5179;
			IL_48F1:
			this.\u171B().VerticalAlignment = VerticalAlignment.Bottom;
			return;
			IL_48FE:
			this.\u171B().TextureStyle = TextureStyle.TextureVertical;
			return;
			IL_490C:
			this.ᜣ.ViewSetup.DocumentViewType = DocumentViewType.None;
			return;
			IL_494B:
			this.ᜣ().ListFormat.CurrentListLevel.PatternType = ListPatternType.UpRoman;
			return;
			IL_4950:
			this.ᜫ().IsBreakAcrossPages = true;
			return;
			IL_49AD:
			this.ᜤ = this.ᜀ();
			this.ᜥ = null;
			this.\u177D = false;
			return;
			IL_49D5:
			this.ᜁ(A_0, A_1, A_2);
			return;
			IL_4A07:
			this.រ.ᜏ = Convert.ToInt32(A_2);
			return;
			IL_4A0C:
			num2 = this.ᜂ(A_2);
			this.ᜫ().Paddings.Left = num2;
			return;
			IL_4A71:
			this.ឍ = true;
			return;
			IL_4B10:
			this.រ.ᜀ(CheckBoxSizeType.Auto);
			return;
			IL_4B58:
			this.ᜣ().Format.IsSpacingAfterAuto = true;
			return;
			IL_4B95:
			this.\u171B().Paddings.Top = this.ᜂ(A_2);
			return;
			IL_4BC3:
			this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat.Bold = true;
			return;
			IL_4BDF:
			this.ᜄ();
			return;
			IL_4C09:
			goto IL_4DB3;
			IL_4C0E:
			text2 = ((char)Convert.ToInt32(A_2)).ToString();
			this.ᜊ(text2);
			return;
			IL_4C27:
			this.ᝄ.ᜅ = this.ᜂ(A_2);
			return;
			IL_4C4C:
			this.ᜇ();
			return;
			IL_4C53:
			this.\u171B().TextDirection = TextDirection.TopToBottomRotated;
			return;
			IL_4C8E:
			this.ᜫ().IsAutoResized = true;
			this.ᜫ().TableWidthType = WidthType.Auto;
			return;
			IL_4CCA:
			this.ᜤ.ᜅ = sprᭊ.ThreeState.False;
			return;
			IL_4CCF:
			float num25 = this.ᜂ(A_2);
			this.ᜣ().Format.RightIndent = num25;
			return;
			IL_4DB3:
			this.ᜤ.\u1716 = false;
			return;
			IL_4DE9:
			num2 = this.ᜂ(A_2);
			this.ᜫ().CellSpacing = num2;
			return;
			IL_4E14:
			this.ᝄ.ᜄ = this.ᜂ(A_2);
			return;
			IL_4E27:
			this.ᜣ.ViewSetup.ZoomType = ZoomType.PageWidth;
			return;
			IL_4E39:
			this.\u171B().VerticalMerge = CellMerge.Continue;
			return;
			IL_4E63:
			goto IL_4C0E;
			IL_4E68:
			this.ᜣ.ViewSetup.DocumentViewType = DocumentViewType.NormalLayout;
			return;
			IL_4EA2:
			this.\u1755 = true;
			return;
			IL_4EAA:
			this.ᝄ.ᜁ(this.ᜂ(A_2));
			return;
			IL_4EBD:
			this.ᜣ().Format.HorizontalAlignment = HorizontalAlignment.Center;
			return;
			IL_4ECF:
			this.\u177D = true;
			this.ᜤ.\u1713 = sprᭊ.ThreeState.True;
			return;
			IL_4EE3:
			this.\u1754 = true;
			return;
			IL_4F2C:
			this.ᜀ(this.ᜟ().Columns[Convert.ToInt32(A_2) - 1]);
			return;
			IL_4F5F:
			this.រ.ᜀ(FormFieldType.CheckBox);
			return;
			IL_4F6C:
			float num26 = this.ᜂ(A_2);
			this.ᜣ().Format.LeftIndent = num26;
			return;
			IL_4FB0:
			this.រ.ᜀ(Convert.ToInt32(A_2));
			return;
			IL_4FD6:
			try
			{
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 1:
					{
						int num19;
						KeyValuePair<int, sprḬ> keyValuePair7;
						if (keyValuePair7.Key == num19)
						{
							num3 = 5;
							continue;
						}
						break;
					}
					case 2:
						goto IL_2EC6;
					case 3:
					{
						Dictionary<int, sprḬ>.Enumerator enumerator4;
						if (!enumerator4.MoveNext())
						{
							num3 = 6;
							continue;
						}
						KeyValuePair<int, sprḬ> keyValuePair7 = enumerator4.Current;
						num3 = 1;
						continue;
					}
					case 5:
					{
						KeyValuePair<int, sprḬ> keyValuePair7;
						this.ᜁ(keyValuePair7.Value);
						this.ᜤ.ᜈ = this.ᜪ().ᜃ();
						num3 = 0;
						continue;
					}
					case 6:
						num3 = 2;
						continue;
					}
					IL_2E6F:
					num3 = 3;
					continue;
					goto IL_2E6F;
				}
				IL_2EC6:
				return;
			}
			finally
			{
				Dictionary<int, sprḬ>.Enumerator enumerator4;
				((IDisposable)enumerator4).Dispose();
			}
			goto IL_2ED9;
			IL_5008:
			this.ᜣ().ListFormat.CurrentListLevel.PatternType = ListPatternType.LowRoman;
			return;
			IL_5026:
			this.ᜤ.ᜅ = sprᭊ.ThreeState.False;
			return;
			IL_5033:
			this.ᝡ = true;
			return;
			IL_505E:
			this.ᝃ = true;
			this.ᜩ.Push(ClipboardData.b("\u0c76", num));
			this.\u1736 = true;
			this.ᜦ = new sprᭊ.ᜁ();
			return;
			IL_50AD:
			this.\u171B().TextureStyle = TextureStyle.TextureDiagonalDown;
			return;
			IL_50DE:
			num2 = this.ᜂ(A_2);
			this.ᜣ().Format.RightIndent = -num2;
			return;
			IL_516C:
			this.ᜤ.\u1717 = SubSuperScript.SubScript;
			return;
			IL_5179:
			this.រ.ᜂ(true);
			this.រ.ᜍ = new DropDownCollection(this.ᜣ);
			return;
			IL_51CD:
			goto IL_2F76;
			IL_524C:
			this.ᜤ.\u1713 = sprᭊ.ThreeState.True;
			return;
			IL_52C2:
			this.ᜣ().ListFormat.CurrentListLevel.StartAt = Convert.ToInt32(A_2);
			return;
			IL_52F8:
			this.ᜉ(A_0, A_1, A_2);
			return;
			IL_6F4A:
			float num27 = this.ᜂ(A_2);
			this.ᜣ().Format.LineSpacing = num27;
			return;
			IL_6F66:
			this.ᜟ().PageSetup.DifferentFirstPageHeaderFooter = true;
			this.ᜟ().HeadersFooters.LinkToPrevious = true;
			return;
			IL_6F89:
			this.ᝄ.ᜂ(this.ᜂ(A_2));
			return;
		}
		}
	}

	// Token: 0x060019B4 RID: 6580 RVA: 0x0019D710 File Offset: 0x0019C710
	private float ᜃ(int A_0)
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
		float num = this.ᝄ.ᜋ.Width - (this.ᝄ.ᜂ() + this.ᝄ.ᜁ());
		float num2 = num - (float)(36 * (A_0 - 1));
		return num2 / (float)A_0;
	}

	// Token: 0x060019B5 RID: 6581 RVA: 0x0019D784 File Offset: 0x0019C784
	private void ᜅ(string A_0)
	{
		int num = 13;
		switch (0)
		{
		default:
			for (;;)
			{
				string text = null;
				int num2 = 17;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						string[] array;
						if (array[1] != string.Empty)
						{
							num2 = 11;
							continue;
						}
						goto IL_01FA;
					}
					case 1:
						if (A_0.StartsWith(ClipboardData.b("൲", num)))
						{
							num2 = 19;
							continue;
						}
						num2 = 25;
						continue;
					case 2:
						goto IL_01FA;
					case 3:
						num2 = 27;
						continue;
					case 4:
						if (!this.គ)
						{
							num2 = 33;
							continue;
						}
						goto IL_0191;
					case 5:
						goto IL_01FA;
					case 6:
						goto IL_01FA;
					case 7:
						this.\u1778 = true;
						text = this.ᜄ(A_0);
						num2 = 5;
						continue;
					case 8:
						num2 = 4;
						continue;
					case 9:
						text = A_0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_020C;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 10:
						goto IL_01FA;
					case 11:
					{
						string[] array;
						string[] array2 = A_0.Split(array[1].ToCharArray(), StringSplitOptions.RemoveEmptyEntries);
						num2 = 26;
						continue;
					}
					case 12:
						if (text != null)
						{
							goto IL_020C;
						}
						return;
					case 13:
						if (A_0.StartsWith(ClipboardData.b("呲", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_030A;
					case 14:
						goto IL_01FA;
					case 15:
						text = A_0;
						num2 = 6;
						continue;
					case 16:
						if (A_0.StartsWith(ClipboardData.b("Ⱳ", num)))
						{
							num2 = 28;
							continue;
						}
						num2 = 1;
						continue;
					case 17:
						if (this.ᝁ)
						{
							num2 = 8;
							continue;
						}
						goto IL_0191;
					case 18:
						return;
					case 19:
						text = A_0.Replace(ClipboardData.b("൲", num), '\u00a0'.ToString());
						num2 = 30;
						continue;
					case 20:
						if (A_0.StartsWith(ClipboardData.b("䥲", num)))
						{
							num2 = 15;
							continue;
						}
						num2 = 23;
						continue;
					case 21:
						if (this.ឃ)
						{
							num2 = 34;
							continue;
						}
						goto IL_01FA;
					case 22:
						num2 = 0;
						continue;
					case 23:
						if (A_0.StartsWith(ClipboardData.b("\u1072ᵴᙶ\u0b78ॺ\u0e7cᙾ\ue580", num)))
						{
							num2 = 31;
							continue;
						}
						goto IL_01FA;
					case 24:
					{
						string[] array2;
						text = array2[1];
						if (true)
						{
						}
						num2 = 10;
						continue;
					}
					case 25:
						if (A_0.StartsWith(ClipboardData.b("干", num)))
						{
							num2 = 9;
							continue;
						}
						num2 = 20;
						continue;
					case 26:
					{
						string[] array2;
						if (array2.Length > 1)
						{
							num2 = 24;
							continue;
						}
						goto IL_01FA;
					}
					case 27:
						if (!this.ᜉ())
						{
							num2 = 7;
							continue;
						}
						goto IL_030A;
					case 28:
						text = A_0.Replace(ClipboardData.b("Ⱳ", num), '\u001e'.ToString());
						num2 = 14;
						continue;
					case 29:
						this.ᜊ(text);
						num2 = 18;
						continue;
					case 30:
						goto IL_01FA;
					case 31:
					{
						string[] array = this.ᜁ(A_0);
						num2 = 32;
						continue;
					}
					case 32:
					{
						string[] array;
						if (array.Length == 2)
						{
							num2 = 22;
							continue;
						}
						goto IL_01FA;
					}
					case 33:
						num2 = 21;
						continue;
					case 34:
						goto IL_0191;
					}
					break;
					IL_0191:
					num2 = 13;
					continue;
					IL_01FA:
					num2 = 12;
					continue;
					IL_020C:
					num2 = 29;
					continue;
					IL_030A:
					num2 = 16;
				}
			}
			return;
		}
	}

	// Token: 0x060019B6 RID: 6582 RVA: 0x0019DBD0 File Offset: 0x0019CBD0
	private bool ᜉ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
			{
				int num2;
				if (num2 < 0)
				{
					return false;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0029;
				default:
					if (false)
					{
					}
					num = 3;
					continue;
				}
				break;
			}
			case 1:
			{
				if (true)
				{
				}
				int num2 = --this.ស;
				num = 0;
				continue;
			}
			case 3:
				return true;
			}
			goto IL_0020;
			IL_0029:
			num = 1;
			continue;
			IL_0020:
			if (this.ស > 0)
			{
				goto IL_0029;
			}
			return false;
		}
		return true;
	}

	// Token: 0x060019B7 RID: 6583 RVA: 0x0019DC68 File Offset: 0x0019CC68
	private TextureStyle ᜂ(int A_0)
	{
		for (;;)
		{
			int num = 121;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 59;
					continue;
				case 1:
					goto IL_0A13;
				case 2:
					num = 63;
					continue;
				case 3:
					num = 79;
					continue;
				case 4:
					if (A_0 != 1500)
					{
						num = 9;
						continue;
					}
					return TextureStyle.Texture15Percent;
				case 5:
					if (A_0 != 3000)
					{
						num = 115;
						continue;
					}
					return TextureStyle.Texture30Percent;
				case 6:
					goto IL_0A7D;
				case 7:
					if (A_0 != 1750)
					{
						num = 122;
						continue;
					}
					return TextureStyle.Texture17Pt5Percent;
				case 8:
					num = 87;
					continue;
				case 9:
					num = 37;
					continue;
				case 10:
					num = 21;
					continue;
				case 11:
					num = 93;
					continue;
				case 12:
					if (A_0 != 5500)
					{
						num = 2;
						continue;
					}
					return TextureStyle.Texture55Percent;
				case 13:
					goto IL_083B;
				case 14:
					if (A_0 != 6750)
					{
						num = 43;
						continue;
					}
					return TextureStyle.Texture67Pt5Percent;
				case 15:
					num = 27;
					continue;
				case 16:
					num = 118;
					continue;
				case 17:
					num = 88;
					continue;
				case 18:
					num = 56;
					continue;
				case 19:
					num = 62;
					continue;
				case 20:
					goto IL_0305;
				case 21:
					if (A_0 <= 6000)
					{
						num = 101;
						continue;
					}
					num = 71;
					continue;
				case 22:
					if (A_0 != 8500)
					{
						num = 80;
						continue;
					}
					return TextureStyle.Texture85Percent;
				case 23:
					goto IL_0ABF;
				case 24:
					num = 30;
					continue;
				case 25:
					if (A_0 <= 7750)
					{
						num = 3;
						continue;
					}
					num = 90;
					continue;
				case 26:
					num = 78;
					continue;
				case 27:
					goto IL_0828;
				case 28:
					num = 72;
					continue;
				case 29:
					num = 84;
					continue;
				case 30:
					if (A_0 != 7250)
					{
						num = 103;
						continue;
					}
					return TextureStyle.Texture72Pt5Percent;
				case 31:
					if (A_0 != 9000)
					{
						num = 89;
						continue;
					}
					return TextureStyle.Texture90Percent;
				case 32:
					num = 35;
					continue;
				case 33:
					if (A_0 != 9250)
					{
						num = 75;
						continue;
					}
					return TextureStyle.Texture92Pt5Percent;
				case 34:
					if (A_0 != 6500)
					{
						num = 107;
						continue;
					}
					return TextureStyle.Texture65Percent;
				case 35:
					if (A_0 != 4500)
					{
						num = 106;
						continue;
					}
					return TextureStyle.Texture45Percent;
				case 36:
					num = 46;
					continue;
				case 37:
					goto IL_0724;
				case 38:
					goto IL_0994;
				case 39:
					if (A_0 <= 2250)
					{
						num = 29;
						continue;
					}
					num = 55;
					continue;
				case 40:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_040E;
					default:
						if (false)
						{
						}
						num = 22;
						continue;
					}
					break;
				case 41:
					num = 6;
					continue;
				case 42:
					num = 86;
					continue;
				case 43:
					num = 73;
					continue;
				case 44:
					if (A_0 != 6000)
					{
						num = 113;
						continue;
					}
					return TextureStyle.Texture60Percent;
				case 45:
					num = 119;
					continue;
				case 46:
					if (A_0 != 2250)
					{
						num = 64;
						continue;
					}
					return TextureStyle.Texture22Pt5Percent;
				case 47:
					num = 58;
					continue;
				case 48:
					if (A_0 != 3250)
					{
						num = 123;
						continue;
					}
					return TextureStyle.Texture32Pt5Percent;
				case 49:
					goto IL_03C0;
				case 50:
					if (A_0 != 4750)
					{
						num = 41;
						continue;
					}
					return TextureStyle.Texture47Pt5Percent;
				case 51:
					num = 34;
					continue;
				case 52:
					if (A_0 != 2000)
					{
						num = 36;
						continue;
					}
					return TextureStyle.Texture20Percent;
				case 53:
					if (A_0 <= 500)
					{
						num = 19;
						continue;
					}
					num = 77;
					continue;
				case 54:
					if (A_0 <= 8500)
					{
						num = 57;
						continue;
					}
					num = 95;
					continue;
				case 55:
					if (A_0 <= 3500)
					{
						num = 102;
						continue;
					}
					if (true)
					{
					}
					num = 92;
					continue;
				case 56:
					goto IL_0387;
				case 57:
					num = 25;
					continue;
				case 58:
					if (A_0 != 1000)
					{
						num = 96;
						continue;
					}
					return TextureStyle.Texture10Percent;
				case 59:
					if (A_0 != 2750)
					{
						num = 70;
						continue;
					}
					return TextureStyle.Texture27Pt5Percent;
				case 60:
					if (A_0 <= 5250)
					{
						num = 28;
						continue;
					}
					num = 12;
					continue;
				case 61:
					if (A_0 != 4250)
					{
						num = 32;
						continue;
					}
					return TextureStyle.Texture42Pt5Percent;
				case 62:
					if (A_0 != 250)
					{
						num = 11;
						continue;
					}
					return TextureStyle.Texture2Pt5Percent;
				case 63:
					if (A_0 != 5750)
					{
						num = 120;
						continue;
					}
					return TextureStyle.Texture57Pt5Percent;
				case 64:
					num = 111;
					continue;
				case 65:
					if (A_0 != 1250)
					{
						num = 68;
						continue;
					}
					return TextureStyle.Texture12Pt5Percent;
				case 66:
					if (A_0 <= 7250)
					{
						num = 10;
						continue;
					}
					num = 54;
					continue;
				case 67:
					if (A_0 != 8250)
					{
						num = 40;
						continue;
					}
					return TextureStyle.Texture82Pt5Percent;
				case 68:
					num = 4;
					continue;
				case 69:
					if (A_0 != 4000)
					{
						num = 98;
						continue;
					}
					return TextureStyle.Texture40Percent;
				case 70:
					num = 1;
					continue;
				case 71:
					if (A_0 <= 6500)
					{
						num = 104;
						continue;
					}
					num = 14;
					continue;
				case 72:
					if (A_0 != 5000)
					{
						num = 76;
						continue;
					}
					return TextureStyle.Texture50Percent;
				case 73:
					if (A_0 != 7000)
					{
						num = 24;
						continue;
					}
					return TextureStyle.Texture70Percent;
				case 74:
					if (A_0 <= 2750)
					{
						num = 17;
						continue;
					}
					num = 5;
					continue;
				case 75:
					num = 114;
					continue;
				case 76:
					num = 105;
					continue;
				case 77:
					if (A_0 != 750)
					{
						num = 47;
						continue;
					}
					return TextureStyle.Texture7Pt5Percent;
				case 78:
					if (A_0 != 8750)
					{
						num = 108;
						continue;
					}
					return TextureStyle.Texture87Pt5Percent;
				case 79:
					if (A_0 != 7500)
					{
						num = 42;
						continue;
					}
					return TextureStyle.Texture75Percent;
				case 80:
					num = 82;
					continue;
				case 81:
					if (A_0 <= 1500)
					{
						num = 100;
						continue;
					}
					num = 7;
					continue;
				case 82:
					goto IL_07C9;
				case 83:
					num = 38;
					continue;
				case 84:
					if (A_0 <= 1000)
					{
						num = 91;
						continue;
					}
					num = 81;
					continue;
				case 85:
					num = 67;
					continue;
				case 86:
					if (A_0 != 7750)
					{
						num = 94;
						continue;
					}
					return TextureStyle.Texture77Pt5Percent;
				case 87:
					if (A_0 != 3750)
					{
						num = 97;
						continue;
					}
					return TextureStyle.Texture37Pt5Percent;
				case 88:
					if (A_0 != 2500)
					{
						num = 0;
						continue;
					}
					return TextureStyle.Texture25Percent;
				case 89:
					num = 13;
					continue;
				case 90:
					if (A_0 != 8000)
					{
						num = 85;
						continue;
					}
					return TextureStyle.Texture80Percent;
				case 91:
					num = 53;
					continue;
				case 92:
					if (A_0 <= 4000)
					{
						num = 8;
						continue;
					}
					num = 61;
					continue;
				case 93:
					if (A_0 != 500)
					{
						num = 83;
						continue;
					}
					return TextureStyle.Texture5Percent;
				case 94:
					num = 23;
					continue;
				case 95:
					if (A_0 <= 9000)
					{
						num = 26;
						continue;
					}
					num = 33;
					continue;
				case 96:
					num = 99;
					continue;
				case 97:
					num = 69;
					continue;
				case 98:
					num = 110;
					continue;
				case 99:
					goto IL_05DB;
				case 100:
					num = 65;
					continue;
				case 101:
					num = 60;
					continue;
				case 102:
					num = 74;
					continue;
				case 103:
					num = 116;
					continue;
				case 104:
					num = 117;
					continue;
				case 105:
					if (A_0 != 5250)
					{
						num = 16;
						continue;
					}
					return TextureStyle.Texture52Pt5Percent;
				case 106:
					num = 50;
					continue;
				case 107:
					num = 20;
					continue;
				case 108:
					num = 31;
					continue;
				case 109:
					if (A_0 != 3500)
					{
						num = 18;
						continue;
					}
					return TextureStyle.Texture35Percent;
				case 110:
					goto IL_046A;
				case 111:
					goto IL_08E3;
				case 112:
					num = 39;
					continue;
				case 113:
					num = 49;
					continue;
				case 114:
					if (A_0 != 9500)
					{
						num = 45;
						continue;
					}
					return TextureStyle.Texture95Percent;
				case 115:
					num = 48;
					continue;
				case 116:
					goto IL_09CD;
				case 117:
					if (A_0 != 6250)
					{
						num = 51;
						continue;
					}
					return TextureStyle.Texture62Pt5Percent;
				case 118:
					goto IL_09DD;
				case 119:
					if (A_0 != 9750)
					{
						num = 15;
						continue;
					}
					return TextureStyle.Texture97Pt5Percent;
				case 120:
					num = 44;
					continue;
				case 121:
					if (A_0 <= 4750)
					{
						num = 112;
						continue;
					}
					num = 66;
					continue;
				case 122:
					num = 52;
					continue;
				case 123:
					goto IL_040E;
				}
				break;
				IL_040E:
				num = 109;
			}
		}
		return TextureStyle.Texture17Pt5Percent;
		IL_0305:
		IL_0387:
		return TextureStyle.TextureNone;
		IL_03C0:
		return TextureStyle.TextureNone;
		IL_046A:
		return TextureStyle.TextureNone;
		IL_05DB:
		return TextureStyle.TextureNone;
		IL_0724:
		return TextureStyle.TextureNone;
		IL_07C9:
		return TextureStyle.TextureNone;
		IL_0828:
		return TextureStyle.TextureNone;
		IL_083B:
		IL_08E3:
		return TextureStyle.TextureNone;
		IL_0994:
		return TextureStyle.TextureNone;
		IL_09CD:
		IL_09DD:
		IL_0A13:
		return TextureStyle.TextureNone;
		IL_0A7D:
		return TextureStyle.TextureNone;
		IL_0ABF:
		return TextureStyle.TextureNone;
	}

	// Token: 0x060019B8 RID: 6584 RVA: 0x0019E800 File Offset: 0x0019D800
	private void ᜈ()
	{
		int num = 16;
		for (;;)
		{
			this.ᜨ.Push(ClipboardData.b("൵", num));
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.ᜣ().ListFormat.ContinueListNumbering();
					this.ᜀ(this.\u173E, this.ᜣ().Format);
					num2 = 3;
					continue;
				case 1:
					num2 = 4;
					continue;
				case 2:
					goto IL_0046;
				case 3:
					goto IL_009F;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						if (false)
						{
						}
						if (this.ᜎ == ClipboardData.b("ٵ\u1977ࡹ", num))
						{
							num2 = 0;
							continue;
						}
						goto IL_00F3;
					}
					break;
				}
				break;
				IL_0046:
				if (!this.ᝍ)
				{
					goto IL_00F3;
				}
				if (true)
				{
				}
				num2 = 1;
			}
		}
		IL_009F:
		IL_00F3:
		this.ប = this.ᜣ().Clone() as Paragraph;
		this.ផ = this.ᜤ.ᜀ();
		this.ᜀ(new Paragraph(this.ᜣ));
		this.ភ = new CharacterFormat(this.ᜣ);
		this.ព = new ParagraphFormat(this.ᜣ);
		this.ᝌ = true;
	}

	// Token: 0x060019B9 RID: 6585 RVA: 0x0019E964 File Offset: 0x0019D964
	private void ᜇ()
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 31;
			for (;;)
			{
				if (true)
				{
				}
				Color color;
				Color color2;
				IParagraph paragraph;
				Color color5;
				Color color6;
				switch (num2)
				{
				case 0:
					this.ᜤ.ᜇ = color;
					num2 = 1;
					continue;
				case 1:
					goto IL_023F;
				case 2:
					color2 = this.ᜤ.ᜈ;
					goto IL_038E;
				case 3:
					if (paragraph.StyleName != null)
					{
						num2 = 14;
						continue;
					}
					goto IL_02C9;
				case 4:
					if (paragraph != null)
					{
						num2 = 29;
						continue;
					}
					goto IL_02C9;
				case 5:
					goto IL_0347;
				case 6:
					if (this.ឥ == ClipboardData.b("൯", num))
					{
						num2 = 23;
						continue;
					}
					return;
				case 7:
					if (this.ᜤ == null)
					{
						num2 = 20;
						continue;
					}
					num2 = 2;
					continue;
				case 8:
					num2 = 10;
					continue;
				case 9:
				{
					Color color3 = default(Color);
					num2 = 17;
					continue;
				}
				case 10:
					if (this.ᜎ != ClipboardData.b("ṯᵱ\u1a73፵୷\u0e79ࡻώ\ue27f\uee81\ue183\uf585", num))
					{
						num2 = 28;
						continue;
					}
					return;
				case 11:
				{
					Color color4;
					color2 = color4;
					goto IL_038E;
				}
				case 12:
					goto IL_01EB;
				case 13:
					return;
				case 14:
					this.ᜡ.ApplyStyle(paragraph.StyleName);
					num2 = 30;
					continue;
				case 15:
					if (this.ᝍ)
					{
						num2 = 22;
						continue;
					}
					goto IL_0347;
				case 16:
					if (!this.ᝁ)
					{
						num2 = 8;
						continue;
					}
					return;
				case 17:
				{
					Color color3;
					color5 = color3;
					goto IL_03B7;
				}
				case 18:
					if (this.ᜤ == null)
					{
						num2 = 9;
						continue;
					}
					num2 = 25;
					continue;
				case 19:
					this.ᜥ = this.ᜀ();
					num2 = 12;
					continue;
				case 20:
				{
					Color color4 = default(Color);
					num2 = 11;
					continue;
				}
				case 21:
					if (this.ᜥ == null)
					{
						num2 = 19;
						continue;
					}
					goto IL_01EB;
				case 22:
					this.ᜀ(this.ព, this.ᜣ().ListFormat.CurrentListLevel.ParagraphFormat);
					this.ᜀ(this.ភ, this.ᜣ().ListFormat.CurrentListLevel.CharacterFormat);
					num2 = 5;
					continue;
				case 23:
					num2 = 18;
					continue;
				case 24:
					if (!color.IsEmpty)
					{
						num2 = 0;
						continue;
					}
					goto IL_023F;
				case 25:
					color5 = this.ᜤ.ᜇ;
					goto IL_03B7;
				case 26:
					this.ᜤ.ᜈ = color6;
					num2 = 13;
					continue;
				case 27:
					num2 = 15;
					continue;
				case 28:
					this.ᜂ();
					this.ᜁ(this.ᜣ());
					this.ᜡ = new Paragraph(this.ᜣ);
					num2 = 4;
					continue;
				case 29:
					num2 = 3;
					continue;
				case 30:
					goto IL_02C9;
				case 32:
					if (!color6.IsEmpty)
					{
						num2 = 26;
						continue;
					}
					return;
				}
				if (this.ᜣ().ListFormat.CurrentListStyle != null)
				{
					num2 = 27;
					continue;
				}
				goto IL_0347;
				IL_01EB:
				this.ᜀ(this.ᜥ, this.ᜤ);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_03B8:
					num2 = 7;
					continue;
				default:
					if (false)
					{
					}
					num2 = 24;
					continue;
				}
				IL_023F:
				num2 = 32;
				continue;
				IL_02C9:
				this.ᜀ(this.\u173E, this.ᜣ().Format);
				this.ᜡ.Format.Tabs.Clear();
				num2 = 6;
				continue;
				IL_0347:
				this.\u1775 = 0;
				this.\u173E = this.ᜣ().Format;
				paragraph = this.ᜣ();
				num2 = 16;
				continue;
				IL_038E:
				color6 = color2;
				num2 = 21;
				continue;
				IL_03B7:
				color = color5;
				goto IL_03B8;
			}
			return;
		}
		}
	}

	// Token: 0x060019BA RID: 6586 RVA: 0x0019EDF8 File Offset: 0x0019DDF8
	private void ᜆ()
	{
		int num = 0;
		switch (num)
		{
		default:
			for (;;)
			{
				this.\u1777 = false;
				this.\u1776 = 0;
				this.\u1775 = 0;
				this.\u1773.Clear();
				this.ᜀ(new spr\u21B7());
				this.ᝩ = false;
				this.ᝍ = false;
				if (true)
				{
				}
				num = 0;
				for (;;)
				{
					IEnumerator enumerator;
					switch (num)
					{
					case 0:
						if (this.ᜣ().Items.Count > 0)
						{
							num = 2;
							continue;
						}
						this.ᜀ(new Paragraph(this.ᜣ));
						num = 1;
						continue;
					case 1:
						goto IL_01DE;
					case 2:
						goto IL_017B;
					case 3:
						try
						{
							num = 2;
							for (;;)
							{
								switch (num)
								{
								case 1:
									num = 3;
									continue;
								case 3:
									goto IL_0115;
								case 4:
								{
									if (!enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									DocumentObject documentObject = (DocumentObject)enumerator.Current;
									this.ᜣ().Items.Add(documentObject);
									num = 0;
									continue;
								}
								}
								IL_00F0:
								num = 4;
								continue;
								goto IL_00F0;
							}
							IL_0115:
							goto IL_01E0;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									disposable = enumerator as IDisposable;
									num = 0;
									break;
								}
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (disposable != null)
										{
											num = 1;
											continue;
										}
										goto IL_017A;
									case 1:
										disposable.Dispose();
										num = 2;
										continue;
									case 2:
										goto IL_0178;
									}
									break;
								}
							}
							IL_0178:
							IL_017A:;
						}
						goto IL_017B;
					}
					break;
					IL_017B:
					ParagraphItemCollection paragraphItemCollection = new ParagraphItemCollection(this.ᜣ);
					this.ᜣ().Items.ᜀ(paragraphItemCollection);
					this.ᜀ(new Paragraph(this.ᜣ));
					enumerator = paragraphItemCollection.GetEnumerator();
					num = 3;
				}
			}
			IL_01DE:
			IL_01E0:
			this.ᜀ(this.ᜡ.Format);
			this.\u1732 = false;
			this.\u1733 = false;
			this.\u1734 = false;
			this.\u1735 = false;
			this.ᝤ = 0;
			return;
		}
	}

	// Token: 0x060019BB RID: 6587 RVA: 0x0019F02C File Offset: 0x0019E02C
	private void ᜅ()
	{
		int num = 3;
		int num2 = 11;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!this.\u175A)
				{
					num2 = 1;
					continue;
				}
				return;
			case 1:
				num2 = 4;
				continue;
			case 2:
				goto IL_0084;
			case 3:
				this.ᜀ(this.ត, this.ᝄ);
				num2 = 2;
				continue;
			case 4:
				if (!this.\u175B)
				{
					num2 = 14;
					continue;
				}
				return;
			case 5:
				if (this.ᜎ == ClipboardData.b("\u1a68\u0e6a\u0e6c\u1b6e", num))
				{
					num2 = 6;
					continue;
				}
				this.ᜀ(null);
				this.ᜟ().Columns.InnerList.Clear();
				this.ᜟ().BreakCode = SectionBreakType.NewPage;
				num2 = 13;
				continue;
			case 6:
				this.\u1771++;
				this.ᜢ = new Section(this.ᜣ);
				this.ᜢ.PageSetup.EqualColumnWidth = true;
				this.ᝢ = this.ᜢ.Body;
				this.ᜟ().PageSetup.DifferentOddAndEvenPagesHeaderFooter = true;
				this.ᝄ = new sprᭊ.ᜂ();
				num2 = 8;
				continue;
			case 7:
				if (true)
				{
				}
				this.ណ = true;
				this.ត = new sprᭊ.ᜂ();
				this.ᜀ(this.ᝄ, this.ត);
				num2 = 10;
				continue;
			case 8:
				if (this.ណ)
				{
					goto IL_01C2;
				}
				goto IL_010B;
			case 9:
				if (!this.\u1754)
				{
					num2 = 12;
					continue;
				}
				return;
			case 10:
				goto IL_00BF;
			case 12:
				num2 = 5;
				continue;
			case 13:
				return;
			case 14:
				num2 = 9;
				continue;
			}
			if (!this.ណ)
			{
				num2 = 7;
				continue;
			}
			IL_00BF:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_01C2:
				num2 = 3;
				continue;
			}
			if (false)
			{
			}
			num2 = 0;
		}
		IL_0084:
		IL_010B:
		this.ᜀ(null);
	}

	// Token: 0x060019BC RID: 6588 RVA: 0x0019F28C File Offset: 0x0019E28C
	private void ᜀ(sprᭊ.ᜂ A_0, sprᭊ.ᜂ A_1)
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
		A_1.ᜃ(A_0.ᜃ());
		A_1.ᜉ = A_0.ᜉ;
		A_1.ᜆ = A_0.ᜆ;
		A_1.ᜇ = A_0.ᜇ;
		A_1.ᜅ = A_0.ᜅ;
		A_1.ᜄ = A_0.ᜄ;
		A_1.ᜈ = A_0.ᜈ;
		A_1.ᜀ(A_0.ᜂ());
		A_1.ᜌ = A_0.ᜌ;
		A_1.ᜋ = A_0.ᜋ;
		A_1.ᜂ(A_0.ᜁ());
		A_1.ᜁ(A_0.ᜀ());
		A_1.ᜊ = A_0.ᜊ;
	}

	// Token: 0x060019BD RID: 6589 RVA: 0x0019F364 File Offset: 0x0019E364
	private void ᜄ()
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
		this.\u1754 = true;
		this.\u1752 = -1;
		this.\u1753 = -1;
		this.ᜀ(new CellFormat());
		this.ᜬ.Clear();
		this.\u177E.Clear();
		this.\u171D = new Dictionary<int, CellFormat>();
		this.ᜬ.Push(this.\u171D);
		this.\u177C = false;
		this.ᜀ(new RowFormat());
		this.ᜫ().Paddings.Left = 0f;
		this.ᜫ().Paddings.Right = 0f;
		this.\u177E.Push(this.ᜫ());
	}

	// Token: 0x060019BE RID: 6590 RVA: 0x0019F440 File Offset: 0x0019E440
	private void ᜃ()
	{
		for (;;)
		{
			this.\u1754 = false;
			int num = 0;
			this.ᜭ = new Stack<Dictionary<int, CellFormat>>(this.ᜬ.ToArray());
			this.\u177F = new Stack<RowFormat>(this.\u177E.ToArray());
			this.\u171D = this.ᜬ.Pop();
			Dictionary<int, CellFormat>.Enumerator enumerator = this.\u171D.GetEnumerator();
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜡ != null)
					{
						num2 = 1;
						continue;
					}
					goto IL_028A;
				case 1:
					this.ᜀ(this.ᜡ.Format);
					num2 = 3;
					continue;
				case 2:
					this.ᜀ(this.\u177E.Pop());
					num2 = 6;
					continue;
				case 3:
					goto IL_0114;
				case 4:
					goto IL_0200;
				case 5:
					this.ᜀ(this.ᝎ.LastRow, this.ᜫ());
					this.ᜀ(this.ᝎ.LastRow.CharacterFormat, this.ᜤ);
					num2 = 4;
					continue;
				case 6:
					goto IL_00D5;
				case 7:
					try
					{
						num2 = 5;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 6;
								continue;
							case 1:
								if (this.ᝎ == null)
								{
									goto IL_01A4;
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
									num2 = 7;
									continue;
								}
								break;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								KeyValuePair<int, CellFormat> keyValuePair = enumerator.Current;
								num2 = 1;
								continue;
							}
							case 3:
								goto IL_01A4;
							case 6:
								goto IL_01F0;
							case 7:
							{
								KeyValuePair<int, CellFormat> keyValuePair;
								this.ᜀ(this.ᝎ.LastRow.Cells[num], keyValuePair.Value);
								num2 = 3;
								continue;
							}
							}
							IL_0189:
							num2 = 2;
							continue;
							IL_0149:
							goto IL_0189;
							goto IL_0149;
							IL_01A4:
							num++;
							num2 = 4;
						}
						IL_01F0:
						goto IL_024F;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0200;
					IL_024F:
					num2 = 9;
					continue;
				case 8:
					if (this.ᝎ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0200;
				case 9:
					if (true)
					{
					}
					if (this.\u177E.Count > 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_00D5;
				}
				break;
				IL_00D5:
				num2 = 8;
				continue;
				IL_0200:
				this.ᜀ(new RowFormat());
				num2 = 0;
			}
		}
		IL_0114:
		IL_028A:
		this.\u1753 = -1;
		this.ᝏ = null;
		this.\u171D.Clear();
		this.ᜬ = new Stack<Dictionary<int, CellFormat>>(this.ᜭ.ToArray());
		this.\u177E = new Stack<RowFormat>(this.\u177F.ToArray());
	}

	// Token: 0x060019BF RID: 6591 RVA: 0x0019F72C File Offset: 0x0019E72C
	private void ᜄ(string A_0, string A_1, string A_2)
	{
		for (;;)
		{
			if (true)
			{
			}
			this.\u177A = this.\u1779;
			this.\u1779 = Convert.ToInt32(A_2);
			this.\u1753++;
			this.\u171D = this.ᜬ.Pop();
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00A4;
				case 1:
					if (!this.\u171D.ContainsKey(this.\u1753))
					{
						num = 8;
						continue;
					}
					goto IL_018F;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0073;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				case 3:
					goto IL_0073;
				case 4:
					this.\u171B().CellWidth = this.ᜂ((this.\u1779 - this.\u177A).ToString());
					num = 0;
					continue;
				case 5:
					if (this.\u171D.Count > 0)
					{
						num = 4;
						continue;
					}
					this.\u171B().CellWidth = this.ᜂ((this.\u1779 - this.\u177B).ToString());
					num = 7;
					continue;
				case 6:
					goto IL_014D;
				case 7:
					goto IL_00A4;
				case 8:
					this.\u171D.Add(this.\u1753, this.\u171B());
					num = 6;
					continue;
				}
				break;
				IL_0073:
				if (!this.\u177C)
				{
					num = 2;
					continue;
				}
				IL_00A4:
				num = 1;
			}
		}
		IL_014D:
		IL_018F:
		this.ᜬ.Push(this.\u171D);
		this.ᜀ(new CellFormat());
		this.\u1732 = false;
		this.\u1735 = false;
		this.\u1734 = false;
		this.\u1733 = false;
		this.\u177C = false;
	}

	// Token: 0x060019C0 RID: 6592 RVA: 0x0019F908 File Offset: 0x0019E908
	private string ᜄ(string A_0)
	{
		int num = 4;
		switch (0)
		{
		default:
		{
			string text2;
			for (;;)
			{
				int length = A_0.Length;
				string text = A_0.Substring(1, 2);
				text2 = this.ᜃ(text);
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
					int num2 = 7;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return text2;
						case 1:
							goto IL_00A2;
						case 2:
							if (text != ClipboardData.b("奩੫", num))
							{
								num2 = 4;
								continue;
							}
							goto IL_00C3;
						case 3:
							text2 += A_0.Substring(3, length - 3);
							num2 = 0;
							continue;
						case 4:
						{
							int num3 = int.Parse(text, NumberStyles.HexNumber);
							this.អ.Add((byte)num3);
							text2 = this.ᜀ(this.អ);
							this.អ.Clear();
							num2 = 1;
							continue;
						}
						case 5:
							goto IL_00A2;
						case 6:
							if (this.ᜎ.StartsWith(ClipboardData.b("Ὡ", num)))
							{
								num2 = 10;
								continue;
							}
							goto IL_00A2;
						case 7:
							if (text2 == null)
							{
								num2 = 9;
								continue;
							}
							goto IL_00C3;
						case 8:
							if (length > 3)
							{
								num2 = 3;
								continue;
							}
							return text2;
						case 9:
							num2 = 2;
							continue;
						case 10:
							text2 = ((char)Convert.ToInt32(this.ᜐ)).ToString();
							if (true)
							{
							}
							num2 = 5;
							continue;
						}
						break;
						IL_00A2:
						num2 = 8;
						continue;
						IL_00C3:
						num2 = 6;
					}
					break;
				}
				}
			}
			return text2;
		}
		}
	}

	// Token: 0x060019C1 RID: 6593 RVA: 0x0019FADC File Offset: 0x0019EADC
	private string ᜀ(List<byte> A_0)
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				long num = (long)A_0.Count;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006E;
					case 1:
						goto IL_0138;
					case 2:
						if (num > 0L)
						{
							num2 = 3;
							continue;
						}
						goto IL_013A;
					case 3:
					{
						byte[] array = A_0.ToArray();
						char[] array2 = new char[num];
						int num3 = 0;
						bool flag = false;
						num2 = 7;
						continue;
					}
					case 4:
						num2 = 6;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_013A;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							bool flag;
							if (!flag)
							{
								num2 = 4;
								continue;
							}
							goto IL_013A;
						}
						}
						break;
					case 6:
					{
						byte[] array;
						int num3;
						if (num3 >= array.Length)
						{
							num2 = 1;
							continue;
						}
						char[] array2;
						bool flag;
						int num4;
						int num5;
						this.ឡ.Convert(array, num3, array.Length - num3, array2, 0, array2.Length, true, out num4, out num5, out flag);
						stringBuilder.Append(array2, 0, num5);
						num3 += num5;
						num2 = 0;
						continue;
					}
					case 7:
						goto IL_006E;
					}
					break;
					IL_006E:
					num2 = 5;
				}
			}
			IL_0138:
			IL_013A:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x060019C2 RID: 6594 RVA: 0x0019FC2C File Offset: 0x0019EC2C
	private string ᜃ(string A_0)
	{
		int num = 5;
		string text;
		for (;;)
		{
			text = null;
			int num2 = 13;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return text;
				case 1:
					return text;
				case 2:
					return text;
				case 3:
					return text;
				case 4:
					return text;
				case 5:
					return text;
				case 6:
					return text;
				case 7:
					return text;
				case 8:
				{
					int num3;
					if (spr᧓.\u1739.TryGetValue(A_0, out num3))
					{
						num2 = 19;
						continue;
					}
					return text;
				}
				case 9:
					return text;
				case 10:
					return text;
				case 11:
					return text;
				case 12:
					return text;
				case 13:
					if (A_0 != null)
					{
						num2 = 34;
						continue;
					}
					return text;
				case 14:
					return text;
				case 15:
					return text;
				case 16:
					return text;
				case 17:
					return text;
				case 18:
					return text;
				case 19:
					num2 = 25;
					continue;
				case 20:
					return text;
				case 21:
					goto IL_03E8;
				case 22:
					if (spr᧓.\u1739 == null)
					{
						num2 = 24;
						continue;
					}
					goto IL_03E8;
				case 23:
					return text;
				case 24:
					spr᧓.\u1739 = new Dictionary<string, int>(26)
					{
						{
							ClipboardData.b("卪嵬", num),
							0
						},
						{
							ClipboardData.b("卪幬", num),
							1
						},
						{
							ClipboardData.b("卪奬", num),
							2
						},
						{
							ClipboardData.b("卪塬", num),
							3
						},
						{
							ClipboardData.b("卪孬", num),
							4
						},
						{
							ClipboardData.b("卪婬", num),
							5
						},
						{
							ClipboardData.b("卪啬", num),
							6
						},
						{
							ClipboardData.b("卪呬", num),
							7
						},
						{
							ClipboardData.b("卪ⱬ", num),
							8
						},
						{
							ClipboardData.b("卪⽬", num),
							9
						},
						{
							ClipboardData.b("卪\u2e6c", num),
							10
						},
						{
							ClipboardData.b("卪⡬", num),
							11
						},
						{
							ClipboardData.b("剪屬", num),
							12
						},
						{
							ClipboardData.b("剪彬", num),
							13
						},
						{
							ClipboardData.b("剪幬", num),
							14
						},
						{
							ClipboardData.b("剪奬", num),
							15
						},
						{
							ClipboardData.b("剪塬", num),
							16
						},
						{
							ClipboardData.b("剪孬", num),
							17
						},
						{
							ClipboardData.b("剪婬", num),
							18
						},
						{
							ClipboardData.b("剪呬", num),
							19
						},
						{
							ClipboardData.b("剪ⱬ", num),
							20
						},
						{
							ClipboardData.b("剪⽬", num),
							21
						},
						{
							ClipboardData.b("剪\u2e6c", num),
							22
						},
						{
							ClipboardData.b("剪⡬", num),
							23
						},
						{
							ClipboardData.b("剪⭬", num),
							24
						},
						{
							ClipboardData.b("奪嵬", num),
							25
						}
					};
					num2 = 21;
					continue;
				case 25:
				{
					int num3;
					switch (num3)
					{
					case 0:
						text = ClipboardData.b("읊", num);
						num2 = 0;
						continue;
					case 1:
						if (true)
						{
						}
						text = ClipboardData.b("參", num);
						num2 = 5;
						continue;
					case 2:
						text = ClipboardData.b("畊", num);
						num2 = 3;
						continue;
					case 3:
						text = ClipboardData.b("䕪䍬䅮", num);
						num2 = 2;
						continue;
					case 4:
						break;
					case 5:
						text = ClipboardData.b("䩊", num);
						num2 = 17;
						continue;
					case 6:
						text = ClipboardData.b("굨", num);
						num2 = 6;
						continue;
					case 7:
						text = ClipboardData.b("孊", num);
						num2 = 28;
						continue;
					case 8:
						text = ClipboardData.b("୫", num);
						num2 = 33;
						continue;
					case 9:
						text = ClipboardData.b("削", num);
						num2 = 12;
						continue;
					case 10:
						text = ClipboardData.b("㥫", num);
						num2 = 4;
						continue;
					case 11:
						text = ClipboardData.b("ᙫ", num);
						num2 = 11;
						continue;
					case 12:
						text = ClipboardData.b("獊", num);
						num2 = 10;
						continue;
					case 13:
						text = ClipboardData.b("䱪", num);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num2 = 20;
							continue;
						}
						break;
					case 14:
						text = ClipboardData.b("睊", num);
						num2 = 23;
						continue;
					case 15:
						text = ClipboardData.b("癊", num);
						num2 = 15;
						continue;
					case 16:
						text = ClipboardData.b("䥊", num);
						num2 = 31;
						continue;
					case 17:
						text = ClipboardData.b("硊", num);
						num2 = 32;
						continue;
					case 18:
						text = ClipboardData.b("罊", num);
						num2 = 29;
						continue;
					case 19:
						text = ClipboardData.b("䥋", num);
						num2 = 27;
						continue;
					case 20:
						text = ClipboardData.b("੫", num);
						num2 = 1;
						continue;
					case 21:
						text = ClipboardData.b("兊", num);
						num2 = 16;
						continue;
					case 22:
						text = ClipboardData.b("㡫", num);
						num2 = 26;
						continue;
					case 23:
						text = ClipboardData.b("ᕫ", num);
						num2 = 9;
						continue;
					case 24:
						text = ClipboardData.b("፫", num);
						num2 = 14;
						continue;
					case 25:
						text = ClipboardData.b("䭪", num);
						num2 = 30;
						continue;
					default:
						num2 = 35;
						continue;
					}
					text = ClipboardData.b("䭊", num);
					num2 = 18;
					continue;
				}
				case 26:
					return text;
				case 27:
					return text;
				case 28:
					return text;
				case 29:
					return text;
				case 30:
					return text;
				case 31:
					return text;
				case 32:
					return text;
				case 33:
					return text;
				case 34:
					num2 = 22;
					continue;
				case 35:
					num2 = 7;
					continue;
				}
				break;
				IL_03E8:
				num2 = 8;
			}
		}
		return text;
	}

	// Token: 0x060019C3 RID: 6595 RVA: 0x001A0394 File Offset: 0x0019F394
	private void ᜀ(sprᭊ.ᜀ A_0, sprᭊ.ᜀ A_1)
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
		A_1.ᜈ = A_0.ᜈ;
		A_1.\u1713 = A_0.\u1713;
		A_1.ᜃ = A_0.ᜃ;
		A_1.\u1712 = A_0.\u1712;
		A_1.ᜂ = A_0.ᜂ;
		A_1.ᜁ = A_0.ᜁ;
		A_1.ᜇ = A_0.ᜇ;
		A_1.ᜉ = A_0.ᜉ;
		A_1.ᜊ = A_0.ᜊ;
		A_1.ᜄ = A_0.ᜄ;
		A_1.ᜎ = A_0.ᜎ;
		A_1.ᜋ = A_0.ᜋ;
		A_1.ᜀ = A_0.ᜀ;
		A_1.ᜐ = A_0.ᜐ;
		A_1.ᜆ = A_0.ᜆ;
		A_1.ᜍ = A_0.ᜍ;
		A_1.ᜌ = A_0.ᜌ;
		A_1.ᜏ = A_0.ᜏ;
		A_1.ᜑ = A_0.ᜑ;
		A_1.ᜅ = A_0.ᜅ;
		A_1.\u1714 = A_0.\u1714;
		A_1.\u1715 = A_0.\u1715;
		A_1.\u1716 = A_0.\u1716;
	}

	// Token: 0x060019C4 RID: 6596 RVA: 0x001A04E4 File Offset: 0x0019F4E4
	private void ᜀ(ParagraphFormat A_0)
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
		A_0.AfterSpacing = 0f;
		A_0.BeforeSpacing = 0f;
		A_0.HorizontalAlignment = HorizontalAlignment.Left;
		A_0.LeftIndent = 0f;
		A_0.RightIndent = 0f;
		A_0.RightIndentBi = 0f;
		A_0.FirstLineIndentBi = 0f;
		A_0.BackColor = Color.Empty;
		A_0.ForeColor = Color.Empty;
		A_0.LineSpacing = 0f;
		A_0.LineSpacingRule = LineSpacingRule.AtLeast;
		A_0.TextureStyle = TextureStyle.TextureNone;
		A_0.Tabs.Clear();
	}

	// Token: 0x060019C5 RID: 6597 RVA: 0x001A05A4 File Offset: 0x0019F5A4
	private void ᜂ()
	{
		int num = 23;
		spr\u23DB spr_u23DB;
		for (;;)
		{
			Body body;
			Body body2;
			spr\u19CB.PrepareTableState prepareTableState;
			switch (num)
			{
			case 0:
				if (this.ᝎ == null)
				{
					num = 16;
					continue;
				}
				goto IL_018B;
			case 1:
				if (spr_u23DB.ᜀ)
				{
					num = 24;
					continue;
				}
				goto IL_00B7;
			case 2:
				body = this.ᝢ;
				goto IL_01CC;
			case 3:
				goto IL_00B7;
			case 4:
				num = 32;
				continue;
			case 5:
				goto IL_0306;
			case 6:
				if (this.ᝏ == null)
				{
					num = 19;
					continue;
				}
				num = 17;
				continue;
			case 7:
				goto IL_0117;
			case 8:
				goto IL_00B7;
			case 9:
				goto IL_0153;
			case 10:
				this.ᝪ.Push(body2);
				num = 11;
				continue;
			case 11:
				goto IL_0186;
			case 12:
				num = 6;
				continue;
			case 13:
				this.ᝬ = false;
				num = 5;
				continue;
			case 14:
				body = this.ᜟ().Body;
				goto IL_01CC;
			case 15:
				goto IL_018B;
			case 16:
				this.ᝎ = new Table(this.ᜣ);
				num = 22;
				continue;
			case 17:
				if (this.ᝬ)
				{
					num = 34;
					continue;
				}
				goto IL_00B7;
			case 18:
				num = 14;
				continue;
			case 19:
				num = 0;
				continue;
			case 20:
				if (this.ᝎ != null)
				{
					num = 27;
					continue;
				}
				goto IL_0153;
			case 21:
				if (spr_u23DB.ᜂ == 0)
				{
					num = 10;
					continue;
				}
				goto IL_0218;
			case 22:
				if (this.ᜫ().TableWidthType == WidthType.Percentage)
				{
					num = 30;
					continue;
				}
				goto IL_018B;
			case 24:
				num = 29;
				continue;
			case 25:
				this.ᝤ = 1;
				num = 7;
				continue;
			case 26:
				return;
			case 27:
				this.ᝐ = this.ᝎ.LastRow.AddCell();
				num = 9;
				continue;
			case 28:
				switch (prepareTableState)
				{
				case spr\u19CB.PrepareTableState.EnterTable:
					num = 21;
					continue;
				case spr\u19CB.PrepareTableState.LeaveTable:
					goto IL_0429;
				default:
					num = 26;
					continue;
				}
				break;
			case 29:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					if (spr_u23DB.ᜃ != spr\u19CB.PrepareTableState.LeaveTable)
					{
						num = 12;
						continue;
					}
					goto IL_00B7;
				}
				break;
			case 30:
				(this.ᝎ as Table).PreferredWidth = new PreferredWidth(this.ᜫ().TableWidthType, (short)this.ᜫ().TableWidth);
				num = 15;
				continue;
			case 31:
				if (this.ᝢ == null)
				{
					num = 18;
					continue;
				}
				num = 2;
				continue;
			case 32:
				if (this.ᝤ == 0)
				{
					num = 25;
					continue;
				}
				goto IL_0117;
			case 33:
				if (this.ᝬ)
				{
					num = 13;
					continue;
				}
				goto IL_0306;
			case 34:
				num = 20;
				continue;
			}
			if (this.ᝩ)
			{
				num = 4;
				continue;
			}
			goto IL_0117;
			IL_00B7:
			num = 33;
			continue;
			IL_0117:
			spr_u23DB = new spr\u23DB(this.ᝩ, this.ᝤ, this.ᝣ);
			num = 31;
			continue;
			IL_0153:
			this.ᝢ = this.ᝐ;
			num = 8;
			continue;
			IL_018B:
			this.ᝏ = this.ᝎ.AddRow(false, false);
			this.ᝐ = this.ᝏ.AddCell(false);
			this.ᝢ = this.ᝐ;
			num = 3;
			continue;
			IL_01CC:
			body2 = body;
			num = 1;
			continue;
			IL_0306:
			prepareTableState = spr_u23DB.ᜃ;
			num = 28;
		}
		IL_0186:
		IL_0218:
		this.ᜀ(spr_u23DB.ᜁ);
		return;
		IL_0429:
		this.ᜁ(spr_u23DB.ᜁ);
	}

	// Token: 0x060019C6 RID: 6598 RVA: 0x001A09E8 File Offset: 0x0019F9E8
	private void ᜀ(bool A_0)
	{
		int num = 7;
		spr\u23DB spr_u23DB;
		for (;;)
		{
			Body body;
			Body body2;
			spr\u19CB.PrepareTableState prepareTableState;
			switch (num)
			{
			case 0:
				if (this.ᝎ == null)
				{
					num = 1;
					continue;
				}
				goto IL_0184;
			case 1:
				this.ᝎ = new Table(this.ᜣ);
				num = 4;
				continue;
			case 2:
				goto IL_00AF;
			case 3:
				this.ᝬ = false;
				num = 21;
				continue;
			case 4:
				goto IL_0184;
			case 5:
				this.ᝐ = this.ᝎ.LastRow.AddCell();
				num = 32;
				continue;
			case 6:
				if (this.ᝏ == null)
				{
					num = 30;
					continue;
				}
				num = 20;
				continue;
			case 8:
				this.ᝪ.Push(body);
				goto IL_0174;
			case 9:
				num = 28;
				continue;
			case 10:
				body2 = this.ᝢ;
				goto IL_01C5;
			case 11:
				if (spr_u23DB.ᜃ != spr\u19CB.PrepareTableState.LeaveTable)
				{
					num = 15;
					continue;
				}
				goto IL_00AF;
			case 12:
				num = 11;
				continue;
			case 13:
				if (spr_u23DB.ᜀ)
				{
					num = 12;
					continue;
				}
				goto IL_00AF;
			case 14:
				if (this.ᝬ)
				{
					num = 3;
					continue;
				}
				goto IL_02D1;
			case 15:
				num = 6;
				continue;
			case 16:
				if (this.ᝎ != null)
				{
					num = 5;
					continue;
				}
				goto IL_014C;
			case 17:
				if (spr_u23DB.ᜂ == 0)
				{
					num = 8;
					continue;
				}
				goto IL_0211;
			case 18:
				goto IL_00AF;
			case 19:
				num = 16;
				continue;
			case 20:
				if (this.ᝬ)
				{
					num = 19;
					continue;
				}
				goto IL_00AF;
			case 21:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0174;
				default:
					if (false)
					{
					}
					goto IL_02D1;
				}
				break;
			case 22:
				goto IL_017F;
			case 23:
				if (this.ᝢ == null)
				{
					num = 24;
					continue;
				}
				num = 10;
				continue;
			case 24:
				num = 27;
				continue;
			case 25:
				this.ᝤ = 1;
				num = 31;
				continue;
			case 26:
				goto IL_02FF;
			case 27:
				body2 = this.ᜟ().Body;
				goto IL_01C5;
			case 28:
				if (this.ᝤ == 0)
				{
					num = 25;
					continue;
				}
				goto IL_010F;
			case 29:
				switch (prepareTableState)
				{
				case spr\u19CB.PrepareTableState.EnterTable:
					num = 17;
					continue;
				case spr\u19CB.PrepareTableState.LeaveTable:
					goto IL_03CA;
				default:
					num = 26;
					continue;
				}
				break;
			case 30:
				num = 0;
				continue;
			case 31:
				goto IL_010F;
			case 32:
				goto IL_014C;
			}
			if (this.ᝩ)
			{
				num = 9;
				continue;
			}
			goto IL_010F;
			IL_00AF:
			num = 14;
			continue;
			IL_010F:
			spr_u23DB = new spr\u23DB(this.ᝩ, this.ᝤ, this.ᝣ, A_0);
			num = 23;
			continue;
			IL_014C:
			this.ᝢ = this.ᝐ;
			num = 2;
			continue;
			IL_0174:
			num = 22;
			continue;
			IL_0184:
			this.ᝏ = this.ᝎ.AddRow(false, false);
			this.ᝐ = this.ᝏ.AddCell(false);
			this.ᝢ = this.ᝐ;
			num = 18;
			continue;
			IL_01C5:
			body = body2;
			num = 13;
			continue;
			IL_02D1:
			prepareTableState = spr_u23DB.ᜃ;
			num = 29;
		}
		IL_017F:
		IL_0211:
		this.ᜀ(spr_u23DB.ᜁ);
		return;
		IL_02FF:
		if (true)
		{
		}
		return;
		IL_03CA:
		this.ᜁ(spr_u23DB.ᜁ);
	}

	// Token: 0x060019C7 RID: 6599 RVA: 0x001A0DCC File Offset: 0x0019FDCC
	private void ᜁ(int A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᝫ.Count <= A_0)
				{
					num = 2;
					continue;
				}
				this.ᝫ.Pop();
				num = 4;
				continue;
			case 2:
				goto IL_002A;
			case 3:
				if (A_0 == 0)
				{
					num = 5;
					continue;
				}
				goto IL_00E3;
			case 5:
				goto IL_0040;
			}
			goto IL_0028;
			IL_002A:
			num = 3;
			continue;
			IL_0042:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002A;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				num = 0;
				continue;
			}
			IL_0028:
			goto IL_0042;
		}
		IL_0040:
		this.ᝢ = this.ᝪ.Pop();
		this.ᝢ.Items.Add(this.ᝎ);
		this.ᝎ = null;
		this.ᝣ = A_0;
		return;
		IL_00E3:
		Table table = this.ᝎ as Table;
		this.ᝎ = this.ᝫ.Pop();
		this.ᝏ = this.ᝎ.LastRow;
		this.ᝢ = this.ᝎ.LastCell;
		this.ᝢ.Items.Add(table);
	}

	// Token: 0x060019C8 RID: 6600 RVA: 0x001A0F10 File Offset: 0x0019FF10
	private void ᜀ(int A_0)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᝫ.Push(this.ᝎ as Table);
				num = 7;
				continue;
			case 2:
				(this.ᝎ as Table).PreferredWidth = new PreferredWidth(this.ᜫ().TableWidthType, (short)this.ᜫ().TableWidth);
				num = 4;
				continue;
			case 3:
				if (this.ᝫ.Count >= A_0 - 1)
				{
					num = 6;
					continue;
				}
				num = 9;
				continue;
			case 4:
				goto IL_003D;
			case 5:
				if (this.ᜫ().TableWidthType == WidthType.Percentage)
				{
					num = 2;
					continue;
				}
				goto IL_003D;
			case 6:
				return;
			case 7:
				if (true)
				{
				}
				goto IL_006A;
			case 9:
				if (this.ᝎ == null)
				{
					goto IL_006A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0060;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			}
			goto IL_0038;
			IL_0060:
			num = 1;
			continue;
			IL_003D:
			this.ᝢ = this.ᝎ.AddRow(false, false).AddCell(false);
			goto IL_0060;
			IL_006A:
			this.ᝎ = new Table(this.ᜣ);
			num = 5;
			continue;
			IL_00DD:
			num = 3;
			continue;
			IL_0038:
			goto IL_00DD;
		}
	}

	// Token: 0x060019C9 RID: 6601 RVA: 0x001A1090 File Offset: 0x001A0090
	private void ᜀ(string A_0, string A_1, string A_2, ListFormat A_3)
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
		{
			if (false)
			{
			}
			using (Dictionary<string, string>.Enumerator enumerator = this.ᝉ.GetEnumerator())
			{
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						if (!enumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						KeyValuePair<string, string> keyValuePair = enumerator.Current;
						num = 1;
						continue;
					}
					case 1:
					{
						KeyValuePair<string, string> keyValuePair;
						if (keyValuePair.Key == A_0)
						{
							num = 3;
							continue;
						}
						break;
					}
					case 2:
						goto IL_00E0;
					case 3:
					{
						KeyValuePair<string, string> keyValuePair;
						string value = keyValuePair.Value;
						A_3.ApplyStyle(value);
						A_3.ListLevelNumber = 0;
						num = 5;
						continue;
					}
					case 4:
						goto IL_00D5;
					case 5:
						goto IL_00D5;
					}
					IL_0095:
					num = 0;
					continue;
					goto IL_0095;
					IL_00D5:
					num = 2;
				}
				IL_00E0:;
			}
			break;
		}
		}
	}

	// Token: 0x060019CA RID: 6602 RVA: 0x001A11A0 File Offset: 0x001A01A0
	private void ᜁ()
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᝄ.ᜂ() > 0f)
				{
					num = 11;
					continue;
				}
				goto IL_030B;
			case 1:
				goto IL_01AD;
			case 2:
				if (this.ᝄ.ᜋ.Height > 0f)
				{
					num = 15;
					continue;
				}
				goto IL_0111;
			case 4:
				if (this.ᝄ.ᜀ() > 0f)
				{
					num = 12;
					continue;
				}
				goto IL_01DD;
			case 5:
				this.ᜟ().PageSetup.Margins.Right = this.ᝄ.ᜁ();
				num = 14;
				continue;
			case 6:
				goto IL_01DD;
			case 7:
				if (true)
				{
				}
				if (this.ᝄ.ᜌ != PageOrientation.Portrait)
				{
					num = 18;
					continue;
				}
				return;
			case 8:
				if (this.ᝄ.ᜋ.Width > 0f)
				{
					num = 9;
					continue;
				}
				goto IL_0111;
			case 9:
				num = 2;
				continue;
			case 10:
				return;
			case 11:
				IL_01D8:
				this.ᜟ().PageSetup.Margins.Left = this.ᝄ.ᜂ();
				num = 16;
				continue;
			case 12:
				this.ᜟ().PageSetup.Margins.Top = this.ᝄ.ᜀ();
				num = 6;
				continue;
			case 13:
				if (this.ᝄ.ᜁ() > 0f)
				{
					num = 5;
					continue;
				}
				goto IL_02DB;
			case 14:
				goto IL_02DB;
			case 15:
				this.ᜟ().PageSetup.PageSize = this.ᝄ.ᜋ;
				num = 17;
				continue;
			case 16:
				goto IL_030B;
			case 17:
				goto IL_0111;
			case 18:
				this.ᜟ().PageSetup.Orientation = this.ᝄ.ᜌ;
				num = 10;
				continue;
			case 19:
				this.ᜟ().PageSetup.Margins.Bottom = this.ᝄ.ᜃ();
				num = 1;
				continue;
			}
			if (this.ᝄ.ᜃ() > 0f)
			{
				num = 19;
				continue;
			}
			goto IL_01AD;
			IL_0111:
			this.ᜟ().PageSetup.HeaderDistance = this.ᝄ.ᜄ;
			this.ᜟ().PageSetup.FooterDistance = this.ᝄ.ᜅ;
			this.ᜟ().PageSetup.DefaultTabWidth = this.ᝄ.ᜉ;
			this.ᜟ().PageSetup.VerticalAlignment = this.ᝄ.ᜊ;
			num = 7;
			continue;
			IL_01AD:
			num = 0;
			continue;
			IL_030B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01D8;
			default:
				if (false)
				{
				}
				num = 13;
				continue;
			}
			IL_01DD:
			SizeF sizeF = this.ᝄ.ᜋ;
			num = 8;
			continue;
			IL_02DB:
			num = 4;
		}
	}

	// Token: 0x060019CB RID: 6603 RVA: 0x001A1504 File Offset: 0x001A0504
	private void ᜃ(string A_0, string A_1, string A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 32;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (spr᧓.\u173A.TryGetValue(A_1, out num3))
					{
						num2 = 16;
						continue;
					}
					return;
				}
				case 1:
					num2 = 19;
					continue;
				case 2:
				{
					int num4;
					switch (num4)
					{
					case 0:
						goto IL_09DD;
					case 1:
						goto IL_06D1;
					case 2:
						goto IL_0A26;
					case 3:
						goto IL_042A;
					default:
						num2 = 22;
						continue;
					}
					break;
				}
				case 3:
					num2 = 24;
					continue;
				case 4:
					if (this.ᜟ().PageSetup != null)
					{
						num2 = 27;
						continue;
					}
					return;
				case 5:
					if (this.ᜟ() != null)
					{
						num2 = 6;
						continue;
					}
					return;
				case 6:
					num2 = 36;
					continue;
				case 7:
					num2 = 12;
					continue;
				case 8:
					spr᧓.\u173A = new Dictionary<string, int>(28)
					{
						{
							ClipboardData.b("ṬݮŰŲٴ᭶൸", num),
							0
						},
						{
							ClipboardData.b("\u036cnὰrᵴݶॸቺṼ\u0b7e", num),
							1
						},
						{
							ClipboardData.b("ṬݮŰͲᱴᑶ൸", num),
							2
						},
						{
							ClipboardData.b("ᵬٮተrᙴᙶᕸṺռ", num),
							3
						},
						{
							ClipboardData.b("ᵬٮተrᙴᙶᕸṺѼ", num),
							4
						},
						{
							ClipboardData.b("ᵬٮተѲቴᡶᡸ\u177a", num),
							5
						},
						{
							ClipboardData.b("ᵬٮተ\u1b72ቴᡶᡸ\u177a", num),
							6
						},
						{
							ClipboardData.b("ᵬٮተѲ", num),
							7
						},
						{
							ClipboardData.b("ᵬٮተ\u1b72", num),
							8
						},
						{
							ClipboardData.b("ṬݮŰѲݴ", num),
							9
						},
						{
							ClipboardData.b("ṬݮŰѲݴᱶ", num),
							10
						},
						{
							ClipboardData.b("ṬݮŰ\u1a72᭴Ѷ൸", num),
							11
						},
						{
							ClipboardData.b("ṬݮŰᅲ\u0c74ݶᡸॺᱼ", num),
							12
						},
						{
							ClipboardData.b("ṬݮŰᅲ\u0c74\u1a76ᡸॺ\u1a7cᙾ\uef80", num),
							13
						},
						{
							ClipboardData.b("ṬݮŰᅲ\u0c74ݶᡸᱺ\u187c", num),
							14
						},
						{
							ClipboardData.b("ṬݮŰᅲ\u0c74ṶṸᕺቼൾ\ue480", num),
							15
						},
						{
							ClipboardData.b("ṬݮŰᅲ൴ݶᡸᱺ\u187c", num),
							16
						},
						{
							ClipboardData.b("ṬݮŰᅲ൴\u1a76ᡸॺ\u1a7cᙾ\uef80", num),
							17
						},
						{
							ClipboardData.b("ṬݮŰᅲ൴ᑶᙸ\u177aࡼቾ\uef80", num),
							18
						},
						{
							ClipboardData.b("ṬݮŰᅲ൴ṶṸᕺቼൾ\ue480", num),
							19
						},
						{
							ClipboardData.b("ṬݮŰὲ\u1074ᅶ൸", num),
							20
						},
						{
							ClipboardData.b("ṬݮŰݲ\u1a74ݶ", num),
							21
						},
						{
							ClipboardData.b("ṬݮŰŲᱴၶᅸ\u0f7a", num),
							22
						},
						{
							ClipboardData.b("ṬݮŰᅲ\u1a74Ͷ൸ᑺၼ", num),
							23
						},
						{
							ClipboardData.b("ṬݮŰᕲ\u1774᭶\u0e78\u0f7aռ\u0b7e", num),
							24
						},
						{
							ClipboardData.b("ᵬnɰੲŴ", num),
							25
						},
						{
							ClipboardData.b("ᵬnɰੲᙴ", num),
							26
						},
						{
							ClipboardData.b("ᵬnɰੲ\u1774", num),
							27
						}
					};
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_03C7;
					default:
						if (false)
						{
						}
						num2 = 41;
						continue;
					}
					break;
				case 9:
					if (this.ᜟ().PageSetup != null)
					{
						num2 = 15;
						continue;
					}
					goto IL_02BC;
				case 10:
					if (Convert.ToInt32(A_2) == 1)
					{
						num2 = 42;
						continue;
					}
					goto IL_0788;
				case 11:
					goto IL_0A66;
				case 12:
					if ((float)Convert.ToInt32(A_2) > this.ᜟ().PageSetup.PageSize.Width)
					{
						num2 = 25;
						continue;
					}
					return;
				case 13:
					if (!this.ᜠ)
					{
						num2 = 11;
						continue;
					}
					return;
				case 14:
					goto IL_03C2;
				case 15:
					goto IL_0752;
				case 16:
					num2 = 26;
					continue;
				case 17:
					if ((float)Convert.ToInt32(A_2) > this.ᜟ().PageSetup.PageSize.Height)
					{
						num2 = 14;
						continue;
					}
					return;
				case 18:
					num2 = 9;
					continue;
				case 19:
					if (this.ᜟ() != null)
					{
						num2 = 18;
						continue;
					}
					goto IL_02BC;
				case 20:
					goto IL_02F7;
				case 21:
					return;
				case 22:
					return;
				case 23:
					goto IL_09D8;
				case 24:
					if (spr᧓.\u173A == null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0A86;
				case 25:
					goto IL_0202;
				case 26:
				{
					int num3;
					switch (num3)
					{
					case 0:
						goto IL_0757;
					case 1:
						goto IL_016D;
					case 2:
						goto IL_07D7;
					case 3:
						goto IL_0286;
					case 4:
						goto IL_09A3;
					case 5:
						goto IL_0273;
					case 6:
						goto IL_0345;
					case 7:
						this.ᜦ.ᜍ = Convert.ToInt32(A_2);
						num2 = 5;
						continue;
					case 8:
						goto IL_03C7;
					case 9:
					{
						int num5 = Convert.ToInt32(A_2);
						num2 = 45;
						continue;
					}
					case 10:
					{
						int num4 = Convert.ToInt32(A_2);
						num2 = 2;
						continue;
					}
					case 11:
						goto IL_0A34;
					case 12:
						goto IL_010D;
					case 13:
						goto IL_01B2;
					case 14:
						goto IL_09EA;
					case 15:
						num2 = 29;
						continue;
					case 16:
						goto IL_0A12;
					case 17:
						goto IL_08CF;
					case 18:
						goto IL_0175;
					case 19:
						num2 = 13;
						continue;
					case 20:
						goto IL_09FF;
					case 21:
						goto IL_0951;
					case 22:
						num2 = 33;
						continue;
					case 23:
						num2 = 44;
						continue;
					case 24:
						num2 = 10;
						continue;
					case 25:
						goto IL_0AB7;
					case 26:
						goto IL_0234;
					case 27:
						this.ᜦ.ᜊ = ShapeVerticalAlignment.Bottom;
						num2 = 31;
						continue;
					default:
						num2 = 34;
						continue;
					}
					break;
				}
				case 27:
					num2 = 17;
					continue;
				case 28:
					if (A_1 != null)
					{
						num2 = 3;
						continue;
					}
					return;
				case 29:
					if (!this.ᜟ)
					{
						num2 = 23;
						continue;
					}
					return;
				case 30:
					if (this.ᜟ() != null)
					{
						num2 = 43;
						continue;
					}
					return;
				case 31:
					goto IL_0A83;
				case 33:
					if (this.ᜦ.ᜅ == 0f)
					{
						num2 = 38;
						continue;
					}
					return;
				case 34:
					return;
				case 35:
					num2 = 28;
					continue;
				case 36:
					if (this.ᜟ().PageSetup != null)
					{
						num2 = 7;
						continue;
					}
					return;
				case 37:
					num2 = 39;
					continue;
				case 38:
					num2 = 40;
					continue;
				case 39:
					if (this.ᜟ().PageSetup != null)
					{
						num2 = 20;
						continue;
					}
					goto IL_015A;
				case 40:
					if (this.ᜟ() != null)
					{
						num2 = 37;
						continue;
					}
					goto IL_015A;
				case 41:
					goto IL_0A86;
				case 42:
					goto IL_01AD;
				case 43:
					num2 = 4;
					continue;
				case 44:
					if (this.ᜦ.ᜆ == 0f)
					{
						num2 = 1;
						continue;
					}
					return;
				case 45:
				{
					int num5;
					switch (num5)
					{
					case 1:
						goto IL_06DE;
					case 2:
						goto IL_02F9;
					case 3:
						goto IL_0306;
					case 4:
						goto IL_0241;
					case 5:
						goto IL_071D;
					default:
						num2 = 21;
						continue;
					}
					break;
				}
				}
				if (this.ᝃ)
				{
					num2 = 35;
					continue;
				}
				return;
				IL_03C7:
				this.ᜦ.ᜎ = Convert.ToInt32(A_2);
				num2 = 30;
				continue;
				IL_0A86:
				num2 = 0;
			}
			IL_010D:
			this.ᜦ.ᜋ = VerticalOrigin.Paragraph;
			this.ᜟ = true;
			return;
			IL_015A:
			this.ᜦ.ᜅ = this.ᜂ(A_2);
			return;
			IL_016D:
			this.ᝃ = false;
			return;
			IL_0175:
			this.ᜦ.ᜌ = HorizontalOrigin.Column;
			this.ᜠ = true;
			return;
			IL_01AD:
			this.ᜦ.ᜇ = true;
			return;
			IL_01B2:
			this.ᜦ.ᜋ = VerticalOrigin.Margin;
			this.ᜟ = true;
			return;
			IL_0202:
			this.ᜦ.ᜁ = this.ᜟ().PageSetup.PageSize.Width;
			return;
			IL_0234:
			this.ᜦ.ᜊ = ShapeVerticalAlignment.Center;
			return;
			IL_0241:
			this.ᜦ.ᜈ = TextWrappingStyle.Tight;
			return;
			IL_0273:
			this.ᜦ.ᜁ = this.ᜂ(A_2);
			return;
			IL_0286:
			this.ᜦ.ᜃ = Convert.ToSingle(A_2);
			return;
			IL_02BC:
			this.ᜦ.ᜆ = this.ᜂ(A_2);
			return;
			IL_02F7:
			this.ᜦ.ᜅ = this.ᜂ(A_2) - this.ᜟ().PageSetup.PageSize.Width;
			return;
			IL_02F9:
			this.ᜦ.ᜈ = TextWrappingStyle.Square;
			return;
			IL_0306:
			this.ᜦ.ᜈ = TextWrappingStyle.InFrontOfText;
			return;
			IL_0345:
			this.ᜦ.ᜀ = this.ᜂ(A_2);
			return;
			IL_03C2:
			this.ᜦ.ᜀ = this.ᜟ().PageSetup.PageSize.Height;
			return;
			IL_042A:
			this.ᜦ.ᜉ = TextWrappingType.Largest;
			return;
			IL_06D1:
			this.ᜦ.ᜉ = TextWrappingType.Left;
			return;
			IL_06DE:
			this.ᜦ.ᜈ = TextWrappingStyle.TopAndBottom;
			return;
			IL_071D:
			this.ᜦ.ᜈ = TextWrappingStyle.Through;
			return;
			IL_0752:
			this.ᜦ.ᜆ = this.ᜂ(A_2) - this.ᜟ().PageSetup.PageSize.Height;
			return;
			IL_0757:
			this.ᝃ = false;
			return;
			IL_0788:
			this.ᜦ.ᜇ = false;
			return;
			IL_07D7:
			if (true)
			{
			}
			this.ᝃ = true;
			return;
			IL_08CF:
			this.ᜦ.ᜌ = HorizontalOrigin.Margin;
			this.ᜠ = true;
			return;
			IL_0951:
			this.ᜦ.ᜆ = this.ᜂ(A_2);
			return;
			IL_09A3:
			this.ᜦ.ᜂ = Convert.ToSingle(A_2);
			return;
			IL_09D8:
			this.ᜦ.ᜋ = VerticalOrigin.Page;
			return;
			IL_09DD:
			this.ᜦ.ᜉ = TextWrappingType.Both;
			return;
			IL_09EA:
			this.ᜦ.ᜋ = VerticalOrigin.Page;
			this.ᜟ = true;
			return;
			IL_09FF:
			this.ᜦ.ᜅ = this.ᜂ(A_2);
			return;
			IL_0A12:
			this.ᜦ.ᜌ = HorizontalOrigin.Page;
			this.ᜠ = true;
			return;
			IL_0A26:
			this.ᜦ.ᜉ = TextWrappingType.Right;
			return;
			IL_0A34:
			this.ᜟ = false;
			this.ᜠ = false;
			return;
			IL_0A66:
			this.ᜦ.ᜌ = HorizontalOrigin.Page;
			return;
			IL_0A83:
			return;
			IL_0AB7:
			this.ᜦ.ᜊ = ShapeVerticalAlignment.Top;
			return;
		}
		}
	}

	// Token: 0x060019CC RID: 6604 RVA: 0x001A1FD8 File Offset: 0x001A0FD8
	private void ᜂ(string A_0, string A_1, string A_2)
	{
		int num = 5;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0091:
			if (A_1 == ClipboardData.b("ᵪ\u086cᵮհቲᥴᕶ", num))
			{
				goto IL_00F7;
			}
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 3;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_1 == ClipboardData.b("ᵪ\u086cᵮհቲᥴͶ", num)))
				{
					num2 = 1;
					continue;
				}
				goto IL_007B;
			case 1:
				num2 = 10;
				continue;
			case 2:
				if (true)
				{
				}
				num2 = 0;
				continue;
			case 4:
				num2 = 5;
				continue;
			case 5:
				if (!(A_1 == ClipboardData.b("ᵪ\u086cᵮհቲᥴᵶ", num)))
				{
					num2 = 9;
					continue;
				}
				this.ᝄ.ᜊ = PageAlignment.Justified;
				num2 = 7;
				continue;
			case 6:
				goto IL_0091;
			case 7:
				goto IL_0125;
			case 8:
				num2 = 12;
				continue;
			case 9:
				return;
			case 10:
				if (!(A_1 == ClipboardData.b("ᵪ\u086cᵮհቲᥴᑶ", num)))
				{
					num2 = 4;
					continue;
				}
				goto IL_00BC;
			case 11:
				num2 = 6;
				continue;
			case 12:
				if (!(A_1 == ClipboardData.b("ᵪ\u086cᵮհቲᥴ", num)))
				{
					num2 = 11;
					continue;
				}
				goto IL_00F7;
			}
			if (A_1 == null)
			{
				return;
			}
			num2 = 8;
		}
		IL_007B:
		this.ᝄ.ᜊ = PageAlignment.Top;
		return;
		IL_00BC:
		this.ᝄ.ᜊ = PageAlignment.Middle;
		return;
		IL_0125:
		return;
		IL_00F7:
		this.ᝄ.ᜊ = PageAlignment.Bottom;
	}

	// Token: 0x060019CD RID: 6605 RVA: 0x001A21A8 File Offset: 0x001A11A8
	private void ᜁ(string A_0, string A_1, string A_2)
	{
		for (;;)
		{
			for (;;)
			{
				if (true)
				{
				}
				int num = Convert.ToInt32(A_2);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00BE;
					case 1:
						num2 = 0;
						continue;
					case 2:
						switch (num)
						{
						case 1:
							goto IL_008F;
						case 2:
							goto IL_0115;
						case 3:
							goto IL_0103;
						case 4:
							goto IL_0127;
						case 5:
							goto IL_007D;
						case 6:
							goto IL_00C3;
						case 7:
							goto IL_006B;
						case 8:
							goto IL_00A1;
						case 9:
							goto IL_00D5;
						default:
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00D5:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_00EB;
			}
		}
		IL_006B:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level7;
		return;
		IL_007D:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level5;
		return;
		IL_008F:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level1;
		return;
		IL_00A1:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level8;
		return;
		IL_00BE:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Body;
		return;
		IL_00C3:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level6;
		return;
		IL_00EB:
		if (false)
		{
		}
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level9;
		return;
		IL_0103:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level3;
		return;
		IL_0115:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level2;
		return;
		IL_0127:
		this.ᜣ().Format.OutlineLevel = OutlineLevel.Level4;
	}

	// Token: 0x060019CE RID: 6606 RVA: 0x001A2300 File Offset: 0x001A1300
	private void ᜀ(string A_0, string A_1, string A_2)
	{
		int num = 7;
		switch (0)
		{
		default:
		{
			int num2 = 169;
			float num4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.\u1733)
					{
						num2 = 695;
						continue;
					}
					goto IL_16C6;
				case 1:
					num2 = 283;
					continue;
				case 2:
					this.ᜫ().Borders.Top.Color = this.ᜪ().ᜃ();
					num2 = 605;
					continue;
				case 3:
					goto IL_25A2;
				case 4:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.Cleared;
					num2 = 157;
					continue;
				case 5:
					this.\u171B().Borders.Top.BorderType = BorderStyle.DotDotDash;
					num2 = 95;
					continue;
				case 6:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 149;
					continue;
				case 7:
					return;
				case 8:
					goto IL_2642;
				case 9:
					if (this.\u1735)
					{
						num2 = 647;
						continue;
					}
					return;
				case 10:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 349;
					continue;
				case 11:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Engrave3D;
					num2 = 299;
					continue;
				case 12:
					if (this.\u1733)
					{
						num2 = 631;
						continue;
					}
					goto IL_3FE9;
				case 13:
					if (this.\u1735)
					{
						num2 = 569;
						continue;
					}
					return;
				case 14:
					this.ᜫ().Borders.Right.Color = this.ᜪ().ᜃ();
					num2 = 658;
					continue;
				case 15:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.Emboss3D;
					num2 = 364;
					continue;
				case 16:
					goto IL_2894;
				case 17:
					goto IL_302E;
				case 18:
					if (this.\u1737)
					{
						num2 = 140;
						continue;
					}
					goto IL_0F3D;
				case 19:
					if (this.\u1732)
					{
						num2 = 383;
						continue;
					}
					goto IL_4B4A;
				case 20:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								Dictionary<int, sprḬ>.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 5;
									continue;
								}
								KeyValuePair<int, sprḬ> keyValuePair = enumerator.Current;
								num2 = 2;
								continue;
							}
							case 2:
							{
								KeyValuePair<int, sprḬ> keyValuePair;
								int num3;
								if (keyValuePair.Key == num3)
								{
									num2 = 4;
									continue;
								}
								break;
							}
							case 3:
								goto IL_52D0;
							case 4:
							{
								KeyValuePair<int, sprḬ> keyValuePair;
								this.ᜁ(keyValuePair.Value);
								num2 = 6;
								continue;
							}
							case 5:
								num2 = 3;
								continue;
							}
							IL_5269:
							num2 = 0;
							continue;
							goto IL_5269;
						}
						IL_52D0:
						goto IL_2B9D;
					}
					finally
					{
						Dictionary<int, sprḬ>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					goto IL_52E3;
					IL_2B9D:
					num2 = 160;
					continue;
				case 21:
					if (this.\u1734)
					{
						num2 = 669;
						continue;
					}
					goto IL_394A;
				case 22:
					if (this.\u173C)
					{
						num2 = 127;
						continue;
					}
					goto IL_2493;
				case 23:
					if (this.\u1733)
					{
						num2 = 534;
						continue;
					}
					goto IL_2A57;
				case 24:
					goto IL_463A;
				case 25:
					goto IL_2871;
				case 26:
					if (this.\u1734)
					{
						num2 = 491;
						continue;
					}
					goto IL_270A;
				case 27:
					if (this.\u173A)
					{
						num2 = 691;
						continue;
					}
					goto IL_22C1;
				case 28:
					if (this.\u173A)
					{
						num2 = 93;
						continue;
					}
					goto IL_2D59;
				case 29:
					goto IL_1E27;
				case 30:
					goto IL_3E55;
				case 31:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.Engrave3D;
					num2 = 43;
					continue;
				case 32:
					if (this.\u1733)
					{
						num2 = 518;
						continue;
					}
					goto IL_59AD;
				case 33:
					goto IL_3AF3;
				case 34:
					goto IL_3C6A;
				case 35:
					goto IL_1EEE;
				case 36:
					if (this.\u1734)
					{
						num2 = 458;
						continue;
					}
					goto IL_3972;
				case 37:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.Double;
					num2 = 431;
					continue;
				case 38:
					goto IL_4B99;
				case 39:
					spr᧓.\u173B = new Dictionary<string, int>(29)
					{
						{
							ClipboardData.b("ཬᵮᕰŲŴᕶᕸ", num),
							0
						},
						{
							ClipboardData.b("ᥬᵮ፰Ųᅴն൸", num),
							1
						},
						{
							ClipboardData.b("ᥬᵮ፰Ųᅴն᭸", num),
							2
						},
						{
							ClipboardData.b("ᥬᵮ፰Ųᅴնᕸ", num),
							3
						},
						{
							ClipboardData.b("ᥬᵮ፰Ųᅴն\u0b78", num),
							4
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴ", num),
							5
						},
						{
							ClipboardData.b("ཬᵮᕰŲ\u1774", num),
							6
						},
						{
							ClipboardData.b("ཬᵮᕰŲᥴ", num),
							7
						},
						{
							ClipboardData.b("ཬᵮᕰŲݴ", num),
							8
						},
						{
							ClipboardData.b("ཬn॰", num),
							9
						},
						{
							ClipboardData.b("ཬᵮᕰŲٴ", num),
							10
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴὶ", num),
							11
						},
						{
							ClipboardData.b("ཬᵮᕰŲᅴᕶ", num),
							12
						},
						{
							ClipboardData.b("ཬᵮᕰŲᅴᡶ൸", num),
							13
						},
						{
							ClipboardData.b("ཬᵮᕰŲᅴᙶ\u0a78፺\u0e7cቾ", num),
							14
						},
						{
							ClipboardData.b("ཬᵮᕰŲᅴᙶ\u0a78፺", num),
							15
						},
						{
							ClipboardData.b("ཬᵮᕰŲᅴᙶ\u0a78፺\u197c᭾", num),
							16
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴ\u1976൸፺ၼ\u187e", num),
							17
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴ\u1976൸፺\u0e7c\u187e", num),
							18
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴ\u1976൸፺ॼᅾ\uf280\ue482", num),
							19
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴὶ൸ᕺၼ\u187e", num),
							20
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴ\u1976൸፺ᅼ\u187e", num),
							21
						},
						{
							ClipboardData.b("ཬᵮᕰŲŴὶ൸ᕺᅼ\u187e", num),
							22
						},
						{
							ClipboardData.b("ཬᵮᕰŲ\u1074\u1a76᭸ᑺ\u0e7c౾", num),
							23
						},
						{
							ClipboardData.b("ཬᵮᕰŲ\u1074\u1976Ṹॺᱼॾ\ue480", num),
							24
						},
						{
							ClipboardData.b("ཬᵮᕰŲ᭴ᡶ\u1778Ṻ", num),
							25
						},
						{
							ClipboardData.b("ཬᵮᕰŲ᭴Ṷᕸ", num),
							26
						},
						{
							ClipboardData.b("ཬᵮᕰŲɴ", num),
							27
						},
						{
							ClipboardData.b("ཬᵮᕰŲᙴᅶ", num),
							28
						}
					};
					num2 = 356;
					continue;
				case 40:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 220;
					continue;
				case 41:
					goto IL_4529;
				case 42:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.Single;
					num2 = 48;
					continue;
				case 43:
					goto IL_0BA2;
				case 44:
					if (this.\u1735)
					{
						num2 = 334;
						continue;
					}
					return;
				case 45:
					goto IL_4387;
				case 46:
					if (this.\u173A)
					{
						num2 = 619;
						continue;
					}
					goto IL_2B4D;
				case 47:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.Emboss3D;
					num2 = 578;
					continue;
				case 48:
					goto IL_54A0;
				case 49:
					goto IL_49BE;
				case 50:
					if (this.\u1733)
					{
						num2 = 193;
						continue;
					}
					goto IL_39E9;
				case 51:
					goto IL_2299;
				case 52:
					goto IL_5954;
				case 53:
					if (this.\u1754)
					{
						num2 = 207;
						continue;
					}
					num2 = 421;
					continue;
				case 54:
					if (this.\u1735)
					{
						num2 = 393;
						continue;
					}
					return;
				case 55:
					if (this.\u173A)
					{
						num2 = 75;
						continue;
					}
					goto IL_3A6A;
				case 56:
					if (this.\u173B)
					{
						num2 = 114;
						continue;
					}
					goto IL_57C8;
				case 57:
					goto IL_394A;
				case 58:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Double;
					num2 = 677;
					continue;
				case 59:
					goto IL_38BC;
				case 60:
					if (this.\u1732)
					{
						num2 = 615;
						continue;
					}
					goto IL_2EB9;
				case 61:
					goto IL_5A9D;
				case 62:
					goto IL_2F31;
				case 63:
					goto IL_4D09;
				case 64:
					goto IL_42E9;
				case 65:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Double;
					num2 = 317;
					continue;
				case 66:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.Double;
					num2 = 118;
					continue;
				case 67:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 667;
					continue;
				case 68:
					goto IL_3A6A;
				case 69:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.DashLargeGap;
					num2 = 231;
					continue;
				case 70:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.DashLargeGap;
					num2 = 51;
					continue;
				case 71:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 115;
					continue;
				case 72:
					if (this.\u173C)
					{
						num2 = 203;
						continue;
					}
					goto IL_2CB6;
				case 73:
					if (this.\u1735)
					{
						num2 = 59;
						continue;
					}
					return;
				case 74:
					goto IL_2D31;
				case 75:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.DashLargeGap;
					num2 = 68;
					continue;
				case 76:
					goto IL_59FD;
				case 77:
					goto IL_4662;
				case 78:
					num2 = 324;
					continue;
				case 79:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.DashSmallGap;
					num2 = 538;
					continue;
				case 80:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 275;
					continue;
				case 81:
					goto IL_4B4A;
				case 82:
					num2 = 120;
					continue;
				case 83:
					num2 = 448;
					continue;
				case 84:
					if (this.\u1732)
					{
						num2 = 485;
						continue;
					}
					goto IL_44C1;
				case 85:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 580;
					continue;
				case 86:
					this.ᜫ().Borders.Left.Color = this.ᜪ().ᜃ();
					num2 = 451;
					continue;
				case 87:
					goto IL_255D;
				case 88:
					goto IL_4D2C;
				case 89:
					num2 = 240;
					continue;
				case 90:
					goto IL_3246;
				case 91:
					goto IL_30DF;
				case 92:
					this.ᜫ().Borders.Bottom.LineWidth = num4;
					num2 = 155;
					continue;
				case 93:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.Thick;
					num2 = 556;
					continue;
				case 94:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 244;
					continue;
				case 95:
					goto IL_3899;
				case 96:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Emboss3D;
					num2 = 473;
					continue;
				case 97:
					goto IL_5761;
				case 98:
					if (this.\u1738)
					{
						num2 = 532;
						continue;
					}
					goto IL_1FC7;
				case 99:
					if (this.\u1732)
					{
						num2 = 216;
						continue;
					}
					goto IL_4529;
				case 100:
					goto IL_0F15;
				case 101:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.DashLargeGap;
					num2 = 359;
					continue;
				case 102:
					goto IL_4B22;
				case 103:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.Engrave3D;
					num2 = 467;
					continue;
				case 104:
					num2 = 463;
					continue;
				case 105:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.Emboss3D;
					num2 = 38;
					continue;
				case 106:
					if (this.\u1735)
					{
						num2 = 128;
						continue;
					}
					return;
				case 107:
					goto IL_4AD2;
				case 108:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.DotDotDash;
					num2 = 49;
					continue;
				case 109:
					goto IL_5931;
				case 110:
					if (this.\u173C)
					{
						num2 = 271;
						continue;
					}
					goto IL_3296;
				case 111:
					goto IL_2EDC;
				case 112:
					goto IL_3BD6;
				case 113:
					goto IL_2CB6;
				case 114:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.DashSmallGap;
					num2 = 410;
					continue;
				case 115:
					if (true)
					{
					}
					goto IL_33D5;
				case 116:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 34;
					continue;
				case 117:
					goto IL_2EB9;
				case 118:
					goto IL_130E;
				case 119:
					if (this.\u1733)
					{
						num2 = 365;
						continue;
					}
					goto IL_55BB;
				case 120:
					if (this.\u1737)
					{
						num2 = 683;
						continue;
					}
					goto IL_3823;
				case 121:
					if (this.\u1738)
					{
						num2 = 429;
						continue;
					}
					goto IL_468A;
				case 122:
					goto IL_3E7D;
				case 123:
					goto IL_3385;
				case 124:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.None;
					num2 = 662;
					continue;
				case 125:
					if (this.\u1735)
					{
						num2 = 175;
						continue;
					}
					return;
				case 126:
					goto IL_36D4;
				case 127:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.DashSmallGap;
					num2 = 322;
					continue;
				case 128:
					goto IL_4B45;
				case 129:
					if (this.\u1754)
					{
						num2 = 512;
						continue;
					}
					num2 = 288;
					continue;
				case 130:
					goto IL_15DF;
				case 131:
					goto IL_3FE9;
				case 132:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.DotDotDash;
					num2 = 573;
					continue;
				case 133:
					goto IL_5008;
				case 134:
					goto IL_1F9F;
				case 135:
					goto IL_0B7A;
				case 136:
					goto IL_0E9D;
				case 137:
					goto IL_3F71;
				case 138:
					if (this.\u173B)
					{
						num2 = 159;
						continue;
					}
					goto IL_489C;
				case 139:
					this.ᜫ().Borders.Horizontal.LineWidth = num4;
					num2 = 664;
					continue;
				case 140:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.Cleared;
					num2 = 564;
					continue;
				case 141:
					if (this.\u1733)
					{
						num2 = 682;
						continue;
					}
					goto IL_30DF;
				case 142:
					if (this.\u1735)
					{
						num2 = 469;
						continue;
					}
					return;
				case 143:
					goto IL_33A8;
				case 144:
					if (this.\u1735)
					{
						num2 = 620;
						continue;
					}
					return;
				case 145:
					goto IL_5AC5;
				case 146:
					goto IL_11C0;
				case 147:
					this.ᜫ().Borders.Horizontal.Color = this.ᜪ().ᜃ();
					num2 = 194;
					continue;
				case 148:
					if (this.\u1735)
					{
						num2 = 649;
						continue;
					}
					return;
				case 149:
					goto IL_1376;
				case 150:
					if (this.\u1734)
					{
						num2 = 529;
						continue;
					}
					goto IL_3006;
				case 151:
					this.\u171B().Borders.Left.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 201;
					continue;
				case 152:
					this.ᜣ().Format.Borders.Left.Color = this.ᜪ().ᜃ();
					num2 = 134;
					continue;
				case 153:
					if (this.\u1732)
					{
						num2 = 541;
						continue;
					}
					goto IL_56C7;
				case 154:
					if (this.\u1733)
					{
						num2 = 378;
						continue;
					}
					goto IL_0CB8;
				case 155:
					goto IL_4DE8;
				case 156:
					if (this.\u1735)
					{
						num2 = 354;
						continue;
					}
					return;
				case 157:
					goto IL_217B;
				case 158:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.Dot;
					num2 = 464;
					continue;
				case 159:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.Double;
					num2 = 353;
					continue;
				case 160:
					if (this.\u1754)
					{
						num2 = 459;
						continue;
					}
					num2 = 407;
					continue;
				case 161:
					if (this.\u1739)
					{
						num2 = 585;
						continue;
					}
					goto IL_42E9;
				case 162:
					if (this.\u173A)
					{
						num2 = 347;
						continue;
					}
					goto IL_2D31;
				case 163:
					if (this.\u173B)
					{
						num2 = 15;
						continue;
					}
					goto IL_1C2C;
				case 164:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Single;
					num2 = 235;
					continue;
				case 165:
					if (this.\u173B)
					{
						num2 = 380;
						continue;
					}
					goto IL_2224;
				case 166:
					if (this.\u1735)
					{
						num2 = 274;
						continue;
					}
					return;
				case 167:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 305;
					continue;
				case 168:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.DotDotDash;
					num2 = 62;
					continue;
				case 170:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Thick;
					num2 = 638;
					continue;
				case 171:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 381;
					continue;
				case 172:
					goto IL_277C;
				case 173:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.Dot;
					num2 = 472;
					continue;
				case 174:
					if (this.\u1738)
					{
						num2 = 287;
						continue;
					}
					goto IL_25A2;
				case 175:
					goto IL_1546;
				case 176:
					this.\u171B().Borders.Left.BorderType = BorderStyle.DotDotDash;
					num2 = 405;
					continue;
				case 177:
					goto IL_4CBA;
				case 178:
					if (this.\u1732)
					{
						num2 = 332;
						continue;
					}
					goto IL_1523;
				case 179:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.Single;
					num2 = 296;
					continue;
				case 180:
					this.ᜫ().Borders.Left.LineWidth = num4;
					num2 = 205;
					continue;
				case 181:
					if (this.\u173A)
					{
						num2 = 446;
						continue;
					}
					goto IL_475C;
				case 182:
					if (this.\u1734)
					{
						num2 = 460;
						continue;
					}
					goto IL_4662;
				case 183:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 637;
					continue;
				case 184:
					goto IL_59AD;
				case 185:
					if (this.\u1738)
					{
						num2 = 171;
						continue;
					}
					goto IL_1484;
				case 186:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.Emboss3D;
					num2 = 202;
					continue;
				case 187:
					if (this.\u1734)
					{
						num2 = 189;
						continue;
					}
					goto IL_128F;
				case 188:
					if (this.\u1737)
					{
						num2 = 395;
						continue;
					}
					goto IL_435F;
				case 189:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.Emboss3D;
					num2 = 247;
					continue;
				case 190:
					if (this.\u1735)
					{
						num2 = 689;
						continue;
					}
					return;
				case 191:
					this.\u171B().Borders.Top.BorderType = BorderStyle.DashLargeGap;
					num2 = 648;
					continue;
				case 192:
					if (this.\u1738)
					{
						num2 = 591;
						continue;
					}
					goto IL_399A;
				case 193:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Cleared;
					num2 = 550;
					continue;
				case 194:
					goto IL_3FC1;
				case 195:
					if (this.\u1732)
					{
						num2 = 314;
						continue;
					}
					goto IL_4EEB;
				case 196:
					goto IL_5170;
				case 197:
					if (this.\u173C)
					{
						num2 = 318;
						continue;
					}
					goto IL_4011;
				case 198:
					if (this.\u1735)
					{
						num2 = 292;
						continue;
					}
					return;
				case 199:
					if (this.\u1733)
					{
						num2 = 504;
						continue;
					}
					goto IL_50C4;
				case 200:
					if (this.\u1734)
					{
						num2 = 151;
						continue;
					}
					goto IL_2328;
				case 201:
					goto IL_2328;
				case 202:
					goto IL_4D59;
				case 203:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.DashLargeGap;
					num2 = 113;
					continue;
				case 204:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 341;
					continue;
				case 205:
					goto IL_23C7;
				case 206:
					if (this.\u1733)
					{
						num2 = 273;
						continue;
					}
					goto IL_1EEE;
				case 207:
					num2 = 462;
					continue;
				case 208:
					if (this.\u1733)
					{
						num2 = 524;
						continue;
					}
					goto IL_2C3D;
				case 209:
					if (this.\u1734)
					{
						num2 = 264;
						continue;
					}
					goto IL_0F15;
				case 210:
					if (this.\u173A)
					{
						num2 = 37;
						continue;
					}
					goto IL_3C1A;
				case 211:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.DashSmallGap;
					num2 = 260;
					continue;
				case 212:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.Engrave3D;
					num2 = 350;
					continue;
				case 213:
					if (this.\u173C)
					{
						num2 = 553;
						continue;
					}
					goto IL_0BCA;
				case 214:
					if (this.\u1735)
					{
						num2 = 172;
						continue;
					}
					return;
				case 215:
					goto IL_4011;
				case 216:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Cleared;
					num2 = 41;
					continue;
				case 217:
					if (this.\u173C)
					{
						num2 = 67;
						continue;
					}
					goto IL_48C4;
				case 218:
					goto IL_16EE;
				case 219:
					if (this.\u1738)
					{
						num2 = 687;
						continue;
					}
					goto IL_36D4;
				case 220:
					goto IL_51C4;
				case 221:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.Dot;
					num2 = 33;
					continue;
				case 222:
					goto IL_4AFA;
				case 223:
					if (this.\u173A)
					{
						num2 = 92;
						continue;
					}
					goto IL_4DE8;
				case 224:
					goto IL_1FC7;
				case 225:
					goto IL_2064;
				case 226:
					if (this.\u1739)
					{
						num2 = 597;
						continue;
					}
					goto IL_3EFA;
				case 227:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Thick;
					num2 = 357;
					continue;
				case 228:
					goto IL_1D74;
				case 229:
					goto IL_468A;
				case 230:
					goto IL_435F;
				case 231:
					goto IL_1A7B;
				case 232:
					goto IL_11E8;
				case 233:
					goto IL_2BC5;
				case 234:
					if (this.\u1732)
					{
						num2 = 58;
						continue;
					}
					goto IL_55E0;
				case 235:
					goto IL_45E7;
				case 236:
					if (this.\u1733)
					{
						num2 = 211;
						continue;
					}
					goto IL_34D5;
				case 237:
					if (this.\u1733)
					{
						num2 = 678;
						continue;
					}
					goto IL_3F71;
				case 238:
					if (this.\u1732)
					{
						num2 = 5;
						continue;
					}
					goto IL_3899;
				case 239:
					if (this.\u1737)
					{
						num2 = 94;
						continue;
					}
					goto IL_3336;
				case 240:
				{
					int num5;
					switch (num5)
					{
					case 0:
						num2 = 397;
						continue;
					case 1:
						goto IL_0FF3;
					case 2:
						goto IL_571C;
					case 3:
						goto IL_344C;
					case 4:
						goto IL_2E4F;
					case 5:
						goto IL_3A92;
					case 6:
						goto IL_307E;
					case 7:
						goto IL_5114;
					case 8:
						goto IL_1DEE;
					case 9:
						goto IL_38C1;
					case 10:
						num2 = 671;
						continue;
					case 11:
						num2 = 371;
						continue;
					case 12:
						num2 = 509;
						continue;
					case 13:
						num2 = 267;
						continue;
					case 14:
						num2 = 327;
						continue;
					case 15:
						num2 = 363;
						continue;
					case 16:
						num2 = 53;
						continue;
					case 17:
					case 18:
						num2 = 613;
						continue;
					case 19:
					case 20:
						num2 = 277;
						continue;
					case 21:
						num2 = 329;
						continue;
					case 22:
						num2 = 557;
						continue;
					case 23:
						num2 = 129;
						continue;
					case 24:
						num2 = 316;
						continue;
					case 25:
					case 26:
						num2 = 400;
						continue;
					case 27:
						num4 = this.ᜂ(A_2);
						num2 = 338;
						continue;
					case 28:
					{
						int num3 = Convert.ToInt32(A_2);
						Dictionary<int, sprḬ>.Enumerator enumerator = this.\u171C.GetEnumerator();
						num2 = 20;
						continue;
					}
					default:
						num2 = 7;
						continue;
					}
					break;
				}
				case 241:
					goto IL_2DD5;
				case 242:
					if (this.\u1734)
					{
						num2 = 481;
						continue;
					}
					goto IL_59FD;
				case 243:
					this.\u171B().Borders.Left.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 30;
					continue;
				case 244:
					goto IL_3336;
				case 245:
					goto IL_3823;
				case 246:
					if (this.\u173A)
					{
						num2 = 495;
						continue;
					}
					goto IL_4F13;
				case 247:
					goto IL_128F;
				case 248:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Thick;
					num2 = 130;
					continue;
				case 249:
					if (this.\u1738)
					{
						num2 = 362;
						continue;
					}
					goto IL_4387;
				case 250:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 449;
					continue;
				case 251:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 675;
					continue;
				case 252:
					if (this.\u173B)
					{
						num2 = 221;
						continue;
					}
					goto IL_3AF3;
				case 253:
					if (this.\u1732)
					{
						num2 = 576;
						continue;
					}
					goto IL_2A7F;
				case 254:
					if (this.\u1732)
					{
						num2 = 31;
						continue;
					}
					goto IL_0BA2;
				case 255:
					goto IL_56EA;
				case 256:
					goto IL_3972;
				case 257:
					if (this.\u1734)
					{
						num2 = 164;
						continue;
					}
					goto IL_45E7;
				case 258:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 228;
					continue;
				case 259:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.DotDotDash;
					num2 = 63;
					continue;
				case 260:
					goto IL_34D5;
				case 261:
					if (this.\u1737)
					{
						num2 = 147;
						continue;
					}
					goto IL_3FC1;
				case 262:
					if (this.\u1732)
					{
						num2 = 652;
						continue;
					}
					goto IL_4B22;
				case 263:
					if (this.\u1733)
					{
						num2 = 291;
						continue;
					}
					goto IL_463A;
				case 264:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.Double;
					num2 = 100;
					continue;
				case 265:
					if (this.\u1735)
					{
						num2 = 52;
						continue;
					}
					return;
				case 266:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.Thick;
					num2 = 608;
					continue;
				case 267:
					if (this.\u1754)
					{
						num2 = 456;
						continue;
					}
					num2 = 311;
					continue;
				case 268:
					if (this.\u1739)
					{
						num2 = 536;
						continue;
					}
					goto IL_25CA;
				case 269:
					goto IL_1D24;
				case 270:
					goto IL_491F;
				case 271:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.Cleared;
					num2 = 422;
					continue;
				case 272:
					if (this.\u1739)
					{
						num2 = 116;
						continue;
					}
					goto IL_3C6A;
				case 273:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Single;
					num2 = 35;
					continue;
				case 274:
					goto IL_3291;
				case 275:
					goto IL_5867;
				case 276:
					goto IL_26E2;
				case 277:
					if (this.\u1754)
					{
						num2 = 82;
						continue;
					}
					num2 = 23;
					continue;
				case 278:
					if (this.\u1739)
					{
						num2 = 577;
						continue;
					}
					goto IL_3659;
				case 279:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.Thick;
					num2 = 438;
					continue;
				case 280:
					this.\u171B().Borders.Left.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 97;
					continue;
				case 281:
					goto IL_1A53;
				case 282:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Cleared;
					num2 = 109;
					continue;
				case 283:
					if (this.\u1737)
					{
						num2 = 632;
						continue;
					}
					goto IL_2F85;
				case 284:
					if (this.\u1735)
					{
						num2 = 345;
						continue;
					}
					return;
				case 285:
					if (this.\u173C)
					{
						num2 = 414;
						continue;
					}
					goto IL_41D0;
				case 286:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.DashSmallGap;
					num2 = 427;
					continue;
				case 287:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.Double;
					num2 = 3;
					continue;
				case 288:
					if (this.\u1733)
					{
						num2 = 105;
						continue;
					}
					goto IL_4B99;
				case 289:
					if (this.\u173C)
					{
						num2 = 250;
						continue;
					}
					goto IL_3B6A;
				case 290:
					if (this.\u173A)
					{
						num2 = 251;
						continue;
					}
					goto IL_34AD;
				case 291:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.DashLargeGap;
					num2 = 24;
					continue;
				case 292:
					goto IL_221F;
				case 293:
					if (this.\u1737)
					{
						num2 = 543;
						continue;
					}
					goto IL_4AD2;
				case 294:
					if (this.\u1739)
					{
						num2 = 10;
						continue;
					}
					goto IL_1E9E;
				case 295:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.Cleared;
					num2 = 8;
					continue;
				case 296:
					goto IL_3ACB;
				case 297:
					if (this.\u1733)
					{
						num2 = 390;
						continue;
					}
					goto IL_2271;
				case 298:
					goto IL_0CB3;
				case 299:
					goto IL_2759;
				case 300:
					if (this.\u173A)
					{
						num2 = 636;
						continue;
					}
					goto IL_27A8;
				case 301:
					goto IL_2417;
				case 302:
					goto IL_44E4;
				case 303:
					if (this.\u1737)
					{
						num2 = 139;
						continue;
					}
					goto IL_5817;
				case 304:
					if (this.\u1735)
					{
						num2 = 568;
						continue;
					}
					return;
				case 305:
					goto IL_1B37;
				case 306:
					if (this.\u1734)
					{
						num2 = 323;
						continue;
					}
					goto IL_1E27;
				case 307:
					if (this.\u1734)
					{
						num2 = 65;
						continue;
					}
					goto IL_243F;
				case 308:
					if (this.\u1739)
					{
						num2 = 375;
						continue;
					}
					goto IL_2A07;
				case 309:
					goto IL_42BC;
				case 310:
					if (this.\u1738)
					{
						num2 = 295;
						continue;
					}
					goto IL_2642;
				case 311:
					if (this.\u1733)
					{
						num2 = 391;
						continue;
					}
					goto IL_2350;
				case 312:
					num2 = 444;
					continue;
				case 313:
					if (this.\u1735)
					{
						num2 = 196;
						continue;
					}
					return;
				case 314:
					this.\u171B().Borders.Top.BorderType = BorderStyle.DashSmallGap;
					num2 = 418;
					continue;
				case 315:
					if (this.\u173A)
					{
						num2 = 596;
						continue;
					}
					goto IL_169E;
				case 316:
					if (this.\u1754)
					{
						num2 = 1;
						continue;
					}
					num2 = 208;
					continue;
				case 317:
					goto IL_243F;
				case 318:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 215;
					continue;
				case 319:
					if (this.\u1738)
					{
						num2 = 333;
						continue;
					}
					goto IL_25F2;
				case 320:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Dot;
					num2 = 123;
					continue;
				case 321:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.Dot;
					num2 = 494;
					continue;
				case 322:
					goto IL_2493;
				case 323:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.Dot;
					num2 = 29;
					continue;
				case 324:
					if (this.\u1737)
					{
						num2 = 497;
						continue;
					}
					goto IL_29DF;
				case 325:
					if (this.\u173C)
					{
						num2 = 14;
						continue;
					}
					goto IL_423B;
				case 326:
					goto IL_2821;
				case 327:
					if (this.\u1754)
					{
						num2 = 581;
						continue;
					}
					num2 = 544;
					continue;
				case 328:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_2224;
					default:
						if (false)
						{
						}
						this.ᜫ().Borders.Right.BorderType = BorderStyle.Single;
						num2 = 146;
						continue;
					}
					break;
				case 329:
					if (this.\u1754)
					{
						num2 = 342;
						continue;
					}
					num2 = 0;
					continue;
				case 330:
					goto IL_55BB;
				case 331:
					if (this.\u1739)
					{
						num2 = 40;
						continue;
					}
					goto IL_51C4;
				case 332:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 548;
					continue;
				case 333:
					this.ᜫ().Borders.Vertical.Color = this.ᜪ().ᜃ();
					num2 = 369;
					continue;
				case 334:
					goto IL_5603;
				case 335:
					if (this.\u173B)
					{
						num2 = 103;
						continue;
					}
					goto IL_1198;
				case 336:
					this.ᜣ().Format.Borders.Left.LineWidth = num4;
					num2 = 634;
					continue;
				case 337:
					if (this.\u1737)
					{
						num2 = 79;
						continue;
					}
					goto IL_3F22;
				case 338:
					if (this.\u1754)
					{
						num2 = 374;
						continue;
					}
					num2 = 297;
					continue;
				case 339:
					goto IL_1CFC;
				case 340:
					if (this.\u1733)
					{
						num2 = 616;
						continue;
					}
					goto IL_0BF2;
				case 341:
					goto IL_326E;
				case 342:
					num2 = 188;
					continue;
				case 343:
					goto IL_3006;
				case 344:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Engrave3D;
					num2 = 409;
					continue;
				case 345:
					goto IL_5089;
				case 346:
					goto IL_33F8;
				case 347:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.DashSmallGap;
					num2 = 74;
					continue;
				case 348:
					if (this.\u1739)
					{
						num2 = 321;
						continue;
					}
					goto IL_1144;
				case 349:
					goto IL_1E9E;
				case 350:
					goto IL_4263;
				case 351:
					goto IL_43FB;
				case 352:
					if (this.\u1734)
					{
						num2 = 176;
						continue;
					}
					goto IL_1EC6;
				case 353:
					goto IL_489C;
				case 354:
					this.ᜣ().Format.Borders.Right.Color = this.ᜪ().ᜃ();
					num2 = 309;
					continue;
				case 355:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.DashLargeGap;
					num2 = 136;
					continue;
				case 356:
					goto IL_1766;
				case 357:
					goto IL_139E;
				case 358:
					if (this.\u1733)
					{
						num2 = 170;
						continue;
					}
					goto IL_29B7;
				case 359:
					goto IL_1F4B;
				case 360:
					if (this.\u1732)
					{
						num2 = 385;
						continue;
					}
					goto IL_21FC;
				case 361:
					goto IL_21FC;
				case 362:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.Thick;
					num2 = 45;
					continue;
				case 363:
					if (this.\u1754)
					{
						num2 = 655;
						continue;
					}
					num2 = 199;
					continue;
				case 364:
					goto IL_1C2C;
				case 365:
					this.\u171B().Borders.Bottom.LineWidth = num4;
					num2 = 330;
					continue;
				case 366:
					if (this.\u173A)
					{
						num2 = 657;
						continue;
					}
					goto IL_330E;
				case 367:
					goto IL_159B;
				case 368:
					if (this.\u1733)
					{
						num2 = 455;
						continue;
					}
					goto IL_4AFA;
				case 369:
					goto IL_25F2;
				case 370:
					if (this.\u1739)
					{
						num2 = 471;
						continue;
					}
					goto IL_5739;
				case 371:
					if (this.\u1754)
					{
						num2 = 425;
						continue;
					}
					num2 = 457;
					continue;
				case 372:
					if (this.\u1734)
					{
						num2 = 521;
						continue;
					}
					goto IL_446D;
				case 373:
					if (this.\u1739)
					{
						num2 = 2;
						continue;
					}
					goto IL_3C42;
				case 374:
					num2 = 303;
					continue;
				case 375:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.Emboss3D;
					num2 = 503;
					continue;
				case 376:
					goto IL_270A;
				case 377:
					if (this.\u1738)
					{
						num2 = 693;
						continue;
					}
					goto IL_4CBA;
				case 378:
					this.\u171B().Borders.Bottom.Color = this.ᜪ().ᜃ();
					num2 = 572;
					continue;
				case 379:
					if (this.\u1733)
					{
						num2 = 404;
						continue;
					}
					goto IL_1A53;
				case 380:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 454;
					continue;
				case 381:
					goto IL_1484;
				case 382:
					if (this.\u1733)
					{
						num2 = 575;
						continue;
					}
					goto IL_1D24;
				case 383:
					this.\u171B().Borders.Top.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 81;
					continue;
				case 384:
					if (this.\u1733)
					{
						num2 = 124;
						continue;
					}
					goto IL_3C92;
				case 385:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.Dot;
					num2 = 361;
					continue;
				case 386:
					if (this.\u1733)
					{
						num2 = 344;
						continue;
					}
					goto IL_2DFD;
				case 387:
					goto IL_475C;
				case 388:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.None;
					num2 = 133;
					continue;
				case 389:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.Thick;
					num2 = 301;
					continue;
				case 390:
					this.ᜣ().Format.Borders.Bottom.LineWidth = num4;
					num2 = 526;
					continue;
				case 391:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.Dot;
					num2 = 595;
					continue;
				case 392:
					num2 = 50;
					continue;
				case 393:
					goto IL_0EC0;
				case 394:
					goto IL_2967;
				case 395:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 230;
					continue;
				case 396:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Single;
					num2 = 326;
					continue;
				case 397:
					if (this.\u1754)
					{
						num2 = 392;
						continue;
					}
					return;
				case 398:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.Dot;
					num2 = 611;
					continue;
				case 399:
					if (this.\u1735)
					{
						num2 = 16;
						continue;
					}
					return;
				case 400:
					if (this.\u1754)
					{
						num2 = 416;
						continue;
					}
					num2 = 384;
					continue;
				case 401:
					goto IL_3EFA;
				case 402:
					if (this.\u173C)
					{
						num2 = 168;
						continue;
					}
					goto IL_2F31;
				case 403:
					num2 = 239;
					continue;
				case 404:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.DotDotDash;
					num2 = 281;
					continue;
				case 405:
					goto IL_1EC6;
				case 406:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.Double;
					num2 = 135;
					continue;
				case 407:
					if (this.\u1733)
					{
						num2 = 487;
						continue;
					}
					goto IL_3246;
				case 408:
					if (this.\u1732)
					{
						num2 = 204;
						continue;
					}
					goto IL_326E;
				case 409:
					goto IL_2DFD;
				case 410:
					goto IL_57C8;
				case 411:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.Engrave3D;
					num2 = 443;
					continue;
				case 412:
					if (this.\u173A)
					{
						num2 = 413;
						continue;
					}
					goto IL_26E2;
				case 413:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.Emboss3D;
					num2 = 276;
					continue;
				case 414:
					this.ᜫ().Borders.Right.LineWidth = num4;
					num2 = 628;
					continue;
				case 415:
					if (this.\u1735)
					{
						num2 = 346;
						continue;
					}
					return;
				case 416:
					num2 = 18;
					continue;
				case 417:
					if (this.\u1733)
					{
						num2 = 513;
						continue;
					}
					goto IL_4784;
				case 418:
					goto IL_4EEB;
				case 419:
					goto IL_50C4;
				case 420:
					goto IL_2F09;
				case 421:
					if (this.\u1733)
					{
						num2 = 598;
						continue;
					}
					goto IL_14D3;
				case 422:
					goto IL_3296;
				case 423:
					goto IL_29DF;
				case 424:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.DotDotDash;
					num2 = 547;
					continue;
				case 425:
					num2 = 293;
					continue;
				case 426:
					goto IL_2A7F;
				case 427:
					goto IL_1B87;
				case 428:
					if (this.\u173B)
					{
						num2 = 633;
						continue;
					}
					goto IL_2967;
				case 429:
					this.ᜫ().Borders.Vertical.LineWidth = num4;
					num2 = 229;
					continue;
				case 430:
					if (this.\u1732)
					{
						num2 = 396;
						continue;
					}
					goto IL_2821;
				case 431:
					goto IL_3C1A;
				case 432:
					if (this.\u173A)
					{
						num2 = 680;
						continue;
					}
					goto IL_3ED2;
				case 433:
					if (this.\u1732)
					{
						num2 = 600;
						continue;
					}
					goto IL_1573;
				case 434:
					if (this.\u1737)
					{
						num2 = 70;
						continue;
					}
					goto IL_2299;
				case 435:
					goto IL_293F;
				case 436:
					goto IL_14D3;
				case 437:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.None;
					num2 = 641;
					continue;
				case 438:
					goto IL_4947;
				case 439:
					if (this.\u1739)
					{
						num2 = 66;
						continue;
					}
					goto IL_130E;
				case 440:
					goto IL_16C6;
				case 441:
					if (this.\u1733)
					{
						num2 = 406;
						continue;
					}
					goto IL_0B7A;
				case 442:
					if (this.\u1738)
					{
						num2 = 286;
						continue;
					}
					goto IL_1B87;
				case 443:
					goto IL_5386;
				case 444:
					if (this.\u1737)
					{
						num2 = 552;
						continue;
					}
					goto IL_5AC5;
				case 445:
					goto IL_330E;
				case 446:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.Cleared;
					num2 = 387;
					continue;
				case 447:
					goto IL_2844;
				case 448:
					if (this.\u1737)
					{
						num2 = 516;
						continue;
					}
					goto IL_2064;
				case 449:
					goto IL_3B6A;
				case 450:
					if (this.\u1734)
					{
						num2 = 515;
						continue;
					}
					goto IL_5593;
				case 451:
					goto IL_52E3;
				case 452:
					if (this.\u1732)
					{
						num2 = 183;
						continue;
					}
					goto IL_514D;
				case 453:
					if (this.\u1734)
					{
						num2 = 477;
						continue;
					}
					goto IL_43FB;
				case 454:
					goto IL_2224;
				case 455:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Emboss3D;
					num2 = 222;
					continue;
				case 456:
					num2 = 522;
					continue;
				case 457:
					if (this.\u1733)
					{
						num2 = 389;
						continue;
					}
					goto IL_2417;
				case 458:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Cleared;
					num2 = 256;
					continue;
				case 459:
					num2 = 261;
					continue;
				case 460:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.DotDotDash;
					num2 = 77;
					continue;
				case 461:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 537;
					continue;
				case 462:
					if (this.\u1737)
					{
						num2 = 108;
						continue;
					}
					goto IL_49BE;
				case 463:
					if (spr᧓.\u173B == null)
					{
						num2 = 39;
						continue;
					}
					goto IL_1766;
				case 464:
					goto IL_2A2F;
				case 465:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 270;
					continue;
				case 466:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 646;
					continue;
				case 467:
					goto IL_1198;
				case 468:
					goto IL_583F;
				case 469:
					goto IL_120B;
				case 470:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.Cleared;
					num2 = 339;
					continue;
				case 471:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 474;
					continue;
				case 472:
					goto IL_417C;
				case 473:
					goto IL_2849;
				case 474:
					goto IL_5739;
				case 475:
					goto IL_4784;
				case 476:
					if (this.\u173B)
					{
						num2 = 86;
						continue;
					}
					goto IL_52E3;
				case 477:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Cleared;
					num2 = 351;
					continue;
				case 478:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 87;
					continue;
				case 479:
					if (this.\u1734)
					{
						num2 = 69;
						continue;
					}
					goto IL_1A7B;
				case 480:
					if (this.\u1732)
					{
						num2 = 437;
						continue;
					}
					goto IL_0C90;
				case 481:
					this.\u171B().Borders.Left.BorderType = BorderStyle.DashSmallGap;
					num2 = 76;
					continue;
				case 482:
					goto IL_13C1;
				case 483:
					if (this.\u1732)
					{
						num2 = 259;
						continue;
					}
					goto IL_4D09;
				case 484:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Engrave3D;
					num2 = 241;
					continue;
				case 485:
					this.\u171B().Borders.Top.LineWidth = num4;
					num2 = 661;
					continue;
				case 486:
					if (this.\u1734)
					{
						num2 = 411;
						continue;
					}
					goto IL_5386;
				case 487:
					this.ᜣ().Format.Borders.Bottom.Color = this.ᜪ().ᜃ();
					num2 = 90;
					continue;
				case 488:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.Thick;
					num2 = 420;
					continue;
				case 489:
					if (this.\u1734)
					{
						num2 = 603;
						continue;
					}
					goto IL_2BC5;
				case 490:
					if (this.\u1735)
					{
						num2 = 298;
						continue;
					}
					return;
				case 491:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 376;
					continue;
				case 492:
					goto IL_4B6D;
				case 493:
					if (this.\u173C)
					{
						num2 = 561;
						continue;
					}
					goto IL_3E7D;
				case 494:
					goto IL_1144;
				case 495:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.Single;
					num2 = 607;
					continue;
				case 496:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.DashSmallGap;
					num2 = 218;
					continue;
				case 497:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.Double;
					num2 = 423;
					continue;
				case 498:
					if (this.\u173C)
					{
						num2 = 328;
						continue;
					}
					goto IL_11C0;
				case 499:
					if (this.\u1735)
					{
						num2 = 302;
						continue;
					}
					return;
				case 500:
					if (this.\u1733)
					{
						num2 = 85;
						continue;
					}
					goto IL_4D31;
				case 501:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.Engrave3D;
					num2 = 558;
					continue;
				case 502:
					goto IL_2B4D;
				case 503:
					goto IL_2A07;
				case 504:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.DashLargeGap;
					num2 = 419;
					continue;
				case 505:
					if (this.\u1733)
					{
						num2 = 461;
						continue;
					}
					goto IL_1CD4;
				case 506:
					if (this.\u1733)
					{
						num2 = 179;
						continue;
					}
					goto IL_3ACB;
				case 507:
					this.\u171B().Borders.Left.BorderType = BorderStyle.DashLargeGap;
					num2 = 592;
					continue;
				case 508:
					goto IL_2323;
				case 509:
					if (this.\u1754)
					{
						num2 = 78;
						continue;
					}
					num2 = 441;
					continue;
				case 510:
					if (this.\u1732)
					{
						num2 = 535;
						continue;
					}
					goto IL_2871;
				case 511:
					if (this.\u1734)
					{
						num2 = 96;
						continue;
					}
					goto IL_2849;
				case 512:
					num2 = 694;
					continue;
				case 513:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 475;
					continue;
				case 514:
					this.ᜣ().Format.Borders.Top.LineWidth = num4;
					num2 = 112;
					continue;
				case 515:
					this.\u171B().Borders.Left.LineWidth = num4;
					num2 = 644;
					continue;
				case 516:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 225;
					continue;
				case 517:
					if (this.\u1735)
					{
						num2 = 492;
						continue;
					}
					return;
				case 518:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Double;
					num2 = 184;
					continue;
				case 519:
					if (this.\u173B)
					{
						num2 = 180;
						continue;
					}
					goto IL_23C7;
				case 520:
					goto IL_169E;
				case 521:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 624;
					continue;
				case 522:
					if (this.\u1737)
					{
						num2 = 158;
						continue;
					}
					goto IL_2A2F;
				case 523:
					goto IL_3659;
				case 524:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.Engrave3D;
					num2 = 642;
					continue;
				case 525:
					if (this.\u1735)
					{
						num2 = 482;
						continue;
					}
					return;
				case 526:
					goto IL_2271;
				case 527:
					if (this.\u1738)
					{
						num2 = 643;
						continue;
					}
					goto IL_583F;
				case 528:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.Dot;
					num2 = 367;
					continue;
				case 529:
					this.\u171B().Borders.Left.BorderType = BorderStyle.Dot;
					num2 = 343;
					continue;
				case 530:
					if (this.\u1735)
					{
						num2 = 582;
						continue;
					}
					return;
				case 531:
					if (this.\u173B)
					{
						num2 = 4;
						continue;
					}
					goto IL_217B;
				case 532:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 224;
					continue;
				case 533:
					if (this.\u1734)
					{
						num2 = 484;
						continue;
					}
					goto IL_2DD5;
				case 534:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 609;
					continue;
				case 535:
					this.\u171B().Borders.Top.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 25;
					continue;
				case 536:
					this.ᜫ().Borders.Top.LineWidth = num4;
					num2 = 554;
					continue;
				case 537:
					goto IL_1CD4;
				case 538:
					goto IL_3F22;
				case 539:
					if (this.\u1739)
					{
						num2 = 470;
						continue;
					}
					goto IL_1CFC;
				case 540:
					goto IL_3ED2;
				case 541:
					this.\u171B().Borders.Top.BorderType = BorderStyle.Emboss3D;
					num2 = 668;
					continue;
				case 542:
					if (this.\u1739)
					{
						num2 = 424;
						continue;
					}
					goto IL_354D;
				case 543:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.Thick;
					num2 = 107;
					continue;
				case 544:
					if (this.\u1733)
					{
						num2 = 496;
						continue;
					}
					goto IL_16EE;
				case 545:
					if (this.\u1732)
					{
						num2 = 47;
						continue;
					}
					goto IL_2300;
				case 546:
					if (this.\u173B)
					{
						num2 = 167;
						continue;
					}
					goto IL_1B37;
				case 547:
					goto IL_354D;
				case 548:
					goto IL_1523;
				case 549:
					if (this.\u1735)
					{
						num2 = 508;
						continue;
					}
					return;
				case 550:
					goto IL_39E9;
				case 551:
					if (this.\u173B)
					{
						num2 = 622;
						continue;
					}
					goto IL_3B92;
				case 552:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.Single;
					num2 = 145;
					continue;
				case 553:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.Thick;
					num2 = 660;
					continue;
				case 554:
					goto IL_25CA;
				case 555:
					if (this.\u1732)
					{
						num2 = 650;
						continue;
					}
					goto IL_27F9;
				case 556:
					goto IL_2D59;
				case 557:
					if (this.\u1754)
					{
						num2 = 83;
						continue;
					}
					num2 = 340;
					continue;
				case 558:
					goto IL_154B;
				case 559:
					if (this.\u1735)
					{
						num2 = 88;
						continue;
					}
					return;
				case 560:
					goto IL_22C1;
				case 561:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.Double;
					num2 = 122;
					continue;
				case 562:
					this.\u171B().Borders.Left.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 61;
					continue;
				case 563:
					goto IL_54C3;
				case 564:
					goto IL_0F3D;
				case 565:
					if (this.\u1734)
					{
						num2 = 336;
						continue;
					}
					goto IL_4FE0;
				case 566:
					if (this.\u1734)
					{
						num2 = 388;
						continue;
					}
					goto IL_5008;
				case 567:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.Thick;
					num2 = 232;
					continue;
				case 568:
					goto IL_3BF9;
				case 569:
					goto IL_281C;
				case 570:
					if (this.\u1735)
					{
						num2 = 563;
						continue;
					}
					return;
				case 571:
					if (this.\u1735)
					{
						num2 = 143;
						continue;
					}
					return;
				case 572:
					goto IL_0CB8;
				case 573:
					goto IL_38FA;
				case 574:
				{
					int num5;
					if (spr᧓.\u173B.TryGetValue(A_1, out num5))
					{
						num2 = 89;
						continue;
					}
					return;
				}
				case 575:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 269;
					continue;
				case 576:
					this.ᜣ().Format.Borders.Top.Color = this.ᜪ().ᜃ();
					num2 = 426;
					continue;
				case 577:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.DashSmallGap;
					num2 = 523;
					continue;
				case 578:
					goto IL_2300;
				case 579:
					if (this.\u1732)
					{
						num2 = 320;
						continue;
					}
					goto IL_3385;
				case 580:
					goto IL_4D31;
				case 581:
					num2 = 337;
					continue;
				case 582:
					goto IL_1596;
				case 583:
					if (this.\u1734)
					{
						num2 = 562;
						continue;
					}
					goto IL_5A9D;
				case 584:
					if (this.\u1738)
					{
						num2 = 258;
						continue;
					}
					goto IL_1D74;
				case 585:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.Single;
					num2 = 64;
					continue;
				case 586:
					goto IL_5211;
				case 587:
					if (this.\u1734)
					{
						num2 = 665;
						continue;
					}
					goto IL_5211;
				case 588:
					if (this.\u173B)
					{
						num2 = 466;
						continue;
					}
					goto IL_4104;
				case 589:
					goto IL_3B92;
				case 590:
					if (this.\u173A)
					{
						num2 = 173;
						continue;
					}
					goto IL_417C;
				case 591:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.DashLargeGap;
					num2 = 686;
					continue;
				case 592:
					goto IL_21D4;
				case 593:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 435;
					continue;
				case 594:
					if (this.\u173C)
					{
						num2 = 398;
						continue;
					}
					goto IL_212B;
				case 595:
					goto IL_2350;
				case 596:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 520;
					continue;
				case 597:
					this.ᜫ().Borders.Top.BorderType = BorderStyle.Engrave3D;
					num2 = 401;
					continue;
				case 598:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.DotDotDash;
					num2 = 436;
					continue;
				case 599:
					if (this.\u1734)
					{
						num2 = 488;
						continue;
					}
					goto IL_2F09;
				case 600:
					this.\u171B().Borders.Top.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 659;
					continue;
				case 601:
					this.\u171B().Borders.Top.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 685;
					continue;
				case 602:
					if (this.\u1738)
					{
						num2 = 212;
						continue;
					}
					goto IL_4263;
				case 603:
					this.\u171B().Borders.Left.Color = this.ᜪ().ᜃ();
					num2 = 233;
					continue;
				case 604:
					if (this.\u1732)
					{
						num2 = 601;
						continue;
					}
					goto IL_4737;
				case 605:
					goto IL_3C42;
				case 606:
					if (this.\u173B)
					{
						num2 = 132;
						continue;
					}
					goto IL_38FA;
				case 607:
					goto IL_4F13;
				case 608:
					goto IL_5909;
				case 609:
					goto IL_2A57;
				case 610:
					if (this.\u1734)
					{
						num2 = 280;
						continue;
					}
					goto IL_5761;
				case 611:
					goto IL_212B;
				case 612:
					goto IL_27F9;
				case 613:
					if (this.\u1754)
					{
						num2 = 403;
						continue;
					}
					num2 = 500;
					continue;
				case 614:
					if (this.\u1734)
					{
						num2 = 80;
						continue;
					}
					goto IL_5867;
				case 615:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.DashSmallGap;
					num2 = 117;
					continue;
				case 616:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.ThinThickLargeGap;
					num2 = 684;
					continue;
				case 617:
					if (this.\u1734)
					{
						num2 = 507;
						continue;
					}
					goto IL_21D4;
				case 618:
					if (this.\u1734)
					{
						num2 = 152;
						continue;
					}
					goto IL_1F9F;
				case 619:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 502;
					continue;
				case 620:
					goto IL_475A;
				case 621:
					if (this.\u1732)
					{
						num2 = 567;
						continue;
					}
					goto IL_11E8;
				case 622:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.Single;
					num2 = 589;
					continue;
				case 623:
					goto IL_27A8;
				case 624:
					goto IL_446D;
				case 625:
					if (this.\u1734)
					{
						num2 = 465;
						continue;
					}
					goto IL_491F;
				case 626:
					if (this.\u1735)
					{
						num2 = 255;
						continue;
					}
					return;
				case 627:
					if (this.\u173B)
					{
						num2 = 266;
						continue;
					}
					goto IL_5909;
				case 628:
					goto IL_41D0;
				case 629:
					if (this.\u173C)
					{
						num2 = 501;
						continue;
					}
					goto IL_154B;
				case 630:
					if (this.\u1735)
					{
						num2 = 111;
						continue;
					}
					return;
				case 631:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Cleared;
					num2 = 131;
					continue;
				case 632:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.Engrave3D;
					num2 = 679;
					continue;
				case 633:
					this.ᜫ().Borders.Left.BorderType = BorderStyle.DashLargeGap;
					num2 = 394;
					continue;
				case 634:
					goto IL_4FE0;
				case 635:
					if (this.\u173B)
					{
						num2 = 6;
						continue;
					}
					goto IL_1376;
				case 636:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.Engrave3D;
					num2 = 623;
					continue;
				case 637:
					goto IL_514D;
				case 638:
					goto IL_29B7;
				case 639:
					if (this.\u1735)
					{
						num2 = 447;
						continue;
					}
					return;
				case 640:
					if (this.\u173C)
					{
						num2 = 593;
						continue;
					}
					goto IL_293F;
				case 641:
					goto IL_0C90;
				case 642:
					goto IL_2C3D;
				case 643:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.DotDotDash;
					num2 = 468;
					continue;
				case 644:
					goto IL_5593;
				case 645:
					if (this.\u173C)
					{
						num2 = 672;
						continue;
					}
					goto IL_302E;
				case 646:
					goto IL_4104;
				case 647:
					goto IL_4F0E;
				case 648:
					goto IL_5066;
				case 649:
					goto IL_454C;
				case 650:
					this.\u171B().Borders.Top.Color = this.ᜪ().ᜃ();
					num2 = 612;
					continue;
				case 651:
					if (this.\u1734)
					{
						num2 = 243;
						continue;
					}
					goto IL_3E55;
				case 652:
					this.ᜣ().Format.Borders.Top.BorderType = BorderStyle.Double;
					num2 = 102;
					continue;
				case 653:
					if (this.\u1732)
					{
						num2 = 42;
						continue;
					}
					goto IL_54A0;
				case 654:
					if (this.\u1732)
					{
						num2 = 355;
						continue;
					}
					goto IL_0E9D;
				case 655:
					num2 = 434;
					continue;
				case 656:
					if (this.\u1732)
					{
						num2 = 227;
						continue;
					}
					goto IL_139E;
				case 657:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 445;
					continue;
				case 658:
					goto IL_423B;
				case 659:
					goto IL_1573;
				case 660:
					goto IL_0BCA;
				case 661:
					goto IL_44C1;
				case 662:
					goto IL_3C92;
				case 663:
					if (this.\u1739)
					{
						num2 = 101;
						continue;
					}
					goto IL_1F4B;
				case 664:
					goto IL_5817;
				case 665:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.Single;
					num2 = 586;
					continue;
				case 666:
					if (this.\u1732)
					{
						num2 = 71;
						continue;
					}
					goto IL_33D5;
				case 667:
					goto IL_48C4;
				case 668:
					goto IL_56C7;
				case 669:
					this.ᜣ().Format.Borders.Left.BorderType = BorderStyle.DashSmallGap;
					num2 = 57;
					continue;
				case 670:
					if (this.\u1732)
					{
						num2 = 191;
						continue;
					}
					goto IL_5066;
				case 671:
					if (this.\u1754)
					{
						num2 = 312;
						continue;
					}
					num2 = 506;
					continue;
				case 672:
					this.ᜫ().Borders.Right.BorderType = BorderStyle.Emboss3D;
					num2 = 17;
					continue;
				case 673:
					if (this.\u1738)
					{
						num2 = 478;
						continue;
					}
					goto IL_255D;
				case 674:
					if (this.\u1739)
					{
						num2 = 279;
						continue;
					}
					goto IL_4947;
				case 675:
					goto IL_34AD;
				case 676:
					if (this.\u1732)
					{
						num2 = 282;
						continue;
					}
					goto IL_5931;
				case 677:
					goto IL_55E0;
				case 678:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.Dot;
					num2 = 137;
					continue;
				case 679:
					goto IL_2F85;
				case 680:
					this.ᜫ().Borders.Bottom.Color = this.ᜪ().ᜃ();
					num2 = 540;
					continue;
				case 681:
					if (this.\u1738)
					{
						num2 = 528;
						continue;
					}
					goto IL_159B;
				case 682:
					this.\u171B().Borders.Bottom.BorderType = BorderStyle.ThickThinMediumGap;
					num2 = 91;
					continue;
				case 683:
					this.ᜫ().Borders.Horizontal.BorderType = BorderStyle.ThinThickMediumGap;
					num2 = 245;
					continue;
				case 684:
					goto IL_0BF2;
				case 685:
					goto IL_4737;
				case 686:
					goto IL_399A;
				case 687:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.Emboss3D;
					num2 = 126;
					continue;
				case 688:
					if (this.\u1734)
					{
						num2 = 248;
						continue;
					}
					goto IL_15DF;
				case 689:
					goto IL_0BC5;
				case 690:
					if (this.\u1732)
					{
						num2 = 11;
						continue;
					}
					goto IL_2759;
				case 691:
					this.ᜫ().Borders.Bottom.BorderType = BorderStyle.DotDotDash;
					num2 = 560;
					continue;
				case 692:
					if (this.\u1732)
					{
						num2 = 514;
						continue;
					}
					goto IL_3BD6;
				case 693:
					this.ᜫ().Borders.Vertical.BorderType = BorderStyle.Single;
					num2 = 177;
					continue;
				case 694:
					if (this.\u1737)
					{
						num2 = 186;
						continue;
					}
					goto IL_4D59;
				case 695:
					this.ᜣ().Format.Borders.Bottom.BorderType = BorderStyle.ThickThinLargeGap;
					num2 = 440;
					continue;
				}
				if (A_1 != null)
				{
					num2 = 104;
					continue;
				}
				return;
				IL_0B7A:
				num2 = 209;
				continue;
				IL_0BA2:
				num2 = 190;
				continue;
				IL_0BCA:
				num2 = 358;
				continue;
				IL_0BF2:
				num2 = 614;
				continue;
				IL_0C90:
				num2 = 490;
				continue;
				IL_0CB8:
				num2 = 489;
				continue;
				IL_0E9D:
				num2 = 54;
				continue;
				IL_0F15:
				num2 = 262;
				continue;
				IL_0F3D:
				num2 = 310;
				continue;
				IL_1144:
				num2 = 590;
				continue;
				IL_1198:
				num2 = 629;
				continue;
				IL_11C0:
				num2 = 206;
				continue;
				IL_11E8:
				num2 = 142;
				continue;
				IL_128F:
				num2 = 545;
				continue;
				IL_130E:
				num2 = 210;
				continue;
				IL_1376:
				num2 = 289;
				continue;
				IL_139E:
				num2 = 525;
				continue;
				IL_1484:
				num2 = 294;
				continue;
				IL_14D3:
				num2 = 182;
				continue;
				IL_1523:
				num2 = 125;
				continue;
				IL_154B:
				num2 = 386;
				continue;
				IL_1573:
				num2 = 530;
				continue;
				IL_159B:
				num2 = 348;
				continue;
				IL_15DF:
				num2 = 656;
				continue;
				IL_169E:
				num2 = 165;
				continue;
				IL_16C6:
				num2 = 372;
				continue;
				IL_16EE:
				num2 = 21;
				continue;
				IL_1766:
				num2 = 574;
				continue;
				IL_1A53:
				num2 = 352;
				continue;
				IL_1A7B:
				num2 = 654;
				continue;
				IL_1B37:
				num2 = 640;
				continue;
				IL_1B87:
				num2 = 278;
				continue;
				IL_1C2C:
				num2 = 645;
				continue;
				IL_1CD4:
				num2 = 583;
				continue;
				IL_1CFC:
				num2 = 181;
				continue;
				IL_1D24:
				num2 = 610;
				continue;
				IL_1D74:
				num2 = 331;
				continue;
				IL_1E27:
				num2 = 360;
				continue;
				IL_1E9E:
				num2 = 290;
				continue;
				IL_1EC6:
				num2 = 238;
				continue;
				IL_1EEE:
				num2 = 257;
				continue;
				IL_1F4B:
				num2 = 55;
				continue;
				IL_1F9F:
				num2 = 253;
				continue;
				IL_1FC7:
				num2 = 370;
				continue;
				IL_2064:
				num2 = 584;
				continue;
				IL_212B:
				num2 = 237;
				continue;
				IL_217B:
				num2 = 110;
				continue;
				IL_21D4:
				num2 = 670;
				continue;
				IL_21FC:
				num2 = 198;
				continue;
				IL_2224:
				num2 = 197;
				continue;
				IL_2271:
				num2 = 565;
				continue;
				IL_2299:
				num2 = 192;
				continue;
				IL_22C1:
				num2 = 606;
				continue;
				IL_2300:
				num2 = 549;
				continue;
				IL_2328:
				num2 = 433;
				continue;
				IL_2350:
				num2 = 306;
				continue;
				IL_23C7:
				num2 = 285;
				continue;
				IL_2417:
				num2 = 599;
				continue;
				IL_243F:
				num2 = 234;
				continue;
				IL_2493:
				num2 = 236;
				continue;
				IL_255D:
				num2 = 272;
				continue;
				IL_25A2:
				num2 = 439;
				continue;
				IL_25CA:
				num2 = 223;
				continue;
				IL_25F2:
				num2 = 373;
				continue;
				IL_2642:
				num2 = 539;
				continue;
				IL_26E2:
				num2 = 163;
				continue;
				IL_270A:
				num2 = 452;
				continue;
				IL_2759:
				num2 = 214;
				continue;
				IL_27A8:
				num2 = 335;
				continue;
				IL_27F9:
				num2 = 13;
				continue;
				IL_2821:
				num2 = 639;
				continue;
				IL_2849:
				num2 = 153;
				continue;
				IL_2871:
				num2 = 399;
				continue;
				IL_293F:
				num2 = 505;
				continue;
				IL_2967:
				num2 = 72;
				continue;
				IL_29B7:
				num2 = 688;
				continue;
				IL_29DF:
				num2 = 174;
				continue;
				IL_2A07:
				num2 = 412;
				continue;
				IL_2A2F:
				num2 = 681;
				continue;
				IL_2A57:
				num2 = 625;
				continue;
				IL_2A7F:
				num2 = 156;
				continue;
				IL_2B4D:
				num2 = 588;
				continue;
				IL_2BC5:
				num2 = 555;
				continue;
				IL_2C3D:
				num2 = 486;
				continue;
				IL_2CB6:
				num2 = 263;
				continue;
				IL_2D31:
				num2 = 56;
				continue;
				IL_2D59:
				num2 = 627;
				continue;
				IL_2DD5:
				num2 = 690;
				continue;
				IL_2DFD:
				num2 = 533;
				continue;
				IL_2EB9:
				num2 = 630;
				continue;
				IL_2F09:
				num2 = 621;
				continue;
				IL_2F31:
				num2 = 379;
				continue;
				IL_2F85:
				num2 = 602;
				continue;
				IL_3006:
				num2 = 579;
				continue;
				IL_302E:
				num2 = 368;
				continue;
				IL_30DF:
				num2 = 651;
				continue;
				IL_3246:
				num2 = 618;
				continue;
				IL_326E:
				num2 = 166;
				continue;
				IL_3296:
				num2 = 12;
				continue;
				IL_330E:
				num2 = 546;
				continue;
				IL_3336:
				num2 = 98;
				continue;
				IL_3385:
				num2 = 571;
				continue;
				IL_33D5:
				num2 = 415;
				continue;
				IL_34AD:
				num2 = 635;
				continue;
				IL_34D5:
				num2 = 242;
				continue;
				IL_354D:
				num2 = 27;
				continue;
				IL_3659:
				num2 = 162;
				continue;
				IL_36D4:
				num2 = 308;
				continue;
				IL_3823:
				num2 = 185;
				continue;
				IL_3899:
				num2 = 73;
				continue;
				IL_38FA:
				num2 = 402;
				continue;
				IL_394A:
				num2 = 60;
				continue;
				IL_3972:
				num2 = 99;
				continue;
				IL_399A:
				num2 = 663;
				continue;
				IL_39E9:
				num2 = 36;
				continue;
				IL_3A6A:
				num2 = 428;
				continue;
				IL_3ACB:
				num2 = 587;
				continue;
				IL_3AF3:
				num2 = 594;
				continue;
				IL_3B6A:
				num2 = 417;
				continue;
				IL_3B92:
				num2 = 498;
				continue;
				IL_3BD6:
				num2 = 304;
				continue;
				IL_3C1A:
				num2 = 138;
				continue;
				IL_3C42:
				num2 = 432;
				continue;
				IL_3C6A:
				num2 = 366;
				continue;
				IL_3C92:
				num2 = 566;
				continue;
				IL_3E55:
				num2 = 510;
				continue;
				IL_3E7D:
				num2 = 32;
				continue;
				IL_3ED2:
				num2 = 476;
				continue;
				IL_3EFA:
				num2 = 300;
				continue;
				IL_3F22:
				num2 = 442;
				continue;
				IL_3F71:
				num2 = 150;
				continue;
				IL_3FC1:
				num2 = 319;
				continue;
				IL_3FE9:
				num2 = 453;
				continue;
				IL_4011:
				num2 = 382;
				continue;
				IL_4104:
				num2 = 217;
				continue;
				IL_417C:
				num2 = 252;
				continue;
				IL_41D0:
				num2 = 119;
				continue;
				IL_423B:
				num2 = 154;
				continue;
				IL_4263:
				num2 = 226;
				continue;
				IL_42E9:
				num2 = 246;
				continue;
				IL_435F:
				num2 = 673;
				continue;
				IL_4387:
				num2 = 674;
				continue;
				IL_43FB:
				num2 = 676;
				continue;
				IL_446D:
				num2 = 408;
				continue;
				IL_44C1:
				num2 = 499;
				continue;
				IL_4529:
				num2 = 148;
				continue;
				IL_45E7:
				num2 = 430;
				continue;
				IL_463A:
				num2 = 617;
				continue;
				IL_4662:
				num2 = 483;
				continue;
				IL_468A:
				num2 = 268;
				continue;
				IL_4737:
				num2 = 144;
				continue;
				IL_475C:
				num2 = 531;
				continue;
				IL_4784:
				num2 = 200;
				continue;
				IL_489C:
				num2 = 493;
				continue;
				IL_48C4:
				num2 = 141;
				continue;
				IL_491F:
				num2 = 178;
				continue;
				IL_4947:
				num2 = 28;
				continue;
				IL_49BE:
				num2 = 527;
				continue;
				IL_4AD2:
				num2 = 249;
				continue;
				IL_4AFA:
				num2 = 511;
				continue;
				IL_4B22:
				num2 = 106;
				continue;
				IL_4B4A:
				num2 = 517;
				continue;
				IL_4B99:
				num2 = 187;
				continue;
				IL_4CBA:
				num2 = 161;
				continue;
				IL_4D09:
				num2 = 559;
				continue;
				IL_4D31:
				num2 = 26;
				continue;
				IL_4D59:
				num2 = 219;
				continue;
				IL_4DE8:
				num2 = 519;
				continue;
				IL_4EEB:
				num2 = 9;
				continue;
				IL_4F13:
				num2 = 551;
				continue;
				IL_4FE0:
				num2 = 692;
				continue;
				IL_5008:
				num2 = 480;
				continue;
				IL_5066:
				num2 = 284;
				continue;
				IL_50C4:
				num2 = 479;
				continue;
				IL_514D:
				num2 = 313;
				continue;
				IL_51C4:
				num2 = 315;
				continue;
				IL_5211:
				num2 = 653;
				continue;
				IL_52E3:
				num2 = 325;
				continue;
				IL_5386:
				num2 = 254;
				continue;
				IL_54A0:
				num2 = 570;
				continue;
				IL_5593:
				num2 = 84;
				continue;
				IL_55BB:
				num2 = 450;
				continue;
				IL_55E0:
				num2 = 44;
				continue;
				IL_56C7:
				num2 = 626;
				continue;
				IL_5739:
				num2 = 46;
				continue;
				IL_5761:
				num2 = 19;
				continue;
				IL_57C8:
				num2 = 22;
				continue;
				IL_5817:
				num2 = 121;
				continue;
				IL_583F:
				num2 = 542;
				continue;
				IL_5867:
				num2 = 666;
				continue;
				IL_5909:
				num2 = 213;
				continue;
				IL_5931:
				num2 = 265;
				continue;
				IL_59AD:
				num2 = 307;
				continue;
				IL_59FD:
				num2 = 195;
				continue;
				IL_5A9D:
				num2 = 604;
				continue;
				IL_5AC5:
				num2 = 377;
			}
			IL_0BC5:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.Engrave3D;
			return;
			IL_0CB3:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.None;
			return;
			IL_0EC0:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.DashLargeGap;
			return;
			IL_0FF3:
			this.\u1739 = true;
			this.\u173A = false;
			this.\u173B = false;
			this.\u173C = false;
			this.\u1735 = false;
			this.\u1733 = false;
			this.\u1734 = false;
			this.\u1732 = false;
			return;
			IL_120B:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.Thick;
			return;
			IL_13C1:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Thick;
			return;
			IL_1546:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.ThinThickMediumGap;
			return;
			IL_1596:
			this.\u171B().Borders.Right.BorderType = BorderStyle.ThinThickMediumGap;
			return;
			IL_1DEE:
			this.\u1735 = true;
			this.\u1733 = false;
			this.\u1734 = false;
			this.\u1732 = false;
			this.\u1739 = false;
			this.\u173A = false;
			this.\u173B = false;
			this.\u173C = false;
			return;
			IL_221F:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.Dot;
			return;
			IL_2323:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.Emboss3D;
			return;
			IL_277C:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Engrave3D;
			return;
			IL_281C:
			this.\u171B().Borders.Right.Color = this.ᜪ().ᜃ();
			return;
			IL_2844:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Single;
			return;
			IL_2894:
			this.\u171B().Borders.Right.BorderType = BorderStyle.ThickThinMediumGap;
			return;
			IL_2E4F:
			this.\u1739 = false;
			this.\u173A = false;
			this.\u173B = false;
			this.\u173C = true;
			this.\u1735 = false;
			this.\u1733 = false;
			this.\u1734 = false;
			this.\u1732 = false;
			return;
			IL_2EDC:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.DashSmallGap;
			return;
			IL_307E:
			this.\u1733 = true;
			this.\u1734 = false;
			this.\u1735 = false;
			this.\u1732 = false;
			this.\u1739 = false;
			this.\u173A = false;
			this.\u173B = false;
			this.\u173C = false;
			return;
			IL_3291:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.ThickThinLargeGap;
			return;
			IL_33A8:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Dot;
			return;
			IL_33F8:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.ThinThickLargeGap;
			return;
			IL_344C:
			this.\u1739 = false;
			this.\u173A = false;
			this.\u173B = true;
			this.\u173C = false;
			this.\u1735 = false;
			this.\u1733 = false;
			this.\u1734 = false;
			this.\u1732 = false;
			return;
			IL_38BC:
			this.\u171B().Borders.Right.BorderType = BorderStyle.DotDotDash;
			return;
			IL_38C1:
			this.\u1732 = true;
			this.\u1733 = true;
			this.\u1734 = true;
			this.\u1735 = true;
			this.\u1739 = false;
			this.\u173A = false;
			this.\u173B = false;
			this.\u173C = false;
			return;
			IL_3A92:
			this.\u1732 = true;
			this.\u1733 = false;
			this.\u1734 = false;
			this.\u1735 = false;
			this.\u1739 = false;
			this.\u173A = false;
			this.\u173B = false;
			this.\u173C = false;
			return;
			IL_3BF9:
			this.ᜣ().Format.Borders.Right.LineWidth = num4;
			return;
			IL_42BC:
			return;
			IL_44E4:
			this.\u171B().Borders.Right.LineWidth = num4;
			return;
			IL_454C:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Cleared;
			return;
			IL_475A:
			this.\u171B().Borders.Right.BorderType = BorderStyle.ThickThinLargeGap;
			return;
			IL_4B45:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.Double;
			return;
			IL_4B6D:
			this.\u171B().Borders.Right.BorderType = BorderStyle.ThinThickLargeGap;
			return;
			IL_4D2C:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.DotDotDash;
			return;
			IL_4F0E:
			this.\u171B().Borders.Right.BorderType = BorderStyle.DashSmallGap;
			return;
			IL_5089:
			this.\u171B().Borders.Right.BorderType = BorderStyle.DashLargeGap;
			return;
			IL_5114:
			this.\u1734 = true;
			this.\u1735 = false;
			this.\u1732 = false;
			this.\u1733 = false;
			this.\u1739 = false;
			this.\u173A = false;
			this.\u173B = false;
			this.\u173C = false;
			return;
			IL_5170:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.ThickThinMediumGap;
			return;
			IL_54C3:
			this.ᜣ().Format.Borders.Right.BorderType = BorderStyle.Single;
			return;
			IL_5603:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Double;
			return;
			IL_56EA:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Emboss3D;
			return;
			IL_571C:
			this.\u1739 = false;
			this.\u173A = true;
			this.\u173B = false;
			this.\u173C = false;
			return;
			IL_5954:
			this.\u171B().Borders.Right.BorderType = BorderStyle.Cleared;
			return;
		}
		}
	}

	// Token: 0x060019CF RID: 6607 RVA: 0x001A7E0C File Offset: 0x001A6E0C
	private void ᜀ(TableCell A_0, CellFormat A_1)
	{
		for (;;)
		{
			A_0.CellFormat.BackColor = A_1.BackColor;
			A_0.CellFormat.Borders = new Borders();
			this.ᜀ(A_0.CellFormat.Borders.Left, A_1.Borders.Left);
			this.ᜀ(A_0.CellFormat.Borders.Right, A_1.Borders.Right);
			this.ᜀ(A_0.CellFormat.Borders.Top, A_1.Borders.Top);
			this.ᜀ(A_0.CellFormat.Borders.Bottom, A_1.Borders.Bottom);
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0148;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0128;
					default:
						if (false)
						{
						}
						A_0.Scaling = A_1.TableCellWidth;
						A_0.WidthType = FtsWidth.Percentage;
						num = 0;
						continue;
					}
					break;
				case 2:
					if (A_1.TableCellWidthType == WidthType.Percentage)
					{
						num = 1;
						continue;
					}
					A_0.CellFormat.CellWidth = A_1.CellWidth;
					num = 3;
					continue;
				case 3:
					goto IL_0128;
				}
				break;
			}
		}
		IL_0128:
		IL_0148:
		A_0.CellFormat.FitText = A_1.FitText;
		A_0.CellFormat.ForeColor = A_1.ForeColor;
		A_0.CellFormat.IsAutoResized = A_1.IsAutoResized;
		A_0.CellFormat.Paddings.Bottom = A_1.Paddings.Bottom;
		A_0.CellFormat.Paddings.Right = A_1.Paddings.Right;
		A_0.CellFormat.Paddings.Left = A_1.Paddings.Left;
		A_0.CellFormat.Paddings.Top = A_1.Paddings.Top;
		A_0.CellFormat.TextDirection = A_1.TextDirection;
		A_0.CellFormat.TextWrap = A_1.TextWrap;
		A_0.CellFormat.VerticalAlignment = A_1.VerticalAlignment;
		A_0.CellFormat.VerticalMerge = A_1.VerticalMerge;
		A_0.CellFormat.HorizontalMerge = A_1.HorizontalMerge;
		A_0.CellFormat.TextureStyle = A_1.TextureStyle;
	}

	// Token: 0x060019D0 RID: 6608 RVA: 0x001A8068 File Offset: 0x001A7068
	private void ᜀ(TableRow A_0, RowFormat A_1)
	{
		int num = 60;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_07E2;
			case 1:
				if (A_1.Positioning.HasValue(68))
				{
					num = 33;
					continue;
				}
				goto IL_020E;
			case 2:
				if (A_1.Positioning.HasValue(62))
				{
					num = 57;
					continue;
				}
				goto IL_06EC;
			case 3:
				goto IL_04A6;
			case 4:
				if (A_1.HasValue(53))
				{
					num = 17;
					continue;
				}
				goto IL_030E;
			case 5:
				goto IL_01B9;
			case 6:
				goto IL_0357;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0352;
				default:
					if (false)
					{
					}
					if (A_1.HasValue(103))
					{
						num = 40;
						continue;
					}
					goto IL_0481;
				}
				break;
			case 8:
				if (A_1.HasValue(104))
				{
					num = 42;
					continue;
				}
				goto IL_01E6;
			case 9:
				A_0.RowFormat.WrapTextAround = A_1.WrapTextAround;
				num = 15;
				continue;
			case 10:
				goto IL_020E;
			case 11:
				if (A_1.Positioning.HasValue(66))
				{
					num = 53;
					continue;
				}
				goto IL_0598;
			case 12:
				A_0.RowFormat.CellSpacing = A_1.CellSpacing;
				num = 6;
				continue;
			case 13:
				if (A_1.HasValue(110))
				{
					num = 23;
					continue;
				}
				goto IL_065C;
			case 14:
				A_0.RowFormat.Positioning.VertPositionAbs = A_1.Positioning.VertPositionAbs;
				num = 30;
				continue;
			case 15:
				goto IL_0719;
			case 16:
				goto IL_0481;
			case 17:
				A_0.RowFormat.LeftIndent = A_1.LeftIndent;
				num = 20;
				continue;
			case 18:
				A_0.RowFormat.Height = A_1.Height;
				num = 47;
				continue;
			case 19:
				if (A_1.Positioning.HasValue(61))
				{
					num = 64;
					continue;
				}
				goto IL_01B9;
			case 20:
				goto IL_030E;
			case 21:
				goto IL_06EC;
			case 22:
				goto IL_0598;
			case 23:
				A_0.RowFormat.TextureStyle = A_1.TextureStyle;
				num = 52;
				continue;
			case 24:
				goto IL_0352;
			case 25:
				if (A_1.HasValue(52))
				{
					num = 12;
					continue;
				}
				goto IL_0357;
			case 26:
				if (A_1.HasValue(108))
				{
					num = 35;
					continue;
				}
				goto IL_06A9;
			case 27:
				A_0.RowFormat.Positioning.VertRelationTo = A_1.Positioning.VertRelationTo;
				num = 38;
				continue;
			case 28:
				goto IL_06A9;
			case 29:
				if (A_1.HasValue(2))
				{
					num = 18;
					continue;
				}
				goto IL_051B;
			case 30:
				goto IL_023B;
			case 31:
				if (A_1.Positioning.HasValue(67))
				{
					num = 58;
					continue;
				}
				goto IL_078D;
			case 32:
				goto IL_078D;
			case 33:
				A_0.RowFormat.Positioning.DistanceFromRight = A_1.Positioning.DistanceFromRight;
				num = 10;
				continue;
			case 34:
				if (A_1.HasValue(107))
				{
					num = 50;
					continue;
				}
				goto IL_0268;
			case 35:
				A_0.RowFormat.BackColor = A_1.BackColor;
				num = 28;
				continue;
			case 36:
				A_0.RowFormat.Positioning.DistanceFromTop = A_1.Positioning.DistanceFromTop;
				num = 0;
				continue;
			case 37:
				goto IL_0268;
			case 38:
				goto IL_0309;
			case 39:
				if (A_1.Positioning.HasValue(64))
				{
					num = 27;
					continue;
				}
				goto IL_080F;
			case 40:
				A_0.RowFormat.IsAutoResized = A_1.IsAutoResized;
				num = 16;
				continue;
			case 41:
				if (A_1.Positioning.HasValue(65))
				{
					num = 36;
					continue;
				}
				goto IL_07E2;
			case 42:
				A_0.RowFormat.Bidi = A_1.Bidi;
				num = 59;
				continue;
			case 43:
				goto IL_02B6;
			case 44:
				A_0.RowFormat.IsBreakAcrossPages = A_1.IsBreakAcrossPages;
				num = 51;
				continue;
			case 45:
				if (A_1.HasValue(119))
				{
					num = 9;
					continue;
				}
				goto IL_0719;
			case 46:
				if (A_1.Positioning.HasValue(63))
				{
					num = 56;
					continue;
				}
				goto IL_02B6;
			case 47:
				goto IL_051B;
			case 48:
				A_0.RowFormat.Positioning.HorizPositionAbs = A_1.Positioning.HorizPositionAbs;
				num = 63;
				continue;
			case 49:
				if (A_1.HasValue(106))
				{
					num = 44;
					continue;
				}
				goto IL_055F;
			case 50:
				A_0.RowFormat.RowIndent = A_1.RowIndent;
				num = 37;
				continue;
			case 51:
				goto IL_055F;
			case 52:
				goto IL_065C;
			case 53:
				A_0.RowFormat.Positioning.DistanceFromBottom = A_1.Positioning.DistanceFromBottom;
				num = 22;
				continue;
			case 54:
				if (A_1.Positioning.HasValue(59))
				{
					num = 48;
					continue;
				}
				goto IL_062F;
			case 55:
				if (A_1.Positioning.HasValue(60))
				{
					num = 14;
					continue;
				}
				goto IL_023B;
			case 56:
				A_0.RowFormat.Positioning.HorizRelationTo = A_1.Positioning.HorizRelationTo;
				num = 43;
				continue;
			case 57:
				A_0.RowFormat.Positioning.VertPosition = A_1.Positioning.VertPosition;
				num = 21;
				continue;
			case 58:
				A_0.RowFormat.Positioning.DistanceFromLeft = A_1.Positioning.DistanceFromLeft;
				num = 32;
				continue;
			case 59:
				goto IL_01E6;
			case 61:
				if (A_1.HasValue(105))
				{
					num = 62;
					continue;
				}
				goto IL_04A6;
			case 62:
				A_0.RowFormat.HorizontalAlignment = A_1.HorizontalAlignment;
				num = 3;
				continue;
			case 63:
				goto IL_062F;
			case 64:
				A_0.RowFormat.Positioning.HorizPosition = A_1.Positioning.HorizPosition;
				num = 5;
				continue;
			case 65:
				A_0.RowFormat.IsAutoResized = A_1.IsAutoResized;
				num = 24;
				continue;
			}
			if (A_1.HasValue(103))
			{
				num = 65;
				continue;
			}
			goto IL_05C5;
			IL_01B9:
			num = 46;
			continue;
			IL_01E6:
			num = 25;
			continue;
			IL_020E:
			num = 41;
			continue;
			IL_023B:
			num = 2;
			continue;
			IL_0268:
			num = 11;
			continue;
			IL_02B6:
			num = 55;
			continue;
			IL_030E:
			num = 13;
			continue;
			IL_0357:
			num = 61;
			continue;
			IL_0481:
			num = 49;
			continue;
			IL_04A6:
			if (true)
			{
			}
			num = 29;
			continue;
			IL_051B:
			num = 7;
			continue;
			IL_055F:
			A_0.RowFormat.LayoutType = A_1.LayoutType;
			num = 4;
			continue;
			IL_0598:
			num = 31;
			continue;
			IL_05C5:
			num = 26;
			continue;
			IL_0352:
			goto IL_05C5;
			IL_062F:
			num = 19;
			continue;
			IL_065C:
			num = 45;
			continue;
			IL_06A9:
			num = 8;
			continue;
			IL_06EC:
			num = 39;
			continue;
			IL_0719:
			num = 34;
			continue;
			IL_078D:
			num = 1;
			continue;
			IL_07E2:
			num = 54;
		}
		IL_0309:
		IL_080F:
		A_0.RowFormat.Paddings.ImportContainer(A_1.Paddings);
		this.ᜀ(A_0.RowFormat.Borders.Left, A_1.Borders.Left);
		this.ᜀ(A_0.RowFormat.Borders.Right, A_1.Borders.Right);
		this.ᜀ(A_0.RowFormat.Borders.Top, A_1.Borders.Top);
		this.ᜀ(A_0.RowFormat.Borders.Bottom, A_1.Borders.Bottom);
	}

	// Token: 0x060019D1 RID: 6609 RVA: 0x001A8920 File Offset: 0x001A7920
	private void ᜀ(Border A_0, Border A_1)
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
		A_0.BorderType = A_1.BorderType;
		A_0.Color = A_1.Color;
		A_0.LineWidth = A_1.LineWidth;
	}

	// Token: 0x060019D2 RID: 6610 RVA: 0x001A8980 File Offset: 0x001A7980
	private void ᜁ(IParagraph A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_00EF;
			case 1:
				this.ᜢ = this.ᜣ.AddSection();
				this.ᜢ.PageSetup.EqualColumnWidth = true;
				this.ᝢ = this.ᜢ.Body;
				num = 3;
				continue;
			case 3:
				goto IL_0128;
			case 4:
				if (this.ᜢ == null)
				{
					num = 1;
					continue;
				}
				goto IL_0128;
			case 5:
				if (A_0.Format.Tabs.Count == 0)
				{
					num = 10;
					continue;
				}
				goto IL_009A;
			case 6:
				this.ᝢ = this.ᜢ.Body;
				num = 0;
				continue;
			case 7:
				if (this.ᝢ == null)
				{
					num = 6;
					continue;
				}
				goto IL_020D;
			case 8:
				try
				{
					num = 2;
					for (;;)
					{
						Dictionary<int, spr\u21B7>.Enumerator enumerator;
						switch (num)
						{
						case 0:
							goto IL_01FA;
						case 3:
							if (!enumerator.MoveNext())
							{
								num = 4;
								continue;
							}
							goto IL_0171;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0171;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						}
						goto IL_016F;
						IL_0171:
						KeyValuePair<int, spr\u21B7> keyValuePair = enumerator.Current;
						A_0.Format.Tabs.AddTab(keyValuePair.Value.ᜀ(), keyValuePair.Value.ᜂ(), keyValuePair.Value.ᜁ());
						num = 1;
						continue;
						IL_01B8:
						num = 3;
						continue;
						IL_016F:
						goto IL_01B8;
					}
					IL_01FA:
					goto IL_009A;
				}
				finally
				{
					Dictionary<int, spr\u21B7>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_020D;
			case 9:
				num = 5;
				continue;
			case 10:
			{
				Dictionary<int, spr\u21B7>.Enumerator enumerator = this.\u1773.GetEnumerator();
				num = 8;
				continue;
			}
			}
			if (this.\u1773.Count > 0)
			{
				num = 9;
				continue;
			}
			IL_009A:
			num = 4;
			continue;
			IL_0128:
			num = 7;
		}
		IL_00EF:
		IL_020D:
		if (true)
		{
		}
		this.ᝢ.Items.Add(A_0);
		this.ᝣ = this.ᝤ;
		this.\u173E = A_0.Format;
		this.ᜀ(A_0.BreakCharacterFormat, this.ᜤ);
		this.ᜡ = null;
	}

	// Token: 0x060019D3 RID: 6611 RVA: 0x001A8BF8 File Offset: 0x001A7BF8
	private void ᜀ(ISection A_0)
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
		this.ᜣ.ChildObjects.Add(A_0);
		this.ᝢ = this.ᜣ.LastSection.Body;
	}

	// Token: 0x060019D4 RID: 6612 RVA: 0x001A8C5C File Offset: 0x001A7C5C
	private float ᜂ(string A_0)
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
		int num = Convert.ToInt32(A_0);
		return Convert.ToSingle((float)num / 20f);
	}

	// Token: 0x060019D5 RID: 6613 RVA: 0x001A8CB0 File Offset: 0x001A7CB0
	private string[] ᜁ(string A_0)
	{
		switch (0)
		{
		default:
		{
			string[] array;
			for (;;)
			{
				array = new string[2];
				int num = 0;
				int num2 = 6;
				for (;;)
				{
					char c;
					switch (num2)
					{
					case 0:
						goto IL_00AA;
					case 1:
						return array;
					case 2:
					{
						if (this.ᜀ(A_0, num))
						{
							num2 = 9;
							continue;
						}
						string[] array2;
						(array2 = array)[0] = array2[0] + c;
						num2 = 5;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return array;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 4:
						goto IL_0053;
					case 5:
						goto IL_0053;
					case 6:
						goto IL_00AA;
					case 7:
						if (!char.IsDigit(c))
						{
							num2 = 3;
							continue;
						}
						goto IL_0062;
					case 8:
						if (num >= A_0.Length)
						{
							num2 = 1;
							continue;
						}
						c = A_0[num];
						num2 = 7;
						continue;
					case 9:
						goto IL_0062;
					}
					break;
					IL_0053:
					num++;
					num2 = 0;
					continue;
					IL_0062:
					string[] array3;
					(array3 = array)[1] = array3[1] + c;
					num2 = 4;
					continue;
					IL_00AA:
					num2 = 8;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x060019D6 RID: 6614 RVA: 0x001A8E08 File Offset: 0x001A7E08
	private bool ᜀ(string A_0, int A_1)
	{
		for (;;)
		{
			char c = A_0[A_1];
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0028;
				case 1:
					goto IL_0092;
				case 2:
					if (A_1 < A_0.Length - 1)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0028;
						}
						if (true)
						{
						}
						if (false)
						{
						}
						num = 1;
						continue;
					}
					return false;
				case 3:
					num = 2;
					continue;
				}
				break;
				IL_0028:
				if (c != '-')
				{
					return false;
				}
				num = 3;
			}
		}
		IL_0092:
		return char.IsDigit(A_0[A_1 + 1]);
	}

	// Token: 0x060019D7 RID: 6615 RVA: 0x001A8EAC File Offset: 0x001A7EAC
	private void ᜀ(IParagraph A_0)
	{
		for (;;)
		{
			A_0.BreakCharacterFormat.ClearFormatting();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					A_0.BreakCharacterFormat.FontSize = this.ᜤ.ᜊ;
					num = 3;
					continue;
				case 1:
					if (this.ᜤ.ᜊ > 0f)
					{
						num = 0;
						continue;
					}
					goto IL_0155;
				case 2:
					A_0.BreakCharacterFormat.Italic = true;
					num = 4;
					continue;
				case 3:
					goto IL_0155;
				case 4:
					goto IL_0094;
				case 5:
					goto IL_021D;
				case 6:
					if (this.ᜤ.ᜃ == sprᭊ.ThreeState.True)
					{
						num = 17;
						continue;
					}
					goto IL_0239;
				case 7:
					goto IL_0239;
				case 8:
					if (this.ᜤ.ᜅ == sprᭊ.ThreeState.True)
					{
						num = 5;
						continue;
					}
					goto IL_0123;
				case 9:
					goto IL_01F2;
				case 10:
					A_0.BreakCharacterFormat.HighlightColor = this.ᜤ.ᜈ;
					num = 13;
					continue;
				case 11:
					A_0.BreakCharacterFormat.FontName = this.ᜤ.ᜉ;
					num = 16;
					continue;
				case 12:
					goto IL_0123;
				case 13:
					return;
				case 14:
					if (this.ᜤ.ᜉ.Length > 0)
					{
						num = 11;
						continue;
					}
					goto IL_01C9;
				case 15:
					if (this.ᜤ.ᜈ != Color.Empty)
					{
						num = 10;
						continue;
					}
					return;
				case 16:
					goto IL_01C9;
				case 17:
					A_0.BreakCharacterFormat.Bold = true;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_021D;
					default:
						if (false)
						{
						}
						num = 7;
						continue;
					}
					break;
				case 18:
					if (this.ᜤ.ᜇ != Color.Empty)
					{
						num = 20;
						continue;
					}
					goto IL_01F2;
				case 19:
					if (this.ᜤ.ᜄ == sprᭊ.ThreeState.True)
					{
						num = 2;
						continue;
					}
					goto IL_0094;
				case 20:
					if (true)
					{
					}
					A_0.BreakCharacterFormat.TextColor = this.ᜤ.ᜇ;
					num = 9;
					continue;
				}
				break;
				IL_0094:
				num = 8;
				continue;
				IL_0123:
				num = 15;
				continue;
				IL_0155:
				num = 18;
				continue;
				IL_01C9:
				num = 6;
				continue;
				IL_01F2:
				num = 14;
				continue;
				IL_021D:
				A_0.BreakCharacterFormat.UnderlineStyle = UnderlineStyle.Single;
				num = 12;
				continue;
				IL_0239:
				num = 19;
			}
		}
	}

	// Token: 0x060019D8 RID: 6616 RVA: 0x001A9174 File Offset: 0x001A8174
	private void ᜀ(CharacterFormat A_0, sprᭊ.ᜀ A_1)
	{
		int num = 12;
		int num2 = 54;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (!(A_1.ᜉ == ClipboardData.b("㽱\u1b73ᡵ\u1777\u0e79ջ\u0e7d\ue57fꊁ잃\ue985慎黎\ue58b\uf88d\uf18f", num)))
				{
					num2 = 49;
					continue;
				}
				goto IL_0502;
			case 1:
				goto IL_066E;
			case 2:
				goto IL_04DC;
			case 3:
				A_0.Italic = true;
				num2 = 55;
				continue;
			case 4:
				if (A_1.ᜃ == sprᭊ.ThreeState.True)
				{
					num2 = 32;
					continue;
				}
				A_0.Bold = false;
				num2 = 24;
				continue;
			case 5:
				if (A_1.ᜅ == sprᭊ.ThreeState.True)
				{
					num2 = 57;
					continue;
				}
				goto IL_045E;
			case 6:
				A_0.Hidden = true;
				num2 = 62;
				continue;
			case 7:
				num2 = 25;
				continue;
			case 8:
				if (A_1.ᜉ.Contains(ClipboardData.b("婱", num)))
				{
					num2 = 67;
					continue;
				}
				goto IL_03C8;
			case 9:
				goto IL_0519;
			case 10:
				goto IL_069A;
			case 11:
				A_0.Bidi = true;
				num2 = 28;
				continue;
			case 12:
				A_0.IsShadow = A_1.\u1715;
				num2 = 58;
				continue;
			case 13:
			{
				string[] array;
				if (array.Length > 1)
				{
					num2 = 22;
					continue;
				}
				A_0.FontName = A_1.ᜉ;
				num2 = 33;
				continue;
			}
			case 14:
				num2 = 68;
				continue;
			case 15:
				num2 = 34;
				continue;
			case 16:
				if (A_1.\u1716)
				{
					num2 = 6;
					continue;
				}
				goto IL_02BC;
			case 17:
				A_0.UnderlineStyle = A_1.\u1714;
				num2 = 21;
				continue;
			case 18:
				if (A_1.ᜄ != sprᭊ.ThreeState.Unknown)
				{
					num2 = 7;
					continue;
				}
				goto IL_0588;
			case 19:
				if (A_1.ᜆ != sprᭊ.ThreeState.Unknown)
				{
					num2 = 14;
					continue;
				}
				goto IL_015C;
			case 20:
				goto IL_0299;
			case 21:
				goto IL_0603;
			case 22:
			{
				string[] array;
				A_0.FontName = array[0].Trim();
				num2 = 46;
				continue;
			}
			case 23:
				return;
			case 24:
				goto IL_0633;
			case 25:
				if (A_1.ᜄ == sprᭊ.ThreeState.True)
				{
					num2 = 3;
					continue;
				}
				A_0.Italic = false;
				num2 = 29;
				continue;
			case 26:
			{
				string[] array;
				A_0.LidBi = this.ᜀ(array[1].Trim());
				num2 = 61;
				continue;
			}
			case 27:
				A_0.IsStrikeout = true;
				num2 = 36;
				continue;
			case 28:
				goto IL_04DC;
			case 29:
				goto IL_0588;
			case 30:
				goto IL_0502;
			case 31:
				if (A_1.ᜉ == ClipboardData.b("ぱٳ\u0375୷ቹ屻\u2d7d\ue37f\uf081\ued83\uf685ﲇꪉ솋\uda8d", num))
				{
					num2 = 30;
					continue;
				}
				goto IL_0716;
			case 32:
				A_0.Bold = true;
				num2 = 69;
				continue;
			case 33:
				goto IL_0519;
			case 34:
				if (A_1.\u1713 == sprᭊ.ThreeState.True)
				{
					num2 = 11;
					continue;
				}
				A_0.Bidi = false;
				num2 = 2;
				continue;
			case 35:
				if (A_1.\u1713 != sprᭊ.ThreeState.Unknown)
				{
					num2 = 15;
					continue;
				}
				goto IL_04DC;
			case 36:
				goto IL_015C;
			case 37:
				goto IL_045E;
			case 38:
				A_0.UnderlineStyle = UnderlineStyle.Single;
				num2 = 37;
				continue;
			case 39:
				if (A_1.ᜉ.Contains(ClipboardData.b("孱", num)))
				{
					num2 = 53;
					continue;
				}
				goto IL_03C8;
			case 40:
				if (A_1.ᜇ != Color.Empty)
				{
					num2 = 47;
					continue;
				}
				goto IL_066E;
			case 41:
				if (A_1.\u1715)
				{
					num2 = 12;
					continue;
				}
				goto IL_0243;
			case 42:
				if (A_1.ᜈ != Color.Empty)
				{
					num2 = 44;
					continue;
				}
				goto IL_0299;
			case 43:
				if (A_1.\u1714 != UnderlineStyle.None)
				{
					num2 = 17;
					continue;
				}
				goto IL_0603;
			case 44:
				A_0.HighlightColor = A_1.ᜈ;
				A_0.TextBackgroundColor = A_1.ᜈ;
				num2 = 20;
				continue;
			case 45:
				if (A_1.\u1714 == UnderlineStyle.None)
				{
					num2 = 38;
					continue;
				}
				A_0.UnderlineStyle = A_1.\u1714;
				num2 = 56;
				continue;
			case 46:
			{
				if (A_1.\u1713 == sprᭊ.ThreeState.True)
				{
					num2 = 26;
					continue;
				}
				string[] array;
				A_0.LocaleIdASCII = this.ᜀ(array[1].Trim());
				num2 = 71;
				continue;
			}
			case 47:
				A_0.TextColor = A_1.ᜇ;
				num2 = 1;
				continue;
			case 48:
				if (A_1.\u1713 == sprᭊ.ThreeState.True)
				{
					num2 = 50;
					continue;
				}
				goto IL_069A;
			case 49:
				goto IL_054A;
			case 50:
				A_0.FontSizeBidi = A_1.ᜊ;
				num2 = 10;
				continue;
			case 51:
				if (A_1.ᜃ != sprᭊ.ThreeState.Unknown)
				{
					num2 = 66;
					continue;
				}
				goto IL_0633;
			case 52:
				goto IL_0716;
			case 53:
			{
				string[] array = A_1.ᜉ.Replace('(', '|').Replace(ClipboardData.b("孱", num), string.Empty).Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);
				if (true)
				{
				}
				num2 = 13;
				continue;
			}
			case 55:
				goto IL_0588;
			case 56:
				goto IL_045E;
			case 57:
				num2 = 45;
				continue;
			case 58:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_054A;
				default:
					if (false)
					{
					}
					goto IL_0243;
				}
				break;
			case 59:
				A_0.SubSuperScript = A_1.\u1717;
				num2 = 23;
				continue;
			case 60:
				if (A_1.ᜉ.Length > 0)
				{
					num2 = 70;
					continue;
				}
				goto IL_0716;
			case 61:
				goto IL_0519;
			case 62:
				goto IL_02BC;
			case 63:
				goto IL_015C;
			case 64:
				A_0.FontSize = A_1.ᜊ;
				num2 = 48;
				continue;
			case 65:
				if (A_1.\u1717 != SubSuperScript.None)
				{
					num2 = 59;
					continue;
				}
				return;
			case 66:
				num2 = 4;
				continue;
			case 67:
				num2 = 39;
				continue;
			case 68:
				if (A_1.ᜆ == sprᭊ.ThreeState.True)
				{
					num2 = 27;
					continue;
				}
				A_0.IsStrikeout = false;
				num2 = 63;
				continue;
			case 69:
				goto IL_0633;
			case 70:
				num2 = 8;
				continue;
			case 71:
				goto IL_0519;
			}
			if (A_1.ᜊ > 0f)
			{
				num2 = 64;
				continue;
			}
			goto IL_069A;
			IL_015C:
			num2 = 35;
			continue;
			IL_0243:
			num2 = 16;
			continue;
			IL_0299:
			num2 = 41;
			continue;
			IL_02BC:
			num2 = 65;
			continue;
			IL_03C8:
			A_0.FontName = A_1.ᜉ;
			num2 = 9;
			continue;
			IL_045E:
			num2 = 19;
			continue;
			IL_04DC:
			num2 = 43;
			continue;
			IL_0502:
			A_0.Italic = true;
			num2 = 52;
			continue;
			IL_0519:
			num2 = 0;
			continue;
			IL_054A:
			num2 = 31;
			continue;
			IL_0588:
			num2 = 5;
			continue;
			IL_0603:
			num2 = 42;
			continue;
			IL_0633:
			num2 = 18;
			continue;
			IL_066E:
			num2 = 60;
			continue;
			IL_069A:
			num2 = 40;
			continue;
			IL_0716:
			num2 = 51;
		}
	}

	// Token: 0x060019D9 RID: 6617 RVA: 0x001A9988 File Offset: 0x001A8988
	private short ᜀ(string A_0)
	{
		int num = 3;
		for (;;)
		{
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 2;
					continue;
				case 1:
					num2 = 5;
					continue;
				case 2:
				{
					int num3;
					switch (num3)
					{
					case 0:
						return 1025;
					case 1:
						return 1026;
					case 2:
						return 1027;
					case 3:
						return 1028;
					case 4:
						return 1029;
					case 5:
						return 1030;
					case 6:
						return 1031;
					case 7:
						return 1032;
					case 8:
						return 1033;
					case 9:
						return 1034;
					case 10:
						return 1035;
					case 11:
						return 1036;
					case 12:
						goto IL_04A2;
					case 13:
						return 1038;
					case 14:
						return 1039;
					case 15:
						return 1040;
					case 16:
						return 1041;
					case 17:
						return 1042;
					case 18:
						return 1043;
					case 19:
						goto IL_0503;
					case 20:
						return 1045;
					case 21:
						return 1046;
					case 22:
						return 1047;
					case 23:
						return 1048;
					case 24:
						return 1049;
					case 25:
						return 1050;
					case 26:
						return 1051;
					case 27:
						return 1052;
					case 28:
						return 1053;
					case 29:
						return 1054;
					case 30:
						return 1055;
					case 31:
						return 1056;
					default:
						num2 = 1;
						continue;
					}
					break;
				}
				case 4:
					spr᧓.\u173C = new Dictionary<string, int>(32)
					{
						{
							ClipboardData.b("⡨ᥪ౬൮ᡰ\u1072啴婶奸⡺ᱼ\u0a7e\ue580\uea82ꖄ욆ﮈ\uea8a\uef8c\ue68e\uf090", num),
							0
						},
						{
							ClipboardData.b("⭨ṪŬ\u086eၰŲᱴᙶ\u1778", num),
							1
						},
						{
							ClipboardData.b("⩨੪ᥬ\u0e6eᵰቲ᭴", num),
							2
						},
						{
							ClipboardData.b("⩨\u036aѬŮᑰr\u1074坶呸孺⥼Ṿ\ue880\uf482\ue484\ue986", num),
							3
						},
						{
							ClipboardData.b("⩨ᅪ\u086c౮ᥰ", num),
							4
						},
						{
							ClipboardData.b("\u2d68੪\u036cٮɰ\u1b72", num),
							5
						},
						{
							ClipboardData.b("\u2e68\u0e6aὬɮၰᵲ", num),
							6
						},
						{
							ClipboardData.b("\u2e68ᥪ\u086c੮\u1a70", num),
							7
						},
						{
							ClipboardData.b("ⱨժ੬\u036eᡰrᵴ坶呸孺⡼ᅾ\ue880\uf782\ue084\ue386ꦈ\ud88a歷\uee8e\ue590\uf692\ue694", num),
							8
						},
						{
							ClipboardData.b("㩨᭪౬Ůᡰrᵴ坶呸孺\u2e7c\u0f7e\ue080\uea82\ueb84", num),
							9
						},
						{
							ClipboardData.b("⽨ɪ\u036cŮᡰrᵴ", num),
							10
						},
						{
							ClipboardData.b("⽨ᥪ\u086cŮተ\u1b72啴婶奸㵺\u0f7cṾ\uef80\ue082\ue084", num),
							11
						},
						{
							ClipboardData.b("Ⅸ\u0e6aཬᵮᑰѲ", num),
							12
						},
						{
							ClipboardData.b("ⅨṪ\u036c\u086eၰŲᱴᙶ\u1778", num),
							13
						},
						{
							ClipboardData.b("\u2068ࡪ\u086c\u036eၰᵲᅴṶ\u1a78", num),
							14
						},
						{
							ClipboardData.b("\u2068Ὢ౬\u036eᡰቲ᭴坶呸孺㑼\u0b7e\ue080\uef82ﲄꞆ", num),
							15
						},
						{
							ClipboardData.b("⍨੪ᵬ\u0e6eὰᙲٴቶ", num),
							16
						},
						{
							ClipboardData.b("≨ѪὬ੮ၰᵲ", num),
							17
						},
						{
							ClipboardData.b("\u2d68Ṫᥬ౮ᥰ卲塴坶㝸Ṻॼ\u177e\ue480\uf182\ue984\ue686\ue788\uef8aﺌ", num),
							18
						},
						{
							ClipboardData.b("❨ѪὬᡮᑰᑲᱴᙶ\u1778", num),
							19
						},
						{
							ClipboardData.b("㥨ѪŬٮɰ\u1b72", num),
							20
						},
						{
							ClipboardData.b("㥨ѪὬ\u1b6eѰᑲtቶ\u0a78Ṻ嵼剾ꆀ솂\uf784\ue686\uf388\ue28a\ue18c", num),
							21
						},
						{
							ClipboardData.b("㭨\u036a౬੮հᱲ塴╶ᙸᙺᱼᅾ\ue880\ue082", num),
							22
						},
						{
							ClipboardData.b("㭨Ѫl\u0e6eὰ\u1a72ᑴ\u1976", num),
							23
						},
						{
							ClipboardData.b("㭨ṪṬᱮᡰቲ᭴", num),
							24
						},
						{
							ClipboardData.b("⩨ᥪɬ\u0e6eհ\u1a72ᑴ\u1976", num),
							25
						},
						{
							ClipboardData.b("㩨ݪɬ\u196eၰᡲ", num),
							26
						},
						{
							ClipboardData.b("⡨ݪཬ\u0e6eὰ\u1a72ᑴ\u1976奸噺嵼㹾\ued80\ue182\ue484\ue986\ue088\uea8a", num),
							27
						},
						{
							ClipboardData.b("㩨ᱪ\u086c୮ᡰrᵴ", num),
							28
						},
						{
							ClipboardData.b("㵨\u036a౬ٮ", num),
							29
						},
						{
							ClipboardData.b("㵨ṪὬѮᡰrᵴ", num),
							30
						},
						{
							ClipboardData.b("㱨ᥪ६\u1a6e兰干啴❶ᡸၺᑼ౾\uf580\ue282\ueb84", num),
							31
						}
					};
					num2 = 6;
					continue;
				case 5:
					goto IL_0073;
				case 6:
					goto IL_04D4;
				case 7:
					if (spr᧓.\u173C == null)
					{
						num2 = 4;
						continue;
					}
					goto IL_04D4;
				case 8:
				{
					int num3;
					if (spr᧓.\u173C.TryGetValue(A_0, out num3))
					{
						num2 = 0;
						continue;
					}
					return 1033;
				}
				case 9:
					num2 = 7;
					continue;
				}
				if (A_0 != null)
				{
					num2 = 9;
					continue;
				}
				return 1033;
				IL_04D4:
				num2 = 8;
			}
			IL_04A2:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				continue;
			}
			goto Block_4;
		}
		return 1045;
		IL_0073:
		return 1033;
		Block_4:
		if (false)
		{
		}
		return 1037;
		IL_0503:
		if (true)
		{
		}
		return 1044;
	}

	// Token: 0x060019DA RID: 6618 RVA: 0x001A9EB4 File Offset: 0x001A8EB4
	private sprᭊ.ᜀ ᜀ()
	{
		sprᭊ.ᜀ ᜀ;
		for (;;)
		{
			for (;;)
			{
				if (true)
				{
				}
				ᜀ = new sprᭊ.ᜀ();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						ᜀ.ᜉ = this.\u171A.ᜃ();
						num = 2;
						continue;
					case 1:
						if (this.\u171A != null)
						{
							num = 0;
							continue;
						}
						return ᜀ;
					case 2:
						goto IL_005F;
					}
					break;
				}
			}
			IL_005F:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0075;
			}
		}
		IL_0075:
		if (false)
		{
		}
		return ᜀ;
	}

	// Token: 0x060019DB RID: 6619 RVA: 0x001A9F40 File Offset: 0x001A8F40
	private void ᜀ(spr\u2165 A_0)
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
		this.ᜤ.ᜉ = A_0.ᜃ();
	}

	// Token: 0x060019DC RID: 6620 RVA: 0x001A9F8C File Offset: 0x001A8F8C
	private void ᜀ(sprḬ A_0)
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
		this.ᜤ.ᜇ = A_0.ᜃ();
	}

	// Token: 0x060019DD RID: 6621 RVA: 0x001A9FD8 File Offset: 0x001A8FD8
	// Note: this type is marked as 'beforefieldinit'.
	static sprᭊ()
	{
		int num = 14;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		sprᭊ.ᜊ = new Regex(ClipboardData.b("⽳兵╷剹❻乽굿뮁\ue583ꮅ\uee87쮉ꆋ좍춏\ue991ꚓ\ueb95놗늙늛뒝覟蚡", num));
	}

	// Token: 0x04001CF2 RID: 7410
	private const string ᜀ = "{";

	// Token: 0x04001CF3 RID: 7411
	private const string ᜁ = "}";

	// Token: 0x04001CF4 RID: 7412
	private const string ᜂ = "\\";

	// Token: 0x04001CF5 RID: 7413
	private const string ᜃ = " ";

	// Token: 0x04001CF6 RID: 7414
	private const string ᜄ = "\r";

	// Token: 0x04001CF7 RID: 7415
	private const string ᜅ = "\n";

	// Token: 0x04001CF8 RID: 7416
	private const string ᜆ = ";";

	// Token: 0x04001CF9 RID: 7417
	private const string ᜇ = "pict";

	// Token: 0x04001CFA RID: 7418
	private const int ᜈ = 20;

	// Token: 0x04001CFB RID: 7419
	private const int ᜉ = 50;

	// Token: 0x04001CFC RID: 7420
	private static Regex ᜊ;

	// Token: 0x04001CFD RID: 7421
	private spr\u1A5E ᜋ;

	// Token: 0x04001CFE RID: 7422
	private sprẸ ᜌ;

	// Token: 0x04001CFF RID: 7423
	private string ᜍ;

	// Token: 0x04001D00 RID: 7424
	private string ᜎ;

	// Token: 0x04001D01 RID: 7425
	private string ᜏ;

	// Token: 0x04001D02 RID: 7426
	private string ᜐ;

	// Token: 0x04001D03 RID: 7427
	private string ᜑ;

	// Token: 0x04001D04 RID: 7428
	private string \u1712;

	// Token: 0x04001D05 RID: 7429
	private string \u1713;

	// Token: 0x04001D06 RID: 7430
	private string \u1714;

	// Token: 0x04001D07 RID: 7431
	private int \u1715;

	// Token: 0x04001D08 RID: 7432
	private int \u1716;

	// Token: 0x04001D09 RID: 7433
	private int \u1717;

	// Token: 0x04001D0A RID: 7434
	private RtfTableType \u1718;

	// Token: 0x04001D0B RID: 7435
	private int \u1719;

	// Token: 0x04001D0C RID: 7436
	private spr\u2165 \u171A;

	// Token: 0x04001D0D RID: 7437
	private Dictionary<string, spr\u2165> \u171B;

	// Token: 0x04001D0E RID: 7438
	private Dictionary<int, sprḬ> \u171C;

	// Token: 0x04001D0F RID: 7439
	private Dictionary<int, CellFormat> \u171D;

	// Token: 0x04001D10 RID: 7440
	private BodyRegionCollection \u171E;

	// Token: 0x04001D11 RID: 7441
	private bool ᜟ;

	// Token: 0x04001D12 RID: 7442
	private bool ᜠ;

	// Token: 0x04001D13 RID: 7443
	private IParagraph ᜡ;

	// Token: 0x04001D14 RID: 7444
	private ISection ᜢ;

	// Token: 0x04001D15 RID: 7445
	private Document ᜣ;

	// Token: 0x04001D16 RID: 7446
	private sprᭊ.ᜀ ᜤ;

	// Token: 0x04001D17 RID: 7447
	private sprᭊ.ᜀ ᜥ;

	// Token: 0x04001D18 RID: 7448
	private sprᭊ.ᜁ ᜦ;

	// Token: 0x04001D19 RID: 7449
	private Stack<int> ᜧ;

	// Token: 0x04001D1A RID: 7450
	private Stack<string> ᜨ;

	// Token: 0x04001D1B RID: 7451
	private Stack<string> ᜩ;

	// Token: 0x04001D1C RID: 7452
	private Stack<string> ᜪ;

	// Token: 0x04001D1D RID: 7453
	private Stack<string> ᜫ;

	// Token: 0x04001D1E RID: 7454
	private Stack<Dictionary<int, CellFormat>> ᜬ;

	// Token: 0x04001D1F RID: 7455
	private Stack<Dictionary<int, CellFormat>> ᜭ;

	// Token: 0x04001D20 RID: 7456
	private Stack<sprᭊ.ᜀ> ᜮ;

	// Token: 0x04001D21 RID: 7457
	private spr\u2165 ᜯ;

	// Token: 0x04001D22 RID: 7458
	private RtfTokenType ᜰ;

	// Token: 0x04001D23 RID: 7459
	private sprḬ ᜱ;

	// Token: 0x04001D24 RID: 7460
	private bool \u1732;

	// Token: 0x04001D25 RID: 7461
	private bool \u1733;

	// Token: 0x04001D26 RID: 7462
	private bool \u1734;

	// Token: 0x04001D27 RID: 7463
	private bool \u1735;

	// Token: 0x04001D28 RID: 7464
	private bool \u1736;

	// Token: 0x04001D29 RID: 7465
	private bool \u1737;

	// Token: 0x04001D2A RID: 7466
	private bool \u1738;

	// Token: 0x04001D2B RID: 7467
	private bool \u1739;

	// Token: 0x04001D2C RID: 7468
	private bool \u173A;

	// Token: 0x04001D2D RID: 7469
	private bool \u173B;

	// Token: 0x04001D2E RID: 7470
	private bool \u173C;

	// Token: 0x04001D2F RID: 7471
	private IPicture \u173D;

	// Token: 0x04001D30 RID: 7472
	private ParagraphFormat \u173E;

	// Token: 0x04001D31 RID: 7473
	private ListFormat \u173F;

	// Token: 0x04001D32 RID: 7474
	private ITextRange ᝀ;

	// Token: 0x04001D33 RID: 7475
	private bool ᝁ;

	// Token: 0x04001D34 RID: 7476
	private bool ᝂ;

	// Token: 0x04001D35 RID: 7477
	private bool ᝃ;

	// Token: 0x04001D36 RID: 7478
	private sprᭊ.ᜂ ᝄ;

	// Token: 0x04001D37 RID: 7479
	private ListStyle ᝅ;

	// Token: 0x04001D38 RID: 7480
	private ListLevel ᝆ;

	// Token: 0x04001D39 RID: 7481
	private int ᝇ;

	// Token: 0x04001D3A RID: 7482
	private Dictionary<string, ListStyle> ᝈ;

	// Token: 0x04001D3B RID: 7483
	private Dictionary<string, string> ᝉ;

	// Token: 0x04001D3C RID: 7484
	private Dictionary<string, ParagraphStyle> ᝊ;

	// Token: 0x04001D3D RID: 7485
	private string ᝋ;

	// Token: 0x04001D3E RID: 7486
	private bool ᝌ;

	// Token: 0x04001D3F RID: 7487
	private bool ᝍ;

	// Token: 0x04001D40 RID: 7488
	private ITable ᝎ;

	// Token: 0x04001D41 RID: 7489
	private TableRow ᝏ;

	// Token: 0x04001D42 RID: 7490
	private TableCell ᝐ;

	// Token: 0x04001D43 RID: 7491
	private int ᝑ;

	// Token: 0x04001D44 RID: 7492
	private int \u1752;

	// Token: 0x04001D45 RID: 7493
	private int \u1753;

	// Token: 0x04001D46 RID: 7494
	private bool \u1754;

	// Token: 0x04001D47 RID: 7495
	private bool \u1755;

	// Token: 0x04001D48 RID: 7496
	private CellFormat \u1756;

	// Token: 0x04001D49 RID: 7497
	private RowFormat \u1757;

	// Token: 0x04001D4A RID: 7498
	private bool \u1758;

	// Token: 0x04001D4B RID: 7499
	private bool \u1759;

	// Token: 0x04001D4C RID: 7500
	private bool \u175A;

	// Token: 0x04001D4D RID: 7501
	private bool \u175B;

	// Token: 0x04001D4E RID: 7502
	private HeaderFooterType \u175C;

	// Token: 0x04001D4F RID: 7503
	private float \u175D;

	// Token: 0x04001D50 RID: 7504
	private TabJustification \u175E;

	// Token: 0x04001D51 RID: 7505
	private TabLeader \u175F;

	// Token: 0x04001D52 RID: 7506
	private bool ᝠ;

	// Token: 0x04001D53 RID: 7507
	private bool ᝡ;

	// Token: 0x04001D54 RID: 7508
	private Body ᝢ;

	// Token: 0x04001D55 RID: 7509
	private int ᝣ;

	// Token: 0x04001D56 RID: 7510
	private int ᝤ;

	// Token: 0x04001D57 RID: 7511
	private bool ᝥ;

	// Token: 0x04001D58 RID: 7512
	private string ᝦ;

	// Token: 0x04001D59 RID: 7513
	private object ᝧ;

	// Token: 0x04001D5A RID: 7514
	private Spire.CompoundFile.Doc.PropertyType ᝨ;

	// Token: 0x04001D5B RID: 7515
	private bool ᝩ;

	// Token: 0x04001D5C RID: 7516
	private Stack<Body> ᝪ;

	// Token: 0x04001D5D RID: 7517
	private Stack<Table> ᝫ;

	// Token: 0x04001D5E RID: 7518
	private bool ᝬ;

	// Token: 0x04001D5F RID: 7519
	private bool \u176D;

	// Token: 0x04001D60 RID: 7520
	private Column ᝮ;

	// Token: 0x04001D61 RID: 7521
	private ParagraphStyle ᝯ;

	// Token: 0x04001D62 RID: 7522
	private string ᝰ;

	// Token: 0x04001D63 RID: 7523
	private int \u1771;

	// Token: 0x04001D64 RID: 7524
	private int \u1772;

	// Token: 0x04001D65 RID: 7525
	private Dictionary<int, spr\u21B7> \u1773;

	// Token: 0x04001D66 RID: 7526
	private spr\u21B7 \u1774;

	// Token: 0x04001D67 RID: 7527
	private int \u1775;

	// Token: 0x04001D68 RID: 7528
	private int \u1776;

	// Token: 0x04001D69 RID: 7529
	private bool \u1777;

	// Token: 0x04001D6A RID: 7530
	private bool \u1778;

	// Token: 0x04001D6B RID: 7531
	private int \u1779;

	// Token: 0x04001D6C RID: 7532
	private int \u177A;

	// Token: 0x04001D6D RID: 7533
	private int \u177B;

	// Token: 0x04001D6E RID: 7534
	private bool \u177C;

	// Token: 0x04001D6F RID: 7535
	private bool \u177D;

	// Token: 0x04001D70 RID: 7536
	private Stack<RowFormat> \u177E;

	// Token: 0x04001D71 RID: 7537
	private Stack<RowFormat> \u177F;

	// Token: 0x04001D72 RID: 7538
	private bool ក;

	// Token: 0x04001D73 RID: 7539
	private string ខ;

	// Token: 0x04001D74 RID: 7540
	private bool គ;

	// Token: 0x04001D75 RID: 7541
	private bool ឃ;

	// Token: 0x04001D76 RID: 7542
	private string ង;

	// Token: 0x04001D77 RID: 7543
	private byte[] ច;

	// Token: 0x04001D78 RID: 7544
	private Stack<string> ឆ;

	// Token: 0x04001D79 RID: 7545
	private Stack<string> ជ;

	// Token: 0x04001D7A RID: 7546
	private Stack<Dictionary<string, object>> ឈ;

	// Token: 0x04001D7B RID: 7547
	private bool ញ;

	// Token: 0x04001D7C RID: 7548
	private DocPicture ដ;

	// Token: 0x04001D7D RID: 7549
	private bool ឋ;

	// Token: 0x04001D7E RID: 7550
	private bool ឌ;

	// Token: 0x04001D7F RID: 7551
	private bool ឍ;

	// Token: 0x04001D80 RID: 7552
	private bool ណ;

	// Token: 0x04001D81 RID: 7553
	private sprᭊ.ᜂ ត;

	// Token: 0x04001D82 RID: 7554
	private bool ថ;

	// Token: 0x04001D83 RID: 7555
	private string ទ;

	// Token: 0x04001D84 RID: 7556
	private Stack<string> ធ;

	// Token: 0x04001D85 RID: 7557
	private bool ន;

	// Token: 0x04001D86 RID: 7558
	private Paragraph ប;

	// Token: 0x04001D87 RID: 7559
	private sprᭊ.ᜀ ផ;

	// Token: 0x04001D88 RID: 7560
	private ParagraphFormat ព;

	// Token: 0x04001D89 RID: 7561
	private CharacterFormat ភ;

	// Token: 0x04001D8A RID: 7562
	private int ម;

	// Token: 0x04001D8B RID: 7563
	private bool យ;

	// Token: 0x04001D8C RID: 7564
	private spr\u17DF រ;

	// Token: 0x04001D8D RID: 7565
	private int ល;

	// Token: 0x04001D8E RID: 7566
	private int វ;

	// Token: 0x04001D8F RID: 7567
	private int ឝ;

	// Token: 0x04001D90 RID: 7568
	private Stack<int> ឞ;

	// Token: 0x04001D91 RID: 7569
	private int ស;

	// Token: 0x04001D92 RID: 7570
	private Encoding ហ;

	// Token: 0x04001D93 RID: 7571
	private Decoder ឡ;

	// Token: 0x04001D94 RID: 7572
	private List<byte> អ;

	// Token: 0x04001D95 RID: 7573
	private int ឣ;

	// Token: 0x04001D96 RID: 7574
	private string[] ឤ;

	// Token: 0x04001D97 RID: 7575
	private string ឥ;

	// Token: 0x02000220 RID: 544
	internal class ᜀ
	{
		// Token: 0x060019DE RID: 6622 RVA: 0x001AA034 File Offset: 0x001A9034
		internal ᜀ()
		{
			this.ᜊ = 12f;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x001AA0C4 File Offset: 0x001A90C4
		public sprᭊ.ᜀ ᜀ()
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
			return (sprᭊ.ᜀ)base.MemberwiseClone();
		}

		// Token: 0x04001D98 RID: 7576
		internal bool ᜀ;

		// Token: 0x04001D99 RID: 7577
		internal bool ᜁ;

		// Token: 0x04001D9A RID: 7578
		public bool ᜂ;

		// Token: 0x04001D9B RID: 7579
		public sprᭊ.ThreeState ᜃ = sprᭊ.ThreeState.Unknown;

		// Token: 0x04001D9C RID: 7580
		public sprᭊ.ThreeState ᜄ = sprᭊ.ThreeState.Unknown;

		// Token: 0x04001D9D RID: 7581
		public sprᭊ.ThreeState ᜅ = sprᭊ.ThreeState.Unknown;

		// Token: 0x04001D9E RID: 7582
		public sprᭊ.ThreeState ᜆ = sprᭊ.ThreeState.Unknown;

		// Token: 0x04001D9F RID: 7583
		public Color ᜇ = Color.Empty;

		// Token: 0x04001DA0 RID: 7584
		public Color ᜈ = Color.Empty;

		// Token: 0x04001DA1 RID: 7585
		public string ᜉ = string.Empty;

		// Token: 0x04001DA2 RID: 7586
		public float ᜊ = -1f;

		// Token: 0x04001DA3 RID: 7587
		public float ᜋ = -1f;

		// Token: 0x04001DA4 RID: 7588
		public HorizontalAlignment ᜌ;

		// Token: 0x04001DA5 RID: 7589
		public BuiltinStyle ᜍ;

		// Token: 0x04001DA6 RID: 7590
		public float ᜎ;

		// Token: 0x04001DA7 RID: 7591
		public float ᜏ;

		// Token: 0x04001DA8 RID: 7592
		public float ᜐ;

		// Token: 0x04001DA9 RID: 7593
		public float ᜑ;

		// Token: 0x04001DAA RID: 7594
		public float \u1712 = -1f;

		// Token: 0x04001DAB RID: 7595
		public sprᭊ.ThreeState \u1713 = sprᭊ.ThreeState.Unknown;

		// Token: 0x04001DAC RID: 7596
		public UnderlineStyle \u1714;

		// Token: 0x04001DAD RID: 7597
		public bool \u1715;

		// Token: 0x04001DAE RID: 7598
		internal bool \u1716;

		// Token: 0x04001DAF RID: 7599
		internal SubSuperScript \u1717;

		// Token: 0x04001DB0 RID: 7600
		internal int \u1718 = 1033;
	}

	// Token: 0x02000221 RID: 545
	internal class ᜂ
	{
		// Token: 0x060019E0 RID: 6624 RVA: 0x001AA10C File Offset: 0x001A910C
		public float ᜂ()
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
			return this.ᜀ;
		}

		// Token: 0x060019E1 RID: 6625 RVA: 0x001AA150 File Offset: 0x001A9150
		public void ᜀ(float A_0)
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
			this.ᜀ = A_0;
		}

		// Token: 0x060019E2 RID: 6626 RVA: 0x001AA194 File Offset: 0x001A9194
		public float ᜁ()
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
			return this.ᜁ;
		}

		// Token: 0x060019E3 RID: 6627 RVA: 0x001AA1D8 File Offset: 0x001A91D8
		public void ᜂ(float A_0)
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
			this.ᜁ = A_0;
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x001AA21C File Offset: 0x001A921C
		public float ᜀ()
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
			return this.ᜂ;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x001AA260 File Offset: 0x001A9260
		public void ᜁ(float A_0)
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
			this.ᜂ = A_0;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x001AA2A4 File Offset: 0x001A92A4
		public float ᜃ()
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
			return this.ᜃ;
		}

		// Token: 0x060019E7 RID: 6631 RVA: 0x001AA2E8 File Offset: 0x001A92E8
		public void ᜃ(float A_0)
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
			this.ᜃ = A_0;
		}

		// Token: 0x04001DB1 RID: 7601
		private float ᜀ;

		// Token: 0x04001DB2 RID: 7602
		private float ᜁ;

		// Token: 0x04001DB3 RID: 7603
		private float ᜂ;

		// Token: 0x04001DB4 RID: 7604
		private float ᜃ;

		// Token: 0x04001DB5 RID: 7605
		public float ᜄ = Convert.ToSingle(36);

		// Token: 0x04001DB6 RID: 7606
		public float ᜅ = Convert.ToSingle(36);

		// Token: 0x04001DB7 RID: 7607
		public bool ᜆ;

		// Token: 0x04001DB8 RID: 7608
		public bool ᜇ;

		// Token: 0x04001DB9 RID: 7609
		public bool ᜈ;

		// Token: 0x04001DBA RID: 7610
		public float ᜉ = Convert.ToSingle(36);

		// Token: 0x04001DBB RID: 7611
		public PageAlignment ᜊ;

		// Token: 0x04001DBC RID: 7612
		public SizeF ᜋ;

		// Token: 0x04001DBD RID: 7613
		internal PageOrientation ᜌ;
	}

	// Token: 0x02000222 RID: 546
	internal class ᜁ
	{
		// Token: 0x04001DBE RID: 7614
		public float ᜀ;

		// Token: 0x04001DBF RID: 7615
		public float ᜁ;

		// Token: 0x04001DC0 RID: 7616
		public float ᜂ;

		// Token: 0x04001DC1 RID: 7617
		public float ᜃ;

		// Token: 0x04001DC2 RID: 7618
		public ShapeHorizontalAlignment ᜄ;

		// Token: 0x04001DC3 RID: 7619
		public float ᜅ;

		// Token: 0x04001DC4 RID: 7620
		public float ᜆ;

		// Token: 0x04001DC5 RID: 7621
		public bool ᜇ;

		// Token: 0x04001DC6 RID: 7622
		public TextWrappingStyle ᜈ;

		// Token: 0x04001DC7 RID: 7623
		public TextWrappingType ᜉ;

		// Token: 0x04001DC8 RID: 7624
		public ShapeVerticalAlignment ᜊ;

		// Token: 0x04001DC9 RID: 7625
		public VerticalOrigin ᜋ;

		// Token: 0x04001DCA RID: 7626
		public HorizontalOrigin ᜌ;

		// Token: 0x04001DCB RID: 7627
		internal int ᜍ;

		// Token: 0x04001DCC RID: 7628
		internal int ᜎ;
	}

	// Token: 0x02000223 RID: 547
	internal enum ThreeState
	{
		// Token: 0x04001DCE RID: 7630
		False,
		// Token: 0x04001DCF RID: 7631
		True,
		// Token: 0x04001DD0 RID: 7632
		Unknown
	}
}
