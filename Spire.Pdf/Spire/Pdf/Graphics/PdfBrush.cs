using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Represents the abstract brush, which containing a basic functionality of a brush.
	/// </summary>
	// Token: 0x02000EE8 RID: 3816
	public abstract class PdfBrush : ICloneable
	{
		// Token: 0x06007065 RID: 28773
		internal abstract bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace);

		// Token: 0x06007066 RID: 28774
		internal abstract bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased, bool indexed);

		// Token: 0x06007067 RID: 28775
		internal abstract bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check);

		// Token: 0x06007068 RID: 28776
		internal abstract bool MonitorChanges(PdfBrush brush, sprℂ streamWriter, PdfCanvas.ᜀ getResources, bool saveChanges, PdfColorSpace currentColorSpace, bool check, bool iccbased);

		// Token: 0x06007069 RID: 28777
		internal abstract void ResetChanges(sprℂ streamWriter);

		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <returns>
		/// A new object that is a copy of this instance.
		/// </returns>
		// Token: 0x0600706A RID: 28778 RVA: 0x005B1EF4 File Offset: 0x005B0EF4
		object ICloneable.Clone()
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
			return this.Clone();
		}

		/// <summary>
		/// Creates a new copy of a brush.
		/// </summary>
		/// <returns>A new instance of the Brush class.</returns>
		// Token: 0x0600706B RID: 28779
		public abstract PdfBrush Clone();
	}
}
