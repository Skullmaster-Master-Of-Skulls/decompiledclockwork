using System;
using System.Drawing;
using System.IO;
using System.Web;
using Spire.License;
using Spire.Pdf.Actions;
using Spire.Pdf.Attachments;
using Spire.Pdf.Bookmarks;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;
using Spire.Pdf.Graphics.Fonts;
using Spire.Pdf.HtmlConverter;
using Spire.Pdf.Security;
using Spire.Pdf.Widget;
using Spire.Pdf.Xmp;

namespace Spire.Pdf
{
	// Token: 0x02000DE0 RID: 3552
	public class PdfDocument : IDisposable
	{
		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06006894 RID: 26772 RVA: 0x0054AD58 File Offset: 0x00549D58
		// (set) Token: 0x06006895 RID: 26773 RVA: 0x0054ADE4 File Offset: 0x00549DE4
		internal PdfDocumentBase AllocatedDocument
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_0076;
					case 2:
						this.ᜁ = new PdfNewDocument();
						this.ᜀ = false;
						num = 1;
						continue;
					}
					if (true)
					{
					}
					if (this.ᜁ != null)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0078;
					}
					if (false)
					{
					}
					num = 2;
				}
				IL_0076:
				IL_0078:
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

		/// <summary>
		/// Gets the collection of document attachments displayed on a PDF page.
		/// </summary>
		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06006896 RID: 26774 RVA: 0x0054AE28 File Offset: 0x00549E28
		public PdfAttachmentCollection Attachments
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
				return this.AllocatedDocument.Attachments;
			}
		}

		/// <summary>
		/// Gets the bookmarks.
		/// </summary>
		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06006897 RID: 26775 RVA: 0x0054AE70 File Offset: 0x00549E70
		public PdfBookmarkCollection Bookmarks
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
				return this.AllocatedDocument.Bookmarks;
			}
		}

		/// <summary>
		/// Gets or sets the color space for page that will be created.
		/// </summary>
		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06006898 RID: 26776 RVA: 0x0054AEB8 File Offset: 0x00549EB8
		// (set) Token: 0x06006899 RID: 26777 RVA: 0x0054AF00 File Offset: 0x00549F00
		public PdfColorSpace ColorSpace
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
				return this.AllocatedDocument.ColorSpace;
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
				this.AllocatedDocument.ColorSpace = value;
			}
		}

		/// <summary>
		/// Gets or sets document's information and properties.
		/// </summary>
		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x0600689A RID: 26778 RVA: 0x0054AF48 File Offset: 0x00549F48
		public PdfDocumentInformation DocumentInformation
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
				return this.AllocatedDocument.DocumentInformation;
			}
		}

		/// <summary>
		/// Gets the additional document's actions.
		/// </summary>
		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x0600689B RID: 26779 RVA: 0x0054AF90 File Offset: 0x00549F90
		public PdfDocumentActions JavaScripts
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
				return this.AllocatedDocument.JavaScripts;
			}
		}

		/// <summary>
		/// Gets the loaded form.
		/// </summary>
		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x0600689C RID: 26780 RVA: 0x0054AFD8 File Offset: 0x00549FD8
		public PdfForm Form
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
				return this.AllocatedDocument.Form;
			}
		}

		/// <summary>
		/// Get and Set the PdfPageLabel.
		/// </summary>
		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600689D RID: 26781 RVA: 0x0054B020 File Offset: 0x0054A020
		// (set) Token: 0x0600689E RID: 26782 RVA: 0x0054B068 File Offset: 0x0054A068
		public PdfPageNumber PageNumber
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
				return this.AllocatedDocument.PageLabel;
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
				this.AllocatedDocument.PageLabel = value;
			}
		}

		/// <summary>
		/// Gets the pages.
		/// </summary>
		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x0600689F RID: 26783 RVA: 0x0054B0B0 File Offset: 0x0054A0B0
		public PdfPageCollection Pages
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
				return this.AllocatedDocument.Pages;
			}
		}

		/// <summary>
		/// Gets the fonts which are available in the PDF document.
		/// </summary>
		/// <value>Retruns the fonts which are used in the PDF document.</value>
		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x060068A0 RID: 26784 RVA: 0x0054B0F8 File Offset: 0x0054A0F8
		public PdfUsedFont[] UsedFonts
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
				return this.AllocatedDocument.UsedFonts;
			}
		}

		/// <summary>
		/// Gets or sets the desired level of stream compression.
		/// </summary>
		/// <remarks>All new objects should be compressed with this level of the compression.</remarks>
		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x060068A1 RID: 26785 RVA: 0x0054B140 File Offset: 0x0054A140
		// (set) Token: 0x060068A2 RID: 26786 RVA: 0x0054B188 File Offset: 0x0054A188
		public PdfCompressionLevel CompressionLevel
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
				return this.AllocatedDocument.CompressionLevel;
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
				this.AllocatedDocument.CompressionLevel = value;
			}
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x060068A3 RID: 26787 RVA: 0x0054B1D0 File Offset: 0x0054A1D0
		// (set) Token: 0x060068A4 RID: 26788 RVA: 0x0054B218 File Offset: 0x0054A218
		public PdfPageSettings PageSettings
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
				return this.AllocatedDocument.PageSettings;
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
				this.AllocatedDocument.PageSettings = value;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x060068A5 RID: 26789 RVA: 0x0054B260 File Offset: 0x0054A260
		public PdfSectionCollection Sections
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
				return this.AllocatedDocument.Sections;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x060068A6 RID: 26790 RVA: 0x0054B2A8 File Offset: 0x0054A2A8
		// (set) Token: 0x060068A7 RID: 26791 RVA: 0x0054B2F0 File Offset: 0x0054A2F0
		public PdfFileInfo FileInfo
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
				return this.AllocatedDocument.FileStructure;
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
				this.AllocatedDocument.FileStructure = value;
			}
		}

		/// <summary>
		/// Gets the security parameters of the document.
		/// </summary>
		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x060068A8 RID: 26792 RVA: 0x0054B338 File Offset: 0x0054A338
		public PdfSecurity Security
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
				return this.AllocatedDocument.Security;
			}
		}

		/// <summary>
		/// Gets or sets a viewer preferences object controlling the way the document is to be 
		/// presented on the screen or in print.
		/// </summary>
		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x060068A9 RID: 26793 RVA: 0x0054B380 File Offset: 0x0054A380
		// (set) Token: 0x060068AA RID: 26794 RVA: 0x0054B3C8 File Offset: 0x0054A3C8
		public PdfViewerPreferences ViewerPreferences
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
				return this.AllocatedDocument.ViewerPreferences;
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
				this.AllocatedDocument.ViewerPreferences = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to execute when the document is opened. 
		/// </summary>
		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x060068AB RID: 26795 RVA: 0x0054B410 File Offset: 0x0054A410
		// (set) Token: 0x060068AC RID: 26796 RVA: 0x0054B45C File Offset: 0x0054A45C
		public PdfAction AfterOpenAction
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
				return this.AllocatedDocument.JavaScripts.AfterOpenAction;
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
				this.AllocatedDocument.JavaScripts.AfterOpenAction = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed after the document is printed.
		/// </summary>
		/// <value>A  object specifying the action to be executed after the document is printed. .</value>
		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x060068AD RID: 26797 RVA: 0x0054B4A8 File Offset: 0x0054A4A8
		// (set) Token: 0x060068AE RID: 26798 RVA: 0x0054B4F4 File Offset: 0x0054A4F4
		public PdfJavaScriptAction AfterPrintAction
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
				return this.AllocatedDocument.JavaScripts.AfterPrintAction;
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
				this.AllocatedDocument.JavaScripts.AfterPrintAction = value;
			}
		}

		/// <summary>
		/// Gets or sets the jave script action to be performed after the document is saved.
		/// </summary>
		/// <value>A  object specifying the action to be executed after the document is saved.</value>
		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x060068AF RID: 26799 RVA: 0x0054B540 File Offset: 0x0054A540
		// (set) Token: 0x060068B0 RID: 26800 RVA: 0x0054B58C File Offset: 0x0054A58C
		public PdfJavaScriptAction AfterSaveAction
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
				return this.AllocatedDocument.JavaScripts.AfterSaveAction;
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
				this.AllocatedDocument.JavaScripts.AfterSaveAction = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed before the document is closed.
		/// </summary>
		/// <value>A  object specifying the action to be executed before the document is closed. </value>
		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x060068B1 RID: 26801 RVA: 0x0054B5D8 File Offset: 0x0054A5D8
		// (set) Token: 0x060068B2 RID: 26802 RVA: 0x0054B624 File Offset: 0x0054A624
		public PdfJavaScriptAction BeforeCloseAction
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
				return this.AllocatedDocument.JavaScripts.BeforeCloseAction;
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
				this.AllocatedDocument.JavaScripts.BeforeCloseAction = value;
			}
		}

		/// <summary>
		/// Gets or sets the action to be performed before the document is printed.
		/// </summary>
		/// <value>A  object specifying the action to be executed before the document is printed. </value>
		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x060068B3 RID: 26803 RVA: 0x0054B670 File Offset: 0x0054A670
		// (set) Token: 0x060068B4 RID: 26804 RVA: 0x0054B6BC File Offset: 0x0054A6BC
		public PdfJavaScriptAction BeforePrintAction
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
				return this.AllocatedDocument.JavaScripts.BeforePrintAction;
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
				this.AllocatedDocument.JavaScripts.BeforePrintAction = value;
			}
		}

		/// <summary>
		/// Gets or sets the java script action to be performed before the document is saved.
		/// </summary>
		/// <value>A  object specifying the action to be executed before the document is saved. </value>
		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060068B5 RID: 26805 RVA: 0x0054B708 File Offset: 0x0054A708
		// (set) Token: 0x060068B6 RID: 26806 RVA: 0x0054B754 File Offset: 0x0054A754
		public PdfJavaScriptAction BeforeSaveAction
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
				return this.AllocatedDocument.JavaScripts.BeforeSaveAction;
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
				this.AllocatedDocument.JavaScripts.BeforeSaveAction = value;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060068B7 RID: 26807 RVA: 0x0054B7A0 File Offset: 0x0054A7A0
		public XmpMetadata XmpMetaData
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
				return this.AllocatedDocument.DocumentInformation.XmpMetadata;
			}
		}

		/// <summary>
		/// Gets the template of pdf document
		/// </summary>
		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060068B8 RID: 26808 RVA: 0x0054B7EC File Offset: 0x0054A7EC
		public PdfDocumentTemplate Template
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
				return this.AllocatedDocument.Template;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (set) Token: 0x060068B9 RID: 26809 RVA: 0x0054B834 File Offset: 0x0054A834
		internal InternalLicense InternalLicense
		{
			set
			{
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						return;
					case 2:
						this.AllocatedDocument.InternalLicense = value;
						num = 1;
						continue;
					}
					if (this.AllocatedDocument == null)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					if (false)
					{
					}
					num = 2;
				}
			}
		}

		// Token: 0x060068BA RID: 26810 RVA: 0x0054B8B4 File Offset: 0x0054A8B4
		public PdfDocument()
		{
			this.ᜁ = new PdfNewDocument();
			this.ᜀ = false;
		}

		/// <param name="filename">The path to source pdf file.</param>
		/// <remarks>This constructor imports an existing pdf file into the document object. It automatically populates the Pages collection with the pages of the given document. </remarks>
		// Token: 0x060068BB RID: 26811 RVA: 0x0054B8DC File Offset: 0x0054A8DC
		public PdfDocument(string filename)
		{
			this.ᜁ = new spr\u2586(filename);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="filename">The path to source PDF document.</param>
		/// <param name="password">The password (user or owner) of the encrypted document.</param>
		// Token: 0x060068BC RID: 26812 RVA: 0x0054B904 File Offset: 0x0054A904
		public PdfDocument(string filename, string password)
		{
			this.ᜁ = new spr\u2586(filename, password);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="file">The byte array with the file content.</param>
		// Token: 0x060068BD RID: 26813 RVA: 0x0054B92C File Offset: 0x0054A92C
		public PdfDocument(byte[] bytes)
		{
			this.ᜁ = new spr\u2586(bytes);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="file">The byte array with the file content.</param>
		/// <param name="password">The password (user or owner) of the encrypted document.</param>
		// Token: 0x060068BE RID: 26814 RVA: 0x0054B954 File Offset: 0x0054A954
		public PdfDocument(byte[] bytes, string password)
		{
			this.ᜁ = new spr\u2586(bytes, password);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="file">The stream with the file.</param>
		// Token: 0x060068BF RID: 26815 RVA: 0x0054B97C File Offset: 0x0054A97C
		public PdfDocument(Stream stream)
		{
			this.ᜁ = new spr\u2586(stream);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance.
		/// </summary>
		/// <param name="file">The stream with the file.</param>
		/// <param name="password">The password (user or owner) of the encrypted document.</param>
		// Token: 0x060068C0 RID: 26816 RVA: 0x0054B9A4 File Offset: 0x0054A9A4
		public PdfDocument(Stream stream, string password)
		{
			this.ᜁ = new spr\u2586(stream, password);
			this.ᜀ = true;
		}

		/// <summary>
		/// Releases unmanaged resources and performs other cleanup operations before the
		///  is reclaimed by garbage collection.
		/// </summary>
		// Token: 0x060068C1 RID: 26817 RVA: 0x0054B9CC File Offset: 0x0054A9CC
		public void Dispose()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 2:
					goto IL_0066;
				}
				if (this.ᜁ != null)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					}
					if (false)
					{
					}
					num = 2;
					continue;
				}
				goto IL_005C;
				IL_0066:
				this.ᜁ.Dispose();
				this.ᜁ = null;
				num = 0;
				continue;
				try
				{
					IL_005C:
					GC.Collect();
					break;
				}
				catch
				{
					break;
				}
				goto IL_0066;
			}
		}

		/// <param name="filename">The path to source pdf file.</param>
		/// <remarks>This constructor imports an existing pdf file into the document object. It automatically populates the Pages collection with the pages of the given document. </remarks>
		// Token: 0x060068C2 RID: 26818 RVA: 0x0054BA6C File Offset: 0x0054AA6C
		public void LoadFromFile(string filename)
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
			this.ᜁ = new spr\u2586(filename);
			this.ᜀ = true;
		}

		// Token: 0x060068C3 RID: 26819 RVA: 0x0054BABC File Offset: 0x0054AABC
		public void LoadFromFile(string fileName, FileFormat fileFormat)
		{
			for (;;)
			{
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						goto IL_004E;
					case 2:
						switch (fileFormat)
						{
						case FileFormat.PDF:
							goto IL_0074;
						case FileFormat.XPS:
							goto IL_006C;
						case FileFormat.DOC:
							return;
						case FileFormat.HTML:
							this.LoadFromHTML(fileName, true, true, true);
							num = 0;
							continue;
						default:
							num = 1;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_004E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006C:
				this.LoadFromXPS(fileName);
				return;
			default:
				if (false)
				{
				}
				return;
			}
			IL_0074:
			this.LoadFromFile(fileName);
		}

		// Token: 0x060068C4 RID: 26820 RVA: 0x0054BB60 File Offset: 0x0054AB60
		internal void ᜀ(string A_0)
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
			spr\u231B spr_u231B = new spr\u231B();
			this.ᜁ = spr_u231B.ᜀ(A_0);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="filename">The path to source PDF document.</param>
		/// <param name="password">The password (user or owner) of the encrypted document.</param>
		// Token: 0x060068C5 RID: 26821 RVA: 0x0054BBB0 File Offset: 0x0054ABB0
		public void LoadFromFile(string filename, string password)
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
			this.ᜁ = new spr\u2586(filename, password);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="file">The byte array with the file content.</param>
		// Token: 0x060068C6 RID: 26822 RVA: 0x0054BC00 File Offset: 0x0054AC00
		public void LoadFromBytes(byte[] bytes)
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
			this.ᜁ = new spr\u2586(bytes);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="file">The byte array with the file content.</param>
		/// <param name="password">The password (user or owner) of the encrypted document.</param>
		// Token: 0x060068C7 RID: 26823 RVA: 0x0054BC50 File Offset: 0x0054AC50
		public void LoadFromBytes(byte[] bytes, string password)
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
			this.ᜁ = new spr\u2586(bytes, password);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="file">The stream with the file.</param>
		// Token: 0x060068C8 RID: 26824 RVA: 0x0054BCA0 File Offset: 0x0054ACA0
		public void LoadFromStream(Stream stream)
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
			this.ᜁ = new spr\u2586(stream);
			this.ᜀ = true;
		}

		/// <summary>
		/// Initializes a new instance.
		/// </summary>
		/// <param name="file">The stream with the file.</param>
		/// <param name="password">The password (user or owner) of the encrypted document.</param>
		// Token: 0x060068C9 RID: 26825 RVA: 0x0054BCF0 File Offset: 0x0054ACF0
		public void LoadFromStream(Stream stream, string password)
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
			this.ᜁ = new spr\u2586(stream, password);
			this.ᜀ = true;
		}

		/// <summary>
		/// Load file from disk file.
		/// </summary>
		/// <param name="url">url address</param>
		/// <param name="enableJavaScript">Enable javascrpit</param>
		/// <param name="enableHyperlinks">Enable hyperlink</param>
		/// <param name="autoDetectPageBreak">Auto detect page break</param>
		// Token: 0x060068CA RID: 26826 RVA: 0x0054BD40 File Offset: 0x0054AD40
		public void LoadFromHTML(string Url, bool enableJavaScript, bool enableHyperlinks, bool autoDetectPageBreak)
		{
			PdfHtmlLayoutFormat pdfHtmlLayoutFormat;
			for (;;)
			{
				if (true)
				{
				}
				pdfHtmlLayoutFormat = new PdfHtmlLayoutFormat();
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
							goto IL_0062;
						default:
							if (false)
							{
							}
							pdfHtmlLayoutFormat.Layout = PdfLayoutType.Paginate;
							pdfHtmlLayoutFormat.FitToPage = Clip.Width;
							num = 3;
							continue;
						}
						break;
					case 1:
						goto IL_007F;
					case 2:
						if (autoDetectPageBreak)
						{
							num = 0;
							continue;
						}
						goto IL_0062;
					case 3:
						goto IL_009A;
					}
					break;
					IL_0062:
					pdfHtmlLayoutFormat.Layout = PdfLayoutType.OnePage;
					pdfHtmlLayoutFormat.FitToPage = Clip.Width;
					pdfHtmlLayoutFormat.FitToHtml = Clip.Height;
					num = 1;
				}
			}
			IL_007F:
			IL_009A:
			this.Sections.Add().LoadFromHTML(Url, enableJavaScript, enableHyperlinks, pdfHtmlLayoutFormat);
		}

		// Token: 0x060068CB RID: 26827 RVA: 0x0054BE00 File Offset: 0x0054AE00
		public void LoadFromXPS(string fileName)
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
			spr\u231B spr_u231B = new spr\u231B();
			this.ᜁ = spr_u231B.ᜀ(fileName);
		}

		// Token: 0x060068CC RID: 26828 RVA: 0x0054BE50 File Offset: 0x0054AE50
		public void CreateBooklet(string fileName, float width, float height, bool doubleSide)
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
			this.CreateBooklet(fileName, width, height, doubleSide, null, null);
		}

		// Token: 0x060068CD RID: 26829 RVA: 0x0054BE98 File Offset: 0x0054AE98
		public void CreateBooklet(string fileName, float width, float height, bool doubleSide, DrawPageInBookletEventHandler beginDrawPage, DrawPageInBookletEventHandler endDrawPage)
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
			spr\u2586 spr_u = new spr\u2586(fileName);
			this.ᜀ = true;
			this.ᜁ = PdfBookletCreator.ᜀ(spr_u, new SizeF(width, height), doubleSide, this, beginDrawPage, endDrawPage);
		}

		/// <summary>
		/// Closes the document.
		/// </summary>
		/// <param name="completely">if set to <c>true</c> the document should be disposed completely.</param>
		/// <remarks>The document is disposed after calling the Close method. So, the document can not be saved if Close method was invoked.</remarks>
		// Token: 0x060068CE RID: 26830 RVA: 0x0054BEFC File Offset: 0x0054AEFC
		public void Close()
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
			this.Dispose();
		}

		/// <summary>
		/// Saves the document to the specified stream.
		/// </summary>
		/// <param name="stream">The stream object where PDF document will be saved.</param>
		// Token: 0x060068CF RID: 26831 RVA: 0x0054BF40 File Offset: 0x0054AF40
		public void SaveToStream(Stream stream)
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
			this.AllocatedDocument.Save(stream);
		}

		// Token: 0x060068D0 RID: 26832 RVA: 0x0054BF88 File Offset: 0x0054AF88
		public void SaveToHttpResponse(Stream stream, HttpContext response)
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
			this.AllocatedDocument.Save(stream, response);
		}

		/// <summary>
		/// Saves PDF document to file.
		/// </summary>
		/// <param name="filename">File name</param>
		// Token: 0x060068D1 RID: 26833 RVA: 0x0054BFD0 File Offset: 0x0054AFD0
		public void SaveToFile(string filename)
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
			this.AllocatedDocument.Save(filename);
		}

		/// <summary>
		/// Saves PDF document to file.
		/// </summary>
		/// <param name="filename">File name</param>
		// Token: 0x060068D2 RID: 26834 RVA: 0x0054C018 File Offset: 0x0054B018
		public void SaveToFile(string filename, FileFormat fileFormat)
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
			this.AllocatedDocument.Save(filename, fileFormat);
		}

		/// <summary>
		/// Saves PDF document page as image
		/// </summary>
		/// <param name="pageIndex">Page with page index to save as image</param>
		/// <returns>Returns  page as BitmapSource</returns>
		// Token: 0x060068D3 RID: 26835 RVA: 0x0054C060 File Offset: 0x0054B060
		public Bitmap SaveAsImage(int pageIndex)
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
			return this.AllocatedDocument.SaveAsImage(pageIndex);
		}

		// Token: 0x060068D4 RID: 26836 RVA: 0x0054C0A8 File Offset: 0x0054B0A8
		internal Image ᜀ(Stream A_0, int A_1)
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
			return this.AllocatedDocument.ᜀ(A_0, A_1);
		}

		// Token: 0x060068D5 RID: 26837 RVA: 0x0054C0F0 File Offset: 0x0054B0F0
		public void SaveToHttpResponse(string fileName, HttpResponse response, HttpReadType type)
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
			this.AllocatedDocument.Save(fileName, response, type);
		}

		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <value>A new object that is a copy of this instance.</value>
		/// <remarks>The resulting clone must be of the same type as or a compatible type to the original instance.</remarks>
		// Token: 0x060068D6 RID: 26838 RVA: 0x0054C13C File Offset: 0x0054B13C
		public object Clone()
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
			return this.AllocatedDocument.Clone();
		}

		// Token: 0x060068D7 RID: 26839 RVA: 0x0054C184 File Offset: 0x0054B184
		public void AppendPage(PdfDocument doc)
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
			this.AllocatedDocument.ᜁ(doc.AllocatedDocument);
		}

		// Token: 0x060068D8 RID: 26840 RVA: 0x0054C1D0 File Offset: 0x0054B1D0
		public PdfPageBase AppendPage()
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
			return this.AllocatedDocument.Pages.Add();
		}

		/// <summary>
		/// Imports a page.
		/// </summary>
		/// <param name="ldDoc">The loaded document.</param>
		/// <param name="page">The page.</param>
		/// <returns>The page in the target document.</returns>
		// Token: 0x060068D9 RID: 26841 RVA: 0x0054C21C File Offset: 0x0054B21C
		public PdfPageBase InsertPage(PdfDocument doc, PdfPageBase page)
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
			return this.AllocatedDocument.ImportPage(doc.AllocatedDocument, page);
		}

		/// <summary>
		/// Imports a page.
		/// </summary>
		/// <param name="ldDoc">The loaded document.</param>
		/// <param name="pageIndex">Index of the page.</param>
		/// <returns>The page in the target document.</returns>
		// Token: 0x060068DA RID: 26842 RVA: 0x0054C26C File Offset: 0x0054B26C
		public PdfPageBase InsertPage(PdfDocument doc, int pageIndex)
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
			return this.AllocatedDocument.ImportPage(doc.AllocatedDocument, pageIndex);
		}

		/// <summary>
		/// Imports a page range from a loaded document.
		/// </summary>
		/// <param name="ldDoc">The loaded document.</param>
		/// <param name="startIndex">The start page index.</param>
		/// <param name="endIndex">The end page index.</param>
		/// <returns>The last created page in the target document.</returns>
		// Token: 0x060068DB RID: 26843 RVA: 0x0054C2BC File Offset: 0x0054B2BC
		public PdfPageBase InsertPageRange(PdfDocument doc, int startIndex, int endIndex)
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
			return this.AllocatedDocument.ImportPageRange(doc.AllocatedDocument, startIndex, endIndex);
		}

		/// <summary>
		/// Merges the specified source documents and return destination document.
		/// </summary>
		/// <param name="dest">The destination document, where the other documents are merged into.
		/// If it's null a new document object will be created.</param>
		/// <param name="sourceDocuments">The source documents.</param>
		/// <returns>The document containing merged documents.</returns>
		// Token: 0x060068DC RID: 26844 RVA: 0x0054C30C File Offset: 0x0054B30C
		public static PdfDocumentBase Merge(PdfDocumentBase dest, params object[] srcs)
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
			return PdfDocumentBase.Merge(dest, srcs);
		}

		// Token: 0x060068DD RID: 26845 RVA: 0x0054C350 File Offset: 0x0054B350
		internal static PdfNewDocument ᜀ(string[] A_0)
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
			return PdfDocumentBase.ᜀ(A_0);
		}

		// Token: 0x060068DE RID: 26846 RVA: 0x0054C394 File Offset: 0x0054B394
		internal static PdfDocumentBase ᜀ(PdfDocumentBase A_0, spr\u2586 A_1)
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
			return PdfDocumentBase.ᜀ(A_0, A_1);
		}

		/// <summary>
		/// Splits a PDF file to many PDF files, each of them consists of one page from the source file.
		/// </summary>
		/// <param name="destFilePattern">Template for destination file names.</param>
		/// <remarks>
		/// Each destination file will have 'destFileName{0***}' name,
		/// where *** is an optional format string for the number of the
		/// page inside of the source document.
		/// </remarks>
		// Token: 0x060068DF RID: 26847 RVA: 0x0054C3D8 File Offset: 0x0054B3D8
		public void Split(string destFilePattern)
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
			this.Split(destFilePattern, 0);
		}

		/// <summary>
		/// Splits a PDF file to many PDF files, each of them consists of
		/// one page from the source file.
		/// </summary>
		/// <param name="destFilePattern">Template for destination file
		/// names.</param>
		/// <param name="startNumber">The number that is use as a start
		/// point for the page numbering.</param>
		/// <remarks>
		/// Each destination file will have 'destFileName{0***}' name,
		/// where *** is an optional format string for the number of the
		/// page inside of the source document.
		/// </remarks>
		// Token: 0x060068E0 RID: 26848 RVA: 0x0054C41C File Offset: 0x0054B41C
		public void Split(string destFilePattern, int startNumber)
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
			this.AllocatedDocument.Split(destFilePattern, startNumber);
		}

		// Token: 0x040053A6 RID: 21414
		private long \u25D8\u00AC\u008C\u009E;

		// Token: 0x040053A7 RID: 21415
		private byte \u25D9\u0091\u0089\u00AF;

		// Token: 0x040053A8 RID: 21416
		private int[] \u2593\u0096\u00A1\u00AE;

		// Token: 0x040053A9 RID: 21417
		private long[] \u2460\u009C\u0089\u009D;

		// Token: 0x040053AA RID: 21418
		private bool ᜀ;

		// Token: 0x040053AB RID: 21419
		private PdfDocumentBase ᜁ;

		// Token: 0x040053AC RID: 21420
		private int \u2593\u007F\u008C\u00A6;

		// Token: 0x040053AD RID: 21421
		private long \u2593\u008D\u008D\u009C;

		// Token: 0x040053AE RID: 21422
		private bool ᜂ;
	}
}
