using System;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Query.SemanticAst
{
	/// <summary>
	/// A rangeVariable from an Any or All that doesn't refer to an entity set
	/// </summary>
	// Token: 0x02000081 RID: 129
	public sealed class NonentityRangeVariable : RangeVariable
	{
		/// <summary>
		/// Creates a <see cref="T:Microsoft.Data.OData.Query.SemanticAst.NonentityRangeVariable" />.
		/// </summary>
		/// <param name="name"> The name of the associated range variable.</param>
		/// <param name="typeReference">The type of the value the range variable represents.</param>
		/// <param name="collectionNode">The collection that this rangeVariable node iterates over, can be null in the case of single value nodes.</param>
		/// <exception cref="T:System.ArgumentNullException">Throws if the input name is null.</exception>
		/// <exception cref="T:System.ArgumentException">Throws if the input type reference is an entity type.</exception>
		// Token: 0x0600030B RID: 779 RVA: 0x0000AFCC File Offset: 0x000091CC
		public NonentityRangeVariable(string name, IEdmTypeReference typeReference, CollectionNode collectionNode)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(name, "name");
			this.name = name;
			if (typeReference != null && typeReference.Definition.TypeKind == EdmTypeKind.Entity)
			{
				throw new ArgumentException(Strings.Nodes_NonentityParameterQueryNodeWithEntityType(typeReference.FullName()));
			}
			this.typeReference = typeReference;
			this.collectionNode = collectionNode;
		}

		/// <summary>
		/// Gets the name of the associated rangevariable.
		/// </summary>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600030C RID: 780 RVA: 0x0000B021 File Offset: 0x00009221
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>
		/// Gets the type of the value the range variable represents.
		/// </summary>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600030D RID: 781 RVA: 0x0000B029 File Offset: 0x00009229
		public override IEdmTypeReference TypeReference
		{
			get
			{
				return this.typeReference;
			}
		}

		/// <summary>
		/// Gets the collection that this rangeVariable node iterates over, can be null in the case of single value nodes.
		/// </summary>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000B031 File Offset: 0x00009231
		public CollectionNode CollectionNode
		{
			get
			{
				return this.collectionNode;
			}
		}

		/// <summary>
		/// Gets the kind of this range variable.
		/// </summary>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600030F RID: 783 RVA: 0x0000B039 File Offset: 0x00009239
		public override int Kind
		{
			get
			{
				return 1;
			}
		}

		/// <summary>
		///  The name of the associated rangeVariable
		/// </summary>
		// Token: 0x040000DE RID: 222
		private readonly string name;

		/// <summary>
		/// The collection that this rangeVariable node iterates over, can be null in the case of
		/// single value nodes.
		/// </summary>
		// Token: 0x040000DF RID: 223
		private readonly CollectionNode collectionNode;

		/// <summary>
		/// The type of the value the range variable represents
		/// </summary>
		// Token: 0x040000E0 RID: 224
		private readonly IEdmTypeReference typeReference;
	}
}
