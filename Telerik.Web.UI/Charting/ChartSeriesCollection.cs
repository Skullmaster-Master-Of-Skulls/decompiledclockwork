using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Web.UI;

namespace Telerik.Charting
{
	/// <summary>
	/// Series collection
	/// </summary>
	// Token: 0x0200173B RID: 5947
	public class ChartSeriesCollection : ChartingStateManagedCollection<ChartSeries>
	{
		/// <summary>
		/// Parent element (chart)
		/// </summary>
		// Token: 0x170046A1 RID: 18081
		// (get) Token: 0x0600E802 RID: 59394 RVA: 0x0033EA3A File Offset: 0x0033CC3A
		// (set) Token: 0x0600E803 RID: 59395 RVA: 0x0033EA44 File Offset: 0x0033CC44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Chart Parent
		{
			get
			{
				return this.chartSeriesCollectionParent;
			}
			set
			{
				this.chartSeriesCollectionParent = value;
				foreach (ChartSeries chartSeries in this)
				{
					chartSeries.Appearance.styleChart = this.chartSeriesCollectionParent;
					foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
					{
						chartSeriesItem.Appearance.styleChart = this.chartSeriesCollectionParent;
						chartSeriesItem.PointAppearance.styleChart = this.chartSeriesCollectionParent;
					}
				}
			}
		}

