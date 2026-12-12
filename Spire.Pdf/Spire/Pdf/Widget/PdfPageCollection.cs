using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Bookmarks;
using Spire.Pdf.General;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Implements routines for manipulation with loaded pages.
	/// </summary>
	// Token: 0x02000084 RID: 132
	public class PdfPageCollection : IEnumerable
	{
		/// <summary>
		/// Represents the  method that executes on a PdfNewDocument when a new page is created.
		/// </summary>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000424 RID: 1060 RVA: 0x00085C20 File Offset: 0x00084C20
		// (remove) Token: 0x06000425 RID: 1061 RVA: 0x00085CB4 File Offset: 0x00084CB4
		public event PageAddedEventHandler PageAdded
		{
			add
			{
				PageAddedEventHandler pageAddedEventHandler;
				PageAddedEventHandler pageAddedEventHandler2;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0078:
					if (pageAddedEventHandler != pageAddedEventHandler2)
					{
						goto IL_0053;
					}
					num = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_0042;
				}
				IL_0028:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0078;
				case 1:
					break;
				case 2:
					return;
				default:
					IL_0042:
					pageAddedEventHandler = this.ᜊ;
					num = 1;
					goto IL_0028;
				}
				IL_0053:
				pageAddedEventHandler2 = pageAddedEventHandler;
				PageAddedEventHandler pageAddedEventHandler3 = (PageAddedEventHandler)Delegate.Combine(pageAddedEventHandler2, value);
				pageAddedEventHandler = Interlocked.CompareExchange<PageAddedEventHandler>(ref this.ᜊ, pageAddedEventHandler3, pageAddedEventHandler2);
				num = 0;
				goto IL_0028;
			}
			remove
			{
				PageAddedEventHandler pageAddedEventHandler;
				PageAddedEventHandler pageAddedEventHandler2;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0078:
					if (pageAddedEventHandler != pageAddedEventHandler2)
					{
						goto IL_0053;
					}
					num = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_0042;
				}
				IL_0028:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0078;
				case 1:
					break;
				case 2:
					return;
				default:
					IL_0042:
					pageAddedEventHandler = this.ᜊ;
					num = 1;
					goto IL_0028;
				}
				IL_0053:
				pageAddedEventHandler2 = pageAddedEventHandler;
				PageAddedEventHandler pageAddedEventHandler3 = (PageAddedEventHandler)Delegate.Remove(pageAddedEventHandler2, value);
				pageAddedEventHandler = Interlocked.CompareExchange<PageAddedEventHandler>(ref this.ᜊ, pageAddedEventHandler3, pageAddedEventHandler2);
				num = 0;
				goto IL_0028;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00085D48 File Offset: 0x00084D48
		internal spr\u202B CrossTable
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
				return this.ᜁ;
			}
		}

		/// <summary>
		/// Get the Section Count.
		/// </summary>
		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00085D8C File Offset: 0x00084D8C
		public int SectionCount
		{
			get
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
				spr\u23E2 spr_u23E = this.ᜀ.Catalog.ᜈ(PdfNamedAction.b("\ud887\ueb89\ueb8b\ueb8d\ue38f", num));
				spr\u1C3E spr_u1C3E = this.ᜁ.ᜄ(spr_u23E) as spr\u1C3E;
				spr\u2077 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("쎇\ue389\ue88bﶍ", num)) as spr\u2077;
				return spr_u.ᜈ();
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00085E24 File Offset: 0x00084E24
		private spr\u2586 DocumentWidget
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
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x17000139 RID: 313
		public PdfPageBase this[int index]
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
		/// Gets the count.
		/// </summary>
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00085EAC File Offset: 0x00084EAC
		public int Count
		{
			get
			{
				int num = 17;
				for (;;)
				{
					IL_0009:
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00AC;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0009;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 2:
							if (this.ᜀ.Catalog != null)
							{
								num2 = 4;
								continue;
							}
							return 0;
						case 4:
							num2 = 5;
							continue;
						case 5:
							if (this.ᜁ != null)
							{
								num2 = 0;
								continue;
							}
							return 0;
						}
						if (this.ᜀ == null)
						{
							return 0;
						}
						if (true)
						{
						}
						num2 = 1;
					}
				}
				IL_00AC:
				spr\u23E2 spr_u23E = this.ᜀ.Catalog.ᜈ(PdfNamedAction.b("\udf8e\uf090\uf492\uf094\ue496", num));
				spr\u1C3E spr_u1C3E = this.ᜁ.ᜄ(spr_u23E) as spr\u1C3E;
				return this.ᜀ(spr_u1C3E);
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00085FAC File Offset: 0x00084FAC
		private Dictionary<spr\u1C3E, PdfPageBase> PageCache
		{
			get
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005C:
					this.ᜂ = new Dictionary<spr\u1C3E, PdfPageBase>();
					num = 1;
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_005A;
					case 1:
						goto IL_006F;
					}
					if (this.ᜂ != null)
					{
						goto IL_0071;
					}
					if (true)
					{
					}
					num = 0;
				}
				IL_005A:
				goto IL_005C;
				IL_006F:
				IL_0071:
				return this.ᜂ;
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x00086030 File Offset: 0x00085030
		internal PdfPageCollection(PdfDocumentBase A_0, spr\u202B A_1)
		{
			int num = 15;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue98c\ue08e\uf290\ue692\uf894\uf296\uf798\uef9a", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uee8cﶎﺐ\ue092\ue694쎖\uf898連\uf19c爵", num));
			}
			this.ᜀ = A_0;
			this.ᜁ = A_1;
		}

		/// <summary>
		/// Creates a new page and adds it to the collection.
		/// </summary>
		/// <returns>The created page.</returns>
		// Token: 0x0600042D RID: 1069 RVA: 0x0008608C File Offset: 0x0008508C
		public PdfPageBase Add()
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
			return this.Insert(this.Count);
		}

		/// <summary>
		/// Creates a new page of the specified size and adds it to the collection.
		/// </summary>
		/// <param name="size">The size of the new page.</param>
		/// <returns>The created page.</returns>
		// Token: 0x0600042E RID: 1070 RVA: 0x000860D4 File Offset: 0x000850D4
		public PdfPageBase Add(SizeF size)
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
			return this.Insert(this.Count, size);
		}

		/// <summary>
		/// Creates a new page of the specified size and with the specified margins
		/// and adds it to the collection.
		/// </summary>
		/// <param name="size">The size of the new page.</param>
		/// <param name="margins">The margins of the new page.</param>
		/// <returns>The created page.</returns>
		// Token: 0x0600042F RID: 1071 RVA: 0x0008611C File Offset: 0x0008511C
		public PdfPageBase Add(SizeF size, PdfMargins margins)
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
			return this.Insert(this.Count, size, margins);
		}

		/// <summary>
		/// Creates a new page of the specified size and with the specified margins
		/// and adds it to the collection.
		/// </summary>
		/// <param name="size">The size of the new page.</param>
		/// <param name="margins">The margins of the new page.</param>
		/// <param name="rotation">The rotation of the new page.</param>
		/// <returns>The created page.</returns>		
		// Token: 0x06000430 RID: 1072 RVA: 0x00086168 File Offset: 0x00085168
		public PdfPageBase Add(SizeF size, PdfMargins margins, PdfPageRotateAngle rotation)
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
			return this.Insert(this.Count, size, margins, rotation);
		}

		// Token: 0x06000431 RID: 1073 RVA: 0x000861B4 File Offset: 0x000851B4
		private PdfPageBase ᜀ(SizeF A_0, PdfMargins A_1, PdfPageRotateAngle A_2)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0068:
				num = 2;
				break;
			default:
				if (false)
				{
				}
				num = 0;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					num = 3;
					continue;
				case 2:
					goto IL_0070;
				case 3:
					goto IL_007B;
				}
				if (A_0.Width > A_0.Height)
				{
					goto IL_0068;
				}
				num = 1;
			}
			IL_0070:
			PdfPageOrientation pdfPageOrientation = PdfPageOrientation.Landscape;
			goto IL_007E;
			IL_007B:
			pdfPageOrientation = PdfPageOrientation.Portrait;
			IL_007E:
			PdfPageOrientation pdfPageOrientation2 = pdfPageOrientation;
			return this.Insert(this.Count, A_0, A_1, A_2, pdfPageOrientation2, true);
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00086254 File Offset: 0x00085254
		internal PdfPageBase ᜀ(SizeF A_0, PdfMargins A_1, PdfPageRotateAngle A_2, int A_3)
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
			return this.Insert(A_3, A_0, A_1, A_2);
		}

		/// <summary>
		/// Creates a new page of the specified size and with the specified margins
		/// and adds it to the collection.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="size">The size of the page.</param>
		/// <param name="margins">The margins of the page.</param>
		/// <param name="rotation">The rotation of the new page.</param>
		/// <param name="orientation">The orientation of the new page.</param>
		/// <returns>The created page.</returns>
		// Token: 0x06000433 RID: 1075 RVA: 0x0008629C File Offset: 0x0008529C
		public PdfPageBase Add(SizeF size, PdfMargins margins, PdfPageRotateAngle rotation, PdfPageOrientation orientation)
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
			return this.Insert(this.Count, size, margins, rotation, orientation, false);
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x000862EC File Offset: 0x000852EC
		internal PdfPageBase ᜀ(PdfDocumentBase A_0, PdfPageBase A_1, List<spr\u2077> A_2)
		{
			int num = 9;
			int num2 = 2;
			for (;;)
			{
				if (true)
				{
				}
				PdfNewPage pdfNewPage;
				switch (num2)
				{
				case 0:
					pdfNewPage.Dictionary.ᜀ(PdfNamedAction.b("쒆ﮈ\ue48aﶌ춎ﺐ\ueb92", num), A_1.Dictionary.ᜀ(this.CrossTable, PdfNamedAction.b("쒆ﮈ\ue48aﶌ춎ﺐ\ueb92", num), PdfNamedAction.b("힆\ue888力\ue88c\ue18e\ue590", num)) as spr\u2077);
					num2 = 3;
					continue;
				case 1:
					goto IL_00EB;
				case 3:
					return pdfNewPage;
				case 4:
					goto IL_013F;
				case 5:
					goto IL_0064;
				case 6:
					if (A_1 is PdfPageWidget)
					{
						num2 = 13;
						continue;
					}
					pdfNewPage = this.Add(A_1.Size, new PdfMargins(), A_1.Rotation) as PdfNewPage;
					num2 = 8;
					continue;
				case 7:
					goto IL_00FF;
				case 8:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FF;
					default:
						if (false)
						{
						}
						goto IL_013F;
					}
					break;
				case 9:
				{
					PdfTemplate pdfTemplate;
					pdfNewPage.Canvas.DrawTemplate(pdfTemplate, PointF.Empty);
					num2 = 1;
					continue;
				}
				case 10:
					goto IL_00E6;
				case 11:
				{
					PdfTemplate pdfTemplate;
					if (pdfTemplate != null)
					{
						num2 = 9;
						continue;
					}
					goto IL_00EB;
				}
				case 12:
				{
					if (A_1 == null)
					{
						num2 = 10;
						continue;
					}
					PdfTemplate pdfTemplate = A_1.\u1712();
					pdfNewPage = null;
					num2 = 6;
					continue;
				}
				case 13:
					pdfNewPage = this.ᜀ(A_1.Size, new PdfMargins(), A_1.Rotation) as PdfNewPage;
					num2 = 4;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				num2 = 12;
				continue;
				IL_00EB:
				pdfNewPage.ᜀ(A_0, A_1, A_2);
				num2 = 7;
				continue;
				IL_00FF:
				if (A_1.CropBox != RectangleF.Empty)
				{
					num2 = 0;
					continue;
				}
				return pdfNewPage;
				IL_013F:
				num2 = 11;
			}
			IL_0064:
			throw new ArgumentNullException(PdfNamedAction.b("\ueb86\ued88쾊\ue28c\uec8e", num));
			IL_00E6:
			throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue888\uec8a\ue88c", num));
		}

		// Token: 0x06000435 RID: 1077 RVA: 0x0008651C File Offset: 0x0008551C
		internal PdfPageBase ᜀ(spr\u2586 A_0, PdfPageBase A_1)
		{
			int num = 1;
			int num2 = 1;
			PdfNewPage pdfNewPage;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00DE;
				case 2:
				{
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					if (true)
					{
					}
					PdfTemplate pdfTemplate = A_1.\u1712();
					pdfNewPage = null;
					num2 = 6;
					continue;
				}
				case 3:
					goto IL_0050;
				case 4:
					pdfNewPage = this.ᜀ(A_1.Size, new PdfMargins(), A_1.Rotation) as PdfNewPage;
					num2 = 5;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0188;
					default:
						if (false)
						{
						}
						goto IL_0118;
					}
					break;
				case 6:
					if (A_1 is PdfPageWidget)
					{
						num2 = 4;
						continue;
					}
					pdfNewPage = this.Add(A_1.Size, new PdfMargins(), A_1.Rotation) as PdfNewPage;
					num2 = 7;
					continue;
				case 7:
					goto IL_0118;
				case 8:
				{
					PdfTemplate pdfTemplate;
					pdfNewPage.Canvas.DrawTemplate(pdfTemplate, PointF.Empty);
					num2 = 9;
					continue;
				}
				case 9:
					goto IL_00FF;
				case 10:
				{
					PdfTemplate pdfTemplate;
					if (pdfTemplate != null)
					{
						num2 = 8;
						continue;
					}
					goto IL_0188;
				}
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 2;
				continue;
				IL_0118:
				num2 = 10;
			}
			IL_0050:
			throw new ArgumentNullException(PdfNamedAction.b("\u137e\ue580잂\uea84\ue486", num));
			IL_00DE:
			throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue080\ue482\ue084", num));
			IL_00FF:
			IL_0188:
			pdfNewPage.ᜀ(A_0, A_1);
			return pdfNewPage;
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x000866BC File Offset: 0x000856BC
		internal void ᜀ(PdfNewPage A_0)
		{
			int num = 11;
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
				if (A_0 == null)
				{
					throw new ArgumentNullException(PdfNamedAction.b("麗\uea8a\uea8c\uea8e", num));
				}
				break;
			}
			PdfPageSettings pdfPageSettings = new PdfPageSettings(A_0.Size, A_0.Orientation, 0f);
			pdfPageSettings.Size = A_0.Size;
			pdfPageSettings.Margins = new PdfMargins
			{
				All = 40f
			};
			pdfPageSettings.Rotate = PdfPageRotateAngle.RotateAngle0;
			PdfSection pdfSection = this.ᜀ.Sections.Add();
			pdfSection.PageSettings = pdfPageSettings;
			pdfSection.ᜁ();
			pdfSection.ᜆ(A_0);
			spr\u1C3E spr_u1C3E = ((sprℓ)pdfSection).ᜀ() as spr\u1C3E;
			int num2;
			spr\u1C3E spr_u1C3E2 = this.ᜀ(this.Count, out num2, false);
			spr_u1C3E.ᜀ(PdfNamedAction.b("\ud988\uea8aﾌ\uea8eﾐ\ue792", num), new spr\u1736(spr_u1C3E2));
			spr\u2077 spr_u = this.ᜁ(spr_u1C3E2);
			spr_u.ᜀ(num2, new spr\u1736(spr_u1C3E));
			this.ᜅ(spr_u1C3E2);
			spr_u1C3E = ((sprℓ)A_0).ᜀ() as spr\u1C3E;
			this.PageCache[spr_u1C3E] = A_0;
			A_0.Canvas.ColorSpace = (this.ᜀ as spr\u2586).ColorSpace;
			A_0.Canvas.Layer.Colorspace = (this.ᜀ as spr\u2586).ColorSpace;
		}

		/// <summary>
		/// Creates a new page and inserts it at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <returns>The created page.</returns>
		// Token: 0x06000437 RID: 1079 RVA: 0x00086830 File Offset: 0x00085830
		public PdfPageBase Insert(int index)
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
				if (this.ᜀ.PageSettings != null)
				{
					return this.Insert(index, this.ᜀ.PageSettings, false);
				}
				break;
			}
			if (true)
			{
			}
			return this.Insert(index, SizeF.Empty);
		}

		/// <summary>
		/// Creates a new page and inserts it at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="size">The size of the page.</param>
		/// <returns>The created page.</returns>
		// Token: 0x06000438 RID: 1080 RVA: 0x0008689C File Offset: 0x0008589C
		public PdfPageBase Insert(int index, SizeF size)
		{
			PdfMargins pdfMargins;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005E:
				pdfMargins = this.ᜀ.PageSettings.Margins;
				num = 2;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				goto IL_0042;
			}
			for (;;)
			{
				IL_0030:
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 1:
					if (this.ᜀ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0079;
				case 2:
					goto IL_0077;
				}
				goto IL_0042;
			}
			IL_005C:
			goto IL_005E;
			IL_0077:
			IL_0079:
			return this.Insert(index, size, pdfMargins);
			IL_0042:
			pdfMargins = null;
			num = 1;
			goto IL_0030;
		}

		/// <summary>
		/// Creates a new page and inserts it at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="size">The size of the page.</param>
		/// <param name="margins">The margins of the page.</param>
		/// <returns>The created page.</returns>
		// Token: 0x06000439 RID: 1081 RVA: 0x0008692C File Offset: 0x0008592C
		public PdfPageBase Insert(int index, SizeF size, PdfMargins margins)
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
			PdfPageRotateAngle pdfPageRotateAngle = PdfPageRotateAngle.RotateAngle0;
			return this.Insert(index, size, margins, pdfPageRotateAngle);
		}

		/// <summary>
		/// Creates a new page and inserts it at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="size">The size of the page.</param>
		/// <param name="margins">The margins of the page.</param>
		/// <param name="rotation">The rotation of the new page.</param>
		/// <returns>The created page.</returns>
		// Token: 0x0600043A RID: 1082 RVA: 0x00086974 File Offset: 0x00085974
		public PdfPageBase Insert(int index, SizeF size, PdfMargins margins, PdfPageRotateAngle rotation)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0060:
				num = 0;
				break;
			default:
				if (false)
				{
				}
				num = 3;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0068;
				case 1:
					if (true)
					{
					}
					num = 2;
					continue;
				case 2:
					goto IL_007B;
				}
				if (size.Width > size.Height)
				{
					goto IL_0060;
				}
				num = 1;
			}
			IL_0068:
			PdfPageOrientation pdfPageOrientation = PdfPageOrientation.Landscape;
			goto IL_007E;
			IL_007B:
			pdfPageOrientation = PdfPageOrientation.Portrait;
			IL_007E:
			PdfPageOrientation pdfPageOrientation2 = pdfPageOrientation;
			return this.Insert(index, size, margins, rotation, pdfPageOrientation2, false);
		}

		/// <summary>
		/// Removes the page at the given specified index.
		/// </summary>
		/// <param name="index"> Index of the page.</param>
		// Token: 0x0600043B RID: 1083 RVA: 0x00086A10 File Offset: 0x00085A10
		public void RemoveAt(int index)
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
			PdfPageBase pdfPageBase = this.ᜀ(index);
			this.Remove(pdfPageBase);
		}

		/// <summary>
		/// Removes the specified page.
		/// </summary>
		/// <param name="page">The page to be remove.</param>
		// Token: 0x0600043C RID: 1084 RVA: 0x00086A5C File Offset: 0x00085A5C
		public void Remove(PdfPageBase page)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				spr\u1C3E spr_u1C3E2;
				spr\u1C3E spr_u1C3E4;
				spr\u2077 spr_u3;
				for (;;)
				{
					int num2 = this.IndexOf(page);
					bool flag = this.ᜀ is spr\u2586;
					PdfDocumentBase pdfDocumentBase = this.ᜀ;
					Dictionary<PdfPageBase, object> dictionary = pdfDocumentBase.ᜠ();
					bool flag2 = dictionary != null;
					int num3 = 26;
					for (;;)
					{
						int num4;
						PdfBookmarkCollection pdfBookmarkCollection;
						PdfDestination pdfDestination;
						switch (num3)
						{
						case 0:
							num4 = 0;
							num3 = 16;
							continue;
						case 1:
							goto IL_03F1;
						case 2:
							if (flag)
							{
								num3 = 21;
								continue;
							}
							goto IL_03F1;
						case 3:
							if (dictionary.ContainsKey(page))
							{
								num3 = 11;
								continue;
							}
							goto IL_037D;
						case 4:
						{
							List<object> list;
							if (num4 >= list.Count)
							{
								num3 = 18;
								continue;
							}
							PdfBookmarkWidget pdfBookmarkWidget = list[num4] as PdfBookmarkWidget;
							pdfBookmarkCollection = pdfBookmarkWidget;
							pdfDestination = null;
							spr\u1C3E spr_u1C3E = pdfBookmarkCollection.Dictionary;
							num3 = 23;
							continue;
						}
						case 5:
							if (num2 == 0)
							{
								num3 = 7;
								continue;
							}
							goto IL_0453;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01CF;
							default:
							{
								if (false)
								{
								}
								spr\u2077 spr_u;
								spr_u.ᜂ(new spr\u1736(spr_u1C3E2));
								num3 = 12;
								continue;
							}
							}
							break;
						case 7:
							num3 = 22;
							continue;
						case 8:
						{
							spr\u2077 spr_u;
							spr_u.ᜂ(new spr\u1736(spr_u1C3E2));
							num3 = 24;
							continue;
						}
						case 9:
							goto IL_037D;
						case 10:
							pdfBookmarkCollection.Dictionary.ᜀ(PdfNamedAction.b("춋", num), pdfDestination);
							num3 = 25;
							continue;
						case 11:
						{
							if (true)
							{
							}
							List<object> list = dictionary[page] as List<object>;
							num3 = 9;
							continue;
						}
						case 12:
							goto IL_02FD;
						case 13:
							goto IL_025D;
						case 14:
						{
							List<object> list = null;
							num3 = 3;
							continue;
						}
						case 15:
						{
							spr\u1736 spr_u2;
							spr\u1C3E spr_u1C3E3 = spr_u2.ᜅ() as spr\u1C3E;
							spr\u2077 spr_u = spr_u1C3E3.ᜈ(PdfNamedAction.b("좋", num)) as spr\u2077;
							num3 = 19;
							continue;
						}
						case 16:
							goto IL_025D;
						case 17:
						{
							spr\u202B spr_u202B = this.ᜁ;
							spr\u2077 spr_u = spr_u202B.ᜊ().ᜈ(PdfNamedAction.b("쎋ﺍ\uf58fﲑ햓\uf595\uec97\uf399\uf39b\uf09d", num)) as spr\u2077;
							goto IL_01CF;
						}
						case 18:
							goto IL_03D1;
						case 19:
						{
							spr\u2077 spr_u;
							if (spr_u != null)
							{
								num3 = 8;
								continue;
							}
							goto IL_0453;
						}
						case 20:
						{
							spr\u1736 spr_u2;
							if (spr\u1736.ᜀ(spr_u2, null))
							{
								num3 = 15;
								continue;
							}
							goto IL_0453;
						}
						case 21:
							pdfDocumentBase.Bookmarks.ᜇ();
							num3 = 1;
							continue;
						case 22:
							if (flag)
							{
								num3 = 17;
								continue;
							}
							goto IL_0453;
						case 23:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("춋", num)) != null)
							{
								num3 = 10;
								continue;
							}
							goto IL_039E;
						}
						case 24:
							goto IL_031C;
						case 25:
							goto IL_039E;
						case 26:
							if (flag2)
							{
								num3 = 14;
								continue;
							}
							goto IL_03F1;
						case 27:
						{
							List<object> list;
							if (list != null)
							{
								num3 = 0;
								continue;
							}
							goto IL_03D1;
						}
						case 28:
						{
							spr\u2077 spr_u;
							if (spr_u != null)
							{
								num3 = 6;
								continue;
							}
							spr\u202B spr_u202B;
							spr\u1736 spr_u2 = spr_u202B.ᜊ().ᜈ(PdfNamedAction.b("쎋ﺍ\uf58fﲑ햓\uf595\uec97\uf399\uf39b\uf09d", num)) as spr\u1736;
							num3 = 20;
							continue;
						}
						}
						break;
						IL_01CF:
						num3 = 28;
						continue;
						IL_025D:
						num3 = 4;
						continue;
						IL_037D:
						num3 = 27;
						continue;
						IL_039E:
						pdfBookmarkCollection.Dictionary.ᜀ(PdfNamedAction.b("좋\ueb8d\ue38f\ue691", num), pdfDestination);
						num4++;
						num3 = 13;
						continue;
						IL_03D1:
						num3 = 2;
						continue;
						IL_03F1:
						spr_u1C3E2 = ((sprℓ)page).ᜀ() as spr\u1C3E;
						int num5;
						spr_u1C3E4 = this.ᜀ(num2, out num5, true);
						spr_u1C3E2.ᜀ(PdfNamedAction.b("\udc8b\uef8d\ue28f\uf791望\ue295", num), new spr\u1736(spr_u1C3E4));
						spr_u3 = this.ᜁ(spr_u1C3E4);
						num3 = 5;
					}
				}
				IL_02FD:
				IL_031C:
				IL_0453:
				spr_u3.ᜂ(new spr\u1736(spr_u1C3E2));
				this.ᜃ(spr_u1C3E4);
				return;
			}
			}
		}

		/// <summary>
		/// ReArrange the Pages in the Loaded Document.
		/// </summary>
		/// <param name="orderArray">The page sequence to arrange the pages.</param>
		// Token: 0x0600043D RID: 1085 RVA: 0x00086ED4 File Offset: 0x00085ED4
		public void ReArrange(int[] orderArray)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					int[] array = new int[orderArray.Length];
					int[] array2 = new int[orderArray.Length];
					int[] array3 = new int[orderArray.Length];
					int num2 = 0;
					int num3 = orderArray.Length;
					int num4 = num3;
					int count = this.Count;
					int num5 = 0;
					int num6 = 0;
					int num7 = 0;
					int num8 = 57;
					for (;;)
					{
						int num9;
						spr\u2077 spr_u;
						int num11;
						int num13;
						int num14;
						int num15;
						spr\u1C3E spr_u1C3E;
						List<long> list;
						spr\u1A7C spr_u1A7C;
						int num17;
						int num19;
						spr\u1C3E spr_u1C3E5;
						spr\u1736[] array4;
						spr\u1736[] array5;
						spr\u1736 spr_u7;
						spr\u2077 spr_u8;
						int num26;
						int num27;
						int num28;
						switch (num8)
						{
						case 0:
							goto IL_0D79;
						case 1:
							num9 = 0;
							num8 = 70;
							continue;
						case 2:
						{
							PdfPageCollection.ᜇ = spr_u.ᜈ();
							spr_u.ᜀ(orderArray);
							int num10 = num11 - orderArray.Length;
							num8 = 55;
							continue;
						}
						case 3:
						{
							int num12;
							if (num12 >= array2.Length)
							{
								num8 = 23;
								continue;
							}
							num13 = num12 + 1;
							num8 = 65;
							continue;
						}
						case 4:
							if (PdfPageCollection.ᜈ == 1)
							{
								num8 = 46;
								continue;
							}
							return;
						case 5:
							goto IL_0665;
						case 6:
							goto IL_0FF4;
						case 7:
							if (orderArray[num7] >= this.Count)
							{
								num8 = 49;
								continue;
							}
							num7++;
							num8 = 91;
							continue;
						case 8:
							goto IL_0DDE;
						case 9:
							num6++;
							array[num14] = 1;
							array2[num2] = num14;
							num2++;
							num8 = 97;
							continue;
						case 10:
						{
							int count2 = this.Count;
							PdfPageBase pdfPageBase = this.ᜀ(orderArray[num15]);
							this.ᜃ.Pages.ᜀ(this.ᜃ, pdfPageBase);
							num8 = 0;
							continue;
						}
						case 11:
							goto IL_08CD;
						case 12:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("㍽\ue57f\ue681\ued83\ue785쪇\ue589\uf48b", num)))
							{
								num8 = 67;
								continue;
							}
							goto IL_0FF4;
						case 13:
							goto IL_0BBE;
						case 14:
							this.ᜄ = 1;
							num8 = 103;
							continue;
						case 15:
							goto IL_0B87;
						case 16:
							goto IL_07FE;
						case 17:
						{
							int num12;
							num12++;
							num8 = 22;
							continue;
						}
						case 18:
						{
							int num16;
							num16++;
							num8 = 13;
							continue;
						}
						case 19:
							goto IL_0E57;
						case 20:
						{
							list.Add(spr_u1A7C.ᜀ);
							spr\u1C3E spr_u1C3E2;
							spr_u.ᜀ(num11, this.ᜁ(spr_u1C3E2).ᜂ(num17));
							num11++;
							num8 = 69;
							continue;
						}
						case 21:
							goto IL_05D2;
						case 22:
							goto IL_09B4;
						case 23:
						{
							num5 = array2[0];
							PdfPageCollection.ᜅ = num5;
							int num18 = num6;
							num8 = 42;
							continue;
						}
						case 24:
						{
							int num16;
							if (num16 >= num3)
							{
								num8 = 54;
								continue;
							}
							num14 = num16 + 1;
							num8 = 74;
							continue;
						}
						case 25:
							goto IL_0FF4;
						case 26:
							goto IL_0A48;
						case 27:
							goto IL_0217;
						case 28:
						{
							int num12 = 0;
							num8 = 105;
							continue;
						}
						case 29:
						{
							spr\u1C3E spr_u1C3E3;
							spr\u2077 spr_u2 = spr_u1C3E3.ᜈ(PdfNamedAction.b("㍽\ue57f\ue681\ued83\ue785쪇\ue589\uf48b", num)) as spr\u2077;
							spr_u1C3E.ᜁ(PdfNamedAction.b("㍽\ue57f\ue681\ued83\ue785쪇\ue589\uf48b", num), spr_u2);
							num8 = 6;
							continue;
						}
						case 30:
						{
							spr\u1C3E spr_u1C3E2;
							if (num17 >= this.ᜁ(spr_u1C3E2).ᜈ())
							{
								num8 = 80;
								continue;
							}
							spr\u2077 spr_u3;
							spr\u1C3E spr_u1C3E4 = (spr_u3.ᜂ(num17) as spr\u1736).ᜅ() as spr\u1C3E;
							spr_u1A7C = (spr_u3.ᜂ(num17) as spr\u1736).ᜁ();
							num8 = 68;
							continue;
						}
						case 31:
							if (num19 >= spr_u.ᜈ())
							{
								num8 = 99;
								continue;
							}
							spr_u1A7C = (spr_u.ᜂ(num19) as spr\u1736).ᜁ();
							list.Add(spr_u1A7C.ᜀ);
							num19++;
							num8 = 85;
							continue;
						case 32:
						{
							int num12;
							int num20 = array2[num12];
							array2[num12] = array2[num13];
							array2[num13] = num20;
							num8 = 66;
							continue;
						}
						case 33:
							if (num13 >= array2.Length)
							{
								num8 = 17;
								continue;
							}
							num8 = 60;
							continue;
						case 34:
							spr_u1C3E5.ᜀ(PdfNamedAction.b("㵽\uef7f\uf781\uea83\uf285", num), 0);
							num8 = 87;
							continue;
						case 35:
							if (!list.Contains(spr_u1A7C.ᜀ))
							{
								num8 = 95;
								continue;
							}
							goto IL_0E40;
						case 36:
							num8 = 43;
							continue;
						case 37:
							num8 = 78;
							continue;
						case 38:
							goto IL_045A;
						case 39:
							if (num7 >= orderArray.Length)
							{
								num8 = 81;
								continue;
							}
							num8 = 7;
							continue;
						case 40:
							goto IL_0889;
						case 41:
							goto IL_0217;
						case 42:
						{
							if (num3 > count)
							{
								num8 = 92;
								continue;
							}
							int num21 = num5;
							int num22 = 0;
							num8 = 11;
							continue;
						}
						case 43:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("㵽\uf27f\ued81\uf483쒅\ue787\uf289", num)))
							{
								num8 = 58;
								continue;
							}
							goto IL_045A;
						case 44:
							goto IL_0665;
						case 45:
						{
							int num18;
							int num23;
							if (num23 >= num18)
							{
								num8 = 37;
								continue;
							}
							int count3 = this.Count;
							int num24;
							PdfPageBase pdfPageBase2 = this.ᜀ(orderArray[num24]);
							this.ᜃ.Pages.ᜀ(this.ᜃ, pdfPageBase2);
							array3[num24] = 1;
							num24++;
							num23++;
							num8 = 40;
							continue;
						}
						case 46:
						{
							spr\u2077 spr_u5;
							spr\u1736 spr_u4 = spr_u5.ᜂ(0) as spr\u1736;
							spr\u1A7C spr_u1A7C2 = spr_u4.ᜁ();
							long num25 = spr_u1A7C2.ᜀ;
							spr\u2077 spr_u6 = spr_u1C3E5.ᜈ(PdfNamedAction.b("㕽\ue97f\ue681\uf783", num)) as spr\u2077;
							array4 = new spr\u1736[spr_u6.ᜈ()];
							array5 = new spr\u1736[spr_u6.ᜈ()];
							spr\u1C3E spr_u1C3E6 = spr_u4.ᜅ() as spr\u1C3E;
							spr_u7 = spr_u1C3E6.ᜈ(PdfNamedAction.b("\u2e7d\ue17f\uf081\ue183\ue885ﲇ", num)) as spr\u1736;
							spr_u8 = new spr\u2077();
							num26 = 0;
							num8 = 104;
							continue;
						}
						case 47:
						{
							PdfPageCollection.ᜇ = spr_u8.ᜈ();
							spr\u1C3E spr_u1C3E7;
							spr_u1C3E7.ᜁ(PdfNamedAction.b("㕽\ue97f\ue681\uf783", num), spr_u8);
							spr_u1C3E7.ᜀ(PdfNamedAction.b("㵽\uef7f\uf781\uea83\uf285", num), orderArray.Length);
							num8 = 64;
							continue;
						}
						case 48:
							goto IL_0E40;
						case 49:
							goto IL_0531;
						case 50:
							if (array3[num15] == 0)
							{
								num8 = 10;
								continue;
							}
							goto IL_0D79;
						case 51:
						{
							spr\u1C3E spr_u1C3E4;
							if (spr_u1C3E4.ᜈ(PdfNamedAction.b("⩽勵\uf281\ue183", num)).ToString() == PdfNamedAction.b("兽큿\ue381\ue383\ue385", num))
							{
								num8 = 94;
								continue;
							}
							goto IL_0E40;
						}
						case 52:
						{
							int num10;
							if (num9 >= num10)
							{
								num8 = 19;
								continue;
							}
							goto IL_0A01;
						}
						case 53:
							if (this.ᜄ == 1)
							{
								num8 = 28;
								continue;
							}
							goto IL_0840;
						case 54:
							num8 = 53;
							continue;
						case 55:
						{
							int num10;
							if (num10 != 0)
							{
								num8 = 1;
								continue;
							}
							goto IL_0E57;
						}
						case 56:
							if (num14 >= num3)
							{
								num8 = 18;
								continue;
							}
							num8 = 59;
							continue;
						case 57:
							goto IL_0F34;
						case 58:
						{
							spr\u2077 spr_u9 = spr_u1C3E.ᜈ(PdfNamedAction.b("㵽\uf27f\ued81\uf483쒅\ue787\uf289", num)) as spr\u2077;
							spr_u1C3E.ᜁ(PdfNamedAction.b("㵽\uf27f\ued81\uf483쒅\ue787\uf289", num), spr_u9);
							num8 = 38;
							continue;
						}
						case 59:
						{
							int num16;
							if (orderArray[num16] == orderArray[num14])
							{
								num8 = 14;
								continue;
							}
							goto IL_037A;
						}
						case 60:
							if (array2[num13] != 0)
							{
								num8 = 101;
								continue;
							}
							goto IL_07EA;
						case 61:
						{
							if (num11 >= this.Count)
							{
								num8 = 2;
								continue;
							}
							PdfPageCollection.ᜈ = 1;
							spr\u1C3E spr_u1C3E2 = this.ᜀ(num11, out num27, true);
							spr\u2077 spr_u3 = spr_u1C3E2.ᜈ(PdfNamedAction.b("㕽\ue97f\ue681\uf783", num)) as spr\u2077;
							num17 = 0;
							num8 = 27;
							continue;
						}
						case 62:
							goto IL_0D53;
						case 63:
							goto IL_0B19;
						case 64:
							if (spr_u8.ᜈ() == 0)
							{
								num8 = 34;
								continue;
							}
							return;
						case 65:
							goto IL_07C6;
						case 66:
							goto IL_07EA;
						case 67:
						{
							spr\u2077 spr_u2 = spr_u1C3E.ᜈ(PdfNamedAction.b("㍽\ue57f\ue681\ued83\ue785쪇\ue589\uf48b", num)) as spr\u2077;
							spr_u1C3E.ᜁ(PdfNamedAction.b("㍽\ue57f\ue681\ued83\ue785쪇\ue589\uf48b", num), spr_u2);
							num8 = 25;
							continue;
						}
						case 68:
						{
							spr\u1C3E spr_u1C3E4;
							if (spr_u1C3E4.ᜈ(PdfNamedAction.b("⩽勵\uf281\ue183", num)).ToString() == PdfNamedAction.b("兽큿\ue381\ue383\ue385ﮇ", num))
							{
								num8 = 76;
								continue;
							}
							goto IL_0A48;
						}
						case 69:
							goto IL_0DC7;
						case 70:
							goto IL_05D2;
						case 71:
							goto IL_07C6;
						case 72:
							goto IL_0840;
						case 73:
							goto IL_0B19;
						case 74:
							goto IL_09DB;
						case 75:
						{
							spr\u1C3E spr_u1C3E3;
							if (spr_u1C3E3.ᜆ(PdfNamedAction.b("㵽\uf27f\ued81\uf483쒅\ue787\uf289", num)))
							{
								num8 = 79;
								continue;
							}
							goto IL_0B87;
						}
						case 76:
						{
							spr\u1C3E spr_u1C3E4;
							spr\u2077 spr_u10 = this.ᜁ(spr_u1C3E4);
							num28 = 0;
							num8 = 5;
							continue;
						}
						case 77:
							goto IL_09DB;
						case 78:
							goto IL_04F5;
						case 79:
						{
							spr\u1C3E spr_u1C3E3;
							spr\u2077 spr_u9 = spr_u1C3E3.ᜈ(PdfNamedAction.b("㵽\uf27f\ued81\uf483쒅\ue787\uf289", num)) as spr\u2077;
							spr_u1C3E.ᜁ(PdfNamedAction.b("㵽\uf27f\ued81\uf483쒅\ue787\uf289", num), spr_u9);
							num8 = 15;
							continue;
						}
						case 80:
						{
							int num29;
							num29++;
							if (true)
							{
							}
							num8 = 73;
							continue;
						}
						case 81:
						{
							spr\u23E2 spr_u23E = this.ᜀ.Catalog.ᜈ(PdfNamedAction.b("\u2e7d\ue17f\ue581\ue183\uf585", num));
							spr\u1C3E spr_u1C3E7 = this.ᜁ.ᜄ(spr_u23E) as spr\u1C3E;
							spr\u2077 spr_u5 = spr_u1C3E7.ᜈ(PdfNamedAction.b("㕽\ue97f\ue681\uf783", num)) as spr\u2077;
							spr_u5.ᜈ();
							this.ᜃ = this.ᜀ as spr\u2586;
							PdfPageCollection.ᜆ = this.Count;
							int num16 = 0;
							num8 = 89;
							continue;
						}
						case 82:
						{
							spr\u2077 spr_u10;
							if (num28 >= spr_u10.ᜈ())
							{
								num8 = 26;
								continue;
							}
							spr_u1A7C = (spr_u10.ᜂ(num28) as spr\u1736).ᜁ();
							num8 = 102;
							continue;
						}
						case 83:
							goto IL_08CD;
						case 84:
						{
							spr\u1C3E spr_u1C3E3;
							if (spr_u1C3E3.ᜆ(PdfNamedAction.b("㍽\ue57f\ue681\ued83\ue785쪇\ue589\uf48b", num)))
							{
								num8 = 29;
								continue;
							}
							goto IL_0FF4;
						}
						case 85:
							goto IL_07FE;
						case 86:
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("⩽勵\uf281\ue183", num)).ToString() == PdfNamedAction.b("兽큿\ue381\ue383\ue385ﮇ", num))
							{
								num8 = 36;
								continue;
							}
							num8 = 75;
							continue;
						case 87:
							return;
						case 88:
							if (num15 >= num4)
							{
								num8 = 72;
								continue;
							}
							num8 = 50;
							continue;
						case 89:
							goto IL_0BBE;
						case 90:
						{
							int num18;
							int num22;
							if (num22 >= num18)
							{
								num8 = 100;
								continue;
							}
							int count4 = this.Count;
							int num21;
							PdfPageBase pdfPageBase3 = this.ᜀ(orderArray[num21]);
							this.ᜃ.Pages.ᜀ(this.ᜃ, pdfPageBase3);
							array3[num21] = 1;
							num21++;
							int count5 = this.Count;
							num22++;
							num8 = 83;
							continue;
						}
						case 91:
							goto IL_0F34;
						case 92:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0A01;
							default:
							{
								if (false)
								{
								}
								int num24 = num5;
								int num23 = 0;
								num8 = 106;
								continue;
							}
							}
							break;
						case 93:
							goto IL_0D53;
						case 94:
							num8 = 35;
							continue;
						case 95:
						{
							list.Add(spr_u1A7C.ᜀ);
							spr\u1C3E spr_u1C3E2;
							spr_u.ᜀ(num11, this.ᜁ(spr_u1C3E2).ᜂ(num17));
							num11++;
							num8 = 48;
							continue;
						}
						case 96:
						{
							int num12;
							if (array2[num12] > array2[num13])
							{
								num8 = 32;
								continue;
							}
							goto IL_07EA;
						}
						case 97:
							goto IL_037A;
						case 98:
						{
							spr\u2077 spr_u6;
							if (num26 >= spr_u6.ᜈ())
							{
								num8 = 47;
								continue;
							}
							spr\u2077 spr_u9 = new spr\u2077();
							spr\u2077 spr_u2 = new spr\u2077();
							array4[num26] = spr_u6.ᜂ(num26) as spr\u1736;
							spr_u1C3E = array4[num26].ᜅ() as spr\u1C3E;
							spr\u1C3E spr_u1C3E3 = (spr_u1C3E.ᜈ(PdfNamedAction.b("\u2e7d\ue17f\uf081\ue183\ue885ﲇ", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							num8 = 86;
							continue;
						}
						case 99:
						{
							int num29 = 0;
							num8 = 63;
							continue;
						}
						case 100:
							goto IL_04F5;
						case 101:
							num8 = 96;
							continue;
						case 102:
							if (!list.Contains(spr_u1A7C.ᜀ))
							{
								num8 = 20;
								continue;
							}
							goto IL_0DC7;
						case 103:
							if (array[num14] == 0)
							{
								num8 = 9;
								continue;
							}
							goto IL_037A;
						case 104:
							goto IL_0DDE;
						case 105:
							goto IL_09B4;
						case 106:
							goto IL_0889;
						}
						break;
						IL_0217:
						num8 = 30;
						continue;
						IL_037A:
						num14++;
						num8 = 77;
						continue;
						IL_045A:
						num8 = 12;
						continue;
						IL_04F5:
						num15 = num5;
						num8 = 62;
						continue;
						IL_05D2:
						num8 = 52;
						continue;
						IL_0665:
						num8 = 82;
						continue;
						IL_07C6:
						num8 = 33;
						continue;
						IL_07EA:
						num13++;
						num8 = 71;
						continue;
						IL_07FE:
						num8 = 31;
						continue;
						IL_0840:
						spr_u1A7C = null;
						list = new List<long>();
						spr_u1C3E5 = this.ᜀ(0, out num27, true);
						spr_u = this.ᜁ(spr_u1C3E5);
						PdfPageCollection.ᜇ = spr_u.ᜈ();
						num11 = spr_u.ᜈ();
						num19 = 0;
						num8 = 16;
						continue;
						IL_0889:
						num8 = 45;
						continue;
						IL_08CD:
						num8 = 90;
						continue;
						IL_09B4:
						num8 = 3;
						continue;
						IL_09DB:
						num8 = 56;
						continue;
						IL_0A01:
						this.ᜃ(spr_u1C3E5);
						num9++;
						num8 = 21;
						continue;
						IL_0A48:
						num8 = 51;
						continue;
						IL_0B19:
						num8 = 61;
						continue;
						IL_0B87:
						num8 = 84;
						continue;
						IL_0BBE:
						num8 = 24;
						continue;
						IL_0D53:
						num8 = 88;
						continue;
						IL_0D79:
						num15++;
						num8 = 93;
						continue;
						IL_0DC7:
						num28++;
						num8 = 44;
						continue;
						IL_0DDE:
						num8 = 98;
						continue;
						IL_0E40:
						num17++;
						num8 = 41;
						continue;
						IL_0E57:
						num8 = 4;
						continue;
						IL_0F34:
						num8 = 39;
						continue;
						IL_0FF4:
						spr_u1C3E.ᜁ(PdfNamedAction.b("\u2e7d\ue17f\uf081\ue183\ue885ﲇ", num), spr_u7);
						array5[num26] = spr_u1C3E.ᜈ(PdfNamedAction.b("\u2e7d\ue17f\uf081\ue183\ue885ﲇ", num)) as spr\u1736;
						spr_u8.ᜃ(array4[num26]);
						num26++;
						num8 = 8;
					}
				}
				IL_0531:
				throw new ArgumentException(PdfNamedAction.b("⩽\ue87f\ue781ꒃ\uf685\ue987\ued89\ue98b꺍\ud98fﲑ\uf093\uf395\ue097몙\uf59b\ued9d肟첡쮣튥袧ﲩ춫슭\ud9af횱", num));
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x00087F30 File Offset: 0x00086F30
		private void ᜃ(spr\u1C3E A_0)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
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
							num2 = 2;
							continue;
						}
					}
					int num3 = this.ᜀ(A_0) - 1;
					A_0.ᜀ(PdfNamedAction.b("㵽\uef7f\uf781\uea83\uf285", num), num3);
					A_0 = spr\u202B.ᜂ(A_0.ᜈ(PdfNamedAction.b("\u2e7d\ue17f\uf081\ue183\ue885ﲇ", num))) as spr\u1C3E;
					if (true)
					{
					}
					num2 = 3;
					continue;
				}
				case 2:
					return;
				}
				IL_002B:
				num2 = 1;
				continue;
				goto IL_002B;
			}
		}

		/// <summary>
		/// Creates a new page and inserts it at the specified index.
		/// </summary>
		/// <param name="index">The index.</param>
		/// <param name="size">The size of the page.</param>
		/// <param name="margins">The margins of the page.</param>
		/// <param name="rotation">The rotation of the new page.</param>
		/// <param name="orientation">The orientation of the new page.</param>
		/// <returns>The created page.</returns>
		// Token: 0x0600043F RID: 1087 RVA: 0x00087FFC File Offset: 0x00086FFC
		public PdfPageBase Insert(int index, SizeF size, PdfMargins margins, PdfPageRotateAngle rotation, PdfPageOrientation orientation, bool existsPage)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (margins == null)
					{
						num = 2;
						continue;
					}
					goto IL_00B5;
				case 1:
					goto IL_007F;
				case 2:
					margins = new PdfMargins();
					margins.All = 40f;
					num = 3;
					continue;
				case 3:
					goto IL_007D;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B5;
					default:
						if (false)
						{
						}
						size = PdfPageSize.A4;
						num = 1;
						continue;
					}
					break;
				}
				if (size == SizeF.Empty)
				{
					if (true)
					{
					}
					num = 4;
					continue;
				}
				IL_007F:
				num = 0;
			}
			IL_007D:
			IL_00B5:
			PdfNewPage pdfNewPage = new PdfNewPage();
			PdfPageSettings pdfPageSettings = new PdfPageSettings(size, orientation, 0f);
			pdfNewPage.ᜄ = this.ᜁ;
			pdfPageSettings.Size = size;
			pdfPageSettings.Margins = margins;
			pdfPageSettings.Rotate = rotation;
			return this.Insert(index, pdfNewPage, pdfPageSettings, existsPage);
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00088100 File Offset: 0x00087100
		public PdfPageBase Insert(int index, PdfNewPage page, PdfPageSettings settings, bool existsPage)
		{
			PdfSection pdfSection;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B1:
				if (!(pdfSection.PageSettings.Size != settings.Size))
				{
					goto IL_007B;
				}
				num = 13;
				break;
			default:
				if (false)
				{
				}
				goto IL_0060;
			}
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					goto IL_0165;
				case 1:
					goto IL_0188;
				case 2:
					pdfSection = this.ᜀ.Sections[this.ᜀ.Sections.Count - 1];
					num = 1;
					continue;
				case 3:
					if (pdfSection != null)
					{
						num = 6;
						continue;
					}
					goto IL_0148;
				case 4:
					return page;
				case 5:
					this.ᜀ(pdfSection, index, page);
					num = 9;
					continue;
				case 6:
					num = 7;
					continue;
				case 7:
					goto IL_00B1;
				case 8:
					if (existsPage)
					{
						num = 10;
						continue;
					}
					num = 14;
					continue;
				case 9:
					goto IL_011B;
				case 10:
					pdfSection = this.ᜀ.Sections.Add(settings);
					pdfSection.ᜁ();
					num = 12;
					continue;
				case 11:
					if (!existsPage)
					{
						num = 5;
						continue;
					}
					this.ᜁ(pdfSection, index, page);
					num = 4;
					continue;
				case 12:
					goto IL_0143;
				case 13:
					goto IL_0148;
				case 14:
					if (this.ᜀ.Sections.Count > 0)
					{
						num = 2;
						continue;
					}
					goto IL_0188;
				}
				goto IL_0060;
				IL_0148:
				pdfSection = this.ᜀ.Sections.Add(settings);
				num = 0;
				continue;
				IL_0188:
				num = 3;
			}
			IL_011B:
			return page;
			IL_0143:
			goto IL_007B;
			IL_0165:
			if (true)
			{
			}
			goto IL_007B;
			IL_0060:
			pdfSection = null;
			num = 8;
			goto IL_001E;
			IL_007B:
			pdfSection.PageSettings = settings;
			pdfSection.ᜀ(page, false);
			num = 11;
			goto IL_001E;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000882F0 File Offset: 0x000872F0
		public PdfPageBase Insert(int index, PdfPageSettings settings, bool existsPage)
		{
			PdfNewPage pdfNewPage;
			for (;;)
			{
				PdfSection pdfSection = null;
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 7;
						continue;
					case 1:
						goto IL_00A1;
					case 2:
						return pdfNewPage;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0156;
						default:
							if (false)
							{
							}
							if (pdfSection != null)
							{
								num = 0;
								continue;
							}
							goto IL_00A1;
						}
						break;
					case 4:
						if (!existsPage)
						{
							num = 5;
							continue;
						}
						this.ᜁ(pdfSection, index, pdfNewPage);
						num = 11;
						continue;
					case 5:
						this.ᜀ(pdfSection, index, pdfNewPage);
						goto IL_0156;
					case 6:
						goto IL_0062;
					case 7:
						if (pdfSection.PageSettings.Size != settings.Size)
						{
							num = 1;
							continue;
						}
						goto IL_0062;
					case 8:
						goto IL_00C0;
					case 9:
						pdfSection = this.ᜀ.Sections[this.ᜀ.Sections.Count - 1];
						num = 8;
						continue;
					case 10:
						if (this.ᜀ.Sections.Count > 0)
						{
							num = 9;
							continue;
						}
						goto IL_00C0;
					case 11:
						return pdfNewPage;
					}
					break;
					IL_0062:
					pdfNewPage = new PdfNewPage();
					pdfNewPage.ᜄ = this.ᜁ;
					pdfSection.PageSettings = settings;
					pdfSection.ᜀ(pdfNewPage, false);
					num = 4;
					continue;
					IL_00A1:
					pdfSection = this.ᜀ.Sections.Add(settings);
					num = 6;
					continue;
					IL_00C0:
					num = 3;
					continue;
					IL_0156:
					if (true)
					{
					}
					num = 2;
				}
			}
			return pdfNewPage;
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000884A0 File Offset: 0x000874A0
		internal void ᜁ(PdfSection A_0, PdfPageBase A_1)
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
			this.ᜁ(A_0, this.Count, A_1);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000884EC File Offset: 0x000874EC
		internal void ᜁ(PdfSection A_0, int A_1, PdfPageBase A_2)
		{
			int num = 16;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			spr\u1C3E spr_u1C3E = ((sprℓ)A_0).ᜀ() as spr\u1C3E;
			int num2;
			spr\u1C3E spr_u1C3E2 = this.ᜀ(A_1, out num2, false);
			spr_u1C3E.ᜀ(PdfNamedAction.b("\ude8d\uf18f\ue091\uf193\uf895\uec97", num), new spr\u1736(spr_u1C3E2));
			spr\u2077 spr_u = this.ᜁ(spr_u1C3E2);
			spr_u.ᜀ(num2, new spr\u1736(spr_u1C3E));
			this.ᜅ(spr_u1C3E2);
			spr_u1C3E = ((sprℓ)A_2).ᜀ() as spr\u1C3E;
			this.PageCache[spr_u1C3E] = A_2;
			A_2.Canvas.ColorSpace = this.ᜀ.ColorSpace;
			A_2.Canvas.Layer.Colorspace = this.ᜀ.ColorSpace;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x000885C8 File Offset: 0x000875C8
		internal void ᜀ(PdfSection A_0, PdfPageBase A_1)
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
			this.ᜀ(A_0, this.Count, A_1);
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00088614 File Offset: 0x00087614
		internal void ᜀ(PdfSection A_0, int A_1, PdfPageBase A_2)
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
			((sprℓ)A_0).ᜀ();
			int num;
			spr\u1C3E spr_u1C3E = this.ᜀ(A_1, out num, false);
			this.ᜅ(spr_u1C3E);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00088668 File Offset: 0x00087668
		internal PdfPageBase ᜄ(spr\u1C3E A_0)
		{
			PdfPageBase pdfPageBase;
			for (;;)
			{
				IL_0020:
				Dictionary<spr\u1C3E, PdfPageBase> dictionary = this.PageCache;
				pdfPageBase = null;
				for (;;)
				{
					IL_0029:
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							pdfPageBase = new PdfPageWidget(this.ᜀ, this.ᜁ, A_0);
							dictionary[A_0] = pdfPageBase;
							num = 1;
							continue;
						case 1:
							return pdfPageBase;
						case 2:
							if (dictionary.ContainsKey(A_0))
							{
								num = 3;
								continue;
							}
							goto IL_0073;
						case 3:
							pdfPageBase = dictionary[A_0];
							num = 4;
							continue;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0029;
							default:
								if (false)
								{
								}
								goto IL_0073;
							}
							break;
						case 5:
							if (pdfPageBase == null)
							{
								num = 0;
								continue;
							}
							return pdfPageBase;
						}
						goto IL_0020;
						IL_0073:
						if (true)
						{
						}
						num = 5;
					}
				}
			}
			return pdfPageBase;
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00088740 File Offset: 0x00087740
		internal void ᜅ(spr\u1C3E A_0)
		{
			int num = 18;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0048;
				case 2:
					if (A_0 == null)
					{
						num2 = 1;
						continue;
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
						int num3 = this.ᜀ(A_0) + 1;
						A_0.ᜀ(PdfNamedAction.b("펏\ufd91\ue193\uf895\uec97", num), num3);
						A_0 = spr\u202B.ᜂ(A_0.ᜈ(PdfNamedAction.b("삏\uf391\ue693\uf395\uf697\uee99", num))) as spr\u1C3E;
						num2 = 3;
						continue;
					}
					}
					break;
				}
				IL_0035:
				num2 = 2;
				continue;
				IL_0033:
				goto IL_0035;
				goto IL_0033;
			}
			IL_0048:
			if (true)
			{
			}
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x0008880C File Offset: 0x0008780C
		internal void ᜀ(PageAddedEventArgs A_0)
		{
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0036;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					}
					goto Block_2;
				}
				if (this.ᜊ != null)
				{
					num = 0;
					continue;
				}
				return;
				IL_0036:
				this.ᜊ(this, A_0);
				num = 2;
			}
			Block_2:
			if (false)
			{
			}
		}

		/// <summary>
		/// Gets the index of the page in the document.
		/// </summary>
		/// <param name="page">The current page.</param>
		/// <returns>Index of the page in the document if exists, -1 otherwise.</returns>
		// Token: 0x06000449 RID: 1097 RVA: 0x0008888C File Offset: 0x0008788C
		public int IndexOf(PdfPageBase page)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					int num3;
					int count;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0078;
					case 1:
					{
						if (num3 >= count)
						{
							goto IL_0103;
						}
						PdfSection pdfSection = this.ᜀ.Sections[num3];
						num4 = pdfSection.ᜀ(page);
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					case 2:
						return num4;
					case 3:
					{
						if (num4 >= 0)
						{
							num2 = 7;
							continue;
						}
						PdfSection pdfSection;
						num5 += pdfSection.Count;
						num3++;
						num2 = 4;
						continue;
					}
					case 4:
						goto IL_00F3;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0103;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 6:
						return num4;
					case 7:
						num4 += num5;
						num2 = 2;
						continue;
					case 8:
						goto IL_00F3;
					}
					if (page == null)
					{
						num2 = 0;
						continue;
					}
					num4 = -1;
					num5 = 0;
					num3 = 0;
					count = this.ᜀ.Sections.Count;
					num2 = 8;
					continue;
					IL_00F3:
					num2 = 1;
					continue;
					IL_0103:
					num2 = 6;
				}
				IL_0078:
				throw new ArgumentNullException(PdfNamedAction.b("\ue08f\uf391\uf393\uf395", num));
			}
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000889E4 File Offset: 0x000879E4
		private PdfPageBase ᜀ(int A_0)
		{
			int num = 17;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				spr\u1C3E spr_u1C3E;
				for (;;)
				{
					int num2;
					spr_u1C3E = this.ᜀ(A_0, out num2, true);
					spr\u2077 spr_u = this.ᜁ(spr_u1C3E);
					int num3 = num2;
					int num4 = 0;
					int num5 = 0;
					for (;;)
					{
						string text;
						spr\u2077 spr_u2;
						switch (num5)
						{
						case 0:
							goto IL_00EA;
						case 1:
							if (!(text == PdfNamedAction.b("\udf8e\uf090\uf492\uf094\ue496", num)))
							{
								goto IL_0172;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016D;
							default:
								if (false)
								{
								}
								num5 = 4;
								continue;
							}
							break;
						case 2:
							if (spr_u2.ᜈ() > 0)
							{
								num5 = 5;
								continue;
							}
							goto IL_00EA;
						case 3:
							goto IL_0099;
						case 4:
							goto IL_016D;
						case 5:
							spr_u1C3E = this.ᜁ.ᜄ(spr_u2.ᜂ(num4)) as spr\u1C3E;
							num4++;
							num5 = 3;
							continue;
						}
						break;
						IL_00EA:
						spr_u1C3E = this.ᜁ.ᜄ(spr_u.ᜂ(num2)) as spr\u1C3E;
						text = (spr_u1C3E.ᜈ(PdfNamedAction.b("\udb8e\ue890\ue392\uf094", num)) as spr\u2017).ᜅ();
						num5 = 1;
						continue;
						IL_016D:
						num3++;
						spr_u1C3E = this.ᜁ.ᜄ(spr_u.ᜂ(num3)) as spr\u1C3E;
						spr_u2 = this.ᜁ(spr_u1C3E);
						num5 = 2;
					}
				}
				IL_0099:
				IL_0172:
				return this.ᜄ(spr_u1C3E);
			}
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00088B70 File Offset: 0x00087B70
		private bool ᜂ(spr\u1C3E A_0)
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
			int num = this.ᜀ(A_0);
			return num == 0;
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00088BB8 File Offset: 0x00087BB8
		private spr\u2077 ᜁ(spr\u1C3E A_0)
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("캄\uee86\ued88\uf88a", num));
			return this.ᜁ.ᜄ(spr_u23E) as spr\u2077;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00088C24 File Offset: 0x00087C24
		private int ᜀ(spr\u1C3E A_0)
		{
			int num = 11;
			spr\u22BC spr_u22BC;
			for (;;)
			{
				if (true)
				{
				}
				spr\u23E2 spr_u23E = A_0.ᜈ(PdfNamedAction.b("쪈\ue48a\uf88c\ue18e\ue590", num));
				spr_u22BC = this.ᜁ.ᜄ(spr_u23E) as spr\u22BC;
				int num2 = 0;
				for (;;)
				{
					IL_000B:
					switch (num2)
					{
					case 0:
						while (spr_u22BC == null)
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
								num2 = 1;
								goto IL_000B;
							}
						}
						num2 = 3;
						continue;
					case 1:
						goto IL_0089;
					case 2:
						goto IL_0097;
					case 3:
						num2 = 2;
						continue;
					}
					break;
				}
			}
			IL_0089:
			return 0;
			IL_0097:
			return spr_u22BC.ᜀ();
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00088CDC File Offset: 0x00087CDC
		private spr\u1C3E ᜀ(int A_0, out int A_1, bool A_2)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				spr\u1C3E spr_u1C3E2;
				for (;;)
				{
					int num3;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_01EE;
					case 1:
						goto IL_021F;
					case 2:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 4;
							continue;
						}
						spr\u2077 spr_u;
						spr\u1C3E spr_u1C3E = this.ᜁ.ᜄ(spr_u.ᜂ(num3)) as spr\u1C3E;
						num2 = 21;
						continue;
					}
					case 3:
						goto IL_01E1;
					case 4:
						num2 = 12;
						continue;
					case 5:
						if (!A_2)
						{
							num2 = 23;
							continue;
						}
						goto IL_0224;
					case 6:
					{
						num5 += num3;
						spr\u1C3E spr_u1C3E;
						spr_u1C3E2 = spr_u1C3E;
						spr\u2077 spr_u = this.ᜁ(spr_u1C3E2);
						num3 = -1;
						int num4 = spr_u.ᜈ();
						num2 = 19;
						continue;
					}
					case 7:
						goto IL_010A;
					case 8:
						if (A_0 > this.Count)
						{
							num2 = 24;
							continue;
						}
						goto IL_0273;
					case 10:
						if (A_0 < this.Count)
						{
							num2 = 22;
							continue;
						}
						A_1 = this.ᜁ(spr_u1C3E2).ᜈ();
						num2 = 1;
						continue;
					case 11:
						goto IL_00E2;
					case 12:
						goto IL_0189;
					case 13:
						if (A_0 == 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_0224;
					case 14:
						goto IL_010A;
					case 15:
						num2 = 8;
						continue;
					case 16:
						num2 = 25;
						continue;
					case 17:
						A_1 = num3;
						num2 = 11;
						continue;
					case 18:
					{
						int num6;
						if (A_0 < num5 + num6 + num3)
						{
							num2 = 6;
							continue;
						}
						num5 += num6 - 1;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02D4;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					case 19:
						goto IL_01EE;
					case 20:
						goto IL_02D4;
					case 21:
					{
						spr\u1C3E spr_u1C3E;
						if (this.ᜂ(spr_u1C3E))
						{
							num2 = 16;
							continue;
						}
						int num6 = this.ᜀ(spr_u1C3E);
						num2 = 18;
						continue;
					}
					case 22:
					{
						spr\u2077 spr_u = this.ᜁ(spr_u1C3E2);
						num3 = 0;
						int num4 = spr_u.ᜈ();
						num2 = 14;
						continue;
					}
					case 23:
						A_1 = 0;
						num2 = 3;
						continue;
					case 24:
						goto IL_026E;
					case 25:
						if (num5 + num3 == A_0)
						{
							num2 = 17;
							continue;
						}
						goto IL_01EE;
					}
					if (A_0 < 0)
					{
						num2 = 15;
						continue;
					}
					goto IL_0273;
					IL_010A:
					num2 = 2;
					continue;
					IL_01EE:
					num3++;
					num2 = 7;
					continue;
					IL_0224:
					num2 = 10;
					continue;
					IL_0273:
					spr\u23E2 spr_u23E = this.ᜀ.Catalog.ᜈ(PdfNamedAction.b("\udf8e\uf090\uf492\uf094\ue496", num));
					new spr\u1736(spr_u23E);
					spr_u1C3E2 = this.ᜁ.ᜄ(spr_u23E) as spr\u1C3E;
					num5 = 0;
					A_1 = this.ᜀ(spr_u1C3E2);
					num2 = 13;
					continue;
					IL_02D4:
					num2 = 5;
				}
				IL_00E2:
				IL_0189:
				return spr_u1C3E2;
				IL_01E1:
				if (true)
				{
				}
				IL_021F:
				return spr_u1C3E2;
				IL_026E:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue68eﾐ\uf792\uf094\uef96", num), PdfNamedAction.b("\udb8e戀\uf692떔ﺖ\uf798ﾚ\uf89c\ue79e膠킢춤좦\udca8잪즬辮펰횲閴삶킸쾺햼횾꿀\ue3c2뇄꿆ꃈ룊\uedcc뷎냐뷒닔닖\ue3d8ﯚ蛜\uefde\udae0쏢ꛤ裦鳨藪駬닮", num));
			}
			}
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0008904C File Offset: 0x0008804C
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
			return new PdfPageWidgetEnumerator(this);
		}

		// Token: 0x0400050E RID: 1294
		private PdfDocumentBase ᜀ;

		// Token: 0x0400050F RID: 1295
		private spr\u202B ᜁ;

		// Token: 0x04000510 RID: 1296
		private Dictionary<spr\u1C3E, PdfPageBase> ᜂ;

		// Token: 0x04000511 RID: 1297
		private spr\u2586 ᜃ;

		// Token: 0x04000512 RID: 1298
		private int ᜄ;

		// Token: 0x04000513 RID: 1299
		internal static int ᜅ;

		// Token: 0x04000514 RID: 1300
		internal static int ᜆ;

		// Token: 0x04000515 RID: 1301
		internal static int ᜇ;

		// Token: 0x04000516 RID: 1302
		internal static int ᜈ;

		// Token: 0x04000517 RID: 1303
		private int ᜉ;

		// Token: 0x04000518 RID: 1304
		private string \u2593\u00AD\u0094\u00A8;

		// Token: 0x04000519 RID: 1305
		private PageAddedEventHandler ᜊ;
	}
}
