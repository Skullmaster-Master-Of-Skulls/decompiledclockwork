using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;

namespace Telerik.Charting
{
	/// <summary>
	/// Chart graphics class. Wrapper over the System.Drawing.Graphics.
	/// </summary>
	// Token: 0x020016DA RID: 5850
	internal class ChartGraphics : IDisposable
	{
		/// <summary>
		/// Apply TranslateTransform with fixed displacements
		/// </summary>
		// Token: 0x0600E1E3 RID: 57827 RVA: 0x0032379E File Offset: 0x0032199E
		internal void TranslateTransformDefault()
		{
			this.chartGraphicsGraphics.TranslateTransform(this.translateTransformDefaultX, this.translateTransformDefaultY, this.translateTransformDefaultOrder);
		}

		/// <summary>
		/// Apply TranslateTransform with fixed negative displacements
		/// </summary>
		// Token: 0x0600E1E4 RID: 57828 RVA: 0x003237BD File Offset: 0x003219BD
		internal void DropTranslateTransformDefault()
		{
			this.chartGraphicsGraphics.TranslateTransform(-this.translateTransformDefaultX, -this.translateTransformDefaultY, this.translateTransformDefaultOrder);
		}

		/// <summary>
		/// Base System.Drawing.Graphics object
		/// </summary>
		// Token: 0x17004541 RID: 17729
		// (get) Token: 0x0600E1E5 RID: 57829 RVA: 0x003237DE File Offset: 0x003219DE
		// (set) Token: 0x0600E1E6 RID: 57830 RVA: 0x003237E6 File Offset: 0x003219E6
		internal Graphics Graphics
		{
			get
			{
				return this.chartGraphicsGraphics;
			}
			set
			{
				this.chartGraphicsGraphics = value;
			}
		}

		/// <summary>
		/// Create instance of class
		/// </summary>
		/// <param name="graphics">System.Drawing.Graphics object</param>
		// Token: 0x0600E1E7 RID: 57831 RVA: 0x003237EF File Offset: 0x003219EF
		internal ChartGraphics(Graphics graphics)
		{
			this.chartGraphicsGraphics = graphics;
			this.translateTransformDefaultX = 0f;
			this.translateTransformDefaultY = 0f;
			this.translateTransformDefaultOrder = MatrixOrder.Prepend;
		}

		/// <summary>
		/// Apply TranslateTransform with fixed displacements and sets its
		/// </summary>
		/// <param name="dx">Fixed displacement for X coordinate</param>
		/// <param name="dy">Fixed displacement for Y coordinate</param>
		// Token: 0x0600E1E8 RID: 57832 RVA: 0x0032381B File Offset: 0x00321A1B
		internal void TranslateTransformDefault(float dx, float dy)
		{
			this.translateTransformDefaultX = dx;
			this.translateTransformDefaultY = dy;
			this.TranslateTransformDefault();
		}

		/// <summary>
		/// Apply TranslateTransform with fixed displacements and sets its
		/// </summary>
		/// <param name="dx">Fixed displacement for X coordinate</param>
		/// <param name="dy">Fixed displacement for Y coordinate</param>
		/// <param name="order">Matrix order</param>
		// Token: 0x0600E1E9 RID: 57833 RVA: 0x00323831 File Offset: 0x00321A31
		internal void TranslateTransformDefault(float dx, float dy, MatrixOrder order)
		{
			this.translateTransformDefaultX = dx;
			this.translateTransformDefaultY = dy;
			this.translateTransformDefaultOrder = order;
			this.TranslateTransformDefault();
		}

		/// <summary>
		/// Changing fixed displacements
		/// </summary>
		/// <param name="dx">Fixed displacement for X coordinate</param>
		/// <param name="dy">Fixed displacement for Y coordinate</param>
		// Token: 0x0600E1EA RID: 57834 RVA: 0x0032384E File Offset: 0x00321A4E
		internal void TranslateTransformDefaultAdd(float dx, float dy)
		{
			this.translateTransformDefaultX += dx;
			this.translateTransformDefaultY += dy;
			this.ResetTransform();
		}

		/// <summary>
		/// Gets or sets a System.Drawing.Region that limits the drawing region of this System.Drawing.Graphics.
		/// </summary>
		/// <return> 
		/// A System.Drawing.Region that limits the portion of this System.Drawing.Graphics that is currently available for drawing.
		///             </return>
		// Token: 0x17004542 RID: 17730
		// (get) Token: 0x0600E1EB RID: 57835 RVA: 0x00323872 File Offset: 0x00321A72
		// (set) Token: 0x0600E1EC RID: 57836 RVA: 0x0032387F File Offset: 0x00321A7F
		public Region Clip
		{
			get
			{
				return this.chartGraphicsGraphics.Clip;
			}
			set
			{
				this.chartGraphicsGraphics.Clip = value;
			}
		}

		/// <summary>
		/// Gets a System.Drawing.RectangleF structure that bounds the clipping region of this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// A System.Drawing.RectangleF structure that represents a bounding rectangle for the clipping region of this System.Drawing.Graphics.
		/// </return>
		// Token: 0x17004543 RID: 17731
		// (get) Token: 0x0600E1ED RID: 57837 RVA: 0x0032388D File Offset: 0x00321A8D
		public RectangleF ClipBounds
		{
			get
			{
				return this.chartGraphicsGraphics.ClipBounds;
			}
		}

		/// <summary>
		/// Gets a value that specifies how composited images are drawn to this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// This property specifies a member of the System.Drawing.Drawing2D.CompositingMode enumeration.
		/// </return>
		// Token: 0x17004544 RID: 17732
		// (get) Token: 0x0600E1EE RID: 57838 RVA: 0x0032389A File Offset: 0x00321A9A
		// (set) Token: 0x0600E1EF RID: 57839 RVA: 0x003238A7 File Offset: 0x00321AA7
		public CompositingMode CompositingMode
		{
			get
			{
				return this.chartGraphicsGraphics.CompositingMode;
			}
			set
			{
				this.chartGraphicsGraphics.CompositingMode = value;
			}
		}

		/// <summary>
		/// Gets or sets the rendering quality of composited images drawn to this System.Drawing.Graphics.
		/// </summary>
		/// <return>This property specifies a member of the System.Drawing.Drawing2D.CompositingQuality enumeration.</return>
		// Token: 0x17004545 RID: 17733
		// (get) Token: 0x0600E1F0 RID: 57840 RVA: 0x003238B5 File Offset: 0x00321AB5
		// (set) Token: 0x0600E1F1 RID: 57841 RVA: 0x003238C2 File Offset: 0x00321AC2
		public CompositingQuality CompositingQuality
		{
			get
			{
				return this.chartGraphicsGraphics.CompositingQuality;
			}
			set
			{
				this.chartGraphicsGraphics.CompositingQuality = value;
			}
		}

		/// <summary>
		/// Gets the horizontal resolution of this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// The value, in dots per inch, for the horizontal resolution supported by this System.Drawing.Graphics.
		/// </return>
		// Token: 0x17004546 RID: 17734
		// (get) Token: 0x0600E1F2 RID: 57842 RVA: 0x003238D0 File Offset: 0x00321AD0
		public float DpiX
		{
			get
			{
				return this.chartGraphicsGraphics.DpiX;
			}
		}

		/// <summary>
		/// Gets the vertical resolution of this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// The value, in dots per inch, for the vertical resolution supported by this
		///     System.Drawing.Graphics.
		/// </return>
		// Token: 0x17004547 RID: 17735
		// (get) Token: 0x0600E1F3 RID: 57843 RVA: 0x003238DD File Offset: 0x00321ADD
		public float DpiY
		{
			get
			{
				return this.chartGraphicsGraphics.DpiY;
			}
		}

