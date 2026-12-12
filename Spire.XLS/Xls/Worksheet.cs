using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using Spire.Xls.Collections;
using Spire.Xls.Core.Spreadsheet;
using Spire.Xls.Core.Spreadsheet.Security;

namespace Spire.Xls
{
	// Token: 0x0200004C RID: 76
	public class Worksheet : XlsWorksheet
	{
		// Token: 0x06000510 RID: 1296 RVA: 0x00029B04 File Offset: 0x00028B04
		internal Worksheet(spr\u2158 A_0, object A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00029B19 File Offset: 0x00028B19
		internal Worksheet(spr\u2158 A_0, object A_1, sprἛ A_2, ExcelParseOptions A_3, bool A_4, Dictionary<int, int> A_5, IDecryptor A_6)
			: base(A_0, A_1, A_2, A_3, A_4, A_5, A_6)
		{
		}

		/// <summary>
		/// Finds the cell with the input number.
		/// </summary>
		/// <param name="doubleValue">Double value to search for.</param>
		/// <param name="formulaValue">Indicates if includes formula value.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x06000512 RID: 1298 RVA: 0x00029B2C File Offset: 0x00028B2C
		public CellRange[] FindAllNumber(double doubleValue, bool formulaValue)
		{
			if (formulaValue)
			{
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0023;
					}
				}
				IL_0023:
				if (false)
				{
				}
				return base.FindAll(doubleValue, FindType.Number | FindType.FormulaValue);
			}
			return base.FindAll(doubleValue, FindType.Number);
		}

