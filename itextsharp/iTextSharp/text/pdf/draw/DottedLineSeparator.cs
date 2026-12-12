using System;

namespace iTextSharp.text.pdf.draw
{
	/// Element that draws a dotted line from left to right.
	/// Can be added directly to a document or column.
	/// Can also be used to create a separator chunk.
	/// @since   2.1.2 
	// Token: 0x020004EE RID: 1262
	public class DottedLineSeparator : LineSeparator
	{
		/// @see com.lowagie.text.pdf.draw.DrawInterface#draw(com.lowagie.text.pdf.PdfContentByte, float, float, float, float, float)
		// Token: 0x06002B2F RID: 11055 RVA: 0x00105CCC File Offset: 0x00104CCC
		public override void Draw(PdfContentByte canvas, float llx, float lly, float urx, float ury, float y)
		{
			canvas.SaveState();
			canvas.SetLineWidth(this.lineWidth);
			canvas.SetLineCap(1);
			canvas.SetLineDash(0f, this.gap, this.gap / 2f);
			base.DrawLine(canvas, llx, urx, y);
			canvas.RestoreState();
		}

		/// Setter for the gap between the center of the dots of the dotted line.
		/// @param   gap the gap between the center of the dots
		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06002B30 RID: 11056 RVA: 0x00105D21 File Offset: 0x00104D21
		// (set) Token: 0x06002B31 RID: 11057 RVA: 0x00105D29 File Offset: 0x00104D29
		public float Gap
		{
			get
			{
				return this.gap;
			}
			set
			{
				this.gap = value;
			}
		}

		/// the gap between the dots. 
		// Token: 0x04001DD3 RID: 7635
		protected float gap = 5f;
	}
}