		/// <summary>
		/// Gets or sets the interpolation mode associated with this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// One of the System.Drawing.Drawing2D.InterpolationMode values.
		/// </return>        
		// Token: 0x17004548 RID: 17736
		// (get) Token: 0x0600E1F4 RID: 57844 RVA: 0x003238EA File Offset: 0x00321AEA
		// (set) Token: 0x0600E1F5 RID: 57845 RVA: 0x003238F7 File Offset: 0x00321AF7
		public InterpolationMode InterpolationMode
		{
			get
			{
				return this.chartGraphicsGraphics.InterpolationMode;
			}
			set
			{
				this.chartGraphicsGraphics.InterpolationMode = value;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the clipping region of this System.Drawing.Graphics
		///     is empty.
		/// </summary>
		/// <return>
		///  true if the clipping region of this System.Drawing.Graphics is empty; otherwise,
		///     false.
		/// </return>
		// Token: 0x17004549 RID: 17737
		// (get) Token: 0x0600E1F6 RID: 57846 RVA: 0x00323905 File Offset: 0x00321B05
		public bool IsClipEmpty
		{
			get
			{
				return this.chartGraphicsGraphics.IsClipEmpty;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the visible clipping region of this System.Drawing.Graphics
		///     is empty.
		/// </summary>
		/// <return>
		/// true if the visible portion of the clipping region of this System.Drawing.Graphics
		///     is empty; otherwise, false.
		/// </return>
		// Token: 0x1700454A RID: 17738
		// (get) Token: 0x0600E1F7 RID: 57847 RVA: 0x00323912 File Offset: 0x00321B12
		public bool IsVisibleClipEmpty
		{
			get
			{
				return this.chartGraphicsGraphics.IsVisibleClipEmpty;
			}
		}

		/// <summary>
		/// Gets or sets the scaling between world units and page units for this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// This property specifies a value for the scaling between world units and page
		///     units for this System.Drawing.Graphics.
		/// </return>
		// Token: 0x1700454B RID: 17739
		// (get) Token: 0x0600E1F8 RID: 57848 RVA: 0x0032391F File Offset: 0x00321B1F
		// (set) Token: 0x0600E1F9 RID: 57849 RVA: 0x0032392C File Offset: 0x00321B2C
		public float PageScale
		{
			get
			{
				return this.chartGraphicsGraphics.PageScale;
			}
			set
			{
				this.chartGraphicsGraphics.PageScale = value;
			}
		}

		/// <summary>
		/// Gets or sets the unit of measure used for page coordinates in this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// One of the System.Drawing.GraphicsUnit values other than System.Drawing.GraphicsUnit.World.
		/// </return>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">
		/// System.Drawing.Graphics.PageUnit is set to System.Drawing.GraphicsUnit.World,
		///     which is not a physical unit.
		///             </exception>
		// Token: 0x1700454C RID: 17740
		// (get) Token: 0x0600E1FA RID: 57850 RVA: 0x0032393A File Offset: 0x00321B3A
		// (set) Token: 0x0600E1FB RID: 57851 RVA: 0x00323947 File Offset: 0x00321B47
		public GraphicsUnit PageUnit
		{
			get
			{
				return this.chartGraphicsGraphics.PageUnit;
			}
			set
			{
				this.chartGraphicsGraphics.PageUnit = value;
			}
		}

		/// <summary>
		/// Gets or set a value specifying how pixels are offset during rendering of
		///     this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// This property specifies a member of the System.Drawing.Drawing2D.PixelOffsetMode
		///     enumeration
		/// </return>
		// Token: 0x1700454D RID: 17741
		// (get) Token: 0x0600E1FC RID: 57852 RVA: 0x00323955 File Offset: 0x00321B55
		// (set) Token: 0x0600E1FD RID: 57853 RVA: 0x00323962 File Offset: 0x00321B62
		public PixelOffsetMode PixelOffsetMode
		{
			get
			{
				return this.chartGraphicsGraphics.PixelOffsetMode;
			}
			set
			{
				this.chartGraphicsGraphics.PixelOffsetMode = value;
			}
		}

		/// <summary>
		/// Gets or sets the rendering origin of this System.Drawing.Graphics for dithering
		///     and for hatch brushes.
		/// </summary>
		/// <return>
		/// A System.Drawing.Point structure that represents the dither origin for 8-bits-per-pixel
		///     and 16-bits-per-pixel dithering and is also used to set the origin for hatch
		///     brushes.
		/// </return>
		// Token: 0x1700454E RID: 17742
		// (get) Token: 0x0600E1FE RID: 57854 RVA: 0x00323970 File Offset: 0x00321B70
		// (set) Token: 0x0600E1FF RID: 57855 RVA: 0x0032397D File Offset: 0x00321B7D
		public Point RenderingOrigin
		{
			get
			{
				return this.chartGraphicsGraphics.RenderingOrigin;
			}
			set
			{
				this.chartGraphicsGraphics.RenderingOrigin = value;
			}
		}

		/// <summary>
		/// Gets or sets the rendering quality for this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// One of the System.Drawing.Drawing2D.SmoothingMode values.
		/// </return>
		// Token: 0x1700454F RID: 17743
		// (get) Token: 0x0600E200 RID: 57856 RVA: 0x0032398B File Offset: 0x00321B8B
		// (set) Token: 0x0600E201 RID: 57857 RVA: 0x00323998 File Offset: 0x00321B98
		public SmoothingMode SmoothingMode
		{
			get
			{
				return this.chartGraphicsGraphics.SmoothingMode;
			}
			set
			{
				this.chartGraphicsGraphics.SmoothingMode = value;
			}
		}

		/// <summary>
		/// Gets or sets the gamma correction value for rendering text.
		/// </summary>
		/// <return>
		/// The gamma correction value used for rendering anti aliased and ClearType text.
		/// </return>
		// Token: 0x17004550 RID: 17744
		// (get) Token: 0x0600E202 RID: 57858 RVA: 0x003239A6 File Offset: 0x00321BA6
		// (set) Token: 0x0600E203 RID: 57859 RVA: 0x003239B3 File Offset: 0x00321BB3
		public int TextContrast
		{
			get
			{
				return this.chartGraphicsGraphics.TextContrast;
			}
			set
			{
				this.chartGraphicsGraphics.TextContrast = value;
			}
		}

		/// <summary>
		/// Gets or sets the rendering mode for text associated with this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// One of the System.Drawing.Text.TextRenderingHint values.
		/// </return>
		// Token: 0x17004551 RID: 17745
		// (get) Token: 0x0600E204 RID: 57860 RVA: 0x003239C1 File Offset: 0x00321BC1
		// (set) Token: 0x0600E205 RID: 57861 RVA: 0x003239CE File Offset: 0x00321BCE
		public TextRenderingHint TextRenderingHint
		{
			get
			{
				return this.chartGraphicsGraphics.TextRenderingHint;
			}
			set
			{
				this.chartGraphicsGraphics.TextRenderingHint = value;
			}
		}

		/// <summary>
		///  Gets or sets a copy of the geometric world transformation for this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// A copy of the System.Drawing.Drawing2D.Matrix that represents the geometric
		///     world transformation for this System.Drawing.Graphics.
		/// </return>
		// Token: 0x17004552 RID: 17746
		// (get) Token: 0x0600E206 RID: 57862 RVA: 0x003239DC File Offset: 0x00321BDC
		// (set) Token: 0x0600E207 RID: 57863 RVA: 0x003239E9 File Offset: 0x00321BE9
		public Matrix Transform
		{
			get
			{
				return this.chartGraphicsGraphics.Transform;
			}
			set
			{
				this.chartGraphicsGraphics.Transform = value;
			}
		}

		/// <summary>
		/// Gets the bounding rectangle of the visible clipping region of this System.Drawing.Graphics.
		/// </summary>
		/// <return>
		/// A System.Drawing.RectangleF structure that represents a bounding rectangle
		///     for the visible clipping region of this System.Drawing.Graphics.
		/// </return>
		// Token: 0x17004553 RID: 17747
		// (get) Token: 0x0600E208 RID: 57864 RVA: 0x003239F7 File Offset: 0x00321BF7
		public RectangleF VisibleClipBounds
		{
			get
			{
				return this.chartGraphicsGraphics.VisibleClipBounds;
			}
		}

		/// <summary>
		/// Adds a comment to the current System.Drawing.Imaging.Metafile.
		/// </summary>
		/// <param name="data">Array of bytes that contains the comment.</param>
		// Token: 0x0600E209 RID: 57865 RVA: 0x00323A04 File Offset: 0x00321C04
		public void AddMetafileComment(byte[] data)
		{
			this.chartGraphicsGraphics.AddMetafileComment(data);
		}

		/// <summary>
		/// Saves a graphics container with the current state of this System.Drawing.Graphics
		///     and opens and uses a new graphics container.
		/// </summary>
		/// <return>
		/// This method returns a System.Drawing.Drawing2D.GraphicsContainer that represents
		///     the state of this System.Drawing.Graphics at the time of the method call.
		/// </return>
		// Token: 0x0600E20A RID: 57866 RVA: 0x00323A12 File Offset: 0x00321C12
		public GraphicsContainer BeginContainer()
		{
			return this.chartGraphicsGraphics.BeginContainer();
		}

		/// <summary>
		/// Saves a graphics container with the current state of this System.Drawing.Graphics
		///     and opens and uses a new graphics container with the specified scale transformation.
		/// </summary>
		/// <param name="dstrect">System.Drawing.Rectangle structure that, together with the srcrect parameter,
		///     specifies a scale transformation for the container.</param>
		/// <param name="srcrect">System.Drawing.Rectangle structure that, together with the dstrect parameter,
		///     specifies a scale transformation for the container.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure for the container.</param>
		/// <returns>This method returns a System.Drawing.Drawing2D.GraphicsContainer that represents
		///     the state of this System.Drawing.Graphics at the time of the method call.</returns>
		// Token: 0x0600E20B RID: 57867 RVA: 0x00323A1F File Offset: 0x00321C1F
		public GraphicsContainer BeginContainer(Rectangle dstrect, Rectangle srcrect, GraphicsUnit unit)
		{
			return this.chartGraphicsGraphics.BeginContainer(dstrect, srcrect, unit);
		}

		/// <summary>
		/// Saves a graphics container with the current state of this System.Drawing.Graphics
		///     and opens and uses a new graphics container with the specified scale transformation.
		/// </summary>
		/// <param name="dstrect">System.Drawing.RectangleF structure that, together with the srcrect parameter,
		///     specifies a scale transformation for the new graphics container.</param>
		/// <param name="srcrect">System.Drawing.RectangleF structure that, together with the dstrect parameter,
		///     specifies a scale transformation for the new graphics container.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure for the container.</param>
		/// <returns>This method returns a System.Drawing.Drawing2D.GraphicsContainer that represents
		///     the state of this System.Drawing.Graphics at the time of the method call.</returns>
		// Token: 0x0600E20C RID: 57868 RVA: 0x00323A2F File Offset: 0x00321C2F
		public GraphicsContainer BeginContainer(RectangleF dstrect, RectangleF srcrect, GraphicsUnit unit)
		{
			return this.chartGraphicsGraphics.BeginContainer(dstrect, srcrect, unit);
		}

		/// <summary>
		/// Clears the entire drawing surface and fills it with the specified background
		///     color.
		/// </summary>
		/// <param name="color">System.Drawing.Color structure that represents the background color of the
		///     drawing surface.</param>
		// Token: 0x0600E20D RID: 57869 RVA: 0x00323A3F File Offset: 0x00321C3F
		public void Clear(Color color)
		{
			this.chartGraphicsGraphics.Clear(color);
		}

		/// <summary>
		/// Performs a bit-block transfer of color data, corresponding to a rectangle
		///     of pixels, from the screen to the drawing surface of the System.Drawing.Graphics.
		/// </summary>
		/// <param name="upperLeftSource">The point at the upper-left corner of the source rectangle.</param>
		/// <param name="upperLeftDestination">The point at the upper-left corner of the destination rectangle.</param>
		/// <param name="blockRegionSize">The size of the area to be transferred.</param>
		// Token: 0x0600E20E RID: 57870 RVA: 0x00323A4D File Offset: 0x00321C4D
		public void CopyFromScreen(Point upperLeftSource, Point upperLeftDestination, Size blockRegionSize)
		{
			this.chartGraphicsGraphics.CopyFromScreen(upperLeftSource, upperLeftDestination, blockRegionSize);
		}

		/// <summary>
		/// Performs a bit-block transfer of color data, corresponding to a rectangle
		///     of pixels, from the screen to the drawing surface of the System.Drawing.Graphics.
		/// </summary>
		/// <param name="upperLeftSource">The point at the upper-left corner of the source rectangle.</param>
		/// <param name="upperLeftDestination">The point at the upper-left corner of the destination rectangle.</param>
		/// <param name="blockRegionSize">The size of the area to be transferred.</param>
		/// <param name="copyPixelOperation">One of the System.Drawing.CopyPixelOperation values.</param>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">CopyPixelOperation is not a member of System.Drawing.CopyPixelOperation.</exception>
		/// <exception cref="T:System.ComponentModel.Win32Exception">The operation failed.</exception>
		// Token: 0x0600E20F RID: 57871 RVA: 0x00323A5D File Offset: 0x00321C5D
		public void CopyFromScreen(Point upperLeftSource, Point upperLeftDestination, Size blockRegionSize, CopyPixelOperation copyPixelOperation)
		{
			this.chartGraphicsGraphics.CopyFromScreen(upperLeftSource, upperLeftDestination, blockRegionSize, copyPixelOperation);
		}

		/// <summary>
		/// Performs a bit-block transfer of the color data, corresponding to a rectangle
		///     of pixels, from the screen to the drawing surface of the System.Drawing.Graphics.
		/// </summary>
		/// <param name="sourceX">The x-coordinate of the point at the upper-left corner of the source rectangle.</param>
		/// <param name="sourceY">The y-coordinate of the point at the upper-left corner of the source rectangle.</param>
		/// <param name="destinationX">The x-coordinate of the point at the upper-left corner of the destination
		///     rectangle.</param>
		/// <param name="destinationY">The y-coordinate of the point at the upper-left corner of the destination
		///     rectangle.</param>
		/// <param name="blockRegionSize">The size of the area to be transferred.</param>
		// Token: 0x0600E210 RID: 57872 RVA: 0x00323A6F File Offset: 0x00321C6F
		public void CopyFromScreen(int sourceX, int sourceY, int destinationX, int destinationY, Size blockRegionSize)
		{
			this.chartGraphicsGraphics.CopyFromScreen(sourceX, sourceY, destinationX, destinationY, blockRegionSize);
		}

		/// <summary>
		/// Performs a bit-block transfer of the color data, corresponding to a rectangle
		///     of pixels, from the screen to the drawing surface of the System.Drawing.Graphics.
		/// </summary>
		/// <param name="sourceX">The x-coordinate of the point at the upper-left corner of the source rectangle.</param>
		/// <param name="sourceY">The y-coordinate of the point at the upper-left corner of the source rectangle</param>
		/// <param name="destinationX">The x-coordinate of the point at the upper-left corner of the destination
		///     rectangle.</param>
		/// <param name="destinationY">The y-coordinate of the point at the upper-left corner of the destination
		///     rectangle.</param>
		/// <param name="blockRegionSize">The size of the area to be transferred.</param>
		/// <param name="copyPixelOperation">One of the System.Drawing.CopyPixelOperation values.</param>
		/// <exception cref="T:System.ComponentModel.InvalidEnumArgumentException">copyPixelOperation is not a member of System.Drawing.CopyPixelOperation.</exception>
		/// <exception cref="T:System.ComponentModel.Win32Exception">The operation failed</exception>
		// Token: 0x0600E211 RID: 57873 RVA: 0x00323A83 File Offset: 0x00321C83
		public void CopyFromScreen(int sourceX, int sourceY, int destinationX, int destinationY, Size blockRegionSize, CopyPixelOperation copyPixelOperation)
		{
			this.chartGraphicsGraphics.CopyFromScreen(sourceX, sourceY, destinationX, destinationY, blockRegionSize, copyPixelOperation);
		}

		/// <summary>
		/// Releases all resources used by this System.Drawing.Graphics.
		/// </summary>
		// Token: 0x0600E212 RID: 57874 RVA: 0x00323A99 File Offset: 0x00321C99
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600E213 RID: 57875 RVA: 0x00323AA8 File Offset: 0x00321CA8
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.chartGraphicsGraphics != null)
			{
				this.chartGraphicsGraphics.Dispose();
			}
		}

		/// <summary>
		/// Draws an arc representing a portion of an ellipse specified by a System.Drawing.Rectangle
		///     structure.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the arc.</param>
		/// <param name="rect">System.Drawing.RectangleF structure that defines the boundaries of the ellipse.</param>
		/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point
		///     of the arc.</param>
		/// <param name="sweepAngle">Angle in degrees measured clockwise from the startAngle parameter to ending
		///     point of the arc.</param>
		// Token: 0x0600E214 RID: 57876 RVA: 0x00323AC0 File Offset: 0x00321CC0
		public void DrawArc(Pen pen, Rectangle rect, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.DrawArc(pen, rect, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws an arc representing a portion of an ellipse specified by a System.Drawing.RectangleF
		///     structure.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the arc.</param>
		/// <param name="rect">System.Drawing.RectangleF structure that defines the boundaries of the ellipse.</param>
		/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point
		///     of the arc.</param>
		/// <param name="sweepAngle">Angle in degrees measured clockwise from the startAngle parameter to ending
		///     point of the arc.</param>
		// Token: 0x0600E215 RID: 57877 RVA: 0x00323AD2 File Offset: 0x00321CD2
		public void DrawArc(Pen pen, RectangleF rect, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.DrawArc(pen, rect, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws an arc representing a portion of an ellipse specified by a pair of
		///     coordinates, a width, and a height.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the arc.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle that defines the
		///     ellipse.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle that defines the
		///     ellipse.</param>
		/// <param name="width">Width of the rectangle that defines the ellipse.</param>
		/// <param name="height">Height of the rectangle that defines the ellipse.</param>
		/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point
		///     of the arc.</param>
		/// <param name="sweepAngle">Angle in degrees measured clockwise from the startAngle parameter to ending
		///     point of the arc.</param>
		// Token: 0x0600E216 RID: 57878 RVA: 0x00323AE4 File Offset: 0x00321CE4
		public void DrawArc(Pen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.DrawArc(pen, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws an arc representing a portion of an ellipse specified by a pair of
		///     coordinates, a width, and a height.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the arc.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle that defines the
		///     ellipse.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle that defines the
		///     ellipse.</param>
		/// <param name="width">Width of the rectangle that defines the ellipse.</param>
		/// <param name="height">Height of the rectangle that defines the ellipse.</param>
		/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the starting point
		///     of the arc.</param>
		/// <param name="sweepAngle">Angle in degrees measured clockwise from the startAngle parameter to ending
		///     point of the arc.</param>
		// Token: 0x0600E217 RID: 57879 RVA: 0x00323AFC File Offset: 0x00321CFC
		public void DrawArc(Pen pen, int x, int y, int width, int height, int startAngle, int sweepAngle)
		{
			this.chartGraphicsGraphics.DrawArc(pen, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a Bézier spline defined by four System.Drawing.Point structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen structure that determines the color, width, and style
		///     of the curve.</param>
		/// <param name="pt1">System.Drawing.Point structure that represents the starting point of the
		///     curve.</param>
		/// <param name="pt2">System.Drawing.Point structure that represents the first control point for
		///     the curve.</param>
		/// <param name="pt3">System.Drawing.Point structure that represents the second control point for
		///     the curve.</param>
		/// <param name="pt4"> System.Drawing.Point structure that represents the ending point of the curve.</param>
		// Token: 0x0600E218 RID: 57880 RVA: 0x00323B14 File Offset: 0x00321D14
		public void DrawBezier(Pen pen, Point pt1, Point pt2, Point pt3, Point pt4)
		{
			this.chartGraphicsGraphics.DrawBezier(pen, pt1, pt2, pt3, pt4);
		}

		/// <summary>
		/// Draws a Bezier spline defined by four System.Drawing.PointF structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the curve.</param>
		/// <param name="pt1">System.Drawing.PointF structure that represents the starting point of the
		///     curve.</param>
		/// <param name="pt2">System.Drawing.PointF structure that represents the first control point for
		///     the curve.</param>
		/// <param name="pt3">System.Drawing.PointF structure that represents the second control point
		///     for the curve.</param>
		/// <param name="pt4">System.Drawing.PointF structure that represents the ending point of the curve.</param>
		// Token: 0x0600E219 RID: 57881 RVA: 0x00323B28 File Offset: 0x00321D28
		public void DrawBezier(Pen pen, PointF pt1, PointF pt2, PointF pt3, PointF pt4)
		{
			this.chartGraphicsGraphics.DrawBezier(pen, pt1, pt2, pt3, pt4);
		}

		/// <summary>
		/// Draws a Bézier spline defined by four ordered pairs of coordinates that represent
		///     points.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the curve.</param>
		/// <param name="x1">The x-coordinate of the starting point of the curve.</param>
		/// <param name="y1">The y-coordinate of the starting point of the curve.</param>
		/// <param name="x2">The x-coordinate of the first control point of the curve.</param>
		/// <param name="y2">The y-coordinate of the first control point of the curve.</param>
		/// <param name="x3">The x-coordinate of the second control point of the curve.</param>
		/// <param name="y3">The y-coordinate of the second control point of the curve.</param>
		/// <param name="x4">The x-coordinate of the ending point of the curve.</param>
		/// <param name="y4">The y-coordinate of the ending point of the curve.</param>
		// Token: 0x0600E21A RID: 57882 RVA: 0x00323B3C File Offset: 0x00321D3C
		public void DrawBezier(Pen pen, float x1, float y1, float x2, float y2, float x3, float y3, float x4, float y4)
		{
			this.chartGraphicsGraphics.DrawBezier(pen, x1, y1, x2, y2, x3, y3, x4, y4);
		}

		/// <summary>
		/// Draws a series of Bézier splines from an array of System.Drawing.Point structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the curve.</param>
		/// <param name="points">Array of System.Drawing.Point structures that represent the points that determine
		///     the curve.</param>
		// Token: 0x0600E21B RID: 57883 RVA: 0x00323B63 File Offset: 0x00321D63
		public void DrawBeziers(Pen pen, Point[] points)
		{
			this.chartGraphicsGraphics.DrawBeziers(pen, points);
		}

		/// <summary>
		/// Draws a series of Bézier splines from an array of System.Drawing.PointF structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the curve.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that represent the points that
		///     determine the curve.</param>
		// Token: 0x0600E21C RID: 57884 RVA: 0x00323B72 File Offset: 0x00321D72
		public void DrawBeziers(Pen pen, PointF[] points)
		{
			this.chartGraphicsGraphics.DrawBeziers(pen, points);
		}

		/// <summary>
		/// Draws a closed cardinal spline defined by an array of System.Drawing.Point
		///     structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		// Token: 0x0600E21D RID: 57885 RVA: 0x00323B81 File Offset: 0x00321D81
		public void DrawClosedCurve(Pen pen, Point[] points)
		{
			this.chartGraphicsGraphics.DrawClosedCurve(pen, points);
		}

		/// <summary>
		/// Draws a closed cardinal spline defined by an array of System.Drawing.PointF
		///     structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		// Token: 0x0600E21E RID: 57886 RVA: 0x00323B90 File Offset: 0x00321D90
		public void DrawClosedCurve(Pen pen, PointF[] points)
		{
			this.chartGraphicsGraphics.DrawClosedCurve(pen, points);
		}

		/// <summary>
		/// Draws a closed cardinal spline defined by an array of System.Drawing.Point
		///     structures using a specified tension.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		/// <param name="fillmode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     how the curve is filled. This parameter is required but ignored.</param>
		// Token: 0x0600E21F RID: 57887 RVA: 0x00323B9F File Offset: 0x00321D9F
		public void DrawClosedCurve(Pen pen, Point[] points, float tension, FillMode fillmode)
		{
			this.chartGraphicsGraphics.DrawClosedCurve(pen, points, tension, fillmode);
		}

		/// <summary>
		/// Draws a closed cardinal spline defined by an array of System.Drawing.PointF
		///     structures using a specified tension.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		/// <param name="fillmode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     how the curve is filled. This parameter is required but is ignored.</param>
		// Token: 0x0600E220 RID: 57888 RVA: 0x00323BB1 File Offset: 0x00321DB1
		public void DrawClosedCurve(Pen pen, PointF[] points, float tension, FillMode fillmode)
		{
			this.chartGraphicsGraphics.DrawClosedCurve(pen, points, tension, fillmode);
		}

		/// <summary>
		/// Draws a cardinal spline through a specified array of System.Drawing.Point
		///     structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		// Token: 0x0600E221 RID: 57889 RVA: 0x00323BC3 File Offset: 0x00321DC3
		public void DrawCurve(Pen pen, Point[] points)
		{
			this.chartGraphicsGraphics.DrawCurve(pen, points);
		}

		/// <summary>
		/// Draws a cardinal spline through a specified array of System.Drawing.PointF
		///     structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		// Token: 0x0600E222 RID: 57890 RVA: 0x00323BD2 File Offset: 0x00321DD2
		public void DrawCurve(Pen pen, PointF[] points)
		{
			this.chartGraphicsGraphics.DrawCurve(pen, points);
		}

		/// <summary>
		/// Draws a cardinal spline through a specified array of System.Drawing.Point
		///     structures using a specified tension.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		// Token: 0x0600E223 RID: 57891 RVA: 0x00323BE1 File Offset: 0x00321DE1
		public void DrawCurve(Pen pen, Point[] points, float tension)
		{
			this.chartGraphicsGraphics.DrawCurve(pen, points, tension);
		}

		/// <summary>
		/// Draws a cardinal spline through a specified array of System.Drawing.PointF
		///     structures using a specified tension.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that represent the points that
		///     define the curve.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		// Token: 0x0600E224 RID: 57892 RVA: 0x00323BF1 File Offset: 0x00321DF1
		public void DrawCurve(Pen pen, PointF[] points, float tension)
		{
			this.chartGraphicsGraphics.DrawCurve(pen, points, tension);
		}

		/// <summary>
		/// Draws a cardinal spline through a specified array of System.Drawing.PointF
		///     structures. The drawing begins offset from the beginning of the array.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		/// <param name="offset">Offset from the first element in the array of the points parameter to the
		///     starting point in the curve.</param>
		/// <param name="numberOfSegments">Number of segments after the starting point to include in the curve.</param>
		// Token: 0x0600E225 RID: 57893 RVA: 0x00323C01 File Offset: 0x00321E01
		public void DrawCurve(Pen pen, PointF[] points, int offset, int numberOfSegments)
		{
			this.chartGraphicsGraphics.DrawCurve(pen, points, offset, numberOfSegments);
		}

		/// <summary>
		/// Draws a cardinal spline through a specified array of System.Drawing.Point
		///     structures using a specified tension.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		/// <param name="offset">Offset from the first element in the array of the points parameter to the
		///     starting point in the curve.</param>
		/// <param name="numberOfSegments">Number of segments after the starting point to include in the curve.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		// Token: 0x0600E226 RID: 57894 RVA: 0x00323C13 File Offset: 0x00321E13
		public void DrawCurve(Pen pen, Point[] points, int offset, int numberOfSegments, float tension)
		{
			this.chartGraphicsGraphics.DrawCurve(pen, points, offset, numberOfSegments, tension);
		}

		/// <summary>
		/// Draws a cardinal spline through a specified array of System.Drawing.PointF
		///     structures using a specified tension. The drawing begins offset from the
		///     beginning of the array.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and height of the curve</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		/// <param name="offset">Offset from the first element in the array of the points parameter to the
		///     starting point in the curve.</param>
		/// <param name="numberOfSegments">Number of segments after the starting point to include in the curve.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		// Token: 0x0600E227 RID: 57895 RVA: 0x00323C27 File Offset: 0x00321E27
		public void DrawCurve(Pen pen, PointF[] points, int offset, int numberOfSegments, float tension)
		{
			this.chartGraphicsGraphics.DrawCurve(pen, points, offset, numberOfSegments, tension);
		}

		/// <summary>
		/// Draws an ellipse specified by a bounding System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the ellipse.</param>
		/// <param name="rect">System.Drawing.Rectangle structure that defines the boundaries of the ellipse.</param>
		// Token: 0x0600E228 RID: 57896 RVA: 0x00323C3B File Offset: 0x00321E3B
		public void DrawEllipse(Pen pen, Rectangle rect)
		{
			this.chartGraphicsGraphics.DrawEllipse(pen, rect);
		}

		/// <summary>
		/// Draws an ellipse defined by a bounding System.Drawing.RectangleF.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the ellipse.</param>
		/// <param name="rect">System.Drawing.RectangleF structure that defines the boundaries of the ellipse.</param>
		// Token: 0x0600E229 RID: 57897 RVA: 0x00323C4A File Offset: 0x00321E4A
		public void DrawEllipse(Pen pen, RectangleF rect)
		{
			this.chartGraphicsGraphics.DrawEllipse(pen, rect);
		}

		/// <summary>
		/// Draws an ellipse defined by a bounding rectangle specified by a pair of coordinates,
		///     a height, and a width.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the ellipse.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
		/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
		// Token: 0x0600E22A RID: 57898 RVA: 0x00323C59 File Offset: 0x00321E59
		public void DrawEllipse(Pen pen, float x, float y, float width, float height)
		{
			this.chartGraphicsGraphics.DrawEllipse(pen, x, y, width, height);
		}

		/// <summary>
		/// Draws an ellipse defined by a bounding rectangle specified by a pair of coordinates,
		///     a height, and a width.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the ellipse.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
		/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
		// Token: 0x0600E22B RID: 57899 RVA: 0x00323C6D File Offset: 0x00321E6D
		public void DrawEllipse(Pen pen, int x, int y, int width, int height)
		{
			this.chartGraphicsGraphics.DrawEllipse(pen, x, y, width, height);
		}

		/// <summary>
		/// Draws the image represented by the specified System.Drawing.Icon within the
		///     area specified by a System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="icon">System.Drawing.Icon to draw.</param>
		/// <param name="targetRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the resulting image on the display surface. The image contained in the icon
		///     parameter is scaled to the dimensions of this rectangular area.</param>
		// Token: 0x0600E22C RID: 57900 RVA: 0x00323C81 File Offset: 0x00321E81
		public void DrawIcon(Icon icon, Rectangle targetRect)
		{
			this.chartGraphicsGraphics.DrawIcon(icon, targetRect);
		}

		/// <summary>
		/// Draws the image represented by the specified System.Drawing.Icon at the specified
		///     coordinates.
		/// </summary>
		/// <param name="icon"> System.Drawing.Icon to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		// Token: 0x0600E22D RID: 57901 RVA: 0x00323C90 File Offset: 0x00321E90
		public void DrawIcon(Icon icon, int x, int y)
		{
			this.chartGraphicsGraphics.DrawIcon(icon, x, y);
		}

		/// <summary>
		/// Draws the image represented by the specified System.Drawing.Icon without
		///     scaling the image.
		/// </summary>
		/// <param name="icon">System.Drawing.Icon to draw.</param>
		/// <param name="targetRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the resulting image. The image is not scaled to fit this rectangle, but retains
		///     its original size. If the image is larger than the rectangle, it is clipped
		///     to fit inside it.</param>
		// Token: 0x0600E22E RID: 57902 RVA: 0x00323CA0 File Offset: 0x00321EA0
		public void DrawIconUnstretched(Icon icon, Rectangle targetRect)
		{
			this.chartGraphicsGraphics.DrawIconUnstretched(icon, targetRect);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image, using its original physical size,
		///     at the specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw</param>
		/// <param name="point">System.Drawing.Point structure that represents the location of the upper-left
		///     corner of the drawn image.</param>
		// Token: 0x0600E22F RID: 57903 RVA: 0x00323CAF File Offset: 0x00321EAF
		public void DrawImage(Image image, Point point)
		{
			this.chartGraphicsGraphics.DrawImage(image, point);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image at the specified location and with
		///     the specified shape and size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram.</param>
		// Token: 0x0600E230 RID: 57904 RVA: 0x00323CBE File Offset: 0x00321EBE
		public void DrawImage(Image image, Point[] destPoints)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints);
		}

		/// <summary>
		///  Draws the specified System.Drawing.Image, using its original physical size,
		///     at the specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="point">System.Drawing.PointF structure that represents the upper-left corner of
		///     the drawn image.</param>
		// Token: 0x0600E231 RID: 57905 RVA: 0x00323CCD File Offset: 0x00321ECD
		public void DrawImage(Image image, PointF point)
		{
			this.chartGraphicsGraphics.DrawImage(image, point);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image at the specified location and with
		/// the specified shape and size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram.</param>
		// Token: 0x0600E232 RID: 57906 RVA: 0x00323CDC File Offset: 0x00321EDC
		public void DrawImage(Image image, PointF[] destPoints)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image at the specified location and with
		///     the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="rect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image.</param>
		// Token: 0x0600E233 RID: 57907 RVA: 0x00323CEB File Offset: 0x00321EEB
		public void DrawImage(Image image, Rectangle rect)
		{
			this.chartGraphicsGraphics.DrawImage(image, rect);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image at the specified location and with
		///     the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="rect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn image.</param>
		// Token: 0x0600E234 RID: 57908 RVA: 0x00323CFA File Offset: 0x00321EFA
		public void DrawImage(Image image, RectangleF rect)
		{
			this.chartGraphicsGraphics.DrawImage(image, rect);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image, using its original physical size,
		///     at the specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		// Token: 0x0600E235 RID: 57909 RVA: 0x00323D09 File Offset: 0x00321F09
		public void DrawImage(Image image, float x, float y)
		{
			this.chartGraphicsGraphics.DrawImage(image, x, y);
		}

		/// <summary>
		/// Draws the specified image, using its original physical size, at the location
		///     specified by a coordinate pair.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		// Token: 0x0600E236 RID: 57910 RVA: 0x00323D19 File Offset: 0x00321F19
		public void DrawImage(Image image, int x, int y)
		{
			this.chartGraphicsGraphics.DrawImage(image, x, y);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		// Token: 0x0600E237 RID: 57911 RVA: 0x00323D29 File Offset: 0x00321F29
		public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		// Token: 0x0600E238 RID: 57912 RVA: 0x00323D3B File Offset: 0x00321F3B
		public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		// Token: 0x0600E239 RID: 57913 RVA: 0x00323D4D File Offset: 0x00321F4D
		public void DrawImage(Image image, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcRect, srcUnit);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		// Token: 0x0600E23A RID: 57914 RVA: 0x00323D5F File Offset: 0x00321F5F
		public void DrawImage(Image image, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcRect, srcUnit);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image at the specified location and with
		///     the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="width">Width of the drawn image.</param>
		/// <param name="height">Height of the drawn image</param>
		// Token: 0x0600E23B RID: 57915 RVA: 0x00323D71 File Offset: 0x00321F71
		public void DrawImage(Image image, float x, float y, float width, float height)
		{
			this.chartGraphicsGraphics.DrawImage(image, x, y, width, height);
		}

		/// <summary>
		/// Draws a portion of an image at a specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the System.Drawing.Image
		///     to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		// Token: 0x0600E23C RID: 57916 RVA: 0x00323D85 File Offset: 0x00321F85
		public void DrawImage(Image image, float x, float y, RectangleF srcRect, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, x, y, srcRect, srcUnit);
		}

		/// <summary>
		/// Draws the specified System.Drawing.Image at the specified location and with
		///     the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="width">Width of the drawn image.</param>
		/// <param name="height">Height of the drawn image.</param>
		// Token: 0x0600E23D RID: 57917 RVA: 0x00323D99 File Offset: 0x00321F99
		public void DrawImage(Image image, int x, int y, int width, int height)
		{
			this.chartGraphicsGraphics.DrawImage(image, x, y, width, height);
		}

		/// <summary>
		/// Draws a portion of an image at a specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		// Token: 0x0600E23E RID: 57918 RVA: 0x00323DAD File Offset: 0x00321FAD
		public void DrawImage(Image image, int x, int y, Rectangle srcRect, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, x, y, srcRect, srcUnit);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		// Token: 0x0600E23F RID: 57919 RVA: 0x00323DC1 File Offset: 0x00321FC1
		public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit, imageAttr);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		// Token: 0x0600E240 RID: 57920 RVA: 0x00323DD5 File Offset: 0x00321FD5
		public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit, imageAttr);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Point[],System.Drawing.Rectangle,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)
		///     method according to application-determined criteria.</param>
		// Token: 0x0600E241 RID: 57921 RVA: 0x00323DE9 File Offset: 0x00321FE9
		public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, Graphics.DrawImageAbort callback)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit, imageAttr, callback);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.PointF[],System.Drawing.RectangleF,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)
		///     method according to application-determined criteria.</param>
		// Token: 0x0600E242 RID: 57922 RVA: 0x00323DFF File Offset: 0x00321FFF
		public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, Graphics.DrawImageAbort callback)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit, imageAttr, callback);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Point[],System.Drawing.Rectangle,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)
		///     method according to application-determined criteria.</param>
		/// <param name="callbackData">Value specifying additional data for the System.Drawing.Graphics.DrawImageAbort
		///     delegate to use when checking whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Point[],System.Drawing.Rectangle,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)
		///     method.</param>
		// Token: 0x0600E243 RID: 57923 RVA: 0x00323E15 File Offset: 0x00322015
		public void DrawImage(Image image, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, Graphics.DrawImageAbort callback, int callbackData)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit, imageAttr, callback, callbackData);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destPoints"> Array of three System.Drawing.PointF structures that define a parallelogram.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the image
		///     object to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used by the srcRect parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.PointF[],System.Drawing.RectangleF,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)
		///     method according to application-determined criteria.</param>
		/// <param name="callbackData">Value specifying additional data for the System.Drawing.Graphics.DrawImageAbort
		///     delegate to use when checking whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.PointF[],System.Drawing.RectangleF,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.Int32)
		///     method.</param>
		// Token: 0x0600E244 RID: 57924 RVA: 0x00323E2D File Offset: 0x0032202D
		public void DrawImage(Image image, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, ImageAttributes imageAttr, Graphics.DrawImageAbort callback, int callbackData)
		{
			this.chartGraphicsGraphics.DrawImage(image, destPoints, srcRect, srcUnit, imageAttr, callback, callbackData);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		// Token: 0x0600E245 RID: 57925 RVA: 0x00323E45 File Offset: 0x00322045
		public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		// Token: 0x0600E246 RID: 57926 RVA: 0x00323E5D File Offset: 0x0032205D
		public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect"> System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		/// <param name="imageAttrs">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		// Token: 0x0600E247 RID: 57927 RVA: 0x00323E78 File Offset: 0x00322078
		public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttrs);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		// Token: 0x0600E248 RID: 57928 RVA: 0x00323EA0 File Offset: 0x003220A0
		public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttr);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		/// <param name="imageAttrs">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Single,System.Single,System.Single,System.Single,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)
		///     method according to application-determined criteria.</param>
		// Token: 0x0600E249 RID: 57929 RVA: 0x00323EC8 File Offset: 0x003220C8
		public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs, Graphics.DrawImageAbort callback)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttrs, callback);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for image.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Int32,System.Int32,System.Int32,System.Int32,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort)
		///     method according to application-determined criteria.</param>
		// Token: 0x0600E24A RID: 57930 RVA: 0x00323EF0 File Offset: 0x003220F0
		public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttr, Graphics.DrawImageAbort callback)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttr, callback);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth"> Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		/// <param name="imageAttrs">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Single,System.Single,System.Single,System.Single,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.IntPtr)
		///     method according to application-determined criteria.</param>
		/// <param name="callbackData">Value specifying additional data for the System.Drawing.Graphics.DrawImageAbort
		///     delegate to use when checking whether to stop execution of the DrawImage
		///     method.</param>
		// Token: 0x0600E24B RID: 57931 RVA: 0x00323F18 File Offset: 0x00322118
		public void DrawImage(Image image, Rectangle destRect, float srcX, float srcY, float srcWidth, float srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs, Graphics.DrawImageAbort callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttrs, callback, callbackData);
		}

		/// <summary>
		/// Draws the specified portion of the specified System.Drawing.Image at the
		///     specified location and with the specified size.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn image. The image is scaled to fit the rectangle.</param>
		/// <param name="srcX">The x-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcY">The y-coordinate of the upper-left corner of the portion of the source image
		///     to draw.</param>
		/// <param name="srcWidth">Width of the portion of the source image to draw.</param>
		/// <param name="srcHeight">Height of the portion of the source image to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     units of measure used to determine the source rectangle.</param>
		/// <param name="imageAttrs">System.Drawing.Imaging.ImageAttributes that specifies recoloring and gamma
		///     information for the image object.</param>
		/// <param name="callback">System.Drawing.Graphics.DrawImageAbort delegate that specifies a method to
		///     call during the drawing of the image. This method is called frequently to
		///     check whether to stop execution of the System.Drawing.Graphics.DrawImage(System.Drawing.Image,System.Drawing.Rectangle,System.Int32,System.Int32,System.Int32,System.Int32,System.Drawing.GraphicsUnit,System.Drawing.Imaging.ImageAttributes,System.Drawing.Graphics.DrawImageAbort,System.IntPtr)
		///     method according to application-determined criteria.</param>
		/// <param name="callbackData">Value specifying additional data for the System.Drawing.Graphics.DrawImageAbort
		///     delegate to use when checking whether to stop execution of the DrawImage
		///     method.</param>
		// Token: 0x0600E24C RID: 57932 RVA: 0x00323F44 File Offset: 0x00322144
		public void DrawImage(Image image, Rectangle destRect, int srcX, int srcY, int srcWidth, int srcHeight, GraphicsUnit srcUnit, ImageAttributes imageAttrs, Graphics.DrawImageAbort callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.DrawImage(image, destRect, srcX, srcY, srcWidth, srcHeight, srcUnit, imageAttrs, callback, callbackData);
		}

		/// <summary>
		/// Draws a specified image using its original physical size at a specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="point">System.Drawing.Point structure that specifies the upper-left corner of the
		///     drawn image.</param>
		// Token: 0x0600E24D RID: 57933 RVA: 0x00323F6D File Offset: 0x0032216D
		public void DrawImageUnscaled(Image image, Point point)
		{
			this.chartGraphicsGraphics.DrawImageUnscaled(image, point);
		}

		/// <summary>
		/// Draws a specified image using its original physical size at a specified location.
		/// </summary>
		/// <param name="image"> System.Drawing.Image to draw.</param>
		/// <param name="rect">System.Drawing.Rectangle that specifies the upper-left corner of the drawn
		///     image. The X and Y properties of the rectangle specify the upper-left corner.
		///     The Width and Height properties are ignored.</param>
		// Token: 0x0600E24E RID: 57934 RVA: 0x00323F7C File Offset: 0x0032217C
		public void DrawImageUnscaled(Image image, Rectangle rect)
		{
			this.chartGraphicsGraphics.DrawImageUnscaled(image, rect);
		}

		/// <summary>
		/// Draws the specified image using its original physical size at the location
		///     specified by a coordinate pair.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		// Token: 0x0600E24F RID: 57935 RVA: 0x00323F8B File Offset: 0x0032218B
		public void DrawImageUnscaled(Image image, int x, int y)
		{
			this.chartGraphicsGraphics.DrawImageUnscaled(image, x, y);
		}

		/// <summary>
		/// Draws a specified image using its original physical size at a specified location.
		/// </summary>
		/// <param name="image">System.Drawing.Image to draw.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn image.</param>
		/// <param name="width">Not used.</param>
		/// <param name="height">Not used.</param>
		// Token: 0x0600E250 RID: 57936 RVA: 0x00323F9B File Offset: 0x0032219B
		public void DrawImageUnscaled(Image image, int x, int y, int width, int height)
		{
			this.chartGraphicsGraphics.DrawImageUnscaled(image, x, y, width, height);
		}

		/// <summary>
		/// Draws the specified image without scaling and clips it, if necessary, to
		///     fit in the specified rectangle.
		/// </summary>
		/// <param name="image">The System.Drawing.Image to draw.</param>
		/// <param name="rect">The System.Drawing.Rectangle in which to draw the image.</param>
		// Token: 0x0600E251 RID: 57937 RVA: 0x00323FAF File Offset: 0x003221AF
		public void DrawImageUnscaledAndClipped(Image image, Rectangle rect)
		{
			this.chartGraphicsGraphics.DrawImageUnscaled(image, rect);
		}

		/// <summary>
		/// Draws a line connecting two System.Drawing.Point structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the line.</param>
		/// <param name="pt1">System.Drawing.Point structure that represents the first point to connect.</param>
		/// <param name="pt2">System.Drawing.Point structure that represents the second point to connect.</param>
		// Token: 0x0600E252 RID: 57938 RVA: 0x00323FBE File Offset: 0x003221BE
		public void DrawLine(Pen pen, Point pt1, Point pt2)
		{
			this.chartGraphicsGraphics.DrawLine(pen, pt1, pt2);
		}

		/// <summary>
		/// Draws a line connecting two System.Drawing.PointF structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the line.</param>
		/// <param name="pt1">System.Drawing.PointF structure that represents the first point to connect.</param>
		/// <param name="pt2">System.Drawing.PointF structure that represents the second point to connect.</param>
		// Token: 0x0600E253 RID: 57939 RVA: 0x00323FCE File Offset: 0x003221CE
		public void DrawLine(Pen pen, PointF pt1, PointF pt2)
		{
			this.chartGraphicsGraphics.DrawLine(pen, pt1, pt2);
		}

		/// <summary>
		/// Draws a line connecting the two points specified by the coordinate pairs.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the line.</param>
		/// <param name="x1">The x-coordinate of the first point.</param>
		/// <param name="y1">The y-coordinate of the first point.</param>
		/// <param name="x2">The x-coordinate of the second point.</param>
		/// <param name="y2">The y-coordinate of the second point.</param>
		// Token: 0x0600E254 RID: 57940 RVA: 0x00323FDE File Offset: 0x003221DE
		public void DrawLine(Pen pen, float x1, float y1, float x2, float y2)
		{
			this.chartGraphicsGraphics.DrawLine(pen, x1, y1, x2, y2);
		}

		/// <summary>
		/// Draws a line connecting the two points specified by the coordinate pairs.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the line.</param>
		/// <param name="x1">The x-coordinate of the first point.</param>
		/// <param name="y1">The y-coordinate of the first point.</param>
		/// <param name="x2">The x-coordinate of the second point.</param>
		/// <param name="y2">The y-coordinate of the second point.</param>
		// Token: 0x0600E255 RID: 57941 RVA: 0x00323FF2 File Offset: 0x003221F2
		public void DrawLine(Pen pen, int x1, int y1, int x2, int y2)
		{
			this.chartGraphicsGraphics.DrawLine(pen, x1, y1, x2, y2);
		}

		/// <summary>
		/// Draws a series of line segments that connect an array of System.Drawing.Point
		///     structures.
		/// </summary>
		/// <param name="pen"> System.Drawing.Pen that determines the color, width, and style of the line
		///     segments.</param>
		/// <param name="points">Array of System.Drawing.Point structures that represent the points to connect.</param>
		// Token: 0x0600E256 RID: 57942 RVA: 0x00324006 File Offset: 0x00322206
		public void DrawLines(Pen pen, Point[] points)
		{
			this.chartGraphicsGraphics.DrawLines(pen, points);
		}

		/// <summary>
		/// Draws a series of line segments that connect an array of System.Drawing.PointF
		///     structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the line
		///     segments.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that represent the points to connect.</param>
		// Token: 0x0600E257 RID: 57943 RVA: 0x00324015 File Offset: 0x00322215
		public void DrawLines(Pen pen, PointF[] points)
		{
			this.chartGraphicsGraphics.DrawLines(pen, points);
		}

		/// <summary>
		/// Draws a System.Drawing.Drawing2D.GraphicsPath.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the path.</param>
		/// <param name="path">System.Drawing.Drawing2D.GraphicsPath to draw.</param>
		// Token: 0x0600E258 RID: 57944 RVA: 0x00324024 File Offset: 0x00322224
		public void DrawPath(Pen pen, GraphicsPath path)
		{
			this.chartGraphicsGraphics.DrawPath(pen, path);
		}

		/// <summary>
		/// Draws a pie shape defined by an ellipse specified by a System.Drawing.Rectangle
		///     structure and two radial lines.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the pie
		///     shape.</param>
		/// <param name="rect">System.Drawing.Rectangle structure that represents the bounding rectangle
		///     that defines the ellipse from which the pie shape comes.</param>
		/// <param name="startAngle">Angle measured in degrees clockwise from the x-axis to the first side of
		///     the pie shape.</param>
		/// <param name="sweepAngle"> Angle measured in degrees clockwise from the startAngle parameter to the
		///     second side of the pie shape.</param>
		// Token: 0x0600E259 RID: 57945 RVA: 0x00324033 File Offset: 0x00322233
		public void DrawPie(Pen pen, Rectangle rect, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.DrawPie(pen, rect, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a pie shape defined by an ellipse specified by a System.Drawing.RectangleF
		///     structure and two radial lines.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the pie
		///     shape.</param>
		/// <param name="rect">System.Drawing.RectangleF structure that represents the bounding rectangle
		///     that defines the ellipse from which the pie shape comes.</param>
		/// <param name="startAngle"> Angle measured in degrees clockwise from the x-axis to the first side of
		///     the pie shape.</param>
		/// <param name="sweepAngle"> Angle measured in degrees clockwise from the startAngle parameter to the
		///     second side of the pie shape.</param>
		// Token: 0x0600E25A RID: 57946 RVA: 0x00324045 File Offset: 0x00322245
		public void DrawPie(Pen pen, RectangleF rect, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.DrawPie(pen, rect, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a pie shape defined by an ellipse specified by a coordinate pair, a
		///     width, a height, and two radial lines.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the pie
		///     shape.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie shape comes.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie shape comes.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie
		///     shape comes.</param>
		/// <param name="height"> Height of the bounding rectangle that defines the ellipse from which the
		///     pie shape comes.</param>
		/// <param name="startAngle">Angle measured in degrees clockwise from the x-axis to the first side of
		///     the pie shape.</param>
		/// <param name="sweepAngle">Angle measured in degrees clockwise from the startAngle parameter to the
		///     second side of the pie shape.</param>
		// Token: 0x0600E25B RID: 57947 RVA: 0x00324057 File Offset: 0x00322257
		public void DrawPie(Pen pen, float x, float y, float width, float height, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.DrawPie(pen, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Draws a pie shape defined by an ellipse specified by a coordinate pair, a
		///     width, a height, and two radial lines.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the pie
		///     shape.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie shape comes.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie shape comes.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie
		///     shape comes.</param>
		/// <param name="height">Height of the bounding rectangle that defines the ellipse from which the
		///     pie shape comes.</param>
		/// <param name="startAngle"> Angle measured in degrees clockwise from the x-axis to the first side of
		///     the pie shape.</param>
		/// <param name="sweepAngle"> Angle measured in degrees clockwise from the startAngle parameter to the
		///     second side of the pie shape.</param>
		// Token: 0x0600E25C RID: 57948 RVA: 0x0032406F File Offset: 0x0032226F
		public void DrawPie(Pen pen, int x, int y, int width, int height, int startAngle, int sweepAngle)
		{
			this.chartGraphicsGraphics.DrawPie(pen, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		///  Draws a polygon defined by an array of System.Drawing.Point structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the polygon.</param>
		/// <param name="points">Array of System.Drawing.Point structures that represent the vertices of the
		///     polygon.</param>
		// Token: 0x0600E25D RID: 57949 RVA: 0x00324087 File Offset: 0x00322287
		public void DrawPolygon(Pen pen, Point[] points)
		{
			this.chartGraphicsGraphics.DrawPolygon(pen, points);
		}

		/// <summary>
		/// Draws a polygon defined by an array of System.Drawing.PointF structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the polygon.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that represent the vertices of
		///     the polygon.</param>
		// Token: 0x0600E25E RID: 57950 RVA: 0x00324096 File Offset: 0x00322296
		public void DrawPolygon(Pen pen, PointF[] points)
		{
			this.chartGraphicsGraphics.DrawPolygon(pen, points);
		}

		/// <summary>
		///  Draws a rectangle specified by a System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="pen"> A System.Drawing.Pen that determines the color, width, and style of the rectangle.</param>
		/// <param name="rect">A System.Drawing.Rectangle structure that represents the rectangle to draw.</param>
		// Token: 0x0600E25F RID: 57951 RVA: 0x003240A5 File Offset: 0x003222A5
		public void DrawRectangle(Pen pen, Rectangle rect)
		{
			this.chartGraphicsGraphics.DrawRectangle(pen, rect);
		}

		/// <summary>
		/// Draws a rectangle specified by a System.Drawing.RectangleF structure.
		///     ChartGraphics custom method
		/// </summary>
		/// <param name="pen">A System.Drawing.Pen that determines the color, width, and style of the rectangle.</param>
		/// <param name="rect"> A System.Drawing.RectangleF structure that represents the rectangle to draw.</param>
		// Token: 0x0600E260 RID: 57952 RVA: 0x003240B4 File Offset: 0x003222B4
		public void DrawRectangle(Pen pen, RectangleF rect)
		{
			this.chartGraphicsGraphics.DrawRectangle(pen, Rectangle.Round(rect));
		}

		/// <summary>
		/// Draws a rectangle specified by a coordinate pair, a width, and a height.
		/// </summary>
		/// <param name="pen">A System.Drawing.Pen that determines the color, width, and style of the rectangle.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to draw.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to draw.</param>
		/// <param name="width">The width of the rectangle to draw.</param>
		/// <param name="height">The height of the rectangle to draw.</param>
		// Token: 0x0600E261 RID: 57953 RVA: 0x003240C8 File Offset: 0x003222C8
		public void DrawRectangle(Pen pen, float x, float y, float width, float height)
		{
			this.chartGraphicsGraphics.DrawRectangle(pen, x, y, width, height);
		}

		/// <summary>
		/// Draws a rectangle specified by a coordinate pair, a width, and a height.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the rectangle.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to draw.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to draw.</param>
		/// <param name="width">Width of the rectangle to draw.</param>
		/// <param name="height"> Height of the rectangle to draw.</param>
		// Token: 0x0600E262 RID: 57954 RVA: 0x003240DC File Offset: 0x003222DC
		public void DrawRectangle(Pen pen, int x, int y, int width, int height)
		{
			this.chartGraphicsGraphics.DrawRectangle(pen, x, y, width, height);
		}

		/// <summary>
		/// Draws a series of rectangles specified by System.Drawing.Rectangle structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the outlines
		///     of the rectangles.</param>
		/// <param name="rects">Array of System.Drawing.Rectangle structures that represent the rectangles
		///     to draw.</param>
		// Token: 0x0600E263 RID: 57955 RVA: 0x003240F0 File Offset: 0x003222F0
		public void DrawRectangles(Pen pen, Rectangle[] rects)
		{
			this.chartGraphicsGraphics.DrawRectangles(pen, rects);
		}

		/// <summary>
		/// Draws a series of rectangles specified by System.Drawing.RectangleF structures.
		/// </summary>
		/// <param name="pen">System.Drawing.Pen that determines the color, width, and style of the outlines
		///     of the rectangles.</param>
		/// <param name="rects">Array of System.Drawing.RectangleF structures that represent the rectangles
		///     to draw.</param>
		// Token: 0x0600E264 RID: 57956 RVA: 0x003240FF File Offset: 0x003222FF
		public void DrawRectangles(Pen pen, RectangleF[] rects)
		{
			this.chartGraphicsGraphics.DrawRectangles(pen, rects);
		}

		/// <summary>
		/// Draws the specified text string at the specified location with the specified
		///     System.Drawing.Brush and System.Drawing.Font objects.
		/// </summary>
		/// <param name="s">String to draw.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="brush">System.Drawing.Brush that determines the color and texture of the drawn text.</param>
		/// <param name="point">System.Drawing.PointF structure that specifies the upper-left corner of the
		///     drawn text.</param>
		// Token: 0x0600E265 RID: 57957 RVA: 0x0032410E File Offset: 0x0032230E
		public void DrawString(string s, Font font, Brush brush, PointF point)
		{
			this.chartGraphicsGraphics.DrawString(s, font, brush, point);
		}

		/// <summary>
		/// Draws the specified text string in the specified rectangle with the specified
		///     System.Drawing.Brush and System.Drawing.Font objects.
		/// </summary>
		/// <param name="s">String to draw.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="brush">System.Drawing.Brush that determines the color and texture of the drawn text.</param>
		/// <param name="layoutRectangle">System.Drawing.RectangleF structure that specifies the location of the drawn
		///     text.</param>
		// Token: 0x0600E266 RID: 57958 RVA: 0x00324120 File Offset: 0x00322320
		public void DrawString(string s, Font font, Brush brush, RectangleF layoutRectangle)
		{
			this.chartGraphicsGraphics.DrawString(s, font, brush, layoutRectangle);
		}

		/// <summary>
		/// Draws the specified text string at the specified location with the specified
		///     System.Drawing.Brush and System.Drawing.Font objects.
		/// </summary>
		/// <param name="s">String to draw.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="brush">System.Drawing.Brush that determines the color and texture of the drawn text.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn text.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn text.</param>
		// Token: 0x0600E267 RID: 57959 RVA: 0x00324132 File Offset: 0x00322332
		public void DrawString(string s, Font font, Brush brush, float x, float y)
		{
			this.chartGraphicsGraphics.DrawString(s, font, brush, x, y);
		}

		/// <summary>
		/// Draws the specified text string at the specified location with the specified
		///     System.Drawing.Brush and System.Drawing.Font objects using the formatting
		///     attributes of the specified System.Drawing.StringFormat.
		/// </summary>
		/// <param name="s">String to draw.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="brush">System.Drawing.Brush that determines the color and texture of the drawn text.</param>
		/// <param name="point">System.Drawing.PointF structure that specifies the upper-left corner of the
		///     drawn text.</param>
		/// <param name="format">System.Drawing.StringFormat that specifies formatting attributes, such as
		///     line spacing and alignment, that are applied to the drawn text.</param>
		// Token: 0x0600E268 RID: 57960 RVA: 0x00324146 File Offset: 0x00322346
		public void DrawString(string s, Font font, Brush brush, PointF point, StringFormat format)
		{
			this.chartGraphicsGraphics.DrawString(s, font, brush, point, format);
		}

		/// <summary>
		/// Draws the specified text string in the specified rectangle with the specified
		///     System.Drawing.Brush and System.Drawing.Font objects using the formatting
		///     attributes of the specified System.Drawing.StringFormat.
		/// </summary>
		/// <param name="s">String to draw.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="brush">System.Drawing.Brush that determines the color and texture of the drawn text.</param>
		/// <param name="layoutRectangle">System.Drawing.RectangleF structure that specifies the location of the drawn
		///     text.</param>
		/// <param name="format">System.Drawing.StringFormat that specifies formatting attributes, such as
		///     line spacing and alignment, that are applied to the drawn text.</param>
		// Token: 0x0600E269 RID: 57961 RVA: 0x0032415A File Offset: 0x0032235A
		public void DrawString(string s, Font font, Brush brush, RectangleF layoutRectangle, StringFormat format)
		{
			this.chartGraphicsGraphics.DrawString(s, font, brush, layoutRectangle, format);
		}

		/// <summary>
		/// Draws the specified text string at the specified location with the specified
		///     System.Drawing.Brush and System.Drawing.Font objects using the formatting
		///     attributes of the specified System.Drawing.StringFormat.
		/// </summary>
		/// <param name="s">String to draw.</param>
		/// <param name="font"> System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="brush">System.Drawing.Brush that determines the color and texture of the drawn text.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the drawn text.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the drawn text.</param>
		/// <param name="format">System.Drawing.StringFormat that specifies formatting attributes, such as
		///     line spacing and alignment, that are applied to the drawn text.</param>
		// Token: 0x0600E26A RID: 57962 RVA: 0x0032416E File Offset: 0x0032236E
		public void DrawString(string s, Font font, Brush brush, float x, float y, StringFormat format)
		{
			this.chartGraphicsGraphics.DrawString(s, font, brush, x, y, format);
		}

		/// <summary>
		///  Closes the current graphics container and restores the state of this System.Drawing.Graphics
		///     to the state saved by a call to the System.Drawing.Graphics.BeginContainer()
		///     method.
		/// </summary>
		/// <param name="container">System.Drawing.Drawing2D.GraphicsContainer that represents the container
		///     this method restores.</param>
		// Token: 0x0600E26B RID: 57963 RVA: 0x00324184 File Offset: 0x00322384
		public void EndContainer(GraphicsContainer container)
		{
			this.chartGraphicsGraphics.EndContainer(container);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint"> System.Drawing.Point structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///    method to which the metafile records are sent.</param>
		// Token: 0x0600E26C RID: 57964 RVA: 0x00324192 File Offset: 0x00322392
		public void EnumerateMetafile(Metafile metafile, Point destPoint, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, callback);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E26D RID: 57965 RVA: 0x003241A2 File Offset: 0x003223A2
		public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, callback);
		}

		/// <summary>
		///  Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint"> System.Drawing.PointF structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E26E RID: 57966 RVA: 0x003241B2 File Offset: 0x003223B2
		public void EnumerateMetafile(Metafile metafile, PointF destPoint, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, callback);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="callback"> System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///    method to which the metafile records are sent.</param>
		// Token: 0x0600E26F RID: 57967 RVA: 0x003241C2 File Offset: 0x003223C2
		public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, callback);
		}

		/// <summary>
		/// Sends the records of the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile"> System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E270 RID: 57968 RVA: 0x003241D2 File Offset: 0x003223D2
		public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, callback);
		}

		/// <summary>
		///  Sends the records of the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///    method to which the metafile records are sent.</param>
		// Token: 0x0600E271 RID: 57969 RVA: 0x003241E2 File Offset: 0x003223E2
		public void EnumerateMetafile(Metafile metafile, RectangleF destRect, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, callback);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.Point structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E272 RID: 57970 RVA: 0x003241F2 File Offset: 0x003223F2
		public void EnumerateMetafile(Metafile metafile, Point destPoint, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, callback, callbackData);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints"> Array of three System.Drawing.Point structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E273 RID: 57971 RVA: 0x00324204 File Offset: 0x00322404
		public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, callback, callbackData);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.PointF structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData"> Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E274 RID: 57972 RVA: 0x00324216 File Offset: 0x00322416
		public void EnumerateMetafile(Metafile metafile, PointF destPoint, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, callback, callbackData);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints"> Array of three System.Drawing.PointF structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E275 RID: 57973 RVA: 0x00324228 File Offset: 0x00322428
		public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, callback, callbackData);
		}

		/// <summary>
		/// Sends the records of the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect"> System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E276 RID: 57974 RVA: 0x0032423A File Offset: 0x0032243A
		public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, callback, callbackData);
		}

		/// <summary>
		///  Sends the records of the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E277 RID: 57975 RVA: 0x0032424C File Offset: 0x0032244C
		public void EnumerateMetafile(Metafile metafile, RectangleF destRect, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, callback, callbackData);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display at a specified point using specified
		///     image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.Point structure that specifies the location of the upper-left corner of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero for this parameter.</param>
		/// <param name="imageAttr"> System.Drawing.Imaging.ImageAttributes that specifies image attribute information for the drawn image.</param>
		// Token: 0x0600E278 RID: 57976 RVA: 0x0032425E File Offset: 0x0032245E
		public void EnumerateMetafile(Metafile metafile, Point destPoint, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.Point structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E279 RID: 57977 RVA: 0x00324272 File Offset: 0x00322472
		public void EnumerateMetafile(Metafile metafile, Point destPoint, Rectangle srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, srcRect, srcUnit, callback);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified parallelogram using
		///     specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E27A RID: 57978 RVA: 0x00324286 File Offset: 0x00322486
		public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E27B RID: 57979 RVA: 0x0032429A File Offset: 0x0032249A
		public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, srcRect, srcUnit, callback);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display at a specified point using specified
		///     image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.PointF structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E27C RID: 57980 RVA: 0x003242AE File Offset: 0x003224AE
		public void EnumerateMetafile(Metafile metafile, PointF destPoint, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.PointF structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E27D RID: 57981 RVA: 0x003242C2 File Offset: 0x003224C2
		public void EnumerateMetafile(Metafile metafile, PointF destPoint, RectangleF srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, srcRect, srcUnit, callback);
		}

		/// <summary>
		/// Sends the records in the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified parallelogram using
		///     specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData"> Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E27E RID: 57982 RVA: 0x003242D6 File Offset: 0x003224D6
		public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structures that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E27F RID: 57983 RVA: 0x003242EA File Offset: 0x003224EA
		public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, srcRect, srcUnit, callback);
		}

		/// <summary>
		/// Sends the records of the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified rectangle using specified
		///     image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData"> Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E280 RID: 57984 RVA: 0x003242FE File Offset: 0x003224FE
		public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records of a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile"> System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E281 RID: 57985 RVA: 0x00324312 File Offset: 0x00322512
		public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, srcRect, srcUnit, callback);
		}

		/// <summary>
		/// Sends the records of the specified System.Drawing.Imaging.Metafile, one at
		///     a time, to a callback method for display in a specified rectangle using specified
		///     image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn metafile.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr"><see cref="T:System.Drawing.Imaging.ImageAttributes" /> that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E282 RID: 57986 RVA: 0x00324326 File Offset: 0x00322526
		public void EnumerateMetafile(Metafile metafile, RectangleF destRect, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records of a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		// Token: 0x0600E283 RID: 57987 RVA: 0x0032433A File Offset: 0x0032253A
		public void EnumerateMetafile(Metafile metafile, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, srcRect, srcUnit, callback);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.Point structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E284 RID: 57988 RVA: 0x0032434E File Offset: 0x0032254E
		public void EnumerateMetafile(Metafile metafile, Point destPoint, Rectangle srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, srcRect, srcUnit, callback, callbackData);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E285 RID: 57989 RVA: 0x00324364 File Offset: 0x00322564
		public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Rectangle srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, srcRect, srcUnit, callback, callbackData);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display at a specified point.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.PointF structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E286 RID: 57990 RVA: 0x0032437A File Offset: 0x0032257A
		public void EnumerateMetafile(Metafile metafile, PointF destPoint, RectangleF srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, srcRect, srcUnit, callback, callbackData);
		}

		/// <summary>
		///  Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified parallelogram.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback"> System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E287 RID: 57991 RVA: 0x00324390 File Offset: 0x00322590
		public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, RectangleF srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, srcRect, srcUnit, callback, callbackData);
		}

		/// <summary>
		/// Sends the records of a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E288 RID: 57992 RVA: 0x003243A6 File Offset: 0x003225A6
		public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Rectangle srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, srcRect, srcUnit, callback, callbackData);
		}

		/// <summary>
		/// Sends the records of a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified rectangle.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="srcUnit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		// Token: 0x0600E289 RID: 57993 RVA: 0x003243BC File Offset: 0x003225BC
		public void EnumerateMetafile(Metafile metafile, RectangleF destRect, RectangleF srcRect, GraphicsUnit srcUnit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, srcRect, srcUnit, callback, callbackData);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display at a specified point using
		///     specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.Point structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E28A RID: 57994 RVA: 0x003243D2 File Offset: 0x003225D2
		public void EnumerateMetafile(Metafile metafile, Point destPoint, Rectangle srcRect, GraphicsUnit unit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, srcRect, unit, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified parallelogram
		///     using specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.Point structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///    for the drawn image.</param>
		// Token: 0x0600E28B RID: 57995 RVA: 0x003243EA File Offset: 0x003225EA
		public void EnumerateMetafile(Metafile metafile, Point[] destPoints, Rectangle srcRect, GraphicsUnit unit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, srcRect, unit, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display at a specified point using
		///     specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoint">System.Drawing.PointF structure that specifies the location of the upper-left
		///     corner of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E28C RID: 57996 RVA: 0x00324402 File Offset: 0x00322602
		public void EnumerateMetafile(Metafile metafile, PointF destPoint, RectangleF srcRect, GraphicsUnit unit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoint, srcRect, unit, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records in a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified parallelogram
		///     using specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destPoints">Array of three System.Drawing.PointF structures that define a parallelogram
		///     that determines the size and location of the drawn metafile.</param>
		/// <param name="srcRect"> System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E28D RID: 57997 RVA: 0x0032441A File Offset: 0x0032261A
		public void EnumerateMetafile(Metafile metafile, PointF[] destPoints, RectangleF srcRect, GraphicsUnit unit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destPoints, srcRect, unit, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records of a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified rectangle
		///     using specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.Rectangle structure that specifies the location and size of
		///     the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.Rectangle structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E28E RID: 57998 RVA: 0x00324432 File Offset: 0x00322632
		public void EnumerateMetafile(Metafile metafile, Rectangle destRect, Rectangle srcRect, GraphicsUnit unit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, srcRect, unit, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Sends the records of a selected rectangle from a System.Drawing.Imaging.Metafile,
		///     one at a time, to a callback method for display in a specified rectangle
		///     using specified image attributes.
		/// </summary>
		/// <param name="metafile">System.Drawing.Imaging.Metafile to enumerate.</param>
		/// <param name="destRect">System.Drawing.RectangleF structure that specifies the location and size
		///     of the drawn metafile.</param>
		/// <param name="srcRect">System.Drawing.RectangleF structure that specifies the portion of the metafile,
		///     relative to its upper-left corner, to draw.</param>
		/// <param name="unit">Member of the System.Drawing.GraphicsUnit enumeration that specifies the
		///     unit of measure used to determine the portion of the metafile that the rectangle
		///     specified by the srcRect parameter contains.</param>
		/// <param name="callback">System.Drawing.Graphics.EnumerateMetafileProc delegate that specifies the
		///     method to which the metafile records are sent.</param>
		/// <param name="callbackData">Internal pointer that is required, but ignored. You can pass System.IntPtr.Zero
		///     for this parameter.</param>
		/// <param name="imageAttr">System.Drawing.Imaging.ImageAttributes that specifies image attribute information
		///     for the drawn image.</param>
		// Token: 0x0600E28F RID: 57999 RVA: 0x0032444A File Offset: 0x0032264A
		public void EnumerateMetafile(Metafile metafile, RectangleF destRect, RectangleF srcRect, GraphicsUnit unit, Graphics.EnumerateMetafileProc callback, IntPtr callbackData, ImageAttributes imageAttr)
		{
			this.chartGraphicsGraphics.EnumerateMetafile(metafile, destRect, srcRect, unit, callback, callbackData, imageAttr);
		}

		/// <summary>
		/// Updates the clip region of this System.Drawing.Graphics to exclude the area
		///     specified by a System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="rect">System.Drawing.Rectangle structure that specifies the rectangle to exclude
		///     from the clip region.</param>
		// Token: 0x0600E290 RID: 58000 RVA: 0x00324462 File Offset: 0x00322662
		public void ExcludeClip(Rectangle rect)
		{
			this.chartGraphicsGraphics.ExcludeClip(rect);
		}

		/// <summary>
		/// Updates the clip region of this System.Drawing.Graphics to exclude the area
		///     specified by a System.Drawing.Region.
		/// </summary>
		/// <param name="region">System.Drawing.Region that specifies the region to exclude from the clip region.</param>
		// Token: 0x0600E291 RID: 58001 RVA: 0x00324470 File Offset: 0x00322670
		public void ExcludeClip(Region region)
		{
			this.chartGraphicsGraphics.ExcludeClip(region);
		}

		/// <summary>
		/// Fills the interior of a closed cardinal spline curve defined by an array
		///     of System.Drawing.Point structures.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		// Token: 0x0600E292 RID: 58002 RVA: 0x0032447E File Offset: 0x0032267E
		public void FillClosedCurve(Brush brush, Point[] points)
		{
			this.chartGraphicsGraphics.FillClosedCurve(brush, points);
		}

		/// <summary>
		/// Fills the interior of a closed cardinal spline curve defined by an array
		///     of System.Drawing.PointF structures.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		// Token: 0x0600E293 RID: 58003 RVA: 0x0032448D File Offset: 0x0032268D
		public void FillClosedCurve(Brush brush, PointF[] points)
		{
			this.chartGraphicsGraphics.FillClosedCurve(brush, points);
		}

		/// <summary>
		/// Fills the interior of a closed cardinal spline curve defined by an array
		///     of System.Drawing.Point structures using the specified fill mode.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		/// <param name="fillmode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     how the curve is filled.</param>
		// Token: 0x0600E294 RID: 58004 RVA: 0x0032449C File Offset: 0x0032269C
		public void FillClosedCurve(Brush brush, Point[] points, FillMode fillmode)
		{
			this.chartGraphicsGraphics.FillClosedCurve(brush, points, fillmode);
		}

		/// <summary>
		/// Fills the interior of a closed cardinal spline curve defined by an array
		///     of System.Drawing.PointF structures using the specified fill mode.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		/// <param name="fillmode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     how the curve is filled.</param>
		// Token: 0x0600E295 RID: 58005 RVA: 0x003244AC File Offset: 0x003226AC
		public void FillClosedCurve(Brush brush, PointF[] points, FillMode fillmode)
		{
			this.chartGraphicsGraphics.FillClosedCurve(brush, points, fillmode);
		}

		/// <summary>
		/// Fills the interior of a closed cardinal spline curve defined by an array
		///     of System.Drawing.Point structures using the specified fill mode and tension
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.Point structures that define the spline.</param>
		/// <param name="fillmode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     how the curve is filled.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		// Token: 0x0600E296 RID: 58006 RVA: 0x003244BC File Offset: 0x003226BC
		public void FillClosedCurve(Brush brush, Point[] points, FillMode fillmode, float tension)
		{
			this.chartGraphicsGraphics.FillClosedCurve(brush, points, fillmode, tension);
		}

		/// <summary>
		/// Fills the interior of a closed cardinal spline curve defined by an array
		///     of System.Drawing.PointF structures using the specified fill mode and tension.
		/// </summary>
		/// <param name="brush">A System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that define the spline.</param>
		/// <param name="fillmode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     how the curve is filled.</param>
		/// <param name="tension">Value greater than or equal to 0.0F that specifies the tension of the curve.</param>
		// Token: 0x0600E297 RID: 58007 RVA: 0x003244CE File Offset: 0x003226CE
		public void FillClosedCurve(Brush brush, PointF[] points, FillMode fillmode, float tension)
		{
			this.chartGraphicsGraphics.FillClosedCurve(brush, points, fillmode, tension);
		}

		/// <summary>
		/// Fills the interior of an ellipse defined by a bounding rectangle specified
		///     by a System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="rect">System.Drawing.Rectangle structure that represents the bounding rectangle
		///     that defines the ellipse.</param>
		// Token: 0x0600E298 RID: 58008 RVA: 0x003244E0 File Offset: 0x003226E0
		public void FillEllipse(Brush brush, Rectangle rect)
		{
			this.chartGraphicsGraphics.FillEllipse(brush, rect);
		}

		/// <summary>
		/// Fills the interior of an ellipse defined by a bounding rectangle specified
		///     by a System.Drawing.RectangleF structure.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="rect">System.Drawing.RectangleF structure that represents the bounding rectangle
		///     that defines the ellipse.</param>
		// Token: 0x0600E299 RID: 58009 RVA: 0x003244EF File Offset: 0x003226EF
		public void FillEllipse(Brush brush, RectangleF rect)
		{
			this.chartGraphicsGraphics.FillEllipse(brush, rect);
		}

		/// <summary>
		/// Fills the interior of an ellipse defined by a bounding rectangle specified
		///     by a pair of coordinates, a width, and a height.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
		/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
		// Token: 0x0600E29A RID: 58010 RVA: 0x003244FE File Offset: 0x003226FE
		public void FillEllipse(Brush brush, float x, float y, float width, float height)
		{
			this.chartGraphicsGraphics.FillEllipse(brush, x, y, width, height);
		}

		/// <summary>
		///  Fills the interior of an ellipse defined by a bounding rectangle specified
		///     by a pair of coordinates, a width, and a height.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse.</param>
		/// <param name="height">Height of the bounding rectangle that defines the ellipse.</param>
		// Token: 0x0600E29B RID: 58011 RVA: 0x00324512 File Offset: 0x00322712
		public void FillEllipse(Brush brush, int x, int y, int width, int height)
		{
			this.chartGraphicsGraphics.FillEllipse(brush, x, y, width, height);
		}

		/// <summary>
		/// Fills the interior of a System.Drawing.Drawing2D.GraphicsPath.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="path">System.Drawing.Drawing2D.GraphicsPath that represents the path to fill.</param>
		// Token: 0x0600E29C RID: 58012 RVA: 0x00324526 File Offset: 0x00322726
		public void FillPath(Brush brush, GraphicsPath path)
		{
			this.chartGraphicsGraphics.FillPath(brush, path);
		}

		/// <summary>
		/// Fills the interior of a pie section defined by an ellipse specified by a
		///     System.Drawing.RectangleF structure and two radial lines.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="rect">System.Drawing.Rectangle structure that represents the bounding rectangle
		///     that defines the ellipse from which the pie section comes.</param>
		/// <param name="startAngle"> Angle in degrees measured clockwise from the x-axis to the first side of
		///     the pie section.</param>
		/// <param name="sweepAngle">Angle in degrees measured clockwise from the startAngle parameter to the
		///     second side of the pie section.</param>
		// Token: 0x0600E29D RID: 58013 RVA: 0x00324535 File Offset: 0x00322735
		public void FillPie(Brush brush, Rectangle rect, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.FillPie(brush, rect, startAngle, sweepAngle);
		}

		/// <summary>
		/// Fills the interior of a pie section defined by an ellipse specified by a
		///     pair of coordinates, a width, a height, and two radial lines.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie section comes.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie section comes.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie
		///     section comes.</param>
		/// <param name="height">Height of the bounding rectangle that defines the ellipse from which the
		///     pie section comes.</param>
		/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the first side of
		///     the pie section.</param>
		/// <param name="sweepAngle">Angle in degrees measured clockwise from the startAngle parameter to the
		///     second side of the pie section.</param>
		// Token: 0x0600E29E RID: 58014 RVA: 0x00324547 File Offset: 0x00322747
		public void FillPie(Brush brush, float x, float y, float width, float height, float startAngle, float sweepAngle)
		{
			this.chartGraphicsGraphics.FillPie(brush, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Fills the interior of a pie section defined by an ellipse specified by a
		///     pair of coordinates, a width, a height, and two radial lines.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie section comes.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the bounding rectangle that
		///     defines the ellipse from which the pie section comes.</param>
		/// <param name="width">Width of the bounding rectangle that defines the ellipse from which the pie
		///     section comes.</param>
		/// <param name="height">Height of the bounding rectangle that defines the ellipse from which the
		///     pie section comes.</param>
		/// <param name="startAngle">Angle in degrees measured clockwise from the x-axis to the first side of
		///     the pie section.</param>
		/// <param name="sweepAngle">Angle in degrees measured clockwise from the startAngle parameter to the
		///     second side of the pie section.</param>
		// Token: 0x0600E29F RID: 58015 RVA: 0x0032455F File Offset: 0x0032275F
		public void FillPie(Brush brush, int x, int y, int width, int height, int startAngle, int sweepAngle)
		{
			this.chartGraphicsGraphics.FillPie(brush, x, y, width, height, startAngle, sweepAngle);
		}

		/// <summary>
		/// Fills the interior of a polygon defined by an array of points specified by
		///     System.Drawing.Point structures.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.Point structures that represent the vertices of the
		///     polygon to fill.</param>
		// Token: 0x0600E2A0 RID: 58016 RVA: 0x00324577 File Offset: 0x00322777
		public void FillPolygon(Brush brush, Point[] points)
		{
			this.chartGraphicsGraphics.FillPolygon(brush, points);
		}

		/// <summary>
		/// Fills the interior of a polygon defined by an array of points specified by
		///     System.Drawing.PointF structures.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that represent the vertices of
		///     the polygon to fill.</param>
		// Token: 0x0600E2A1 RID: 58017 RVA: 0x00324586 File Offset: 0x00322786
		public void FillPolygon(Brush brush, PointF[] points)
		{
			this.chartGraphicsGraphics.FillPolygon(brush, points);
		}

		/// <summary>
		/// Fills the interior of a polygon defined by an array of points specified by
		///     System.Drawing.Point structures using the specified fill mode.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.Point structures that represent the vertices of the
		///     polygon to fill.</param>
		/// <param name="fillMode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     the style of the fill.</param>
		// Token: 0x0600E2A2 RID: 58018 RVA: 0x00324595 File Offset: 0x00322795
		public void FillPolygon(Brush brush, Point[] points, FillMode fillMode)
		{
			this.chartGraphicsGraphics.FillPolygon(brush, points, fillMode);
		}

		/// <summary>
		/// Fills the interior of a polygon defined by an array of points specified by
		///     System.Drawing.PointF structures using the specified fill mode.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="points">Array of System.Drawing.PointF structures that represent the vertices of
		///     the polygon to fill.</param>
		/// <param name="fillMode">Member of the System.Drawing.Drawing2D.FillMode enumeration that determines
		///     the style of the fill.</param>
		// Token: 0x0600E2A3 RID: 58019 RVA: 0x003245A5 File Offset: 0x003227A5
		public void FillPolygon(Brush brush, PointF[] points, FillMode fillMode)
		{
			this.chartGraphicsGraphics.FillPolygon(brush, points, fillMode);
		}

		/// <summary>
		/// Fills the interior of a rectangle specified by a System.Drawing.Rectangle
		///     structure.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="rect">System.Drawing.Rectangle structure that represents the rectangle to fill.</param>
		// Token: 0x0600E2A4 RID: 58020 RVA: 0x003245B5 File Offset: 0x003227B5
		public void FillRectangle(Brush brush, Rectangle rect)
		{
			this.chartGraphicsGraphics.FillRectangle(brush, rect);
		}

		/// <summary>
		/// Fills the interior of a rectangle specified by a System.Drawing.RectangleF
		///     structure.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="rect">System.Drawing.RectangleF structure that represents the rectangle to fill.</param>
		// Token: 0x0600E2A5 RID: 58021 RVA: 0x003245C4 File Offset: 0x003227C4
		public void FillRectangle(Brush brush, RectangleF rect)
		{
			this.chartGraphicsGraphics.FillRectangle(brush, rect);
		}

		/// <summary>
		/// Fills the interior of a rectangle specified by a pair of coordinates, a width,
		///     and a height.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to fill.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to fill.</param>
		/// <param name="width">Width of the rectangle to fill.</param>
		/// <param name="height">Height of the rectangle to fill.</param>
		// Token: 0x0600E2A6 RID: 58022 RVA: 0x003245D3 File Offset: 0x003227D3
		public void FillRectangle(Brush brush, float x, float y, float width, float height)
		{
			this.chartGraphicsGraphics.FillRectangle(brush, x, y, width, height);
		}

		/// <summary>
		/// Fills the interior of a rectangle specified by a pair of coordinates, a width,
		///     and a height.
		/// </summary>
		/// <param name="brush"> System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to fill.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to fill.</param>
		/// <param name="width">Width of the rectangle to fill.</param>
		/// <param name="height">Height of the rectangle to fill.</param>
		// Token: 0x0600E2A7 RID: 58023 RVA: 0x003245E7 File Offset: 0x003227E7
		public void FillRectangle(Brush brush, int x, int y, int width, int height)
		{
			this.chartGraphicsGraphics.FillRectangle(brush, x, y, width, height);
		}

		/// <summary>
		/// Fills the interiors of a series of rectangles specified by System.Drawing.Rectangle
		///     structures.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="rects">Array of System.Drawing.Rectangle structures that represent the rectangles
		///     to fill.</param>
		// Token: 0x0600E2A8 RID: 58024 RVA: 0x003245FB File Offset: 0x003227FB
		public void FillRectangles(Brush brush, Rectangle[] rects)
		{
			this.chartGraphicsGraphics.FillRectangles(brush, rects);
		}

		/// <summary>
		/// Fills the interiors of a series of rectangles specified by System.Drawing.RectangleF
		///     structures.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="rects">Array of System.Drawing.RectangleF structures that represent the rectangles
		///     to fill.</param>
		// Token: 0x0600E2A9 RID: 58025 RVA: 0x0032460A File Offset: 0x0032280A
		public void FillRectangles(Brush brush, RectangleF[] rects)
		{
			this.chartGraphicsGraphics.FillRectangles(brush, rects);
		}

		/// <summary>
		/// Fills the interior of a System.Drawing.Region.
		/// </summary>
		/// <param name="brush">System.Drawing.Brush that determines the characteristics of the fill.</param>
		/// <param name="region">System.Drawing.Region that represents the area to fill.</param>
		// Token: 0x0600E2AA RID: 58026 RVA: 0x00324619 File Offset: 0x00322819
		public void FillRegion(Brush brush, Region region)
		{
			this.chartGraphicsGraphics.FillRegion(brush, region);
		}

		/// <summary>
		/// Forces execution of all pending graphics operations and returns immediately without waiting for the operations to finish.
		/// </summary>
		// Token: 0x0600E2AB RID: 58027 RVA: 0x00324628 File Offset: 0x00322828
		public void Flush()
		{
			this.chartGraphicsGraphics.Flush();
		}

		/// <summary>
		/// Forces execution of all pending graphics operations with the method waiting
		///     or not waiting, as specified, to return before the operations finish.
		/// </summary>
		/// <param name="intention">Member of the System.Drawing.Drawing2D.FlushIntention enumeration that specifies
		///     whether the method returns immediately or waits for any existing operations
		///     to finish.</param>
		// Token: 0x0600E2AC RID: 58028 RVA: 0x00324635 File Offset: 0x00322835
		public void Flush(FlushIntention intention)
		{
			this.chartGraphicsGraphics.Flush(intention);
		}

		/// <summary>
		/// XML comment contains invalid XML: End tag 'doc' does not match the start tag 'member'.
		/// </summary>
		/// <returns>Object</returns>
		// Token: 0x0600E2AD RID: 58029 RVA: 0x00324643 File Offset: 0x00322843
		public object GetContextInfo()
		{
			return this.chartGraphicsGraphics.GetContextInfo();
		}

		/// <summary>
		/// Gets the handle to the device context associated with this System.Drawing.Graphics.
		/// </summary>
		/// <returns>Handle to the device context associated with this System.Drawing.Graphics.</returns>
		// Token: 0x0600E2AE RID: 58030 RVA: 0x00324650 File Offset: 0x00322850
		public IntPtr GetHdc()
		{
			return this.chartGraphicsGraphics.GetHdc();
		}

		/// <summary>
		/// Gets the nearest color to the specified System.Drawing.Color structure.
		/// </summary>
		/// <param name="color">System.Drawing.Color structure for which to find a match.</param>
		/// <returns>A System.Drawing.Color structure that represents the nearest color to the one specified with the color parameter.</returns>
		// Token: 0x0600E2AF RID: 58031 RVA: 0x0032465D File Offset: 0x0032285D
		public Color GetNearestColor(Color color)
		{
			return this.chartGraphicsGraphics.GetNearestColor(color);
		}

		/// <summary>
		/// Updates the clip region of this System.Drawing.Graphics to the intersection
		///     of the current clip region and the specified System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="rect">System.Drawing.Rectangle structure to intersect with the current clip region.</param>
		// Token: 0x0600E2B0 RID: 58032 RVA: 0x0032466B File Offset: 0x0032286B
		public void IntersectClip(Rectangle rect)
		{
			this.chartGraphicsGraphics.IntersectClip(rect);
		}

		/// <summary>
		/// Updates the clip region of this System.Drawing.Graphics to the intersection
		///     of the current clip region and the specified System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="rect">System.Drawing.Rectangle structure to intersect with the current clip region.</param>
		// Token: 0x0600E2B1 RID: 58033 RVA: 0x00324679 File Offset: 0x00322879
		public void IntersectClip(RectangleF rect)
		{
			this.chartGraphicsGraphics.IntersectClip(rect);
		}

		/// <summary>
		/// Updates the clip region of this System.Drawing.Graphics to the intersection
		///     of the current clip region and the specified System.Drawing.Region.
		/// </summary>
		/// <param name="region">System.Drawing.Region to intersect with the current region.</param>
		// Token: 0x0600E2B2 RID: 58034 RVA: 0x00324687 File Offset: 0x00322887
		public void IntersectClip(Region region)
		{
			this.chartGraphicsGraphics.IntersectClip(region);
		}

		/// <summary>
		/// Indicates whether the specified System.Drawing.Point structure is contained
		///     within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="point">System.Drawing.Point structure to test for visibility.</param>
		/// <returns>true if the point specified by the point parameter is contained within the
		///     visible clip region of this System.Drawing.Graphics; otherwise, false.</returns>
		// Token: 0x0600E2B3 RID: 58035 RVA: 0x00324695 File Offset: 0x00322895
		public bool IsVisible(Point point)
		{
			return this.chartGraphicsGraphics.IsVisible(point);
		}

		/// <summary>
		/// Indicates whether the specified System.Drawing.PointF structure is contained
		///     within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="point">System.Drawing.PointF structure to test for visibility.</param>
		/// <returns>true if the point specified by the point parameter is contained within the
		///     visible clip region of this System.Drawing.Graphics; otherwise, false.</returns>
		// Token: 0x0600E2B4 RID: 58036 RVA: 0x003246A3 File Offset: 0x003228A3
		public bool IsVisible(PointF point)
		{
			return this.chartGraphicsGraphics.IsVisible(point);
		}

		/// <summary>
		/// Indicates whether the rectangle specified by a System.Drawing.Rectangle structure
		///     is contained within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="rect">System.Drawing.Rectangle structure to test for visibility.</param>
		/// <returns> true if the rectangle specified by the rect parameter is contained within
		///     the visible clip region of this System.Drawing.Graphics; otherwise, false.</returns>
		// Token: 0x0600E2B5 RID: 58037 RVA: 0x003246B1 File Offset: 0x003228B1
		public bool IsVisible(Rectangle rect)
		{
			return this.chartGraphicsGraphics.IsVisible(rect);
		}

		/// <summary>
		/// Indicates whether the rectangle specified by a System.Drawing.RectangleF
		///     structure is contained within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="rect">System.Drawing.RectangleF structure to test for visibility.</param>
		/// <returns>true if the rectangle specified by the rect parameter is contained within
		///     the visible clip region of this System.Drawing.Graphics; otherwise, false.</returns>
		// Token: 0x0600E2B6 RID: 58038 RVA: 0x003246BF File Offset: 0x003228BF
		public bool IsVisible(RectangleF rect)
		{
			return this.chartGraphicsGraphics.IsVisible(rect);
		}

		/// <summary>
		/// Indicates whether the point specified by a pair of coordinates is contained
		///     within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="x">The x-coordinate of the point to test for visibility.</param>
		/// <param name="y">The y-coordinate of the point to test for visibility.</param>
		/// <returns> true if the point defined by the x and y parameters is contained within the
		///     visible clip region of this System.Drawing.Graphics; otherwise, false.</returns>
		// Token: 0x0600E2B7 RID: 58039 RVA: 0x003246CD File Offset: 0x003228CD
		public bool IsVisible(float x, float y)
		{
			return this.chartGraphicsGraphics.IsVisible(x, y);
		}

		/// <summary>
		///  Indicates whether the point specified by a pair of coordinates is contained
		///     within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="x">The x-coordinate of the point to test for visibility.</param>
		/// <param name="y">The y-coordinate of the point to test for visibility.</param>
		/// <returns> true if the point defined by the x and y parameters is contained within the
		///     visible clip region of this System.Drawing.Graphics; otherwise, false.</returns>
		// Token: 0x0600E2B8 RID: 58040 RVA: 0x003246DC File Offset: 0x003228DC
		public bool IsVisible(int x, int y)
		{
			return this.chartGraphicsGraphics.IsVisible(x, y);
		}

		/// <summary>
		/// Indicates whether the rectangle specified by a pair of coordinates, a width,
		///     and a height is contained within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
		/// <param name="width">Width of the rectangle to test for visibility.</param>
		/// <param name="height">Height of the rectangle to test for visibility.</param>
		/// <returns>true if the rectangle defined by the x, y, width, and height parameters is
		///     contained within the visible clip region of this System.Drawing.Graphics;
		///     otherwise, false.</returns>
		// Token: 0x0600E2B9 RID: 58041 RVA: 0x003246EB File Offset: 0x003228EB
		public bool IsVisible(float x, float y, float width, float height)
		{
			return this.chartGraphicsGraphics.IsVisible(x, y, width, height);
		}

		/// <summary>
		/// Indicates whether the rectangle specified by a pair of coordinates, a width,
		///     and a height is contained within the visible clip region of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="x">The x-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
		/// <param name="y">The y-coordinate of the upper-left corner of the rectangle to test for visibility.</param>
		/// <param name="width">Width of the rectangle to test for visibility.</param>
		/// <param name="height">Height of the rectangle to test for visibility.</param>
		/// <returns>true if the rectangle defined by the x, y, width, and height parameters is
		///     contained within the visible clip region of this System.Drawing.Graphics;
		///     otherwise, false.</returns>
		// Token: 0x0600E2BA RID: 58042 RVA: 0x003246FD File Offset: 0x003228FD
		public bool IsVisible(int x, int y, int width, int height)
		{
			return this.chartGraphicsGraphics.IsVisible(x, y, width, height);
		}

		/// <summary>
		/// Gets an array of System.Drawing.Region objects, each of which bounds a range
		///     of character positions within the specified string.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="layoutRect">System.Drawing.RectangleF structure that specifies the layout rectangle for
		///     the string.</param>
		/// <param name="stringFormat">System.Drawing.StringFormat that represents formatting information, such
		///     as line spacing, for the string.</param>
		/// <returns>This method returns an array of System.Drawing.Region objects, each of which
		///     bounds a range of character positions within the specified string.</returns>
		// Token: 0x0600E2BB RID: 58043 RVA: 0x0032470F File Offset: 0x0032290F
		public Region[] MeasureCharacterRanges(string text, Font font, RectangleF layoutRect, StringFormat stringFormat)
		{
			return this.chartGraphicsGraphics.MeasureCharacterRanges(text, font, layoutRect, stringFormat);
		}

		/// <summary>
		/// Measures the specified string when drawn with the specified System.Drawing.Font.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <returns>This method returns a System.Drawing.SizeF structure that represents the
		///     size, in the units specified by the System.Drawing.Graphics.PageUnit property,
		///     of the string specified by the text parameter as drawn with the font parameter.</returns>
		// Token: 0x0600E2BC RID: 58044 RVA: 0x00324721 File Offset: 0x00322921
		public SizeF MeasureString(string text, Font font)
		{
			return this.chartGraphicsGraphics.MeasureString(text, font);
		}

		/// <summary>
		/// Measures the specified string when drawn with the specified System.Drawing.Font.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font that defines the format of the string.</param>
		/// <param name="width">Maximum width of the string in pixels.</param>
		/// <returns>This method returns a System.Drawing.SizeF structure that represents the
		///     size, in the units specified by the System.Drawing.Graphics.PageUnit property,
		///     of the string specified in the text parameter as drawn with the font parameter.</returns>
		// Token: 0x0600E2BD RID: 58045 RVA: 0x00324730 File Offset: 0x00322930
		public SizeF MeasureString(string text, Font font, int width)
		{
			return this.chartGraphicsGraphics.MeasureString(text, font, width);
		}

		/// <summary>
		/// Measures the specified string when drawn with the specified System.Drawing.Font
		///     within the specified layout area.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font defines the text format of the string.</param>
		/// <param name="layoutArea">System.Drawing.SizeF structure that specifies the maximum layout area for
		///     the text.</param>
		/// <returns>This method returns a System.Drawing.SizeF structure that represents the
		///     size, in the units specified by the System.Drawing.Graphics.PageUnit property,
		///     of the string specified by the text parameter as drawn with the font parameter.</returns>
		// Token: 0x0600E2BE RID: 58046 RVA: 0x00324740 File Offset: 0x00322940
		public SizeF MeasureString(string text, Font font, SizeF layoutArea)
		{
			return this.chartGraphicsGraphics.MeasureString(text, font, layoutArea);
		}

		/// <summary>
		/// Measures the specified string when drawn with the specified System.Drawing.Font
		///     and formatted with the specified System.Drawing.StringFormat.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="width">Maximum width of the string.</param>
		/// <param name="format">System.Drawing.StringFormat that represents formatting information, such
		///     as line spacing, for the string.</param>
		/// <returns>This method returns a System.Drawing.SizeF structure that represents the
		///     size, in the units specified by the System.Drawing.Graphics.PageUnit property,
		///     of the string specified in the text parameter as drawn with the font parameter
		///     and the stringFormat parameter.</returns>
		// Token: 0x0600E2BF RID: 58047 RVA: 0x00324750 File Offset: 0x00322950
		public SizeF MeasureString(string text, Font font, int width, StringFormat format)
		{
			return this.chartGraphicsGraphics.MeasureString(text, font, width, format);
		}

		/// <summary>
		/// Measures the specified string when drawn with the specified System.Drawing.Font
		///     and formatted with the specified System.Drawing.StringFormat.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font defines the text format of the string.</param>
		/// <param name="origin">System.Drawing.PointF structure that represents the upper-left corner of
		///     the string.</param>
		/// <param name="stringFormat">System.Drawing.StringFormat that represents formatting information, such
		///     as line spacing, for the string.</param>
		/// <returns>This method returns a System.Drawing.SizeF structure that represents the
		///     size, in the units specified by the System.Drawing.Graphics.PageUnit property,
		///     of the string specified by the text parameter as drawn with the font parameter
		///     and the stringFormat parameter.</returns>
		// Token: 0x0600E2C0 RID: 58048 RVA: 0x00324762 File Offset: 0x00322962
		public SizeF MeasureString(string text, Font font, PointF origin, StringFormat stringFormat)
		{
			return this.chartGraphicsGraphics.MeasureString(text, font, origin, stringFormat);
		}

		/// <summary>
		/// Measures the specified string when drawn with the specified System.Drawing.Font
		///     and formatted with the specified System.Drawing.StringFormat.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font defines the text format of the string.</param>
		/// <param name="layoutArea">System.Drawing.SizeF structure that specifies the maximum layout area for
		///     the text.</param>
		/// <param name="stringFormat">System.Drawing.StringFormat that represents formatting information, such
		///     as line spacing, for the string.</param>
		/// <returns>This method returns a System.Drawing.SizeF structure that represents the
		///     size, in the units specified by the System.Drawing.Graphics.PageUnit property,
		///     of the string specified in the text parameter as drawn with the font parameter
		///     and the stringFormat parameter.</returns>
		// Token: 0x0600E2C1 RID: 58049 RVA: 0x00324774 File Offset: 0x00322974
		public SizeF MeasureString(string text, Font font, SizeF layoutArea, StringFormat stringFormat)
		{
			return this.chartGraphicsGraphics.MeasureString(text, font, layoutArea, stringFormat);
		}

		/// <summary>
		/// Measures the specified string when drawn with the specified System.Drawing.Font
		///     and formatted with the specified System.Drawing.StringFormat.
		/// </summary>
		/// <param name="text">String to measure.</param>
		/// <param name="font">System.Drawing.Font that defines the text format of the string.</param>
		/// <param name="layoutArea">System.Drawing.SizeF structure that specifies the maximum layout area for
		///     the text.</param>
		/// <param name="stringFormat">System.Drawing.StringFormat that represents formatting information, such
		///     as line spacing, for the string.</param>
		/// <param name="charactersFitted">Number of characters in the string</param>
		/// <param name="linesFilled">Number of text lines in the string.</param>
		/// <returns>This method returns a System.Drawing.SizeF structure that represents the
		///     size of the string, in the units specified by the System.Drawing.Graphics.PageUnit
		///     property, of the text parameter as drawn with the font parameter and the
		///     stringFormat parameter.</returns>
		// Token: 0x0600E2C2 RID: 58050 RVA: 0x00324786 File Offset: 0x00322986
		public SizeF MeasureString(string text, Font font, SizeF layoutArea, StringFormat stringFormat, out int charactersFitted, out int linesFilled)
		{
			return this.chartGraphicsGraphics.MeasureString(text, font, layoutArea, stringFormat, out charactersFitted, out linesFilled);
		}

		/// <summary>
		/// Multiplies the world transformation of this System.Drawing.Graphics and specified
		///     the System.Drawing.Drawing2D.Matrix.
		/// </summary>
		/// <param name="matrix">4x4 System.Drawing.Drawing2D.Matrix that multiplies the world transformation.</param>
		// Token: 0x0600E2C3 RID: 58051 RVA: 0x0032479C File Offset: 0x0032299C
		public void MultiplyTransform(Matrix matrix)
		{
			this.chartGraphicsGraphics.MultiplyTransform(matrix);
		}

		/// <summary>
		/// Multiplies the world transformation of this System.Drawing.Graphics and specified
		///     the System.Drawing.Drawing2D.Matrix in the specified order.
		/// </summary>
		/// <param name="matrix">4x4 System.Drawing.Drawing2D.Matrix that multiplies the world transformation.</param>
		/// <param name="order">Member of the System.Drawing.Drawing2D.MatrixOrder enumeration that determines
		///     the order of the multiplication.</param>
		// Token: 0x0600E2C4 RID: 58052 RVA: 0x003247AA File Offset: 0x003229AA
		public void MultiplyTransform(Matrix matrix, MatrixOrder order)
		{
			this.chartGraphicsGraphics.MultiplyTransform(matrix, order);
		}

		/// <summary>
		/// Releases a device context handle obtained by a previous call to the System.Drawing.Graphics.GetHdc()
		///     method of this System.Drawing.Graphics.
		/// </summary>
		// Token: 0x0600E2C5 RID: 58053 RVA: 0x003247B9 File Offset: 0x003229B9
		public void ReleaseHdc()
		{
			this.chartGraphicsGraphics.ReleaseHdc();
		}

		/// <summary>
		/// Releases a device context handle obtained by a previous call to the System.Drawing.Graphics.GetHdc()
		///     method of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="hdc">Handle to a device context obtained by a previous call to the System.Drawing.Graphics.GetHdc()
		///     method of this System.Drawing.Graphics.</param>
		// Token: 0x0600E2C6 RID: 58054 RVA: 0x003247C6 File Offset: 0x003229C6
		public void ReleaseHdc(IntPtr hdc)
		{
			this.chartGraphicsGraphics.ReleaseHdc(hdc);
		}

		/// <summary>
		/// Releases a handle to a device context.
		/// </summary>
		/// <param name="hdc">Handle to a device context.</param>
		// Token: 0x0600E2C7 RID: 58055 RVA: 0x003247D4 File Offset: 0x003229D4
		public void ReleaseHdcInternal(IntPtr hdc)
		{
			this.chartGraphicsGraphics.ReleaseHdcInternal(hdc);
		}

		/// <summary>
		/// Resets the clip region of this System.Drawing.Graphics to an infinite region.
		/// </summary>
		// Token: 0x0600E2C8 RID: 58056 RVA: 0x003247E2 File Offset: 0x003229E2
		public void ResetClip()
		{
			this.chartGraphicsGraphics.ResetClip();
		}

		/// <summary>
		/// Resets the world transformation matrix of this System.Drawing.Graphics to
		///     the identity matrix.
		/// </summary>
		// Token: 0x0600E2C9 RID: 58057 RVA: 0x003247EF File Offset: 0x003229EF
		public void ResetTransform()
		{
			this.chartGraphicsGraphics.ResetTransform();
			this.TranslateTransformDefault();
		}

		/// <summary>
		/// Restores the state of this System.Drawing.Graphics to the state represented
		///     by a System.Drawing.Drawing2D.GraphicsState.
		/// </summary>
		/// <param name="gstate">System.Drawing.Drawing2D.GraphicsState that represents the state to which
		///     to restore this System.Drawing.Graphics.</param>
		// Token: 0x0600E2CA RID: 58058 RVA: 0x00324802 File Offset: 0x00322A02
		public void Restore(GraphicsState gstate)
		{
			this.chartGraphicsGraphics.Restore(gstate);
		}

		/// <summary>
		/// Applies the specified rotation to the transformation matrix of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="angle">Angle of rotation in degrees.</param>
		// Token: 0x0600E2CB RID: 58059 RVA: 0x00324810 File Offset: 0x00322A10
		public void RotateTransform(float angle)
		{
			this.chartGraphicsGraphics.RotateTransform(angle);
		}

		/// <summary>
		/// Applies the specified rotation to the transformation matrix of this System.Drawing.Graphics
		///     in the specified order.
		/// </summary>
		/// <param name="angle">Angle of rotation in degrees.</param>
		/// <param name="order">Member of the System.Drawing.Drawing2D.MatrixOrder enumeration that specifies
		///     whether the rotation is appended or prepended to the matrix transformation.</param>
		// Token: 0x0600E2CC RID: 58060 RVA: 0x0032481E File Offset: 0x00322A1E
		public void RotateTransform(float angle, MatrixOrder order)
		{
			this.chartGraphicsGraphics.RotateTransform(angle, order);
		}

		/// <summary>
		/// Saves the current state of this System.Drawing.Graphics and identifies the
		///     saved state with a System.Drawing.Drawing2D.GraphicsState.
		/// </summary>
		/// <returns>This method returns a System.Drawing.Drawing2D.GraphicsState that represents
		///     the saved state of this System.Drawing.Graphics.</returns>
		// Token: 0x0600E2CD RID: 58061 RVA: 0x0032482D File Offset: 0x00322A2D
		public GraphicsState Save()
		{
			return this.chartGraphicsGraphics.Save();
		}

		/// <summary>
		/// Applies the specified scaling operation to the transformation matrix of this
		///     System.Drawing.Graphics by prepending it to the object's transformation matrix.
		/// </summary>
		/// <param name="sx">Scale factor in the x direction.</param>
		/// <param name="sy">Scale factor in the y direction.</param>
		// Token: 0x0600E2CE RID: 58062 RVA: 0x0032483A File Offset: 0x00322A3A
		public void ScaleTransform(float sx, float sy)
		{
			this.chartGraphicsGraphics.ScaleTransform(sx, sy);
		}

		/// <summary>
		/// Applies the specified scaling operation to the transformation matrix of this
		///     System.Drawing.Graphics in the specified order.
		/// </summary>
		/// <param name="sx">Scale factor in the x direction.</param>
		/// <param name="sy">Scale factor in the y direction.</param>
		/// <param name="order">Member of the System.Drawing.Drawing2D.MatrixOrder enumeration that specifies
		///     whether the scaling operation is prepended or appended to the transformation
		///     matrix.</param>
		// Token: 0x0600E2CF RID: 58063 RVA: 0x00324849 File Offset: 0x00322A49
		public void ScaleTransform(float sx, float sy, MatrixOrder order)
		{
			this.chartGraphicsGraphics.ScaleTransform(sx, sy, order);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the Clip property
		///     of the specified System.Drawing.Graphics.
		/// </summary>
		/// <param name="g">System.Drawing.Graphics from which to take the new clip region.</param>
		// Token: 0x0600E2D0 RID: 58064 RVA: 0x00324859 File Offset: 0x00322A59
		public void SetClip(Graphics g)
		{
			this.chartGraphicsGraphics.SetClip(g);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the specified
		///     System.Drawing.Drawing2D.GraphicsPath.
		/// </summary>
		/// <param name="path">System.Drawing.Drawing2D.GraphicsPath that represents the new clip region.</param>
		// Token: 0x0600E2D1 RID: 58065 RVA: 0x00324867 File Offset: 0x00322A67
		public void SetClip(GraphicsPath path)
		{
			this.chartGraphicsGraphics.SetClip(path);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the rectangle
		///     specified by a System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="rect">System.Drawing.Rectangle structure that represents the new clip region.</param>
		// Token: 0x0600E2D2 RID: 58066 RVA: 0x00324875 File Offset: 0x00322A75
		public void SetClip(Rectangle rect)
		{
			this.chartGraphicsGraphics.SetClip(rect);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the rectangle
		///     specified by a System.Drawing.RectangleF structure.
		/// </summary>
		/// <param name="rect">System.Drawing.RectangleF structure that represents the new clip region.</param>
		// Token: 0x0600E2D3 RID: 58067 RVA: 0x00324883 File Offset: 0x00322A83
		public void SetClip(RectangleF rect)
		{
			this.chartGraphicsGraphics.SetClip(rect);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the result of
		///     the specified combining operation of the current clip region and the System.Drawing.Graphics.Clip
		///     property of the specified System.Drawing.Graphics.
		/// </summary>
		/// <param name="g">System.Drawing.Graphics that specifies the clip region to combine.</param>
		/// <param name="combineMode">Member of the System.Drawing.Drawing2D.CombineMode enumeration that specifies
		///     the combining operation to use.</param>
		// Token: 0x0600E2D4 RID: 58068 RVA: 0x00324891 File Offset: 0x00322A91
		public void SetClip(Graphics g, CombineMode combineMode)
		{
			this.chartGraphicsGraphics.SetClip(g, combineMode);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the result of
		///     the specified operation combining the current clip region and the specified
		///     System.Drawing.Drawing2D.GraphicsPath.
		/// </summary>
		/// <param name="path">System.Drawing.Drawing2D.GraphicsPath to combine.</param>
		/// <param name="combineMode">Member of the System.Drawing.Drawing2D.CombineMode enumeration that specifies
		///     the combining operation to use.</param>
		// Token: 0x0600E2D5 RID: 58069 RVA: 0x003248A0 File Offset: 0x00322AA0
		public void SetClip(GraphicsPath path, CombineMode combineMode)
		{
			this.chartGraphicsGraphics.SetClip(path, combineMode);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the result of
		///     the specified operation combining the current clip region and the rectangle
		///     specified by a System.Drawing.Rectangle structure.
		/// </summary>
		/// <param name="rect">System.Drawing.Rectangle structure to combine.</param>
		/// <param name="combineMode">Member of the System.Drawing.Drawing2D.CombineMode enumeration that specifies
		///     the combining operation to use.</param>
		// Token: 0x0600E2D6 RID: 58070 RVA: 0x003248AF File Offset: 0x00322AAF
		public void SetClip(Rectangle rect, CombineMode combineMode)
		{
			this.chartGraphicsGraphics.SetClip(rect, combineMode);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the result of
		///     the specified operation combining the current clip region and the rectangle
		///     specified by a System.Drawing.RectangleF structure.
		/// </summary>
		/// <param name="rect">System.Drawing.RectangleF structure to combine.</param>
		/// <param name="combineMode">Member of the System.Drawing.Drawing2D.CombineMode enumeration that specifies
		///     the combining operation to use.</param>
		// Token: 0x0600E2D7 RID: 58071 RVA: 0x003248BE File Offset: 0x00322ABE
		public void SetClip(RectangleF rect, CombineMode combineMode)
		{
			this.chartGraphicsGraphics.SetClip(rect, combineMode);
		}

		/// <summary>
		/// Sets the clipping region of this System.Drawing.Graphics to the result of
		///     the specified operation combining the current clip region and the specified
		///     System.Drawing.Region.
		/// </summary>
		/// <param name="region">System.Drawing.Region to combine.</param>
		/// <param name="combineMode">Member from the System.Drawing.Drawing2D.CombineMode enumeration that specifies
		///    the combining operation to use.</param>
		// Token: 0x0600E2D8 RID: 58072 RVA: 0x003248CD File Offset: 0x00322ACD
		public void SetClip(Region region, CombineMode combineMode)
		{
			this.chartGraphicsGraphics.SetClip(region, combineMode);
		}

		/// <summary>
		/// Transforms an array of points from one coordinate space to another using
		///     the current world and page transformations of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="destSpace">Member of the System.Drawing.Drawing2D.CoordinateSpace enumeration that specifies
		///     the destination coordinate space.</param>
		/// <param name="srcSpace">Member of the System.Drawing.Drawing2D.CoordinateSpace enumeration that specifies
		///     the source coordinate space.</param>
		/// <param name="pts">Array of System.Drawing.Point structures that represents the points to transformation.</param>
		// Token: 0x0600E2D9 RID: 58073 RVA: 0x003248DC File Offset: 0x00322ADC
		public void TransformPoints(CoordinateSpace destSpace, CoordinateSpace srcSpace, Point[] pts)
		{
			this.chartGraphicsGraphics.TransformPoints(destSpace, srcSpace, pts);
		}

		/// <summary>
		/// Transforms an array of points from one coordinate space to another using
		///     the current world and page transformations of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="destSpace">Member of the System.Drawing.Drawing2D.CoordinateSpace enumeration that specifies
		///     the destination coordinate space.</param>
		/// <param name="srcSpace">Member of the System.Drawing.Drawing2D.CoordinateSpace enumeration that specifies
		///     the source coordinate space.</param>
		/// <param name="pts">Array of System.Drawing.PointF structures that represent the points to transform.</param>
		// Token: 0x0600E2DA RID: 58074 RVA: 0x003248EC File Offset: 0x00322AEC
		public void TransformPoints(CoordinateSpace destSpace, CoordinateSpace srcSpace, PointF[] pts)
		{
			this.chartGraphicsGraphics.TransformPoints(destSpace, srcSpace, pts);
		}

		/// <summary>
		///     Translates the clipping region of this System.Drawing.Graphics by specified
		///     amounts in the horizontal and vertical directions.
		/// </summary>
		/// <param name="dx">The x-coordinate of the translation.</param>
		/// <param name="dy">The y-coordinate of the translation.</param>
		// Token: 0x0600E2DB RID: 58075 RVA: 0x003248FC File Offset: 0x00322AFC
		public void TranslateClip(float dx, float dy)
		{
			this.chartGraphicsGraphics.TranslateClip(dx, dy);
		}

		/// <summary>
		///     Translates the clipping region of this System.Drawing.Graphics by specified
		///     amounts in the horizontal and vertical directions.
		/// </summary>
		/// <param name="dx">The x-coordinate of the translation.</param>
		/// <param name="dy">The y-coordinate of the translation. </param>
		// Token: 0x0600E2DC RID: 58076 RVA: 0x0032490B File Offset: 0x00322B0B
		public void TranslateClip(int dx, int dy)
		{
			this.chartGraphicsGraphics.TranslateClip(dx, dy);
		}

		/// <summary>
		///     Changes the origin of the coordinate system by prepending the specified translation
		///     to the transformation matrix of this System.Drawing.Graphics.
		/// </summary>
		/// <param name="dx">The x-coordinate of the translation.</param>
		/// <param name="dy">The y-coordinate of the translation.</param>
		// Token: 0x0600E2DD RID: 58077 RVA: 0x0032491A File Offset: 0x00322B1A
		public void TranslateTransform(float dx, float dy)
		{
			this.chartGraphicsGraphics.TranslateTransform(dx, dy);
		}

		/// <summary>
		///     Changes the origin of the coordinate system by applying the specified translation
		///     to the transformation matrix of this System.Drawing.Graphics in the specified
		///     order.
		/// </summary>
		/// <param name="dx">The x-coordinate of the translation.</param>
		/// <param name="dy">The y-coordinate of the translation.</param>
		/// <param name="order">Member of the System.Drawing.Drawing2D.MatrixOrder enumeration that specifies
		///     whether the translation is pretended or appended to the transformation matrix.</param>
		// Token: 0x0600E2DE RID: 58078 RVA: 0x00324929 File Offset: 0x00322B29
		public void TranslateTransform(float dx, float dy, MatrixOrder order)
		{
			this.chartGraphicsGraphics.TranslateTransform(dx, dy, order);
		}

		/// <summary>
		/// Base System.Drawing.Graphics object
		/// </summary>
		// Token: 0x04004173 RID: 16755
		private Graphics chartGraphicsGraphics;

		/// <summary>
		/// Fixed displacement for X coordinate
		/// </summary>
		// Token: 0x04004174 RID: 16756
		private float translateTransformDefaultX;

		/// <summary>
		/// Fixed displacement for Y coordinate
		/// </summary>
		// Token: 0x04004175 RID: 16757
		private float translateTransformDefaultY;

		/// <summary>
		/// Default translate transform order
		/// </summary>
		// Token: 0x04004176 RID: 16758
		private MatrixOrder translateTransformDefaultOrder;
	}
}