		/// <summary>
		/// Finds the cell with the input string.
		/// </summary>
		/// <param name="stringValue">String value to search for.</param>
		/// <param name="formula">Indicates if includes formula.</param>
		/// <param name="formulaValue">Indicates if includes formula value.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x06000513 RID: 1299 RVA: 0x00029B80 File Offset: 0x00028B80
		public CellRange[] FindAllString(string stringValue, bool formula, bool formulaValue)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0097;
			}
			if (false)
			{
			}
			FindType findType;
			for (;;)
			{
				findType = FindType.Text;
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (formula)
						{
							num = 1;
							continue;
						}
						goto IL_0074;
					case 1:
						findType |= FindType.Formula | FindType.FormulaStringValue;
						num = 2;
						continue;
					case 2:
						goto IL_0074;
					case 3:
						if (formulaValue)
						{
							num = 5;
							continue;
						}
						goto IL_0097;
					case 4:
						goto IL_0072;
					case 5:
						findType |= FindType.FormulaValue;
						num = 4;
						continue;
					}
					break;
					IL_0074:
					num = 3;
				}
			}
			IL_0072:
			IL_0097:
			return base.FindAll(stringValue, findType);
		}

		/// <summary>
		/// Finds the cell with the input date time.
		/// </summary>
		/// <param name="dateTimeValue">Datetime value to search for.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x06000514 RID: 1300 RVA: 0x00029C2C File Offset: 0x00028C2C
		public CellRange[] FindAllDateTime(DateTime dateTimeValue)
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
			return base.FindAll(dateTimeValue);
		}

		/// <summary>
		/// Finds the cell with the input time span.
		/// </summary>
		/// <param name="timeSpanValue">Time span value to search for.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x06000515 RID: 1301 RVA: 0x00029C70 File Offset: 0x00028C70
		public CellRange[] FindAllTimeSpan(TimeSpan timeSpanValue)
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
			return base.FindAll(timeSpanValue);
		}

		/// <summary>
		/// Finds the cell with the input bool.
		/// </summary>
		/// <param name="boolValue">Bool value to search for.</param>
		/// <returns>Found ranges.</returns>
		// Token: 0x06000516 RID: 1302 RVA: 0x00029CB4 File Offset: 0x00028CB4
		public CellRange[] FindAllBool(bool boolValue)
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
			return base.FindAll(boolValue).ToArray();
		}

		/// <summary>
		/// Finds the cell with the input bool.
		/// </summary>
		/// <param name="boolValue">Bool value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x06000517 RID: 1303 RVA: 0x00029CFC File Offset: 0x00028CFC
		public CellRange FindBool(bool boolValue)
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
			return base.FindOne(boolValue) as CellRange;
		}

		/// <summary>
		/// Finds the cell with the input double.
		/// </summary>
		/// <param name="doubleValue">Double value to search for.</param>
		/// <param name="formulaValue">Indicates if includes formula value.</param>
		/// <returns>Found range.</returns>
		// Token: 0x06000518 RID: 1304 RVA: 0x00029D44 File Offset: 0x00028D44
		public CellRange FindNumber(double doubleValue, bool formulaValue)
		{
			if (formulaValue)
			{
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0023;
					}
				}
				IL_0023:
				if (false)
				{
				}
				return base.FindOne(doubleValue, FindType.Number | FindType.FormulaValue) as CellRange;
			}
			return base.FindOne(doubleValue, FindType.Number) as CellRange;
		}

		/// <summary>
		/// Finds the cell with the input string.
		/// </summary>
		/// <param name="stringValue">String value to search for.</param>
		/// <param name="formula">Indicates whether includes formula.</param>
		/// <param name="formulaValue">Indicates whether includes formula value.</param>
		/// <returns>Found range.</returns>
		// Token: 0x06000519 RID: 1305 RVA: 0x00029DA4 File Offset: 0x00028DA4
		public CellRange FindString(string stringValue, bool formula, bool formulaValue)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0097;
			}
			if (false)
			{
			}
			FindType findType;
			for (;;)
			{
				findType = FindType.Text;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006A;
					case 1:
						if (formula)
						{
							num = 3;
							continue;
						}
						goto IL_0074;
					case 2:
						goto IL_0074;
					case 3:
						findType |= FindType.Formula | FindType.FormulaStringValue;
						num = 2;
						continue;
					case 4:
						if (formulaValue)
						{
							num = 5;
							continue;
						}
						goto IL_0097;
					case 5:
						findType |= FindType.FormulaValue;
						num = 0;
						continue;
					}
					break;
					IL_0074:
					num = 4;
				}
			}
			IL_006A:
			if (true)
			{
			}
			IL_0097:
			return base.FindOne(stringValue, findType) as CellRange;
		}

		/// <summary>
		/// Finds the cell with the input date time.
		/// </summary>
		/// <param name="dateTimeValue">DateTime value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x0600051A RID: 1306 RVA: 0x00029E58 File Offset: 0x00028E58
		public CellRange FindDateTime(DateTime dateTimeValue)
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
			return base.FindOne(dateTimeValue) as CellRange;
		}

		/// <summary>
		/// Finds the cell with the input time span.
		/// </summary>
		/// <param name="timeSpanValue">Time span value to search for.</param>
		/// <returns>Found range.</returns>
		// Token: 0x0600051B RID: 1307 RVA: 0x00029EA0 File Offset: 0x00028EA0
		public CellRange FindTimeSpan(TimeSpan timeSpanValue)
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
			return base.FindOne(timeSpanValue) as CellRange;
		}

		/// <summary>
		/// Copy data from specified worksheet.
		/// </summary>
		/// <param name="worksheet">worksheet object</param>
		// Token: 0x0600051C RID: 1308 RVA: 0x00029EE8 File Offset: 0x00028EE8
		public void CopyFrom(Worksheet worksheet)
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
			base.ᜀ(worksheet, null, null, null, WorksheetCopyType.CopyAll);
		}

		/// <summary>
		/// Copys data from a source range to a destination range. 
		/// </summary>
		/// <param name="sourceRange">Source range.</param>
		/// <param name="destRange">Destination range.</param>
		// Token: 0x0600051D RID: 1309 RVA: 0x00029F34 File Offset: 0x00028F34
		public void Copy(CellRange sourceRange, CellRange destRange)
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
			base.CopyRange(destRange, sourceRange);
		}

		/// <summary>
		/// Copys data from a source range to a destination range. 
		/// </summary>
		/// <param name="sourceRange">Source range.</param>
		/// <param name="destRange">Destination range.</param>
		/// <param name="copyStyle">Indicates whether copys styles.</param>
		// Token: 0x0600051E RID: 1310 RVA: 0x00029F78 File Offset: 0x00028F78
		public void Copy(CellRange sourceRange, CellRange destRange, bool copyStyle)
		{
			CopyRangeOptions copyRangeOptions;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0059:
				copyRangeOptions = CopyRangeOptions.CopyStyles;
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_0038;
			}
			for (;;)
			{
				IL_001E:
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					if (copyStyle)
					{
						num = 2;
						continue;
					}
					goto IL_0065;
				case 1:
					goto IL_0063;
				case 2:
					goto IL_0057;
				}
				goto IL_0038;
			}
			IL_0057:
			goto IL_0059;
			IL_0063:
			IL_0065:
			base.ᜁ(destRange, sourceRange, copyRangeOptions);
			return;
			IL_0038:
			copyRangeOptions = CopyRangeOptions.None;
			num = 0;
			goto IL_001E;
		}

		/// <summary>
		/// Copys data from a source range to a destination range. 
		/// </summary>
		/// <param name="sourceRange">Source range.</param>
		/// <param name="destRange">Destination range</param>
		/// <param name="copyStyle">Indicates whether copy styles.</param>
		/// <param name="updateReference">Indicates whether update reference ranges.</param>
		/// <param name="ignoreSize">Indicates whether check range sizes.</param>
		// Token: 0x0600051F RID: 1311 RVA: 0x00029FF4 File Offset: 0x00028FF4
		public void Copy(CellRange sourceRange, CellRange destRange, bool copyStyle, bool updateReference, bool ignoreSize)
		{
			CopyRangeOptions copyRangeOptions;
			for (;;)
			{
				IL_0044:
				copyRangeOptions = CopyRangeOptions.None;
				int num = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							copyRangeOptions = CopyRangeOptions.CopyStyles;
							num = 2;
							continue;
						case 1:
							copyRangeOptions = copyRangeOptions | CopyRangeOptions.UpdateFormulas | CopyRangeOptions.UpdateMerges;
							num = 4;
							continue;
						case 2:
							goto IL_00AF;
						case 3:
							if (true)
							{
							}
							if (copyStyle)
							{
								num = 0;
								continue;
							}
							goto IL_00AF;
						case 4:
							goto IL_0063;
						case 5:
							if (updateReference)
							{
								num = 1;
								continue;
							}
							goto IL_0063;
						case 6:
							goto IL_0075;
						case 7:
							goto IL_0081;
						}
						goto IL_0044;
						IL_0063:
						num = 6;
						continue;
						IL_00AF:
						num = 5;
						continue;
					}
					IL_0075:
					if (!ignoreSize)
					{
						goto IL_00CB;
					}
					num = 7;
				}
			}
			IL_0081:
			base.ᜀ(destRange, sourceRange, copyRangeOptions);
			return;
			IL_00CB:
			base.ᜁ(destRange, sourceRange, copyRangeOptions);
		}

		/// <summary>
		/// Copy data from source range to destination worksheet.
		/// </summary>
		/// <param name="sourceRange">Source range.</param>
		/// <param name="worksheet">Destination worksheet</param>
		/// <param name="destRow">Row index of destination worksheet.</param>
		/// <param name="destColumn">Column index of destination worksheet.</param>
		// Token: 0x06000520 RID: 1312 RVA: 0x0002A0D8 File Offset: 0x000290D8
		public void Copy(CellRange sourceRange, Worksheet worksheet, int destRow, int destColumn)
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
			base.ᜁ(worksheet[destRow, destColumn], sourceRange, CopyRangeOptions.All);
		}

		/// <summary>
		/// Copy data from source range to destination worksheet.
		/// </summary>
		/// <param name="sourceRange">Source range</param>
		/// <param name="worksheet">Destination worksheet.</param>
		/// <param name="destRow">Row index of destination worksheet.</param>
		/// <param name="destColumn">Column index of destination worksheet.</param>
		/// <param name="copyStyle">Indicates whehter copy styles.</param>
		// Token: 0x06000521 RID: 1313 RVA: 0x0002A128 File Offset: 0x00029128
		public void Copy(CellRange sourceRange, Worksheet worksheet, int destRow, int destColumn, bool copyStyle)
		{
			if (true)
			{
			}
			CopyRangeOptions copyRangeOptions;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005A:
				copyRangeOptions = CopyRangeOptions.CopyStyles;
				num = 2;
				break;
			default:
				if (false)
				{
				}
				goto IL_0038;
			}
			for (;;)
			{
				IL_0026:
				switch (num)
				{
				case 0:
					if (copyStyle)
					{
						num = 1;
						continue;
					}
					goto IL_0066;
				case 1:
					goto IL_0058;
				case 2:
					goto IL_0064;
				}
				goto IL_0038;
			}
			IL_0058:
			goto IL_005A;
			IL_0064:
			IL_0066:
			base.ᜁ(worksheet[destRow, destColumn], sourceRange, copyRangeOptions);
			return;
			IL_0038:
			copyRangeOptions = CopyRangeOptions.None;
			num = 0;
			goto IL_0026;
		}

		/// <summary>
		/// Copy data from source range to destination worksheet.
		/// </summary>
		/// <param name="sourceRange">Source range</param>
		/// <param name="worksheet">Destination worksheet.</param>
		/// <param name="destRow">Row index of destination worksheet.</param>
		/// <param name="destColumn">Column index of destination worksheet.</param>
		/// <param name="copyStyle">Indicates whehter copy styles.</param>
		/// <param name="updateRerence">Indicates whether update reference range.</param>
		// Token: 0x06000522 RID: 1314 RVA: 0x0002A1B0 File Offset: 0x000291B0
		public void Copy(CellRange sourceRange, Worksheet worksheet, int destRow, int destColumn, bool copyStyle, bool updateRerence)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0098;
			}
			if (false)
			{
			}
			CopyRangeOptions copyRangeOptions;
			for (;;)
			{
				copyRangeOptions = CopyRangeOptions.None;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						copyRangeOptions = copyRangeOptions | CopyRangeOptions.UpdateFormulas | CopyRangeOptions.UpdateMerges;
						num = 1;
						continue;
					case 1:
						goto IL_006C;
					case 2:
						goto IL_006E;
					case 3:
						if (copyStyle)
						{
							num = 5;
							continue;
						}
						goto IL_006E;
					case 4:
						if (updateRerence)
						{
							num = 0;
							continue;
						}
						goto IL_0098;
					case 5:
						if (true)
						{
						}
						copyRangeOptions = CopyRangeOptions.CopyStyles;
						num = 2;
						continue;
					}
					break;
					IL_006E:
					num = 4;
				}
			}
			IL_006C:
			IL_0098:
			base.ᜁ(worksheet[destRow, destColumn], sourceRange, copyRangeOptions);
		}

		/// <summary>
		/// Move data from source range to destination range.
		/// </summary>
		/// <param name="sourceRange">Source range.</param>
		/// <param name="destRange">Destination range.</param>
		// Token: 0x06000523 RID: 1315 RVA: 0x0002A268 File Offset: 0x00029268
		public void Move(CellRange sourceRange, CellRange destRange)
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
			base.ᜀ(destRange, sourceRange, CopyRangeOptions.All, false);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0002A2B0 File Offset: 0x000292B0
		public void Move(CellRange sourceRange, CellRange destRange, bool updateReference, bool copyStyle)
		{
			CopyRangeOptions copyRangeOptions;
			for (;;)
			{
				IL_0000:
				if (true)
				{
				}
				for (;;)
				{
					copyRangeOptions = CopyRangeOptions.None;
					int num = 4;
					for (;;)
					{
						CopyRangeOptions copyRangeOptions2;
						switch (num)
						{
						case 0:
							copyRangeOptions2 = CopyRangeOptions.None;
							goto IL_006D;
						case 1:
							copyRangeOptions2 = CopyRangeOptions.UpdateFormulas | CopyRangeOptions.UpdateMerges;
							goto IL_006D;
						case 2:
							num = 0;
							continue;
						case 3:
							goto IL_0076;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0000;
							default:
								if (false)
								{
								}
								if (!updateReference)
								{
									num = 2;
									continue;
								}
								num = 1;
								continue;
							}
							break;
						}
						break;
						IL_006D:
						copyRangeOptions = copyRangeOptions2;
						num = 3;
					}
				}
			}
			IL_0076:
			copyRangeOptions |= (copyStyle ? CopyRangeOptions.CopyStyles : CopyRangeOptions.None);
			base.ᜀ(destRange, sourceRange, copyRangeOptions, false);
		}

		/// <summary>
		/// Exports worksheet data into a DataTable.
		/// </summary>
		/// <param name="range">Range to export.</param>
		/// <param name="exportColumnNames">Indicates if export column name.</param>
		/// <returns>exported datatable</returns>
		// Token: 0x06000525 RID: 1317 RVA: 0x0002A358 File Offset: 0x00029358
		public DataTable ExportDataTable(CellRange range, bool exportColumnNames)
		{
			ExportDataTableOptions exportDataTableOptions;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0059:
				exportDataTableOptions = ExportDataTableOptions.ColumnNames;
				num = 2;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				goto IL_0038;
			}
			for (;;)
			{
				IL_0026:
				switch (num)
				{
				case 0:
					if (exportColumnNames)
					{
						num = 1;
						continue;
					}
					goto IL_0065;
				case 1:
					goto IL_0057;
				case 2:
					goto IL_0063;
				}
				goto IL_0038;
			}
			IL_0057:
			goto IL_0059;
			IL_0063:
			IL_0065:
			return base.ᜀ(range, exportDataTableOptions);
			IL_0038:
			exportDataTableOptions = ExportDataTableOptions.None;
			num = 0;
			goto IL_0026;
		}

		/// <summary>
		/// Exports worksheet data into a DataTable.
		/// </summary>
		/// <param name="range">Range to export.</param>
		/// <param name="exportColumnNames">Indicates if export column name.</param>
		/// <param name="computedFormulaValue">Indicates wheter compute formula value.</param>
		/// <returns>exported datatable</returns>
		// Token: 0x06000526 RID: 1318 RVA: 0x0002A3D4 File Offset: 0x000293D4
		public DataTable ExportDataTable(CellRange range, bool exportColumnNames, bool computedFormulaValue)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0096;
			}
			if (false)
			{
			}
			ExportDataTableOptions exportDataTableOptions;
			for (;;)
			{
				exportDataTableOptions = ExportDataTableOptions.None;
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						exportDataTableOptions |= ExportDataTableOptions.ComputedFormulaValues;
						num = 5;
						continue;
					case 1:
						if (exportColumnNames)
						{
							num = 3;
							continue;
						}
						goto IL_006B;
					case 2:
						goto IL_006B;
					case 3:
						exportDataTableOptions |= ExportDataTableOptions.ColumnNames;
						num = 2;
						continue;
					case 4:
						if (computedFormulaValue)
						{
							num = 0;
							continue;
						}
						goto IL_0096;
					case 5:
						goto IL_0069;
					}
					break;
					IL_006B:
					if (true)
					{
					}
					num = 4;
				}
			}
			IL_0069:
			IL_0096:
			return base.ᜀ(range, exportDataTableOptions);
		}

		/// <summary>
		/// Exports worksheet data into a DataTable
		/// </summary>
		/// <param name="firstRow">Row of first cell.</param>
		/// <param name="firstColumn">Column of first cell.</param>
		/// <param name="maxRows">Maximun rows to export.</param>
		/// <param name="maxColumns">Maximun columns to export.</param>
		/// <param name="exportColumnNames">Indicates if export column name.</param>
		/// <returns>Exported datatable.</returns>
		// Token: 0x06000527 RID: 1319 RVA: 0x0002A480 File Offset: 0x00029480
		public DataTable ExportDataTable(int firstRow, int firstColumn, int maxRows, int maxColumns, bool exportColumnNames)
		{
			ExportDataTableOptions exportDataTableOptions;
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0052:
				exportDataTableOptions = ExportDataTableOptions.ColumnNames;
				if (true)
				{
				}
				num = 0;
				break;
			default:
				if (false)
				{
				}
				goto IL_0030;
			}
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					goto IL_0064;
				case 1:
					goto IL_0050;
				case 2:
					if (exportColumnNames)
					{
						num = 1;
						continue;
					}
					goto IL_0066;
				}
				goto IL_0030;
			}
			IL_0050:
			goto IL_0052;
			IL_0064:
			IL_0066:
			return base.ᜀ(firstRow, firstColumn, maxRows, maxColumns, exportDataTableOptions);
			IL_0030:
			exportDataTableOptions = ExportDataTableOptions.None;
			num = 2;
			goto IL_001E;
		}

		/// <summary>
		/// Intersects two ranges.
		/// </summary>
		/// <param name="range1">First range.</param>
		/// <param name="range2">Second range.</param>
		/// <returns>Intersection of two ranges</returns>
		// Token: 0x06000528 RID: 1320 RVA: 0x0002A500 File Offset: 0x00029500
		public CellRange GetIntersectRanges(CellRange range1, CellRange range2)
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
			return base.IntersectRanges(range1, range2) as CellRange;
		}

		/// <summary>
		/// Combines a range of cells into a single cell. 
		/// </summary>
		/// <param name="range1">First range.</param>
		/// <param name="range2">Second range.</param>
		/// <returns>Merged ranges</returns>
		// Token: 0x06000529 RID: 1321 RVA: 0x0002A548 File Offset: 0x00029548
		public CellRange Merge(CellRange range1, CellRange range2)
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
			return base.MergeRanges(range1, range2) as CellRange;
		}

		/// <summary>
		/// Sets default style for column.
		/// </summary>
		/// <param name="columnIndex">Column index.</param>
		/// <param name="defaultStyle">Default style.</param>
		// Token: 0x0600052A RID: 1322 RVA: 0x0002A590 File Offset: 0x00029590
		public void SetDefaultColumnStyle(int columnIndex, CellStyle defaultStyle)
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
			base.SetDefaultColumnStyle(columnIndex, defaultStyle.Wrapped);
		}

		/// <summary>
		/// Sets default style for column.
		/// </summary>
		/// <param name="firstColumnIndex">First column index.</param>
		/// <param name="lastColumnIndex">Last column index.</param>
		/// <param name="defaultStyle">Default style.</param>
		// Token: 0x0600052B RID: 1323 RVA: 0x0002A5D8 File Offset: 0x000295D8
		public void SetDefaultColumnStyle(int firstColumnIndex, int lastColumnIndex, CellStyle defaultStyle)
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
			base.SetDefaultColumnStyle(firstColumnIndex, lastColumnIndex, defaultStyle.Wrapped);
		}

		/// <summary>
		/// Sets default style for row.
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <param name="defaultStyle">Default style.</param>
		// Token: 0x0600052C RID: 1324 RVA: 0x0002A624 File Offset: 0x00029624
		public void SetDefaultRowStyle(int rowIndex, CellStyle defaultStyle)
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
			base.SetDefaultRowStyle(rowIndex, defaultStyle.Wrapped);
		}

		/// <summary>
		/// Sets default style for row.
		/// </summary>
		/// <param name="firstRowIndex">First row index.</param>
		/// <param name="lastRowIndex">Last row index.</param>
		/// <param name="defaultStyle">Default style.</param>
		// Token: 0x0600052D RID: 1325 RVA: 0x0002A66C File Offset: 0x0002966C
		public void SetDefaultRowStyle(int firstRowIndex, int lastRowIndex, CellStyle defaultStyle)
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
			base.SetDefaultRowStyle(firstRowIndex, lastRowIndex, defaultStyle.Wrapped);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0002A6B8 File Offset: 0x000296B8
		public new CellStyle GetDefaultColumnStyle(int columnIndex)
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
			return new CellStyle(base.GetDefaultColumnStyle(columnIndex));
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0002A700 File Offset: 0x00029700
		public new CellStyle GetDefaultRowStyle(int rowIndex)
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
			return new CellStyle(base.GetDefaultColumnStyle(rowIndex));
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0002A748 File Offset: 0x00029748
		public void RemoveMergedCells(CellRange range)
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
			base.RemoveMergedCells(range);
		}

		/// <summary>
		/// Removes range from list.
		/// </summary>
		/// <param name="range">Specified range.</param>
		// Token: 0x06000531 RID: 1329 RVA: 0x0002A78C File Offset: 0x0002978C
		public void RemoveRange(CellRange range)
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
			base.FreeRange(range);
		}

		/// <summary>
		/// Removes range from list.
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <param name="columnIndex">Column index.</param>
		// Token: 0x06000532 RID: 1330 RVA: 0x0002A7D0 File Offset: 0x000297D0
		public void RemoveRange(int rowIndex, int columnIndex)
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
			base.FreeRange(rowIndex, columnIndex);
		}

		/// <summary>
		/// Freezes panes at the specified cell in the worksheet. 
		/// </summary>
		/// <param name="rowIndex">Row index.</param>
		/// <param name="columnIndex">Column index.</param>
		// Token: 0x06000533 RID: 1331 RVA: 0x0002A814 File Offset: 0x00029814
		public void FreezePanes(int rowIndex, int columnIndex)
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
			this.Range[rowIndex, columnIndex].FreezePanes();
		}

		/// <summary>
		/// Sets active cell
		/// </summary>
		/// <param name="range">Cell to activate.</param>
		// Token: 0x06000534 RID: 1332 RVA: 0x0002A864 File Offset: 0x00029864
		public void SetActiveCell(CellRange range)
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
			base.SetActiveCell(range);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0002A8A8 File Offset: 0x000298A8
		protected override void OnDispose()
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
			((IDisposable)this.Pictures).Dispose();
			base.OnDispose();
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0002A8F4 File Offset: 0x000298F4
		public new AutoFiltersCollection AutoFilters
		{
			get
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
				return (AutoFiltersCollection)base.AutoFilters;
			}
		}

		/// <summary>
		/// Returns all used cells in the worksheet. Read-only.
		/// </summary>
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x0002A93C File Offset: 0x0002993C
		public new CellRange[] Cells
		{
			get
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
				return this.AllocatedRange.Cells;
			}
		}

		/// <summary>
		/// Rrepresents all used columns on the specified worksheet. Read-only Range object.
		/// </summary>
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0002A984 File Offset: 0x00029984
		public new CellRange[] Columns
		{
			get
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
				return this.AllocatedRange.Columns;
			}
		}

		/// <summary>
		/// Returns charts collection. Read-only.
		/// </summary>
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0002A9CC File Offset: 0x000299CC
		public new WorksheetChartsCollection Charts
		{
			get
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
				return (WorksheetChartsCollection)base.Charts;
			}
		}

		/// <summary>
		/// Returns comments collection for this worksheet. Read-only.
		/// </summary>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0002AA14 File Offset: 0x00029A14
		public new CommentsCollection Comments
		{
			get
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
				return (CommentsCollection)base.Comments;
			}
		}

		/// <summary>
		/// Returns an HPageBreaks collection that represents the horizontal
		/// page breaks on the sheet.
		/// </summary>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0002AA5C File Offset: 0x00029A5C
		public new HPageBreaksCollection HPageBreaks
		{
			get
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
				return (HPageBreaksCollection)base.HPageBreaks;
			}
		}

		/// <summary>
		/// Collection of all worksheet's hyperlinks.
		/// </summary>
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0002AAA4 File Offset: 0x00029AA4
		public new HyperLinksCollection HyperLinks
		{
			get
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
				return (HyperLinksCollection)base.HyperLinks;
			}
		}

		/// <summary>
		/// Returns a PageSetup object that contains all the page setup settings
		/// for the specified object. Read-only.
		/// </summary>
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0002AAEC File Offset: 0x00029AEC
		public new PageSetup PageSetup
		{
			get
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
				return (PageSetup)base.PageSetup;
			}
		}

		/// <summary>
		/// Pictures collection. Read-only.
		/// </summary>
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0002AB34 File Offset: 0x00029B34
		public new PicturesCollection Pictures
		{
			get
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
				return (PicturesCollection)base.Pictures;
			}
		}

		/// <summary>
		/// Returns a Range object that represents the used range on the
		/// specified worksheet. Read-only.
		/// </summary>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0002AB7C File Offset: 0x00029B7C
		public new CellRange Range
		{
			get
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
				return this.AllocatedRange;
			}
		}

		/// <summary>
		/// Represents all the rows on the specified worksheet. Read-only Range object.
		/// </summary>
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0002ABC0 File Offset: 0x00029BC0
		public new CellRange[] Rows
		{
			get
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
				return this.AllocatedRange.Rows;
			}
		}

		/// <summary>
		/// Returns a VPageBreaks collection that represents the vertical page
		/// breaks on the sheet. Read-only.
		/// </summary>
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0002AC08 File Offset: 0x00029C08
		public new VPageBreaksCollection VPageBreaks
		{
			get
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
				return (VPageBreaksCollection)base.VPageBreaks;
			}
		}

		/// <summary>
		/// Get cell range.
		/// </summary>
		/// <param name="row"></param>
		/// <param name="column"></param>
		/// <returns></returns>
		// Token: 0x170001CB RID: 459
		public CellRange this[int row, int column]
		{
			get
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
				return this.Range[row, column];
			}
		}

		/// <summary>
		/// Get cell range.
		/// </summary>
		/// <param name="row"></param>
		/// <param name="column"></param>
		/// <param name="lastRow"></param>
		/// <param name="lastColumn"></param>
		/// <returns></returns>
		// Token: 0x170001CC RID: 460
		public CellRange this[int row, int column, int lastRow, int lastColumn]
		{
			get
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
				return this.Range[row, column, lastRow, lastColumn];
			}
		}

		/// <summary>
		/// Get cell range.
		/// </summary>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x170001CD RID: 461
		public CellRange this[string name]
		{
			get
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
				return this.Range[name];
			}
		}

		/// <summary>
		/// Returns a Range object that represents the used range on the
		/// specified worksheet. Read-only.
		/// </summary>
		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0002AD2C File Offset: 0x00029D2C
		public new CellRange AllocatedRange
		{
			get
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
				return (CellRange)base.AllocatedRange;
			}
		}

		/// <summary>
		/// Print area of worksheet.
		/// </summary>
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0002AD74 File Offset: 0x00029D74
		public CellRange PrintRange
		{
			get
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
				return (CellRange)base.PrintArea;
			}
		}

		/// <summary>
		/// Returns all merged ranges. Read-only.
		/// </summary>
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0002ADBC File Offset: 0x00029DBC
		public new CellRange[] MergedCells
		{
			get
			{
				switch (0)
				{
				default:
				{
					CellRange[] array;
					for (;;)
					{
						IL_004F:
						base.ParseData();
						for (;;)
						{
							IL_0055:
							int num = 5;
							for (;;)
							{
								int num2;
								int num3;
								CellRange[] array2;
								switch (num)
								{
								case 0:
									goto IL_014D;
								case 1:
									if (num2 <= 0)
									{
										num = 10;
										continue;
									}
									num = 4;
									continue;
								case 2:
									num3 = 0;
									goto IL_01A3;
								case 3:
									if (array != null)
									{
										num = 8;
										continue;
									}
									goto IL_01C5;
								case 4:
									array2 = new CellRange[num2];
									goto IL_0129;
								case 5:
									if (this.\u1714 == null)
									{
										num = 9;
										continue;
									}
									num = 7;
									continue;
								case 6:
									goto IL_014D;
								case 7:
									num3 = this.\u1714.ᜅ();
									goto IL_01A3;
								case 8:
								{
									List<Rectangle> list = this.\u1714.ᜄ();
									int num4 = 0;
									num = 0;
									continue;
								}
								case 9:
									num = 2;
									continue;
								case 10:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0055;
									default:
										if (false)
										{
										}
										num = 12;
										continue;
									}
									break;
								case 11:
								{
									int num4;
									if (num4 >= num2)
									{
										num = 13;
										continue;
									}
									List<Rectangle> list;
									Rectangle rectangle = list[num4];
									XlsRange xlsRange = base.AppImplementation.ᜀ(this, rectangle.X + 1, rectangle.Y + 1, rectangle.Right + 1, rectangle.Bottom + 1);
									array[num4] = (CellRange)xlsRange;
									num4++;
									num = 6;
									continue;
								}
								case 12:
									array2 = null;
									goto IL_0129;
								case 13:
									goto IL_016C;
								}
								goto IL_004F;
								IL_0129:
								array = array2;
								num = 3;
								continue;
								IL_014D:
								num = 11;
								continue;
								IL_01A3:
								num2 = num3;
								num = 1;
							}
						}
					}
					IL_016C:
					IL_01C5:
					if (true)
					{
					}
					return array;
				}
				}
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0002AF98 File Offset: 0x00029F98
		public new Workbook Workbook
		{
			get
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
				return base.ParentWorkbook.InnerWorkBook;
			}
		}
	}
}
