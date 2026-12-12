using System;

namespace Microsoft.Data.Edm.Csdl.Internal.CsdlSemantics
{
	/// <summary>
	/// Represents one of the ends of an EDM association set.
	/// </summary>
	// Token: 0x020000A7 RID: 167
	internal interface IEdmAssociationSetEnd : IEdmElement
	{
		/// <summary>
		/// Gets the association end that describes the role of this association set end.
		/// </summary>
		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060002C2 RID: 706
		IEdmAssociationEnd Role { get; }

		/// <summary>
		/// Gets the entity set this association set end corresponds to.
		/// </summary>
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060002C3 RID: 707
		IEdmEntitySet EntitySet { get; }
	}
}
