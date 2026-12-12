using System;
using System.Collections;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Documents.XML;
using Spire.Doc.Fields;

namespace Spire.Doc
{
	// Token: 0x02000098 RID: 152
	public class HeadersFooters : DocumentSerializable, IEnumerable
	{
		/// <summary>
		/// Gets default header.
		/// </summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000121 RID: 289 RVA: 0x0000E5EC File Offset: 0x0000D5EC
		public HeaderFooter Header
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
				return this.OddHeader;
			}
		}

		/// <summary>
		/// Gets default footer.
		/// </summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000E630 File Offset: 0x0000D630
		public HeaderFooter Footer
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
				return this.OddFooter;
			}
		}

		/// <summary>
		/// Gets even header.
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000E674 File Offset: 0x0000D674
		public HeaderFooter EvenHeader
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
		}

		/// <summary>
		/// Gets odd header ( This is also the default header ).
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000124 RID: 292 RVA: 0x0000E6B8 File Offset: 0x0000D6B8
		public HeaderFooter OddHeader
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
				return this.ᜂ;
			}
		}

		/// <summary>
		/// Gets even footer
		/// </summary>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000E6FC File Offset: 0x0000D6FC
		public HeaderFooter EvenFooter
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets odd footer ( This is also the default footer ).
		/// </summary>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000E740 File Offset: 0x0000D740
		public HeaderFooter OddFooter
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
		}

		/// <summary>
		/// Gets first page header.
		/// </summary>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000E784 File Offset: 0x0000D784
		public HeaderFooter FirstPageHeader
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
		}

		/// <summary>
		/// Gets first page footer.
		/// </summary>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000E7C8 File Offset: 0x0000D7C8
		public HeaderFooter FirstPageFooter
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
		}

		/// <summary>
		/// Detects whether all headers/footers are empty.
		/// </summary>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000E80C File Offset: 0x0000D80C
		public bool IsEmpty
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 8;
						continue;
					case 1:
						num = 9;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_006A;
						default:
							if (false)
							{
							}
							if (this.ᜂ.ChildObjects.Count == 0)
							{
								num = 6;
								continue;
							}
							return false;
						}
						break;
					case 4:
						goto IL_0094;
					case 5:
						num = 3;
						continue;
					case 6:
						if (true)
						{
						}
						num = 7;
						continue;
					case 7:
						goto IL_006A;
					case 8:
						if (this.ᜁ.ChildObjects.Count == 0)
						{
							num = 5;
							continue;
						}
						return false;
					case 9:
						if (this.ᜃ.ChildObjects.Count == 0)
						{
							num = 0;
							continue;
						}
						return false;
					}
					if (this.ᜀ.ChildObjects.Count == 0)
					{
						num = 1;
						continue;
					}
					return false;
					IL_006A:
					if (this.ᜅ.ChildObjects.Count != 0)
					{
						return false;
					}
					num = 4;
				}
				IL_0094:
				return this.ᜄ.ChildObjects.Count == 0;
			}
		}

		/// <summary>
		/// Gets TextBody at specified index.
		/// </summary>
		// Token: 0x17000078 RID: 120
		public HeaderFooter this[int index]
		{
			get
			{
				int num = 10;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (true)
						{
						}
						if (index > 5)
						{
							num2 = 2;
							continue;
						}
						goto IL_00A0;
					case 2:
						goto IL_0041;
					case 3:
						num2 = 1;
						continue;
					}
					IL_0029:
					if (index >= 0)
					{
						num2 = 3;
						continue;
					}
					IL_0041:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0029;
					default:
						goto IL_0057;
					}
				}
				IL_0057:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(ClipboardData.b("㥯ᱱ\u1073፵w", num), ClipboardData.b("㥯ᱱ\u1073፵w婹ύώ\uee7f\uec81\ueb83\uf285ꢇ\ue889\ue98b꺍ﲏ\uf791\ue793\ue595뢗ꪙ벛\uf19d튟芡쎣풥춧쮩\ud8ab쮭슯銱膳", num));
				IL_00A0:
				return this[(HeaderFooterType)index];
			}
		}

		/// <summary>
		/// Gets TextBody by specified HeaderFooter type.
		/// </summary>
		// Token: 0x17000079 RID: 121
		public HeaderFooter this[HeaderFooterType hfType]
		{
			get
			{
				int num = 15;
				for (;;)
				{
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0055:
						switch (hfType)
						{
						case HeaderFooterType.HeaderEven:
							goto IL_008B;
						case HeaderFooterType.HeaderOdd:
							goto IL_00AD;
						case HeaderFooterType.FooterEven:
							goto IL_0084;
						case HeaderFooterType.FooterOdd:
							goto IL_007D;
						case HeaderFooterType.HeaderFirstPage:
							goto IL_00A6;
						case HeaderFooterType.FooterFirstPage:
							goto IL_0092;
						default:
							num2 = 0;
							break;
						}
						break;
					default:
						if (false)
						{
						}
						num2 = 2;
						break;
					}
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							goto IL_00A4;
						case 2:
							goto IL_0055;
						}
						break;
					}
				}
				IL_007D:
				return this.OddFooter;
				IL_0084:
				return this.EvenFooter;
				IL_008B:
				return this.EvenHeader;
				IL_0092:
				return this.FirstPageFooter;
				IL_00A4:
				throw new ArgumentException(ClipboardData.b("㱴\u1976\u0f78\u1a7aᅼᙾ\ue580ꎂ\ued84\ue286\ue888\uef8a\ue88cﶎ뺐\uf592杖\uf896\ued98ﺚ\uef9c뾞햠\udaa2햤슦", num), ClipboardData.b("ᵴᅶ\u2d78ɺർ\u1a7e", num));
				IL_00A6:
				return this.FirstPageHeader;
				IL_00AD:
				return this.OddHeader;
			}
			internal set
			{
				int num = 19;
				for (;;)
				{
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0055:
						switch (A_0)
						{
						case HeaderFooterType.HeaderEven:
							goto IL_008D;
						case HeaderFooterType.HeaderOdd:
							goto IL_00B2;
						case HeaderFooterType.FooterEven:
							goto IL_0085;
						case HeaderFooterType.FooterOdd:
							goto IL_007D;
						case HeaderFooterType.HeaderFirstPage:
							goto IL_00AA;
						case HeaderFooterType.FooterFirstPage:
							goto IL_0095;
						default:
							num2 = 0;
							break;
						}
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 1;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 2;
							continue;
						case 1:
							goto IL_0055;
						case 2:
							goto IL_00A8;
						}
						break;
					}
				}
				IL_007D:
				this.ᜁ = value;
				return;
				IL_0085:
				this.ᜃ = value;
				return;
				IL_008D:
				this.ᜀ = value;
				return;
				IL_0095:
				this.ᜅ = value;
				return;
				IL_00A8:
				throw new ArgumentException(ClipboardData.b("へᕺ\u0b7cṾ\ued80\uea82\ue184Ꞇ\ue188\uee8a\uec8c\ueb8e\uf490\ue192몔\uf196\uf698\uf49a\ue99c爵펠莢톤\udea6\ud9a8캪", num), ClipboardData.b("ᅸᵺ⥼پ\uf180\ue682", num));
				IL_00AA:
				this.ᜄ = value;
				return;
				IL_00B2:
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// If set to True if this header or footer is linked in the previous section.
		/// </summary>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000EBE4 File Offset: 0x0000DBE4
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000EC38 File Offset: 0x0000DC38
		public bool LinkToPrevious
		{
			get
			{
				while (this.ᜈ)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					if (false)
					{
					}
					return this.ᜇ;
				}
				if (true)
				{
				}
				return this.ᜀ();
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
				this.ᜀ(value);
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000EC7C File Offset: 0x0000DC7C
		internal HeadersFooters(Section A_0)
			: base(A_0.Document, A_0)
		{
			this.ᜀ = new HeaderFooter(A_0, HeaderFooterType.HeaderEven);
			this.ᜂ = new HeaderFooter(A_0, HeaderFooterType.HeaderOdd);
			this.ᜃ = new HeaderFooter(A_0, HeaderFooterType.FooterEven);
			this.ᜁ = new HeaderFooter(A_0, HeaderFooterType.FooterOdd);
			this.ᜅ = new HeaderFooter(A_0, HeaderFooterType.FooterFirstPage);
			this.ᜄ = new HeaderFooter(A_0, HeaderFooterType.HeaderFirstPage);
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000ECE4 File Offset: 0x0000DCE4
		protected override void InitXDLSHolder()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.XDLSHolder.AddElement(ClipboardData.b("ᕯѱᅳᡵ啷ቹ\u197bώ\ue47f\ue781\uf683", num), this.EvenHeader);
			base.XDLSHolder.AddElement(ClipboardData.b("Ὧᙱ\u1073孵ၷόᵻ\u1a7d\ue57f\uf081", num), this.OddHeader);
			base.XDLSHolder.AddElement(ClipboardData.b("ᕯѱᅳᡵ啷ᱹ፻ᅽ\uf47f\ue781\uf683", num), this.EvenFooter);
			base.XDLSHolder.AddElement(ClipboardData.b("Ὧᙱ\u1073孵ṷᕹ፻\u0a7d\ue57f\uf081", num), this.OddFooter);
			base.XDLSHolder.AddElement(ClipboardData.b("ᙯ\u1b71ٳյ౷坹౻ώ\ue77f\ue781\ua983\uee85\ued87\ueb89\ue88b\ueb8d\ue28f", num), this.FirstPageHeader);
			base.XDLSHolder.AddElement(ClipboardData.b("ᙯ\u1b71ٳյ౷坹౻ώ\ue77f\ue781\ua983\ue085\ue787\ue589\uf88b\ueb8d\ue28f", num), this.FirstPageFooter);
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000EDE4 File Offset: 0x0000DDE4
		internal HeadersFooters ᜃ()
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
			return (HeadersFooters)this.CloneImpl();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000EE2C File Offset: 0x0000DE2C
		protected override object CloneImpl()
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
			HeadersFooters headersFooters = (HeadersFooters)base.CloneImpl();
			headersFooters.ᜀ = (HeaderFooter)this.ᜀ.Clone();
			headersFooters.ᜂ = (HeaderFooter)this.ᜂ.Clone();
			headersFooters.ᜃ = (HeaderFooter)this.ᜃ.Clone();
			headersFooters.ᜁ = (HeaderFooter)this.ᜁ.Clone();
			headersFooters.ᜅ = (HeaderFooter)this.ᜅ.Clone();
			headersFooters.ᜄ = (HeaderFooter)this.ᜄ.Clone();
			headersFooters.ᜇ = this.LinkToPrevious;
			return headersFooters;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000EF04 File Offset: 0x0000DF04
		private HeadersFooters ᜁ()
		{
			Section section;
			HeadersFooters headersFooters;
			for (;;)
			{
				section = (base.OwnerBase as Section).PreviousSibling as Section;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 4;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						return headersFooters;
					case 1:
						if (!headersFooters.LinkToPrevious)
						{
							num = 0;
							continue;
						}
						section = section.PreviousSibling as Section;
						num = 2;
						continue;
					case 2:
						goto IL_00AD;
					case 3:
						goto IL_00C6;
					case 4:
						if (true)
						{
						}
						goto IL_00AD;
					case 5:
						if (section == null)
						{
							num = 3;
							continue;
						}
						headersFooters = section.HeadersFooters;
						num = 1;
						continue;
					}
					break;
					IL_00AD:
					num = 5;
				}
			}
			return headersFooters;
			IL_00C6:
			return section.HeadersFooters;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000EFE0 File Offset: 0x0000DFE0
		internal void ᜂ()
		{
			for (;;)
			{
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_004C;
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
							goto IL_004C;
						}
						break;
					case 2:
					{
						if (num >= 6)
						{
							num2 = 3;
							continue;
						}
						HeaderFooter headerFooter = this[num];
						headerFooter.ᜅ();
						num++;
						num2 = 0;
						continue;
					}
					case 3:
						goto IL_0060;
					}
					break;
					IL_004C:
					num2 = 2;
				}
			}
			IL_0060:
			if (true)
			{
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000F078 File Offset: 0x0000E078
		public IEnumerator GetEnumerator()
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
			return new HeadersFooters.ᜀ(this);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000F0BC File Offset: 0x0000E0BC
		private bool ᜀ()
		{
			for (;;)
			{
				Section section = base.OwnerBase as Section;
				int num = 12;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_0073;
					case 1:
						this.ᜇ = false;
						num = 2;
						continue;
					case 2:
						goto IL_017D;
					case 3:
						num2 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_010C;
						default:
							if (false)
							{
							}
							num = 7;
							continue;
						}
						break;
					case 4:
					{
						int num3;
						if (num3 == 0)
						{
							num = 1;
							continue;
						}
						num = 6;
						continue;
					}
					case 5:
						goto IL_014A;
					case 6:
					{
						int num3;
						if (num3 > 0)
						{
							num = 3;
							continue;
						}
						goto IL_017F;
					}
					case 7:
						goto IL_0130;
					case 8:
						goto IL_010C;
					case 9:
						if (num2 >= 6)
						{
							num = 5;
							continue;
						}
						if (true)
						{
						}
						num = 8;
						continue;
					case 10:
						return false;
					case 11:
						this.ᜇ = false;
						num = 0;
						continue;
					case 12:
					{
						if (section == null)
						{
							num = 10;
							continue;
						}
						this.ᜈ = true;
						int num3 = section.ឯ();
						num = 4;
						continue;
					}
					case 13:
						goto IL_0130;
					}
					break;
					IL_010C:
					if (this[num2].Items.Count > 0)
					{
						num = 11;
						continue;
					}
					this.ᜇ = true;
					num2++;
					num = 13;
					continue;
					IL_0130:
					num = 9;
				}
			}
			return false;
			IL_0073:
			IL_014A:
			IL_017D:
			IL_017F:
			return this.ᜇ;
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000F250 File Offset: 0x0000E250
		internal void ᜀ(bool A_0)
		{
			HeadersFooters headersFooters;
			for (;;)
			{
				Section section = base.OwnerBase as Section;
				int num = 7;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_00E1;
					case 2:
						goto IL_0072;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0072;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							int num2;
							if (num2 == -1)
							{
								num = 2;
								continue;
							}
							num = 9;
							continue;
						}
						}
						break;
					case 4:
					{
						int num2;
						if (num2 == 0)
						{
							num = 8;
							continue;
						}
						headersFooters = this.ᜁ();
						num = 11;
						continue;
					}
					case 5:
						if (this.ᜀ(headersFooters))
						{
							num = 12;
							continue;
						}
						return;
					case 6:
						num = 5;
						continue;
					case 7:
					{
						if (section == null)
						{
							num = 10;
							continue;
						}
						this.ᜈ = true;
						int num2 = section.ឯ();
						num = 3;
						continue;
					}
					case 8:
						return;
					case 9:
					{
						int num2;
						this.ᜇ = num2 != 0 && A_0;
						num = 4;
						continue;
					}
					case 10:
						return;
					case 11:
						if (A_0)
						{
							num = 6;
							continue;
						}
						this.ᜂ = new HeaderFooter(section, HeaderFooterType.HeaderOdd);
						this.ᜁ = new HeaderFooter(section, HeaderFooterType.FooterOdd);
						this.ᜀ = new HeaderFooter(section, HeaderFooterType.HeaderEven);
						this.ᜃ = new HeaderFooter(section, HeaderFooterType.FooterEven);
						this.ᜄ = new HeaderFooter(section, HeaderFooterType.HeaderFirstPage);
						this.ᜅ = new HeaderFooter(section, HeaderFooterType.FooterFirstPage);
						num = 1;
						continue;
					case 12:
						goto IL_0108;
					}
					break;
					IL_0072:
					this.ᜇ = A_0;
					num = 0;
				}
			}
			return;
			IL_00E1:
			return;
			IL_0108:
			this.ᜂ = headersFooters.OddHeader;
			this.ᜁ = headersFooters.OddFooter;
			this.ᜀ = headersFooters.EvenHeader;
			this.ᜃ = headersFooters.EvenFooter;
			this.ᜄ = headersFooters.FirstPageHeader;
			this.ᜅ = headersFooters.FirstPageFooter;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000F460 File Offset: 0x0000E460
		private bool ᜀ(HeadersFooters A_0)
		{
			for (;;)
			{
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						goto IL_006F;
					case 1:
						return false;
					case 2:
						if (num >= 6)
						{
							num2 = 5;
							continue;
						}
						num2 = 3;
						continue;
					case 3:
						if (!this.ᜀ(A_0[num]))
						{
							num2 = 1;
							continue;
						}
						goto IL_0034;
					case 4:
						goto IL_006F;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0034;
						default:
							goto IL_009E;
						}
						break;
					}
					break;
					IL_0034:
					num++;
					num2 = 4;
					continue;
					IL_006F:
					num2 = 2;
				}
			}
			return false;
			IL_009E:
			if (false)
			{
			}
			return true;
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000F514 File Offset: 0x0000E514
		private bool ᜀ(HeaderFooter A_0)
		{
			int num = 0;
			switch (num)
			{
			default:
			{
				IEnumerator enumerator = A_0.Paragraphs.GetEnumerator();
				bool flag;
				try
				{
					num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num = 2;
								continue;
							}
							Paragraph paragraph = (Paragraph)enumerator.Current;
							IEnumerator enumerator2 = paragraph.Items.GetEnumerator();
							num = 4;
							continue;
						}
						case 2:
							goto IL_01FC;
						case 3:
							goto IL_0208;
						case 4:
							try
							{
								num = 10;
								for (;;)
								{
									ParagraphBase paragraphBase;
									switch (num)
									{
									case 0:
										num = 7;
										continue;
									case 1:
										flag = false;
										num = 4;
										continue;
									case 2:
									{
										IEnumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num = 0;
											continue;
										}
										paragraphBase = (ParagraphBase)enumerator2.Current;
										num = 11;
										continue;
									}
									case 3:
										num = 6;
										continue;
									case 4:
										goto IL_013D;
									case 5:
										goto IL_0171;
									case 6:
										if (paragraphBase is TextBox)
										{
											num = 5;
											continue;
										}
										num = 9;
										continue;
									case 7:
										goto IL_0192;
									case 9:
										if (paragraphBase is spr\u248F)
										{
											num = 1;
											continue;
										}
										break;
									case 11:
										if (!(paragraphBase is DocPicture))
										{
											num = 3;
											continue;
										}
										goto IL_0171;
									}
									IL_010F:
									num = 2;
									continue;
									goto IL_010F;
									IL_0171:
									paragraphBase.ᜁ = true;
									num = 8;
								}
								IL_013D:
								return flag;
								IL_0192:
								break;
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
									{
										if (false)
										{
										}
										IEnumerator enumerator2;
										disposable = enumerator2 as IDisposable;
										num = 0;
										break;
									}
									}
									for (;;)
									{
										switch (num)
										{
										case 0:
											if (disposable != null)
											{
												num = 2;
												continue;
											}
											goto IL_01FB;
										case 1:
											goto IL_01F9;
										case 2:
											disposable.Dispose();
											num = 1;
											continue;
										}
										break;
									}
								}
								IL_01F9:
								IL_01FB:;
							}
							goto IL_01FC;
						}
						IL_0050:
						num = 1;
						continue;
						goto IL_0050;
						IL_01FC:
						num = 3;
					}
					IL_0208:
					return true;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable2 = enumerator as IDisposable;
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable2 != null)
								{
									num = 2;
									continue;
								}
								goto IL_0254;
							case 1:
								goto IL_0252;
							case 2:
								disposable2.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_0252:
					IL_0254:
					if (true)
					{
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x04000975 RID: 2421
		private new HeaderFooter ᜀ;

		// Token: 0x04000976 RID: 2422
		private HeaderFooter ᜁ;

		// Token: 0x04000977 RID: 2423
		private HeaderFooter ᜂ;

		// Token: 0x04000978 RID: 2424
		private HeaderFooter ᜃ;

		// Token: 0x04000979 RID: 2425
		private HeaderFooter ᜄ;

		// Token: 0x0400097A RID: 2426
		private HeaderFooter ᜅ;

		// Token: 0x0400097B RID: 2427
		private HeadersFooters.ᜀ ᜆ;

		// Token: 0x0400097C RID: 2428
		private bool ᜇ;

		// Token: 0x0400097D RID: 2429
		private bool ᜈ;

		// Token: 0x02000099 RID: 153
		internal new class ᜀ : IEnumerator
		{
			// Token: 0x0600013A RID: 314 RVA: 0x0000F7B4 File Offset: 0x0000E7B4
			internal ᜀ(HeadersFooters A_0)
			{
				this.ᜁ = A_0;
			}

			// Token: 0x0600013B RID: 315 RVA: 0x0000F7D8 File Offset: 0x0000E7D8
			public object ᜁ()
			{
				while (this.ᜀ >= 0)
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
						return this.ᜁ[this.ᜀ];
					}
				}
				return null;
			}

			// Token: 0x0600013C RID: 316 RVA: 0x0000F834 File Offset: 0x0000E834
			public bool ᜀ()
			{
				while (this.ᜀ < 5)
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
						this.ᜀ++;
						return true;
					}
				}
				return false;
			}

			// Token: 0x0600013D RID: 317 RVA: 0x0000F88C File Offset: 0x0000E88C
			public void ᜂ()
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
				this.ᜀ = -1;
			}

			// Token: 0x0400097E RID: 2430
			private int ᜀ = -1;

			// Token: 0x0400097F RID: 2431
			private HeadersFooters ᜁ;
		}
	}
}
