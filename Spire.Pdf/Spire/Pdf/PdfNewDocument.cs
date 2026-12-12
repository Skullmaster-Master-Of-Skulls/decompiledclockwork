using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Spire.Pdf.Actions;
using Spire.Pdf.Attachments;
using Spire.Pdf.Bookmarks;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;
using Spire.Pdf.Widget;

namespace Spire.Pdf
{
	/// <summary>
	/// Represents a logic to create Pdf document.
	/// </summary>
	// Token: 0x02000DF3 RID: 3571
	public class PdfNewDocument : PdfDocumentBase
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>        
		// Token: 0x060069E9 RID: 27113 RVA: 0x0055DB30 File Offset: 0x0055CB30
		public PdfNewDocument()
		{
			sprᦄ sprᦄ = new sprᦄ();
			base.ᜀ(sprᦄ);
			this.ᜈ = new spr\u202B();
			this.ᜈ.ᜂ(this);
			base.ᜀ(this.ᜈ);
			spr\u21D8 spr_u21D = new spr\u21D8();
			base.ᜀ(spr_u21D);
			sprᦄ.ᜃ(spr_u21D);
			this.m_sections = new PdfSectionCollection(this);
			this.MPages = new PdfPageCollection(this, this.ᜈ);
			spr_u21D.ᜀ(this.m_sections);
		}

		// Token: 0x060069EA RID: 27114 RVA: 0x0055DBE8 File Offset: 0x0055CBE8
		internal new void ᜈ()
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
			PdfNewDocument.ᜂ = new object();
			PdfNewDocument.ᜁ = new spr\u22D1();
			PdfNewDocument.ᜀ = new PdfFont(PdfFontFamily.Helvetica, 8f);
			PdfNewDocument.ᜉ = PdfConformanceLevel.None;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="conformance">The conformance level.</param>
		/// <remarks>Not Supported under Medium Trust environment.</remarks>        
		// Token: 0x060069EB RID: 27115 RVA: 0x0055DC50 File Offset: 0x0055CC50
		public PdfNewDocument(PdfConformanceLevel conformance)
			: this()
		{
			PdfNewDocument.ᜉ = conformance;
			if (this.Conformance == PdfConformanceLevel.Pdf_A1B)
			{
				base.FileStructure.CrossReferenceType = PdfCrossReferenceType.CrossReferenceTable;
				base.FileStructure.Version = PdfVersion.Version1_4;
				this.ᜀ();
				return;
			}
			if (conformance == PdfConformanceLevel.Pdf_X1A2001)
			{
				base.FileStructure.Version = PdfVersion.Version1_3;
				base.FileStructure.CrossReferenceType = PdfCrossReferenceType.CrossReferenceTable;
				base.DocumentInformation.XmpMetadata.ToString();
				base.DocumentInformation.ᜀ();
				base.Catalog.ᜃ();
			}
		}

