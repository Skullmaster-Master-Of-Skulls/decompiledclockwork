using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

namespace Spire.Pdf.AutomaticFields
{
	/// <summary>
	/// Represents automatic field which value is dynamically evaluated.
	/// </summary>
	// Token: 0x02000EB1 RID: 3761
	public abstract class PdfDynamicField : PdfAutomaticField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06006E1A RID: 28186 RVA: 0x00594518 File Offset: 0x00593518
		public PdfDynamicField()
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		// Token: 0x06006E1B RID: 28187 RVA: 0x0059452C File Offset: 0x0059352C
		public PdfDynamicField(PdfFontBase font)
			: base(font)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="brush">The brush.</param>
		// Token: 0x06006E1C RID: 28188 RVA: 0x00594540 File Offset: 0x00593540
		public PdfDynamicField(PdfFontBase font, PdfBrush brush)
			: base(font, brush)
		{
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="font">The font.</param>
		/// <param name="bounds">The bounds.</param>
		// Token: 0x06006E1D RID: 28189 RVA: 0x00594558 File Offset: 0x00593558
		public PdfDynamicField(PdfFontBase font, RectangleF bounds)
			: base(font, bounds)
		{
		}

		// Token: 0x06006E1E RID: 28190 RVA: 0x00594570 File Offset: 0x00593570
		internal static PdfNewPage ᜁ(PdfCanvas A_0)
		{
			int num = 17;
			PdfNewPage pdfNewPage = A_0.Page as PdfNewPage;
			if (pdfNewPage != null)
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
					return pdfNewPage;
				}
			}
			if (true)
			{
			}
			throw new NotSupportedException(PdfNamedAction.b("\udb8e戀\uf692떔\uf196\uf098ﺚ\uf19cﮞ膠풢쒤풦覨\udbaa솬캮튰횲톴鞶횸햺鶼톾껀럂\ue5c4韆귈귊菌\uaaceꛐ菒듔냖볘ﯚ뻜돞胠郢雤쟦胨藪黬鯮郰鷲雴鋶ퟸ", num));
		}

		// Token: 0x06006E1F RID: 28191 RVA: 0x005945DC File Offset: 0x005935DC
		internal static PdfPageWidget ᜀ(PdfCanvas A_0)
		{
			int num = 19;
			PdfPageWidget pdfPageWidget = A_0.Page as PdfPageWidget;
			if (pdfPageWidget != null)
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
					return pdfPageWidget;
				}
			}
			if (true)
			{
			}
			throw new NotSupportedException(PdfNamedAction.b("얐ﮒ\uf094랖ﾘ\uf29a\uf89c\uf39e얠莢튤욦\udaa8讪\uddac쎮킰킲킴펶馸풺펼龾꿀곂뇄\ue7c6駈꿊ꯌ臎듐ꓒ藔뛖뻘뻚\ufddc볞跠苢雤铦짨苪菬鳮藰鋲鯴银鳸헺", num));
		}
	}
}
