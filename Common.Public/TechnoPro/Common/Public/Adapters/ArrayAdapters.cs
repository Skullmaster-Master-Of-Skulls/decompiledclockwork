using System;
using System.Collections.Generic;
using System.Linq;

namespace TechnoPro.Common.Public.Adapters
{
	// Token: 0x020005E6 RID: 1510
	public static class ArrayAdapters
	{
		// Token: 0x060030BB RID: 12475 RVA: 0x0004233C File Offset: 0x0004053C
		public static T GetNearestItemAtRight<T>(this T[] items, T curItem, bool includeCurrent)
		{
			int num = Array.BinarySearch<T>(items, curItem);
			bool flag = num < 0;
			if (flag)
			{
				num = ~num % items.Length;
			}
			else
			{
				bool flag2 = !includeCurrent;
				if (flag2)
				{
					num = (num + 1) % items.Length;
				}
			}
			return items[num];
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x00042380 File Offset: 0x00040580
		public static string CommaSeparatedValues<T>(this IList<T> values)
		{
			string text;
			if (values != null && values.Count != 0)
			{
				text = string.Join(", ", values.Select<T, string>(delegate(T s)
				{
					T t = s;
					return t.ToString();
				}).ToArray<string>());
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x000423D8 File Offset: 0x000405D8
		public static IList<string> SplitValues(this string commaSeparatedValues)
		{
			string[] array = ((commaSeparatedValues != null) ? commaSeparatedValues.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries) : null);
			IList<string> list;
			if (array == null)
			{
				list = null;
			}
			else
			{
				list = array.Select<string, string>((string value) => value.Trim()).ToList<string>();
			}
			return list;
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x00042434 File Offset: 0x00040634
		public static IList<string> SplitValues(this string commaSeparatedValues, char separator)
		{
			string[] array = ((commaSeparatedValues != null) ? commaSeparatedValues.Split(new char[] { separator }, StringSplitOptions.RemoveEmptyEntries) : null);
			IList<string> list;
			if (array == null)
			{
				list = null;
			}
			else
			{
				list = array.Select<string, string>((string value) => value.Trim()).ToList<string>();
			}
			return list;
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x00042490 File Offset: 0x00040690
		public static List<int> SplitIntValues(this string commaSeparatedValues)
		{
			List<int> list = new List<int>();
			string[] array = commaSeparatedValues.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text in array)
			{
				int num;
				bool flag = int.TryParse(text.Trim(), out num);
				if (flag)
				{
					list.Add(num);
				}
			}
			return list;
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000424F4 File Offset: 0x000406F4
		public static string CommaSeparatedValuesWithoutSpace<T>(this IList<T> values)
		{
			string text;
			if (values != null && values.Count != 0)
			{
				text = string.Join(",", values.Select<T, string>(delegate(T s)
				{
					T t = s;
					return t.ToString();
				}).ToArray<string>());
			}
			else
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x0004254C File Offset: 0x0004074C
		public static T[] GetRangeByIndices<T>(this T[] array, int startIndex, int endInd)
		{
			return (array == null) ? new T[0] : array.GetRange<T>(startIndex, endInd - startIndex + 1);
		}

		// Token: 0x060030C2 RID: 12482 RVA: 0x00042578 File Offset: 0x00040778
		public static T[] GetRange<T>(this T[] array, int startIndex, int count)
		{
			bool flag = array == null || count < 1;
			T[] array2;
			if (flag)
			{
				array2 = new T[0];
			}
			else
			{
				T[] array3 = new T[count];
				int num = startIndex + count - 1;
				for (int i = startIndex; i <= num; i++)
				{
					array3[i - startIndex] = array[i];
				}
				array2 = array3;
			}
			return array2;
		}
	}
}
