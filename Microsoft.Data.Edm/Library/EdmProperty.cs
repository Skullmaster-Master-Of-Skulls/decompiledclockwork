using System;
using Microsoft.Data.Edm.Internal;

namespace Microsoft.Data.Edm.Library
{
	/// <summary>
	/// Represents an EDM property.
	/// </summary>
	// Token: 0x020001D6 RID: 470
	public abstract class EdmProperty : EdmNamedElement, IEdmProperty, IEdmNamedElement, IEdmVocabularyAnnotatable, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.EdmProperty" /> class.
		/// </summary>
		/// <param name="declaringType">The type that declares this property.</param>
		/// <param name="name">Name of the property.</param>
		/// <param name="type">Type of the property.</param>
		// Token: 0x06000B2E RID: 2862 RVA: 0x00020A94 File Offset: 0x0001EC94
		protected EdmProperty(IEdmStructuredType declaringType, string name, IEdmTypeReference type)
			: base(name)
		{
			EdmUtil.CheckArgumentNull<IEdmStructuredType>(declaringType, "declaringType");
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(type, "type");
			this.declaringType = declaringType;
			this.type = type;
		}

		/// <summary>
		/// Gets the type of this property.
		/// </summary>
		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00020ACE File Offset: 0x0001ECCE
		public IEdmTypeReference Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Gets the type that this property belongs to.
		/// </summary>
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00020AD6 File Offset: 0x0001ECD6
		public IEdmStructuredType DeclaringType
		{
			get
			{
				return this.declaringType;
			}
		}

		/// <summary>
		/// Gets the kind of this property.
		/// </summary>
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06000B31 RID: 2865
		public abstract EdmPropertyKind PropertyKind { get; }

		// Token: 0x04000541 RID: 1345
		private readonly IEdmStructuredType declaringType;

		// Token: 0x04000542 RID: 1346
		private readonly HashSetInternal<IDependent> dependents = new HashSetInternal<IDependent>();

		// Token: 0x04000543 RID: 1347
		private readonly IEdmTypeReference type;
	}
}
