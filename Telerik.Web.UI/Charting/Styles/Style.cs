using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Web.UI;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Base style class
	/// </summary>
	// Token: 0x02001798 RID: 6040
	[PersistChildren(false)]
	[ParseChildren(true)]
	public abstract class Style : StateManagedObject, ICloneable
	{
		/// <summary>
		/// Specifies the border style
		/// </summary>
		// Token: 0x17004745 RID: 18245
		// (get) Token: 0x0600EB57 RID: 60247 RVA: 0x003596C0 File Offset: 0x003578C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SkinnableProperty]
		[Browsable(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[NotifyParentProperty(true)]
		public virtual StyleBorder Border
		{
			get
			{
				return this.styleBorder;
			}
		}

		/// <summary>
		/// Specifies the shadow settings
		/// </summary>
		// Token: 0x17004746 RID: 18246
		// (get) Token: 0x0600EB58 RID: 60248 RVA: 0x003596C8 File Offset: 0x003578C8
		[NotifyParentProperty(true)]
		[Browsable(true)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[SkinnableProperty]
		public virtual ShadowStyle Shadow
		{
			get
			{
				return this.styleShadow;
			}
		}

		/// <summary>
		/// Specifies visibility
		/// </summary>
		// Token: 0x17004747 RID: 18247
		// (get) Token: 0x0600EB59 RID: 60249 RVA: 0x003596D0 File Offset: 0x003578D0
		// (set) Token: 0x0600EB5A RID: 60250 RVA: 0x003596F1 File Offset: 0x003578F1
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(true)]
		[NotifyParentProperty(true)]
		[DefaultValue(true)]
		public virtual bool Visible
		{
			get
			{
				return (bool)(base.ViewState["Visible"] ?? true);
			}
			set
			{
				base.ViewState["Visible"] = value;
			}
		}

		/// <summary>
		/// Gets property value by name
		/// </summary>
		/// <param name="name">Name of property</param>
		/// <returns>Value of property</returns>
		// Token: 0x17004748 RID: 18248
		internal virtual object this[StyleProperties name]
		{
			get
			{
				switch (name)
				{
				case StyleProperties.Visible:
					return this.Visible;
				case StyleProperties.Border:
					return this.styleBorder;
				case StyleProperties.Shadow:
					return this.styleShadow;
				default:
					return null;
				}
			}
		}

		/// <summary>
		/// Specifies chart style related to
		/// </summary>
		// Token: 0x17004749 RID: 18249
		// (get) Token: 0x0600EB5C RID: 60252 RVA: 0x0035974C File Offset: 0x0035794C
		// (set) Token: 0x0600EB5D RID: 60253 RVA: 0x00359754 File Offset: 0x00357954
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		internal Chart Chart
		{
			get
			{
				return this.styleChart;
			}
			set
			{
				this.styleChart = value;
			}
		}

		/// <summary>
		/// Creates new instance of Style class.
		/// </summary>
		/// <param name="containerObject">Container object element</param>
		// Token: 0x0600EB5E RID: 60254 RVA: 0x0035975D File Offset: 0x0035795D
		public Style(object containerObject)
			: this()
		{
			this.styleContainerObject = containerObject;
			this.styleBorder = new StyleBorder(containerObject);
		}

		/// <summary>
		/// Creates new instance of Style class.
		/// </summary>
		// Token: 0x0600EB5F RID: 60255 RVA: 0x00359778 File Offset: 0x00357978
		public Style()
			: this(null)
		{
		}

		/// <summary>
		/// Creates new instance of Style class.
		/// </summary>
		/// <param name="border">Style border</param>
		// Token: 0x0600EB60 RID: 60256 RVA: 0x00359781 File Offset: 0x00357981
		public Style(StyleBorder border)
		{
			this.styleBorder = border ?? new StyleBorder();
			this.styleShadow = new ShadowStyle();
		}

		/// <summary>
		/// Creates new instance of Style class.
		/// </summary>
		/// <param name="border">Style border</param>
		/// <param name="visible">Visibility</param>
		// Token: 0x0600EB61 RID: 60257 RVA: 0x003597A4 File Offset: 0x003579A4
		public Style(StyleBorder border, bool visible)
			: this(border, visible, null)
		{
		}

		/// <summary>
		/// Creates new instance of Style class.
		/// </summary>
		/// <param name="border">Style border</param>
		/// <param name="visible">Visibility</param>
		/// <param name="shadowStyle">Shadow style</param>
		// Token: 0x0600EB62 RID: 60258 RVA: 0x003597B0 File Offset: 0x003579B0
		[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
		public Style(StyleBorder border, bool visible, ShadowStyle shadowStyle)
		{
			this.styleBorder = border ?? new StyleBorder();
			this.styleShadow = shadowStyle ?? new ShadowStyle();
			if (!visible || base.ViewState["Visible"] != null)
			{
				this.Visible = visible;
			}
		}

		/// <summary>
		/// Gets element visibility
		/// </summary>
		/// <param name="element">Element visibility to check</param>
		/// <returns>Visibility of the specified element</returns>
		// Token: 0x0600EB63 RID: 60259 RVA: 0x00359800 File Offset: 0x00357A00
		internal static bool IsVisible(object element)
		{
			bool flag = true;
			IOrdering ordering = element as IOrdering;
			if (ordering != null)
			{
				ChartAxis chartAxis = ordering as ChartAxis;
				if (chartAxis != null)
				{
					flag = chartAxis.IsVisible();
				}
				else
				{
					flag = (bool)Style.GetStyleProperty(ordering, StyleProperties.Visible);
					if (flag)
					{
						ExtendedLabel extendedLabel = ordering as ExtendedLabel;
						if (extendedLabel != null)
						{
							flag = extendedLabel.IsVisible();
						}
						else
						{
							ChartBaseLabel chartBaseLabel = ordering as ChartBaseLabel;
							if (chartBaseLabel != null)
							{
								flag = chartBaseLabel.IsVisible();
							}
						}
					}
				}
			}
			else if (element.GetType() == typeof(Chart))
			{
				flag = ((Chart)element).Appearance.Visible;
			}
			return flag;
		}

		/// <summary>
		/// Reset settings to default
		/// </summary>
		// Token: 0x0600EB64 RID: 60260 RVA: 0x0035988E File Offset: 0x00357A8E
		internal virtual void Reset()
		{
			this.styleBorder = new StyleBorder();
			this.styleShadow = new ShadowStyle();
			base.ViewState.Remove("Visible");
		}

		/// <summary>
		/// Set pixels value to width and height properties of element
		/// </summary>
		/// <param name="elem">Element to calculate pixel values</param>
		/// <param name="container">Container of element</param>
		// Token: 0x0600EB65 RID: 60261 RVA: 0x003598B8 File Offset: 0x00357AB8
		internal static void SetPixelValues(IOrdering elem, IContainer container)
		{
			if (elem != null && container != null)
			{
				Dimensions dimensions = (Dimensions)Style.GetStyleProperty(container, StyleProperties.Dimensions);
				if (dimensions != null)
				{
					Dimensions dimensions2 = (Dimensions)Style.GetStyleProperty(elem, StyleProperties.Dimensions);
					if (dimensions2 != null)
					{
						float pixelValue = dimensions.Width.PixelValue;
						float pixelValue2 = dimensions.Height.PixelValue;
						Style.SetPixelValues(dimensions2, pixelValue, pixelValue2);
					}
				}
			}
		}

		/// <summary>
		/// Set pixels value to width and height properties of element
		/// </summary>
		/// <param name="elem">Element to calculate pixel values</param>
		/// <param name="contWidth">Container's width</param>
		/// <param name="contHeight">Container's height</param>
		// Token: 0x0600EB66 RID: 60262 RVA: 0x0035990C File Offset: 0x00357B0C
		internal static void SetPixelValues(IOrdering elem, float contWidth, float contHeight)
		{
			if (elem != null)
			{
				Dimensions dimensions = (Dimensions)Style.GetStyleProperty(elem, StyleProperties.Dimensions);
				Style.SetPixelValues(dimensions, contWidth, contHeight);
			}
		}

		/// <summary>
		///  Set pixels value to width and height properties of element's dimensions
		/// </summary>
		/// <param name="objDims">Element's dimensions</param>
		/// <param name="contWidth">Container's width</param>
		/// <param name="contHeight">Container's height</param>
		// Token: 0x0600EB67 RID: 60263 RVA: 0x00359934 File Offset: 0x00357B34
		private static void SetPixelValues(Dimensions objDims, float contWidth, float contHeight)
		{
			if (objDims != null)
			{
				objDims.Width.CalculatePixelValue(contWidth);
				objDims.Height.CalculatePixelValue(contHeight);
				objDims.Margins.Left.CalculatePixelValue(contWidth);
				objDims.Margins.Top.CalculatePixelValue(contHeight);
				objDims.Margins.Right.CalculatePixelValue(contWidth);
				objDims.Margins.Bottom.CalculatePixelValue(contHeight);
			}
		}

		/// <summary>
		/// Calculate bounds of element depend on its rotation and previous dimensions
		/// </summary>
		/// <param name="dimensions">Dimensions of element</param>
		/// <param name="rotation">Rotation angle</param>
		/// <returns></returns>
		// Token: 0x0600EB68 RID: 60264 RVA: 0x003599A0 File Offset: 0x00357BA0
		internal static RectangleF GetRealBounds(Dimensions dimensions, float? rotation)
		{
			RectangleF rectangleF = RectangleF.Empty;
			if (dimensions != null)
			{
				rectangleF = new RectangleF(0f, 0f, dimensions.Width.PixelValue, dimensions.Height.PixelValue);
				if (rotation != null)
				{
					float num = rotation.Value;
					if (num % 360f != 0f)
					{
						using (GraphicsPath graphicsPath = new GraphicsPath())
						{
							graphicsPath.AddRectangle(rectangleF);
							Matrix matrix = new Matrix();
							matrix.Rotate(num);
							graphicsPath.Transform(matrix);
							rectangleF = graphicsPath.GetBounds();
						}
					}
				}
			}
			return rectangleF;
		}

		/// <summary>
		/// Clone this object
		/// </summary>
		/// <returns>Cloned object</returns>
		// Token: 0x0600EB69 RID: 60265 RVA: 0x00359A44 File Offset: 0x00357C44
		public virtual object Clone()
		{
			Style style = (Style)base.MemberwiseClone();
			style.ViewState = base.CloneState();
			style.styleBorder = (StyleBorder)this.styleBorder.Clone();
			style.styleShadow = (ShadowStyle)this.styleShadow.Clone();
			style.styleContainerObject = null;
			return style;
		}

		/// <summary>
		/// Gets property value of element by name 
		/// </summary>
		/// <param name="element">Element to get property</param>
		/// <param name="propertyName">Property name</param>
		/// <returns>Property value of specified element</returns>
		// Token: 0x0600EB6A RID: 60266 RVA: 0x00359AA0 File Offset: 0x00357CA0
		internal static object GetStyleProperty(object element, StyleProperties propertyName)
		{
			ChartLabel chartLabel = element as ChartLabel;
			if (chartLabel != null)
			{
				return chartLabel.Appearance[propertyName];
			}
			TextBlock textBlock = element as TextBlock;
			if (textBlock != null)
			{
				return textBlock.Appearance[propertyName];
			}
			ChartMarker chartMarker = element as ChartMarker;
			if (chartMarker != null)
			{
				return chartMarker.Appearance[propertyName];
			}
			SeriesItemLabel seriesItemLabel = element as SeriesItemLabel;
			if (seriesItemLabel != null)
			{
				return seriesItemLabel.Appearance[propertyName];
			}
			ExtendedLabel extendedLabel = element as ExtendedLabel;
			if (extendedLabel != null)
			{
				ChartLegend chartLegend = extendedLabel as ChartLegend;
				if (chartLegend != null)
				{
					return chartLegend.Appearance[propertyName];
				}
				return extendedLabel.Appearance[propertyName];
			}
			else
			{
				Chart chart = element as Chart;
				if (chart != null)
				{
					return chart.Appearance[propertyName];
				}
				ChartAxis chartAxis = element as ChartAxis;
				if (chartAxis != null)
				{
					return chartAxis.Appearance[propertyName];
				}
				ChartPlotArea chartPlotArea = element as ChartPlotArea;
				if (chartPlotArea != null)
				{
					return chartPlotArea.Appearance[propertyName];
				}
				ChartMarkedZone chartMarkedZone = element as ChartMarkedZone;
				if (chartMarkedZone != null)
				{
					return chartMarkedZone.Appearance[propertyName];
				}
				ChartDataTable chartDataTable = element as ChartDataTable;
				if (chartDataTable != null)
				{
					return chartDataTable.Appearance[propertyName];
				}
				return null;
			}
		}

		/// <summary>
		/// Releases unmanaged and - optionally - managed resources
		/// </summary>
		/// <param name="disposing"><c>true</c> to release both managed and unmanaged resources; <c>false</c> to release only unmanaged resources.</param>
		// Token: 0x0600EB6B RID: 60267 RVA: 0x00359BC1 File Offset: 0x00357DC1
		protected override void Dispose(bool disposing)
		{
			if (this.styleBorder != null)
			{
				this.styleBorder.Dispose();
				this.styleBorder = null;
			}
			if (this.styleShadow != null)
			{
				this.styleShadow.Dispose();
				this.styleShadow = null;
			}
			base.Dispose(disposing);
		}

		/// <summary>
		/// Track ViewState
		/// </summary>
		// Token: 0x0600EB6C RID: 60268 RVA: 0x00359BFE File Offset: 0x00357DFE
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IChartingStateManager)this.styleBorder).TrackViewState();
			((IChartingStateManager)this.styleShadow).TrackViewState();
		}

		/// <summary>
		/// Load data from ViewState
		/// </summary>
		/// <param name="savedState">ViewState to load data</param>
		// Token: 0x0600EB6D RID: 60269 RVA: 0x00359C1C File Offset: 0x00357E1C
		protected override void LoadViewState(object savedState)
		{
			object[] array = (object[])savedState;
			if (array != null)
			{
				base.LoadViewState(array[0]);
				((IChartingStateManager)this.styleBorder).LoadViewState(array[1]);
				((IChartingStateManager)this.styleShadow).LoadViewState(array[2]);
			}
		}

		/// <summary>
		/// Save data to ViewState
		/// </summary>
		/// <returns>Saved data</returns>
		// Token: 0x0600EB6E RID: 60270 RVA: 0x00359C58 File Offset: 0x00357E58
		protected override object SaveViewState()
		{
			return new ArrayList
			{
				base.SaveViewState(),
				((IChartingStateManager)this.styleBorder).SaveViewState(),
				((IChartingStateManager)this.styleShadow).SaveViewState()
			}.ToArray();
		}

		/// <summary>
		/// Specifies the shadowStyle property
		/// </summary>
		// Token: 0x04004413 RID: 17427
		internal ShadowStyle styleShadow;

		/// <summary>
		/// Specifies the border for style
		/// </summary>
		// Token: 0x04004414 RID: 17428
		internal StyleBorder styleBorder;

		/// <summary>
		/// Style container object
		/// </summary>
		// Token: 0x04004415 RID: 17429
		internal object styleContainerObject;

		/// <summary>
		/// Chart style related to
		/// </summary>
		// Token: 0x04004416 RID: 17430
		internal Chart styleChart;
	}
}
