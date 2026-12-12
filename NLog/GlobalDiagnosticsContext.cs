using System;
using System.Collections.Generic;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// Global Diagnostics Context - a dictionary structure to hold per-application-instance values.
	/// </summary>
	// Token: 0x02000069 RID: 105
	public static class GlobalDiagnosticsContext
	{
		/// <summary>
		/// Sets the Global Diagnostics Context item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x0600026B RID: 619 RVA: 0x00008E14 File Offset: 0x00007014
		public static void Set(string item, string value)
		{
			lock (GlobalDiagnosticsContext.dict)
			{
				GlobalDiagnosticsContext.dict[item] = value;
			}
		}

		/// <summary>
		/// Sets the Global Diagnostics Context item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x0600026C RID: 620 RVA: 0x00008E5C File Offset: 0x0000705C
		public static void Set(string item, object value)
		{
			lock (GlobalDiagnosticsContext.dict)
			{
				GlobalDiagnosticsContext.dict[item] = value;
			}
		}

		/// <summary>
		/// Gets the Global Diagnostics Context named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <see cref="F:System.String.Empty" />.</returns>
		/// <remarks>If the value isn't a <see cref="T:System.String" /> already, this call locks the <see cref="T:NLog.LogFactory" /> for reading the <see cref="P:NLog.Config.LoggingConfiguration.DefaultCultureInfo" /> needed for converting to <see cref="T:System.String" />. </remarks>
		// Token: 0x0600026D RID: 621 RVA: 0x00008EA4 File Offset: 0x000070A4
		public static string Get(string item)
		{
			return GlobalDiagnosticsContext.Get(item, null);
		}

		/// <summary>
		/// Gets the Global Diagnostics Context item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="formatProvider"><see cref="T:System.IFormatProvider" /> to use when converting the item's value to a string.</param>
		/// <returns>The value of <paramref name="item" /> as a string, if defined; otherwise <see cref="F:System.String.Empty" />.</returns>
		/// <remarks>If <paramref name="formatProvider" /> is <c>null</c> and the value isn't a <see cref="T:System.String" /> already, this call locks the <see cref="T:NLog.LogFactory" /> for reading the <see cref="P:NLog.Config.LoggingConfiguration.DefaultCultureInfo" /> needed for converting to <see cref="T:System.String" />. </remarks>
		// Token: 0x0600026E RID: 622 RVA: 0x00008EAD File Offset: 0x000070AD
		public static string Get(string item, IFormatProvider formatProvider)
		{
			return FormatHelper.ConvertToString(GlobalDiagnosticsContext.GetObject(item), formatProvider);
		}

		/// <summary>
		/// Gets the Global Diagnostics Context named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The item value, if defined; otherwise <c>null</c>.</returns>
		// Token: 0x0600026F RID: 623 RVA: 0x00008EBC File Offset: 0x000070BC
		public static object GetObject(string item)
		{
			object obj2;
			lock (GlobalDiagnosticsContext.dict)
			{
				object obj;
				if (!GlobalDiagnosticsContext.dict.TryGetValue(item, out obj))
				{
					obj = null;
				}
				obj2 = obj;
			}
			return obj2;
		}

		/// <summary>
		/// Returns all item names
		/// </summary>
		/// <returns>A collection of the names of all items in the Global Diagnostics Context.</returns>
		// Token: 0x06000270 RID: 624 RVA: 0x00008F0C File Offset: 0x0000710C
		public static ICollection<string> GetNames()
		{
			ICollection<string> keys;
			lock (GlobalDiagnosticsContext.dict)
			{
				keys = GlobalDiagnosticsContext.dict.Keys;
			}
			return keys;
		}

		/// <summary>
		/// Checks whether the specified item exists in the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified item exists in current thread GDC.</returns>
		// Token: 0x06000271 RID: 625 RVA: 0x00008F54 File Offset: 0x00007154
		public static bool Contains(string item)
		{
			bool flag2;
			lock (GlobalDiagnosticsContext.dict)
			{
				flag2 = GlobalDiagnosticsContext.dict.ContainsKey(item);
			}
			return flag2;
		}

		/// <summary>
		/// Removes the specified item from the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x06000272 RID: 626 RVA: 0x00008F9C File Offset: 0x0000719C
		public static void Remove(string item)
		{
			lock (GlobalDiagnosticsContext.dict)
			{
				GlobalDiagnosticsContext.dict.Remove(item);
			}
		}

		/// <summary>
		/// Clears the content of the GDC.
		/// </summary>
		// Token: 0x06000273 RID: 627 RVA: 0x00008FE4 File Offset: 0x000071E4
		public static void Clear()
		{
			lock (GlobalDiagnosticsContext.dict)
			{
				GlobalDiagnosticsContext.dict.Clear();
			}
		}

		// Token: 0x040000D0 RID: 208
		private static Dictionary<string, object> dict = new Dictionary<string, object>();
	}
}
