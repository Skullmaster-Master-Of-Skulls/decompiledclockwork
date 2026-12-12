using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Web.UI;
using Telerik.Charting.Styles;

namespace Telerik.Charting
{
	/// <summary>Represents a chart Y Axis.</summary>
	// Token: 0x0200172C RID: 5932
	public class ChartYAxis : ChartAxis
	{
		/// <summary>
		/// Tracks view state changes
		/// </summary>
		// Token: 0x0600E6BC RID: 59068 RVA: 0x00337246 File Offset: 0x00335446
		protected override void TrackViewState()
		{
			base.TrackViewState();
			((IChartingStateManager)this.chartYAxisScaleBreak).TrackViewState();
		}

		/// <summary>
		/// Loads Y axis settings from view state
		/// </summary>
		/// <param name="savedState">View state</param>
		// Token: 0x0600E6BD RID: 59069 RVA: 0x0033725C File Offset: 0x0033545C
		protected override void LoadViewState(object savedState)
		{
			object[] array = (object[])savedState;
			if (array != null)
			{
				base.LoadViewState(array[0]);
				((IChartingStateManager)this.chartYAxisScaleBreak).LoadViewState(array[1]);
			}
		}

		/// <summary>
		/// Saves axis settings to a state bag
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600E6BE RID: 59070 RVA: 0x0033728C File Offset: 0x0033548C
		protected override object SaveViewState()
		{
			return new ArrayList
			{
				base.SaveViewState(),
				((IChartingStateManager)this.chartYAxisScaleBreak).SaveViewState()
			}.ToArray();
		}

