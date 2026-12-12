using System;

namespace NLog
{
	/// <summary>
	/// Mapped Diagnostics Context - used for log4net compatibility.
	/// </summary>
	// Token: 0x0200013D RID: 317
	[Obsolete("Use MappedDiagnosticsContext instead")]
	public static class MDC
	{
		/// <summary>
		/// Sets the current thread MDC item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x06000B2D RID: 2861 RVA: 0x00019B3C File Offset: 0x00017D3C
		public static void Set(string item, string value)
		{
			MappedDiagnosticsContext.Set(item, value);
		}

		/// <summary>
		/// Gets the current thread MDC named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <see cref="F:System.String.Empty" />.</returns>
		/// <remarks>If the value isn't a <see cref="T:System.String" /> already, this call locks the <see cref="T:NLog.LogFactory" /> for reading the <see cref="P:NLog.Config.LoggingConfiguration.DefaultCultureInfo" /> needed for converting to <see cref="T:System.String" />. </remarks>
		// Token: 0x06000B2E RID: 2862 RVA: 0x00019B45 File Offset: 0x00017D45
		public static string Get(string item)
		{
			return MappedDiagnosticsContext.Get(item);
		}

		/// <summary>
		/// Gets the current thread MDC named item.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <c>null</c>.</returns>
		// Token: 0x06000B2F RID: 2863 RVA: 0x00019B4D File Offset: 0x00017D4D
		public static object GetObject(string item)
		{
			return MappedDiagnosticsContext.GetObject(item);
		}

		/// <summary>
		/// Checks whether the specified item exists in current thread MDC.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified item exists in current thread MDC.</returns>
		// Token: 0x06000B30 RID: 2864 RVA: 0x00019B55 File Offset: 0x00017D55
		public static bool Contains(string item)
		{
			return MappedDiagnosticsContext.Contains(item);
		}

		/// <summary>
		/// Removes the specified item from current thread MDC.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x06000B31 RID: 2865 RVA: 0x00019B5D File Offset: 0x00017D5D
		public static void Remove(string item)
		{
			MappedDiagnosticsContext.Remove(item);
		}

		/// <summary>
		/// Clears the content of current thread MDC.
		/// </summary>
		// Token: 0x06000B32 RID: 2866 RVA: 0x00019B65 File Offset: 0x00017D65
		public static void Clear()
		{
			MappedDiagnosticsContext.Clear();
		}
	}
}
