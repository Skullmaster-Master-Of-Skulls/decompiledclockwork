using System;

namespace NLog
{
	/// <summary>
	/// Global Diagnostics Context - used for log4net compatibility.
	/// </summary>
	// Token: 0x02000068 RID: 104
	[Obsolete("Use GlobalDiagnosticsContext instead")]
	public static class GDC
	{
		/// <summary>
		/// Sets the Global Diagnostics Context item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x06000264 RID: 612 RVA: 0x00008DDA File Offset: 0x00006FDA
		public static void Set(string item, string value)
		{
			GlobalDiagnosticsContext.Set(item, value);
		}

		/// <summary>
		/// Gets the Global Diagnostics Context named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <see cref="F:System.String.Empty" />.</returns>
		/// <remarks>If the value isn't a <see cref="T:System.String" /> already, this call locks the <see cref="T:NLog.LogFactory" /> for reading the <see cref="P:NLog.Config.LoggingConfiguration.DefaultCultureInfo" /> needed for converting to <see cref="T:System.String" />. </remarks>
		// Token: 0x06000265 RID: 613 RVA: 0x00008DE3 File Offset: 0x00006FE3
		public static string Get(string item)
		{
			return GlobalDiagnosticsContext.Get(item);
		}

		/// <summary>
		/// Gets the Global Diagnostics Context item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="formatProvider"><see cref="T:System.IFormatProvider" /> to use when converting the item's value to a string.</param>
		/// <returns>The value of <paramref name="item" /> as a string, if defined; otherwise <see cref="F:System.String.Empty" />.</returns>
		/// <remarks>If <paramref name="formatProvider" /> is <c>null</c> and the value isn't a <see cref="T:System.String" /> already, this call locks the <see cref="T:NLog.LogFactory" /> for reading the <see cref="P:NLog.Config.LoggingConfiguration.DefaultCultureInfo" /> needed for converting to <see cref="T:System.String" />. </remarks>
		// Token: 0x06000266 RID: 614 RVA: 0x00008DEB File Offset: 0x00006FEB
		public static string Get(string item, IFormatProvider formatProvider)
		{
			return GlobalDiagnosticsContext.Get(item, formatProvider);
		}

		/// <summary>
		/// Gets the Global Diagnostics Context named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <c>null</c>.</returns>
		// Token: 0x06000267 RID: 615 RVA: 0x00008DF4 File Offset: 0x00006FF4
		public static object GetObject(string item)
		{
			return GlobalDiagnosticsContext.GetObject(item);
		}

		/// <summary>
		/// Checks whether the specified item exists in the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified item exists in current thread GDC.</returns>
		// Token: 0x06000268 RID: 616 RVA: 0x00008DFC File Offset: 0x00006FFC
		public static bool Contains(string item)
		{
			return GlobalDiagnosticsContext.Contains(item);
		}

		/// <summary>
		/// Removes the specified item from the Global Diagnostics Context.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x06000269 RID: 617 RVA: 0x00008E04 File Offset: 0x00007004
		public static void Remove(string item)
		{
			GlobalDiagnosticsContext.Remove(item);
		}

		/// <summary>
		/// Clears the content of the GDC.
		/// </summary>
		// Token: 0x0600026A RID: 618 RVA: 0x00008E0C File Offset: 0x0000700C
		public static void Clear()
		{
			GlobalDiagnosticsContext.Clear();
		}
	}
}
