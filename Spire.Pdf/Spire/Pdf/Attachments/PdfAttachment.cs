using System;
using System.IO;
using Spire.Pdf.General;

namespace Spire.Pdf.Attachments
{
	/// <summary>
	/// Represents attachments of the Pdf document.
	/// </summary>
	// Token: 0x0200000A RID: 10
	public class PdfAttachment : PdfEmbeddedFileSpecification
	{
		/// <param name="fileName">Name of the file.</param>
		// Token: 0x06000033 RID: 51 RVA: 0x00039DC4 File Offset: 0x00038DC4
		public PdfAttachment(string fileName)
			: base(fileName)
		{
		}

		/// <param name="fileName">Name of the file.</param>
		/// <param name="data">The data to be attached as a file.</param>
		// Token: 0x06000034 RID: 52 RVA: 0x00039DD8 File Offset: 0x00038DD8
		public PdfAttachment(string fileName, byte[] data)
			: base(fileName, data)
		{
		}

		/// <param name="fileName">Name of the file.</param>
		/// <param name="stream">The stream.</param>
		// Token: 0x06000035 RID: 53 RVA: 0x00039DF0 File Offset: 0x00038DF0
		public PdfAttachment(string fileName, Stream stream)
			: base(fileName, stream)
		{
		}
	}
}
