using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Base class for the main shapes.
	/// </summary>
	// Token: 0x02000ED7 RID: 3799
	public abstract class PdfShapeWidget : PdfLayoutWidget
	{
		/// <summary>
		/// Gets the bounds.
		/// </summary>
		/// <returns>rect</returns>
		// Token: 0x06006EEE RID: 28398 RVA: 0x005A262C File Offset: 0x005A162C
		public RectangleF GetBounds()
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
			return this.GetBoundsInternal();
		}

		// Token: 0x06006EEF RID: 28399
		protected abstract RectangleF GetBoundsInternal();

		// Token: 0x06006EF0 RID: 28400 RVA: 0x005A2670 File Offset: 0x005A1670
		protected override PdfLayoutResult Layout(PdfLayoutParams param)
		{
			int num = 7;
			if (param == null)
			{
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
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686ﮈ\uea8a\ue08c", num));
			}
			sprᯞ sprᯞ = new sprᯞ(this);
			return sprᯞ.ᜃ(param);
		}
	}
}
