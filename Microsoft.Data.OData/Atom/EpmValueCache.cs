using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Caches values of properties and items enumerations so that we only ever enumerate these once even if they were use in EPM.
	/// </summary>
	// Token: 0x0200026D RID: 621
	internal class EpmValueCache
	{
		/// <summary>
		/// Creates a new empty cache.
		/// </summary>
		// Token: 0x0600147A RID: 5242 RVA: 0x0004C91C File Offset: 0x0004AB1C
		internal EpmValueCache()
		{
		}

		/// <summary>
		/// Returns the properties for the specified complex value.
		/// </summary>
		/// <param name="epmValueCache">The EPM value cache to use (can be null).</param>
		/// <param name="complexValue">The complex value to get the properties for.</param>
		/// <param name="writingContent">If we're writing content of an entry or not.</param>
		/// <returns>The properties enumeration for the complex value.</returns>
		// Token: 0x0600147B RID: 5243 RVA: 0x0004C924 File Offset: 0x0004AB24
		internal static IEnumerable<ODataProperty> GetComplexValueProperties(EpmValueCache epmValueCache, ODataComplexValue complexValue, bool writingContent)
		{
			if (epmValueCache == null)
			{
				return complexValue.Properties;
			}
			return epmValueCache.GetComplexValueProperties(complexValue, writingContent);
		}

		/// <summary>
		/// Caches and returns the properties for the specified complex value.
		/// </summary>
		/// <param name="complexValue">The complex value to cache the properties for.</param>
		/// <returns>The cached properties enumeration for the complex value.</returns>
		/// <remarks>This method assumes that the complex value's properties are not cached yet.</remarks>
		// Token: 0x0600147C RID: 5244 RVA: 0x0004C938 File Offset: 0x0004AB38
		internal IEnumerable<ODataProperty> CacheComplexValueProperties(ODataComplexValue complexValue)
		{
			if (complexValue == null)
			{
				return null;
			}
			IEnumerable<ODataProperty> properties = complexValue.Properties;
			List<ODataProperty> list = null;
			if (properties != null)
			{
				list = new List<ODataProperty>(properties);
			}
			if (this.epmValuesCache == null)
			{
				this.epmValuesCache = new Dictionary<object, object>(ReferenceEqualityComparer<object>.Instance);
			}
			this.epmValuesCache.Add(complexValue, list);
			return list;
		}

		/// <summary>
		/// Returns the properties for the specified complex value.
		/// </summary>
		/// <param name="complexValue">The complex value to get the properties for.</param>
		/// <param name="writingContent">true if we're writing entry content or false when writing out-of-content EPM.</param>
		/// <returns>The properties enumeration for the complex value.</returns>
		// Token: 0x0600147D RID: 5245 RVA: 0x0004C984 File Offset: 0x0004AB84
		private IEnumerable<ODataProperty> GetComplexValueProperties(ODataComplexValue complexValue, bool writingContent)
		{
			object obj;
			if (this.epmValuesCache != null && this.epmValuesCache.TryGetValue(complexValue, out obj))
			{
				return (IEnumerable<ODataProperty>)obj;
			}
			return complexValue.Properties;
		}

		/// <summary>
		/// Caches either ComplexValue properties enumeration or Collection items enumeration.
		/// </summary>
		/// <remarks>The key is the complex value, or collection for the property in question.
		/// For complex property, the value is a List of ODataProperty which stores the enumeration ODataComplexValue.Properties cache.
		/// For collection property, the value is a List of object which stores the enumeration ODataCollectionValue.Items cache.
		/// The items are either EpmCollectionItemCache instances in which case the value of the item is cached inside that instance,
		/// or it's any other type in which case the value of the item is that instance.</remarks>
		// Token: 0x0400073B RID: 1851
		private Dictionary<object, object> epmValuesCache;
	}
}
