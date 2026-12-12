using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Exceptions
{
	/// <summary>
	/// Exception of this type is raised when the document contains object which are not 
	/// supported by current document standard.
	/// </summary>
	// Token: 0x02000E4B RID: 3659
	[Serializable]
	public class PdfConformanceException : PdfDocumentException
	{
		/// <summary>
		/// Initializes object with default error message.
		/// </summary>
		// Token: 0x06006C88 RID: 27784 RVA: 0x00585B14 File Offset: 0x00584B14
		public PdfConformanceException()
		{
			int num = 8;
			this..ctor(PdfNamedAction.b("횅첇첉겋춍ﾏﲑ\uf293秊\uea97\uf799ﶛ\uf09d쎟잡覣쪥춧\udca9즫슭邯ힱ첳햵\uddb7쪹좻ힽ꾿곁\ueac3", num));
		}

		/// <summary>
		/// Initializes object with default error message and inner
		/// exception object.
		/// </summary>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06006C89 RID: 27785 RVA: 0x00585B40 File Offset: 0x00584B40
		public PdfConformanceException(Exception innerException)
		{
			int num = 16;
			this..ctor(PdfNamedAction.b("\ude8d풏풑뒓햕\uf797\uf499瀞\uf19d튟쾡얣좥쮧쾩膫슭햯쒱톳\udab5颷\udfb9쒻\uddbdꖿ닁냃꿅Ꟈ\ua4c9\ue2cb", num), innerException);
		}

		/// <summary>
		/// Initializes object by specified error message.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		// Token: 0x06006C8A RID: 27786 RVA: 0x00585B6C File Offset: 0x00584B6C
		public PdfConformanceException(string message)
			: base(message)
		{
		}

		/// <summary>
		/// Initializes object with specified error message and inner
		/// exception object.
		/// </summary>
		/// <param name="message">User defined error message.</param>
		/// <param name="innerException">The inner exception.</param>
		// Token: 0x06006C8B RID: 27787 RVA: 0x00585B80 File Offset: 0x00584B80
		public PdfConformanceException(string message, Exception innerException)
			: base(message, innerException)
		{
		}

		// Token: 0x04005779 RID: 22393
		private float \u2460\u009E\u00B0\u00A7;

		// Token: 0x0400577A RID: 22394
		private int[] \u25D8\u0090\u0089\u0099;

		// Token: 0x0400577B RID: 22395
		private const string ᜀ = "PDF Conformance-level exception.";
	}
}
