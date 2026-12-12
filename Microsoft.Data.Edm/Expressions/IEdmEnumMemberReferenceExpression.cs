using System;

namespace Microsoft.Data.Edm.Expressions
{
	/// <summary>
	/// Represents an EDM enumeration member reference expression.
	/// </summary>
	// Token: 0x0200004D RID: 77
	public interface IEdmEnumMemberReferenceExpression : IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Gets the referenced enum member.
		/// </summary>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000124 RID: 292
		IEdmEnumMember ReferencedEnumMember { get; }
	}
}
