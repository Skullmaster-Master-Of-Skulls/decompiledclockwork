using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Expressions
{
	/// <summary>
	/// Represents an EDM function reference expression.
	/// </summary>
	// Token: 0x0200019C RID: 412
	public class EdmFunctionReferenceExpression : EdmElement, IEdmFunctionReferenceExpression, IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmFunctionReferenceExpression" /> class.
		/// </summary>
		/// <param name="referencedFunction">Referenced function</param>
		// Token: 0x060008FE RID: 2302 RVA: 0x00018654 File Offset: 0x00016854
		public EdmFunctionReferenceExpression(IEdmFunction referencedFunction)
		{
			EdmUtil.CheckArgumentNull<IEdmFunction>(referencedFunction, "referencedFunction");
			this.referencedFunction = referencedFunction;
		}

		/// <summary>
		/// Gets the referenced function.
		/// </summary>
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x0001866F File Offset: 0x0001686F
		public IEdmFunction ReferencedFunction
		{
			get
			{
				return this.referencedFunction;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x00018677 File Offset: 0x00016877
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.FunctionReference;
			}
		}

		// Token: 0x04000469 RID: 1129
		private readonly IEdmFunction referencedFunction;
	}
}