		/// <summary>
		/// Use Logarithmic scale or not.
		/// </summary>
		// Token: 0x1700463D RID: 17981
		// (get) Token: 0x0600E6BF RID: 59071 RVA: 0x003372C4 File Offset: 0x003354C4
		// (set) Token: 0x0600E6C0 RID: 59072 RVA: 0x003372E5 File Offset: 0x003354E5
		[NotifyParentProperty(true)]
		[DefaultValue(false)]
		[Browsable(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public bool IsLogarithmic
		{
			get
			{
				return (bool)(base.ViewState["IsLogarithmic"] ?? false);
			}
			set
			{
				base.ViewState["IsLogarithmic"] = value;
			}
		}

		/// <summary>
		/// Specifies the min value of the axis range.
		/// </summary>
		// Token: 0x1700463E RID: 17982
		// (get) Token: 0x0600E6C1 RID: 59073 RVA: 0x003372FD File Offset: 0x003354FD
		// (set) Token: 0x0600E6C2 RID: 59074 RVA: 0x00337326 File Offset: 0x00335526
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(0.0)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Category("Range")]
		[Description("Specifies the minimal value of the axis.")]
		[Browsable(true)]
		[NotifyParentProperty(true)]
		public override double MinValue
		{
			get
			{
				return (double)(base.ViewState["MinValue"] ?? 0.0);
			}
			set
			{
				if (!base.AutoScale && !this.IsLogarithmic)
				{
					this.chartAxisItems.Clear();
				}
				base.ViewState["MinValue"] = value;
			}
		}

		/// <summary>
		/// Specifies the max value of the axis range.
		/// </summary>
		// Token: 0x1700463F RID: 17983
		// (get) Token: 0x0600E6C3 RID: 59075 RVA: 0x00337359 File Offset: 0x00335559
		// (set) Token: 0x0600E6C4 RID: 59076 RVA: 0x00337382 File Offset: 0x00335582
		[DefaultValue(7.0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[PersistenceMode(PersistenceMode.Attribute)]
		[Description("Specifies the maximal value of the axis.")]
		[Category("Range")]
		[NotifyParentProperty(true)]
		[Browsable(true)]
		public override double MaxValue
		{
			get
			{
				return (double)(base.ViewState["MaxValue"] ?? 7.0);
			}
			set
			{
				if (!base.AutoScale && !this.IsLogarithmic)
				{
					this.chartAxisItems.Clear();
				}
				base.ViewState["MaxValue"] = value;
			}
		}

		/// <summary>
		/// Specifies the step at which axis values are calculated
		/// </summary>
		// Token: 0x17004640 RID: 17984
		// (get) Token: 0x0600E6C5 RID: 59077 RVA: 0x003373B5 File Offset: 0x003355B5
		// (set) Token: 0x0600E6C6 RID: 59078 RVA: 0x003373DE File Offset: 0x003355DE
		[PersistenceMode(PersistenceMode.Attribute)]
		[Browsable(true)]
		[NotifyParentProperty(true)]
		[DefaultValue(1.0)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[Category("Range")]
		[Description("Specifies the step at which axis values are calculated.")]
		public override double Step
		{
			get
			{
				return (double)(base.ViewState["Step"] ?? 1.0);
			}
			set
			{
				if (!base.AutoScale && !this.IsLogarithmic)
				{
					this.chartAxisItems.Clear();
				}
				base.ViewState["Step"] = value;
			}
		}

		/// <summary>
		/// Logarithm base.
		/// <remarks>Min possible value is 2</remarks>
		/// </summary>
		// Token: 0x17004641 RID: 17985
		// (get) Token: 0x0600E6C7 RID: 59079 RVA: 0x00337411 File Offset: 0x00335611
		// (set) Token: 0x0600E6C8 RID: 59080 RVA: 0x0033743C File Offset: 0x0033563C
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(10.0)]
		[Browsable(true)]
		public double LogarithmBase
		{
			get
			{
				return (double)(base.ViewState["LogarithmBase"] ?? 10.0);
			}
			set
			{
				if (value < 2.0)
				{
					base.ViewState["LogarithmBase"] = 2.0;
					return;
				}
				base.ViewState["LogarithmBase"] = value;
			}
		}

		/// <summary>
		/// Segments collection
		/// </summary>
		// Token: 0x17004642 RID: 17986
		// (get) Token: 0x0600E6C9 RID: 59081 RVA: 0x0033748A File Offset: 0x0033568A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public AxisSegmentCollection Segments
		{
			get
			{
				return this.chartYAxisScaleBreak.scaleBreakSegments;
			}
		}

		/// <summary>
		/// Scale breaks settings
		/// </summary>
		// Token: 0x17004643 RID: 17987
		// (get) Token: 0x0600E6CA RID: 59082 RVA: 0x00337497 File Offset: 0x00335697
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[SkinnableProperty]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[NotifyParentProperty(true)]
		[Browsable(true)]
		public ScaleBreak ScaleBreaks
		{
			get
			{
				return this.chartYAxisScaleBreak;
			}
		}

		/// <summary>
		/// Defines a type of YAxis
		/// </summary>
		// Token: 0x17004644 RID: 17988
		// (get) Token: 0x0600E6CB RID: 59083 RVA: 0x0033749F File Offset: 0x0033569F
		// (set) Token: 0x0600E6CC RID: 59084 RVA: 0x003374C0 File Offset: 0x003356C0
		[DefaultValue(ChartYAxisType.Primary)]
		[Browsable(false)]
		[NotifyParentProperty(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public ChartYAxisType YAxisType
		{
			get
			{
				return (ChartYAxisType)(base.ViewState["YAxisType"] ?? ChartYAxisType.Primary);
			}
			set
			{
				base.ViewState["YAxisType"] = value;
			}
		}

		/// <summary>
		/// Gets or sets the style of the Y axis.
		/// </summary>
		// Token: 0x17004645 RID: 17989
		// (get) Token: 0x0600E6CD RID: 59085 RVA: 0x003374D8 File Offset: 0x003356D8
		// (set) Token: 0x0600E6CE RID: 59086 RVA: 0x003374F9 File Offset: 0x003356F9
		[Browsable(true)]
		[DefaultValue(ChartYAxisMode.Normal)]
		[NotifyParentProperty(true)]
		public ChartYAxisMode AxisMode
		{
			get
			{
				return (ChartYAxisMode)(base.ViewState["AxisMode"] ?? ChartYAxisMode.Normal);
			}
			set
			{
				base.ViewState["AxisMode"] = value;
			}
		}

		/// <summary>
		/// Max axis item coordinate (X or Y). Farther value.
		/// </summary>
		// Token: 0x17004646 RID: 17990
		// (get) Token: 0x0600E6CF RID: 59087 RVA: 0x00337514 File Offset: 0x00335714
		internal override float ItemsBound
		{
			get
			{
				if (this.YAxisType == ChartYAxisType.Primary)
				{
					if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
					{
						return Math.Max(0f, base.StartPoint.X - (float)base.TicksLength - base.Items.GetWidth());
					}
					return Math.Max(0f, base.StartPoint.Y + (float)base.TicksLength + base.Items.GetHeight());
				}
				else
				{
					if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
					{
						return Math.Max(0f, base.StartPoint.X + (float)base.TicksLength + base.Items.GetWidth());
					}
					return Math.Max(0f, base.StartPoint.Y - (float)base.TicksLength - base.Items.GetHeight());
				}
			}
		}

		/// <summary>Creates a new instance of the ChartYAxis class.</summary>
		// Token: 0x0600E6D0 RID: 59088 RVA: 0x003375FC File Offset: 0x003357FC
		public ChartYAxis(ChartPlotArea parent, ChartYAxisType type)
			: base(parent)
		{
			this.YAxisType = type;
			this.chartAxisType = ((type == ChartYAxisType.Primary) ? ChartAxisType.YAxis : ChartAxisType.YAxis2);
			this.chartAxisAppearance = new StyleAxisY(this);
			this.chartYAxisScaleBreak = new ScaleBreak(this);
			this.chartAxisLabel = new AxisYLabel(this, base.Chart);
			this.chartAxisLabel.Appearance.RotationAngle = 270f;
			this.chartAxisLabel.Appearance.styleChart = (this.chartAxisLabel.Marker.Appearance.styleChart = base.Chart);
		}

		/// <summary>
		/// Points array for a major ticks and grid lines
		/// </summary>
		// Token: 0x17004647 RID: 17991
		// (get) Token: 0x0600E6D1 RID: 59089 RVA: 0x00337691 File Offset: 0x00335891
		// (set) Token: 0x0600E6D2 RID: 59090 RVA: 0x00337699 File Offset: 0x00335899
		internal PointF[] MajorPoints
		{
			get
			{
				return this.chartYAxisMajorPoints;
			}
			set
			{
				this.chartYAxisMajorPoints = value;
			}
		}

		/// <summary>
		/// Points array for a minor ticks and grid lines
		/// </summary>
		// Token: 0x17004648 RID: 17992
		// (get) Token: 0x0600E6D3 RID: 59091 RVA: 0x003376A2 File Offset: 0x003358A2
		// (set) Token: 0x0600E6D4 RID: 59092 RVA: 0x003376AA File Offset: 0x003358AA
		internal PointF[] MinorPoints
		{
			get
			{
				return this.chartYAxisMinorPoints;
			}
			set
			{
				this.chartYAxisMinorPoints = value;
			}
		}

		/// <summary>
		/// Calculates grid lines and ticks positions
		/// </summary>
		// Token: 0x0600E6D5 RID: 59093 RVA: 0x003376B4 File Offset: 0x003358B4
		internal override void CalculateGridsAndTicks()
		{
			if (this != null)
			{
				bool flag = base.IsVisible();
				bool flag2 = base.Appearance.MajorGridLines.ShouldRender(flag);
				bool flag3 = base.Appearance.MinorGridLines.ShouldRender(flag);
				if (!flag && !flag2 && !flag3)
				{
					return;
				}
				bool flag4 = this.YAxisType == ChartYAxisType.Primary;
				int count = base.Items.Count;
				if (count < 1)
				{
					return;
				}
				int num = base.Appearance.MajorTick.Length;
				int num2 = base.Appearance.MinorTick.Length;
				float num3;
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					num3 = base.StartPoint.X;
				}
				else
				{
					num3 = base.StartPoint.Y;
					num = -num;
					num2 = -num2;
				}
				this.MajorPoints = new PointF[count];
				this.MinorPoints = new PointF[(count - 1) * base.Appearance.MinorTick.MinorTickCount + count];
				float num8;
				float num9;
				float num11;
				float num13;
				if (this.ScaleBreaks.Enabled && this.Segments.Count >= 2)
				{
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					for (int i = this.Segments.Count - 1; i >= 0; i--)
					{
						int num7 = num6;
						AxisSegment axisSegment = this.Segments[i];
						if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
						{
							num8 = axisSegment.StartPoint.Y;
							num9 = axisSegment.EndPoint.Y;
						}
						else
						{
							num8 = axisSegment.StartPoint.X;
							num9 = axisSegment.EndPoint.X;
						}
						double num10 = Math.Abs(axisSegment.MaxValue - axisSegment.MinValue);
						int num12;
						if (axisSegment.Step < num10)
						{
							num11 = (float)((double)(num8 - num9) / (num10 / axisSegment.Step));
							num12 = (int)Math.Round(num10 / axisSegment.Step) + 1;
						}
						else
						{
							num11 = num8 - num9;
							num12 = 2;
						}
						if (axisSegment.axisSegmentPercent <= 15)
						{
							num11 = num8 - num9;
							num12 = 2;
						}
						num13 = num11 / (float)(base.Appearance.MinorTick.MinorTickCount + 1);
						for (int j = 0; j < num12; j++)
						{
							try
							{
								int num14 = 1;
								if ((num6 - num7) % base.LabelStep == 0 || base.Items[num6].Visible)
								{
									float num15 = (float)Math.Round((double)(num8 - num11 * (float)j));
									this.MajorPoints[num4] = new PointF(num3 + (float)(flag4 ? 0 : num), num15);
									PointF[] array = this.MajorPoints;
									if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Horizontal)
									{
										RenderEngine.ChangePlaces(ref array[num4]);
									}
									num4++;
								}
								else
								{
									num14 = 0;
								}
								if (base.Appearance.MinorTick.Visible && j < num12 - 1)
								{
									for (int k = num14; k <= base.Appearance.MinorTick.MinorTickCount; k++)
									{
										float num15 = (float)Math.Round((double)(num8 - num11 * (float)j - num13 * (float)k));
										this.MinorPoints[num5] = new PointF(num3 + (float)(flag4 ? 0 : num2), num15);
										PointF[] array = this.MinorPoints;
										if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Horizontal)
										{
											RenderEngine.ChangePlaces(ref array[num5]);
										}
										num5++;
									}
								}
								num6++;
							}
							catch
							{
							}
						}
					}
					return;
				}
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					num8 = base.StartPoint.Y;
					num9 = base.EndPoint.Y;
				}
				else
				{
					num8 = base.StartPoint.X;
					num9 = base.EndPoint.X;
				}
				if (count > 1)
				{
					num11 = (num8 - num9) / (float)(count - 1);
				}
				else
				{
					num11 = num8 - num9;
				}
				num13 = num11 / (float)(base.Appearance.MinorTick.MinorTickCount + 1);
				int num16 = 0;
				for (int l = 0; l < count; l++)
				{
					int num17 = 1;
					if (l % base.LabelStep == 0)
					{
						float num15 = (float)Math.Round((double)(num8 - num11 * (float)l));
						this.MajorPoints[l] = new PointF(num3 + (float)(flag4 ? 0 : num), num15);
						PointF[] array = this.MajorPoints;
						if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Horizontal)
						{
							RenderEngine.ChangePlaces(ref array[l]);
						}
					}
					else
					{
						num17 = 0;
					}
					if (l < count)
					{
						int num18 = ((l == count - 1) ? 0 : base.Appearance.MinorTick.MinorTickCount);
						for (int m = num17; m <= num18; m++)
						{
							float num15 = (float)Math.Round((double)(num8 - num11 * (float)l - num13 * (float)m));
							this.MinorPoints[num16] = new PointF(num3 + (float)(flag4 ? 0 : num2), num15);
							PointF[] array = this.MinorPoints;
							if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Horizontal)
							{
								RenderEngine.ChangePlaces(ref array[num16]);
							}
							num16++;
						}
					}
				}
			}
		}

