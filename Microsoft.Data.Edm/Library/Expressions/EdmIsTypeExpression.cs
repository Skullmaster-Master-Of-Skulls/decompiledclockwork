using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Expressions
{
	/// <summary>
	/// Represents an EDM type test expression.
	/// </summary>
	// Token: 0x0200019A RID: 410
	public class EdmIsTypeExpression : EdmElement, IEdmIsTypeExpression, IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmIsTypeExpression" /> class.
		/// </summary>
		/// <param name="operand">Expression whose type is to be tested.</param>
		/// <param name="type">Type to test.</param>
		// Token: 0x060008F5 RID: 2293 RVA: 0x000185AA File Offset: 0x000167AA
		public EdmIsTypeExpression(IEdmExpression operand, IEdmTypeReference type)
		{
			EdmUtil.CheckArgumentNull<IEdmExpression>(operand, "operand");
			EdmUtil.CheckArgumentNull<IEdmTypeReference>(type, "type");
			this.operand = operand;
			this.type = type;
		}

		/// <summary>
		/// Gets the expression whose type is to be tested.
		/// </summary>
		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x000185D8 File Offset: 0x000167D8
		public IEdmExpression Operand
		{
			get
			{
				return this.operand;
			}
		}

		/// <summary>
		/// Gets the type to be tested against.
		/// </summary>
		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x000185E0 File Offset: 0x000167E0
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
		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x000185E8 File Offset: 0x000167E8
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.IsType;
			}
		}

		// Token: 0x04000464 RID: 1124
		private readonly IEdmExpression operand;

		// Token: 0x04000465 RID: 1125
		private readonly IEdmTypeReference type;
	}
}
