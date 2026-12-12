using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Extension methods for ReadOnlyEnumerable and ReadOnlyEnumerableOfT
	/// </summary>
	// Token: 0x02000137 RID: 311
	internal static class ReadOnlyEnumerableExtensions
	{
		/// <summary>
		/// true if <paramref name="source" /> is the same instance as ReadOnlyEnumerableOfT.Empty(). false otherwise.
		/// </summary>
		/// <typeparam name="T">The element type of the enumerable.</typeparam>
		/// <param name="source">The enumerable in question.</param>
		/// <returns>Returns true if <paramref name="source" /> is the empty ReadOnlyEnumerableOfT. false otherwise.</returns>
		// Token: 0x0600082D RID: 2093 RVA: 0x0001AC8B File Offset: 0x00018E8B
		internal static bool IsEmptyReadOnlyEnumerable<T>(this IEnumerable<T> source)
		{
			return object.ReferenceEquals(source, ReadOnlyEnumerable<T>.Empty());
		}

		/// <summary>
		/// Casts an IEnumerableOfT to ReadOnlyEnumerableOfT.
		/// </summary>
		/// <typeparam name="T">The element type of the enumerable.</typeparam>
		/// <param name="source">The source enumerable.</param>
		/// <param name="collectionName">The name of the collection to report in case there's an error.</param>
		/// <returns>The casted ReadOnlyEnumerableOfT.</returns>
		// Token: 0x0600082E RID: 2094 RVA: 0x0001AC98 File Offset: 0x00018E98
		internal static ReadOnlyEnumerable<T> ToReadOnlyEnumerable<T>(this IEnumerable<T> source, string collectionName)
		{
			ReadOnlyEnumerable<T> readOnlyEnumerable = source as ReadOnlyEnumerable<T>;
			if (readOnlyEnumerable == null)
			{
				throw new ODataException(Strings.ReaderUtils_EnumerableModified(collectionName));
			}
			return readOnlyEnumerable;
		}

		/// <summary>
		/// Returns the <paramref name="source" /> as ReadOnlyEnumerableOfT or
		/// a new instance of ReadOnlyEnumerableOfT if <paramref name="source" /> is the same instance as ReadOnlyEnumerableOfT.Empty().
		/// </summary>
		/// <typeparam name="T">The element type of the enumerable.</typeparam>
		/// <param name="source">The source enumerable in question.</param>
		/// <param name="collectionName">The name of the collection to report in case there's an error.</param>
		/// <returns>Returns the <paramref name="source" /> as ReadOnlyEnumerableOfT or
		/// a new instance of ReadOnlyEnumerableOfT if <paramref name="source" /> is the same instance as ReadOnlyEnumerableOfT.Empty().</returns>
		// Token: 0x0600082F RID: 2095 RVA: 0x0001ACBC File Offset: 0x00018EBC
		internal static ReadOnlyEnumerable<T> GetOrCreateReadOnlyEnumerable<T>(this IEnumerable<T> source, string collectionName)
		{
			if (source.IsEmptyReadOnlyEnumerable<T>())
			{
				return new ReadOnlyEnumerable<T>();
			}
			return source.ToReadOnlyEnumerable<T>(collectionName);
		}

		/// <summary>
		/// Returns a ReadOnlyEnumerableOfT that is the result of <paramref name="source" /> plus <paramref name="item" />.
		/// </summary>
		/// <typeparam name="T">The element type of the enumerable.</typeparam>
		/// <param name="source">The source enumerable to concat.</param>
		/// <param name="collectionName">The name of the collection to report in case there's an error.</param>
		/// <param name="item">Item to concat to the source enumerable.</param>
		/// <returns>Returns a ReadOnlyEnumerableOfT that is the result of <paramref name="source" /> plus <paramref name="item" />.</returns>
		// Token: 0x06000830 RID: 2096 RVA: 0x0001ACD4 File Offset: 0x00018ED4
		internal static ReadOnlyEnumerable<T> ConcatToReadOnlyEnumerable<T>(this IEnumerable<T> source, string collectionName, T item)
		{
			ReadOnlyEnumerable<T> orCreateReadOnlyEnumerable = source.GetOrCreateReadOnlyEnumerable<T>(collectionName);
			orCreateReadOnlyEnumerable.AddToSourceList(item);
			return orCreateReadOnlyEnumerable;
		}

		/// <summary>
		/// Adds an ODataAction to an entry.
		/// </summary>
		/// <param name="entry">The entry to add the action.</param>
		/// <param name="action">The action to add.</param>
		// Token: 0x06000831 RID: 2097 RVA: 0x0001ACF1 File Offset: 0x00018EF1
		internal static void AddAction(this ODataEntry entry, ODataAction action)
		{
			entry.Actions = entry.Actions.ConcatToReadOnlyEnumerable("Actions", action);
		}

		/// <summary>
		/// Adds an ODataFunction to an entry.
		/// </summary>
		/// <param name="entry">The entry to add the function.</param>
		/// <param name="function">The function to add.</param>
		// Token: 0x06000832 RID: 2098 RVA: 0x0001AD0A File Offset: 0x00018F0A
		internal static void AddFunction(this ODataEntry entry, ODataFunction function)
		{
			entry.Functions = entry.Functions.ConcatToReadOnlyEnumerable("Functions", function);
		}

		/// <summary>
		/// Adds an association link to an entry.
		/// </summary>
		/// <param name="entry">The entry to add the association link to.</param>
		/// <param name="associationLink">The association link to add.</param>
		// Token: 0x06000833 RID: 2099 RVA: 0x0001AD23 File Offset: 0x00018F23
		internal static void AddAssociationLink(this ODataEntry entry, ODataAssociationLink associationLink)
		{
			entry.AssociationLinks = entry.AssociationLinks.ConcatToReadOnlyEnumerable("AssociationLinks", associationLink);
		}
	}
}
