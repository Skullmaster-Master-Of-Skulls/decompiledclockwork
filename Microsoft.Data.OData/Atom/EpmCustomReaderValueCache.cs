using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Cache for values read during deserialization of custom EPM.
	/// </summary>
	// Token: 0x020001F8 RID: 504
	internal sealed class EpmCustomReaderValueCache
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		// Token: 0x06000F67 RID: 3943 RVA: 0x000374B8 File Offset: 0x000356B8
		internal EpmCustomReaderValueCache()
		{
			this.customEpmValues = new List<KeyValuePair<EntityPropertyMappingInfo, string>>();
		}

		/// <summary>
		/// The list of stored custom EPM values (key is the EPM info, value is the string value read for it).
		/// The list is in the order in which the values were read from the payload.
		/// </summary>
		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x000374CB File Offset: 0x000356CB
		internal IEnumerable<KeyValuePair<EntityPropertyMappingInfo, string>> CustomEpmValues
		{
			get
			{
				return this.customEpmValues;
			}
		}

		/// <summary>
		/// Determines if the cache already contains a value for the specified EPM mapping.
		/// </summary>
		/// <param name="epmInfo">The EPM info for the EPM mapping to look for.</param>
		/// <returns>true if the cache already contains a value for this mapping, false otherwise.</returns>
		// Token: 0x06000F69 RID: 3945 RVA: 0x000374F0 File Offset: 0x000356F0
		internal bool Contains(EntityPropertyMappingInfo epmInfo)
		{
			return this.customEpmValues.Any<KeyValuePair<EntityPropertyMappingInfo, string>>((KeyValuePair<EntityPropertyMappingInfo, string> epmValue) => object.ReferenceEquals(epmValue.Key, epmInfo));
		}

		/// <summary>
		/// Adds a value to cache.
		/// </summary>
		/// <param name="epmInfo">The EPM info for the mapping according to which the value was read.</param>
		/// <param name="value">The value to cache.</param>
		/// <remarks>
		/// The method will only store the first value for any given EPM info, since in custom EPM
		/// only the first occurrence of the element/attribute is used, the others are ignored.
		/// </remarks>
		// Token: 0x06000F6A RID: 3946 RVA: 0x00037521 File Offset: 0x00035721
		internal void Add(EntityPropertyMappingInfo epmInfo, string value)
		{
			this.customEpmValues.Add(new KeyValuePair<EntityPropertyMappingInfo, string>(epmInfo, value));
		}

		/// <summary>
		/// List of custom EPM values read.
		/// This is a map from EPM info to the value read from the payload.
		/// </summary>
		/// <remarks>
		/// The list order is the order in which the values were read from the payload.
		/// They will be applied to the entry properties in that order (this needs to be maintained).
		/// The key is the EPM info for the mapping according to which the value was read.
		/// The value is the string value read from the content (not converted in any way).
		/// null value means true null value should be used.
		/// If the value was missing from the payload there will be no record of it in this list.
		/// </remarks>
		// Token: 0x04000573 RID: 1395
		private readonly List<KeyValuePair<EntityPropertyMappingInfo, string>> customEpmValues;
	}
}
