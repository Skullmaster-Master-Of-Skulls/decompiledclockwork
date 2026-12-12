using System;
using System.ComponentModel;
using System.Globalization;

namespace Telerik.Charting.Styles
{
	/// <summary>
	/// Base paddings class
	/// </summary>
	// Token: 0x020017AB RID: 6059
	[TypeConverter(typeof(PaddingsConverter))]
	public class ChartPaddings : LayoutDecoratorBase
	{
		/// <summary>
		/// Creates new instance of ChartPaddings class.
		/// </summary>
		/// <param name="containerObject">Container element</param>
		// Token: 0x0600EBED RID: 60397 RVA: 0x0035A940 File Offset: 0x00358B40
		public ChartPaddings(object containerObject)
			: base(containerObject)
		{
		}

		/// <summary>
		/// Creates new instance of ChartPaddings class.
		/// </summary>
		// Token: 0x0600EBEE RID: 60398 RVA: 0x0035A949 File Offset: 0x00358B49
		public ChartPaddings()
		{
		}

		/// <summary>
		/// Creates new instance of ChartPaddings class.
		/// </summary>
		/// <param name="containerObject">Container object</param>
		/// <param name="top">Top padding in pixels or percents</param>
		/// <param name="right">Right padding in pixels or percents</param>
		/// <param name="bottom">Bottom padding in pixels or percents</param>
		/// <param name="left">Left padding in pixels or percents</param>
		// Token: 0x0600EBEF RID: 60399 RVA: 0x0035A951 File Offset: 0x00358B51
		public ChartPaddings(object containerObject, Unit top, Unit right, Unit bottom, Unit left)
			: base(containerObject, top, right, bottom, left)
		{
		}

		/// <summary>
		/// Creates new instance of ChartPaddings class.
		/// </summary>
		/// <param name="top">Top padding in pixels or percents</param>
		/// <param name="right">Right padding in pixels or percents</param>
		/// <param name="bottom">Bottom padding in pixels or percents</param>
		/// <param name="left">Left padding in pixels or percents</param>
		// Token: 0x0600EBF0 RID: 60400 RVA: 0x0035A960 File Offset: 0x00358B60
		public ChartPaddings(Unit top, Unit right, Unit bottom, Unit left)
			: base(top, right, bottom, left)
		{
		}

		/// <summary>
		/// Creates new instance of ChartPaddings class.
		/// </summary>
		/// <param name="top">Top padding in pixels</param>
		/// <param name="right">Right padding in pixels</param>
		/// <param name="bottom">Bottom padding in pixels</param>
		/// <param name="left">Left padding in pixels</param>
		// Token: 0x0600EBF1 RID: 60401 RVA: 0x0035A96D File Offset: 0x00358B6D
		public ChartPaddings(int top, int right, int bottom, int left)
			: base(top, right, bottom, left)
		{
		}

		/// <summary>
		/// Creates new instance of ChartPaddings class.
		/// </summary>
		/// <param name="margin">Value to set for all paddings</param>
		// Token: 0x0600EBF2 RID: 60402 RVA: 0x0035A97A File Offset: 0x00358B7A
		public ChartPaddings(Unit margin)
			: base(margin)
		{
		}

		/// <summary>
		/// Implicitly creates an instance of ChartPaddings class from the specified string.
		/// </summary>
		/// <param name="value">The string to parse</param>
		/// <returns>Instance of ChartPaddings class from the specified string</returns>
		// Token: 0x0600EBF3 RID: 60403 RVA: 0x0035A983 File Offset: 0x00358B83
		public static implicit operator ChartPaddings(string value)
		{
			return ChartPaddings.Parse(value, CultureInfo.CurrentCulture);
		}

		/// <summary>
		/// Converts the specified string to an instance of ChartPaddings class.
		/// </summary>
		/// <param name="value">The string to convert from.</param>
		/// <returns>Instance of ChartPaddings class from the specified string</returns>
		// Token: 0x0600EBF4 RID: 60404 RVA: 0x0035A990 File Offset: 0x00358B90
		public static ChartPaddings Parse(string value)
		{
			return ChartPaddings.Parse(value, CultureInfo.CurrentCulture);
		}

		/// <summary>
		/// Converts the specified string to an instance of ChartPaddings class.
		/// </summary>
		/// <param name="value">The string to convert from.</param>
		/// <param name="culture">Culture info</param>
		/// <returns>Instance of ChartPaddings class from the specified string</returns>
		// Token: 0x0600EBF5 RID: 60405 RVA: 0x0035A99D File Offset: 0x00358B9D
		public static ChartPaddings Parse(string value, CultureInfo culture)
		{
			return (ChartPaddings)new PaddingsConverter().ConvertFromInvariantString(value);
		}
	}
}
