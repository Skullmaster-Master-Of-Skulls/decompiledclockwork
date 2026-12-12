using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Graphics;
using Spire.Pdf.HtmlConverter;
using Spire.Pdf.HtmlToPdf;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents a section entity. A section it's a set of the pages with similar page settings.
	/// </summary>
	// Token: 0x02000DF9 RID: 3577
	public class PdfSection : sprℓ, IEnumerable
	{
		/// <summary>
		/// Gets the pages.
		/// </summary>
		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06006A3C RID: 27196 RVA: 0x00561F94 File Offset: 0x00560F94
		public PdfSectionPageCollection Pages
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.ᜍ = new PdfSectionPageCollection(this);
							num = 1;
							continue;
						case 1:
							goto IL_0070;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								break;
							}
							break;
						}
						if (this.ᜍ != null)
						{
							goto IL_0072;
						}
						num = 0;
					}
				}
				IL_0070:
				IL_0072:
				return this.ᜍ;
			}
		}

		/// <summary>
		/// Gets or sets the page label.
		/// </summary>
		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06006A3D RID: 27197 RVA: 0x0056201C File Offset: 0x0056101C
		// (set) Token: 0x06006A3E RID: 27198 RVA: 0x00562060 File Offset: 0x00561060
		public PdfPageNumber PageNumber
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
				return this.ᜈ;
			}
			set
			{
				for (;;)
				{
					IL_0000:
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							this.Parent.ᜄ();
							if (true)
							{
							}
							num = 2;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								break;
							}
							break;
						case 2:
							goto IL_006A;
						}
						if (value == null)
						{
							goto IL_006C;
						}
						num = 0;
					}
				}
				IL_006A:
				IL_006C:
				this.ᜈ = value;
			}
		}

		/// <summary>
		/// Gets or sets page settings of the section.
		/// </summary>
		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06006A3F RID: 27199 RVA: 0x005620E0 File Offset: 0x005610E0
		// (set) Token: 0x06006A40 RID: 27200 RVA: 0x00562124 File Offset: 0x00561124
		public PdfPageSettings PageSettings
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
				return this.ᜆ;
			}
			set
			{
				int num = 3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (value == null)
					{
						if (true)
						{
						}
						throw new ArgumentNullException(PdfNamedAction.b("톀\ue282\ue284\ue286\uda88\uee8a歷ﮎ\uf890ﶒ\uf294\ue496", num));
					}
					break;
				}
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets or sets a template for the pages in the section.
		/// </summary>
		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06006A41 RID: 27201 RVA: 0x00562188 File Offset: 0x00561188
		// (set) Token: 0x06006A42 RID: 27202 RVA: 0x0056220C File Offset: 0x0056120C
		public PdfSectionTemplate Template
		{
			get
			{
				for (;;)
				{
					IL_0000:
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
								goto IL_0000;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								break;
							}
							break;
						case 1:
							goto IL_006F;
						case 2:
							this.ᜇ = new PdfSectionTemplate();
							num = 1;
							continue;
						}
						if (this.ᜇ != null)
						{
							goto IL_0071;
						}
						num = 2;
					}
				}
				IL_006F:
				IL_0071:
				return this.ᜇ;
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
				this.ᜇ = value;
			}
		}

		// Token: 0x17000911 RID: 2321
		internal PdfNewPage this[int A_0]
		{
			get
			{
				int num = 19;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005B;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 1:
						if (this.Count <= A_0)
						{
							num2 = 2;
							continue;
						}
						goto IL_00A2;
					case 2:
						goto IL_00A0;
					case 3:
						goto IL_005B;
					}
					if (0 <= A_0)
					{
						num2 = 3;
						continue;
					}
					break;
					IL_005B:
					if (true)
					{
					}
					num2 = 1;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uf890ﶒ\uf194\uf296\ue198", num), PdfNamedAction.b("얐ﮒ\uf094랖\uf098\uf59a列爵\ud9a0莢욤욦잨讪쎬삮얰鎲ힴ튶馸ힺ\ud8bc첾닀\ue3c2뇄꿆곈ꗊ\uedcc뗎듐ꇒ뫔\uf7d6뛘\ua9da\ufddc룞鏠蛢蓤鏦賨駪췬鯮駰雲鯴ퟶ뫸铺裼釾甀ⴂ", num));
				IL_00A0:
				goto IL_0065;
				IL_00A2:
				return this.ᜀ[A_0];
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06006A44 RID: 27204 RVA: 0x00562310 File Offset: 0x00561310
		internal int Count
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
				return this.ᜁ.ᜈ();
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06006A45 RID: 27205 RVA: 0x00562358 File Offset: 0x00561358
		// (set) Token: 0x06006A46 RID: 27206 RVA: 0x0056239C File Offset: 0x0056139C
		internal PdfSectionCollection Parent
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
				return this.ᜄ;
			}
			set
			{
				int num = 9;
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
					this.ᜄ = value;
					if (value != null)
					{
						this.ᜂ.ᜀ(PdfNamedAction.b("힆\ue888力\ue88c\ue18e\ue590", num), new spr\u1736(value));
						return;
					}
					break;
				}
				this.ᜂ.ᜇ(PdfNamedAction.b("힆\ue888力\ue88c\ue18e\ue590", num));
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06006A47 RID: 27207 RVA: 0x00562428 File Offset: 0x00561428
		internal spr\u1C3E Resources
		{
			get
			{
				int num = 2;
				for (;;)
				{
					IL_0009:
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							this.ᜅ = new spr\u1C3E();
							this.ᜂ.ᜀ(PdfNamedAction.b("퉿\ue781\uf783\ue985ﶇ\uf889\uef8b\ueb8d\ue38f", num), this.ᜅ);
							num2 = 1;
							continue;
						case 1:
							goto IL_0097;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								break;
							}
							break;
						}
						if (this.ᜅ != null)
						{
							goto IL_0099;
						}
						num2 = 0;
					}
				}
				IL_0097:
				IL_0099:
				return this.ᜅ;
			}
		}

		/// <summary>
		/// Gets the owner document.
		/// </summary>
		/// <value>The document.</value>
		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06006A48 RID: 27208 RVA: 0x005624D4 File Offset: 0x005614D4
		public PdfDocumentBase Document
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
				return this.ᜄ.Document;
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06006A49 RID: 27209 RVA: 0x0056251C File Offset: 0x0056151C
		internal PdfDocumentBase ParentDocument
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
		}

		/// <summary>
		/// Event rises when the new page has been added
		/// </summary>
		// Token: 0x14000013 RID: 19
		// (add) Token: 0x06006A4A RID: 27210 RVA: 0x00562560 File Offset: 0x00561560
		// (remove) Token: 0x06006A4B RID: 27211 RVA: 0x005625F8 File Offset: 0x005615F8
		public event PageAddedEventHandler PageAdded
		{
			add
			{
				for (;;)
				{
					PageAddedEventHandler pageAddedEventHandler = this.ᜏ;
					int num = 2;
					for (;;)
					{
						PageAddedEventHandler pageAddedEventHandler2;
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (pageAddedEventHandler != pageAddedEventHandler2)
							{
								goto IL_002F;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							goto IL_002F;
						}
						break;
						IL_002F:
						pageAddedEventHandler2 = pageAddedEventHandler;
						PageAddedEventHandler pageAddedEventHandler3 = (PageAddedEventHandler)Delegate.Combine(pageAddedEventHandler2, value);
						pageAddedEventHandler = Interlocked.CompareExchange<PageAddedEventHandler>(ref this.ᜏ, pageAddedEventHandler3, pageAddedEventHandler2);
						if (true)
						{
						}
						num = 1;
					}
				}
			}
			remove
			{
				if (true)
				{
				}
				for (;;)
				{
					PageAddedEventHandler pageAddedEventHandler = this.ᜏ;
					int num = 0;
					for (;;)
					{
						PageAddedEventHandler pageAddedEventHandler2;
						switch (num)
						{
						case 0:
							goto IL_0037;
						case 1:
							return;
						case 2:
							if (pageAddedEventHandler != pageAddedEventHandler2)
							{
								goto IL_0037;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 1;
								continue;
							}
							break;
						}
						break;
						IL_0037:
						pageAddedEventHandler2 = pageAddedEventHandler;
						PageAddedEventHandler pageAddedEventHandler3 = (PageAddedEventHandler)Delegate.Remove(pageAddedEventHandler2, value);
						pageAddedEventHandler = Interlocked.CompareExchange<PageAddedEventHandler>(ref this.ᜏ, pageAddedEventHandler3, pageAddedEventHandler2);
						num = 2;
					}
				}
			}
		}

		// Token: 0x06006A4C RID: 27212 RVA: 0x0056268C File Offset: 0x0056168C
		private PdfSection()
		{
			this.ᜀ();
		}

		// Token: 0x06006A4D RID: 27213 RVA: 0x005626B0 File Offset: 0x005616B0
		internal PdfSection(PdfDocumentBase A_0, PdfPageSettings A_1)
			: this()
		{
			this.ᜎ = A_0;
			this.ᜆ = (PdfPageSettings)A_1.Clone();
			this.ᜊ = (PdfPageSettings)this.ᜆ.Clone();
		}

		// Token: 0x06006A4E RID: 27214 RVA: 0x005626F4 File Offset: 0x005616F4
		internal PdfSection(PdfDocumentBase A_0)
			: this(A_0, A_0.PageSettings)
		{
		}

		// Token: 0x06006A4F RID: 27215 RVA: 0x00562710 File Offset: 0x00561710
		internal PdfNewPage ᜃ()
		{
			PdfNewPage pdfNewPage;
			for (;;)
			{
				pdfNewPage = new PdfNewPage();
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (pdfNewPage.ᜄ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0082;
					case 1:
						goto IL_0080;
					case 2:
						pdfNewPage.ᜄ = this.Document.Pages.CrossTable;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_0080:
			IL_0082:
			this.ᜆ(pdfNewPage);
			return pdfNewPage;
		}

		// Token: 0x06006A50 RID: 27216 RVA: 0x005627A8 File Offset: 0x005617A8
		internal void ᜆ(PdfNewPage A_0)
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
			this.ᜀ(A_0, true);
		}

		// Token: 0x06006A51 RID: 27217 RVA: 0x005627EC File Offset: 0x005617EC
		internal void ᜀ(PdfNewPage A_0, bool A_1)
		{
			for (;;)
			{
				spr\u1736 spr_u = this.ᜁ(A_0);
				this.ᜀ.Add(A_0);
				this.ᜁ.ᜃ(spr_u);
				A_0.ᜀ(this);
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
							goto IL_0065;
						default:
							if (false)
							{
							}
							A_0.ᜂ();
							num = 2;
							continue;
						}
						break;
					case 1:
						this.ᜎ.Pages.ᜀ(this, A_0);
						num = 6;
						continue;
					case 2:
						goto IL_008B;
					case 3:
						if (A_1)
						{
							num = 1;
							continue;
						}
						goto IL_00EB;
					case 4:
						if (this.ᜉ)
						{
							goto IL_0065;
						}
						A_0.ᜁ();
						num = 5;
						continue;
					case 5:
						goto IL_008B;
					case 6:
						goto IL_00E9;
					}
					break;
					IL_0065:
					num = 0;
					continue;
					IL_008B:
					num = 3;
				}
			}
			IL_00E9:
			IL_00EB:
			if (true)
			{
			}
			this.ᜀ(A_0);
		}

		// Token: 0x06006A52 RID: 27218 RVA: 0x005628F4 File Offset: 0x005618F4
		internal void ᜀ(int A_0, PdfNewPage A_1)
		{
			for (;;)
			{
				if (true)
				{
				}
				spr\u1736 spr_u = this.ᜁ(A_1);
				this.ᜀ.Insert(A_0, A_1);
				this.ᜁ.ᜀ(A_0, spr_u);
				A_1.ᜀ(this);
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
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_009D;
						case 1:
							if (this.ᜉ)
							{
								num = 2;
								continue;
							}
							A_1.ᜁ();
							num = 0;
							continue;
						case 2:
							A_1.ᜂ();
							num = 3;
							continue;
						case 3:
							goto IL_00B0;
						}
						break;
					}
					break;
				}
				}
			}
			IL_009D:
			IL_00B0:
			this.ᜎ.Pages.ᜀ(this, A_1);
			this.ᜀ(A_1);
		}

		// Token: 0x06006A53 RID: 27219 RVA: 0x005629CC File Offset: 0x005619CC
		internal int ᜃ(PdfNewPage A_0)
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
			spr\u1736 spr_u = new spr\u1736(A_0);
			return this.ᜁ.ᜁ(spr_u);
		}

		// Token: 0x06006A54 RID: 27220 RVA: 0x00562A1C File Offset: 0x00561A1C
		internal int ᜀ(PdfPageBase A_0)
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
			spr\u1736 spr_u = new spr\u1736(A_0);
			return this.ᜁ.ᜁ(spr_u);
		}

		// Token: 0x06006A55 RID: 27221 RVA: 0x00562A6C File Offset: 0x00561A6C
		internal bool ᜂ(PdfNewPage A_0)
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
			int num = this.ᜃ(A_0);
			return 0 <= num;
		}

		// Token: 0x06006A56 RID: 27222 RVA: 0x00562AB8 File Offset: 0x00561AB8
		internal void ᜄ(PdfNewPage A_0)
		{
			int num = 12;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					throw new ArgumentNullException(PdfNamedAction.b("憎\ued8b\ue98d\uf58f", num));
				}
				break;
			}
			spr\u1736 spr_u = new spr\u1736(A_0);
			this.ᜁ.ᜂ(spr_u);
			this.ᜀ.Remove(A_0);
		}

		// Token: 0x06006A57 RID: 27223 RVA: 0x00562B38 File Offset: 0x00561B38
		internal void ᜁ(int A_0)
		{
			for (;;)
			{
				PdfNewPage pdfNewPage = this[A_0];
				this.ᜁ.ᜁ(A_0);
				this.ᜀ.RemoveAt(A_0);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						pdfNewPage.ᜀ(null);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 1:
						if (pdfNewPage != null)
						{
							num = 0;
							continue;
						}
						goto IL_0080;
					case 2:
						goto IL_007E;
					}
					break;
				}
			}
			IL_007E:
			IL_0080:
			if (true)
			{
			}
		}

		// Token: 0x06006A58 RID: 27224 RVA: 0x00562BD0 File Offset: 0x00561BD0
		internal void ᜇ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0050;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					return;
				case 3:
					goto IL_0050;
				}
				IL_0048:
				num = 3;
				continue;
				goto IL_0048;
				IL_0050:
				if (this.Count <= 0)
				{
					num = 2;
				}
				else
				{
					this.ᜁ(this.Count - 1);
					if (true)
					{
					}
					num = 0;
				}
			}
		}

		// Token: 0x06006A59 RID: 27225 RVA: 0x00562C60 File Offset: 0x00561C60
		public IEnumerator GetEnumerator()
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
			return new PdfSection.ᜀ(this);
		}

		/// <summary>
		/// Gets the wrapped element.
		/// </summary>
		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x06006A5A RID: 27226 RVA: 0x00562CA8 File Offset: 0x00561CA8
		spr\u23E2 sprℓ.Element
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
		}

		// Token: 0x06006A5B RID: 27227 RVA: 0x00562CEC File Offset: 0x00561CEC
		internal bool ᜀ(PdfNewDocument A_0, PdfNewPage A_1, bool A_2)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				PdfPageTemplateElement[] array4;
				for (;;)
				{
					PdfPageTemplateElement[] array3;
					switch (num2)
					{
					case 0:
						goto IL_009A;
					case 1:
					{
						PdfPageTemplateElement[] array;
						if (array.Length <= 0)
						{
							num2 = 5;
							continue;
						}
						goto IL_00EA;
					}
					case 2:
					{
						PdfPageTemplateElement[] array2;
						if (array2.Length <= 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_00EA;
					}
					case 3:
						goto IL_00F6;
					case 4:
						num2 = 0;
						continue;
					case 5:
						num2 = 9;
						continue;
					case 6:
						goto IL_00E5;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_009A;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 8:
						goto IL_0065;
					case 9:
						goto IL_011C;
					case 11:
					{
						if (A_1 == null)
						{
							num2 = 6;
							continue;
						}
						if (true)
						{
						}
						PdfPageTemplateElement[] array2 = this.ᜀ(A_0, A_1, true, A_2);
						array3 = this.ᜀ(A_0, A_1, false, A_2);
						PdfPageTemplateElement[] array = this.ᜀ(A_1, true, A_2);
						array4 = this.ᜀ(A_1, false, A_2);
						num2 = 2;
						continue;
					}
					}
					if (A_0 == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 11;
					continue;
					IL_009A:
					if (array3.Length <= 0)
					{
						num2 = 7;
						continue;
					}
					IL_00EA:
					num2 = 3;
				}
				IL_0065:
				throw new ArgumentNullException(PdfNamedAction.b("\ueb8eﺐ\uf092\ue094殺ﲘ\uf59a\ue99c", num));
				IL_00E5:
				throw new ArgumentNullException(PdfNamedAction.b("ﾎ\uf090\uf492\uf094", num));
				IL_00F6:
				return true;
				IL_011C:
				return array4.Length > 0;
			}
			}
		}

		// Token: 0x06006A5C RID: 27228 RVA: 0x00562E8C File Offset: 0x00561E8C
		internal void ᜀ(PdfNewPage A_0, PdfPageLayer A_1, PdfNewDocument A_2, bool A_3)
		{
			int num = 1;
			PdfPageTemplateElement[] array;
			PdfPageTemplateElement[] array2;
			PdfPageTemplateElement[] array3;
			PdfPageTemplateElement[] array4;
			for (;;)
			{
				IL_0009:
				switch (0)
				{
				default:
				{
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_3)
							{
								num2 = 2;
								continue;
							}
							goto IL_0139;
						case 1:
							goto IL_0137;
						case 2:
							goto IL_00CA;
						case 4:
							if (A_2 == null)
							{
								num2 = 1;
								continue;
							}
							array = this.ᜀ(A_2, A_0, true, A_3);
							array2 = this.ᜀ(A_2, A_0, false, A_3);
							array3 = this.ᜀ(A_0, true, A_3);
							array4 = this.ᜀ(A_0, false, A_3);
							num2 = 0;
							continue;
						case 5:
							goto IL_007E;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0009;
						default:
							if (false)
							{
							}
							if (A_1 == null)
							{
								num2 = 5;
							}
							else
							{
								num2 = 4;
							}
							break;
						}
					}
					break;
				}
				}
			}
			IL_007E:
			throw new ArgumentNullException(PdfNamedAction.b("\u137e\ue080廒\ue084\uf586", num));
			IL_00CA:
			this.ᜀ(A_1, A_2, array3);
			this.ᜀ(A_1, A_2, array4);
			this.ᜀ(A_1, A_2, array);
			this.ᜀ(A_1, A_2, array2);
			return;
			IL_0137:
			throw new ArgumentNullException(PdfNamedAction.b("᭾\uee80\ue082\uf084\uea86\uec88\ue58a歷", num));
			IL_0139:
			this.ᜀ(A_1, A_2, array);
			this.ᜀ(A_1, A_2, array2);
			this.ᜀ(A_1, A_2, array3);
			this.ᜀ(A_1, A_2, array4);
		}

		// Token: 0x06006A5D RID: 27229 RVA: 0x00562FF8 File Offset: 0x00561FF8
		internal RectangleF ᜀ(PdfPageBase A_0, bool A_1)
		{
			int num = 9;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0218:
				if (!A_1)
				{
					num2 = 6;
				}
				else
				{
					num2 = 2;
				}
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				switch (0)
				{
				default:
					num2 = 12;
					break;
				}
				break;
			}
			for (;;)
			{
				float num3;
				float num4;
				RectangleF rectangleF;
				SizeF sizeF;
				switch (num2)
				{
				case 0:
					if (!A_1)
					{
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				case 1:
				{
					PdfDocumentBase pdfDocumentBase = this.Parent.Document;
					num2 = 18;
					continue;
				}
				case 2:
					num3 = this.PageSettings.Margins.Top;
					goto IL_022C;
				case 3:
					num2 = 8;
					continue;
				case 4:
					num4 = this.PageSettings.Margins.Left;
					goto IL_020B;
				case 5:
					return rectangleF;
				case 6:
					num2 = 16;
					continue;
				case 7:
					return rectangleF;
				case 8:
					num4 = 0f;
					goto IL_020B;
				case 9:
					sizeF = this.PageSettings.Size;
					goto IL_0113;
				case 10:
					goto IL_0218;
				case 11:
					goto IL_00AC;
				case 13:
					if (!A_1)
					{
						num2 = 19;
						continue;
					}
					num2 = 17;
					continue;
				case 14:
					if (this.Parent != null)
					{
						num2 = 1;
						continue;
					}
					num2 = 13;
					continue;
				case 15:
					goto IL_0165;
				case 16:
					num3 = 0f;
					goto IL_022C;
				case 17:
					sizeF = this.PageSettings.ᜁ();
					goto IL_0113;
				case 18:
				{
					PdfDocumentBase pdfDocumentBase;
					if (pdfDocumentBase == null)
					{
						num2 = 15;
						continue;
					}
					rectangleF = this.ᜂ(pdfDocumentBase, A_0, A_1);
					num2 = 5;
					continue;
				}
				case 19:
					num2 = 9;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 14;
				continue;
				IL_0113:
				SizeF sizeF2 = sizeF;
				num2 = 0;
				continue;
				IL_020B:
				float num5 = num4;
				num2 = 10;
				continue;
				IL_022C:
				float num6 = num3;
				PointF pointF = new PointF(num5, num6);
				rectangleF = new RectangleF(pointF, sizeF2);
				num2 = 7;
			}
			IL_00AC:
			throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue888\uec8a\ue88c", num));
			IL_0165:
			throw new PdfDocumentException(PdfNamedAction.b("펆\ue188\uee8a권ﲎ\uf490\uf092\ue194ﺖ\uf698\uf59a붜\uf19e쒠욢솤螦\udda8쒪趬캮햰ힲ킴펶馸쾺튼龾ꋀ곂꧄ꯆ곈\ua8ca만ꛎ뻐뷒ﯔ", num));
		}

		// Token: 0x06006A5E RID: 27230 RVA: 0x00563274 File Offset: 0x00562274
		internal RectangleF ᜂ(PdfDocumentBase A_0, PdfPageBase A_1, bool A_2)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				RectangleF empty;
				for (;;)
				{
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_1 == null)
							{
								num2 = 3;
								continue;
							}
							empty = RectangleF.Empty;
							num2 = 2;
							continue;
						case 2:
							goto IL_00CA;
						case 3:
							goto IL_0074;
						case 4:
							goto IL_0049;
						}
						if (A_0 == null)
						{
							num2 = 4;
						}
						else
						{
							num2 = 0;
						}
					}
					IL_0074:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_008A;
					}
				}
				IL_0049:
				throw new ArgumentNullException(PdfNamedAction.b("\ue47f\ued81\ue783\uf385\ue587\uef89\ue28b揄", num));
				IL_008A:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf07f\ue381\ue383\ue385", num));
				IL_00CA:
				empty.Size = (A_2 ? this.PageSettings.Size : this.PageSettings.ᜁ());
				float num3 = this.ᜀ(A_0, A_1, A_2);
				float num4 = this.ᜃ(A_0, A_1, A_2);
				float num5 = this.ᜄ(A_0, A_1, A_2);
				float num6 = this.ᜁ(A_0, A_1, A_2);
				empty.X += num3;
				empty.Y += num4;
				empty.Width -= num3 + num5;
				empty.Height -= num4 + num6;
				return empty;
			}
			}
		}

		// Token: 0x06006A5F RID: 27231 RVA: 0x005633DC File Offset: 0x005623DC
		internal float ᜀ(PdfDocumentBase A_0, PdfPageBase A_1, bool A_2)
		{
			int num = 18;
			int num2 = 1;
			float num6;
			float num7;
			float num8;
			for (;;)
			{
				float num3;
				float num4;
				float num5;
				switch (num2)
				{
				case 0:
					num2 = 10;
					continue;
				case 2:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 13;
					continue;
				case 3:
					if (A_0.Template.ᜃ(A_1) == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					num3 = A_0.Template.ᜃ(A_1).Width;
					goto IL_008B;
				case 5:
					goto IL_0133;
				case 6:
					num4 = this.Template.ᜃ(A_1).Width;
					goto IL_01CF;
				case 7:
					num2 = 12;
					continue;
				case 8:
					if (this.Template.ᜃ(A_1) == null)
					{
						num2 = 16;
						continue;
					}
					num2 = 6;
					continue;
				case 9:
					goto IL_0097;
				case 10:
					num5 = 0f;
					goto IL_00F3;
				case 11:
					goto IL_006B;
				case 12:
					num3 = 0f;
					goto IL_008B;
				case 13:
					if (!A_2)
					{
						num2 = 0;
						continue;
					}
					num2 = 14;
					continue;
				case 14:
					num5 = this.PageSettings.Margins.Left;
					goto IL_00F3;
				case 15:
					num4 = 0f;
					goto IL_01CF;
				case 16:
					num2 = 15;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 11;
					continue;
				}
				num2 = 2;
				continue;
				IL_008B:
				num6 = num3;
				num2 = 9;
				continue;
				IL_00F3:
				num7 = num5;
				num2 = 8;
				continue;
				IL_01CF:
				num8 = num4;
				num2 = 3;
			}
			IL_006B:
			throw new ArgumentNullException(PdfNamedAction.b("\uf48f\ufd91\uf793\ue395\uf597ﾙ\uf29b\uea9d", num));
			IL_0097:
			num7 += (this.Template.ApplyDocumentLeftTemplate ? Math.Max(num8, num6) : num8);
			return num7;
			IL_0133:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006B;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue08f\uf391\uf393\uf395", num));
			}
		}

		// Token: 0x06006A60 RID: 27232 RVA: 0x00563608 File Offset: 0x00562608
		internal float ᜃ(PdfDocumentBase A_0, PdfPageBase A_1, bool A_2)
		{
			int num = 19;
			int num2 = 14;
			float num6;
			float num7;
			float num8;
			for (;;)
			{
				float num3;
				float num4;
				float num5;
				switch (num2)
				{
				case 0:
					num3 = this.PageSettings.Margins.Top;
					goto IL_00EB;
				case 1:
					goto IL_0097;
				case 2:
					if (!A_2)
					{
						num2 = 10;
						continue;
					}
					num2 = 0;
					continue;
				case 3:
					num4 = 0f;
					goto IL_008B;
				case 4:
					num2 = 6;
					continue;
				case 5:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 2;
					continue;
				case 6:
					num5 = 0f;
					goto IL_01CF;
				case 7:
					goto IL_0133;
				case 8:
					num3 = 0f;
					goto IL_00EB;
				case 9:
					goto IL_006B;
				case 10:
					num2 = 8;
					continue;
				case 11:
					num4 = A_0.Template.ᜁ(A_1).Height;
					goto IL_008B;
				case 12:
					num2 = 3;
					continue;
				case 13:
					if (this.Template.ᜁ(A_1) == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 15;
					continue;
				case 15:
					num5 = this.Template.ᜁ(A_1).Height;
					goto IL_01CF;
				case 16:
					if (A_0.Template.ᜁ(A_1) == null)
					{
						num2 = 12;
						continue;
					}
					num2 = 11;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 9;
					continue;
				}
				if (true)
				{
				}
				num2 = 5;
				continue;
				IL_008B:
				num6 = num4;
				num2 = 1;
				continue;
				IL_00EB:
				num7 = num3;
				num2 = 13;
				continue;
				IL_01CF:
				num8 = num5;
				num2 = 16;
			}
			IL_006B:
			throw new ArgumentNullException(PdfNamedAction.b("\uf590ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e", num));
			IL_0097:
			num7 += (this.Template.ApplyDocumentTopTemplate ? Math.Max(num8, num6) : num8);
			return num7;
			IL_0133:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006B;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\ue190\uf292\uf294\uf296", num));
			}
		}

		// Token: 0x06006A61 RID: 27233 RVA: 0x00563834 File Offset: 0x00562834
		internal float ᜄ(PdfDocumentBase A_0, PdfPageBase A_1, bool A_2)
		{
			int num = 4;
			int num2 = 15;
			float num6;
			float num7;
			float num8;
			for (;;)
			{
				float num3;
				float num4;
				float num5;
				switch (num2)
				{
				case 0:
					goto IL_006B;
				case 1:
					num3 = 0f;
					goto IL_00EB;
				case 2:
					num2 = 9;
					continue;
				case 3:
					if (this.Template.ᜄ(A_1) == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					num4 = this.Template.ᜄ(A_1).Width;
					goto IL_01CF;
				case 5:
					if (A_0.Template.ᜄ(A_1) == null)
					{
						num2 = 2;
						continue;
					}
					num2 = 16;
					continue;
				case 6:
					if (!A_2)
					{
						num2 = 12;
						continue;
					}
					num2 = 8;
					continue;
				case 7:
					num2 = 11;
					continue;
				case 8:
					num3 = this.PageSettings.Margins.Right;
					goto IL_00EB;
				case 9:
					num5 = 0f;
					goto IL_008B;
				case 10:
					if (A_1 == null)
					{
						num2 = 13;
						continue;
					}
					num2 = 6;
					continue;
				case 11:
					num4 = 0f;
					goto IL_01CF;
				case 12:
					num2 = 1;
					continue;
				case 13:
					goto IL_012B;
				case 14:
					goto IL_0097;
				case 16:
					num5 = A_0.Template.ᜄ(A_1).Width;
					goto IL_008B;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 10;
				continue;
				IL_008B:
				num6 = num5;
				num2 = 14;
				continue;
				IL_00EB:
				num7 = num3;
				num2 = 3;
				continue;
				IL_01CF:
				num8 = num4;
				num2 = 5;
			}
			IL_006B:
			throw new ArgumentNullException(PdfNamedAction.b("\ue681\ueb83\ue585ﶇ\ue789\ue98b\ue08d\ue48f", num));
			IL_0097:
			num7 += (this.Template.ApplyDocumentRightTemplate ? Math.Max(num8, num6) : num8);
			return num7;
			IL_012B:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006B;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf281\ue583\ue185\ued87", num));
			}
		}

		// Token: 0x06006A62 RID: 27234 RVA: 0x00563A60 File Offset: 0x00562A60
		internal float ᜁ(PdfDocumentBase A_0, PdfPageBase A_1, bool A_2)
		{
			int num = 11;
			int num2 = 13;
			float num6;
			float num7;
			float num8;
			for (;;)
			{
				float num3;
				float num4;
				float num5;
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					num3 = 0f;
					goto IL_008B;
				case 2:
					goto IL_009F;
				case 3:
					num2 = 9;
					continue;
				case 4:
					if (A_0.Template.ᜂ(A_1) == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 11;
					continue;
				case 5:
					goto IL_0133;
				case 6:
					num4 = 0f;
					goto IL_01CF;
				case 7:
					num5 = this.PageSettings.Margins.Bottom;
					goto IL_00F3;
				case 8:
					num2 = 6;
					continue;
				case 9:
					num5 = 0f;
					goto IL_00F3;
				case 10:
					if (this.Template.ᜂ(A_1) == null)
					{
						num2 = 8;
						continue;
					}
					num2 = 12;
					continue;
				case 11:
					num3 = A_0.Template.ᜂ(A_1).Height;
					goto IL_008B;
				case 12:
					num4 = this.Template.ᜂ(A_1).Height;
					goto IL_01CF;
				case 14:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 16;
					continue;
				case 15:
					goto IL_006B;
				case 16:
					if (!A_2)
					{
						num2 = 3;
						continue;
					}
					num2 = 7;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 15;
					continue;
				}
				num2 = 14;
				continue;
				IL_008B:
				num6 = num3;
				if (true)
				{
				}
				num2 = 2;
				continue;
				IL_00F3:
				num7 = num5;
				num2 = 10;
				continue;
				IL_01CF:
				num8 = num4;
				num2 = 4;
			}
			IL_006B:
			throw new ArgumentNullException(PdfNamedAction.b("\ued88\ue48a\uee8c搜ﲐ\uf692ﮔ\ue396", num));
			IL_009F:
			num7 += (this.Template.ApplyDocumentBottomTemplate ? Math.Max(num8, num6) : num8);
			return num7;
			IL_0133:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_006B;
			default:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("麗\uea8a\uea8c\uea8e", num));
			}
		}

		// Token: 0x06006A63 RID: 27235 RVA: 0x00563C8C File Offset: 0x00562C8C
		internal PointF ᜀ(PdfNewPage A_0, PointF A_1)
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
			RectangleF rectangleF = this.ᜀ(A_0, true);
			A_1.X += rectangleF.Left;
			A_1.Y = this.PageSettings.Height - (rectangleF.Top + A_1.Y);
			return A_1;
		}

		// Token: 0x06006A64 RID: 27236 RVA: 0x00563D08 File Offset: 0x00562D08
		private void ᜀ(PdfPageLayer A_0, PdfNewDocument A_1, PdfPageTemplateElement[] A_2)
		{
			int num = 19;
			if (true)
			{
			}
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00A4;
				case 1:
					return;
				case 2:
					num2 = 4;
					continue;
				case 4:
					if (A_2.Length > 0)
					{
						num2 = 8;
						continue;
					}
					return;
				case 5:
					goto IL_009F;
				case 6:
					goto IL_005C;
				case 7:
					goto IL_00A4;
				case 8:
				{
					int num3 = 0;
					int num4 = A_2.Length;
					num2 = 7;
					continue;
				}
				case 9:
					goto IL_0091;
				case 10:
					if (A_2 != null)
					{
						num2 = 2;
						continue;
					}
					return;
				case 11:
				{
					int num3;
					int num4;
					if (num3 >= num4)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0091;
					default:
					{
						if (false)
						{
						}
						PdfPageTemplateElement pdfPageTemplateElement = A_2[num3];
						pdfPageTemplateElement.ᜀ(A_0, A_1);
						num3++;
						num2 = 0;
						continue;
					}
					}
					break;
				}
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 9;
				continue;
				IL_0091:
				if (A_1 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 10;
				continue;
				IL_00A4:
				num2 = 11;
			}
			IL_005C:
			throw new ArgumentNullException(PdfNamedAction.b("\ufd90\uf292\uec94\uf296\ueb98", num));
			IL_009F:
			throw new ArgumentNullException(PdfNamedAction.b("\uf590ﲒ\uf694\ue296\uf498ﺚ\uf39c\ueb9e", num));
		}

		// Token: 0x06006A65 RID: 27237 RVA: 0x00563E64 File Offset: 0x00562E64
		private SizeF ᜀ(PdfHtmlLayoutFormat A_0, SizeF A_1)
		{
			switch (0)
			{
			default:
			{
				SizeF sizeF2;
				SizeF empty;
				for (;;)
				{
					IL_011E:
					SizeF size = this.PageSettings.Size;
					SizeF sizeF = new SizeF(size);
					int num = 28;
					for (;;)
					{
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
							Clip trimPage;
							Clip fitToHtml;
							switch (num)
							{
							case 0:
								sizeF2 = new SizeF(empty);
								num = 24;
								continue;
							case 1:
								num = 13;
								continue;
							case 2:
								empty = new SizeF(sizeF);
								num = 22;
								continue;
							case 3:
								if (A_0.FitToPage != Clip.Width)
								{
									num = 27;
									continue;
								}
								goto IL_0186;
							case 4:
								empty = new SizeF(sizeF);
								empty.Width = A_1.Width;
								num = 21;
								continue;
							case 5:
								if (A_1.Height > sizeF.Height)
								{
									num = 49;
									continue;
								}
								goto IL_0186;
							case 6:
								empty = new SizeF(sizeF);
								num = 35;
								continue;
							case 7:
								if (A_0.FitToPage != Clip.Height)
								{
									num = 45;
									continue;
								}
								goto IL_0186;
							case 8:
								if (A_0.FitToPage != Clip.Both)
								{
									num = 46;
									continue;
								}
								goto IL_0186;
							case 9:
								switch (trimPage)
								{
								case Clip.Width:
									num = 44;
									continue;
								case Clip.Height:
									num = 57;
									continue;
								case (Clip)3:
									goto IL_06B9;
								case Clip.Both:
									num = 25;
									continue;
								default:
									num = 47;
									continue;
								}
								break;
							case 10:
								if (A_0.FitToPage != Clip.Width)
								{
									num = 1;
									continue;
								}
								goto IL_0480;
							case 11:
								empty = new SizeF(sizeF);
								empty.Width = A_1.Width;
								num = 40;
								continue;
							case 12:
								num = 42;
								continue;
							case 13:
								if (A_1.Width > sizeF.Width)
								{
									num = 11;
									continue;
								}
								goto IL_0480;
							case 14:
								if (A_0.FitToPage != Clip.Both)
								{
									num = 39;
									continue;
								}
								goto IL_0186;
							case 15:
								goto IL_0186;
							case 16:
								num = 18;
								continue;
							case 17:
								empty = new SizeF(sizeF);
								empty.Width = A_1.Width;
								num = 33;
								continue;
							case 18:
								if (A_1.Width > sizeF.Width)
								{
									num = 4;
									continue;
								}
								goto IL_0186;
							case 19:
								goto IL_0750;
							case 20:
								goto IL_06B9;
							case 21:
								goto IL_0186;
							case 22:
								goto IL_02FC;
							case 23:
								if (A_0.FitToPage != Clip.Height)
								{
									num = 53;
									continue;
								}
								goto IL_0186;
							case 24:
								if (this.PageSettings.Margins != null)
								{
									num = 26;
									continue;
								}
								goto IL_0323;
							case 25:
								if (sizeF.Width - A_1.Width >= 1f)
								{
									num = 17;
									continue;
								}
								goto IL_0562;
							case 26:
								goto IL_02AF;
							case 27:
								num = 32;
								continue;
							case 28:
								if (this.PageSettings.Margins != null)
								{
									num = 30;
									continue;
								}
								goto IL_0628;
							case 29:
								goto IL_0628;
							case 30:
							{
								PdfMargins margins = this.PageSettings.Margins;
								sizeF.Width = sizeF.Width - margins.Left - margins.Right;
								sizeF.Height = sizeF.Height - margins.Top - margins.Bottom;
								num = 29;
								continue;
							}
							case 31:
								goto IL_0186;
							case 32:
								if (A_0.FitToPage != Clip.Both)
								{
									num = 16;
									continue;
								}
								goto IL_0186;
							case 33:
								goto IL_0562;
							case 34:
								num = 56;
								continue;
							case 35:
								goto IL_02B4;
							case 36:
								goto IL_06B9;
							case 37:
								switch (fitToHtml)
								{
								case Clip.Width:
									num = 3;
									continue;
								case Clip.Height:
									num = 7;
									continue;
								case (Clip)3:
									goto IL_0186;
								case Clip.Both:
									num = 14;
									continue;
								default:
									num = 50;
									continue;
								}
								break;
							case 38:
								goto IL_06B9;
							case 39:
								num = 10;
								continue;
							case 40:
								goto IL_0480;
							case 41:
								empty = new SizeF(sizeF);
								empty.Height = A_1.Height;
								num = 36;
								continue;
							case 42:
								if (empty.IsEmpty)
								{
									num = 2;
									continue;
								}
								goto IL_02FC;
							case 43:
								empty = new SizeF(sizeF);
								empty.Width = A_1.Width;
								num = 38;
								continue;
							case 44:
								if (sizeF.Width - A_1.Width >= 1f)
								{
									num = 43;
									continue;
								}
								goto IL_06B9;
							case 45:
								num = 8;
								continue;
							case 46:
								num = 5;
								continue;
							case 47:
								num = 52;
								continue;
							case 48:
								if (A_1.Height > sizeF.Height)
								{
									num = 34;
									continue;
								}
								goto IL_0186;
							case 49:
								empty = new SizeF(sizeF);
								empty.Height = A_1.Height;
								num = 31;
								continue;
							case 50:
								num = 51;
								continue;
							case 51:
								goto IL_0186;
							case 52:
								goto IL_06B9;
							case 53:
								num = 48;
								continue;
							case 54:
								if (sizeF.Height - A_1.Height >= 1f)
								{
									num = 12;
									continue;
								}
								goto IL_06B9;
							case 55:
								if (!empty.IsEmpty)
								{
									num = 0;
									continue;
								}
								return sizeF;
							case 56:
								if (empty.IsEmpty)
								{
									num = 6;
									continue;
								}
								goto IL_02B4;
							case 57:
								if (sizeF.Height - A_1.Height >= 1f)
								{
									num = 41;
									continue;
								}
								goto IL_06B9;
							}
							goto IL_011E;
							IL_0186:
							trimPage = A_0.TrimPage;
							num = 9;
							continue;
							IL_02B4:
							empty.Height = A_1.Height;
							num = 15;
							continue;
							IL_02FC:
							empty.Height = A_1.Height;
							if (true)
							{
							}
							num = 20;
							continue;
							IL_0480:
							num = 23;
							continue;
							IL_0562:
							num = 54;
							continue;
							IL_0628:
							empty = SizeF.Empty;
							fitToHtml = A_0.FitToHtml;
							num = 37;
							continue;
							IL_06B9:
							num = 55;
							continue;
						}
						}
						IL_02AF:
						PdfMargins margins2 = this.PageSettings.Margins;
						sizeF2.Width = sizeF2.Width + margins2.Left + margins2.Right;
						sizeF2.Height = sizeF2.Height + margins2.Top + margins2.Bottom;
						num = 19;
					}
				}
				IL_0323:
				this.PageSettings.Width = sizeF2.Width;
				this.PageSettings.Height = sizeF2.Height;
				return empty;
				IL_0750:
				goto IL_0323;
			}
			}
		}

		/// <summary>
		/// Draws HTML to PDF
		/// </summary>
		/// <param name="url">Url address</param>
		/// <param name="enableJavaScript">Enable javascrpit</param>
		/// <param name="enableHyperlinks">Enable hyperlink</param>
		/// <param name="layoutFormat">Layouts html view format</param>
		// Token: 0x06006A66 RID: 27238 RVA: 0x00564610 File Offset: 0x00563610
		public PdfLayoutHTMLResult LoadFromHTML(string url, bool enableJavaScript, bool enableHyperlinks, PdfHtmlLayoutFormat layoutFormat)
		{
			int num = 16;
			switch (0)
			{
			default:
				for (;;)
				{
					SizeF size = this.PageSettings.Size;
					SizeF sizeF = new SizeF(size);
					int num2 = 3;
					for (;;)
					{
						HtmlConverter htmlConverter;
						float num6;
						float num8;
						switch (num2)
						{
						case 0:
							goto IL_07D0;
						case 1:
							goto IL_0824;
						case 2:
							if (true)
							{
							}
							try
							{
								for (;;)
								{
									htmlConverter.EnableJavaScript = enableJavaScript;
									htmlConverter.EnableHyperlinks = enableHyperlinks;
									htmlConverter.LoadHtmlTimeout = layoutFormat.LoadHtmlTimeout;
									AspectRatio aspectRatio = AspectRatio.None;
									num2 = 13;
									for (;;)
									{
										int num3;
										int num4;
										HtmlToPdfResult htmlToPdfResult;
										int num5;
										int num7;
										switch (num2)
										{
										case 0:
											goto IL_015E;
										case 1:
											goto IL_078B;
										case 2:
											goto IL_01AB;
										case 3:
											goto IL_064B;
										case 4:
											goto IL_0163;
										case 5:
											if (layoutFormat.Layout == PdfLayoutType.Paginate)
											{
												num2 = 21;
												continue;
											}
											goto IL_077F;
										case 6:
											goto IL_01AB;
										case 7:
											goto IL_01AB;
										case 8:
											if (layoutFormat.FitToHtml == Clip.Height)
											{
												num2 = 11;
												continue;
											}
											num2 = 27;
											continue;
										case 9:
											num2 = 18;
											continue;
										case 10:
											goto IL_0305;
										case 11:
											goto IL_05EA;
										case 12:
										{
											if (layoutFormat.TrimPage == Clip.Both)
											{
												num2 = 17;
												continue;
											}
											num3 = 0;
											num4 = 0;
											Clip fitToPage = layoutFormat.FitToPage;
											num2 = 15;
											continue;
										}
										case 13:
											if (layoutFormat.Layout == PdfLayoutType.OnePage)
											{
												num2 = 26;
												continue;
											}
											num2 = 5;
											continue;
										case 14:
											if (layoutFormat.FitToPage == Clip.Height)
											{
												num2 = 23;
												continue;
											}
											num2 = 22;
											continue;
										case 15:
										{
											Clip fitToPage;
											if (fitToPage == Clip.Width)
											{
												num2 = 25;
												continue;
											}
											goto IL_0163;
										}
										case 16:
											if (layoutFormat.TrimPage == Clip.Height)
											{
												num2 = 0;
												continue;
											}
											num2 = 12;
											continue;
										case 17:
											goto IL_02DB;
										case 18:
											goto IL_01AB;
										case 19:
											goto IL_01C8;
										case 20:
											try
											{
												num2 = 1;
												PdfLayoutHTMLResult pdfLayoutHTMLResult;
												for (;;)
												{
													switch (num2)
													{
													case 0:
														goto IL_0692;
													case 2:
														pdfLayoutHTMLResult = null;
														num2 = 0;
														continue;
													case 3:
														goto IL_073A;
													}
													if (htmlToPdfResult.RenderedImage == null)
													{
														num2 = 2;
													}
													else
													{
														SizeF physicalDimension = new PdfMetafile(htmlToPdfResult.RenderedImage as Metafile)
														{
															Quality = 100L
														}.PhysicalDimension;
														this.ᜀ(layoutFormat, physicalDimension);
														PdfPageBase pdfPageBase = this.Pages.Add();
														PdfLayoutResult pdfLayoutResult = htmlToPdfResult.Render(pdfPageBase, new PdfMetafileLayoutFormat
														{
															Break = PdfLayoutBreakType.FitPage,
															Layout = PdfLayoutType.Paginate,
															SplitTextLines = false,
															SplitImages = false
														});
														RectangleF rectangleF = new RectangleF(PointF.Empty, physicalDimension);
														pdfLayoutHTMLResult = new PdfLayoutHTMLResult(pdfLayoutResult.Page, pdfLayoutResult.Bounds, rectangleF);
														num2 = 3;
													}
												}
												IL_0692:
												IL_073A:
												return pdfLayoutHTMLResult;
											}
											finally
											{
												num2 = 2;
												for (;;)
												{
													switch (num2)
													{
													case 0:
														goto IL_077C;
													case 1:
														((IDisposable)htmlToPdfResult).Dispose();
														num2 = 0;
														continue;
													}
													if (htmlToPdfResult == null)
													{
														break;
													}
													num2 = 1;
												}
												IL_077C:;
											}
											goto IL_077F;
										case 21:
											num2 = 14;
											continue;
										case 22:
											if (layoutFormat.FitToPage == Clip.Both)
											{
												num2 = 10;
												continue;
											}
											num2 = 8;
											continue;
										case 23:
											goto IL_032C;
										case 24:
										{
											Clip fitToPage2;
											switch (fitToPage2)
											{
											case Clip.Width:
												aspectRatio = AspectRatio.KeepWidth;
												num5 = (int)num6;
												num2 = 6;
												continue;
											case Clip.Height:
												aspectRatio = AspectRatio.KeepHeight;
												num7 = (int)num8;
												num2 = 2;
												continue;
											case (Clip)3:
												goto IL_01AB;
											case Clip.Both:
												aspectRatio = AspectRatio.FitPageSize;
												num5 = (int)num6;
												num7 = (int)num8;
												num2 = 7;
												continue;
											default:
												num2 = 9;
												continue;
											}
											break;
										}
										case 25:
											aspectRatio = AspectRatio.KeepWidth;
											num3 = (int)num6;
											num2 = 4;
											continue;
										case 26:
										{
											num5 = 0;
											num7 = 0;
											Clip fitToPage2 = layoutFormat.FitToPage;
											num2 = 24;
											continue;
										}
										case 27:
											if (layoutFormat.FitToHtml == Clip.Both)
											{
												num2 = 3;
												continue;
											}
											num2 = 16;
											continue;
										}
										break;
										IL_0163:
										htmlToPdfResult = htmlConverter.Convert(url, ImageType.Metafile, num3, num4, aspectRatio);
										num2 = 20;
										continue;
										IL_01AB:
										HtmlToPdfResult htmlToPdfResult2 = htmlConverter.Convert(url, ImageType.Metafile, num5, num7, aspectRatio);
										num2 = 19;
										continue;
										IL_077F:
										num2 = 1;
									}
								}
								IL_015E:
								string text = PdfNamedAction.b("\ud98d\uf88f\uf791望뚕\uf497ﮙ\ue59b\uf19d햟횡\ue2a3즥\udaa7잩춫\udaad麯ﺱ햳쾵ힷ쾹좻麽\ua9bf뇁\ue4c3雅곇곉胋꿍ꧏ뷑ꇓꋕ賗ꏙ곛믝컟닡藣臥臧蓩跫髭闯\udef1퓳髵駷菹鏻诽瓿䐁欃琅攇欉砋\u200d䐏怑紓笕䠗笙笛笝\u001f䄡䬣匥䐧丩ఫ䀭弯䘱ᐳ吵崷ᨹ缻刽⤿㉁橃ๅⵇ⍉⭋♍\u244f籑", num);
								throw new ArgumentException(text, PdfNamedAction.b("\ue28d\uf18f\ueb91ﮓ\ue395\uec97\udc99\uf39b\uec9d춟쎡킣", num));
								IL_01C8:
								try
								{
									num2 = 6;
									PdfLayoutHTMLResult pdfLayoutHTMLResult;
									for (;;)
									{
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
											SizeF sizeF3;
											switch (num2)
											{
											case 0:
												goto IL_055D;
											case 1:
											{
												SizeF sizeF2;
												if (sizeF2.Width < sizeF3.Width)
												{
													num2 = 5;
													continue;
												}
												goto IL_0429;
											}
											case 2:
												goto IL_0512;
											case 3:
												goto IL_0536;
											case 4:
											{
												SizeF sizeF2;
												sizeF3.Height = sizeF2.Height;
												num2 = 3;
												continue;
											}
											case 5:
											{
												SizeF sizeF2;
												sizeF3.Width = sizeF2.Width;
												num2 = 7;
												continue;
											}
											case 7:
												goto IL_0429;
											case 8:
												pdfLayoutHTMLResult = null;
												num2 = 2;
												continue;
											case 9:
											{
												SizeF sizeF2;
												if (sizeF2.Height < sizeF3.Height)
												{
													num2 = 4;
													continue;
												}
												goto IL_0536;
											}
											}
											goto IL_0412;
											IL_0429:
											num2 = 9;
											continue;
											IL_0536:
											RectangleF rectangleF2 = new RectangleF(PointF.Empty, sizeF3);
											PdfPageBase pdfPageBase2;
											RectangleF rectangleF3;
											pdfLayoutHTMLResult = new PdfLayoutHTMLResult(pdfPageBase2, rectangleF2, rectangleF3);
											num2 = 0;
											continue;
											IL_0412:
											HtmlToPdfResult htmlToPdfResult2;
											if (htmlToPdfResult2.RenderedImage != null)
											{
												PdfMetafile pdfMetafile = new PdfMetafile(htmlToPdfResult2.RenderedImage as Metafile);
												pdfMetafile.Quality = 100L;
												SizeF physicalDimension2 = pdfMetafile.PhysicalDimension;
												SizeF sizeF2 = this.ᜀ(layoutFormat, physicalDimension2);
												pdfPageBase2 = this.Pages.Add();
												pdfMetafile.Draw(pdfPageBase2.Canvas);
												rectangleF3 = new RectangleF(PointF.Empty, physicalDimension2);
												sizeF3 = new SizeF(physicalDimension2);
												num2 = 1;
												continue;
											}
											break;
										}
										}
										num2 = 8;
									}
									IL_0512:
									IL_055D:
									return pdfLayoutHTMLResult;
								}
								finally
								{
									num2 = 1;
									for (;;)
									{
										HtmlToPdfResult htmlToPdfResult2;
										switch (num2)
										{
										case 0:
											goto IL_059F;
										case 2:
											((IDisposable)htmlToPdfResult2).Dispose();
											num2 = 0;
											continue;
										}
										if (htmlToPdfResult2 == null)
										{
											break;
										}
										num2 = 2;
									}
									IL_059F:;
								}
								goto IL_05A2;
								IL_02DB:
								string text2 = PdfNamedAction.b("\ud98d\uf88f\uf791望뚕\uf497ﮙ\ue59b\uf19d햟횡\ue2a3즥\udaa7잩춫\udaad麯ﺱ햳쾵ힷ쾹좻麽\ua9bf뇁\ue4c3雅곇곉胋꿍ꧏ뷑ꇓꋕ賗ꏙ곛믝컟닡藣臥臧蓩跫髭闯\udef1퓳髵駷菹鏻诽瓿䐁欃琅攇欉砋\u200d䐏怑紓笕䠗笙笛笝\u001f䄡䬣匥䐧丩ఫ䀭弯䘱ᐳ吵崷ᨹ缻刽⤿㉁橃х❇㹉\u244b恍", num);
								throw new ArgumentException(text2, PdfNamedAction.b("\ue28d\uf18f\ueb91ﮓ\ue395\uec97\udc99\uf39b\uec9d춟쎡킣", num));
								IL_0305:
								goto IL_05A2;
								IL_032C:
								string text3 = PdfNamedAction.b("\ud98d\uf88f\uf791望뚕\uf497ﮙ\ue59b\uf19d햟횡\ue2a3즥\udaa7잩춫\udaad麯ﺱ햳쾵ힷ쾹좻麽\ua9bf뇁\ue4c3雅곇곉胋꿍ꧏ뷑ꇓꋕ賗ꏙ곛믝컟닡藣臥臧蓩跫髭闯\udef1퓳髵駷菹鏻诽瓿䐁欃琅攇欉砋\u200d嘏笑怓䈕眗䨙紛礝䔟ȡ䜣䤥崧䘩䠫อ帯崱䀳ᘵ娷弹᰻紽ⰿ⭁㑃桅G⽉╋⥍㡏♑穓", num);
								throw new ArgumentException(text3, PdfNamedAction.b("\ue28d\uf18f\ueb91ﮓ\ue395\uec97\udc99\uf39b\uec9d춟쎡킣", num));
								IL_05A2:
								string text4 = PdfNamedAction.b("\ud98d\uf88f\uf791望뚕\uf497ﮙ\ue59b\uf19d햟횡\ue2a3즥\udaa7잩춫\udaad麯ﺱ햳쾵ힷ쾹좻麽\ua9bf뇁\ue4c3雅곇곉胋꿍ꧏ뷑ꇓꋕ賗ꏙ곛믝컟닡藣臥臧蓩跫髭闯\udef1퓳髵駷菹鏻诽瓿䐁欃琅攇欉砋\u200d嘏笑怓䈕眗䨙紛礝䔟ȡ䜣䤥崧䘩䠫อ帯崱䀳ᘵ娷弹᰻紽ⰿ⭁㑃桅\u0a47╉㡋♍繏", num);
								throw new ArgumentException(text4, PdfNamedAction.b("\ue28d\uf18f\ueb91ﮓ\ue395\uec97\udc99\uf39b\uec9d춟쎡킣", num));
								IL_05EA:
								string text5 = PdfNamedAction.b("\ud98d\uf88f\uf791望뚕\uf497ﮙ\ue59b\uf19d햟횡\ue2a3즥\udaa7잩춫\udaad麯ﺱ햳쾵ힷ쾹좻麽\ua9bf뇁\ue4c3雅곇곉胋꿍ꧏ뷑ꇓꋕ賗ꏙ곛믝컟닡藣臥臧蓩跫髭闯\udef1퓳髵駷菹鏻诽瓿䐁欃琅攇欉砋\u200d嘏笑怓䈕眗则栛猝䰟ȡ䜣䤥崧䘩䠫อ帯崱䀳ᘵ娷弹᰻紽ⰿ⭁㑃桅G⽉╋⥍㡏♑穓", num);
								throw new ArgumentException(text5, PdfNamedAction.b("\ue28d\uf18f\ueb91ﮓ\ue395\uec97\udc99\uf39b\uec9d춟쎡킣", num));
								IL_064B:
								string text6 = PdfNamedAction.b("\ud98d\uf88f\uf791望뚕\uf497ﮙ\ue59b\uf19d햟횡\ue2a3즥\udaa7잩춫\udaad麯ﺱ햳쾵ힷ쾹좻麽\ua9bf뇁\ue4c3雅곇곉胋꿍ꧏ뷑ꇓꋕ賗ꏙ곛믝컟닡藣臥臧蓩跫髭闯\udef1퓳髵駷菹鏻诽瓿䐁欃琅攇欉砋\u200d嘏笑怓䈕眗则栛猝䰟ȡ䜣䤥崧䘩䠫อ帯崱䀳ᘵ娷弹᰻紽ⰿ⭁㑃桅\u0a47╉㡋♍繏", num);
								throw new ArgumentException(text6, PdfNamedAction.b("\ue28d\uf18f\ueb91ﮓ\ue395\uec97\udc99\uf39b\uec9d춟쎡킣", num));
								IL_078B:
								goto IL_0822;
							}
							finally
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										((IDisposable)htmlConverter).Dispose();
										num2 = 2;
										continue;
									case 2:
										goto IL_07CD;
									}
									if (htmlConverter == null)
									{
										break;
									}
									num2 = 0;
								}
								IL_07CD:;
							}
							goto IL_07D0;
						case 3:
							if (this.PageSettings.Margins != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0824;
						}
						break;
						IL_07D0:
						PdfMargins margins = this.PageSettings.Margins;
						sizeF.Width = sizeF.Width - margins.Left - margins.Right;
						sizeF.Height = sizeF.Height - margins.Top - margins.Bottom;
						num2 = 1;
						continue;
						IL_0824:
						PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor();
						num6 = pdfUnitConvertor.ConvertToPixels(sizeF.Width, PdfGraphicsUnit.Point);
						num8 = pdfUnitConvertor.ConvertToPixels(sizeF.Height, PdfGraphicsUnit.Point);
						htmlConverter = new HtmlConverter();
						num2 = 2;
					}
				}
				IL_0822:
				return null;
			}
		}

		// Token: 0x06006A67 RID: 27239 RVA: 0x00564ED8 File Offset: 0x00563ED8
		private PdfPageTemplateElement[] ᜀ(PdfNewDocument A_0, PdfNewPage A_1, bool A_2, bool A_3)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				List<PdfPageTemplateElement> list;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						if (A_0.Template.ᜃ(A_1).Foreground == A_3)
						{
							num2 = 7;
							continue;
						}
						goto IL_04FF;
					case 1:
						goto IL_00EA;
					case 2:
						if (A_0.Template.ᜄ(A_1) != null)
						{
							num2 = 39;
							continue;
						}
						goto IL_052C;
					case 3:
						if (this.Template.ApplyDocumentLeftTemplate)
						{
							num2 = 36;
							continue;
						}
						goto IL_04FF;
					case 4:
						if (A_1 == null)
						{
							num2 = 21;
							continue;
						}
						list = new List<PdfPageTemplateElement>();
						num2 = 14;
						continue;
					case 5:
						goto IL_02A9;
					case 6:
						if (this.Template.ApplyDocumentTopTemplate)
						{
							num2 = 41;
							continue;
						}
						goto IL_035C;
					case 7:
						if (true)
						{
						}
						list.Add(A_0.Template.ᜃ(A_1));
						num2 = 25;
						continue;
					case 8:
						num2 = 31;
						continue;
					case 10:
						if (this.Template.ApplyDocumentStamps)
						{
							num2 = 23;
							continue;
						}
						goto IL_052C;
					case 11:
						if (this.Template.ApplyDocumentRightTemplate)
						{
							num2 = 24;
							continue;
						}
						goto IL_052C;
					case 12:
						goto IL_04D5;
					case 13:
						if (A_0.Template.ᜄ(A_1).Foreground == A_3)
						{
							num2 = 33;
							continue;
						}
						goto IL_052C;
					case 14:
						if (A_2)
						{
							num2 = 30;
							continue;
						}
						num2 = 10;
						continue;
					case 15:
					{
						int count;
						if (num3 >= count)
						{
							num2 = 22;
							continue;
						}
						PdfPageTemplateElement pdfPageTemplateElement = A_0.Template.Stamps[num3];
						num2 = 38;
						continue;
					}
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_035A;
						default:
							if (false)
							{
							}
							list.Add(A_0.Template.ᜂ(A_1));
							num2 = 12;
							continue;
						}
						break;
					case 17:
						if (this.Template.ApplyDocumentBottomTemplate)
						{
							num2 = 29;
							continue;
						}
						goto IL_04D5;
					case 18:
						goto IL_01F5;
					case 19:
						if (A_0.Template.ᜁ(A_1) != null)
						{
							num2 = 28;
							continue;
						}
						goto IL_035C;
					case 20:
						goto IL_02A9;
					case 21:
						goto IL_04B8;
					case 22:
						goto IL_02C5;
					case 23:
					{
						num3 = 0;
						int count = A_0.Template.Stamps.Count;
						num2 = 20;
						continue;
					}
					case 24:
						num2 = 2;
						continue;
					case 25:
						goto IL_04FF;
					case 26:
						if (A_0.Template.ᜁ(A_1).Foreground == A_3)
						{
							num2 = 42;
							continue;
						}
						goto IL_035C;
					case 27:
						goto IL_035C;
					case 28:
						num2 = 26;
						continue;
					case 29:
						num2 = 34;
						continue;
					case 30:
						goto IL_035A;
					case 31:
						if (A_0.Template.ᜂ(A_1).Foreground == A_3)
						{
							num2 = 16;
							continue;
						}
						goto IL_04D5;
					case 32:
						if (A_0.Template.ᜃ(A_1) != null)
						{
							num2 = 37;
							continue;
						}
						goto IL_04FF;
					case 33:
						list.Add(A_0.Template.ᜄ(A_1));
						num2 = 40;
						continue;
					case 34:
						if (A_0.Template.ᜂ(A_1) != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_04D5;
					case 35:
					{
						PdfPageTemplateElement pdfPageTemplateElement;
						list.Add(pdfPageTemplateElement);
						num2 = 18;
						continue;
					}
					case 36:
						num2 = 32;
						continue;
					case 37:
						num2 = 0;
						continue;
					case 38:
					{
						PdfPageTemplateElement pdfPageTemplateElement;
						if (pdfPageTemplateElement.Foreground == A_3)
						{
							num2 = 35;
							continue;
						}
						goto IL_01F5;
					}
					case 39:
						num2 = 13;
						continue;
					case 40:
						goto IL_03DE;
					case 41:
						num2 = 19;
						continue;
					case 42:
						list.Add(A_0.Template.ᜁ(A_1));
						num2 = 27;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
					IL_01F5:
					num3++;
					num2 = 5;
					continue;
					IL_02A9:
					num2 = 15;
					continue;
					IL_035A:
					num2 = 6;
					continue;
					IL_035C:
					num2 = 17;
					continue;
					IL_04D5:
					num2 = 3;
					continue;
					IL_04FF:
					num2 = 11;
				}
				IL_00EA:
				throw new ArgumentNullException(PdfNamedAction.b("᭾\uee80\ue082\uf084\uea86\uec88\ue58a歷", num));
				IL_02C5:
				IL_03DE:
				goto IL_052C;
				IL_04B8:
				throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\ue482\ue084", num));
				IL_052C:
				return list.ToArray();
			}
			}
		}

		// Token: 0x06006A68 RID: 27240 RVA: 0x00565418 File Offset: 0x00564418
		private PdfPageTemplateElement[] ᜀ(PdfNewPage A_0, bool A_1, bool A_2)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 29;
				List<PdfPageTemplateElement> list;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_01D3;
					case 1:
						goto IL_03AE;
					case 2:
						goto IL_0297;
					case 3:
						list.Add(this.Template.ᜁ(A_0));
						num2 = 23;
						continue;
					case 4:
					{
						PdfPageTemplateElement pdfPageTemplateElement;
						list.Add(pdfPageTemplateElement);
						num2 = 0;
						continue;
					}
					case 5:
						goto IL_0383;
					case 6:
						if (this.Template.ᜁ(A_0).Foreground == A_2)
						{
							num2 = 3;
							continue;
						}
						goto IL_02E1;
					case 7:
						if (this.Template.ᜂ(A_0).Foreground == A_2)
						{
							num2 = 22;
							continue;
						}
						goto IL_03AE;
					case 8:
						list.Add(this.Template.ᜃ(A_0));
						num2 = 5;
						continue;
					case 9:
						num2 = 7;
						continue;
					case 10:
						if (this.Template.ᜄ(A_0) != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_03D9;
					case 11:
					{
						if (A_1)
						{
							num2 = 17;
							continue;
						}
						num3 = 0;
						int count = this.Template.Stamps.Count;
						num2 = 25;
						continue;
					}
					case 12:
						list.Add(this.Template.ᜄ(A_0));
						num2 = 26;
						continue;
					case 13:
						num2 = 21;
						continue;
					case 14:
						if (this.Template.ᜁ(A_0) != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_02E1;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01D3;
						default:
							if (false)
							{
							}
							goto IL_0278;
						}
						break;
					case 16:
						if (this.Template.ᜃ(A_0) != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_0383;
					case 17:
						num2 = 14;
						continue;
					case 18:
						if (this.Template.ᜄ(A_0).Foreground == A_2)
						{
							num2 = 12;
							continue;
						}
						goto IL_03D9;
					case 19:
					{
						int count;
						if (num3 >= count)
						{
							num2 = 2;
							continue;
						}
						PdfPageTemplateElement pdfPageTemplateElement = this.Template.Stamps[num3];
						num2 = 20;
						continue;
					}
					case 20:
					{
						PdfPageTemplateElement pdfPageTemplateElement;
						if (pdfPageTemplateElement.Foreground == A_2)
						{
							num2 = 4;
							continue;
						}
						goto IL_01D3;
					}
					case 21:
						if (this.Template.ᜃ(A_0).Foreground == A_2)
						{
							num2 = 8;
							continue;
						}
						goto IL_0383;
					case 22:
						list.Add(this.Template.ᜂ(A_0));
						num2 = 1;
						continue;
					case 23:
						if (true)
						{
						}
						goto IL_02E1;
					case 24:
						num2 = 18;
						continue;
					case 25:
						goto IL_0278;
					case 26:
						goto IL_00DD;
					case 27:
						if (this.Template.ᜂ(A_0) != null)
						{
							num2 = 9;
							continue;
						}
						goto IL_03AE;
					case 28:
						goto IL_00BA;
					case 30:
						num2 = 6;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 28;
						continue;
					}
					list = new List<PdfPageTemplateElement>();
					num2 = 11;
					continue;
					IL_01D3:
					num3++;
					num2 = 15;
					continue;
					IL_0278:
					num2 = 19;
					continue;
					IL_02E1:
					num2 = 27;
					continue;
					IL_0383:
					num2 = 10;
					continue;
					IL_03AE:
					num2 = 16;
				}
				IL_00BA:
				throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686\uee88\uee8a", num));
				IL_00DD:
				IL_0297:
				IL_03D9:
				return list.ToArray();
			}
			}
		}

		// Token: 0x06006A69 RID: 27241 RVA: 0x00565804 File Offset: 0x00564804
		protected virtual void OnPageAdded(PageAddedEventArgs args)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜏ(this, args);
					num = 1;
					continue;
				case 1:
					return;
				}
				if (this.ᜏ == null)
				{
					break;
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
					if (true)
					{
					}
					num = 0;
					break;
				}
			}
		}

		// Token: 0x06006A6A RID: 27242 RVA: 0x00565884 File Offset: 0x00564884
		internal void ᜆ()
		{
			int num = 1;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					return;
				case 2:
					try
					{
						num = 3;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_009C;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 4;
									continue;
								}
								PdfNewPage pdfNewPage = (PdfNewPage)enumerator.Current;
								pdfNewPage.ᜂ();
								num = 0;
								continue;
							}
							case 4:
								num = 1;
								continue;
							}
							IL_007A:
							num = 2;
							continue;
							goto IL_007A;
						}
						IL_009C:
						goto IL_0127;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									disposable.Dispose();
									num = 2;
									continue;
								case 1:
									if (disposable == null)
									{
										goto IL_00FD;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										continue;
									default:
										if (false)
										{
										}
										num = 0;
										continue;
									}
									break;
								case 2:
									goto IL_00FB;
								}
								break;
							}
						}
						IL_00FB:
						IL_00FD:;
					}
					goto IL_00FE;
					IL_0127:
					this.ᜉ = true;
					num = 0;
					continue;
				case 3:
					goto IL_00FE;
				}
				if (!this.ᜉ)
				{
					num = 3;
					continue;
				}
				break;
				IL_00FE:
				if (true)
				{
				}
				enumerator = this.GetEnumerator();
				num = 2;
			}
		}

		// Token: 0x06006A6B RID: 27243 RVA: 0x005659DC File Offset: 0x005649DC
		internal void ᜂ()
		{
			int num = 1;
			for (;;)
			{
				IEnumerator enumerator;
				switch (num)
				{
				case 0:
					goto IL_0103;
				case 2:
					try
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								if (true)
								{
								}
								PdfNewPage pdfNewPage = (PdfNewPage)enumerator.Current;
								pdfNewPage.ᜁ();
								num = 1;
								continue;
							}
							case 3:
								num = 4;
								continue;
							case 4:
								goto IL_00A4;
							}
							IL_0082:
							num = 2;
							continue;
							goto IL_0082;
						}
						IL_00A4:
						goto IL_011A;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (disposable == null)
									{
										goto IL_0102;
									}
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										continue;
									default:
										if (false)
										{
										}
										num = 2;
										continue;
									}
									break;
								case 1:
									goto IL_0100;
								case 2:
									disposable.Dispose();
									num = 1;
									continue;
								}
								break;
							}
						}
						IL_0100:
						IL_0102:;
					}
					goto IL_0103;
					IL_011A:
					this.ᜉ = false;
					num = 3;
					continue;
				case 3:
					return;
				}
				if (this.ᜉ)
				{
					num = 0;
					continue;
				}
				break;
				IL_0103:
				enumerator = this.GetEnumerator();
				num = 2;
			}
		}

		// Token: 0x06006A6C RID: 27244 RVA: 0x00565B34 File Offset: 0x00564B34
		internal void ᜅ(PdfNewPage A_0)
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
			this.Parent.ᜀ(A_0);
		}

		// Token: 0x06006A6D RID: 27245 RVA: 0x00565B7C File Offset: 0x00564B7C
		private spr\u1736 ᜁ(PdfNewPage A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					spr\u1736 spr_u = new spr\u1736(A_0);
					bool flag = false;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0080;
						case 1:
							if (flag)
							{
								num2 = 0;
								continue;
							}
							return spr_u;
						case 2:
							try
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										if (!flag)
										{
											num2 = 4;
											continue;
										}
										goto IL_0138;
									case 2:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 5;
											continue;
										}
										PdfSection pdfSection = (PdfSection)enumerator.Current;
										flag |= pdfSection.ᜂ(A_0);
										num2 = 0;
										continue;
									}
									case 3:
										goto IL_0141;
									case 5:
										goto IL_0138;
									}
									IL_00ED:
									num2 = 2;
									continue;
									goto IL_00ED;
									IL_0138:
									num2 = 3;
								}
								IL_0141:
								goto IL_0068;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											goto IL_01A8;
										case 1:
											if (disposable == null)
											{
												goto IL_01AA;
											}
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												continue;
											default:
												if (false)
												{
												}
												num2 = 2;
												continue;
											}
											break;
										case 2:
											disposable.Dispose();
											num2 = 0;
											continue;
										}
										break;
									}
								}
								IL_01A8:
								IL_01AA:;
							}
							goto IL_01AB;
						case 3:
						{
							PdfSectionCollection pdfSectionCollection = this.Parent;
							IEnumerator enumerator = pdfSectionCollection.GetEnumerator();
							num2 = 2;
							continue;
						}
						case 4:
							goto IL_0068;
						case 5:
							if (this.ᜄ != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_01AB;
						}
						break;
						IL_0068:
						num2 = 1;
						continue;
						IL_01AB:
						flag = this.ᜁ.ᜀ(spr_u);
						num2 = 4;
					}
				}
				IL_0080:
				throw new ArgumentException(PdfNamedAction.b("햀\ueb82\ue084Ꞇ麗\uea8a\uea8c\uea8e놐\uf292璉\ue596ﲘ漢列\ue69e膠욢\udda4캦\udaa8\udfaa\udeac辮\ud8b0\uddb2閴쒶횸횺\ud8bc龾닀ꛂꛄ돆ꃈ\ua4caꏌ\ue1ce", num), PdfNamedAction.b("\uf180\ue282\ue284\ue286", num));
			}
		}

		// Token: 0x06006A6E RID: 27246 RVA: 0x00565D70 File Offset: 0x00564D70
		private void ᜀ(spr\u1C3E A_0, PdfPageSettings A_1)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_007C;
					case 1:
						num2 = 6;
						continue;
					case 2:
						if (this.PageSettings.Unit != A_1.Unit)
						{
							num2 = 8;
							continue;
						}
						return;
					case 3:
						if (A_1 != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_0160;
					case 4:
						goto IL_0081;
					case 5:
						num2 = 11;
						continue;
					case 6:
						if (this.PageSettings.Size != A_1.Size)
						{
							num2 = 14;
							continue;
						}
						goto IL_025E;
					case 7:
						if (true)
						{
						}
						goto IL_0160;
					case 8:
						goto IL_019C;
					case 10:
						num2 = 2;
						continue;
					case 11:
						if (this.PageSettings.Rotate == A_1.Rotate)
						{
							goto IL_0081;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_007C;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 12:
						if (A_1 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_01E7;
					case 13:
						goto IL_025E;
					case 14:
						goto IL_01E7;
					case 15:
						return;
					case 16:
						if (A_1 != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_019C;
					}
					if (A_0 == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 12;
					continue;
					IL_0081:
					num2 = 16;
					continue;
					IL_0160:
					int num3 = (int)((PdfPageRotateAngle)90 * this.PageSettings.Rotate);
					spr\u22BC spr_u22BC = new spr\u22BC(num3);
					A_0.ᜀ(PdfNamedAction.b("쎐ﲒ\ue194\uf696\ued98ﺚ", num), spr_u22BC);
					num2 = 4;
					continue;
					IL_019C:
					PdfUnitConvertor pdfUnitConvertor = new PdfUnitConvertor();
					float num4 = pdfUnitConvertor.ConvertUnits(1f, this.PageSettings.Unit, PdfGraphicsUnit.Point);
					A_0.ᜀ(PdfNamedAction.b("쒐\ue092\uf094\ue596처\uf59a\uf49c\ueb9e", num), new spr\u22BC(num4));
					num2 = 15;
					continue;
					IL_01E7:
					RectangleF rectangleF = new RectangleF(this.PageSettings.Origin, this.PageSettings.Size);
					A_0.ᜀ(PdfNamedAction.b("\udc90\uf692\uf194ﺖ\uf898\ud99a\uf29c\ue79e", num), spr\u2077.ᜀ(rectangleF));
					num2 = 13;
					continue;
					IL_025E:
					num2 = 3;
				}
				IL_007C:
				throw new ArgumentNullException(PdfNamedAction.b("\uf290ﲒﮔ\ue396\uf898\uf29a\uf39c爵펠", num));
			}
			}
		}

		// Token: 0x06006A6F RID: 27247 RVA: 0x00566000 File Offset: 0x00565000
		private void ᜀ()
		{
			int num = 2;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜁ = new spr\u2077();
			this.ᜂ = new spr\u1C3E();
			this.ᜂ.ᜁ(new sprỨ(this.ᜁ));
			this.ᜂ.ᜃ(new sprỨ(this.ᜀ));
			this.ᜃ = new spr\u22BC(0);
			this.ᜂ.ᜀ(PdfNamedAction.b("썿\ued81\uf183\ue885ﲇ", num), this.ᜃ);
			this.ᜂ.ᜀ(PdfNamedAction.b("푿ﮁ\uf483\ue385", num), new spr\u2017(PdfNamedAction.b("큿\ue381\ue383\ue385ﮇ", num)));
			this.ᜂ.ᜀ(PdfNamedAction.b("쭿\ueb81\ue083\uf585", num), this.ᜁ);
		}

		// Token: 0x06006A70 RID: 27248 RVA: 0x00566100 File Offset: 0x00565100
		internal PdfPageTransition ᜅ()
		{
			switch (0)
			{
			default:
			{
				int num = 8;
				for (;;)
				{
					bool flag;
					bool flag2;
					PdfPageTransition transition;
					PdfPageTransition transition2;
					switch (num)
					{
					case 0:
						this.ᜋ.Duration = ((flag && !flag2) ? transition.Duration : transition2.Duration);
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03B9;
						default:
							if (false)
							{
							}
							num = 9;
							continue;
						}
						break;
					case 1:
						this.ᜋ.Scale = ((flag && !flag2) ? transition.Scale : transition2.Scale);
						flag2 = transition2.Style == this.ᜆ.Transition.Style;
						flag = transition.Style == this.ᜆ.Transition.Style;
						num = 15;
						continue;
					case 2:
						if (this.ᜆ.ᜀ() == null)
						{
							num = 5;
							continue;
						}
						num = 16;
						continue;
					case 3:
						if (this.Document.PageSettings.ᜀ() != null)
						{
							num = 13;
							continue;
						}
						goto IL_0473;
					case 4:
						this.ᜋ.Direction = ((flag && !flag2) ? transition.Direction : transition2.Direction);
						flag2 = transition2.Motion == this.ᜆ.Transition.Motion;
						flag = transition.Motion == this.ᜆ.Transition.Motion;
						num = 14;
						continue;
					case 5:
						num = 3;
						continue;
					case 6:
						this.ᜋ = (PdfPageTransition)this.ᜆ.Transition.Clone();
						num = 17;
						continue;
					case 7:
						num = 2;
						continue;
					case 9:
						goto IL_0471;
					case 10:
						goto IL_00FD;
					case 11:
						this.ᜋ.PageDuration = ((flag && !flag2) ? transition.PageDuration : transition2.PageDuration);
						flag2 = transition2.Dimension == this.ᜆ.Transition.Dimension;
						flag = transition.Dimension == this.ᜆ.Transition.Dimension;
						num = 12;
						continue;
					case 12:
						this.ᜋ.Dimension = ((flag && !flag2) ? transition.Dimension : transition2.Dimension);
						flag2 = transition2.Direction == this.ᜆ.Transition.Direction;
						flag = transition.Direction == this.ᜆ.Transition.Direction;
						num = 4;
						continue;
					case 13:
						this.ᜋ = (PdfPageTransition)this.Document.PageSettings.Transition.Clone();
						num = 10;
						continue;
					case 14:
						this.ᜋ.Motion = ((flag && !flag2) ? transition.Motion : transition2.Motion);
						flag2 = transition2.Scale == this.ᜆ.Transition.Scale;
						flag = transition.Scale == this.ᜆ.Transition.Scale;
						num = 1;
						continue;
					case 15:
						goto IL_03B9;
					case 16:
						if (this.Document.PageSettings.ᜀ() == null)
						{
							num = 6;
							continue;
						}
						this.ᜋ = new PdfPageTransition();
						transition2 = this.ᜊ.Transition;
						transition = this.Document.PageSettings.Transition;
						flag2 = transition2.PageDuration == this.ᜆ.Transition.PageDuration;
						flag = transition.PageDuration == this.ᜆ.Transition.PageDuration;
						num = 11;
						continue;
					case 17:
						goto IL_0155;
					}
					if (!this.ᜌ)
					{
						num = 7;
						continue;
					}
					break;
					IL_03B9:
					this.ᜋ.Style = ((flag && !flag2) ? transition.Style : transition2.Style);
					flag2 = transition2.Duration == this.ᜆ.Transition.Duration;
					flag = transition.Duration == this.ᜆ.Transition.Duration;
					num = 0;
				}
				IL_00FD:
				IL_0155:
				IL_0471:
				IL_0473:
				return this.ᜋ;
			}
			}
		}

		// Token: 0x06006A71 RID: 27249 RVA: 0x00566588 File Offset: 0x00565588
		internal void ᜁ()
		{
			int num = 19;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜀ(this.ᜂ, null);
			this.ᜂ.ᜀ(PdfNamedAction.b("튐\ue192杖\ue796\udb98\uf49a\ue59c", num), this.ᜂ.ᜈ(PdfNamedAction.b("\udc90\uf692\uf194ﺖ\uf898\ud99a\uf29c\ue79e", num)));
		}

		// Token: 0x06006A72 RID: 27250 RVA: 0x0056660C File Offset: 0x0056560C
		internal void ᜀ(PdfPageSettings A_0)
		{
			int num = 10;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ(this.ᜂ, null);
			this.ᜂ.ᜀ(PdfNamedAction.b("쮇\uf889\ue38bﺍ튏\ufd91\uec93", num), this.ᜂ.ᜈ(PdfNamedAction.b("얇\uef89\ue88b\ue78d\uf18f킑ﮓ\uee95", num)));
		}

		// Token: 0x06006A73 RID: 27251 RVA: 0x00566690 File Offset: 0x00565690
		private void ᜀ(PdfNewPage A_0)
		{
			for (;;)
			{
				PageAddedEventArgs e = new PageAddedEventArgs(A_0);
				this.OnPageAdded(e);
				PdfSectionCollection pdfSectionCollection = this.Parent;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							pdfSectionCollection.Document.Pages.ᜀ(e);
							num = 2;
							continue;
						}
						break;
					case 1:
						if (pdfSectionCollection != null)
						{
							num = 0;
							continue;
						}
						goto IL_007F;
					case 2:
						goto IL_007D;
					}
					break;
				}
			}
			IL_007D:
			IL_007F:
			if (true)
			{
			}
			this.ᜃ.ᜀ(this.Count);
		}

		// Token: 0x06006A74 RID: 27252 RVA: 0x00566738 File Offset: 0x00565738
		private void ᜁ(object A_0, spr\u2353 A_1)
		{
			PdfNewDocument pdfNewDocument;
			for (;;)
			{
				this.ᜃ.ᜀ(this.Count);
				pdfNewDocument = A_1.ᜀ().ᜂ() as PdfNewDocument;
				if (pdfNewDocument == null)
				{
					goto IL_0068;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0045;
				}
			}
			IL_0045:
			if (false)
			{
			}
			if (true)
			{
			}
			this.ᜀ(this.ᜂ, pdfNewDocument.PageSettings);
			return;
			IL_0068:
			this.ᜀ(this.ᜂ, null);
		}

		// Token: 0x06006A75 RID: 27253 RVA: 0x005667BC File Offset: 0x005657BC
		private void ᜀ(object A_0, spr\u2353 A_1)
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
			this.ᜋ = null;
		}

		// Token: 0x04005488 RID: 21640
		private List<PdfNewPage> ᜀ = new List<PdfNewPage>();

		// Token: 0x04005489 RID: 21641
		private spr\u2077 ᜁ;

		// Token: 0x0400548A RID: 21642
		private spr\u1C3E ᜂ;

		// Token: 0x0400548B RID: 21643
		private spr\u22BC ᜃ;

		// Token: 0x0400548C RID: 21644
		private PdfSectionCollection ᜄ;

		// Token: 0x0400548D RID: 21645
		private spr\u1C3E ᜅ;

		// Token: 0x0400548E RID: 21646
		private PdfPageSettings ᜆ;

		// Token: 0x0400548F RID: 21647
		private PdfSectionTemplate ᜇ;

		// Token: 0x04005490 RID: 21648
		private PdfPageNumber ᜈ;

		// Token: 0x04005491 RID: 21649
		private bool ᜉ;

		// Token: 0x04005492 RID: 21650
		private PdfPageSettings ᜊ;

		// Token: 0x04005493 RID: 21651
		private PdfPageTransition ᜋ;

		// Token: 0x04005494 RID: 21652
		private bool ᜌ;

		// Token: 0x04005495 RID: 21653
		private PdfSectionPageCollection ᜍ;

		// Token: 0x04005496 RID: 21654
		internal PdfDocumentBase ᜎ;

		// Token: 0x04005497 RID: 21655
		private PageAddedEventHandler ᜏ;

		// Token: 0x02000DFA RID: 3578
		private struct ᜀ : IEnumerator
		{
			// Token: 0x06006A76 RID: 27254 RVA: 0x00566800 File Offset: 0x00565800
			internal ᜀ(PdfSection A_0)
			{
				int num = 0;
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("ൽ\ue57f\ue181\uf083\uef85\ue787\ue489", num));
				}
				this.ᜀ = A_0;
				this.ᜁ = -1;
			}

			// Token: 0x06006A77 RID: 27255 RVA: 0x00566840 File Offset: 0x00565840
			public object ᜂ()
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
				this.ᜀ();
				return this.ᜀ[this.ᜁ];
			}

			// Token: 0x06006A78 RID: 27256 RVA: 0x00566894 File Offset: 0x00565894
			public bool ᜁ()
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
				this.ᜁ++;
				return this.ᜁ < this.ᜀ.Count;
			}

			// Token: 0x06006A79 RID: 27257 RVA: 0x005668F0 File Offset: 0x005658F0
			public void ᜃ()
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
				this.ᜁ = -1;
			}

			// Token: 0x06006A7A RID: 27258 RVA: 0x00566934 File Offset: 0x00565934
			private void ᜀ()
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ >= this.ᜀ.Count)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						}
						if (false)
						{
						}
						num = 0;
						continue;
					case 3:
						goto IL_008A;
					}
					if (this.ᜁ < 0)
					{
						break;
					}
					num = 1;
				}
				IL_0059:
				throw new IndexOutOfRangeException();
				IL_008A:
				goto IL_0059;
			}

			// Token: 0x04005498 RID: 21656
			private PdfSection ᜀ;

			// Token: 0x04005499 RID: 21657
			private int ᜁ;
		}
	}
}