		/// <summary>
		/// Occurs when the document is being saved.
		/// </summary>
		/// <remarks>
		/// This event raised on saving the document. It will keep track of the save progress of the document.
		/// </remarks> 
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x060069EC RID: 27116 RVA: 0x0055DCDC File Offset: 0x0055CCDC
		// (remove) Token: 0x060069ED RID: 27117 RVA: 0x0055DD6C File Offset: 0x0055CD6C
		public event PdfNewDocument.ProgressEventHandler SaveProgress
		{
			add
			{
				for (;;)
				{
					this.ᜈ = Delegate.Combine(this.ᜈ, value) as PdfNewDocument.ProgressEventHandler;
					if (true)
					{
					}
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
								goto IL_0073;
							default:
								if (false)
								{
								}
								if (this.ᜈ != null)
								{
									num = 1;
									continue;
								}
								return;
							}
							break;
						case 1:
							goto IL_0073;
						case 2:
							return;
						}
						break;
						IL_0073:
						this.ᜁ();
						num = 2;
					}
				}
			}
			remove
			{
				for (;;)
				{
					this.ᜈ = Delegate.Remove(this.ᜈ, value) as PdfNewDocument.ProgressEventHandler;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_006B;
						case 1:
							return;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_006B;
							default:
								if (false)
								{
								}
								if (this.ᜈ == null)
								{
									num = 0;
									continue;
								}
								return;
							}
							break;
						}
						break;
						IL_006B:
						this.ᜂ();
						if (true)
						{
						}
						num = 1;
					}
				}
			}
		}

		/// <summary>
		/// Gets the root of the bookmark tree in the document.
		/// </summary>
		/// <value>A  object specifying the document's bookmarks. </value>
		/// <remarks>Creates an bookmark root instance
		/// if it's called for first time.</remarks>
		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x060069EE RID: 27118 RVA: 0x0055DDFC File Offset: 0x0055CDFC
		public override PdfBookmarkCollection Bookmarks
		{
			get
			{
				int num = 19;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009F;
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
							this.ᜄ = new PdfBookmarkCollection();
							base.Catalog.ᜀ(PdfNamedAction.b("\ude90\ue692\ue194ﮖ\uf098\uf59a\uf89c\uec9e", num), new spr\u1736(this.ᜄ));
							break;
						}
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					if (this.ᜄ != null)
					{
						break;
					}
					num2 = 1;
				}
				IL_009F:
				return this.ᜄ;
			}
		}

		/// <summary>
		/// Gets the attachments of the document.
		/// </summary>
		/// <value>The  object contains list of files which are attached in the PDF document.</value>
		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x060069EF RID: 27119 RVA: 0x0055DEB0 File Offset: 0x0055CEB0
		public override PdfAttachmentCollection Attachments
		{
			get
			{
				int num = 2;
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
							if (true)
							{
							}
							if (false)
							{
							}
							this.ᜃ = new PdfAttachmentCollection();
							base.Catalog.ᜁ().ᜀ(this.ᜃ);
							break;
						}
						num = 1;
						continue;
					case 1:
						goto IL_0085;
					}
					if (this.ᜃ != null)
					{
						break;
					}
					num = 0;
				}
				IL_0085:
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets the interactive form of the document.
		/// </summary>
		/// <value>The  object contains the list of form elements of the document.</value>
		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x060069F0 RID: 27120 RVA: 0x0055DF4C File Offset: 0x0055CF4C
		public override PdfForm Form
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0079;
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
							base.Catalog.ᜀ(new PdfForm());
							break;
						}
						num = 0;
						continue;
					}
					if (true)
					{
					}
					if (base.Catalog.ᜄ() != null)
					{
						break;
					}
					num = 2;
				}
				IL_0079:
				return base.Catalog.ᜄ();
			}
		}

		/// <summary>
		/// Gets or sets the color space of the document.
		/// </summary>
		/// <remarks>This property has impact on the new created pages only.
		/// If a page was created it remains its colour space obliviously
		/// to this property changes.</remarks>
		/// <value>The  of the document.</value>
		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x060069F1 RID: 27121 RVA: 0x0055DFE0 File Offset: 0x0055CFE0
		// (set) Token: 0x060069F2 RID: 27122 RVA: 0x0055E09C File Offset: 0x0055D09C
		public override PdfColorSpace ColorSpace
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜇ != PdfColorSpace.CMYK)
						{
							num = 1;
							continue;
						}
						goto IL_0042;
					case 1:
						num = 3;
						continue;
					case 3:
						if (this.ᜇ != PdfColorSpace.GrayScale)
						{
							return PdfColorSpace.RGB;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0030;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 4:
						num = 0;
						continue;
					case 5:
						goto IL_0088;
					}
					goto IL_0028;
					IL_0030:
					if (true)
					{
					}
					num = 4;
					continue;
					IL_0028:
					if (this.ᜇ != PdfColorSpace.RGB)
					{
						goto IL_0030;
					}
					break;
				}
				IL_0042:
				return this.ᜇ;
				IL_0088:
				goto IL_0042;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value != PdfColorSpace.CMYK)
						{
							num = 2;
							continue;
						}
						goto IL_0035;
					case 2:
						num = 5;
						continue;
					case 3:
						num = 0;
						continue;
					case 4:
						goto IL_007F;
					case 5:
						if (value != PdfColorSpace.GrayScale)
						{
							goto IL_009A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002B;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					}
					goto IL_0028;
					IL_002B:
					num = 3;
					continue;
					IL_0028:
					if (value != PdfColorSpace.RGB)
					{
						goto IL_002B;
					}
					break;
				}
				IL_0035:
				this.ᜇ = value;
				return;
				IL_007F:
				goto IL_0035;
				IL_009A:
				this.ᜇ = PdfColorSpace.RGB;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x060069F3 RID: 27123 RVA: 0x0055E14C File Offset: 0x0055D14C
		internal static spr\u22D1 Cache
		{
			get
			{
				spr\u22D1 spr_u22D;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return spr_u22D;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				lock (PdfNewDocument.ᜂ)
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0081;
						case 2:
							goto IL_008F;
						case 3:
							PdfNewDocument.ᜁ = new spr\u22D1();
							num = 0;
							continue;
						}
						if (PdfNewDocument.ᜁ == null)
						{
							num = 3;
							continue;
						}
						IL_0081:
						spr_u22D = PdfNewDocument.ᜁ;
						num = 2;
					}
					IL_008F:;
				}
				return spr_u22D;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x060069F4 RID: 27124 RVA: 0x0055E204 File Offset: 0x0055D204
		internal static PdfFontBase DefaultFont
		{
			get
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
					object obj;
					Monitor.Enter(obj = PdfNewDocument.ᜂ);
					try
					{
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								PdfNewDocument.ᜀ = new PdfFont(PdfFontFamily.Helvetica, 8f);
								num = 3;
								continue;
							case 2:
								goto IL_0087;
							case 3:
								goto IL_007F;
							}
							if (PdfNewDocument.ᜀ == null)
							{
								num = 0;
								continue;
							}
							IL_007F:
							num = 2;
						}
						IL_0087:;
					}
					finally
					{
						if (true)
						{
						}
						Monitor.Exit(obj);
					}
					break;
				}
				}
				return PdfNewDocument.ᜀ;
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x060069F5 RID: 27125 RVA: 0x0055E2C0 File Offset: 0x0055D2C0
		internal override bool WasEncrypted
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
				return this.ᜆ;
			}
		}

		/// <summary>
		/// Gets or Sets the Pdf Conformance level.
		/// Supported : PDF/A-1b - Level B compliance in Part 1
		/// </summary>
		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x060069F6 RID: 27126 RVA: 0x0055E304 File Offset: 0x0055D304
		public override PdfConformanceLevel Conformance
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
				return PdfNewDocument.ᜉ;
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x060069F7 RID: 27127 RVA: 0x0055E344 File Offset: 0x0055D344
		// (set) Token: 0x060069F8 RID: 27128 RVA: 0x0055E380 File Offset: 0x0055D380
		public override PdfPageNumber PageLabel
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
				return null;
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
				throw new NotSupportedException();
			}
		}

		/// <summary>
		/// Saves the document to the specified stream.
		/// </summary>
		/// <param name="stream">The stream object where PDF document will be saved.</param>    
		// Token: 0x060069F9 RID: 27129 RVA: 0x0055E3C0 File Offset: 0x0055D3C0
		public override void Save(Stream stream)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				spr\u256B spr_u256B;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						base.DocumentInformation.XmpMetadata.ToString();
						num2 = 1;
						continue;
					case 1:
						goto IL_019A;
					case 2:
						num2 = 4;
						continue;
					case 3:
						goto IL_007B;
					case 4:
						if (this.ᜄ.Count < 1)
						{
							num2 = 12;
							continue;
						}
						goto IL_0147;
					case 5:
					{
						int count = base.Pages.Count;
						ProgressEventArgs e = new ProgressEventArgs(count, count);
						this.OnSaveProgress(e);
						num2 = 7;
						continue;
					}
					case 6:
						if (true)
						{
						}
						break;
					case 7:
						goto IL_012E;
					case 8:
						if (this.ᜈ != null)
						{
							num2 = 5;
							continue;
						}
						goto IL_01EC;
					case 9:
						if (this.ᜄ != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_0147;
					case 10:
						if (this.Conformance == PdfConformanceLevel.Pdf_A1B)
						{
							num2 = 0;
							continue;
						}
						goto IL_019A;
					case 11:
						IL_00A2:
						goto IL_0147;
					case 12:
						base.Catalog.ᜇ(PdfNamedAction.b("콿\uf781\uf083\uea85\ue187\ue489\ue98bﶍ", num));
						num2 = 11;
						continue;
					}
					if (stream == null)
					{
						num2 = 3;
						continue;
					}
					base.ᜢ();
					this.ᜄ();
					num2 = 10;
					continue;
					IL_0147:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A2;
					default:
						if (false)
						{
						}
						this.ᜃ();
						base.CrossTable.ᜅ(spr_u256B);
						num2 = 8;
						continue;
					}
					IL_019A:
					spr_u256B = new spr\u256B(stream);
					spr_u256B.ᜀ(this);
					num2 = 9;
				}
				IL_007B:
				throw new ArgumentNullException(PdfNamedAction.b("\uf37f\uf681\uf683\ue385\ue987\ue789", num));
				IL_012E:
				IL_01EC:
				sprᨰ sprᨰ = new sprᨰ(spr_u256B);
				base.ᜀ(sprᨰ);
				PdfNewDocument.ᜉ = PdfConformanceLevel.None;
				spr_u256B.ᜁ();
				return;
			}
			}
		}

		/// <summary>
		/// Closes the document.
		/// </summary>
		/// <param name="completely">if set to <c>true</c> the document should be disposed completely.</param>
		/// <remarks>The document is disposed after calling the Close method. So, the document can not be saved if Close method was invoked.</remarks>
		// Token: 0x060069FA RID: 27130 RVA: 0x0055E5D4 File Offset: 0x0055D5D4
		public override void Close(bool completely)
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
			base.Close(completely);
			PdfNewDocument.ᜉ = PdfConformanceLevel.None;
			this.ᜃ = null;
			this.MPages = null;
			this.m_sections = null;
			this.ᜏ = null;
			this.ᜄ = null;
			this.ᜅ = false;
			this.ᜆ = false;
			PdfNewDocument.Cache.ᜃ();
		}

		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <value>A new object that is a copy of this instance.</value>        
		/// <remarks>The resulting clone must be of the same type as or a compatible type to the original instance.</remarks>
		// Token: 0x060069FB RID: 27131 RVA: 0x0055E658 File Offset: 0x0055D658
		public override object Clone()
		{
			int num = 7;
			spr\u1C3E spr_u1C3E = base.CrossTable.ᜇ();
			if (spr_u1C3E == null)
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
					return base.MemberwiseClone();
				}
			}
			if (true)
			{
			}
			throw new ArgumentException(PdfNamedAction.b("\ue684\ue686\ue788ꮊ\ue38c\ue08e\ue590뎒\uf694ﮖ\uf698\uf59a\uf89c뾞햠쮢삤螦\ueca8얪캬\uddae좰쎲솴튶\uddb8鮺\ud9bc킾ꋀ뛂\ua8c4ꋆꟈ뿊", num));
		}

		// Token: 0x060069FC RID: 27132 RVA: 0x0055E6C8 File Offset: 0x0055D6C8
		internal new void ᜀ(PdfNewPage A_0)
		{
			int num = 0;
			for (;;)
			{
				IL_0014:
				switch (num)
				{
				case 1:
				{
					int num2 = base.Pages.IndexOf(A_0);
					int count = base.Pages.Count;
					ProgressEventArgs e = new ProgressEventArgs(num2, count);
					this.OnSaveProgress(e);
					num = 2;
					continue;
				}
				case 2:
					goto IL_0084;
				}
				while (this.ᜈ != null)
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
						num = 1;
						goto IL_0014;
					}
				}
				break;
			}
			IL_0084:
			if (true)
			{
			}
		}

		// Token: 0x060069FD RID: 27133 RVA: 0x0055E764 File Offset: 0x0055D764
		internal void ᜇ()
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
			this.ᜅ = true;
		}

		// Token: 0x060069FE RID: 27134 RVA: 0x0055E7A8 File Offset: 0x0055D7A8
		protected virtual void OnSaveProgress(ProgressEventArgs arguments)
		{
			int num = 2;
			for (;;)
			{
				IL_0014:
				switch (num)
				{
				case 0:
					return;
				case 1:
					this.ᜈ(this, arguments);
					num = 0;
					continue;
				}
				while (this.ᜈ != null)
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
						num = 1;
						goto IL_0014;
					}
				}
				break;
			}
		}

		// Token: 0x060069FF RID: 27135 RVA: 0x0055E828 File Offset: 0x0055D828
		private void ᜄ()
		{
			int num = 1;
			for (;;)
			{
				IL_0014:
				switch (num)
				{
				case 0:
					return;
				case 2:
					base.Pages.Add();
					if (true)
					{
					}
					num = 0;
					continue;
				}
				while (base.Pages.Count == 0)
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
						num = 2;
						goto IL_0014;
					}
				}
				break;
			}
		}

		// Token: 0x06006A00 RID: 27136 RVA: 0x0055E8AC File Offset: 0x0055D8AC
		private void ᜃ()
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				int num2 = 5;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					IEnumerator enumerator;
					spr\u2077 spr_u;
					int num3;
					switch (num2)
					{
					case 0:
						spr_u1C3E = base.Catalog.ᜈ(PdfNamedAction.b("\udd8c\uee8e\uf690\uf692\ud994\uf696ﮘﺚ\uf19c\uec9e", num)) as spr\u1C3E;
						num2 = 1;
						continue;
					case 1:
						if (spr_u1C3E == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_01AB;
					case 2:
						spr_u1C3E = new spr\u1C3E();
						base.Catalog.ᜀ(PdfNamedAction.b("\udd8c\uee8e\uf690\uf692\ud994\uf696ﮘﺚ\uf19c\uec9e", num), spr_u1C3E);
						num2 = 3;
						continue;
					case 3:
						goto IL_01AB;
					case 4:
						try
						{
							num2 = 7;
							for (;;)
							{
								PdfSection pdfSection;
								PdfPageNumber pdfPageNumber;
								switch (num2)
								{
								case 0:
									num2 = 2;
									continue;
								case 1:
									goto IL_00A0;
								case 2:
									goto IL_0141;
								case 3:
									if (!enumerator.MoveNext())
									{
										num2 = 0;
										continue;
									}
									pdfSection = (PdfSection)enumerator.Current;
									pdfPageNumber = pdfSection.PageNumber;
									num2 = 5;
									continue;
								case 5:
									if (pdfPageNumber == null)
									{
										num2 = 6;
										continue;
									}
									goto IL_00A0;
								case 6:
									pdfPageNumber = new PdfPageNumber();
									num2 = 1;
									continue;
								}
								goto IL_009E;
								IL_00A0:
								spr_u.ᜃ(new spr\u22BC(num3));
								spr_u.ᜃ(((sprℓ)pdfPageNumber).ᜀ());
								num3 += pdfSection.Count;
								num2 = 4;
								continue;
								IL_00CD:
								num2 = 3;
								continue;
								IL_009E:
								goto IL_00CD;
							}
							IL_0141:
							return;
						}
						finally
						{
							for (;;)
							{
								IDisposable disposable = enumerator as IDisposable;
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0198;
									case 1:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0198;
										default:
											if (false)
											{
											}
											if (disposable != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_01AA;
										}
										break;
									case 2:
										goto IL_01A8;
									}
									break;
									IL_0198:
									disposable.Dispose();
									num2 = 2;
								}
							}
							IL_01A8:
							IL_01AA:;
						}
						goto IL_01AB;
					}
					if (this.ᜅ)
					{
						num2 = 0;
						continue;
					}
					break;
					IL_01AB:
					spr_u = new spr\u2077();
					spr_u1C3E.ᜀ(PdfNamedAction.b("쎌搜ﲐ\ue092", num), spr_u);
					num3 = 0;
					enumerator = base.Sections.GetEnumerator();
					num2 = 4;
				}
				return;
			}
			}
		}

		// Token: 0x06006A01 RID: 27137 RVA: 0x0055EB1C File Offset: 0x0055DB1C
		private new void ᜂ()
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
			base.Sections.ᜃ();
		}

		// Token: 0x06006A02 RID: 27138 RVA: 0x0055EB64 File Offset: 0x0055DB64
		private void ᜁ()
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
			base.Sections.ᜂ();
		}

		// Token: 0x06006A03 RID: 27139 RVA: 0x0055EBAC File Offset: 0x0055DBAC
		private new void ᜀ()
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			spr\u1C3E spr_u1C3E = new spr\u1C3E();
			spr_u1C3E.ᜀ(PdfNamedAction.b("쒌\ue18e\uf790ﲒ", num), new sprᡧ(PdfNamedAction.b("ﺌ\udd8e횐톒떔\ude96\udc98\ud89aꮜ꺞颠関鎤誦鮨薪鲬", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("\ude8c", num), new spr\u2017(PdfNamedAction.b("쪌\udb8e슐첒얔펖\udf98\uda9a겜", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("슌搜\ue590\ue392\ue094\ue396\uda98\uf49a\uf39cﮞ좠힢첤좦잨\ue2aa즬쪮\udfb0잲\udcb4톶킸\udeba쾼", num), new sprᡧ(PdfNamedAction.b("\uee8c搜\ue290\ue792杖殺", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("\ud98c\uf68e\ue190\uf692", num), new spr\u2017(PdfNamedAction.b("슌搜\ue590\ue392\ue094\ue396킘\uf59a\ue99c爵쾠힢", num)));
			spr_u1C3E.ᜀ(PdfNamedAction.b("슌搜\ue590\ue392\ue094\ue396\uda98\uf49a\uf39cﮞ좠힢첤좦잨", num), new sprᡧ(""));
			spr_u1C3E.ᜀ(PdfNamedAction.b("\udf8c\uea8e\uf690朗\ue694\ue396\ueb98\ue29a펜ﺞ철욢", num), new sprᡧ(""));
			spr\u208A spr_u208A = new spr\u208A();
			spr_u1C3E.ᜀ(PdfNamedAction.b("즌\uea8e\ue290\ue792\uda94\ue296\ued98\ueb9a\ue89c\ueb9e\uf1a0톢쪤솦삨잪좬", num), new spr\u1736(spr_u208A));
			spr\u2077 spr_u = new spr\u2077();
			spr_u.ᜃ(spr_u1C3E);
			base.Catalog.ᜀ(PdfNamedAction.b("슌搜\ue590\ue392\ue094\ue396킘\uf59a\ue99c爵쾠힢횤", num), spr_u);
		}

		// Token: 0x06006A04 RID: 27140 RVA: 0x0055ED18 File Offset: 0x0055DD18
		internal override PdfForm GetForm()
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
			return this.Form;
		}

		// Token: 0x06006A05 RID: 27141 RVA: 0x0055ED5C File Offset: 0x0055DD5C
		internal override void AddFields(PdfDocumentBase ldDoc, PdfPageBase newPage, List<PdfField> fields)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				int num2 = 37;
				for (;;)
				{
					PdfField pdfField;
					int num3;
					int count;
					switch (num2)
					{
					case 0:
						goto IL_062B;
					case 1:
					{
						spr\u1C3E spr_u1C3E;
						try
						{
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair = enumerator.Current;
									num2 = 6;
									continue;
								}
								case 1:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									spr_u1C3E.\u1714().Add(keyValuePair.Key, keyValuePair.Value);
									num2 = 2;
									continue;
								}
								case 2:
									goto IL_05E9;
								case 3:
									num2 = 5;
									continue;
								case 5:
									goto IL_0618;
								case 6:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair;
									if (!spr_u1C3E.\u1714().ContainsKey(keyValuePair.Key))
									{
										num2 = 1;
										continue;
									}
									goto IL_05E9;
								}
								}
								goto IL_0571;
								IL_05E9:
								num2 = 0;
								continue;
								IL_0571:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_05E9;
								default:
									if (false)
									{
									}
									goto IL_05E9;
								}
							}
							IL_0618:
							goto IL_052B;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						goto IL_062B;
						IL_052B:
						spr_u1C3E.\u1718();
						num2 = 38;
						continue;
					}
					case 2:
						if (this.Form.Dictionary != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_0244;
					case 3:
						if (ldDoc.Catalog.ᜈ(PdfNamedAction.b("입\ueb87\uf889\ue38b좍ﾏ\ue091煉", num)) is spr\u1C3E)
						{
							num2 = 32;
							continue;
						}
						goto IL_0497;
					case 4:
						if (pdfField.Dictionary.ᜆ(PdfNamedAction.b("횅", num)))
						{
							num2 = 5;
							continue;
						}
						goto IL_08AF;
					case 5:
						pdfField.Dictionary.ᜇ(PdfNamedAction.b("횅", num));
						num2 = 21;
						continue;
					case 6:
						goto IL_0244;
					case 7:
					{
						if (this.Form.Dictionary.ᜆ(PdfNamedAction.b("슅\uda87", num)))
						{
							num2 = 35;
							continue;
						}
						spr\u1C3E spr_u1C3E2;
						this.Form.Dictionary.ᜁ(PdfNamedAction.b("슅\uda87", num), spr_u1C3E2);
						this.Form.Dictionary.\u1718();
						num2 = 31;
						continue;
					}
					case 8:
						num2 = 7;
						continue;
					case 9:
					{
						spr\u1C3E spr_u1C3E3;
						spr\u1C3E spr_u1C3E2 = (spr_u1C3E3.ᜈ(PdfNamedAction.b("슅\uda87", num)) as spr\u1736).ᜅ() as spr\u1C3E;
						num2 = 33;
						continue;
					}
					case 10:
					{
						spr\u1C3E spr_u1C3E2;
						if (spr_u1C3E2.ᜆ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num)))
						{
							num2 = 12;
							continue;
						}
						goto IL_07E7;
					}
					case 11:
						goto IL_0244;
					case 12:
					{
						spr\u1C3E spr_u1C3E2;
						spr\u1C3E spr_u1C3E4 = spr_u1C3E2.ᜈ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num)) as spr\u1C3E;
						Dictionary<spr\u2017, spr\u23E2> dictionary = spr_u1C3E4.\u1714();
						num2 = 34;
						continue;
					}
					case 13:
						num2 = 14;
						continue;
					case 14:
					{
						spr\u1C3E spr_u1C3E3;
						if (spr_u1C3E3.ᜆ(PdfNamedAction.b("슅\uda87", num)))
						{
							num2 = 16;
							continue;
						}
						goto IL_0244;
					}
					case 15:
					{
						spr\u1C3E spr_u1C3E3 = null;
						num2 = 28;
						continue;
					}
					case 16:
					{
						spr\u1C3E spr_u1C3E3;
						spr\u1C3E spr_u1C3E2 = spr_u1C3E3.ᜈ(PdfNamedAction.b("슅\uda87", num)) as spr\u1C3E;
						num2 = 18;
						continue;
					}
					case 17:
						return;
					case 18:
					{
						spr\u1C3E spr_u1C3E2;
						if (spr_u1C3E2 != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_07E7;
					}
					case 19:
						goto IL_03FA;
					case 20:
					{
						spr\u1C3E spr_u1C3E3;
						if (spr_u1C3E3 != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_04F7;
					}
					case 21:
						goto IL_08AF;
					case 22:
						goto IL_0497;
					case 23:
						goto IL_03FA;
					case 24:
						goto IL_04F7;
					case 25:
						goto IL_01D1;
					case 26:
						num2 = 10;
						continue;
					case 27:
					{
						if (this.Form.Dictionary.ᜆ(PdfNamedAction.b("슅\uda87", num)))
						{
							num2 = 43;
							continue;
						}
						spr\u1C3E spr_u1C3E2;
						this.Form.Dictionary.ᜁ(PdfNamedAction.b("슅\uda87", num), spr_u1C3E2);
						this.Form.Dictionary.\u1718();
						num2 = 6;
						continue;
					}
					case 28:
						if (ldDoc.Catalog.ᜈ(PdfNamedAction.b("입\ueb87\uf889\ue38b좍ﾏ\ue091煉", num)) is spr\u1736)
						{
							num2 = 39;
							continue;
						}
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 29:
					{
						spr\u1C3E spr_u1C3E2;
						if (spr_u1C3E2.ᜆ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num)))
						{
							num2 = 42;
							continue;
						}
						goto IL_0244;
					}
					case 30:
						goto IL_0497;
					case 31:
						goto IL_0244;
					case 32:
					{
						spr\u1C3E spr_u1C3E3 = ldDoc.Catalog.ᜈ(PdfNamedAction.b("입\ueb87\uf889\ue38b좍ﾏ\ue091煉", num)) as spr\u1C3E;
						num2 = 22;
						continue;
					}
					case 33:
					{
						spr\u1C3E spr_u1C3E2;
						if (spr_u1C3E2 != null)
						{
							num2 = 25;
							continue;
						}
						goto IL_0244;
					}
					case 34:
						if (this.Form.Dictionary != null)
						{
							num2 = 8;
							continue;
						}
						goto IL_0244;
					case 35:
					{
						spr\u1C3E spr_u1C3E5 = this.Form.Dictionary.ᜈ(PdfNamedAction.b("슅\uda87", num)) as spr\u1C3E;
						spr\u1C3E spr_u1C3E = spr_u1C3E5.ᜈ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num)) as spr\u1C3E;
						Dictionary<spr\u2017, spr\u23E2> dictionary;
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator = dictionary.GetEnumerator();
						num2 = 1;
						continue;
					}
					case 36:
					{
						spr\u1C3E spr_u1C3E3;
						if (spr_u1C3E3.ᜈ(PdfNamedAction.b("슅\uda87", num)) is spr\u1736)
						{
							num2 = 9;
							continue;
						}
						goto IL_0244;
					}
					case 38:
						goto IL_0244;
					case 39:
					{
						spr\u1736 spr_u = ldDoc.Catalog.ᜈ(PdfNamedAction.b("입\ueb87\uf889\ue38b좍ﾏ\ue091煉", num)) as spr\u1736;
						spr\u1C3E spr_u1C3E3 = spr_u.ᜅ() as spr\u1C3E;
						num2 = 30;
						continue;
					}
					case 40:
					{
						spr\u1C3E spr_u1C3E6;
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 3;
									continue;
								case 1:
								{
									Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 0;
										continue;
									}
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2 = enumerator2.Current;
									num2 = 4;
									continue;
								}
								case 3:
									goto IL_01BE;
								case 4:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									if (!spr_u1C3E6.\u1714().ContainsKey(keyValuePair2.Key))
									{
										num2 = 6;
										continue;
									}
									break;
								}
								case 6:
								{
									KeyValuePair<spr\u2017, spr\u23E2> keyValuePair2;
									spr_u1C3E6.\u1714().Add(keyValuePair2.Key, keyValuePair2.Value);
									num2 = 5;
									continue;
								}
								}
								IL_013B:
								num2 = 1;
								continue;
								goto IL_013B;
							}
							IL_01BE:
							goto IL_0513;
						}
						finally
						{
							Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						goto IL_01D1;
						IL_0513:
						spr_u1C3E6.\u1718();
						num2 = 11;
						continue;
					}
					case 41:
						if (num3 >= count)
						{
							num2 = 17;
							continue;
						}
						pdfField = fields[num3];
						num2 = 4;
						continue;
					case 42:
					{
						spr\u1C3E spr_u1C3E2;
						spr\u1C3E spr_u1C3E7 = spr_u1C3E2.ᜈ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num)) as spr\u1C3E;
						Dictionary<spr\u2017, spr\u23E2> dictionary2 = spr_u1C3E7.\u1714();
						num2 = 2;
						continue;
					}
					case 43:
					{
						spr\u1C3E spr_u1C3E8 = this.Form.Dictionary.ᜈ(PdfNamedAction.b("슅\uda87", num)) as spr\u1C3E;
						spr\u1C3E spr_u1C3E6 = spr_u1C3E8.ᜈ(PdfNamedAction.b("삅\ue787\ue489\uf88b", num)) as spr\u1C3E;
						Dictionary<spr\u2017, spr\u23E2> dictionary2;
						Dictionary<spr\u2017, spr\u23E2>.Enumerator enumerator2 = dictionary2.GetEnumerator();
						num2 = 40;
						continue;
					}
					}
					if (ldDoc.Catalog.ᜆ(PdfNamedAction.b("입\ueb87\uf889\ue38b좍ﾏ\ue091煉", num)))
					{
						num2 = 15;
						continue;
					}
					goto IL_04F7;
					IL_01D1:
					num2 = 29;
					continue;
					IL_0244:
					this.Form.SetAppearanceDictionary = ldDoc.Form.SetAppearanceDictionary;
					this.Form.NeedAppearances = ldDoc.Form.NeedAppearances;
					num2 = 24;
					continue;
					IL_03FA:
					num2 = 41;
					continue;
					IL_0497:
					num2 = 20;
					continue;
					IL_04F7:
					num3 = 0;
					count = fields.Count;
					num2 = 19;
					continue;
					IL_062B:
					num2 = 27;
					continue;
					IL_07E7:
					num2 = 36;
					continue;
					IL_08AF:
					this.Form.Fields.ᜀ(pdfField, newPage);
					num3++;
					num2 = 23;
				}
				return;
			}
			}
		}

		// Token: 0x06006A06 RID: 27142 RVA: 0x0055F660 File Offset: 0x0055E660
		internal override PdfPageBase ClonePage(PdfDocumentBase ldDoc, PdfPageBase page, List<spr\u2077> destinations)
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
			return base.Pages.ᜀ(ldDoc, page, destinations);
		}

		// Token: 0x06006A07 RID: 27143 RVA: 0x0055F6AC File Offset: 0x0055E6AC
		// Note: this type is marked as 'beforefieldinit'.
		static PdfNewDocument()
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
			PdfNewDocument.ᜀ = null;
			PdfNewDocument.ᜂ = new object();
		}

		// Token: 0x04005430 RID: 21552
		private new static PdfFontBase ᜀ;

		// Token: 0x04005431 RID: 21553
		private new static spr\u22D1 ᜁ;

		// Token: 0x04005432 RID: 21554
		private new static object ᜂ;

		// Token: 0x04005433 RID: 21555
		private PdfAttachmentCollection ᜃ;

		// Token: 0x04005434 RID: 21556
		private PdfBookmarkCollection ᜄ;

		// Token: 0x04005435 RID: 21557
		private bool ᜅ;

		// Token: 0x04005436 RID: 21558
		private bool ᜆ;

		// Token: 0x04005437 RID: 21559
		private PdfColorSpace ᜇ;

		// Token: 0x04005438 RID: 21560
		private new PdfNewDocument.ProgressEventHandler ᜈ;

		// Token: 0x04005439 RID: 21561
		internal static PdfConformanceLevel ᜉ;

		// Token: 0x0400543A RID: 21562
		internal spr\u2077 ᜊ = new spr\u2077();

		// Token: 0x0400543B RID: 21563
		internal int ᜋ;

		// Token: 0x0400543C RID: 21564
		internal int ᜌ;

		// Token: 0x0400543D RID: 21565
		internal int ᜍ;

		// Token: 0x0400543E RID: 21566
		internal int ᜎ;

		// Token: 0x0400543F RID: 21567
		internal new spr\u2077 ᜏ = new spr\u2077();

		// Token: 0x04005440 RID: 21568
		internal spr\u2077 ᜐ = new spr\u2077();

		// Token: 0x04005441 RID: 21569
		internal spr\u2077 ᜑ = new spr\u2077();

		// Token: 0x04005442 RID: 21570
		internal new spr\u2077 \u1712 = new spr\u2077();

		// Token: 0x04005443 RID: 21571
		internal int \u1713;

		/// <summary>
		/// Delegate for the  event.
		/// </summary>
		/// <param name="sender">The sender.</param>
		/// <param name="arguments">The arguments.</param>
		// Token: 0x02000DF4 RID: 3572
		// (Invoke) Token: 0x06006A09 RID: 27145
		public delegate void ProgressEventHandler(object sender, ProgressEventArgs arguments);
	}
}
