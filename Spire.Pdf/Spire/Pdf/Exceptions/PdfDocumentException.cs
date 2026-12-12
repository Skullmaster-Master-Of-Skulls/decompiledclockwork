using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Exceptions
{
	/// <summary>
	/// Base PDF document exception.
	/// </summary>
	// Token: 0x02000E49 RID: 3657
	public class PdfDocumentException : PdfException
	{
		/// <summary>
		/// Initializes object by default error message.
		/// </summary>
		// Token: 0x06006C80 RID: 27776 RVA: 0x00585A0C File Offset: 0x00584A0C
		public PdfDocumentException()
		{
			int num = 5;
			this..ctor(PdfNamedAction.b("얂\ue484\uf386\ue888\ue78a권\uea8e\ue390\ue192杖\ue596릘\uf49a\uf39c뾞햠쮢삤螦춨쒪캬\udaae\udcb0횲\udbb4쎶馸ힺ\ud8bc즾꓀꿂\uebc4", num));
		}

		/// <summary>
		/// Initializes object by default error message and inner
		/// exception object.
		/// </summary>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06006C81 RID: 27777 RVA: 0x00585A38 File Offset: 0x00584A38
		public PdfDocumentException(Exception innerException)
		{
			int num = 17;
			this..ctor(PdfNamedAction.b("즎\uf090\ue792\uf494ﮖ릘ﺚ\uef9c\ued9e캠톢薤좦잨讪\ud9ac잮풰鎲톴\ud8b6\udab8캺킼\udabe꿀럂\ue5c4ꯆ곈뷊\ua8ccꏎ\uffd0", num), innerException);
		}

		/// <summary>
		/// Initializes object by specified error message.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		// Token: 0x06006C82 RID: 27778 RVA: 0x00585A64 File Offset: 0x00584A64
		public PdfDocumentException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes object by specified error message and inner
		/// exception object.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06006C83 RID: 27779 RVA: 0x00585A78 File Offset: 0x00584A78
		public PdfDocumentException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x04005772 RID: 22386
		private string \u2593\u0084\u0080\u00B0;

		// Token: 0x04005773 RID: 22387
		private bool[] \u25D9\u0082\u00A4\u009F;

		// Token: 0x04005774 RID: 22388
		private string \u2593\u0088\u00A7\u00AE;

		// Token: 0x04005775 RID: 22389
		private long[] \u2460\u00AE\u0088\u0097;

		// Token: 0x04005776 RID: 22390
		private const string ᜀ = "Fatal error on the document level.";
	}
}