		/// <summary>
		/// Gets or sets a ChartSeries at the specific position in ChartSeries collection.
		/// </summary>
		/// <param name="index">Position in the collection</param>
		/// <returns>ChartSeries at the specific position </returns>
		// Token: 0x170046A2 RID: 18082
		[Browsable(false)]
		[NotifyParentProperty(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override ChartSeries this[int index]
		{
			get
			{
				return base.List[index];
			}
			set
			{
				base.List[index] = value;
				base.List[index].SetParent(this);
			}
		}

		/// <summary>
		/// Property is true if all series in collection is X depended
		/// </summary>
		// Token: 0x170046A3 RID: 18083
		// (get) Token: 0x0600E806 RID: 59398 RVA: 0x0033EB24 File Offset: 0x0033CD24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		internal bool IsXDepended
		{
			get
			{
				foreach (ChartSeries chartSeries in this)
				{
					if (chartSeries.IsXDependent)
					{
						return true;
					}
				}
				return false;
			}
		}

		/// <summary>Creates a new instance of the ChartSeriesCollection class.</summary>
		// Token: 0x0600E807 RID: 59399 RVA: 0x0033EB74 File Offset: 0x0033CD74
		public ChartSeriesCollection()
		{
		}

		/// <summary>
		/// Creates a new instance of the ChartSeriesCollection class.
		/// </summary>
		/// <param name="parent">Parent for collection</param>
		// Token: 0x0600E808 RID: 59400 RVA: 0x0033EB7C File Offset: 0x0033CD7C
		public ChartSeriesCollection(Chart parent)
		{
			this.chartSeriesCollectionParent = parent;
		}

		/// <summary>
		/// Gets minimum Stacked 100 series item value 
		/// </summary>
		/// <param name="seriesType">Series Type</param>
		/// <returns>Minimum Stacked 100 series item value </returns>
		// Token: 0x0600E809 RID: 59401 RVA: 0x0033EB8C File Offset: 0x0033CD8C
		private double GetMinStacked100Value(ChartSeriesType seriesType)
		{
			double positiveInfinity = double.PositiveInfinity;
			if (seriesType == ChartSeriesType.StackedBar100 || seriesType == ChartSeriesType.StackedArea100 || seriesType == ChartSeriesType.StackedSplineArea100)
			{
				if (this.GetMinStackedValue(seriesType) < 0.0)
				{
					return -100.0;
				}
				bool flag = false;
				foreach (ChartSeries chartSeries in this)
				{
					if (chartSeries.Type == seriesType)
					{
						flag = true;
						foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
						{
							if (chartSeriesItem.YValue < 0.0)
							{
								return -100.0;
							}
						}
					}
				}
				if (flag)
				{
					return 0.0;
				}
				return positiveInfinity;
			}
			return positiveInfinity;
		}

		/// <summary>
		/// Gets maximum Stacked 100 series item value 
		/// </summary>
		/// <returns>Maximum Stacked 100 series item value </returns>
		// Token: 0x0600E80A RID: 59402 RVA: 0x0033EC84 File Offset: 0x0033CE84
		private double GetMaxStacked100Value()
		{
			double num = double.NegativeInfinity;
			foreach (ChartSeries chartSeries in this)
			{
				if (chartSeries.IsStacked100)
				{
					foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
					{
						num = Math.Max(num, chartSeriesItem.YValue);
					}
				}
			}
			if (num > 0.0)
			{
				return 100.0;
			}
			if (num != double.NegativeInfinity)
			{
				return 0.0;
			}
			return double.NegativeInfinity;
		}

		/// <summary>
		/// Gets the min value of the stacked series of a specifies type.
		/// </summary>
		/// <param name="seriesType">Series Type</param>
		/// <returns>Min value of the stacked series of a specifies type.</returns>
		// Token: 0x0600E80B RID: 59403 RVA: 0x0033ED54 File Offset: 0x0033CF54
		private double GetMinStackedValue(ChartSeriesType seriesType)
		{
			double num = double.PositiveInfinity;
			double num2 = double.PositiveInfinity;
			int maxItemsCount = this.GetMaxItemsCount(seriesType);
			bool flag = false;
			if (this.IsXDepended && seriesType == ChartSeriesType.StackedBar)
			{
				ChartSeriesCollection seriesCollection = this.GetSeriesCollection(ChartSeriesType.StackedBar);
				if (seriesCollection.Count > 0 && seriesCollection.IsXDepended)
				{
					flag = true;
					Dictionary<double, double> dictionary = new Dictionary<double, double>();
					foreach (ChartSeries chartSeries in seriesCollection)
					{
						foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
						{
							if (chartSeriesItem.YValue <= 0.0)
							{
								if (!double.IsNaN(chartSeriesItem.XValue))
								{
									if (dictionary.ContainsKey(chartSeriesItem.XValue))
									{
										Dictionary<double, double> dictionary2;
										double xvalue;
										(dictionary2 = dictionary)[xvalue = chartSeriesItem.XValue] = dictionary2[xvalue] + chartSeriesItem.YValue;
									}
									else
									{
										dictionary.Add(chartSeriesItem.XValue, chartSeriesItem.YValue);
									}
								}
								else if (dictionary.ContainsKey(0.0))
								{
									Dictionary<double, double> dictionary3;
									(dictionary3 = dictionary)[0.0] = dictionary3[0.0] + chartSeriesItem.YValue;
								}
								else
								{
									dictionary.Add(0.0, chartSeriesItem.YValue);
								}
							}
						}
					}
					foreach (KeyValuePair<double, double> keyValuePair in dictionary)
					{
						if (num2 > keyValuePair.Value)
						{
							num2 = keyValuePair.Value;
						}
					}
				}
			}
			for (int i = 0; i < maxItemsCount; i++)
			{
				double num3 = double.PositiveInfinity;
				foreach (ChartSeries chartSeries2 in this)
				{
					if (chartSeries2.Type == seriesType && i < chartSeries2.Items.Count)
					{
						if (chartSeries2.Type == ChartSeriesType.StackedBar)
						{
							if (!flag)
							{
								if (chartSeries2.Items[i].YValue < num3 && num3 >= 0.0 && chartSeries2.Items[i].YValue != 0.0)
								{
									num3 = chartSeries2.Items[i].YValue;
								}
								else if (chartSeries2.Items[i].YValue < 0.0 && num3 < 0.0)
								{
									num3 += chartSeries2.Items[i].YValue;
								}
							}
						}
						else if (chartSeries2.Items[i].YValue <= 0.0 && num3 != double.PositiveInfinity)
						{
							num3 += chartSeries2.Items[i].YValue;
						}
						else if (chartSeries2.Items[i].YValue < num3)
						{
							num3 = chartSeries2.Items[i].YValue;
						}
					}
				}
				if (num3 < num)
				{
					num = num3;
				}
			}
			if (num2 < num)
			{
				num = num2;
			}
			return num;
		}

		/// <summary>
		/// Gets the max value of the stacked series of a specified type.
		/// </summary>
		/// <param name="seriesType">Series Type</param>
		/// <returns>Max value of the stacked series of a specified type</returns>
		// Token: 0x0600E80C RID: 59404 RVA: 0x0033F138 File Offset: 0x0033D338
		private double GetMaxStackedValue(ChartSeriesType seriesType)
		{
			double num = double.NegativeInfinity;
			double num2 = double.NegativeInfinity;
			int maxItemsCount = this.GetMaxItemsCount(seriesType);
			bool flag = false;
			if (this.IsXDepended && seriesType == ChartSeriesType.StackedBar)
			{
				ChartSeriesCollection seriesCollection = this.GetSeriesCollection(ChartSeriesType.StackedBar);
				if (seriesCollection.Count > 0 && seriesCollection.IsXDepended)
				{
					flag = true;
					Dictionary<double, double> dictionary = new Dictionary<double, double>();
					foreach (ChartSeries chartSeries in seriesCollection)
					{
						foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
						{
							if (chartSeriesItem.YValue >= 0.0)
							{
								if (!double.IsNaN(chartSeriesItem.XValue))
								{
									if (dictionary.ContainsKey(chartSeriesItem.XValue))
									{
										Dictionary<double, double> dictionary2;
										double xvalue;
										(dictionary2 = dictionary)[xvalue = chartSeriesItem.XValue] = dictionary2[xvalue] + chartSeriesItem.YValue;
									}
									else
									{
										dictionary.Add(chartSeriesItem.XValue, chartSeriesItem.YValue);
									}
								}
								else if (dictionary.ContainsKey(0.0))
								{
									Dictionary<double, double> dictionary3;
									(dictionary3 = dictionary)[0.0] = dictionary3[0.0] + chartSeriesItem.YValue;
								}
								else
								{
									dictionary.Add(0.0, chartSeriesItem.YValue);
								}
							}
						}
					}
					foreach (KeyValuePair<double, double> keyValuePair in dictionary)
					{
						if (num2 < keyValuePair.Value)
						{
							num2 = keyValuePair.Value;
						}
					}
				}
			}
			for (int i = 0; i < maxItemsCount; i++)
			{
				double num3 = double.NegativeInfinity;
				foreach (ChartSeries chartSeries2 in this)
				{
					if (chartSeries2.Type == seriesType && i < chartSeries2.Items.Count)
					{
						if (chartSeries2.Type == ChartSeriesType.StackedBar)
						{
							if (!flag)
							{
								if (chartSeries2.Items[i].YValue > num3 && num3 < 0.0 && chartSeries2.Items[i].YValue != 0.0)
								{
									num3 = chartSeries2.Items[i].YValue;
								}
								else if (chartSeries2.Items[i].YValue > 0.0 && num3 >= 0.0)
								{
									num3 += chartSeries2.Items[i].YValue;
								}
							}
						}
						else if (chartSeries2.Items[i].YValue >= 0.0 && num3 != double.NegativeInfinity)
						{
							num3 += chartSeries2.Items[i].YValue;
						}
						else if (chartSeries2.Items[i].YValue > num3)
						{
							num3 = chartSeries2.Items[i].YValue;
						}
					}
				}
				if (num3 > num)
				{
					num = num3;
				}
			}
			if (num2 > num)
			{
				num = num2;
			}
			return num;
		}

		/// <summary>
		/// Compares two doubles and return minimum value
		/// </summary>
		/// <param name="value1">First value to compare</param>
		/// <param name="value2">Second value to compare</param>
		/// <returns>Less value</returns>
		/// <param name="checkNaN">Should NAN values be compared as 0 or not</param>
		// Token: 0x0600E80D RID: 59405 RVA: 0x0033F51C File Offset: 0x0033D71C
		private static double GetMinYValue(double value1, double value2, bool checkNaN)
		{
			if (double.IsNaN(value2))
			{
				if (checkNaN)
				{
					return value1;
				}
				value2 = 0.0;
			}
			if (double.IsNaN(value1))
			{
				if (checkNaN)
				{
					return value2;
				}
				value1 = 0.0;
			}
			if (value1 >= value2)
			{
				return value2;
			}
			return value1;
		}

		/// <summary>
		/// Compares two doubles and return maximum value
		/// </summary>
		/// <param name="value1">First value to compare</param>
		/// <param name="value2">Second value to compare</param>
		/// <returns>Greater value</returns>
		/// <param name="checkNaN">Should NAN values be compared as 0 or not</param>
		// Token: 0x0600E80E RID: 59406 RVA: 0x0033F555 File Offset: 0x0033D755
		private static double GetMaxYValue(double value1, double value2, bool checkNaN)
		{
			if (double.IsNaN(value2))
			{
				if (checkNaN)
				{
					return value1;
				}
				value2 = 0.0;
			}
			if (double.IsNaN(value1))
			{
				if (checkNaN)
				{
					return value2;
				}
				value1 = 0.0;
			}
			if (value1 <= value2)
			{
				return value2;
			}
			return value1;
		}

		/// <summary>
		/// Checks if collection contains only Bezier series
		/// </summary>
		/// <returns>Whether collection contains only Bezier series</returns>
		// Token: 0x0600E80F RID: 59407 RVA: 0x0033F590 File Offset: 0x0033D790
		private bool OnlyBezierSeries()
		{
			int count = base.Count;
			for (int i = 0; i < count; i++)
			{
				if (this[i].Type != ChartSeriesType.Bezier)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Returns true if collection contains only pie series
		/// </summary>
		/// <returns></returns>
		// Token: 0x0600E810 RID: 59408 RVA: 0x0033F5C4 File Offset: 0x0033D7C4
		internal bool OnlyPieSeries()
		{
			foreach (ChartSeries chartSeries in this)
			{
				if (chartSeries.Type != ChartSeriesType.Pie)
				{
					return false;
				}
			}
			return true;
		}

		/// <summary>
		/// Define items label text for each item for the all series in the collection
		/// </summary>
		// Token: 0x0600E811 RID: 59409 RVA: 0x0033F618 File Offset: 0x0033D818
		internal void DefineItemsLabelText()
		{
			ChartPlotArea plotArea = this.Parent.PlotArea;
			Chart parent = this.Parent;
			plotArea.PopularValues = PopularCollection.GetPopularValues(parent);
			ChartSeriesCollection seriesCollection = this.GetSeriesCollection(ChartSeriesType.StackedBar100);
			int maxItemsCount = seriesCollection.GetMaxItemsCount(ChartSeriesType.StackedBar100);
			plotArea.XAxis.GetPixelStep();
			Dictionary<double, double> dictionary = new Dictionary<double, double>();
			bool flag = false;
			if (plotArea.XAxis.OrderingMode != BarOrderingMode.Classic)
			{
				flag = true;
				if (seriesCollection.Count > 0 && seriesCollection.IsXDepended)
				{
					dictionary = parent.Series.GetSumsForStacked(ChartSeriesType.StackedBar100);
				}
			}
			for (int i = 0; i < maxItemsCount; i++)
			{
				double num = 0.0;
				if (!flag)
				{
					foreach (ChartSeries chartSeries in seriesCollection)
					{
						if (i < chartSeries.Items.Count)
						{
							num += (chartSeries[i].Empty ? 0.0 : Math.Abs(chartSeries[i].YValue));
						}
					}
				}
				foreach (ChartSeries chartSeries2 in seriesCollection)
				{
					if (i < chartSeries2.Items.Count)
					{
						ChartSeriesItem chartSeriesItem = chartSeries2[i];
						double num2 = 0.0;
						double num3 = (double.IsNaN(chartSeriesItem.XValue) ? 0.0 : chartSeriesItem.XValue);
						if (flag && dictionary.ContainsKey(num3))
						{
							num = dictionary[num3];
						}
						if (!chartSeriesItem.Empty && num != 0.0)
						{
							num2 = chartSeriesItem.YValue / num;
						}
						chartSeriesItem.RelativeValue = num2;
					}
				}
			}
			foreach (ChartSeries chartSeries3 in this)
			{
				chartSeries3.Items.DefineLabelText(chartSeries3);
			}
		}

		/// <summary>
		/// Clear auto generated items label text for each item in the collection
		/// </summary>
		// Token: 0x0600E812 RID: 59410 RVA: 0x0033F84C File Offset: 0x0033DA4C
		internal void ClearAutoGeneratedItemsLabelText()
		{
			foreach (ChartSeries chartSeries in this)
			{
				chartSeries.Items.ClearAutoGeneratedLabelText();
			}
		}

		/// <summary>
		/// Check if collection contains proper data
		/// </summary>
		/// <returns>Text of error</returns>
		// Token: 0x0600E813 RID: 59411 RVA: 0x0033F898 File Offset: 0x0033DA98
		internal string CheckForErrors()
		{
			int num = 0;
			int num2 = -1;
			int num3 = 0;
			int num4 = -1;
			int num5 = 0;
			int num6 = -1;
			int num7 = 0;
			int num8 = -1;
			int num9 = 0;
			int num10 = -1;
			int num11 = 0;
			int num12 = -1;
			string text = "series must have equal items count";
			foreach (ChartSeries chartSeries in this)
			{
				if (chartSeries.Type == ChartSeriesType.Bezier)
				{
					string text2 = "Bezier type chart requires 1+3 series items to draw.\nYou supplied wrong items count in series: ";
					if (!chartSeries.CheckBezierSeriesForItemsCount(ref text2))
					{
						return text2;
					}
				}
				else if (chartSeries.Type == ChartSeriesType.StackedArea)
				{
					num++;
					if (num > 1)
					{
						if (num2 != chartSeries.Items.Count)
						{
							return string.Format("{0} {1}", chartSeries.Type.ToString(), text);
						}
					}
					else
					{
						num2 = chartSeries.Items.Count;
					}
				}
				else if (chartSeries.Type == ChartSeriesType.StackedLine)
				{
					num9++;
					if (num9 > 1)
					{
						if (num10 != chartSeries.Items.Count)
						{
							return string.Format("{0} {1}", chartSeries.Type.ToString(), text);
						}
					}
					else
					{
						num10 = chartSeries.Items.Count;
					}
				}
				else if (chartSeries.Type == ChartSeriesType.StackedSpline)
				{
					num11++;
					if (num11 > 1)
					{
						if (num12 != chartSeries.Items.Count)
						{
							return string.Format("{0} {1}", chartSeries.Type.ToString(), text);
						}
					}
					else
					{
						num12 = chartSeries.Items.Count;
					}
				}
				else if (chartSeries.Type == ChartSeriesType.StackedSplineArea)
				{
					num3++;
					if (num3 > 1)
					{
						if (num4 != chartSeries.Items.Count)
						{
							return string.Format("{0} {1}", chartSeries.Type.ToString(), text);
						}
					}
					else
					{
						num4 = chartSeries.Items.Count;
					}
				}
				else if (chartSeries.Type == ChartSeriesType.StackedArea100)
				{
					num5++;
					if (num5 > 1)
					{
						if (num6 != chartSeries.Items.Count)
						{
							return string.Format("{0} {1}", chartSeries.Type.ToString(), text);
						}
					}
					else
					{
						num6 = chartSeries.Items.Count;
					}
				}
				else if (chartSeries.Type == ChartSeriesType.StackedSplineArea100)
				{
					num7++;
					if (num7 > 1)
					{
						if (num8 != chartSeries.Items.Count)
						{
							return string.Format("{0} {1}", chartSeries.Type.ToString(), text);
						}
					}
					else
					{
						num8 = chartSeries.Items.Count;
					}
				}
				else if (chartSeries.Type == ChartSeriesType.CandleStick)
				{
					bool flag = false;
					foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
					{
						if (double.IsNaN(chartSeriesItem.YValue) || double.IsNaN(chartSeriesItem.YValue2) || double.IsNaN(chartSeriesItem.YValue3) || double.IsNaN(chartSeriesItem.YValue4))
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						return "CandleStick series requires all Y values to be set.";
					}
				}
			}
			return string.Empty;
		}

		/// <summary>
		/// Returns the number of bar series which are drawn next to each other. StackedBars, StackedBars100 are counted as 1 bar series.
		/// </summary>
		/// <returns>Cont of bar series</returns>
		// Token: 0x170046A4 RID: 18084
		// (get) Token: 0x0600E814 RID: 59412 RVA: 0x0033FC20 File Offset: 0x0033DE20
		internal int BarSeriesCount
		{
			get
			{
				int num = 0;
				int num2 = 0;
				int num3 = 0;
				foreach (ChartSeries chartSeries in this)
				{
					if (chartSeries.Items.Count > 0)
					{
						ChartSeriesType type = chartSeries.Type;
						switch (type)
						{
						case ChartSeriesType.Bar:
							break;
						case ChartSeriesType.StackedBar:
							num2++;
							continue;
						case ChartSeriesType.StackedBar100:
							num3++;
							continue;
						default:
							if (type != ChartSeriesType.Gantt && type != ChartSeriesType.CandleStick)
							{
								continue;
							}
							break;
						}
						num++;
					}
				}
				if (num2 > 0)
				{
					num++;
				}
				if (num3 > 0)
				{
					num++;
				}
				return num;
			}
		}

		/// <summary>
		/// Returns True if series is a stacked type
		/// </summary>
		/// <param name="chartSeries"></param>
		/// <returns>Is series a stacked type</returns>
		// Token: 0x0600E815 RID: 59413 RVA: 0x0033FCC4 File Offset: 0x0033DEC4
		internal static bool Stacked(ChartSeries chartSeries)
		{
			return chartSeries.IsStacked || chartSeries.IsStacked100;
		}

		/// <summary>
		/// Returns True if series is a stacked100 type
		/// </summary>
		/// <param name="chartSeries"></param>
		/// <returns>Is series a stacked100 type</returns>
		// Token: 0x0600E816 RID: 59414 RVA: 0x0033FCD6 File Offset: 0x0033DED6
		internal static bool Stacked100(ChartSeries chartSeries)
		{
			return chartSeries.IsStacked100;
		}

		/// <summary>
		/// Gets maximum series items count of specified type
		/// </summary>
		/// <param name="seriesType">Type of series</param>
		/// <returns>Maximum series items count of specified type</returns>
		// Token: 0x0600E817 RID: 59415 RVA: 0x0033FCE0 File Offset: 0x0033DEE0
		internal int GetMaxItemsCount(ChartSeriesType seriesType)
		{
			int num = 0;
			int count = base.Count;
			for (int i = 0; i < count; i++)
			{
				ChartSeries chartSeries = this[i];
				if (chartSeries.Type == seriesType)
				{
					int count2 = chartSeries.Items.Count;
					if (count2 > num)
					{
						num = count2;
					}
				}
			}
			return num;
		}

		/// <summary>
		/// Gets series count of specified type
		/// </summary>
		/// <param name="seriesType">Series type</param>
		/// <returns>Series count of specified type</returns>
		// Token: 0x0600E818 RID: 59416 RVA: 0x0033FD2C File Offset: 0x0033DF2C
		internal int GetSeriesCount(ChartSeriesType seriesType)
		{
			int num = 0;
			foreach (ChartSeries chartSeries in this)
			{
				if (chartSeries.Type == seriesType)
				{
					num++;
				}
			}
			return num;
		}

		/// <summary>
		/// Gets series items sum
		/// </summary>
		/// <param name="itemsPosition">Item index for calculating summary</param>
		/// <returns>Series items sum</returns>
		// Token: 0x0600E819 RID: 59417 RVA: 0x0033FD80 File Offset: 0x0033DF80
		internal double GetSumForStacked(int itemsPosition)
		{
			if (itemsPosition == -1)
			{
				return 0.0;
			}
			double num = 0.0;
			int count = base.Count;
			for (int i = 0; i < count; i++)
			{
				try
				{
					num += this[i].Items[itemsPosition].YValue;
				}
				catch
				{
					num += 0.0;
				}
			}
			return num;
		}

		/// <summary>
		/// Return a sum value of items values
		/// </summary>
		/// <param name="seriesType">Series</param>
		/// <returns>Dictionary of value and sum</returns>
		// Token: 0x0600E81A RID: 59418 RVA: 0x0033FDF4 File Offset: 0x0033DFF4
		internal Dictionary<double, double> GetSumsForStacked(ChartSeriesType seriesType)
		{
			Dictionary<double, double> dictionary = new Dictionary<double, double>();
			ChartSeriesCollection seriesCollection = this.GetSeriesCollection(seriesType);
			foreach (ChartSeries chartSeries in seriesCollection)
			{
				foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
				{
					double num = Math.Abs(chartSeriesItem.YValue);
					if (!double.IsNaN(chartSeriesItem.XValue))
					{
						if (dictionary.ContainsKey(chartSeriesItem.XValue))
						{
							Dictionary<double, double> dictionary2;
							double xvalue;
							(dictionary2 = dictionary)[xvalue = chartSeriesItem.XValue] = dictionary2[xvalue] + num;
						}
						else
						{
							dictionary.Add(chartSeriesItem.XValue, num);
						}
					}
					else if (dictionary.ContainsKey(0.0))
					{
						Dictionary<double, double> dictionary3;
						(dictionary3 = dictionary)[0.0] = dictionary3[0.0] + num;
					}
					else
					{
						dictionary.Add(0.0, num);
					}
				}
			}
			return dictionary;
		}

		/// <summary>
		/// Checks if any series item has X value
		/// </summary>
		/// <returns>Checks if any series item has X value</returns>
		// Token: 0x0600E81B RID: 59419 RVA: 0x0033FF30 File Offset: 0x0033E130
		internal bool HaveXValue()
		{
			foreach (ChartSeries chartSeries in this)
			{
				if ((chartSeries.Type == ChartSeriesType.Bar) | (chartSeries.Type == ChartSeriesType.StackedBar) | (chartSeries.Type == ChartSeriesType.StackedBar100) | (chartSeries.Type == ChartSeriesType.CandleStick))
				{
					foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
					{
						if (!double.IsNaN(chartSeriesItem.XValue))
						{
							return false;
						}
					}
				}
			}
			return true;
		}

		/// <summary>
		/// Gets value limits
		/// </summary>
		/// <returns>Value limits</returns>
		// Token: 0x0600E81C RID: 59420 RVA: 0x0033FFEC File Offset: 0x0033E1EC
		internal ChartValueLimits GetValueLimits()
		{
			ChartValueLimits chartValueLimits = new ChartValueLimits(double.PositiveInfinity, double.NegativeInfinity, double.PositiveInfinity, double.NegativeInfinity);
			double num = double.PositiveInfinity;
			double num2 = double.NegativeInfinity;
			double num3 = this.GetMinYValue();
			double num4 = this.GetMaxYValue();
			bool flag = this.HaveXValue();
			bool flag2 = this.OnlyBezierSeries();
			int count = base.Count;
			for (int i = 0; i < count; i++)
			{
				ChartSeries chartSeries = this[i];
				bool flag3 = ChartSeriesCollection.Stacked(chartSeries);
				ChartSeriesType type = chartSeries.Type;
				int count2 = chartSeries.Items.Count;
				for (int j = 0; j < count2; j++)
				{
					ChartSeriesItem chartSeriesItem = chartSeries.Items[j];
					if (!flag3 || chartSeries.IsXDependent)
					{
						double num5 = chartSeriesItem.XValue;
						double num6 = chartSeriesItem.XValue2;
						if (chartSeries.IsXDependent)
						{
							num5 = (double.IsNaN(num5) ? 0.0 : num5);
							num6 = (double.IsNaN(num6) ? 0.0 : num6);
						}
						num = ChartSeriesCollection.GetMinYValue(num, num5, flag);
						if (chartSeries.Type == ChartSeriesType.Gantt)
						{
							num = ChartSeriesCollection.GetMinYValue(num, num6, true);
						}
						num2 = ChartSeriesCollection.GetMaxYValue(num2, num5, flag);
						if (chartSeries.Type == ChartSeriesType.Gantt)
						{
							num2 = ChartSeriesCollection.GetMaxYValue(num2, num6, true);
						}
					}
					if (!flag2 && !flag3 && !chartSeriesItem.Empty)
					{
						ChartSeriesType chartSeriesType = type;
						if (chartSeriesType <= ChartSeriesType.Gantt)
						{
							if (chartSeriesType == ChartSeriesType.StackedBar)
							{
								goto IL_0279;
							}
							if (chartSeriesType != ChartSeriesType.Gantt)
							{
								goto IL_0259;
							}
						}
						else if (chartSeriesType != ChartSeriesType.Bubble)
						{
							if (chartSeriesType != ChartSeriesType.CandleStick)
							{
								goto IL_0259;
							}
							num3 = ChartSeriesCollection.GetMinYValue(num3, chartSeriesItem.YValue, true);
							num3 = ChartSeriesCollection.GetMinYValue(num3, chartSeriesItem.YValue2, true);
							num3 = ChartSeriesCollection.GetMinYValue(num3, chartSeriesItem.YValue3, true);
							num3 = ChartSeriesCollection.GetMinYValue(num3, chartSeriesItem.YValue4, true);
							num4 = ChartSeriesCollection.GetMaxYValue(num4, chartSeriesItem.YValue, true);
							num4 = ChartSeriesCollection.GetMaxYValue(num4, chartSeriesItem.YValue2, true);
							num4 = ChartSeriesCollection.GetMaxYValue(num4, chartSeriesItem.YValue3, true);
							num4 = ChartSeriesCollection.GetMaxYValue(num4, chartSeriesItem.YValue4, true);
							goto IL_0279;
						}
						num3 = ChartSeriesCollection.GetMinYValue(num3, chartSeriesItem.YValue, true);
						num3 = ChartSeriesCollection.GetMinYValue(num3, chartSeriesItem.YValue2, true);
						num4 = ChartSeriesCollection.GetMaxYValue(num4, chartSeriesItem.YValue, true);
						num4 = ChartSeriesCollection.GetMaxYValue(num4, chartSeriesItem.YValue2, true);
						goto IL_0279;
						IL_0259:
						num3 = ChartSeriesCollection.GetMinYValue(num3, chartSeriesItem.YValue, true);
						num4 = ChartSeriesCollection.GetMaxYValue(num4, chartSeriesItem.YValue, true);
					}
					IL_0279:;
				}
			}
			chartValueLimits.MinXValue = num;
			chartValueLimits.MaxXValue = num2;
			chartValueLimits.MinYValue = num3;
			chartValueLimits.MaxYValue = num4;
			return chartValueLimits;
		}

		/// <summary>
		/// Clears all series's style main and secondary colors
		/// </summary>
		// Token: 0x0600E81D RID: 59421 RVA: 0x003402B0 File Offset: 0x0033E4B0
		internal void ClearColors()
		{
			foreach (ChartSeries chartSeries in this)
			{
				chartSeries.Appearance.FillStyle.MainColor = Color.Empty;
				chartSeries.Appearance.FillStyle.SecondColor = Color.Empty;
				foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
				{
					chartSeriesItem.Appearance.FillStyle.MainColor = Color.Empty;
					chartSeriesItem.Appearance.FillStyle.SecondColor = Color.Empty;
				}
			}
		}

		/// <summary>
		/// Returns True if all series have no items
		/// </summary>
		/// <returns>True if all series have no items</returns>
		// Token: 0x0600E81E RID: 59422 RVA: 0x00340380 File Offset: 0x0033E580
		internal bool IsSeriesEmpty()
		{
			int num = 0;
			foreach (ChartSeries chartSeries in this)
			{
				num += chartSeries.Items.Count;
			}
			return num == 0;
		}

		/// <summary>
		/// Count of  specified type series
		/// </summary>
		/// <param name="chartSeriesType">Type of series</param>
		/// <param name="startIndex">Start index to search</param>
		/// <returns>Count of  specified type series</returns>
		// Token: 0x0600E81F RID: 59423 RVA: 0x003403D8 File Offset: 0x0033E5D8
		internal int GetSeriesCollectionCount(ChartSeriesType chartSeriesType, int startIndex)
		{
			int num = 0;
			for (int i = startIndex; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i];
				if (chartSeries.Type == chartSeriesType && chartSeries.Items.Count > 0)
				{
					num++;
				}
			}
			return num;
		}

		/// <summary>
		/// Collection of series of specified type
		/// </summary>
		/// <param name="chartSeriesType">Type of series to select</param>
		/// <returns>Collection of series of specified type</returns>
		// Token: 0x0600E820 RID: 59424 RVA: 0x0034041C File Offset: 0x0033E61C
		internal ChartSeriesCollection GetSeriesCollection(ChartSeriesType chartSeriesType)
		{
			ChartSeriesCollection chartSeriesCollection = new ChartSeriesCollection(this.Parent);
			for (int i = 0; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i];
				if (chartSeriesType == chartSeries.Type && chartSeries.Items.Count > 0)
				{
					chartSeriesCollection.Add(chartSeries);
				}
			}
			return chartSeriesCollection;
		}

		/// <summary>
		/// Collection of series of specified types
		/// </summary>
		/// <param name="chartSeriesTypes">Types of series to select</param>
		/// <returns>Collection of series of specified types</returns>
		// Token: 0x0600E821 RID: 59425 RVA: 0x00340470 File Offset: 0x0033E670
		internal ChartSeriesCollection GetSeriesCollection(ChartSeriesType[] chartSeriesTypes)
		{
			ChartSeriesCollection chartSeriesCollection = new ChartSeriesCollection(this.Parent);
			foreach (ChartSeriesType chartSeriesType in chartSeriesTypes)
			{
				ChartSeriesCollection seriesCollection = this.GetSeriesCollection(chartSeriesType);
				foreach (ChartSeries chartSeries in seriesCollection)
				{
					chartSeriesCollection.Add(chartSeries);
				}
			}
			return chartSeriesCollection;
		}

		/// <summary>
		/// Collection of series that use and have XValues
		/// </summary>
		/// <returns>Collection of series that use and have XValues</returns>
		// Token: 0x0600E822 RID: 59426 RVA: 0x003404F0 File Offset: 0x0033E6F0
		internal ChartSeriesCollection GetXUsedSeriesCollection()
		{
			ChartSeriesCollection chartSeriesCollection = new ChartSeriesCollection(this.Parent);
			for (int i = 0; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i];
				if (chartSeries.IsXDependentSeriesType && chartSeries.IsXDependent)
				{
					chartSeriesCollection.Add(chartSeries);
				}
			}
			return chartSeriesCollection;
		}

		/// <summary>
		/// Clone X-dpended series collection
		/// </summary>
		/// <returns>Clone X-dpended series collection</returns>
		// Token: 0x0600E823 RID: 59427 RVA: 0x0034053C File Offset: 0x0033E73C
		internal ChartSeriesCollection GetClonedXUsedSeriesCollection()
		{
			ChartSeriesCollection chartSeriesCollection = new ChartSeriesCollection(this.Parent);
			for (int i = 0; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i].CloneSeries();
				if (chartSeries.IsXDependentSeriesType)
				{
					chartSeries.PrepareSeriesByXValues();
				}
				chartSeriesCollection.Add(chartSeries);
			}
			return chartSeriesCollection;
		}

