using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Expressions
{
	/// <summary>
	/// Represents an EDM enumeration member reference expression.
	/// </summary>
	// Token: 0x02000184 RID: 388
	public class EdmEnumMemberReferenceExpression : EdmElement, IEdmEnumMemberReferenceExpression, IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmEnumMemberReferenceExpression" /> class.
		/// </summary>
		/// <param name="referencedEnumMember">Referenced enum member.</param>
		// Token: 0x06000893 RID: 2195 RVA: 0x0001803A File Offset: 0x0001623A
		public EdmEnumMemberReferenceExpression(IEdmEnumMember referencedEnumMember)
		{
			EdmUtil.CheckArgumentNull<IEdmEnumMember>(referencedEnumMember, "referencedEnumMember");
			this.referencedEnumMember = referencedEnumMember;
		}

		/// <summary>
		/// Gets the referenced enum member.
		/// </summary>
		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00018055 File Offset: 0x00016255
		public IEdmEnumMember ReferencedEnumMember
		{
			get
			{
				return this.referencedEnumMember;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x0001805D File Offset: 0x0001625D
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.EnumMemberReference;
			}
		}

		// Token: 0x04000442 RID: 1090
		private readonly IEdmEnumMember referencedEnumMember;
	}
}
