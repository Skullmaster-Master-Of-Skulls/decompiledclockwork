using System;
using System.Drawing;
using System.Web.UI.WebControls;

namespace Telerik.Web.UI.GridExcelBuilder
{
	/// <summary>
	/// Utilily class. Provides helpful methods for ExcelML units conversion.
	/// </summary>
	// Token: 0x02001B2D RID: 6957
	public static class Utils
	{
		/// <summary>
		/// Converts Color object to HTML color string
		/// </summary>
		/// <param name="color">Color object</param>
		/// <returns>HTML-coded color string</returns>
		// Token: 0x06010D52 RID: 68946 RVA: 0x003BC0B0 File Offset: 0x003BA2B0
		public static string ConvertColor(Color color)
		{
			return string.Format("#{0}", color.ToArgb().ToString("X").Remove(0, 2));
		}

		/// <summary>
		/// Converts Unit values to point (UnitType.Point)
		/// </summary>
		/// <param name="unit">Unit value</param>
		/// <returns>Point value (double)</returns>
		// Token: 0x06010D53 RID: 68947 RVA: 0x003BC0E4 File Offset: 0x003BA2E4
		public static double ConvertUnitsToPoints(Unit unit)
		{
			double num = 0.0;
			if (unit.Value != 0.0)
			{
				switch (unit.Type)
				{
				case UnitType.Pixel:
					num = unit.Value * 0.75;
					break;
				case UnitType.Point:
					num = unit.Value;
					break;
				case UnitType.Pica:
					num = unit.Value * 12.0;
					break;
				case UnitType.Inch:
					num = unit.Value * 72.0;
					break;
				case UnitType.Mm:
					num = unit.Value * 2.83464566929;
					break;
				case UnitType.Cm:
					num = unit.Value * 28.3464566929;
					break;
				case UnitType.Percentage:
				case UnitType.Em:
				case UnitType.Ex:
					throw new NotSupportedException("Relative units (Ex, Em, Percentage) are not supported. Please use absolute units instead.");
				}
			}
			return num;
		}

		/// <summary>
		/// Converts ASP.NET HorizontalAlign to ExcelML HorizontalAlignmentType
		/// </summary>
		/// <param name="horizontalAlign">HorizontalAlign value</param>
		/// <returns>HorizontalAlignmentType value</returns>
		// Token: 0x06010D54 RID: 68948 RVA: 0x003BC1C0 File Offset: 0x003BA3C0
		public static HorizontalAlignmentType ConvertHorizontalAlign(HorizontalAlign horizontalAlign)
		{
			HorizontalAlignmentType horizontalAlignmentType;
			switch (horizontalAlign)
			{
			case HorizontalAlign.Left:
				horizontalAlignmentType = HorizontalAlignmentType.Left;
				break;
			case HorizontalAlign.Center:
				horizontalAlignmentType = HorizontalAlignmentType.Center;
				break;
			case HorizontalAlign.Right:
				horizontalAlignmentType = HorizontalAlignmentType.Right;
				break;
			case HorizontalAlign.Justify:
				horizontalAlignmentType = HorizontalAlignmentType.Fill;
				break;
			default:
				horizontalAlignmentType = HorizontalAlignmentType.Automatic;
				break;
			}
			return horizontalAlignmentType;
		}
	}
}
