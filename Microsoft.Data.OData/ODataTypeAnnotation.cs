using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Annotation which stores the EDM type information of a value.
	/// </summary>
	/// <remarks>
	/// This annotation will be used on ODataEntry, ODataComplexValue and ODataCollectionValue.
	/// </remarks>
	// Token: 0x0200017C RID: 380
	internal sealed class ODataTypeAnnotation
	{
		/// <summary>
		/// Creates a new instance of the type annotation for an entity value.
		/// </summary>
		/// <param name="entitySet">The entity set the entity belongs to (required).</param>
		/// <param name="entityType">The entity type of the entity value if not the base type of the entity set (optional).</param>
		// Token: 0x06000ABB RID: 2747 RVA: 0x00023D2D File Offset: 0x00021F2D
		public ODataTypeAnnotation(IEdmEntitySet entitySet, IEdmEntityType entityType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmEntitySet>(entitySet, "entitySet");
			ExceptionUtils.CheckArgumentNotNull<IEdmEntityType>(entityType, "entityType");
			this.entitySet = entitySet;
			this.type = entityType.ToTypeReference(true);
		}

		/// <summary>
		/// Creates a new instance of the type annotation for a complex value.
		/// </summary>
		/// <param name="complexType">The type of the complex value (required).</param>
		// Token: 0x06000ABC RID: 2748 RVA: 0x00023D5F File Offset: 0x00021F5F
		public ODataTypeAnnotation(IEdmComplexTypeReference complexType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmComplexTypeReference>(complexType, "complexType");
			this.type = complexType;
		}

		/// <summary>
		/// Creates a new instance of the type annotation for a collection value.
		/// </summary>
		/// <param name="collectionType">The type of the collection value (required).</param>
		// Token: 0x06000ABD RID: 2749 RVA: 0x00023D79 File Offset: 0x00021F79
		public ODataTypeAnnotation(IEdmCollectionTypeReference collectionType)
		{
			ExceptionUtils.CheckArgumentNotNull<IEdmCollectionTypeReference>(collectionType, "collectionType");
			this.type = collectionType;
		}

		/// <summary>
		/// The EDM type of the value.
		/// </summary>
		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00023D93 File Offset: 0x00021F93
		public IEdmTypeReference Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// The entity set the value belongs to (only applies to entity values).
		/// </summary>
		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00023D9B File Offset: 0x00021F9B
		public IEdmEntitySet EntitySet
		{
			get
			{
				return this.entitySet;
			}
		}

		/// <summary>The EDM type of the value this annotation is on.</summary>
		// Token: 0x040003FB RID: 1019
		private readonly IEdmTypeReference type;

		/// <summary>The entity set of the value this annotation is on. Only applies to entity values.</summary>
		// Token: 0x040003FC RID: 1020
		private readonly IEdmEntitySet entitySet;
	}
}
