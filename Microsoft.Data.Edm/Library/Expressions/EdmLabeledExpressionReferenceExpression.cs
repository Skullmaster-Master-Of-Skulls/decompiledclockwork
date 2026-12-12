using System;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Expressions
{
	/// <summary>
	/// Represents an EDM labeled expression reference expression.
	/// </summary>
	// Token: 0x02000185 RID: 389
	public class EdmLabeledExpressionReferenceExpression : EdmElement, IEdmLabeledExpressionReferenceExpression, IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmLabeledExpressionReferenceExpression" /> class with non-initialized <see cref="P:Microsoft.Data.Edm.Library.Expressions.EdmLabeledExpressionReferenceExpression.ReferencedLabeledExpression" /> property.
		/// </summary>
		// Token: 0x06000896 RID: 2198 RVA: 0x00018061 File Offset: 0x00016261
		public EdmLabeledExpressionReferenceExpression()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmLabeledExpressionReferenceExpression" /> class.
		/// This constructor will not allow changing <see cref="P:Microsoft.Data.Edm.Library.Expressions.EdmLabeledExpressionReferenceExpression.ReferencedLabeledExpression" /> property after the EdmLabeledExpressionReferenceExpression instance has been constructed.
		/// </summary>
		/// <param name="referencedLabeledExpression">Referenced labeled element.</param>
		// Token: 0x06000897 RID: 2199 RVA: 0x00018069 File Offset: 0x00016269
		public EdmLabeledExpressionReferenceExpression(IEdmLabeledExpression referencedLabeledExpression)
		{
			EdmUtil.CheckArgumentNull<IEdmLabeledExpression>(referencedLabeledExpression, "referencedLabeledExpression");
			this.referencedLabeledExpression = referencedLabeledExpression;
		}

		/// <summary>
		/// Gets or sets the referenced labeled element.
		/// The referenced labeled element can be initialized only once either using the <see cref="M:Microsoft.Data.Edm.Library.Expressions.EdmLabeledExpressionReferenceExpression.#ctor(Microsoft.Data.Edm.Expressions.IEdmLabeledExpression)" /> constructor or by assigning value directly to this property.
		/// </summary>
		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00018084 File Offset: 0x00016284
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x0001808C File Offset: 0x0001628C
		public IEdmLabeledExpression ReferencedLabeledExpression
		{
			get
			{
				return this.referencedLabeledExpression;
			}
			set
			{
				EdmUtil.CheckArgumentNull<IEdmLabeledExpression>(value, "value");
				if (this.referencedLabeledExpression != null)
				{
					throw new InvalidOperationException(Strings.ValueHasAlreadyBeenSet);
				}
				this.referencedLabeledExpression = value;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x17000392 RID: 914
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x000180B4 File Offset: 0x000162B4
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.LabeledExpressionReference;
			}
		}

		// Token: 0x04000443 RID: 1091
		private IEdmLabeledExpression referencedLabeledExpression;
	}
}
