using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E39 RID: 3641
	public class PDFFontDescriptor
	{
		// Token: 0x06006C20 RID: 27680 RVA: 0x00580874 File Offset: 0x0057F874
		public PDFFontDescriptor(string basefont)
		{
			this.ᜊ = 0;
			this.ᜎ = 0;
			this.ᜏ = 0;
			this.ᜐ = 0;
			this.ᜑ = 0;
			this.\u1712 = 0;
			this.FontName = basefont;
		}

		// Token: 0x06006C21 RID: 27681 RVA: 0x005808B8 File Offset: 0x0057F8B8
		internal spr\u23E2 ᜁ(spr\u23E2 A_0, string A_1)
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
			return PDFFontViewer.ᜁ(A_0, A_1);
		}

		// Token: 0x06006C22 RID: 27682 RVA: 0x005808FC File Offset: 0x0057F8FC
		internal string ᜀ(spr\u23E2 A_0, string A_1)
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
			return PDFFontViewer.ᜀ(A_0, A_1);
		}

		// Token: 0x06006C23 RID: 27683 RVA: 0x00580940 File Offset: 0x0057F940
		internal bool ᜂ(spr\u23E2 A_0, string A_1)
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
			return PDFFontViewer.ᜁ(A_0, A_1) != null;
		}

		// Token: 0x06006C24 RID: 27684 RVA: 0x00580988 File Offset: 0x0057F988
		internal PDFFontDescriptor(spr\u23E2 A_0)
		{
			int num = 0;
			base..ctor();
			this.ᜊ = 0;
			this.ᜎ = 0;
			this.ᜏ = 0;
			this.ᜐ = 0;
			this.ᜑ = 0;
			this.\u1712 = 0;
			this.Ascent = (this.ᜁ(A_0, PdfNamedAction.b("㽽\uf37f\ue181\ue183\ue885ﲇ", num)) as spr\u22BC).ᜀ();
			this.CapHeight = (this.ᜁ(A_0, PdfNamedAction.b("㵽\ue17f\uf281첃\ue385\ue187\ued89\ue48b揄", num)) as spr\u22BC).ᜀ();
			this.Descent = (this.ᜁ(A_0, PdfNamedAction.b("㩽\ue57f\uf181\ue783\ue385\ue687ﺉ", num)) as spr\u22BC).ᜀ();
			this.Flags = (this.ᜁ(A_0, PdfNamedAction.b("㡽\uec7f\ue381\ue383\uf585", num)) as spr\u22BC).ᜀ();
			this.FontName = this.ᜀ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083종\ue987\ue789\ue98b", num));
			this.ItalicAngle = (this.ᜁ(A_0, PdfNamedAction.b("㝽\uf47f\ue381\ue883\uef85\ueb87쮉\ue28b\ue98dﲏ\uf791", num)) as spr\u22BC).ᜀ();
			this.StemV = (this.ᜁ(A_0, PdfNamedAction.b("\u2d7d\uf47f\ue781\ue983킅", num)) as spr\u22BC).ᜀ();
			this.FontBBox = PDFFontViewer.ᜀ(this.ᜁ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083쒅쪇\ue589\uf48b", num)));
			if (this.ᜂ(A_0, PdfNamedAction.b("㽽\uf67f\ue581펃\uef85\uec87ﺉ\ue48b", num)))
			{
				this.AvgWidth = (this.ᜁ(A_0, PdfNamedAction.b("㽽\uf67f\ue581펃\uef85\uec87ﺉ\ue48b", num)) as spr\u22BC).ᜀ();
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b", num)))
			{
				this.FontFile = this.ᜁ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b", num));
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b벍", num)))
			{
				this.FontFile2 = this.ᜁ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b벍", num));
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b붍", num)))
			{
				this.FontFile3 = this.ᜁ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue187\ue689\ue98b붍", num));
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㉽\ue57f\ue381\ue083\uef85\ue687\ued89", num)))
			{
				this.Leading = (this.ᜁ(A_0, PdfNamedAction.b("㉽\ue57f\ue381\ue083\uef85\ue687\ued89", num)) as spr\u22BC).ᜀ();
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㍽\ue17f嬨펃\uef85\uec87ﺉ\ue48b", num)))
			{
				this.MaxWidth = (this.ᜁ(A_0, PdfNamedAction.b("㍽\ue17f嬨펃\uef85\uec87ﺉ\ue48b", num)) as spr\u22BC).ᜀ();
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㍽\ue97f\uf181\uf783\uef85\ue687\ued89\udb8b\ue78d\uf48f\ue691ﲓ", num)))
			{
				this.MissingWidth = (this.ᜁ(A_0, PdfNamedAction.b("㍽\ue97f\uf181\uf783\uef85\ue687\ued89\udb8b\ue78d\uf48f\ue691ﲓ", num)) as spr\u22BC).ᜀ();
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("\u2d7d\uf47f\ue781\ue983캅", num)))
			{
				this.StemH = (this.ᜁ(A_0, PdfNamedAction.b("\u2d7d\uf47f\ue781\ue983캅", num)) as spr\u22BC).ᜀ();
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("♽졿\ue781\ued83\ue185\ue087ﺉ", num)))
			{
				this.XHeight = (this.ᜁ(A_0, PdfNamedAction.b("♽졿\ue781\ued83\ue185\ue087ﺉ", num)) as spr\u22BC).ᜀ();
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㵽\ue87f\ue381\uf683햅\ued87ﺉ", num)))
			{
				this.CharSet = this.ᜁ(A_0, PdfNamedAction.b("㵽\ue87f\ue381\uf683햅\ued87ﺉ", num));
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue987\ue789\ue58b\ue28d\ue98f", num)))
			{
				this.FontFamily = this.ᜀ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083삅\ue987\ue789\ue58b\ue28d\ue98f", num));
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083톅\ued87\ue389\ueb8b\ue68d\ue48f", num)))
			{
				this.FontWeight = (this.ᜁ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083톅\ued87\ue389\ueb8b\ue68d\ue48f", num)) as spr\u22BC).ᜀ();
			}
			if (this.ᜂ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083햅ﲇ\uf889\ue98b揄\uf38f晴", num)))
			{
				this.FontStretch = this.ᜀ(A_0, PdfNamedAction.b("㡽\uef7f\uec81\uf083햅ﲇ\uf889\ue98b揄\uf38f晴", num));
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06006C25 RID: 27685 RVA: 0x00580E54 File Offset: 0x0057FE54
		// (set) Token: 0x06006C26 RID: 27686 RVA: 0x00580E98 File Offset: 0x0057FE98
		public int Ascent
		{
			get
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
			set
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
				this.ᜀ = value;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06006C27 RID: 27687 RVA: 0x00580EDC File Offset: 0x0057FEDC
		// (set) Token: 0x06006C28 RID: 27688 RVA: 0x00580F20 File Offset: 0x0057FF20
		public int CapHeight
		{
			get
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
			set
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
				this.ᜁ = value;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06006C29 RID: 27689 RVA: 0x00580F64 File Offset: 0x0057FF64
		// (set) Token: 0x06006C2A RID: 27690 RVA: 0x00580FA8 File Offset: 0x0057FFA8
		public int Descent
		{
			get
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
			set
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
				this.ᜂ = value;
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06006C2B RID: 27691 RVA: 0x00580FEC File Offset: 0x0057FFEC
		// (set) Token: 0x06006C2C RID: 27692 RVA: 0x00581030 File Offset: 0x00580030
		public int Flags
		{
			get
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
				return this.ᜃ;
			}
			set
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
				this.ᜃ = value;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06006C2D RID: 27693 RVA: 0x00581074 File Offset: 0x00580074
		// (set) Token: 0x06006C2E RID: 27694 RVA: 0x005810B8 File Offset: 0x005800B8
		public string FontFamily
		{
			get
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
				return this.ᜄ;
			}
			set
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
				this.ᜄ = value;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06006C2F RID: 27695 RVA: 0x005810FC File Offset: 0x005800FC
		// (set) Token: 0x06006C30 RID: 27696 RVA: 0x00581140 File Offset: 0x00580140
		public string FontName
		{
			get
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
				return this.ᜅ;
			}
			set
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
				this.ᜅ = value;
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06006C31 RID: 27697 RVA: 0x00581184 File Offset: 0x00580184
		// (set) Token: 0x06006C32 RID: 27698 RVA: 0x005811C8 File Offset: 0x005801C8
		public string FontStretch
		{
			get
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
				return this.ᜆ;
			}
			set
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
				this.ᜆ = value;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06006C33 RID: 27699 RVA: 0x0058120C File Offset: 0x0058020C
		// (set) Token: 0x06006C34 RID: 27700 RVA: 0x00581250 File Offset: 0x00580250
		public int FontWeight
		{
			get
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
				return this.ᜇ;
			}
			set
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
				this.ᜇ = value;
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06006C35 RID: 27701 RVA: 0x00581294 File Offset: 0x00580294
		// (set) Token: 0x06006C36 RID: 27702 RVA: 0x005812D8 File Offset: 0x005802D8
		public int ItalicAngle
		{
			get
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
				return this.ᜈ;
			}
			set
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
				this.ᜈ = value;
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06006C37 RID: 27703 RVA: 0x0058131C File Offset: 0x0058031C
		// (set) Token: 0x06006C38 RID: 27704 RVA: 0x00581360 File Offset: 0x00580360
		public int StemV
		{
			get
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
				return this.ᜉ;
			}
			set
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
				this.ᜉ = value;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06006C39 RID: 27705 RVA: 0x005813A4 File Offset: 0x005803A4
		// (set) Token: 0x06006C3A RID: 27706 RVA: 0x005813E8 File Offset: 0x005803E8
		public int AvgWidth
		{
			get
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
				return this.ᜊ;
			}
			set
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
				this.ᜊ = value;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06006C3B RID: 27707 RVA: 0x0058142C File Offset: 0x0058042C
		// (set) Token: 0x06006C3C RID: 27708 RVA: 0x00581470 File Offset: 0x00580470
		internal spr\u23E2 FontFile
		{
			get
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
				return this.ᜋ;
			}
			set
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
				this.ᜋ = value;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06006C3D RID: 27709 RVA: 0x005814B4 File Offset: 0x005804B4
		// (set) Token: 0x06006C3E RID: 27710 RVA: 0x005814F8 File Offset: 0x005804F8
		internal spr\u23E2 FontFile2
		{
			get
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
				return this.ᜌ;
			}
			set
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
				this.ᜌ = value;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06006C3F RID: 27711 RVA: 0x0058153C File Offset: 0x0058053C
		// (set) Token: 0x06006C40 RID: 27712 RVA: 0x00581580 File Offset: 0x00580580
		internal spr\u23E2 FontFile3
		{
			get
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
				return this.ᜍ;
			}
			set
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
				this.ᜍ = value;
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06006C41 RID: 27713 RVA: 0x005815C4 File Offset: 0x005805C4
		// (set) Token: 0x06006C42 RID: 27714 RVA: 0x00581608 File Offset: 0x00580608
		public int Leading
		{
			get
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
				return this.ᜎ;
			}
			set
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
				this.ᜎ = value;
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06006C43 RID: 27715 RVA: 0x0058164C File Offset: 0x0058064C
		// (set) Token: 0x06006C44 RID: 27716 RVA: 0x00581690 File Offset: 0x00580690
		public int MaxWidth
		{
			get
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
				return this.ᜏ;
			}
			set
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
				this.ᜏ = value;
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06006C45 RID: 27717 RVA: 0x005816D4 File Offset: 0x005806D4
		// (set) Token: 0x06006C46 RID: 27718 RVA: 0x00581718 File Offset: 0x00580718
		public int MissingWidth
		{
			get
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
				return this.ᜐ;
			}
			set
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
				this.ᜐ = value;
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06006C47 RID: 27719 RVA: 0x0058175C File Offset: 0x0058075C
		// (set) Token: 0x06006C48 RID: 27720 RVA: 0x005817A0 File Offset: 0x005807A0
		public int StemH
		{
			get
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
				return this.ᜑ;
			}
			set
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
				this.ᜑ = value;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06006C49 RID: 27721 RVA: 0x005817E4 File Offset: 0x005807E4
		// (set) Token: 0x06006C4A RID: 27722 RVA: 0x00581828 File Offset: 0x00580828
		public int XHeight
		{
			get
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
				return this.\u1712;
			}
			set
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
				this.\u1712 = value;
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06006C4B RID: 27723 RVA: 0x0058186C File Offset: 0x0058086C
		// (set) Token: 0x06006C4C RID: 27724 RVA: 0x005818B0 File Offset: 0x005808B0
		internal spr\u23E2 CharSet
		{
			get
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
				return this.\u1713;
			}
			set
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
				this.\u1713 = value;
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06006C4D RID: 27725 RVA: 0x005818F4 File Offset: 0x005808F4
		// (set) Token: 0x06006C4E RID: 27726 RVA: 0x00581938 File Offset: 0x00580938
		public RectangleF FontBBox
		{
			get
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
				return this.\u1714;
			}
			set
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
				this.\u1714 = value;
			}
		}

		// Token: 0x040056BD RID: 22205
		public const int FIXED_PITCH = 1;

		// Token: 0x040056BE RID: 22206
		public const int SERIF = 2;

		// Token: 0x040056BF RID: 22207
		public const int SYMBOLIC = 4;

		// Token: 0x040056C0 RID: 22208
		private float[] \u2609\u0099\u0092\u00AE;

		// Token: 0x040056C1 RID: 22209
		private bool \u2460\u009F\u0098\u0099;

		// Token: 0x040056C2 RID: 22210
		public const int SCRIPT = 8;

		// Token: 0x040056C3 RID: 22211
		public const int NONSYMBOLIC = 32;

		// Token: 0x040056C4 RID: 22212
		public const int ITALIC = 64;

		// Token: 0x040056C5 RID: 22213
		private byte[] \u2460\u00A3\u0095\u00AF;

		// Token: 0x040056C6 RID: 22214
		public const int ALLCAP = 65536;

		// Token: 0x040056C7 RID: 22215
		public const int SMALLCAP = 131072;

		// Token: 0x040056C8 RID: 22216
		public const int FORCEBOLD = 262144;

		// Token: 0x040056C9 RID: 22217
		private int ᜀ;

		// Token: 0x040056CA RID: 22218
		private int ᜁ;

		// Token: 0x040056CB RID: 22219
		private int ᜂ;

		// Token: 0x040056CC RID: 22220
		private int ᜃ;

		// Token: 0x040056CD RID: 22221
		private string ᜄ;

		// Token: 0x040056CE RID: 22222
		private string ᜅ;

		// Token: 0x040056CF RID: 22223
		private string ᜆ;

		// Token: 0x040056D0 RID: 22224
		private int ᜇ;

		// Token: 0x040056D1 RID: 22225
		private int ᜈ;

		// Token: 0x040056D2 RID: 22226
		private int ᜉ;

		// Token: 0x040056D3 RID: 22227
		private bool \u2460\u0080\u0098\u0086;

		// Token: 0x040056D4 RID: 22228
		private int ᜊ;

		// Token: 0x040056D5 RID: 22229
		private spr\u23E2 ᜋ;

		// Token: 0x040056D6 RID: 22230
		private spr\u23E2 ᜌ;

		// Token: 0x040056D7 RID: 22231
		private spr\u23E2 ᜍ;

		// Token: 0x040056D8 RID: 22232
		private int ᜎ;

		// Token: 0x040056D9 RID: 22233
		private int ᜏ;

		// Token: 0x040056DA RID: 22234
		private int ᜐ;

		// Token: 0x040056DB RID: 22235
		private int ᜑ;

		// Token: 0x040056DC RID: 22236
		private int \u1712;

		// Token: 0x040056DD RID: 22237
		private float[] \u2460\u00A7\u0096\u00A4;

		// Token: 0x040056DE RID: 22238
		private spr\u23E2 \u1713;

		// Token: 0x040056DF RID: 22239
		private bool[] \u2593\u0095\u00B0\u0090;

		// Token: 0x040056E0 RID: 22240
		private RectangleF \u1714;
	}
}