		/// <summary>
		/// Collection of series that use YAxis
		/// </summary>
		/// <returns>Collection of series that use YAxis</returns>
		// Token: 0x0600E824 RID: 59428 RVA: 0x0034058C File Offset: 0x0033E78C
		internal ChartSeriesCollection GetYUsedSeriesCollection()
		{
			ChartSeriesCollection chartSeriesCollection = new ChartSeriesCollection(this.Parent);
			for (int i = 0; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i];
				if (chartSeries.Type != ChartSeriesType.Pie)
				{
					chartSeriesCollection.Add(chartSeries);
				}
			}
			return chartSeriesCollection;
		}

		/// <summary>
		/// Defines whether all series in collection are scalable
		/// </summary>
		// Token: 0x170046A5 RID: 18085
		// (get) Token: 0x0600E825 RID: 59429 RVA: 0x003405D0 File Offset: 0x0033E7D0
		internal bool IsScalable
		{
			get
			{
				bool flag = true;
				foreach (ChartSeries chartSeries in this)
				{
					flag &= chartSeries.IsScalable;
				}
				return flag;
			}
		}

		/// <summary>
		/// Defines whether all series in collection are unscalable
		/// </summary>
		// Token: 0x170046A6 RID: 18086
		// (get) Token: 0x0600E826 RID: 59430 RVA: 0x00340620 File Offset: 0x0033E820
		internal bool IsUnScalable
		{
			get
			{
				foreach (ChartSeries chartSeries in this)
				{
					if (chartSeries.IsScalable)
					{
						return false;
					}
				}
				return true;
			}
		}

