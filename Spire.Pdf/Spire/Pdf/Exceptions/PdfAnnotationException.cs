using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Exceptions
{
	/// <summary>
	/// Exception of this type is raised when annotation object is used incorrectly.
	/// </summary>
	// Token: 0x02000E4A RID: 3658
	public class PdfAnnotationException : PdfDocumentException
	{
		/// <summary>
		/// Initializes object with default error message.
		/// </summary>
		// Token: 0x06006C84 RID: 27780 RVA: 0x00585A90 File Offset: 0x00584A90
		public PdfAnnotationException()
		{
			int num = 6;
			this..ctor(PdfNamedAction.b("풃슅캇ꪉ춋\ue08dﺏ\ufd91\ue093\uf795\uec97\uf399\uf39b\uf09d肟잡\udca3얥춧\udaa9\ud8ab잭\udfaf\udcb1骳", num));
		}

		/// <summary>
		/// Initializes object with default error message and inner
		/// exception object.
		/// </summary>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06006C85 RID: 27781 RVA: 0x00585ABC File Offset: 0x00584ABC
		public PdfAnnotationException(Exception innerException)
		{
			int num = 0;
			this..ctor(PdfNamedAction.b("\u2e7d쑿쒁ꒃ입\ue687\ue489\ue38b揄\uf18f\ue691ﶓ秊\uf697몙鍊\ue69d쎟잡풣튥솧얩슫肭", num), innerException);
		}

		/// <summary>
		/// Initializes object by specified error message.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		// Token: 0x06006C86 RID: 27782 RVA: 0x00585AE8 File Offset: 0x00584AE8
		public PdfAnnotationException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes object with specified error message and inner
		/// exception object.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06006C87 RID: 27783 RVA: 0x00585AFC File Offset: 0x00584AFC
		public PdfAnnotationException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x04005777 RID: 22391
		private int \u2593\u008E\u0086\u0089;

		// Token: 0x04005778 RID: 22392
		private const string ᜀ = "PDF Annotation exception.";
	}
}
