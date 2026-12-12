using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using TechnoPro.Common.Public.Adapters;

namespace TechnoPro.Common.Core.DataSync
{
	// Token: 0x0200010E RID: 270
	internal static class DataSyncCourseManagerAdapter
	{
		// Token: 0x06000B0F RID: 2831 RVA: 0x00048874 File Offset: 0x00046A74
		public static IList<T> MakeItemAList<T>(this T item) where T : class
		{
			List<T> list;
			if (item != null)
			{
				(list = new List<T>()).Add(item);
			}
			else
			{
				list = new List<T>();
			}
			return list;
		}

		// Token: 0x06000B10 RID: 2832 RVA: 0x000488A4 File Offset: 0x00046AA4
		public static double GetSpecialColumnDouble(this ESpecialColumnType specialColType, DataColumnCollection columns, DataRow dr)
		{
			SpecialColumnTypeAttribute attribute = specialColType.GetAttribute<SpecialColumnTypeAttribute>();
			string[] allowedExternalColumnNames = attribute.AllowedExternalColumnNames;
			string text = ((allowedExternalColumnNames != null) ? allowedExternalColumnNames.FirstOrDefault<string>(new Func<string, bool>(columns.Contains)) : null);
			bool flag = text == null;
			double num;
			if (flag)
			{
				num = 0.0;
			}
			else
			{
				object obj = dr[text];
				bool flag2 = obj is double;
				if (flag2)
				{
					num = (double)obj;
				}
				else
				{
					double num2;
					num = ((!double.TryParse(obj.ToString(), out num2)) ? 0.0 : num2);
				}
			}
			return num;
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00048938 File Offset: 0x00046B38
		public static decimal GetSpecialColumnValueDecimal(this ESpecialColumnType specialColType, DataColumnCollection columns, DataRow dr)
		{
			SpecialColumnTypeAttribute attribute = specialColType.GetAttribute<SpecialColumnTypeAttribute>();
			string[] allowedExternalColumnNames = attribute.AllowedExternalColumnNames;
			string text = ((allowedExternalColumnNames != null) ? allowedExternalColumnNames.FirstOrDefault<string>(new Func<string, bool>(columns.Contains)) : null);
			bool flag = text == null;
			decimal num;
			if (flag)
			{
				num = 0m;
			}
			else
			{
				object obj = dr[text];
				bool flag2 = obj is decimal;
				if (flag2)
				{
					num = (decimal)obj;
				}
				else
				{
					decimal num2;
					num = ((!decimal.TryParse(obj.ToString(), out num2)) ? 0m : num2);
				}
			}
			return num;
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x000489C4 File Offset: 0x00046BC4
		public static string GetSpecialColumnValue(this ESpecialColumnType specialColType, DataColumnCollection columns, DataRow dr)
		{
			SpecialColumnTypeAttribute attribute = specialColType.GetAttribute<SpecialColumnTypeAttribute>();
			string[] allowedExternalColumnNames = attribute.AllowedExternalColumnNames;
			string text = ((allowedExternalColumnNames != null) ? allowedExternalColumnNames.FirstOrDefault<string>(new Func<string, bool>(columns.Contains)) : null);
			return (text == null) ? string.Empty : dr[text].ToString().Trim();
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00048A1C File Offset: 0x00046C1C
		public static bool DoAllSpecialColumnsExist(this DataColumnCollection columns, params ESpecialColumnType[] specialColTypes)
		{
			return specialColTypes.Select<ESpecialColumnType, SpecialColumnTypeAttribute>((ESpecialColumnType specialColType) => specialColType.GetAttribute<SpecialColumnTypeAttribute>()).All<SpecialColumnTypeAttribute>((SpecialColumnTypeAttribute attr) => attr.AllowedExternalColumnNames != null && attr.AllowedExternalColumnNames.Any<string>(new Func<string, bool>(columns.Contains)));
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x00048A74 File Offset: 0x00046C74
		public static DateTime? GetSpecialColumnValueDateTime(this ESpecialColumnType specialColType, DataColumnCollection columns, DataRow dr)
		{
			SpecialColumnTypeAttribute attribute = specialColType.GetAttribute<SpecialColumnTypeAttribute>();
			string[] allowedExternalColumnNames = attribute.AllowedExternalColumnNames;
			string text = ((allowedExternalColumnNames != null) ? allowedExternalColumnNames.FirstOrDefault<string>(new Func<string, bool>(columns.Contains)) : null);
			bool flag = text == null;
			DateTime? dateTime;
			if (flag)
			{
				dateTime = null;
			}
			else
			{
				string text2 = dr[text].ToString().Trim();
				DateTime dateTime2;
				dateTime = ((!DateTime.TryParse(text2, out dateTime2)) ? null : new DateTime?(dateTime2));
			}
			return dateTime;
		}

		// Token: 0x06000B15 RID: 2837 RVA: 0x00048AFC File Offset: 0x00046CFC
		public static TimeSpan? GetSpecialColumnValueTime(this ESpecialColumnType specialColType, DataColumnCollection columns, DataRow dr)
		{
			SpecialColumnTypeAttribute attribute = specialColType.GetAttribute<SpecialColumnTypeAttribute>();
			string[] allowedExternalColumnNames = attribute.AllowedExternalColumnNames;
			string text = ((allowedExternalColumnNames != null) ? allowedExternalColumnNames.FirstOrDefault<string>(new Func<string, bool>(columns.Contains)) : null);
			bool flag = text == null;
			TimeSpan? timeSpan;
			if (flag)
			{
				timeSpan = null;
			}
			else
			{
				string text2 = dr[text].ToString().Trim();
				bool flag2 = text2.Length < 1;
				if (flag2)
				{
					timeSpan = null;
				}
				else
				{
					string text3 = DateTime.Now.ToString("yyyy-MM-dd");
					text2 = text3 + " " + text2;
					DateTime dateTime;
					timeSpan = ((!DateTime.TryParse(text2, out dateTime)) ? null : new TimeSpan?(dateTime.TimeOfDay));
				}
			}
			return timeSpan;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00048BC8 File Offset: 0x00046DC8
		public static int GetSpecialColumnValueInt(this ESpecialColumnType specialColType, DataColumnCollection columns, DataRow dr, int defaultValue = 0)
		{
			SpecialColumnTypeAttribute attribute = specialColType.GetAttribute<SpecialColumnTypeAttribute>();
			string[] allowedExternalColumnNames = attribute.AllowedExternalColumnNames;
			string text = ((allowedExternalColumnNames != null) ? allowedExternalColumnNames.FirstOrDefault<string>(new Func<string, bool>(columns.Contains)) : null);
			bool flag = text == null;
			int num;
			if (flag)
			{
				num = defaultValue;
			}
			else
			{
				string text2 = dr[text].ToString().Trim();
				int num2;
				num = ((!int.TryParse(text2, out num2)) ? defaultValue : num2);
			}
			return num;
		}

		// Token: 0x06000B17 RID: 2839 RVA: 0x00048C38 File Offset: 0x00046E38
		public static bool GetSpecialColumnValueBool(this ESpecialColumnType specialColType, DataColumnCollection columns, DataRow dr)
		{
			SpecialColumnTypeAttribute attribute = specialColType.GetAttribute<SpecialColumnTypeAttribute>();
			string[] allowedExternalColumnNames = attribute.AllowedExternalColumnNames;
			string text = ((allowedExternalColumnNames != null) ? allowedExternalColumnNames.FirstOrDefault<string>(new Func<string, bool>(columns.Contains)) : null);
			bool flag = text == null;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				bool flag3 = columns[text].DataType == typeof(bool);
				if (flag3)
				{
					flag2 = !(dr[text] is DBNull) && (bool)dr[text];
				}
				else
				{
					string text2 = dr[text].ToString().Trim().ToLower();
					flag2 = "1yestrue".IndexOf(text2) >= 0;
				}
			}
			return flag2;
		}

		// Token: 0x06000B18 RID: 2840 RVA: 0x00048CF0 File Offset: 0x00046EF0
		public static void TrimSpacesAndEnsureNotReadOnlyForEveryCell(this DataTable t)
		{
			bool flag = t == null;
			if (!flag)
			{
				List<DataColumn> list = (from DataColumn dc in t.Columns
					where dc.DataType == typeof(string)
					select dc).ToList<DataColumn>();
				foreach (DataColumn dataColumn in list)
				{
					dataColumn.ReadOnly = false;
				}
				using (IEnumerator enumerator2 = t.Rows.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						DataRow dr = (DataRow)enumerator2.Current;
						IEnumerable<string> enumerable = list.Select<DataColumn, string>((DataColumn dc) => dc.ColumnName);
						Func<string, bool> func;
						Func<string, bool> <>9__2;
						if ((func = <>9__2) == null)
						{
							func = (<>9__2 = (string cname) => !(dr[cname] is DBNull));
						}
						foreach (string text in enumerable.Where<string>(func))
						{
							dr[text] = dr[text].ToString().Trim();
						}
					}
				}
			}
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00048E90 File Offset: 0x00047090
		public static int CompareStringsIgnoreCase(this string s1, string s2)
		{
			return (s1 ?? "").Trim().ToLower().CompareTo((s2 ?? "").Trim().ToLower());
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00048ED0 File Offset: 0x000470D0
		public static bool TryParseDayOfWeek(this string dayOfWeekStr, out DayOfWeek dow)
		{
			string s = (dayOfWeekStr ?? "").Trim().ToLower();
			List<DayOfWeekAttribute> list = ((EDayOfWeek[])Enum.GetValues(typeof(EDayOfWeek))).Select<EDayOfWeek, DayOfWeekAttribute>((EDayOfWeek g) => g.GetAttribute<DayOfWeekAttribute>()).ToList<DayOfWeekAttribute>();
			Func<string, bool> <>9__2;
			DayOfWeekAttribute dayOfWeekAttribute = list.FirstOrDefault<DayOfWeekAttribute>(delegate(DayOfWeekAttribute g)
			{
				IEnumerable<string> titlesLowerCase = g.TitlesLowerCase;
				Func<string, bool> func;
				if ((func = <>9__2) == null)
				{
					func = (<>9__2 = (string h) => h == s);
				}
				return titlesLowerCase.Any<string>(func);
			});
			dow = ((dayOfWeekAttribute != null) ? dayOfWeekAttribute.DayOfWeek : DayOfWeek.Sunday);
			return dayOfWeekAttribute != null;
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x00048F68 File Offset: 0x00047168
		public static bool AreStringsEqual(this string s1, string s2)
		{
			bool flag = s1 == null && s2 == null;
			bool flag2;
			if (flag)
			{
				flag2 = true;
			}
			else
			{
				bool flag3 = s1 == null;
				if (flag3)
				{
					flag2 = s2.Trim().Length < 1;
				}
				else
				{
					bool flag4 = s2 == null;
					if (flag4)
					{
						flag2 = s1.Trim().Length < 1;
					}
					else
					{
						flag2 = s1.Trim().Equals(s2.Trim(), StringComparison.OrdinalIgnoreCase);
					}
				}
			}
			return flag2;
		}
	}
}
