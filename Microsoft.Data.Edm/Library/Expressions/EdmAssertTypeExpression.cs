using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Expressions
{
	/// <summary>
	/// Represents an EDM type assertion expression.
	/// </summary>
	// Token: 0x020001A0 RID: 416
	public class EdmAssertTypeExpression : EdmElement, IEdmAssertTypeExpression, IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmAssertTypeExpression" /> class.
		/// </summary>
		/// <param name="operand">Expression for which the type is asserted.</param>
		/// <param name="type">Type to assert.</param>
		// Token: 0x06000912 RID: 2322 RVA: 0x00018784 File Offset: 0x00016984
		public EdmAssertTypeExpression(IEdmExpression operand, IEdmTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmExpression>(operand, "operand");
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(type, "type");
			this.operand = operand;
			this.type = type;
		}

		/// <summary>
		/// Gets the expression for which the type is asserted.
		/// </summary>
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x000187B2 File Offset: 0x000169B2
		public IEdmExpression Operand
		{
			get
			{
				return this.operand;
			}
		}

		/// <summary>
		/// Gets the asserted type.
		/// </summary>
		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x000187BA File Offset: 0x000169BA
		public IEdmTypeReference Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x000187C2 File Offset: 0x000169C2
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.AssertType;
			}
		}

		// Token: 0x04000470 RID: 1136
		private readonly IEdmExpression operand;

		// Token: 0x04000471 RID: 1137
		private readonly IEdmTypeReference type;
	}
}
