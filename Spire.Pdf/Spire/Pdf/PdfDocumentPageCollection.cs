using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf
{
	/// <summary>
	/// Implements a virtual collection of all pages in the document.
	/// </summary>
	// Token: 0x02000DE2 RID: 3554
	public class PdfDocumentPageCollection : IEnumerable
	{
		/// <summary>
		/// Gets the total number of the pages.
		/// </summary>
		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060068E1 RID: 26849 RVA: 0x0054C464 File Offset: 0x0054B464
		public int Count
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
				return this.ᜀ();
			}
		}

		/// <summary>
		/// Gets a page by its index in the document.
		/// </summary>
		// Token: 0x17000899 RID: 2201
		public PdfNewPage this[int index]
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
				return this.ᜀ(index);
			}
		}

		/// <summary>
		/// Represents the  method that executes on a PdfNewDocument when a new page is created.
		/// </summary>
		// Token: 0x14000010 RID: 16
		// (add) Token: 0x060068E3 RID: 26851 RVA: 0x0054C4EC File Offset: 0x0054B4EC
		// (remove) Token: 0x060068E4 RID: 26852 RVA: 0x0054C584 File Offset: 0x0054B584
		public event PageAddedEventHandler PageAdded
		{
			add
			{
				for (;;)
				{
					IL_003A:
					PageAddedEventHandler pageAddedEventHandler = this.ᜁ;
					int num = 1;
					for (;;)
					{
						PageAddedEventHandler pageAddedEventHandler2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								if (pageAddedEventHandler == pageAddedEventHandler2)
								{
									if (true)
									{
									}
									num = 2;
									continue;
								}
								goto IL_004B;
							case 1:
								goto IL_004B;
							case 2:
								return;
							}
							goto IL_003A;
						}
						IL_004B:
						pageAddedEventHandler2 = pageAddedEventHandler;
						PageAddedEventHandler pageAddedEventHandler3 = (PageAddedEventHandler)Delegate.Combine(pageAddedEventHandler2, value);
						pageAddedEventHandler = Interlocked.CompareExchange<PageAddedEventHandler>(ref this.ᜁ, pageAddedEventHandler3, pageAddedEventHandler2);
						num = 0;
					}
				}
			}
			remove
			{
				for (;;)
				{
					IL_003A:
					PageAddedEventHandler pageAddedEventHandler = this.ᜁ;
					int num = 1;
					for (;;)
					{
						PageAddedEventHandler pageAddedEventHandler2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							switch (num)
							{
							case 0:
								return;
							case 1:
								goto IL_004B;
							case 2:
								if (pageAddedEventHandler == pageAddedEventHandler2)
								{
									if (true)
									{
									}
									num = 0;
									continue;
								}
								goto IL_004B;
							}
							goto IL_003A;
						}
						IL_004B:
						pageAddedEventHandler2 = pageAddedEventHandler;
						PageAddedEventHandler pageAddedEventHandler3 = (PageAddedEventHandler)Delegate.Remove(pageAddedEventHandler2, value);
						pageAddedEventHandler = Interlocked.CompareExchange<PageAddedEventHandler>(ref this.ᜁ, pageAddedEventHandler3, pageAddedEventHandler2);
						num = 2;
					}
				}
			}
		}

		// Token: 0x060068E5 RID: 26853 RVA: 0x0054C61C File Offset: 0x0054B61C
		internal PdfDocumentPageCollection(PdfNewDocument A_0)
		{
			int num = 7;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue184\ue886\uea88ﺊ\ue08c\uea8eﾐ\ue792", num));
			}
			this.ᜀ = A_0;
		}

		/// <summary>
		/// Creates a page and adds it to the last section in the document.
		/// </summary>
		/// <returns>Created page object.</returns>
		// Token: 0x060068E6 RID: 26854 RVA: 0x0054C658 File Offset: 0x0054B658
		public PdfNewPage Add()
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
			throw new NotImplementedException();
		}

		// Token: 0x060068E7 RID: 26855 RVA: 0x0054C698 File Offset: 0x0054B698
		internal void ᜁ(PdfNewPage A_0)
		{
			int num = 11;
			int num2 = 4;
			PdfSection pdfSection;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 1:
					if (pdfSection != null)
					{
						num2 = 0;
						continue;
					}
					goto IL_00DF;
				case 2:
					if (pdfSection.PageSettings.Orientation != this.ᜀ.PageSettings.Orientation)
					{
						goto IL_0075;
					}
					goto IL_0118;
				case 3:
					goto IL_00DF;
				case 5:
					goto IL_0116;
				case 6:
					goto IL_0040;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				pdfSection = this.ᜀ(false);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					continue;
				}
				IL_0075:
				num2 = 3;
				continue;
				IL_00DF:
				pdfSection = this.ᜀ.Sections.Add();
				pdfSection.PageSettings.Orientation = this.ᜀ.PageSettings.Orientation;
				num2 = 5;
			}
			IL_0040:
			throw new ArgumentNullException(PdfNamedAction.b("麗\uea8a\uea8c\uea8e", num));
			IL_0116:
			IL_0118:
			pdfSection.ᜆ(A_0);
		}

		/// <summary>
		/// Inserts a page at the specified index to the last section in the document.
		/// </summary>
		/// <param name="index">The index of the page in the section.</param>
		/// <param name="page">The page.</param>
		// Token: 0x060068E8 RID: 26856 RVA: 0x0054C7C4 File Offset: 0x0054B7C4
		public void Insert(int index, PdfNewPage page)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				int num4;
				PdfSection pdfSection;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0160;
					case 1:
						if (index < 0)
						{
							num2 = 15;
							continue;
						}
						num2 = 17;
						continue;
					case 2:
						goto IL_01BA;
					case 3:
						goto IL_0240;
					case 4:
						goto IL_0165;
					case 5:
					{
						int num3;
						if (num3 == index)
						{
							num2 = 0;
							continue;
						}
						num3++;
						num4++;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_00C8;
					case 7:
					{
						if (index == this.Count)
						{
							num2 = 3;
							continue;
						}
						int num3 = 0;
						int num5 = 0;
						int count = this.ᜀ.Sections.Count;
						num2 = 16;
						continue;
					}
					case 8:
						goto IL_00C8;
					case 9:
					{
						int num5;
						int count;
						if (num5 >= count)
						{
							num2 = 11;
							continue;
						}
						pdfSection = this.ᜀ.Sections[num5];
						num4 = 0;
						num2 = 8;
						continue;
					}
					case 10:
						if (num4 < pdfSection.Pages.Count)
						{
							num2 = 5;
							continue;
						}
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0123;
						default:
							if (false)
							{
							}
							num2 = 13;
							continue;
						}
						break;
					case 11:
						return;
					case 12:
						goto IL_0080;
					case 13:
					{
						int num5;
						num5++;
						num2 = 4;
						continue;
					}
					case 15:
						goto IL_013F;
					case 16:
						goto IL_0165;
					case 17:
						if (index > this.Count)
						{
							num2 = 2;
							continue;
						}
						num2 = 7;
						continue;
					}
					if (page == null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0123;
					IL_00C8:
					num2 = 10;
					continue;
					IL_0123:
					num2 = 1;
					continue;
					IL_0165:
					num2 = 9;
				}
				IL_0080:
				throw new ArgumentNullException(PdfNamedAction.b("\uf180\ue282\ue284\ue286", num));
				IL_013F:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188", num));
				IL_0160:
				pdfSection.ᜀ(num4, page);
				return;
				IL_01BA:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188", num), PdfNamedAction.b("힀\ue282\ue984\uf286\uec88ꮊ\uee8c\uee8eﾐ뎒ﮔ\uf896\ued98뮚ﾜ爵膠쾢삤풦\udaa8讪鶬莮醰횲쒴슶\ud8b8ힺ鶼킾돀\ue3c2\ua8c4\ua8c6믈껊\uedcc믎말닒믔\uf7d6럘껚냜뷞蓠釢엤裦迨쯪鷬軮雰雲蛴ퟶ郸闺\uddfc课椀昂┄挆昈栊砌戎琐紒愔㤖", num));
				IL_0240:
				PdfSection pdfSection2 = this.ᜀ(true);
				pdfSection2.ᜆ(page);
				return;
			}
			}
		}

		/// <summary>
		/// Gets the index of the page in the document.
		/// </summary>
		/// <param name="page">The current page.</param>
		/// <returns>Index of the page in the document if exists, -1 otherwise.</returns>
		// Token: 0x060068E9 RID: 26857 RVA: 0x0054CA3C File Offset: 0x0054BA3C
		public int IndexOf(PdfNewPage page)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					int num3;
					int num4;
					int count;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_005C;
					case 2:
						return num3;
					case 3:
						goto IL_00E6;
					case 4:
					{
						if (num4 >= count)
						{
							num2 = 2;
							continue;
						}
						PdfSection pdfSection = this.ᜀ.Sections[num4];
						num3 = pdfSection.ᜃ(page);
						num2 = 6;
						continue;
					}
					case 5:
						num3 += num5;
						goto IL_0137;
					case 6:
						if (num3 < 0)
						{
							PdfSection pdfSection;
							num5 += pdfSection.Count;
							num4++;
							num2 = 8;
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
							num2 = 5;
							continue;
						}
						break;
					case 7:
						return num3;
					case 8:
						goto IL_00E6;
					}
					if (page == null)
					{
						num2 = 0;
						continue;
					}
					num3 = -1;
					num5 = 0;
					num4 = 0;
					count = this.ᜀ.Sections.Count;
					num2 = 3;
					continue;
					IL_00E6:
					num2 = 4;
					continue;
					IL_0137:
					num2 = 7;
				}
				IL_005C:
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\ue482\ue084", num));
			}
			}
		}

		// Token: 0x060068EA RID: 26858 RVA: 0x0054CB90 File Offset: 0x0054BB90
		internal PdfSection ᜀ(PdfNewPage A_0)
		{
			int num = 13;
			int num2 = 5;
			for (;;)
			{
				PdfSection pdfSection;
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					goto IL_00CB;
				case 1:
					return pdfSection;
				case 2:
					return pdfSection;
				case 3:
					if (num3 >= count)
					{
						num2 = 2;
						continue;
					}
					pdfSection = this.ᜀ.Sections[num3];
					goto IL_0091;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0091;
					default:
						goto IL_0061;
					}
					break;
				case 6:
					if (pdfSection.Pages.Contains(A_0))
					{
						num2 = 7;
						continue;
					}
					num3++;
					num2 = 8;
					continue;
				case 7:
					pdfSection.Pages.Remove(A_0);
					num2 = 1;
					continue;
				case 8:
					goto IL_00CB;
				}
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				pdfSection = null;
				num3 = 0;
				count = this.ᜀ.Sections.Count;
				num2 = 0;
				continue;
				IL_0091:
				num2 = 6;
				continue;
				IL_00CB:
				num2 = 3;
			}
			IL_0061:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("ﮊ\uec8c\ue88e\uf490", num));
		}

		// Token: 0x060068EB RID: 26859 RVA: 0x0054CCCC File Offset: 0x0054BCCC
		private int ᜀ()
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return num;
			}
			if (false)
			{
			}
			switch (0)
			{
			default:
			{
				PdfSectionCollection sections = this.ᜀ.Sections;
				num = 0;
				IEnumerator enumerator = sections.GetEnumerator();
				try
				{
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_00B8;
						case 2:
							num2 = 1;
							continue;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 2;
								continue;
							}
							PdfSection pdfSection = (PdfSection)enumerator.Current;
							num += pdfSection.Count;
							num2 = 0;
							continue;
						}
						}
						IL_0093:
						num2 = 4;
						continue;
						goto IL_0093;
					}
					IL_00B8:;
				}
				finally
				{
					if (true)
					{
					}
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0107;
							case 1:
								if (disposable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0109;
							case 2:
								disposable.Dispose();
								num2 = 0;
								continue;
							}
							break;
						}
					}
					IL_0107:
					IL_0109:;
				}
				break;
			}
			}
			return num;
		}

		// Token: 0x060068EC RID: 26860 RVA: 0x0054CDF4 File Offset: 0x0054BDF4
		private PdfNewPage ᜀ(int A_0)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				PdfNewPage pdfNewPage;
				for (;;)
				{
					int num4;
					int num5;
					int num6;
					switch (num2)
					{
					case 0:
						goto IL_0109;
					case 1:
					{
						int num3;
						if (num3 < num4)
						{
							if (true)
							{
							}
							num2 = 8;
							continue;
						}
						goto IL_010B;
					}
					case 2:
						goto IL_019C;
					case 3:
						goto IL_00C5;
					case 4:
					{
						if (A_0 >= this.Count)
						{
							num2 = 0;
							continue;
						}
						pdfNewPage = null;
						num5 = 0;
						num4 = 0;
						int num3 = 0;
						num6 = 0;
						int count = this.ᜀ.Sections.Count;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_00C5;
					case 7:
						goto IL_019C;
					case 8:
					{
						int num3;
						PdfSection pdfSection;
						pdfNewPage = pdfSection[num3];
						num2 = 7;
						continue;
					}
					case 9:
					{
						IL_00D1:
						int count;
						if (num6 >= count)
						{
							num2 = 2;
							continue;
						}
						PdfSection pdfSection = this.ᜀ.Sections[num6];
						num4 = pdfSection.Count;
						int num3 = A_0 - num5;
						num2 = 12;
						continue;
					}
					case 10:
						num2 = 1;
						continue;
					case 11:
						num2 = 4;
						continue;
					case 12:
						if (A_0 >= num5)
						{
							num2 = 10;
							continue;
						}
						goto IL_010B;
					}
					if (A_0 >= 0)
					{
						num2 = 11;
						continue;
					}
					break;
					IL_00C5:
					num2 = 9;
					continue;
					IL_019C:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D1;
					default:
						goto IL_01B2;
					}
					IL_010B:
					num5 += num4;
					num6++;
					num2 = 3;
				}
				IL_00A3:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uef85\ue687\uee89\ue98b\uf68d", num), PdfNamedAction.b("킅\ue987\ue689曆\ueb8d낏\uf191\uf593\uf895뢗\uf499\uf39b\uea9d肟삡솣蚥쒧쾩\udfab\uddad邯花颳隵\uddb7쮹즻\udfbd겿\ue2c1ꯃ듅\ue8c7Ꟊꏋ볍뗏\uf2d1ꃓ뻕맗듙ﳛ냝闟迡蛣菥髧쫩菫裭탯英闳釵鷷觹\udcfb韽滿∁瀃清洇⨉栋愍猏朑礓猕瘗渙㈛", num));
				IL_0109:
				goto IL_00A3;
				IL_01B2:
				if (false)
				{
				}
				return pdfNewPage;
			}
			}
		}

		// Token: 0x060068ED RID: 26861 RVA: 0x0054CFBC File Offset: 0x0054BFBC
		private void ᜀ(PdfPageWidget A_0)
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
			throw new NotImplementedException();
		}

		// Token: 0x060068EE RID: 26862 RVA: 0x0054CFFC File Offset: 0x0054BFFC
		private PdfSection ᜀ(bool A_0)
		{
			PdfSectionCollection sections;
			for (;;)
			{
				sections = this.ᜀ.Sections;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						if (sections.Count == 0)
						{
							goto IL_003C;
						}
						goto IL_008A;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003C;
						default:
							goto IL_0082;
						}
						break;
					case 2:
						num = 3;
						continue;
					case 3:
						if (A_0)
						{
							num = 1;
							continue;
						}
						goto IL_0046;
					}
					break;
					IL_003C:
					num = 2;
				}
			}
			IL_0046:
			return null;
			IL_0082:
			if (false)
			{
			}
			return sections.Add();
			IL_008A:
			return sections[sections.Count - 1];
		}

		// Token: 0x060068EF RID: 26863 RVA: 0x0054D0A4 File Offset: 0x0054C0A4
		internal void ᜀ(PageAddedEventArgs A_0)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					if (true)
					{
					}
					this.ᜁ(this, A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				if (this.ᜁ == null)
				{
					break;
				}
				num = 2;
			}
		}

		// Token: 0x060068F0 RID: 26864 RVA: 0x0054D124 File Offset: 0x0054C124
		internal PdfPageBase ᜀ(spr\u2586 A_0, PdfPageBase A_1, List<spr\u2077> A_2)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 12;
				PdfNewPage pdfNewPage;
				for (;;)
				{
					PdfTemplate pdfTemplate;
					sprᩏ sprᩏ;
					PdfSection pdfSection;
					SizeF size;
					spr\u2077 spr_u;
					switch (num2)
					{
					case 0:
					{
						if (A_1 == null)
						{
							num2 = 9;
							continue;
						}
						bool flag = this.ᜀ(A_1);
						num2 = 5;
						continue;
					}
					case 1:
						if (pdfTemplate != null)
						{
							num2 = 23;
							continue;
						}
						goto IL_049A;
					case 2:
						if (sprᩏ.ᜃ().Length > 0)
						{
							num2 = 20;
							continue;
						}
						num2 = 14;
						continue;
					case 3:
						goto IL_0288;
					case 4:
						goto IL_0498;
					case 5:
					{
						bool flag;
						if (flag)
						{
							num2 = 25;
							continue;
						}
						pdfSection = this.ᜀ.Sections.Add();
						PdfPageSettings pageSettings = pdfSection.PageSettings;
						pageSettings.Size = A_1.Size;
						pageSettings.Orientation = A_1.Orientation;
						pageSettings.Rotate = A_1.Rotation;
						pageSettings.Margins.All = 0f;
						pageSettings.Origin = A_1.Origin;
						num2 = 6;
						continue;
					}
					case 6:
						goto IL_0184;
					case 7:
						pdfNewPage.Canvas.DrawTemplate(pdfTemplate, PointF.Empty, (size.Height == 0f) ? pdfTemplate.Size : size);
						num2 = 15;
						continue;
					case 8:
						pdfNewPage.Contents.ᜃ(A_1.Contents.ᜂ(0));
						pdfNewPage.Dictionary.ᜁ(PdfNamedAction.b("\uda87\uef89ﾋ\ue18d\ue58f\ue091\uf793\uf395\ueb97", num), A_1.GetResources());
						num2 = 24;
						continue;
					case 9:
						goto IL_046F;
					case 10:
						pdfNewPage.Canvas.DrawTemplate(pdfTemplate, PointF.Empty, (size.Height == 0f) ? pdfTemplate.Size : size);
						num2 = 4;
						continue;
					case 11:
						goto IL_00AF;
					case 13:
						IL_02C6:
						spr_u = A_1.Dictionary.ᜈ(PdfNamedAction.b("얇\uef89\ue88b\ue78d\uf18f킑ﮓ\uee95", num)) as spr\u2077;
						num2 = 22;
						continue;
					case 14:
						if (A_1.Contents.ᜈ() > 0)
						{
							num2 = 8;
							continue;
						}
						num2 = 10;
						continue;
					case 15:
						goto IL_0485;
					case 16:
						pdfNewPage.Dictionary.ᜁ(PdfNamedAction.b("쮇\uf889\ue38bﺍ튏\ufd91\uec93", num), spr_u);
						num2 = 3;
						continue;
					case 17:
						if (A_1.Dictionary.ᜆ(PdfNamedAction.b("얇\uef89\ue88b\ue78d\uf18f킑ﮓ\uee95", num)))
						{
							num2 = 13;
							continue;
						}
						goto IL_01CF;
					case 18:
						goto IL_0184;
					case 19:
						if (spr_u != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0288;
					case 20:
						num2 = 1;
						continue;
					case 21:
						goto IL_01CF;
					case 22:
						if (spr_u != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_01CF;
					case 23:
						num2 = 7;
						continue;
					case 24:
						goto IL_0125;
					case 25:
						pdfSection = this.ᜀ(true);
						num2 = 18;
						continue;
					case 26:
					{
						pdfNewPage.Dictionary.ᜁ(PdfNamedAction.b("얇\uef89\ue88b\ue78d\uf18f킑ﮓ\uee95", num), spr_u);
						float num3 = (spr_u.ᜂ(2) as spr\u22BC).ᜂ();
						float num4 = (spr_u.ᜂ(3) as spr\u22BC).ᜂ();
						size = new SizeF(num3, num4);
						num2 = 21;
						continue;
					}
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 0;
					continue;
					IL_0184:
					pdfNewPage = pdfSection.ᜃ();
					spr_u = A_1.Dictionary.ᜈ(PdfNamedAction.b("쮇\uf889\ue38bﺍ튏\ufd91\uec93", num)) as spr\u2077;
					num2 = 19;
					continue;
					IL_01CF:
					pdfTemplate = A_1.\u1712();
					sprᩏ = pdfTemplate.ᜁ;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02C6;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					IL_0288:
					size = pdfNewPage.Size;
					num2 = 17;
				}
				IL_00AF:
				throw new ArgumentNullException(PdfNamedAction.b("\ue487\uee89좋\ue18d\uf38f", num));
				IL_0125:
				goto IL_049A;
				IL_046F:
				throw new ArgumentNullException(PdfNamedAction.b("\uf887\ueb89\ueb8b\ueb8d", num));
				IL_0485:
				IL_0498:
				IL_049A:
				pdfNewPage.ᜀ(A_0, A_1, A_2);
				return pdfNewPage;
			}
			}
		}

		// Token: 0x060068F1 RID: 26865 RVA: 0x0054D5D8 File Offset: 0x0054C5D8
		private bool ᜀ(PdfPageBase A_0)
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
			return false;
		}

		// Token: 0x060068F2 RID: 26866 RVA: 0x0054D614 File Offset: 0x0054C614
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
			return new PdfDocumentPageCollection.ᜀ(this);
		}

		// Token: 0x040053B2 RID: 21426
		private PdfNewDocument ᜀ;

		// Token: 0x040053B3 RID: 21427
		private PageAddedEventHandler ᜁ;

		// Token: 0x02000DE3 RID: 3555
		private struct ᜀ : IEnumerator
		{
			// Token: 0x060068F3 RID: 26867 RVA: 0x0054D65C File Offset: 0x0054C65C
			internal ᜀ(PdfDocumentPageCollection A_0)
			{
				int num = 4;
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("\uf281\ue583\ue185\ued87즉\ue38b\ue28dﲏ\uf791\uf793\ue295\uf197\uf599\uf29b", num));
				}
				this.ᜀ = A_0;
				this.ᜁ = -1;
			}

			// Token: 0x060068F4 RID: 26868 RVA: 0x0054D69C File Offset: 0x0054C69C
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

			// Token: 0x060068F5 RID: 26869 RVA: 0x0054D6F0 File Offset: 0x0054C6F0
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

			// Token: 0x060068F6 RID: 26870 RVA: 0x0054D74C File Offset: 0x0054C74C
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

			// Token: 0x060068F7 RID: 26871 RVA: 0x0054D790 File Offset: 0x0054C790
			private void ᜀ()
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_008A;
					case 1:
						if (this.ᜁ < this.ᜀ.Count)
						{
							return;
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
							if (true)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 2:
						num = 1;
						continue;
					}
					if (this.ᜁ < 0)
					{
						break;
					}
					num = 2;
				}
				IL_0033:
				throw new IndexOutOfRangeException();
				IL_008A:
				goto IL_0033;
			}

			// Token: 0x040053B4 RID: 21428
			private PdfDocumentPageCollection ᜀ;

			// Token: 0x040053B5 RID: 21429
			private int ᜁ;
		}
	}
}
