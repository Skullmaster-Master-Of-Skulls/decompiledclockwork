using System;
using System.Data.Services.Common;
using System.Diagnostics;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Metadata
{
	/// <summary>
	/// Holds information needed during content serialization/deserialization for
	/// each EntityPropertyMappingAttribute.
	/// </summary>
	// Token: 0x02000268 RID: 616
	[DebuggerDisplay("EntityPropertyMappingInfo {DefiningType}")]
	internal sealed class EntityPropertyMappingInfo
	{
		/// <summary>
		/// Creates instance of EntityPropertyMappingInfo class.
		/// </summary>
		/// <param name="attribute">The <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> corresponding to this object</param>
		/// <param name="definingType">Type the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> was defined on.</param>
		/// <param name="actualTypeDeclaringProperty">Type whose property is to be read. This can be different from defining type when inheritance is involved.</param>
		// Token: 0x06001458 RID: 5208 RVA: 0x0004C087 File Offset: 0x0004A287
		internal EntityPropertyMappingInfo(EntityPropertyMappingAttribute attribute, IEdmEntityType definingType, IEdmEntityType actualTypeDeclaringProperty)
		{
			this.attribute = attribute;
			this.definingType = definingType;
			this.actualPropertyType = actualTypeDeclaringProperty;
			this.isSyndicationMapping = this.attribute.TargetSyndicationItem != SyndicationItemProperty.CustomProperty;
		}

		/// <summary>
		/// The <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" /> corresponding to this object.
		/// </summary>
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x0004C0BB File Offset: 0x0004A2BB
		internal EntityPropertyMappingAttribute Attribute
		{
			get
			{
				return this.attribute;
			}
		}

		/// <summary>
		/// Entity type that has the <see cref="T:System.Data.Services.Common.EntityPropertyMappingAttribute" />.
		/// </summary>
		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x0004C0C3 File Offset: 0x0004A2C3
		internal IEdmEntityType DefiningType
		{
			get
			{
				return this.definingType;
			}
		}

		/// <summary>
		/// Entity type whose property is to be read.
		/// </summary>
		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x0004C0CB File Offset: 0x0004A2CB
		internal IEdmEntityType ActualPropertyType
		{
			get
			{
				return this.actualPropertyType;
			}
		}

		/// <summary>
		/// Path to the property value. Stored as an array of source path segments which describe the path from the entry to the property in question.
		/// If this mapping is for a non-collection property or for the collection property itself, this path starts at the entity resource.
		/// If this mapping is for a collection item property, this path starts at the collection item. In this case empty path is allowed, meaning the item itself.
		/// </summary>
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x0004C0D3 File Offset: 0x0004A2D3
		internal EpmSourcePathSegment[] PropertyValuePath
		{
			get
			{
				return this.propertyValuePath;
			}
		}

		/// <summary>
		/// Set to true if this info describes mapping to a syndication item, or false if it describes a custom mapping.
		/// </summary>
		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x0004C0DB File Offset: 0x0004A2DB
		internal bool IsSyndicationMapping
		{
			get
			{
				return this.isSyndicationMapping;
			}
		}

		/// <summary>
		/// Sets path to the source property.
		/// </summary>
		/// <param name="path">The path as an array of source path segments.</param>
		// Token: 0x0600145E RID: 5214 RVA: 0x0004C0E3 File Offset: 0x0004A2E3
		internal void SetPropertyValuePath(EpmSourcePathSegment[] path)
		{
			this.propertyValuePath = path;
		}

		/// <summary>Compares the defining type of this info and other EpmInfo object.</summary>
		/// <param name="other">The other EpmInfo object to compare to.</param>
		/// <returns>true if the defining types are the same</returns>
		// Token: 0x0600145F RID: 5215 RVA: 0x0004C0EC File Offset: 0x0004A2EC
		internal bool DefiningTypesAreEqual(EntityPropertyMappingInfo other)
		{
			return this.DefiningType.IsEquivalentTo(other.DefiningType);
		}

		/// <summary>
		/// Private field backing Attribute property.
		/// </summary>
		// Token: 0x04000730 RID: 1840
		private readonly EntityPropertyMappingAttribute attribute;

		/// <summary>
		/// Private field backing DefiningType property.
		/// </summary>
		// Token: 0x04000731 RID: 1841
		private readonly IEdmEntityType definingType;

		/// <summary>
		/// Type whose property is to be read.
		/// </summary>
		// Token: 0x04000732 RID: 1842
		private readonly IEdmEntityType actualPropertyType;

		/// <summary>
		/// Path to the property value. Stored as an array of source path segments which describe the path from the entry to the property in question.
		/// If this mapping is for a non-collection property or for the collection property itself, this path starts at the entity resource (not including the root segment).
		/// If this mapping is for a collection item property, this path starts at the collection item. In this case empty path is allowed, meaning the item itself.
		/// </summary>
		// Token: 0x04000733 RID: 1843
		private EpmSourcePathSegment[] propertyValuePath;

		/// <summary>
		/// Set to true if this info describes mapping to a syndication item, or false if it describes a custom mapping
		/// </summary>
		// Token: 0x04000734 RID: 1844
		private bool isSyndicationMapping;
	}
}
