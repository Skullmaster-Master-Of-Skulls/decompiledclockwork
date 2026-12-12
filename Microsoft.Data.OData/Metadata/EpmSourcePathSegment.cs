using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Representation of each node in the EpmSourceTree.
	/// </summary>
	// Token: 0x02000211 RID: 529
	internal sealed class EpmSourcePathSegment
	{
		/// <summary>
		/// Constructor creates a root source path segment
		/// </summary>
		// Token: 0x06001050 RID: 4176 RVA: 0x0003BE01 File Offset: 0x0003A001
		internal EpmSourcePathSegment()
			: this(null)
		{
		}

		/// <summary>
		/// Constructor creates a source path segment with the name set to <paramref name="propertyName" />
		/// </summary>
		/// <param name="propertyName">StartPath property name</param>
		// Token: 0x06001051 RID: 4177 RVA: 0x0003BE0A File Offset: 0x0003A00A
		internal EpmSourcePathSegment(string propertyName)
		{
			this.propertyName = propertyName;
			this.subProperties = new List<EpmSourcePathSegment>();
		}

		/// <summary>
		/// Name of the property under the parent type.
		/// </summary>
		/// <remarks>This property is used to differentiate between some special node types as well.
		/// - null - this is the root node of the source tree.
		/// - "" (empty string) - this is a node representing a value of a primitive item in a collection property.
		/// - anything else - this is a node representing a property with the name of this property.
		/// These values should not be compared directly, instead use the IsCollectionValueItemValue property to differentiate between the last two.
		/// The root node itself should never be accessed directly so far.</remarks>
		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x0003BE24 File Offset: 0x0003A024
		internal string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		/// <summary>
		/// List of sub-properties if this segment corresponds to a complex type.
		/// </summary>
		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x0003BE2C File Offset: 0x0003A02C
		internal List<EpmSourcePathSegment> SubProperties
		{
			get
			{
				return this.subProperties;
			}
		}

		/// <summary>
		/// Corresponding EntityPropertyMappingInfo.
		/// </summary>
		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x0003BE34 File Offset: 0x0003A034
		// (set) Token: 0x06001055 RID: 4181 RVA: 0x0003BE3C File Offset: 0x0003A03C
		internal EntityPropertyMappingInfo EpmInfo
		{
			get
			{
				return this.epmInfo;
			}
			set
			{
				this.epmInfo = value;
			}
		}

		/// <summary>
		/// Name of the property under the parent type.
		/// </summary>
		/// <remarks>This fields is used to differentiate between some special node types as well.
		/// - null - this is the root node of the source tree.
		/// - "" (empty string) - this is a node representing a value of a primitive item in a collection property.
		/// - anything else - this is a node representing a property with the name of this field.</remarks>
		// Token: 0x040005F7 RID: 1527
		private readonly string propertyName;

		/// <summary>
		/// List of sub-properties if this segment corresponds to a complex type.
		/// </summary>
		// Token: 0x040005F8 RID: 1528
		private readonly List<EpmSourcePathSegment> subProperties;

		/// <summary>
		/// Corresponding EntityPropertyMappingInfo.
		/// </summary>
		// Token: 0x040005F9 RID: 1529
		private EntityPropertyMappingInfo epmInfo;
	}
}
