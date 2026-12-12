using System;
using System.Drawing;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Class allowing to convert different unit metrics. Converting is 
	/// based on Graphics object DPI settings that is why for differ
	/// graphics settings must be created new instance. For example:
	/// printers often has 300 and greater dpi resolution, for compare
	/// default display screen dpi is 96.
	/// </summary>
	// Token: 0x02000F2A RID: 3882
	public class PdfUnitConvertor
	{
		// Token: 0x06007378 RID: 29560 RVA: 0x005D81C4 File Offset: 0x005D71C4
		static PdfUnitConvertor()
		{
			int num = 13;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			PdfUnitConvertor.ᜀ = 96f;
			PdfUnitConvertor.ᜁ = 96f;
			IntPtr intPtr = sprᱚ.CreateDC(PdfNamedAction.b("쾊쒌\udc8e손\udf92풔캖", num), null, null, IntPtr.Zero);
			PdfUnitConvertor.ᜀ = (float)sprᱚ.GetDeviceCaps(intPtr, 88);
			PdfUnitConvertor.ᜁ = (float)sprᱚ.GetDeviceCaps(intPtr, 90);
			PdfUnitConvertor.ᜂ = (float)sprᱚ.GetDeviceCaps(intPtr, 4);
			PdfUnitConvertor.ᜃ = (float)sprᱚ.GetDeviceCaps(intPtr, 6);
			PdfUnitConvertor.ᜄ = (float)sprᱚ.GetDeviceCaps(intPtr, 8);
			PdfUnitConvertor.ᜅ = (float)sprᱚ.GetDeviceCaps(intPtr, 10);
			sprᱚ.DeleteDC(intPtr);
		}

		// Token: 0x06007379 RID: 29561 RVA: 0x005D8290 File Offset: 0x005D7290
		public PdfUnitConvertor()
		{
			this.ᜀ(PdfUnitConvertor.ᜀ);
		}

		// Token: 0x0600737A RID: 29562 RVA: 0x005D82B0 File Offset: 0x005D72B0
		public PdfUnitConvertor(float dpi)
		{
			this.ᜀ(dpi);
		}

		// Token: 0x0600737B RID: 29563 RVA: 0x005D82CC File Offset: 0x005D72CC
		public PdfUnitConvertor(Graphics g)
		{
			int num = 2;
			base..ctor();
			if (g == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue77f", num));
			}
			this.ᜀ(g.DpiX);
		}

		// Token: 0x0600737C RID: 29564 RVA: 0x005D8310 File Offset: 0x005D7310
		public float ConvertUnits(float value, PdfGraphicsUnit from, PdfGraphicsUnit to)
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
			return this.ConvertFromPixels(this.ConvertToPixels(value, from), to);
		}

		// Token: 0x0600737D RID: 29565 RVA: 0x005D835C File Offset: 0x005D735C
		public float ConvertToPixels(float value, PdfGraphicsUnit from)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return (float)((double)value * this.ᜆ[(int)from]);
		}

		// Token: 0x0600737E RID: 29566 RVA: 0x005D83A8 File Offset: 0x005D73A8
		public RectangleF ConvertToPixels(RectangleF rect, PdfGraphicsUnit from)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			float num = this.ConvertToPixels(rect.X, from);
			float num2 = this.ConvertToPixels(rect.Y, from);
			float num3 = this.ConvertToPixels(rect.Width, from);
			float num4 = this.ConvertToPixels(rect.Height, from);
			return new RectangleF(num, num2, num3, num4);
		}

		// Token: 0x0600737F RID: 29567 RVA: 0x005D8428 File Offset: 0x005D7428
		public PointF ConvertToPixels(PointF point, PdfGraphicsUnit from)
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
			float num = this.ConvertToPixels(point.X, from);
			float num2 = this.ConvertToPixels(point.Y, from);
			return new PointF(num, num2);
		}

		// Token: 0x06007380 RID: 29568 RVA: 0x005D8488 File Offset: 0x005D7488
		public SizeF ConvertToPixels(SizeF size, PdfGraphicsUnit from)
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
			float num = this.ConvertToPixels(size.Width, from);
			float num2 = this.ConvertToPixels(size.Height, from);
			return new SizeF(num, num2);
		}

		// Token: 0x06007381 RID: 29569 RVA: 0x005D84E8 File Offset: 0x005D74E8
		public float ConvertFromPixels(float value, PdfGraphicsUnit to)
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
			return (float)((double)value / this.ᜆ[(int)to]);
		}

		// Token: 0x06007382 RID: 29570 RVA: 0x005D8534 File Offset: 0x005D7534
		public RectangleF ConvertFromPixels(RectangleF rect, PdfGraphicsUnit to)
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
			float num = this.ConvertFromPixels(rect.X, to);
			float num2 = this.ConvertFromPixels(rect.Y, to);
			float num3 = this.ConvertFromPixels(rect.Width, to);
			float num4 = this.ConvertFromPixels(rect.Height, to);
			return new RectangleF(num, num2, num3, num4);
		}

		// Token: 0x06007383 RID: 29571 RVA: 0x005D85B4 File Offset: 0x005D75B4
		public PointF ConvertFromPixels(PointF point, PdfGraphicsUnit to)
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
			float num = this.ConvertFromPixels(point.X, to);
			float num2 = this.ConvertFromPixels(point.Y, to);
			return new PointF(num, num2);
		}

		// Token: 0x06007384 RID: 29572 RVA: 0x005D8614 File Offset: 0x005D7614
		public SizeF ConvertFromPixels(SizeF size, PdfGraphicsUnit to)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			float num = this.ConvertFromPixels(size.Width, to);
			float num2 = this.ConvertFromPixels(size.Height, to);
			return new SizeF(num, num2);
		}

		// Token: 0x06007385 RID: 29573 RVA: 0x005D8674 File Offset: 0x005D7674
		private void ᜀ(float A_0)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜆ = new double[]
			{
				(double)A_0 / 2.54,
				(double)A_0 / 6.0,
				1.0,
				(double)A_0 / 72.0,
				(double)A_0,
				(double)A_0 / 300.0,
				(double)A_0 / 25.4
			};
		}

		// Token: 0x04005F00 RID: 24320
		internal static readonly float ᜀ;

		// Token: 0x04005F01 RID: 24321
		internal static readonly float ᜁ;

		// Token: 0x04005F02 RID: 24322
		internal static readonly float ᜂ;

		// Token: 0x04005F03 RID: 24323
		private int[] \u25D8\u00A0\u009D\u0097;

		// Token: 0x04005F04 RID: 24324
		private byte[] \u2609\u008B\u00A3\u008B;

		// Token: 0x04005F05 RID: 24325
		private string[] \u2460\u008D\u009B\u0085;

		// Token: 0x04005F06 RID: 24326
		private bool \u25D8\u0090\u00B0\u008A;

		// Token: 0x04005F07 RID: 24327
		private bool[] \u2609\u0098\u007F\u00AD;

		// Token: 0x04005F08 RID: 24328
		internal static readonly float ᜃ;

		// Token: 0x04005F09 RID: 24329
		internal static readonly float ᜄ;

		// Token: 0x04005F0A RID: 24330
		private string[] \u2593\u0096\u0080\u00A3;

		// Token: 0x04005F0B RID: 24331
		internal static readonly float ᜅ;

		// Token: 0x04005F0C RID: 24332
		private double[] ᜆ;
	}
}