		/// <summary>Initializes the axis with min and max values.</summary>
		// Token: 0x0600E6D6 RID: 59094 RVA: 0x00337C00 File Offset: 0x00335E00
		internal override void Initialize(double min, double max)
		{
			if (this.ScaleBreaks.Enabled && base.AutoScale && !this.IsLogarithmic)
			{
				this.CreateSegments();
			}
			else if (base.AutoScale)
			{
				this.Segments.Clear();
			}
			else
			{
				this.InitializeSegments();
			}
			if (this.IsLogarithmic)
			{
				double num = 0.0;
				double num2 = 1.0;
				if (!base.AutoScale)
				{
					num = ((this.MinValue > 0.0) ? this.MinValue : 0.0);
					num2 = ((this.Step != 0.0) ? Math.Abs(this.Step) : 1.0);
				}
				this.MinValue = (this.chartAxisMinAxisValue = num);
				this.chartAxisItems.Clear();
				double num3;
				do
				{
					num3 = Math.Pow(this.LogarithmBase, num);
					num += num2;
					ChartAxisItem chartAxisItem = new ChartAxisItem();
					chartAxisItem.Value = (decimal)num3;
					chartAxisItem.TextBlock.Text = base.FormatLabel(num3);
					chartAxisItem.Appearance.styleChart = (chartAxisItem.Marker.Appearance.styleChart = base.Chart);
					this.chartAxisItems.Add(chartAxisItem);
				}
				while ((!base.AutoScale && num - num2 < this.MaxValue) || num3 < max || base.Items.Count < 2);
				this.MaxValue = (this.chartAxisMaxAxisValue = num - num2);
				this.Step = num2;
			}
			else
			{
				base.Initialize(min, max);
			}
			this.DisableCachedValues();
		}

