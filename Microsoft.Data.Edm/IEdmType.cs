using System;

namespace Microsoft.Data.Edm
{
	/// <summary>
	/// Represents the definition of an EDM type.
	/// </summary>
	// Token: 0x0200002B RID: 43
	public interface IEdmType : IEdmElement
	{
		/// <summary>
		/// Gets the kind of this type.
		/// </summary>
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000091 RID: 145
		EdmTypeKind TypeKind { get; }
	}
}
