using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the annotation with associated action.
	/// </summary>
	// Token: 0x020000B7 RID: 183
	public class PdfActionAnnotation : PdfActionLinkAnnotation
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="rectangle">Bounds of the annotation.</param>
		/// <param name="action">The Pdf action.</param>
		// Token: 0x06000691 RID: 1681 RVA: 0x0009CE6C File Offset: 0x0009BE6C
		public PdfActionAnnotation(RectangleF rectangle, PdfAction action)
			: base(rectangle, action)
		{
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0009CE84 File Offset: 0x0009BE84
		protected override void Save()
		{
			int num = 7;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.Save();
			base.Dictionary.ᜀ(PdfNamedAction.b("쒄", num), this.Action);
		}
	}
}
