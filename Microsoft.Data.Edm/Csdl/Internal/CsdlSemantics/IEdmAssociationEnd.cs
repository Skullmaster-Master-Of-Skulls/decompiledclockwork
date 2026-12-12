using System;

namespace Microsoft.Data.Edm.Csdl.Internal.CsdlSemantics
{
	/// <summary>
	/// Represents an end of an EDM association.
	/// </summary>
	// Token: 0x020000A5 RID: 165
	internal interface IEdmAssociationEnd : IEdmNamedElement, IEdmElement
	{
		/// <summary>
		/// Gets the declaring association of this association end.
		/// </summary>
		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060002BA RID: 698
		IEdmAssociation DeclaringAssociation { get; }

		/// <summary>
		/// Gets the entity type of this end of the association.
		/// </summary>
		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060002BB RID: 699
		IEdmEntityType EntityType { get; }

		/// <summary>
		/// Gets this end's multiplicity.
		/// </summary>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060002BC RID: 700
		EdmMultiplicity Multiplicity { get; }

		/// <summary>
		/// Gets the action to execute on the deletion of this association end.
		/// </summary>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060002BD RID: 701
		EdmOnDeleteAction OnDelete { get; }
	}
}
