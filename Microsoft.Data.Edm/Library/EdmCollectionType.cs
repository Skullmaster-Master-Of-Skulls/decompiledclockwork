using System;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents a definition of an EDM collection type.
	/// </summary>
	// Token: 0x020001A7 RID: 423
	public class EdmCollectionType : EdmType, IEdmCollectionType, IEdmType, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmCollectionType" /> class.
		/// </summary>
		/// <param name="elementType">The type of the elements in this collection.</param>
		// Token: 0x06000929 RID: 2345 RVA: 0x00018910 File Offset: 0x00016B10
		public EdmCollectionType(IEdmTypeReference elementType)
		{
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(elementType, "elementType");
			this.elementType = elementType;
		}

		/// <summary>
		/// Gets the kind of this type.
		/// </summary>
		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0001892B File Offset: 0x00016B2B
		public override EdmTypeKind TypeKind
		{
			get
			{
				return EdmTypeKind.Collection;
			}
		}

		/// <summary>
		/// Gets the element type of this collection type.
		/// </summary>
		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x0001892E File Offset: 0x00016B2E
		public IEdmTypeReference ElementType
		{
			get
			{
				return this.elementType;
			}
		}

		// Token: 0x04000476 RID: 1142
		private readonly IEdmTypeReference elementType;
	}
}