		/// <summary>
		///  Prepare series after AutoScale, add fake X values
		/// </summary>
		// Token: 0x0600E827 RID: 59431 RVA: 0x00340670 File Offset: 0x0033E870
		internal void PrepareForScale()
		{
			if (this.IsScalable)
			{
				foreach (ChartSeries chartSeries in this)
				{
					if (chartSeries.IsScalable && !chartSeries.IsXDependent)
					{
						ChartXAxis xaxis = this.Parent.PlotArea.XAxis;
						int count = xaxis.Items.Count;
						int num = 1;
						foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
						{
							if (xaxis.AutoScale)
							{
								chartSeriesItem.XValue = (double)num++;
							}
							else
							{
								chartSeriesItem.XValue = xaxis.MinValue + xaxis.Step * (double)(num - 1);
								num++;
							}
							chartSeriesItem.haveRealXValue = false;
						}
					}
				}
			}
		}

		/// <summary>
		/// Restore series after AutoScale, remove fake X values
		/// </summary>
		// Token: 0x0600E828 RID: 59432 RVA: 0x00340770 File Offset: 0x0033E970
		internal void RestoreAfterScale()
		{
			if (this.IsScalable)
			{
				foreach (ChartSeries chartSeries in this)
				{
					if (chartSeries.IsScalable && chartSeries.IsXDependent)
					{
						foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
						{
							if (!chartSeriesItem.haveRealXValue)
							{
								chartSeriesItem.XValue = double.NaN;
								chartSeriesItem.haveRealXValue = true;
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// Final code for series insertion
		/// </summary>
		/// <param name="index">Index where series should be insert</param>
		/// <param name="value">Value to insert</param>
		// Token: 0x0600E829 RID: 59433 RVA: 0x0034081C File Offset: 0x0033EA1C
		protected override void OnInsertComplete(int index, object value)
		{
			ChartSeries chartSeries = value as ChartSeries;
			if (chartSeries != null)
			{
				chartSeries.SetParent(this);
				if (this.chartSeriesCollectionParent != null)
				{
					chartSeries.chartSeriesPlotArea = this.chartSeriesCollectionParent.PlotArea;
				}
			}
			base.OnInsertComplete(index, value);
		}

		/// <summary>
		/// Add ChartSeries at the collection
		/// </summary>
		/// <param name="chartSeries">ChartSeries to add</param>
		// Token: 0x0600E82A RID: 59434 RVA: 0x0034085C File Offset: 0x0033EA5C
		public override void Add(ChartSeries chartSeries)
		{
			if (base.List.IndexOf(chartSeries) == -1)
			{
				chartSeries.Appearance.styleChart = (chartSeries.Appearance.PointMark.styleChart = (chartSeries.Appearance.EmptyValue.PointMark.styleChart = (chartSeries.Appearance.LabelAppearance.styleChart = this.Parent)));
				if (chartSeries.Appearance.BarWidthPercent == 0m)
				{
					chartSeries.Appearance.BarWidthPercent = this.Parent.Appearance.BarWidthPercent;
				}
				base.Add(chartSeries);
			}
		}

		/// <summary>
		/// Clears items in all series
		/// </summary>
		// Token: 0x0600E82B RID: 59435 RVA: 0x00340904 File Offset: 0x0033EB04
		public void ClearItems()
		{
			foreach (ChartSeries chartSeries in this)
			{
				chartSeries.Clear();
			}
		}

		/// <summary>
		/// Removes the all data series from the series collection.
		/// </summary>
		// Token: 0x0600E82C RID: 59436 RVA: 0x0034094C File Offset: 0x0033EB4C
		public void RemoveSeries()
		{
			base.Clear();
		}

		/// <summary>
		/// Insert ChartSeries in collection at the specific position
		/// </summary>
		/// <param name="index">Position</param>
		/// <param name="item">ChartSeries</param>
		// Token: 0x0600E82D RID: 59437 RVA: 0x00340954 File Offset: 0x0033EB54
		public override void Insert(int index, ChartSeries item)
		{
			item.SetParent(this);
			base.Insert(index, item);
		}

		/// <summary>
		/// Insert ChartSeries in collection at the specific position
		/// </summary>
		/// <param name="index">Position</param>
		/// <param name="item">ChartSeries</param>
		// Token: 0x0600E82E RID: 59438 RVA: 0x00340965 File Offset: 0x0033EB65
		public void InsertSeries(int index, ChartSeries item)
		{
			this.Insert(index, item);
		}

		/// <summary>
		/// Find series by name
		/// </summary>
		/// <param name="name">ChartSeries name</param>
		/// <returns>ChartSeries</returns>
		// Token: 0x0600E82F RID: 59439 RVA: 0x00340970 File Offset: 0x0033EB70
		public ChartSeries GetByName(string name)
		{
			foreach (ChartSeries chartSeries in base.List)
			{
				if (string.Compare(chartSeries.Name, name, true) == 0)
				{
					return chartSeries;
				}
			}
			return null;
		}

		/// <summary>
		/// Returns a reference to the ChartsSereis object at the specified index.
		/// </summary>
		/// <param name="index">Index of series</param>
		/// <returns>Series with specified index</returns>
		// Token: 0x0600E830 RID: 59440 RVA: 0x003409CC File Offset: 0x0033EBCC
		public ChartSeries GetSeries(int index)
		{
			return base.List[index];
		}

		/// <summary>
		/// Returns the number of items in the longest data series.
		/// </summary>
		/// <returns>Number of items in the longest data series</returns>
		// Token: 0x0600E831 RID: 59441 RVA: 0x003409DC File Offset: 0x0033EBDC
		public int GetMaxItemsCount()
		{
			int num = 0;
			for (int i = 0; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i];
				int count = chartSeries.Items.Count;
				if (count > num)
				{
					num = count;
				}
			}
			return num;
		}

		/// <summary>
		/// Removes data binding links from series
		/// </summary>
		// Token: 0x0600E832 RID: 59442 RVA: 0x00340A18 File Offset: 0x0033EC18
		public void ClearDataBoundState()
		{
			foreach (ChartSeries chartSeries in this)
			{
				chartSeries.ClearDataBoundState();
			}
		}

		/// <summary>
		/// Gets all series related to the given Y ChartAxis
		/// </summary>
		/// <param name="yAxisType">YAxisType(Primary, Secondary)</param>
		/// <returns>All series related to the given Y ChartAxis</returns>
		// Token: 0x0600E833 RID: 59443 RVA: 0x00340A60 File Offset: 0x0033EC60
		public ChartSeriesCollection GetFilteredSeriesByYAxis(ChartYAxisType yAxisType)
		{
			ChartSeriesCollection chartSeriesCollection = new ChartSeriesCollection(this.chartSeriesCollectionParent);
			for (int i = 0; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i];
				if (chartSeries.Type == ChartSeriesType.Pie)
				{
					if (yAxisType != ChartYAxisType.Secondary)
					{
						chartSeriesCollection.Add(chartSeries);
					}
				}
				else if (chartSeries.YAxisType == yAxisType)
				{
					chartSeriesCollection.Add(chartSeries);
				}
			}
			return chartSeriesCollection;
		}

		/// <summary>
		/// Gets the minimal item value of all series.
		/// </summary>
		/// <returns>Minimal item value of all series</returns>
		// Token: 0x0600E834 RID: 59444 RVA: 0x00340ABC File Offset: 0x0033ECBC
		public double GetMinYValue()
		{
			double num = double.PositiveInfinity;
			double[] array = new double[]
			{
				this.GetMinStackedValue(ChartSeriesType.StackedBar),
				this.GetMinStacked100Value(ChartSeriesType.StackedBar100),
				this.GetMinStackedValue(ChartSeriesType.StackedArea),
				this.GetMinStacked100Value(ChartSeriesType.StackedArea100),
				this.GetMinStackedValue(ChartSeriesType.StackedSplineArea),
				this.GetMinStacked100Value(ChartSeriesType.StackedSplineArea100),
				this.GetMinStackedValue(ChartSeriesType.StackedLine),
				this.GetMinStackedValue(ChartSeriesType.StackedSpline)
			};
			Array.Sort<double>(array);
			for (int i = 0; i < base.Count; i++)
			{
				ChartSeries chartSeries = this[i];
				if (!chartSeries.IsStacked)
				{
					ChartSeriesType type = chartSeries.Type;
					int count = chartSeries.Items.Count;
					for (int j = 0; j < count; j++)
					{
						ChartSeriesItem chartSeriesItem = chartSeries.Items[j];
						if (!chartSeriesItem.Empty)
						{
							ChartSeriesType chartSeriesType = type;
							if (chartSeriesType != ChartSeriesType.Gantt && chartSeriesType != ChartSeriesType.Bubble)
							{
								if (chartSeriesType != ChartSeriesType.CandleStick)
								{
									if (chartSeriesItem.YValue < num)
									{
										num = chartSeriesItem.YValue;
									}
								}
								else
								{
									if (chartSeriesItem.YValue < num)
									{
										num = chartSeriesItem.YValue;
									}
									if (chartSeriesItem.YValue2 < num)
									{
										num = chartSeriesItem.YValue2;
									}
									if (chartSeriesItem.YValue3 < num)
									{
										num = chartSeriesItem.YValue3;
									}
									if (chartSeriesItem.YValue4 < num)
									{
										num = chartSeriesItem.YValue4;
									}
								}
							}
							else
							{
								if (chartSeriesItem.YValue < num)
								{
									num = chartSeriesItem.YValue;
								}
								if (chartSeriesItem.YValue2 < num)
								{
									num = chartSeriesItem.YValue2;
								}
							}
						}
					}
				}
			}
			if (array[0] >= num)
			{
				return num;
			}
			return array[0];
		}

		/// <summary>
		/// Gets the maximal item value of all series.
		/// </summary>
		/// <returns>Maximal item value of all series</returns>
		// Token: 0x0600E835 RID: 59445 RVA: 0x00340C48 File Offset: 0x0033EE48
		public double GetMaxYValue()
		{
			double num = double.NegativeInfinity;
			double[] array = new double[]
			{
				this.GetMaxStackedValue(ChartSeriesType.StackedArea),
				this.GetMaxStacked100Value(),
				this.GetMaxStackedValue(ChartSeriesType.StackedBar),
				this.GetMaxStacked100Value(),
				this.GetMaxStackedValue(ChartSeriesType.StackedSplineArea),
				this.GetMaxStacked100Value(),
				this.GetMaxStackedValue(ChartSeriesType.StackedLine),
				this.GetMaxStacked100Value(),
				this.GetMaxStackedValue(ChartSeriesType.StackedSpline)
			};
			Array.Sort<double>(array);
			foreach (ChartSeries chartSeries in this)
			{
				if (!ChartSeriesCollection.Stacked(chartSeries))
				{
					ChartSeriesType type = chartSeries.Type;
					foreach (ChartSeriesItem chartSeriesItem in chartSeries.Items)
					{
						if (!chartSeriesItem.Empty)
						{
							ChartSeriesType chartSeriesType = type;
							if (chartSeriesType != ChartSeriesType.Gantt && chartSeriesType != ChartSeriesType.Bubble)
							{
								if (chartSeriesType != ChartSeriesType.CandleStick)
								{
									if (chartSeriesItem.YValue > num)
									{
										num = chartSeriesItem.YValue;
									}
								}
								else
								{
									if (chartSeriesItem.YValue > num)
									{
										num = chartSeriesItem.YValue;
									}
									if (chartSeriesItem.YValue2 > num)
									{
										num = chartSeriesItem.YValue2;
									}
									if (chartSeriesItem.YValue3 > num)
									{
										num = chartSeriesItem.YValue3;
									}
									if (chartSeriesItem.YValue4 > num)
									{
										num = chartSeriesItem.YValue4;
									}
								}
							}
							else
							{
								if (chartSeriesItem.YValue > num)
								{
									num = chartSeriesItem.YValue;
								}
								if (chartSeriesItem.YValue2 > num)
								{
									num = chartSeriesItem.YValue2;
								}
							}
						}
					}
				}
			}
			if (array[8] <= num)
			{
				return num;
			}
			return array[8];
		}

		/// <summary>
		/// Load ViewState
		/// </summary>
		/// <param name="state">ViewState with data</param>
		// Token: 0x0600E836 RID: 59446 RVA: 0x00340E20 File Offset: 0x0033F020
		protected override void LoadViewState(object state)
		{
			if (state != null)
			{
				Pair pair = state as Pair;
				if (pair != null)
				{
					int num = (int)pair.First;
					object[] array = (object[])pair.Second;
					base.Clear();
					foreach (object obj in array)
					{
						ChartSeries chartSeries = new ChartSeries(this);
						((IChartingStateManager)chartSeries).TrackViewState();
						((IChartingStateManager)chartSeries).LoadViewState(obj);
						this.Add(chartSeries);
					}
				}
			}
		}

		/// <summary>
		/// Parent element
		/// </summary>
		// Token: 0x0400428C RID: 17036
		private Chart chartSeriesCollectionParent;
	}
}
