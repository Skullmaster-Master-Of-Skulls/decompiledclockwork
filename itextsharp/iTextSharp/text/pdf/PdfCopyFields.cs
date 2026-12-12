using System;
using System.Collections.Generic;
using System.IO;
using iTextSharp.text.pdf.interfaces;
using Org.BouncyCastle.X509;

namespace iTextSharp.text.pdf
{
	/// Concatenates PDF documents including form fields. The rules for the form field
	/// concatenation are the same as in Acrobat. All the documents are kept in memory unlike
	/// PdfCopy.
	/// @author  Paulo Soares (psoares@consiste.pt)
	// Token: 0x02000216 RID: 534
	public class PdfCopyFields : IPdfViewerPreferences, IPdfEncryptionSettings
	{
		/// Creates a new instance.
		/// @param os the output stream
		/// @throws DocumentException on error
		/// @throws IOException on error
		// Token: 0x060014BD RID: 5309 RVA: 0x00075617 File Offset: 0x00074617
		public PdfCopyFields(Stream os)
		{
			this.fc = new PdfCopyFieldsImp(os);
		}

		/// Creates a new instance.
		/// @param os the output stream
		/// @param pdfVersion the pdf version the output will have
		/// @throws DocumentException on error
		/// @throws IOException on error
		// Token: 0x060014BE RID: 5310 RVA: 0x0007562B File Offset: 0x0007462B
		public PdfCopyFields(Stream os, char pdfVersion)
		{
			this.fc = new PdfCopyFieldsImp(os, pdfVersion);
		}

		/// Concatenates a PDF document.
		/// @param reader the PDF document
		/// @throws DocumentException on error
		// Token: 0x060014BF RID: 5311 RVA: 0x00075640 File Offset: 0x00074640
		public void AddDocument(PdfReader reader)
		{
			this.fc.AddDocument(reader);
		}

		// Token: 0x060014C0 RID: 5312 RVA: 0x0007564E File Offset: 0x0007464E
		public void AddDocument(PdfReader reader, IList<int> pagesToKeep)
		{
			this.fc.AddDocument(reader, pagesToKeep);
		}

		/// Concatenates a PDF document selecting the pages to keep. The pages are described as
		/// ranges. The page ordering can be changed but
		/// no page repetitions are allowed.
		/// @param reader the PDF document
		/// @param ranges the comma separated ranges as described in {@link SequenceList}
		/// @throws DocumentException on error
		// Token: 0x060014C1 RID: 5313 RVA: 0x0007565D File Offset: 0x0007465D
		public void AddDocument(PdfReader reader, string ranges)
		{
			this.fc.AddDocument(reader, SequenceList.Expand(ranges, reader.NumberOfPages));
		}

		/// Sets the encryption options for this document. The userPassword and the
		///  ownerPassword can be null or have zero length. In this case the ownerPassword
		///  is replaced by a random string. The open permissions for the document can be
		///  AllowPrinting, AllowModifyContents, AllowCopy, AllowModifyAnnotations,
		///  AllowFillIn, AllowScreenReaders, AllowAssembly and AllowDegradedPrinting.
		///  The permissions can be combined by ORing them.
		/// @param userPassword the user password. Can be null or empty
		/// @param ownerPassword the owner password. Can be null or empty
		/// @param permissions the user permissions
		/// @param strength128Bits <code>true</code> for 128 bit key length, <code>false</code> for 40 bit key length
		/// @throws DocumentException if the document is already open
		// Token: 0x060014C2 RID: 5314 RVA: 0x00075677 File Offset: 0x00074677
		public void SetEncryption(byte[] userPassword, byte[] ownerPassword, int permissions, bool strength128Bits)
		{
			this.fc.SetEncryption(userPassword, ownerPassword, permissions, strength128Bits ? 1 : 0);
		}

