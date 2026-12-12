using System;

namespace iTextSharp.text.pdf
{
	/// Beginning with BaseVersion 1.7, the extensions dictionary lets developers
	/// designate that a given document contains extensions to PDF. The presence
	/// of the extension dictionary in a document indicates that it may contain
	/// developer-specific PDF properties that extend a particular base version
	/// of the PDF specification.
	/// The extensions dictionary enables developers to identify their own extensions
	/// relative to a base version of PDF. Additionally, the convention identifies
	/// extension levels relative to that base version. The intent of this dictionary
	/// is to enable developers of PDF-producing applications to identify company-specific
	/// specifications (such as this one) that PDF-consuming applications use to
	/// interpret the extensions.
	/// @since   2.1.6
	// Token: 0x02000161 RID: 353
	public class PdfDeveloperExtension
	{
		/// Creates a PdfDeveloperExtension object.
		/// @param prefix    the prefix referring to the developer
		/// @param baseversion   the number of the base version
		/// @param extensionLevel    the extension level within the baseverion.
		// Token: 0x06000D57 RID: 3415 RVA: 0x000499D5 File Offset: 0x000489D5
		public PdfDeveloperExtension(PdfName prefix, PdfName baseversion, int extensionLevel)
		{
			this.prefix = prefix;
			this.baseversion = baseversion;
			this.extensionLevel = extensionLevel;
		}

		/// Gets the prefix name.
		/// @return  a PdfName
		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x000499F2 File Offset: 0x000489F2
		public PdfName Prefix
		{
			get
			{
				return this.prefix;
			}
		}

		/// Gets the baseversion name.
		/// @return  a PdfName
		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x000499FA File Offset: 0x000489FA
		public PdfName Baseversion
		{
			get
			{
				return this.baseversion;
			}
		}

		/// Gets the extension level within the baseversion.
		/// @return  an integer
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x00049A02 File Offset: 0x00048A02
		public int ExtensionLevel
		{
			get
			{
				return this.extensionLevel;
			}
		}

		/// Generations the developer extension dictionary corresponding
		/// with the prefix.
		/// @return  a PdfDictionary
		// Token: 0x06000D5B RID: 3419 RVA: 0x00049A0C File Offset: 0x00048A0C
		public PdfDictionary GetDeveloperExtensions()
		{
			PdfDictionary pdfDictionary = new PdfDictionary();
			pdfDictionary.Put(PdfName.BASEVERSION, this.baseversion);
			pdfDictionary.Put(PdfName.EXTENSIONLEVEL, new PdfNumber(this.extensionLevel));
			return pdfDictionary;
		}

		/// An instance of this class for Adobe 1.7 Extension level 3. 
		// Token: 0x040009F0 RID: 2544
		public static readonly PdfDeveloperExtension ADOBE_1_7_EXTENSIONLEVEL3 = new PdfDeveloperExtension(PdfName.ADBE, PdfWriter.PDF_VERSION_1_7, 3);

		/// The prefix used in the Extensions dictionary added to the Catalog. 
		// Token: 0x040009F1 RID: 2545
		protected PdfName prefix;

		/// The base version. 
		// Token: 0x040009F2 RID: 2546
		protected PdfName baseversion;

		/// The extension level within the baseversion. 
		// Token: 0x040009F3 RID: 2547
		protected int extensionLevel;
	}
}
