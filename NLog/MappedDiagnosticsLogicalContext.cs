using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.Remoting.Messaging;
using NLog.Internal;

namespace NLog
{
	/// <summary>
	/// Async version of Mapped Diagnostics Context - a logical context structure that keeps a dictionary
	/// of strings and provides methods to output them in layouts.  Allows for maintaining state across
	/// asynchronous tasks and call contexts.
	/// </summary>
	/// <remarks>
	/// Ideally, these changes should be incorporated as a new version of the MappedDiagnosticsContext class in the original
	/// NLog library so that state can be maintained for multiple threads in asynchronous situations.
	/// </remarks>
	// Token: 0x0200013C RID: 316
	public static class MappedDiagnosticsLogicalContext
	{
		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00019A6C File Offset: 0x00017C6C
		private static IDictionary<string, object> LogicalThreadDictionary
		{
			get
			{
				ConcurrentDictionary<string, object> concurrentDictionary = CallContext.LogicalGetData("NLog.AsyncableMappedDiagnosticsContext") as ConcurrentDictionary<string, object>;
				if (concurrentDictionary == null)
				{
					concurrentDictionary = new ConcurrentDictionary<string, object>();
					CallContext.LogicalSetData("NLog.AsyncableMappedDiagnosticsContext", concurrentDictionary);
				}
				return concurrentDictionary;
			}
		}

		/// <summary>
		/// Gets the current logical context named item, as <see cref="T:System.String" />.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <see cref="F:System.String.Empty" />.</returns>
		/// <remarks>If the value isn't a <see cref="T:System.String" /> already, this call locks the <see cref="T:NLog.LogFactory" /> for reading the <see cref="P:NLog.Config.LoggingConfiguration.DefaultCultureInfo" /> needed for converting to <see cref="T:System.String" />. </remarks>
		// Token: 0x06000B23 RID: 2851 RVA: 0x00019A9E File Offset: 0x00017C9E
		public static string Get(string item)
		{
			return MappedDiagnosticsLogicalContext.Get(item, null);
		}

		/// <summary>
		/// Gets the current logical context named item, as <see cref="T:System.String" />.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="formatProvider">The <see cref="T:System.IFormatProvider" /> to use when converting a value to a string.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <see cref="F:System.String.Empty" />.</returns>
		/// <remarks>If <paramref name="formatProvider" /> is <c>null</c> and the value isn't a <see cref="T:System.String" /> already, this call locks the <see cref="T:NLog.LogFactory" /> for reading the <see cref="P:NLog.Config.LoggingConfiguration.DefaultCultureInfo" /> needed for converting to <see cref="T:System.String" />. </remarks>
		// Token: 0x06000B24 RID: 2852 RVA: 0x00019AA7 File Offset: 0x00017CA7
		public static string Get(string item, IFormatProvider formatProvider)
		{
			return FormatHelper.ConvertToString(MappedDiagnosticsLogicalContext.GetObject(item), formatProvider);
		}

		/// <summary>
		/// Gets the current logical context named item, as <see cref="T:System.Object" />.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>The value of <paramref name="item" />, if defined; otherwise <c>null</c>.</returns>
		// Token: 0x06000B25 RID: 2853 RVA: 0x00019AB8 File Offset: 0x00017CB8
		public static object GetObject(string item)
		{
			object obj;
			if (!MappedDiagnosticsLogicalContext.LogicalThreadDictionary.TryGetValue(item, out obj))
			{
				obj = null;
			}
			return obj;
		}

		/// <summary>
		/// Sets the current logical context item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x06000B26 RID: 2854 RVA: 0x00019AD7 File Offset: 0x00017CD7
		public static void Set(string item, string value)
		{
			MappedDiagnosticsLogicalContext.LogicalThreadDictionary[item] = value;
		}

		/// <summary>
		/// Sets the current logical context item to the specified value.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <param name="value">Item value.</param>
		// Token: 0x06000B27 RID: 2855 RVA: 0x00019AE5 File Offset: 0x00017CE5
		public static void Set(string item, object value)
		{
			MappedDiagnosticsLogicalContext.LogicalThreadDictionary[item] = value;
		}

		/// <summary>
		/// Returns all item names
		/// </summary>
		/// <returns>A collection of the names of all items in current logical context.</returns>
		// Token: 0x06000B28 RID: 2856 RVA: 0x00019AF3 File Offset: 0x00017CF3
		public static ICollection<string> GetNames()
		{
			return MappedDiagnosticsLogicalContext.LogicalThreadDictionary.Keys;
		}

		/// <summary>
		/// Checks whether the specified <paramref name="item" /> exists in current logical context.
		/// </summary>
		/// <param name="item">Item name.</param>
		/// <returns>A boolean indicating whether the specified <paramref name="item" /> exists in current logical context.</returns>
		// Token: 0x06000B29 RID: 2857 RVA: 0x00019AFF File Offset: 0x00017CFF
		public static bool Contains(string item)
		{
			return MappedDiagnosticsLogicalContext.LogicalThreadDictionary.ContainsKey(item);
		}

		/// <summary>
		/// Removes the specified <paramref name="item" /> from current logical context.
		/// </summary>
		/// <param name="item">Item name.</param>
		// Token: 0x06000B2A RID: 2858 RVA: 0x00019B0C File Offset: 0x00017D0C
		public static void Remove(string item)
		{
			MappedDiagnosticsLogicalContext.LogicalThreadDictionary.Remove(item);
		}

		/// <summary>
		/// Clears the content of current logical context.
		/// </summary>
		// Token: 0x06000B2B RID: 2859 RVA: 0x00019B1A File Offset: 0x00017D1A
		public static void Clear()
		{
			MappedDiagnosticsLogicalContext.Clear(false);
		}

		/// <summary>
		/// Clears the content of current logical context.
		/// </summary>
		/// <param name="free">Free the full slot.</param>
		// Token: 0x06000B2C RID: 2860 RVA: 0x00019B22 File Offset: 0x00017D22
		public static void Clear(bool free)
		{
			if (free)
			{
				CallContext.FreeNamedDataSlot("NLog.AsyncableMappedDiagnosticsContext");
				return;
			}
			MappedDiagnosticsLogicalContext.LogicalThreadDictionary.Clear();
		}

		// Token: 0x040002B8 RID: 696
		private const string LogicalThreadDictionaryKey = "NLog.AsyncableMappedDiagnosticsContext";
	}
}
