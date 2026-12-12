using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Data.OData;

namespace System.Data.Services.Client.Materialization
{
	/// <summary>
	/// Use this class to invoke projection methods from <see cref="T:System.Data.Services.Client.Materialization.ODataEntityMaterializer" />.
	/// </summary>
	// Token: 0x0200006E RID: 110
	internal static class ODataEntityMaterializerInvoker
	{
		/// <summary>Enumerates casting each element to a type.</summary>
		/// <typeparam name="T">Element type to enumerate over.</typeparam>
		/// <param name="source">Element source.</param>
		/// <returns>
		/// An IEnumerable&lt;T&gt; that iterates over the specified <paramref name="source" />.
		/// </returns>
		/// <remarks>
		/// This method should be unnecessary with .NET 4.0 covariance support.
		/// </remarks>
		// Token: 0x060003B5 RID: 949 RVA: 0x00010118 File Offset: 0x0000E318
		internal static IEnumerable<T> EnumerateAsElementType<T>(IEnumerable source)
		{
			return ODataEntityMaterializer.EnumerateAsElementType<T>(source);
		}

		/// <summary>Creates a list to a target element type.</summary>
		/// <param name="materializer">Materializer used to flow link tracking.</param>
		/// <typeparam name="T">Element type to enumerate over.</typeparam>
		/// <typeparam name="TTarget">Element type for list.</typeparam>
		/// <param name="source">Element source.</param>
		/// <returns>
		/// An IEnumerable&lt;T&gt; that iterates over the specified <paramref name="source" />.
		/// </returns>
		/// <remarks>
		/// This method should be unnecessary with .NET 4.0 covariance support.
		/// </remarks>
		// Token: 0x060003B6 RID: 950 RVA: 0x00010120 File Offset: 0x0000E320
		internal static List<TTarget> ListAsElementType<T, TTarget>(object materializer, IEnumerable<T> source) where T : TTarget
		{
			return ODataEntityMaterializer.ListAsElementType<T, TTarget>((ODataEntityMaterializer)materializer, source);
		}

		/// <summary>Checks whether the entity on the specified <paramref name="path" /> is null.</summary>
		/// <param name="entry">Root entry for paths.</param>
		/// <param name="expectedType">Expected type for <paramref name="entry" />.</param>
		/// <param name="path">Path to pull value for.</param>
		/// <returns>Whether the specified <paramref name="path" /> is null.</returns>
		/// <remarks>
		/// This method will not instantiate entity types on the path.
		/// </remarks>
		// Token: 0x060003B7 RID: 951 RVA: 0x0001012E File Offset: 0x0000E32E
		internal static bool ProjectionCheckValueForPathIsNull(object entry, Type expectedType, object path)
		{
			return ODataEntityMaterializer.ProjectionCheckValueForPathIsNull(MaterializerEntry.GetEntry((ODataEntry)entry), expectedType, (ProjectionPath)path);
		}

		/// <summary>Provides support for Select invocations for projections.</summary>
		/// <param name="materializer">Materializer under which projection is taking place.</param>
		/// <param name="entry">Root entry for paths.</param>
		/// <param name="expectedType">Expected type for <paramref name="entry" />.</param>
		/// <param name="resultType">Expected result type.</param>
		/// <param name="path">Path to traverse.</param>
		/// <param name="selector">Selector callback.</param>
		/// <returns>An enumerable with the select results.</returns>
		// Token: 0x060003B8 RID: 952 RVA: 0x00010147 File Offset: 0x0000E347
		internal static IEnumerable ProjectionSelect(object materializer, object entry, Type expectedType, Type resultType, object path, Func<object, object, Type, object> selector)
		{
			return ODataEntityMaterializer.ProjectionSelect((ODataEntityMaterializer)materializer, MaterializerEntry.GetEntry((ODataEntry)entry), expectedType, resultType, (ProjectionPath)path, selector);
		}

		/// <summary>Provides support for getting payload entries during projections.</summary>
		/// <param name="entry">Entry to get sub-entry from.</param>
		/// <param name="name">Name of sub-entry.</param>
		/// <returns>The sub-entry (never null).</returns>
		// Token: 0x060003B9 RID: 953 RVA: 0x0001016A File Offset: 0x0000E36A
		internal static object ProjectionGetEntry(object entry, string name)
		{
			return ODataEntityMaterializer.ProjectionGetEntry(MaterializerEntry.GetEntry((ODataEntry)entry), name);
		}