		/// <summary>
		/// Makes preparations for an axis segmentation in case of Scale Breaks enabled
		/// </summary>
		// Token: 0x0600E6D7 RID: 59095 RVA: 0x00337D98 File Offset: 0x00335F98
		private void InitializeSegments()
		{
			if (!this.ScaleBreaks.Enabled || this.Segments.Count <= 1)
			{
				return;
			}
			this.Segments.Sort();
			ChartSeriesCollection chartSeriesCollection = base.Parent.SeriesCollection(this.YAxisType);
			ChartSeriesCollection chartSeriesCollection2 = new ChartSeriesCollection(base.Chart);
			foreach (ChartSeries chartSeries in chartSeriesCollection)
			{
				ChartSeries chartSeries2 = chartSeries.CloneSeries();
				chartSeries2.PrepareSeriesByXValues();
				chartSeriesCollection2.Add(chartSeries2);
			}
			if (chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedBar) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedBar100) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedArea) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedArea100) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedSplineArea) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedSplineArea100) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.Pie) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.CandleStick) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedLine) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedSpline) > 0)
			{
				this.Segments.Clear();
				throw new ChartException("Series types StackedBar, StackedBar100, StackedArea, StackedArea100, StackedSplineArea, StackedSplineArea100, CandleStick and Pie do not support ScaleBreaks.");
			}
			ChartSeriesItemsCollection chartSeriesItemsCollection = new ChartSeriesItemsCollection();
			foreach (ChartSeries chartSeries3 in chartSeriesCollection2)
			{
				chartSeriesItemsCollection.AddRange(chartSeries3.Items);
			}
			chartSeriesItemsCollection.Sort();
			chartSeriesItemsCollection.Filter(base.VisibleValues);
			if (!this.Segments.IsHaveZero)
			{
				base.IsZeroBased = false;
			}
		}

		/// <summary>
		/// Creates axis segments when Scale breaks enabled
		/// </summary>
		// Token: 0x0600E6D8 RID: 59096 RVA: 0x00337F2C File Offset: 0x0033612C
		private void CreateSegments()
		{
			if (!base.IsVisible())
			{
				this.Segments.Clear();
				return;
			}
			if (!this.ScaleBreaks.Enabled)
			{
				this.Segments.Clear();
				return;
			}
			ChartSeriesCollection chartSeriesCollection = base.Parent.SeriesCollection(this.YAxisType);
			ChartSeriesCollection chartSeriesCollection2 = new ChartSeriesCollection(base.Chart);
			foreach (ChartSeries chartSeries in chartSeriesCollection)
			{
				ChartSeries chartSeries2 = chartSeries.CloneSeries();
				chartSeries2.PrepareSeriesByXValues();
				chartSeriesCollection2.Add(chartSeries2);
			}
			if (chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedBar) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedBar100) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedArea) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedArea100) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedSplineArea) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedSplineArea100) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.Pie) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.CandleStick) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedLine) > 0 || chartSeriesCollection2.GetSeriesCount(ChartSeriesType.StackedSpline) > 0)
			{
				this.Segments.Clear();
				return;
			}
			ChartSeriesItemsCollection chartSeriesItemsCollection = new ChartSeriesItemsCollection();
			foreach (ChartSeries chartSeries3 in chartSeriesCollection2)
			{
				chartSeriesItemsCollection.AddRange(chartSeries3.Items);
			}
			chartSeriesItemsCollection.Sort();
			chartSeriesItemsCollection.Filter(base.VisibleValues);
			if (chartSeriesItemsCollection.Count <= 1)
			{
				this.Segments.Clear();
				return;
			}
			double num = (double)(this.ScaleBreaks.ValueTolerance + 1) / 100.0;
			ChartSeriesItem chartSeriesItem = chartSeriesItemsCollection[0];
			double num2 = chartSeriesItem.YValue;
			int num3 = 1;
			AxisSegmentCollection axisSegmentCollection = new AxisSegmentCollection();
			int num4 = 1;
			while (num4 <= chartSeriesItemsCollection.Count && num4 >= -1)
			{
				ChartSeriesItem chartSeriesItem2;
				if ((num4 == -1 && num3 < 0) || (num4 == chartSeriesItemsCollection.Count && num3 > 0))
				{
					num = ((chartSeriesItem.YValue < 0.0) ? num : (1.0 - num));
					num += (double)((chartSeriesItem.YValue < 0.0) ? 1 : 0);
					chartSeriesItem2 = new ChartSeriesItem(chartSeriesItem.YValue * num);
				}
				else
				{
					chartSeriesItem2 = chartSeriesItemsCollection[num4];
					if (chartSeriesItem.YValue > 0.0 && chartSeriesItem2.YValue > 0.0 && num3 < 0)
					{
						break;
					}
				}
				if (chartSeriesItem.YValue < 0.0 && chartSeriesItem2.YValue < 0.0 && num3 > 0)
				{
					num3 = -1;
					chartSeriesItem = chartSeriesItemsCollection[chartSeriesItemsCollection.Count - 1];
					num2 = chartSeriesItem.YValue;
					num4 = chartSeriesItemsCollection.Count - 2;
					chartSeriesItem2 = chartSeriesItemsCollection[num4];
				}
				double num5 = Math.Abs(chartSeriesItem.YValue - chartSeriesItem2.YValue);
				double num6 = num5 * 100.0 / Math.Abs(chartSeriesItem.YValue);
				if (num6 >= (double)this.ScaleBreaks.ValueTolerance)
				{
					AxisSegment axisSegment = new AxisSegment();
					double num7 = Math.Max(num2, chartSeriesItem.YValue);
					double num8 = Math.Min(num2, chartSeriesItem.YValue);
					axisSegment.MaxValue = ((num7 >= 0.0) ? (num7 * 1.1) : (num7 * 0.8));
					axisSegment.MinValue = ((num8 >= 0.0) ? (num8 * 0.8) : (num8 * 1.1));
					axisSegment.axisSegmentItemsCount = chartSeriesItemsCollection.ItemsInRange(axisSegment.MinValue, axisSegment.MaxValue);
					axisSegment.SetRange(chartSeriesItemsCollection, true);
					ChartSeriesItem chartSeriesItem3 = new ChartSeriesItem();
					chartSeriesItem3.YValue = ((num3 > 0) ? axisSegment.MinValue : axisSegment.MaxValue);
					chartSeriesItem3 = ((num3 > 0) ? chartSeriesItemsCollection.GetItemWithMaxYValue(chartSeriesItem3) : chartSeriesItemsCollection.GetItemWithMinYValue(chartSeriesItem3));
					if (chartSeriesItem3 != null)
					{
						num2 = chartSeriesItem3.YValue;
					}
					else
					{
						num2 = (double.IsNaN(this.chartAxisMinAxisValue) ? 0.0 : this.chartAxisMinAxisValue);
					}
					axisSegment.axisSegmentVisibleValues = base.VisibleValues;
					axisSegmentCollection.CheckedAdd(axisSegment);
					if (axisSegmentCollection.Test(chartSeriesItemsCollection))
					{
						break;
					}
				}
				chartSeriesItem = chartSeriesItem2;
				if (chartSeriesItem2.YValue < 0.0 && num3 > 0 && num4 == chartSeriesItemsCollection.Count - 1)
				{
					num3 = -1;
					chartSeriesItem = chartSeriesItemsCollection[chartSeriesItemsCollection.Count - 1];
					num2 = chartSeriesItem.YValue;
					num4 = chartSeriesItemsCollection.Count - 2;
				}
				num4 += num3;
			}
			if (axisSegmentCollection.Count <= 1)
			{
				this.Segments.Clear();
				return;
			}
			axisSegmentCollection = ChartYAxis.OptimizeSegments(axisSegmentCollection, chartSeriesItemsCollection);
			while (axisSegmentCollection.Count > this.ScaleBreaks.MaxCount + 1)
			{
				SegmentsCombinePriority[] array = new SegmentsCombinePriority[axisSegmentCollection.Count - 1];
				for (int i = 0; i < axisSegmentCollection.Count - 1; i++)
				{
					array[i].priority = axisSegmentCollection[i].MinValue - axisSegmentCollection[i + 1].MaxValue;
					array[i].first = axisSegmentCollection[i];
					array[i].second = axisSegmentCollection[i + 1];
				}
				int num9 = 0;
				for (int j = 1; j < array.Length; j++)
				{
					if (!double.IsNaN(array[j].priority) && array[j].priority < array[num9].priority)
					{
						num9 = j;
					}
				}
				array[num9].priority = double.NaN;
				AxisSegment first = array[num9].first;
				AxisSegment second = array[num9].second;
				first.MaxValue = Math.Max(first.MaxValue, second.MaxValue);
				first.MinValue = Math.Min(first.MinValue, second.MinValue);
				first.axisSegmentItemsCount = chartSeriesItemsCollection.ItemsInRange(first.MinValue, first.MaxValue);
				first.SetRange(chartSeriesItemsCollection, true);
				axisSegmentCollection.Remove(second);
			}
			this.Segments.Clear();
			foreach (AxisSegment axisSegment2 in axisSegmentCollection)
			{
				if (this.Segments.Count < this.ScaleBreaks.MaxCount + 1)
				{
					this.Segments.CheckedAdd(axisSegment2);
				}
			}
			if (this.Segments.Count == 1)
			{
				this.Segments.Clear();
			}
			if (this.Segments.Count > 0)
			{
				if (!this.Segments.IsHaveZero)
				{
					double num10 = double.MaxValue;
					AxisSegment axisSegment3 = null;
					foreach (AxisSegment axisSegment4 in this.Segments)
					{
						double num11 = double.MaxValue;
						if (axisSegment4.MinValue > 0.0 && axisSegment4.MaxValue > 0.0)
						{
							num11 = axisSegment4.MinValue;
						}
						if (axisSegment4.MaxValue < 0.0 && axisSegment4.MinValue < 0.0)
						{
							num11 = -axisSegment4.MaxValue;
						}
						if (num11 < num10)
						{
							num10 = num11;
							axisSegment3 = axisSegment4;
						}
					}
					if (axisSegment3 != null)
					{
						if (axisSegment3.MinValue > 0.0 && axisSegment3.MaxValue > 0.0)
						{
							axisSegment3.MinValue = (this.Segments.IsHaveNegative ? (-num10) : 0.0);
						}
						if (axisSegment3.MaxValue < 0.0 && axisSegment3.MinValue < 0.0)
						{
							axisSegment3.MaxValue = (this.Segments.IsHavePositive ? num10 : 0.0);
						}
						axisSegment3.axisSegmentItemsCount = chartSeriesItemsCollection.ItemsInRange(axisSegment3.MinValue, axisSegment3.MaxValue);
						axisSegment3.SetRange(chartSeriesItemsCollection, axisSegment3.MinValue == 0.0);
					}
				}
				this.chartYAxisScaleBreak.scaleBreakSegments = ChartYAxis.OptimizeSegments(this.Segments, chartSeriesItemsCollection);
				if (this.Segments.Count <= 1)
				{
					this.Segments.Clear();
					return;
				}
				this.Segments.Sort();
			}
		}

		/// <summary>
		/// Replaces overlapped segments with one segment
		/// </summary>
		/// <param name="LocalSegments">Calculated segments</param>
		/// <param name="items">Series items</param>
		/// <returns>Optimized axis segments collection without overlapped segments</returns>
		// Token: 0x0600E6D9 RID: 59097 RVA: 0x003387F8 File Offset: 0x003369F8
		private static AxisSegmentCollection OptimizeSegments(AxisSegmentCollection LocalSegments, ChartSeriesItemsCollection items)
		{
			for (int i = 0; i < LocalSegments.Count; i++)
			{
				AxisSegment axisSegment = LocalSegments[i];
				for (int j = 0; j < LocalSegments.Count; j++)
				{
					AxisSegment axisSegment2 = LocalSegments[j];
					if (axisSegment2 != axisSegment && axisSegment.IsIntersection(axisSegment2))
					{
						axisSegment.MaxValue = Math.Max(axisSegment.MaxValue, axisSegment2.MaxValue);
						axisSegment.MinValue = Math.Min(axisSegment.MinValue, axisSegment2.MinValue);
						axisSegment.axisSegmentItemsCount = items.ItemsInRange(axisSegment.MinValue, axisSegment.MaxValue);
						axisSegment.SetRange(items, true);
						axisSegment2.MaxValue = 0.0;
						axisSegment2.MinValue = 0.0;
						axisSegment2.axisSegmentItemsCount = 0;
						i = 0;
					}
				}
			}
			AxisSegmentCollection axisSegmentCollection = new AxisSegmentCollection();
			foreach (AxisSegment axisSegment3 in LocalSegments)
			{
				if (axisSegment3.axisSegmentItemsCount != 0)
				{
					axisSegmentCollection.CheckedAdd(axisSegment3);
				}
			}
			axisSegmentCollection.Sort();
			return axisSegmentCollection;
		}

		/// <summary>
		/// Calculates segments positions
		/// </summary>
		// Token: 0x0600E6DA RID: 59098 RVA: 0x00338924 File Offset: 0x00336B24
		internal void CalculateSegmentsPosition()
		{
			if (this.Segments.Count <= 1 || !this.ScaleBreaks.Enabled)
			{
				return;
			}
			ChartSeriesCollection chartSeriesCollection = base.Parent.SeriesCollection(this.YAxisType);
			ChartSeriesItemsCollection chartSeriesItemsCollection = new ChartSeriesItemsCollection();
			foreach (ChartSeries chartSeries in chartSeriesCollection)
			{
				chartSeriesItemsCollection.AddRange(chartSeries.Items);
			}
			chartSeriesItemsCollection.Filter(base.VisibleValues);
			int num = (int)((base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical) ? base.Parent.Appearance.Dimensions.Height.PixelValue : base.Parent.Appearance.Dimensions.Width.PixelValue);
			num -= (this.Segments.Count - 1) * this.ScaleBreaks.Width;
			float num2 = ((base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical) ? base.StartPoint.Y : base.StartPoint.X);
			for (int i = this.Segments.Count - 1; i >= 0; i--)
			{
				AxisSegment axisSegment = this.Segments[i];
				double num3 = (double)chartSeriesItemsCollection.ItemsInRange(axisSegment.MinValue, axisSegment.MaxValue);
				double num4 = num3 / (double)chartSeriesItemsCollection.Count;
				axisSegment.axisSegmentPercent = (int)(num4 * 100.0);
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					float x = base.StartPoint.X;
					float num5 = num2;
					axisSegment.StartPoint = new PointF(x, num5);
					if (i == this.Segments.Count - 1)
					{
						axisSegment.StartPoint = base.StartPoint;
					}
					num2 -= (float)((double)num * num4);
					num5 = num2;
					axisSegment.EndPoint = new PointF(x, num5);
					num2 -= (float)this.ScaleBreaks.Width;
					if (i == 0)
					{
						axisSegment.EndPoint = base.EndPoint;
					}
					if (this.YAxisType == ChartYAxisType.Primary)
					{
						axisSegment.Rectangle = new RectangleF(axisSegment.EndPoint, new SizeF(base.Parent.Appearance.Dimensions.Width.PixelValue, Math.Abs(axisSegment.EndPoint.Y - axisSegment.StartPoint.Y)));
					}
					else
					{
						axisSegment.Rectangle = new RectangleF(new PointF(axisSegment.EndPoint.X - base.Parent.Appearance.Dimensions.Width.PixelValue, axisSegment.EndPoint.Y), new SizeF(base.Parent.Appearance.Dimensions.Width.PixelValue, Math.Abs(axisSegment.EndPoint.Y - axisSegment.StartPoint.Y)));
					}
				}
				else
				{
					float y = base.StartPoint.Y;
					float num6 = num2;
					axisSegment.StartPoint = new PointF(num6, y);
					if (i == this.Segments.Count - 1)
					{
						axisSegment.StartPoint = base.StartPoint;
					}
					num2 += (float)((double)num * num4);
					num6 = num2;
					axisSegment.EndPoint = new PointF(num6, y);
					num2 += (float)this.ScaleBreaks.Width;
					if (i == 0)
					{
						axisSegment.EndPoint = base.EndPoint;
					}
					if (this.YAxisType == ChartYAxisType.Primary)
					{
						axisSegment.Rectangle = new RectangleF(new PointF(axisSegment.StartPoint.X, axisSegment.StartPoint.Y - base.Parent.Appearance.Dimensions.Height.PixelValue), new SizeF(Math.Abs(axisSegment.EndPoint.X - axisSegment.StartPoint.X), base.Parent.Appearance.Dimensions.Height.PixelValue));
					}
					else
					{
						axisSegment.Rectangle = new RectangleF(axisSegment.StartPoint, new SizeF(Math.Abs(axisSegment.EndPoint.X - axisSegment.StartPoint.X), base.Parent.Appearance.Dimensions.Height.PixelValue));
					}
				}
			}
			base.Items.Clear();
			for (int j = this.Segments.Count - 1; j >= 0; j--)
			{
				this.Segments[j].GetAxisItems(this);
			}
		}

		/// <summary>
		/// Gets value coordinate at axis
		/// </summary>
		/// <param name="val">Value</param>
		/// <returns>Coordinate</returns>
		// Token: 0x0600E6DB RID: 59099 RVA: 0x00338DF4 File Offset: 0x00336FF4
		internal override float GetCoordinate(double val)
		{
			float num = this.PixelsPerValue;
			if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
			{
				num = -num;
			}
			if (this.IsLogarithmic)
			{
				val = Math.Log(val, this.LogarithmBase);
				val = ((val > 0.0) ? val : 0.0);
				return base.GetCoordinate(val, num, true);
			}
			if (!this.ScaleBreaks.Enabled || this.Segments.Count < 2)
			{
				return base.GetCoordinate(val, num, true);
			}
			AxisSegment axisSegment = this.Segments.Search(val, true);
			if (axisSegment != null)
			{
				float? num2;
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					num2 = axisSegment.GetY(val);
				}
				else
				{
					num2 = axisSegment.GetX(val);
				}
				if (num2 != null)
				{
					return num2.Value;
				}
			}
			return base.GetCoordinate(val, num, true);
		}

		/// <summary>
		/// Gets the coordinate of zero value
		/// </summary>
		/// <returns>Coordinate</returns>
		// Token: 0x0600E6DC RID: 59100 RVA: 0x00338EC4 File Offset: 0x003370C4
		internal override float GetZeroCoordinate()
		{
			if (float.IsNaN(this.zeroCoord))
			{
				if (this.Segments.Count > 1 && this.ScaleBreaks.Enabled)
				{
					this.zeroCoord = this.GetCoordinate(this.GetZeroValue());
				}
				else
				{
					this.zeroCoord = base.GetZeroCoordinate();
				}
				this.zeroCoord = (float)Math.Round((double)this.zeroCoord);
			}
			return this.zeroCoord;
		}

		/// <summary>
		/// Gets the start value coordinate
		/// </summary>
		/// <returns>Coordinate</returns>
		// Token: 0x0600E6DD RID: 59101 RVA: 0x00338F34 File Offset: 0x00337134
		protected internal override float GetAxisStartCoord()
		{
			if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
			{
				return this.PlotRect.Bottom;
			}
			return this.PlotRect.Left;
		}

		/// <summary>
		/// Gets the end value coordinate
		/// </summary>
		/// <returns>Coordinate</returns>
		// Token: 0x0600E6DE RID: 59102 RVA: 0x00338F6C File Offset: 0x0033716C
		protected internal override float GetAxisEndCoord()
		{
			if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
			{
				return this.PlotRect.Top;
			}
			return this.PlotRect.Right;
		}

		/// <summary>
		/// Return the base value of the axis.
		/// </summary>
		/// <returns>Axis zero value</returns>
		// Token: 0x0600E6DF RID: 59103 RVA: 0x00338FA4 File Offset: 0x003371A4
		internal override double GetZeroValue()
		{
			if (this.Segments.Count <= 1 || !this.ScaleBreaks.Enabled)
			{
				return base.GetZeroValue();
			}
			if (this.Segments.IsHaveZero)
			{
				return 0.0;
			}
			return this.Segments.NearZeroValue;
		}

		/// <summary>
		/// Gets the axis type: Y or Y2 axes
		/// </summary>
		// Token: 0x17004649 RID: 17993
		// (get) Token: 0x0600E6E0 RID: 59104 RVA: 0x00338FF5 File Offset: 0x003371F5
		internal override ChartAxisType AxisType
		{
			get
			{
				return this.chartAxisType;
			}
		}

		/// <summary>
		/// Gets axis image rectangle
		/// </summary>
		/// <param name="startPoint">Start point</param>
		/// <param name="endPoint">End point</param>
		/// <remarks>Used with client-zoom in ASP.NET Ajax chart</remarks>
		/// <returns>Rectangle</returns>
		// Token: 0x0600E6E1 RID: 59105 RVA: 0x00339000 File Offset: 0x00337200
		internal override RectangleF GetClientRectangle(PointF startPoint, PointF endPoint)
		{
			RectangleF rectangleF = default(RectangleF);
			float num = 0f;
			float num2 = 0f;
			if (base.Items.Count > 0)
			{
				num = this.GetFirstItemHalfDimension();
				num2 = this.GetLastItemHalfDimension();
			}
			if (this.YAxisType == ChartYAxisType.Primary)
			{
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					rectangleF.X = 0f;
					rectangleF.Y = endPoint.Y - num;
					rectangleF.Width = startPoint.X - rectangleF.X + base.Appearance.Width;
					rectangleF.Height = startPoint.Y - rectangleF.Y + num2;
				}
				else
				{
					rectangleF.X = startPoint.X - num;
					rectangleF.Y = startPoint.Y;
					rectangleF.Width = endPoint.X - rectangleF.X + num2;
					rectangleF.Height = (float)((int)Math.Round((double)base.Parent.Appearance.Dimensions.Margins.Bottom.PixelValue));
				}
			}
			else if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
			{
				rectangleF.X = endPoint.X;
				rectangleF.Y = endPoint.Y - num;
				rectangleF.Width = (float)((int)Math.Round((double)base.Parent.Appearance.Dimensions.Margins.Right.PixelValue));
				rectangleF.Height = startPoint.Y - rectangleF.Y + num2;
			}
			else
			{
				rectangleF.X = startPoint.X - num + base.Appearance.Width;
				rectangleF.Y = startPoint.Y - (float)((int)Math.Round((double)base.Parent.Appearance.Position.Y));
				rectangleF.Width = endPoint.X - rectangleF.X + num2;
				rectangleF.Height = endPoint.Y - rectangleF.Y + base.Appearance.Width;
			}
			return rectangleF;
		}

		/// <summary>
		/// Gets axis image rectangle
		/// </summary>
		/// <remarks>Used with client-zoom in ASP.NET Ajax chart</remarks>
		/// <returns>Rectangle</returns>
		// Token: 0x0600E6E2 RID: 59106 RVA: 0x00339212 File Offset: 0x00337412
		internal override RectangleF GetClientRectangle()
		{
			return this.GetClientRectangle(this.chartAxisPointStart, this.chartAxisPointEnd);
		}

		/// <summary>
		/// Gets the half of the first axis item's largest dimension
		/// </summary>
		/// <returns>Half of the largest dimension</returns>
		// Token: 0x0600E6E3 RID: 59107 RVA: 0x00339228 File Offset: 0x00337428
		internal override float GetFirstItemHalfDimension()
		{
			Unit unit = null;
			int count = base.Items.Count;
			if (count > 0)
			{
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					unit = base.Items[count - 1].Appearance.Dimensions.Height;
				}
				else
				{
					unit = base.Items[0].Appearance.Dimensions.Width;
				}
			}
			if (!(unit != null))
			{
				return 0f;
			}
			return (float)((int)Math.Round((double)(unit.PixelValue / 2f)));
		}

		/// <summary>
		/// Gets the half of the last axis item's largest dimension
		/// </summary>
		/// <returns>Half of the largest dimension</returns>
		// Token: 0x0600E6E4 RID: 59108 RVA: 0x003392B4 File Offset: 0x003374B4
		internal override float GetLastItemHalfDimension()
		{
			Unit unit = null;
			int count = base.Items.Count;
			if (count > 0)
			{
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					unit = base.Items[0].Appearance.Dimensions.Height;
				}
				else
				{
					unit = base.Items[count - 1].Appearance.Dimensions.Width;
				}
			}
			if (!(unit != null))
			{
				return 0f;
			}
			return (float)((int)Math.Round((double)(unit.PixelValue / 2f)));
		}

		/// <summary>
		/// Gets the larger value of axis items dimensions: height or width
		/// </summary>
		// Token: 0x0600E6E5 RID: 59109 RVA: 0x0033933F File Offset: 0x0033753F
		internal float GetMaxItemBound()
		{
			if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
			{
				return base.Items.GetWidth();
			}
			return base.Items.GetHeight();
		}

		/// <summary>
		/// Initialize axis items collection in dependency of series items collection values limits
		/// </summary>
		// Token: 0x0600E6E6 RID: 59110 RVA: 0x00339368 File Offset: 0x00337568
		internal override void InitializeItems()
		{
			if (!base.IsParentVisible)
			{
				return;
			}
			ChartSeriesCollection yusedSeriesCollection = base.Parent.SeriesCollection().GetYUsedSeriesCollection();
			ChartSeriesCollection clonedXUsedSeriesCollection = yusedSeriesCollection.GetFilteredSeriesByYAxis(this.YAxisType).GetClonedXUsedSeriesCollection();
			ChartValueLimits valueLimits = clonedXUsedSeriesCollection.GetValueLimits();
			this.Initialize(valueLimits.MinYValue, valueLimits.MaxYValue);
		}

		/// <summary>
		/// Calculates axis layout settings
		/// </summary>
		/// <param name="renderEngine">Render Engine reference</param>
		// Token: 0x0600E6E7 RID: 59111 RVA: 0x003393BC File Offset: 0x003375BC
		internal override void CalculateLayout(RenderEngine renderEngine)
		{
			if (!base.IsParentVisible)
			{
				return;
			}
			Position position = RenderEngine.LocalToGlobal(base.Parent);
			bool flag = base.IsVisible();
			if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
			{
				if (this.YAxisType == ChartYAxisType.Primary)
				{
					base.StartPoint = new PointF((float)Math.Round((double)position.X), (float)Math.Round((double)(base.Parent.Appearance.Dimensions.Height.PixelValue + position.Y)));
					base.EndPoint = new PointF(base.StartPoint.X, (float)Math.Round((double)position.Y));
				}
				else if (this.YAxisType == ChartYAxisType.Secondary)
				{
					base.StartPoint = new PointF((float)Math.Round((double)(base.Parent.Appearance.Dimensions.Width.PixelValue + position.X)), (float)Math.Round((double)(base.Parent.Appearance.Dimensions.Height.PixelValue + position.Y)));
					base.EndPoint = new PointF(base.StartPoint.X, (float)Math.Round((double)position.Y));
				}
			}
			else if (this.YAxisType == ChartYAxisType.Primary)
			{
				base.StartPoint = new PointF((float)Math.Round((double)position.X), (float)Math.Round((double)(base.Parent.Appearance.Dimensions.Height.PixelValue + position.Y)));
				base.EndPoint = new PointF((float)Math.Round((double)(base.Parent.Appearance.Dimensions.Width.PixelValue + position.X)), base.StartPoint.Y);
			}
			else if (this.YAxisType == ChartYAxisType.Secondary)
			{
				base.StartPoint = new PointF((float)Math.Round((double)position.X), (float)Math.Round((double)position.Y));
				base.EndPoint = new PointF((float)Math.Round((double)(base.Parent.Appearance.Dimensions.Width.PixelValue + position.X)), base.StartPoint.Y);
			}
			if (flag)
			{
				this.CalculateSegmentsPosition();
				this.CreateSegmentsRenderingRegions(renderEngine);
				this.CalculateAxisItemsLayout(renderEngine, renderEngine.getAxisItemBoundOnly, null);
				if (base.Parent.Chart.AutoLayoutWrapper)
				{
					this.CalculateAxisItemsLayout(renderEngine, renderEngine.getAxisItemBoundOnly, new float?(this.GetMaxItemBound()));
				}
			}
			if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Horizontal)
			{
				if (base.AxisLabel.Appearance.RotationAngle == 270f)
				{
					base.AxisLabel.Appearance.RotationAngle = 0f;
				}
			}
			else if (base.AxisLabel.Appearance.RotationAngle == 0f)
			{
				base.AxisLabel.Appearance.RotationAngle = 270f;
			}
			if (base.AxisLabel.Appearance.Visible && base.AxisLabel.IsVisible())
			{
				base.CalculateAxisLabel(renderEngine);
			}
		}

		/// <summary>
		/// Calculates axis items layout settings
		/// </summary>
		/// <param name="renderEngine">Render Engine reference</param>
		/// <param name="getItemBoundOnly">Should method calculate the ItemsBound value only</param>
		/// <param name="maxBound">Already calculated ItemsBound value</param>
		// Token: 0x0600E6E8 RID: 59112 RVA: 0x003396D8 File Offset: 0x003378D8
		private void CalculateAxisItemsLayout(RenderEngine renderEngine, bool getItemBoundOnly, float? maxBound)
		{
			float num;
			if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
			{
				num = base.StartPoint.X;
			}
			else
			{
				num = base.StartPoint.Y;
			}
			int count = base.Items.Count;
			if (count > 0)
			{
				ChartAxisItem chartAxisItem = new ChartAxisItem();
				int ticksLength = base.TicksLength;
				float num2 = 0f;
				if (maxBound == null)
				{
					if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
					{
						if (this.YAxisType == ChartYAxisType.Primary)
						{
							num2 += base.Parent.Appearance.Position.X - (float)ticksLength;
						}
						else
						{
							num2 += base.Chart.Appearance.Dimensions.Width.PixelValue - base.Parent.Appearance.Position.X - base.Parent.Appearance.Dimensions.Width.PixelValue + (float)ticksLength;
						}
					}
					else if (this.YAxisType == ChartYAxisType.Primary)
					{
						num2 += base.Chart.Appearance.Dimensions.Height.PixelValue - base.Parent.Appearance.Position.Y - base.Parent.Appearance.Dimensions.Height.PixelValue - (float)ticksLength;
						if (base.Parent.DataTable.IsVisible && base.Parent.DataTable.Appearance.RenderType == TableRenderType.PlotAreaRelative)
						{
							num2 -= base.Parent.DataTable.Appearance.Dimensions.Height.PixelValue + base.Parent.DataTable.Appearance.Dimensions.Margins.Top.PixelValue + base.Parent.DataTable.Appearance.Border.Width * (float)base.Parent.DataTable.SizesH.Length;
						}
					}
					else
					{
						num2 += base.Parent.Appearance.Position.Y - (float)ticksLength;
					}
				}
				else
				{
					num2 = maxBound.Value;
				}
				int num3 = 0;
				for (int i = 0; i < count; i++)
				{
					ChartAxisItem chartAxisItem2 = base.Items[i];
					if (num3 % base.LabelStep != 0 && chartAxisItem2.chartAxisItemType == ChartAxisItemType.Normal)
					{
						chartAxisItem2.Visible = false;
						num3++;
					}
					else
					{
						num3 = 1;
						if (this.CheckAxisItemVisibility(chartAxisItem2))
						{
							float coordinate = this.GetCoordinate((double)chartAxisItem2.Value);
							if (string.IsNullOrEmpty(chartAxisItem2.TextBlock.Text))
							{
								chartAxisItem2.TextBlock.Text = base.FormatLabel(Convert.ToDouble(chartAxisItem2.Value));
							}
							chartAxisItem2.Container = this.chartAxisParent.Chart;
							float rotationAngle = chartAxisItem2.Appearance.RotationAngle;
							if (chartAxisItem2.Appearance.RotationAngle == chartAxisItem.Appearance.RotationAngle)
							{
								float rotationAngle2 = base.Appearance.LabelAppearance.RotationAngle;
							}
							chartAxisItem2.Appearance.Position.Copy = chartAxisItem2.Appearance.Position;
							Dimensions dimensions;
							if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
							{
								dimensions = new Dimensions(num2, this.GetPixelStep(chartAxisItem2.Value));
								if (this.YAxisType == ChartYAxisType.Secondary && maxBound == null)
								{
									dimensions.Width.Value -= (float)(ticksLength * 2);
								}
							}
							else
							{
								dimensions = new Dimensions(this.GetPixelStep(chartAxisItem2.Value), num2);
							}
							if (chartAxisItem2.Appearance.Position.AlignedPosition == chartAxisItem.Appearance.Position.AlignedPosition)
							{
								chartAxisItem2.Appearance.Position.AlignedPosition = base.Appearance.LabelAppearance.Position.AlignedPosition;
							}
							if (chartAxisItem2.Appearance.Position.Auto == chartAxisItem.Appearance.Position.Auto)
							{
								chartAxisItem2.Appearance.Position.Auto = base.Appearance.LabelAppearance.Position.Auto;
							}
							if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
							{
								if (chartAxisItem2.Appearance.Position.X == chartAxisItem.Appearance.Position.X)
								{
									chartAxisItem2.Appearance.Position.X = base.Appearance.LabelAppearance.Position.X;
								}
								if (chartAxisItem2.Appearance.Position.AlignedPosition == AlignedPositions.None)
								{
									if (this.YAxisType == ChartYAxisType.Primary)
									{
										chartAxisItem2.Appearance.Position.AlignedPosition = AlignedPositions.Right;
									}
									else
									{
										chartAxisItem2.Appearance.Position.AlignedPosition = AlignedPositions.Left;
									}
								}
								chartAxisItem2.TextBlock.textBlockWrapContext = new WrapContext(dimensions.Width.PixelValue, dimensions.Height.PixelValue, WrapType.FixedHeight);
								if (this.shouldOptimizeMaxLength)
								{
									((TextBlockAxisItem)chartAxisItem2.TextBlock).DefineMaxLengthAuto(renderEngine);
								}
							}
							else
							{
								if (chartAxisItem2.Appearance.Position.Y == chartAxisItem.Appearance.Position.Y)
								{
									chartAxisItem2.Appearance.Position.Y = 0f;
								}
								if (chartAxisItem2.Appearance.Position.AlignedPosition == AlignedPositions.None)
								{
									if (this.YAxisType == ChartYAxisType.Primary)
									{
										chartAxisItem2.Appearance.Position.AlignedPosition = AlignedPositions.Top;
									}
									else
									{
										chartAxisItem2.Appearance.Position.AlignedPosition = AlignedPositions.Bottom;
									}
								}
								chartAxisItem2.TextBlock.textBlockWrapContext = new WrapContext(dimensions.Width.PixelValue, dimensions.Height.PixelValue, WrapType.FixedWidth);
							}
							AutoTextWrap autoTextWrap = chartAxisItem2.TextBlock.Appearance.AutoTextWrap;
							if (chartAxisItem2.TextBlock.Appearance.AutoTextWrap == chartAxisItem.TextBlock.Appearance.AutoTextWrap)
							{
								chartAxisItem2.TextBlock.Appearance.AutoTextWrap = base.Appearance.TextAppearance.AutoTextWrap;
							}
							if (chartAxisItem2.Appearance.Dimensions.AutoSize && base.Appearance.LabelAppearance.Dimensions.AutoSize)
							{
								SizeF sizeF = chartAxisItem2.Measure(renderEngine, chartAxisItem);
								chartAxisItem2.Appearance.Dimensions.SetDimensions(sizeF.Width, sizeF.Height);
							}
							chartAxisItem2.CalculatePosition(dimensions);
							if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
							{
								if (this.YAxisType == ChartYAxisType.Secondary && chartAxisItem2.Appearance.Position.Auto)
								{
									chartAxisItem2.Appearance.Position.X += num + (float)ticksLength;
								}
								if (chartAxisItem2.Appearance.Position.Auto)
								{
									chartAxisItem2.Appearance.Position.Y = coordinate - chartAxisItem2.Appearance.Dimensions.Height.PixelValue / 2f;
								}
								if (maxBound != null && this.YAxisType == ChartYAxisType.Primary && chartAxisItem2.Appearance.Position.Auto)
								{
									chartAxisItem2.Appearance.Position.X += base.Parent.Appearance.Dimensions.Margins.Left.PixelValue - maxBound.Value - (float)ticksLength;
								}
							}
							else
							{
								if (chartAxisItem2.Appearance.Position.Auto)
								{
									chartAxisItem2.Appearance.Position.Y += ((this.YAxisType == ChartYAxisType.Primary) ? (num + (float)ticksLength) : chartAxisItem2.Appearance.Dimensions.Margins.Bottom.PixelValue);
									chartAxisItem2.Appearance.Position.X = coordinate - chartAxisItem2.Appearance.Dimensions.Width.PixelValue / 2f;
								}
								if (maxBound != null && this.YAxisType == ChartYAxisType.Secondary && chartAxisItem2.Appearance.Position.Auto)
								{
									chartAxisItem2.Appearance.Position.Y += base.Parent.Appearance.Dimensions.Margins.Top.PixelValue - maxBound.Value;
								}
							}
							chartAxisItem2.TextBlock.Appearance.Position.Copy = chartAxisItem2.TextBlock.Appearance.Position;
							if (chartAxisItem2.TextBlock.Appearance.Position.AlignedPosition == chartAxisItem.TextBlock.Appearance.Position.AlignedPosition)
							{
								chartAxisItem2.TextBlock.Appearance.Position.AlignedPosition = base.Appearance.TextAppearance.Position.AlignedPosition;
							}
							if (base.Parent.Chart.ShouldApplyTextWrapping(chartAxisItem2.TextBlock.Appearance.AutoTextWrap))
							{
								chartAxisItem2.CorrectTextBlockAlignedPosition(this.YAxisType == ChartYAxisType.Primary && base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical);
							}
							chartAxisItem2.TextBlock.CalculatePosition(renderEngine);
							chartAxisItem2.TextBlock.Appearance.Position.AlignedPosition = chartAxisItem2.TextBlock.Appearance.Position.Copy.AlignedPosition;
							chartAxisItem2.TextBlock.Appearance.AutoTextWrap = autoTextWrap;
							chartAxisItem2.Appearance.Position.AlignedPosition = chartAxisItem2.Appearance.Position.Copy.AlignedPosition;
							chartAxisItem2.Appearance.Position.Auto = chartAxisItem2.Appearance.Position.Copy.Auto;
						}
					}
				}
			}
		}

		/// <summary>
		/// Gets pixels between two axis items
		/// </summary>
		/// <param name="itemValue">Axis item value. Can be used to detect if value is located in the any axis segment</param>
		/// <returns>Distance in pixels</returns>
		// Token: 0x0600E6E9 RID: 59113 RVA: 0x0033A09C File Offset: 0x0033829C
		internal float GetPixelStep(decimal itemValue)
		{
			float num = 0f;
			if (this.ScaleBreaks.Enabled && this.Segments.Count >= 2)
			{
				AxisSegment axisSegment = this.Segments.Search((double)itemValue, true);
				if (axisSegment != null)
				{
					float num2;
					float num3;
					if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
					{
						num2 = axisSegment.StartPoint.Y;
						num3 = axisSegment.EndPoint.Y;
					}
					else
					{
						num2 = axisSegment.StartPoint.X;
						num3 = axisSegment.EndPoint.X;
					}
					double num4 = Math.Abs(axisSegment.MaxValue - axisSegment.MinValue);
					if (axisSegment.Step < num4)
					{
						num = (float)((double)(num2 - num3) / (num4 / axisSegment.Step));
					}
					else
					{
						num = num2 - num3;
					}
					if (axisSegment.axisSegmentPercent <= 15)
					{
						num = num2 - num3;
					}
				}
			}
			else
			{
				float num2;
				float num3;
				if (base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical)
				{
					num2 = base.StartPoint.Y;
					num3 = base.EndPoint.Y;
				}
				else
				{
					num2 = base.StartPoint.X;
					num3 = base.EndPoint.X;
				}
				if (base.Items.Count > 1)
				{
					num = (num2 - num3) / (float)(base.Items.Count - 1);
				}
				else
				{
					num = num2 - num3;
				}
			}
			return Math.Abs(num);
		}

		/// <summary>
		/// Creates rendering areas for a several axis segments in case of Scale breaks
		/// </summary>
		/// <param name="renderEngine">Render Engine reference</param>
		// Token: 0x0600E6EA RID: 59114 RVA: 0x0033A1FC File Offset: 0x003383FC
		private void CreateSegmentsRenderingRegions(RenderEngine renderEngine)
		{
			if (this.Segments.Count <= 1 || !this.ScaleBreaks.Enabled || !base.IsVisible())
			{
				return;
			}
			try
			{
				if (base.Parent.PlotRegionCommon == null)
				{
					base.Parent.PlotRegionCommon = new Region(renderEngine.GetRenderRegion(base.Parent).GetRegionData());
				}
				if (base.Parent.PlotRegionYAxisPrimary == null)
				{
					base.Parent.PlotRegionYAxisPrimary = new Region(renderEngine.GetRenderRegion(base.Parent).GetRegionData());
				}
				if (base.Parent.PlotRegionYAxisSecondary == null)
				{
					base.Parent.PlotRegionYAxisSecondary = new Region(renderEngine.GetRenderRegion(base.Parent).GetRegionData());
				}
				if (this.Segments.Count > 0)
				{
					bool flag = base.Chart.SeriesOrientation == ChartSeriesOrientation.Vertical;
					double num = (double)(flag ? base.Parent.Appearance.Dimensions.Width.PixelValue : base.Parent.Appearance.Dimensions.Height.PixelValue);
					GraphicsPath graphicsPath = this.ScaleBreaks.CreateScaleBreakLine(num, flag);
					GraphicsPath graphicsPath2 = new GraphicsPath();
					for (int i = this.Segments.Count - 1; i >= 0; i--)
					{
						AxisSegment axisSegment = this.Segments[i];
						bool flag2 = i != 0;
						bool flag3 = i != this.Segments.Count - 1;
						graphicsPath2.AddPath(axisSegment.GetPath(graphicsPath, flag2, flag3, flag), true);
					}
					base.Parent.PlotRegionCommon.Intersect(graphicsPath2);
					if (this.YAxisType == ChartYAxisType.Primary)
					{
						base.Parent.PlotRegionYAxisPrimary.Intersect(graphicsPath2);
					}
					else
					{
						base.Parent.PlotRegionYAxisSecondary.Intersect(graphicsPath2);
					}
				}
			}
			catch
			{
			}
		}

		/// <summary>
		/// Scale break settings
		/// </summary>
		// Token: 0x04004259 RID: 16985
		private ScaleBreak chartYAxisScaleBreak;

		// Token: 0x0400425A RID: 16986
		private ChartAxisType chartAxisType;

		// Token: 0x0400425B RID: 16987
		private PointF[] chartYAxisMajorPoints;

		// Token: 0x0400425C RID: 16988
		private PointF[] chartYAxisMinorPoints;
	}
}