		/// Sets the encryption options for this document. The userPassword and the
		///  ownerPassword can be null or have zero length. In this case the ownerPassword
		///  is replaced by a random string. The open permissions for the document can be
		///  AllowPrinting, AllowModifyContents, AllowCopy, AllowModifyAnnotations,
		///  AllowFillIn, AllowScreenReaders, AllowAssembly and AllowDegradedPrinting.
		///  The permissions can be combined by ORing them.
		/// @param strength true for 128 bit key length. false for 40 bit key length
		/// @param userPassword the user password. Can be null or empty
		/// @param ownerPassword the owner password. Can be null or empty
		/// @param permissions the user permissions
		/// @throws DocumentException if the document is already open
		// Token: 0x060014C3 RID: 5315 RVA: 0x0007568F File Offset: 0x0007468F
		public void SetEncryption(bool strength, string userPassword, string ownerPassword, int permissions)
		{
			this.SetEncryption(DocWriter.GetISOBytes(userPassword), DocWriter.GetISOBytes(ownerPassword), permissions, strength);
		}

		/// Closes the output document.
		// Token: 0x060014C4 RID: 5316 RVA: 0x000756A6 File Offset: 0x000746A6
		public void Close()
		{
			this.fc.Close();
		}

		/// Opens the document. This is usually not needed as AddDocument() will do it
		/// automatically.
		// Token: 0x060014C5 RID: 5317 RVA: 0x000756B3 File Offset: 0x000746B3
		public void Open()
		{
			this.fc.OpenDoc();
		}

		/// Adds JavaScript to the global document
		/// @param js the JavaScript
		// Token: 0x060014C6 RID: 5318 RVA: 0x000756C0 File Offset: 0x000746C0
		public void AddJavaScript(string js)
		{
			this.fc.AddJavaScript(js, !PdfEncodings.IsPdfDocEncoding(js));
		}

		/// Sets the bookmarks. The list structure is defined in
		/// {@link SimpleBookmark}.
		/// @param outlines the bookmarks or <CODE>null</CODE> to remove any
		// Token: 0x170003DC RID: 988
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x000756D7 File Offset: 0x000746D7
		public IList<Dictionary<string, object>> Outlines
		{
			set
			{
				this.fc.Outlines = value;
			}
		}

		/// Gets the underlying PdfWriter.
		/// @return the underlying PdfWriter
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x000756E5 File Offset: 0x000746E5
		public PdfWriter Writer
		{
			get
			{
				return this.fc;
			}
		}

		/// Gets the 1.5 compression status.
		/// @return <code>true</code> if the 1.5 compression is on
		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060014C9 RID: 5321 RVA: 0x000756ED File Offset: 0x000746ED
		public bool FullCompression
		{
			get
			{
				return this.fc.FullCompression;
			}
		}

		// Token: 0x060014CA RID: 5322 RVA: 0x000756FA File Offset: 0x000746FA
		public void SetFullCompression()
		{
			this.fc.SetFullCompression();
		}

		/// @see com.lowagie.text.pdf.interfaces.PdfEncryptionSettings#setEncryption(byte[], byte[], int, int)
		// Token: 0x060014CB RID: 5323 RVA: 0x00075707 File Offset: 0x00074707
		public void SetEncryption(byte[] userPassword, byte[] ownerPassword, int permissions, int encryptionType)
		{
			this.fc.SetEncryption(userPassword, ownerPassword, permissions, encryptionType);
		}

		/// @see com.lowagie.text.pdf.interfaces.PdfViewerPreferences#addViewerPreference(com.lowagie.text.pdf.PdfName, com.lowagie.text.pdf.PdfObject)
		// Token: 0x060014CC RID: 5324 RVA: 0x00075719 File Offset: 0x00074719
		public void AddViewerPreference(PdfName key, PdfObject value)
		{
			this.fc.AddViewerPreference(key, value);
		}

		/// @see com.lowagie.text.pdf.interfaces.PdfViewerPreferences#setViewerPreferences(int)
		// Token: 0x170003DF RID: 991
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x00075728 File Offset: 0x00074728
		public int ViewerPreferences
		{
			set
			{
				this.fc.ViewerPreferences = value;
			}
		}

		/// @see com.lowagie.text.pdf.interfaces.PdfEncryptionSettings#setEncryption(java.security.cert.Certificate[], int[], int)
		// Token: 0x060014CE RID: 5326 RVA: 0x00075736 File Offset: 0x00074736
		public void SetEncryption(X509Certificate[] certs, int[] permissions, int encryptionType)
		{
			this.fc.SetEncryption(certs, permissions, encryptionType);
		}

		// Token: 0x04000E21 RID: 3617
		private PdfCopyFieldsImp fc;
	}
}