		/// <summary>Provides support for getting payload entries or null during projections.</summary> 
		/// <param name="entry">Entry to get sub-entry from.</param> 
		/// <param name="name">Name of sub-entry.</param> 
		/// <returns>The sub-entry or null.</returns> 
		// Token: 0x060003BA RID: 954 RVA: 0x0001017D File Offset: 0x0000E37D
		internal static object ProjectionGetEntryOrNull(object entry, string name)
		{
			return ODataEntityMaterializer.ProjectionGetEntryOrNull(MaterializerEntry.GetEntry((ODataEntry)entry), name);
		}

		/// <summary>Initializes a projection-driven entry (with a specific type and specific properties).</summary>
		/// <param name="materializer">Materializer under which projection is taking place.</param>
		/// <param name="entry">Root entry for paths.</param>
		/// <param name="expectedType">Expected type for <paramref name="entry" />.</param>
		/// <param name="resultType">Expected result type.</param>
		/// <param name="properties">Properties to materialize.</param>
		/// <param name="propertyValues">Functions to get values for functions.</param>
		/// <returns>The initialized entry.</returns>
		// Token: 0x060003BB RID: 955 RVA: 0x00010190 File Offset: 0x0000E390
		internal static object ProjectionInitializeEntity(object materializer, object entry, Type expectedType, Type resultType, string[] properties, Func<object, object, Type, object>[] propertyValues)
		{
			return ODataEntityMaterializer.ProjectionInitializeEntity((ODataEntityMaterializer)materializer, MaterializerEntry.GetEntry((ODataEntry)entry), expectedType, resultType, properties, propertyValues);
		}

		/// <summary>Projects a simple value from the specified <paramref name="path" />.</summary>
		/// <param name="materializer">Materializer under which projection is taking place.</param>
		/// <param name="entry">Root entry for paths.</param>
		/// <param name="expectedType">Expected type for <paramref name="entry" />.</param>
		/// <param name="path">Path to pull value for.</param>
		/// <returns>The value for the specified <paramref name="path" />.</returns>
		/// <remarks>
		/// This method will not instantiate entity types, except to satisfy requests
		/// for payload-driven feeds or leaf entities.
		/// </remarks>
		// Token: 0x060003BC RID: 956 RVA: 0x000101AE File Offset: 0x0000E3AE
		internal static object ProjectionValueForPath(object materializer, object entry, Type expectedType, object path)
		{
			return ((ODataEntityMaterializer)materializer).ProjectionValueForPath(MaterializerEntry.GetEntry((ODataEntry)entry), expectedType, (ProjectionPath)path);
		}

		/// <summary>Materializes an entry with no special selection.</summary>
		/// <param name="materializer">Materializer under which materialization should take place.</param>
		/// <param name="entry">Entry with object to materialize.</param>
		/// <param name="expectedEntryType">Expected type for the entry.</param>
		/// <returns>The materialized instance.</returns>
		// Token: 0x060003BD RID: 957 RVA: 0x000101CD File Offset: 0x0000E3CD
		internal static object DirectMaterializePlan(object materializer, object entry, Type expectedEntryType)
		{
			return ODataEntityMaterializer.DirectMaterializePlan((ODataEntityMaterializer)materializer, MaterializerEntry.GetEntry((ODataEntry)entry), expectedEntryType);
		}

		/// <summary>Materializes an entry without including in-lined expanded links.</summary>
		/// <param name="materializer">Materializer under which materialization should take place.</param>
		/// <param name="entry">Entry with object to materialize.</param>
		/// <param name="expectedEntryType">Expected type for the entry.</param>
		/// <returns>The materialized instance.</returns>
		// Token: 0x060003BE RID: 958 RVA: 0x000101E6 File Offset: 0x0000E3E6
		internal static object ShallowMaterializePlan(object materializer, object entry, Type expectedEntryType)
		{
			return ODataEntityMaterializer.ShallowMaterializePlan((ODataEntityMaterializer)materializer, MaterializerEntry.GetEntry((ODataEntry)entry), expectedEntryType);
		}
	}
}
