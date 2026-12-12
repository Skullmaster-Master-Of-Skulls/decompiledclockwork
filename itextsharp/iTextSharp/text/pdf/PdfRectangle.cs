using System;

namespace iTextSharp.text.pdf
{
	// Token: 0x020005D1 RID: 1489
	public class PdfRectangle : PdfArray
	{
		/// Constructs a <CODE>PdfRectangle</CODE>-object.
		///
		/// @param       llx         lower left x
		/// @param       lly         lower left y
		/// @param       urx         upper right x
		/// @param       ury         upper right y
		///
		/// @since       rugPdf0.10
		// Token: 0x06003348 RID: 13128 RVA: 0x0013E7CC File Offset: 0x0013D7CC
		public PdfRectangle(float llx, float lly, float urx, float ury, int rotation)
		{
			if (rotation == 90 || rotation == 270)
			{
				this.llx = lly;
				this.lly = llx;
				this.urx = ury;
				this.ury = urx;
			}
			else
			{
				this.llx = llx;
				this.lly = lly;
				this.urx = urx;
				this.ury = ury;
			}
			base.Add(new PdfNumber(this.llx));
			base.Add(new PdfNumber(this.lly));
			base.Add(new PdfNumber(this.urx));
			base.Add(new PdfNumber(this.ury));
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x0013E872 File Offset: 0x0013D872
		public PdfRectangle(float llx, float lly, float urx, float ury)
			: this(llx, lly, urx, ury, 0)
		{
		}

		/// Constructs a <CODE>PdfRectangle</CODE>-object starting from the origin (0, 0).
		///
		/// @param       urx         upper right x
		/// @param       ury         upper right y
		// Token: 0x0600334A RID: 13130 RVA: 0x0013E880 File Offset: 0x0013D880
		public PdfRectangle(float urx, float ury, int rotation)
			: this(0f, 0f, urx, ury, rotation)
		{
		}

		// Token: 0x0600334B RID: 13131 RVA: 0x0013E895 File Offset: 0x0013D895
		public PdfRectangle(float urx, float ury)
			: this(0f, 0f, urx, ury, 0)
		{
		}

		/// Constructs a <CODE>PdfRectangle</CODE>-object with a <CODE>Rectangle</CODE>-object.
		///
		/// @param   rectangle   a <CODE>Rectangle</CODE>
		// Token: 0x0600334C RID: 13132 RVA: 0x0013E8AA File Offset: 0x0013D8AA
		public PdfRectangle(Rectangle rectangle, int rotation)
			: this(rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Top, rotation)
		{
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x0013E8CB File Offset: 0x0013D8CB
		public PdfRectangle(Rectangle rectangle)
			: this(rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Top, 0)
		{
		}

		/// Returns the high level version of this PdfRectangle
		/// @return this PdfRectangle translated to class Rectangle
		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x0600334E RID: 13134 RVA: 0x0013E8EC File Offset: 0x0013D8EC
		public Rectangle Rectangle
		{
			get
			{
				return new Rectangle(this.Left, this.Bottom, this.Right, this.Top);
			}
		}

		/// Overrides the <CODE>add</CODE>-method in <CODE>PdfArray</CODE> in order to prevent the adding of extra object to the array.
		///
		/// @param       object          <CODE>PdfObject</CODE> to add (will not be added here)
		/// @return      <CODE>false</CODE>
		// Token: 0x0600334F RID: 13135 RVA: 0x0013E90B File Offset: 0x0013D90B
		public override bool Add(PdfObject obj)
		{
			return false;
		}

		/// Block changes to the underlying PdfArray
		/// @param values stuff we'll ignore.  Ha!
		/// @return false.  You can't add anything to a PdfRectangle
		/// @since 2.1.5
		// Token: 0x06003350 RID: 13136 RVA: 0x0013E90E File Offset: 0x0013D90E
		public override bool Add(float[] values)
		{
			return false;
		}

		/// Block changes to the underlying PdfArray
		/// @param values stuff we'll ignore.  Ha!
		/// @return false.  You can't add anything to a PdfRectangle
		/// @since 2.1.5
		// Token: 0x06003351 RID: 13137 RVA: 0x0013E911 File Offset: 0x0013D911
		public override bool Add(int[] values)
		{
			return false;
		}

		/// Block changes to the underlying PdfArray
		/// @param object Ignored.
		/// @since 2.1.5
		// Token: 0x06003352 RID: 13138 RVA: 0x0013E914 File Offset: 0x0013D914
		public override void AddFirst(PdfObject obj)
		{
		}

		/// Returns the lower left x-coordinate.
		///
		/// @return      the lower left x-coordinaat
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06003353 RID: 13139 RVA: 0x0013E916 File Offset: 0x0013D916
		public float Left
		{
			get
			{
				return this.llx;
			}
		}

		/// Returns the upper right x-coordinate.
		///
		/// @return      the upper right x-coordinate
		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06003354 RID: 13140 RVA: 0x0013E91E File Offset: 0x0013D91E
		public float Right
		{
			get
			{
				return this.urx;
			}
		}

		/// Returns the upper right y-coordinate.
		///
		/// @return      the upper right y-coordinate
		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06003355 RID: 13141 RVA: 0x0013E926 File Offset: 0x0013D926
		public float Top
		{
			get
			{
				return this.ury;
			}
		}

		/// Returns the lower left y-coordinate.
		///
		/// @return      the lower left y-coordinate
		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06003356 RID: 13142 RVA: 0x0013E92E File Offset: 0x0013D92E
		public float Bottom
		{
			get
			{
				return this.lly;
			}
		}

		/// Returns the lower left x-coordinate, considering a given margin.
		///
		/// @param       margin      a margin
		/// @return      the lower left x-coordinate
		// Token: 0x06003357 RID: 13143 RVA: 0x0013E936 File Offset: 0x0013D936
		public float GetLeft(int margin)
		{
			return this.llx + (float)margin;
		}

		/// Returns the upper right x-coordinate, considering a given margin.
		///
		/// @param       margin      a margin
		/// @return      the upper right x-coordinate
		// Token: 0x06003358 RID: 13144 RVA: 0x0013E941 File Offset: 0x0013D941
		public float GetRight(int margin)
		{
			return this.urx - (float)margin;
		}

		/// Returns the upper right y-coordinate, considering a given margin.
		///
		/// @param       margin      a margin
		/// @return      the upper right y-coordinate
		// Token: 0x06003359 RID: 13145 RVA: 0x0013E94C File Offset: 0x0013D94C
		public float GetTop(int margin)
		{
			return this.ury - (float)margin;
		}

		/// Returns the lower left y-coordinate, considering a given margin.
		///
		/// @param       margin      a margin
		/// @return      the lower left y-coordinate
		// Token: 0x0600335A RID: 13146 RVA: 0x0013E957 File Offset: 0x0013D957
		public float GetBottom(int margin)
		{
			return this.lly + (float)margin;
		}

		/// Returns the width of the rectangle.
		///
		/// @return      a width
		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x0600335B RID: 13147 RVA: 0x0013E962 File Offset: 0x0013D962
		public float Width
		{
			get
			{
				return this.urx - this.llx;
			}
		}

		/// Returns the height of the rectangle.
		///
		/// @return      a height
		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x0600335C RID: 13148 RVA: 0x0013E971 File Offset: 0x0013D971
		public float Height
		{
			get
			{
				return this.ury - this.lly;
			}
		}

		/// Swaps the values of urx and ury and of lly and llx in order to rotate the rectangle.
		///
		/// @return      a <CODE>PdfRectangle</CODE>
		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x0600335D RID: 13149 RVA: 0x0013E980 File Offset: 0x0013D980
		public PdfRectangle Rotate
		{
			get
			{
				return new PdfRectangle(this.lly, this.llx, this.ury, this.urx, 0);
			}
		}

		/// lower left x 
		// Token: 0x040022CD RID: 8909
		private float llx;

		/// lower left y 
		// Token: 0x040022CE RID: 8910
		private float lly;

		/// upper right x 
		// Token: 0x040022CF RID: 8911
		private float urx;

		/// upper right y 
		// Token: 0x040022D0 RID: 8912
		private float ury;
	}
}
