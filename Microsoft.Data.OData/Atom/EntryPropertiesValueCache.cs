using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Caches values of properties enumerations on an entry and then EPM values for the rest of property values.
	/// </summary>
	// Token: 0x0200026E RID: 622
	internal sealed class EntryPropertiesValueCache : EpmValueCache
	{
		/// <summary>
		/// Creates a new cache.
		/// </summary>
		/// <param name="entry">The entry for which to create the properties cache.</param>
		// Token: 0x0600147E RID: 5246 RVA: 0x0004C9B6 File Offset: 0x0004ABB6
		internal EntryPropertiesValueCache(ODataEntry entry)
		{
			if (entry.Properties != null)
			{
				this.entryPropertiesCache = new List<ODataProperty>(entry.Properties);
			}
		}

		/// <summary>
		/// Returns enumeration of properties (excluding stream properties) for the entry.
		/// </summary>
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x0004C9EF File Offset: 0x0004ABEF
		internal IEnumerable<ODataProperty> EntryProperties
		{
			get
			{
				if (this.entryPropertiesCache == null)
				{
					return null;
				}
				return this.entryPropertiesCache.Where<ODataProperty>((ODataProperty p) => p == null || !(p.Value is ODataStreamReferenceValue));
			}
		}

		/// <summary>
		/// Returns enumeration of stream properties for the entry.
		/// </summary>
		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001480 RID: 5248 RVA: 0x0004CA38 File Offset: 0x0004AC38
		internal IEnumerable<ODataProperty> EntryStreamProperties
		{
			get
			{
				if (this.entryPropertiesCache == null)
				{
					return null;
				}
				return this.entryPropertiesCache.Where<ODataProperty>((ODataProperty p) => p != null && p.Value is ODataStreamReferenceValue);
			}
		}

		/// <summary>
		/// Caches the ODataEntry.Properties enumeration.
		/// </summary>
		// Token: 0x0400073C RID: 1852
		private readonly List<ODataProperty> entryPropertiesCache;
	}
}
