using System;
using System.Collections.Generic;
using Microsoft.Data.Edm.Expressions;

namespace Microsoft.Data.Edm.Library.Expressions
{
	/// <summary>
	/// Represents an EDM multi-value construction expression.
	/// </summary>
	// Token: 0x0200019F RID: 415
	public class EdmCollectionExpression : EdmElement, IEdmCollectionExpression, IEdmExpression, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmCollectionExpression" /> class.
		/// </summary>
		/// <param name="elements">The constructed element values.</param>
		// Token: 0x0600090B RID: 2315 RVA: 0x00018727 File Offset: 0x00016927
		public EdmCollectionExpression(params IEdmExpression[] elements)
			: this((IEnumerable<IEdmExpression>)elements)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmCollectionExpression" /> class.
		/// </summary>
		/// <param name="declaredType">Declared type of the collection.</param>
		/// <param name="elements">The constructed element values.</param>
		// Token: 0x0600090C RID: 2316 RVA: 0x00018735 File Offset: 0x00016935
		public EdmCollectionExpression(IEdmTypeReference declaredType, params IEdmExpression[] elements)
			: this(declaredType, (IEnumerable<IEdmExpression>)elements)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmCollectionExpression" /> class.
		/// </summary>
		/// <param name="elements">The constructed element values.</param>
		// Token: 0x0600090D RID: 2317 RVA: 0x00018744 File Offset: 0x00016944
		public EdmCollectionExpression(IEnumerable<IEdmExpression> elements)
			: this(null, elements)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Expressions.EdmCollectionExpression" /> class.
		/// </summary>
		/// <param name="declaredType">Declared type of the collection.</param>
		/// <param name="elements">The constructed element values.</param>
		// Token: 0x0600090E RID: 2318 RVA: 0x0001874E File Offset: 0x0001694E
		public EdmCollectionExpression(IEdmTypeReference declaredType, IEnumerable<IEdmExpression> elements)
		{
			EdmUtil.CheckArgumentNull<IEnumerable<IEdmExpression>>(elements, "elements");
			this.declaredType = declaredType;
			this.elements = elements;
		}

		/// <summary>
		/// Gets the declared type of the collection.
		/// </summary>
		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00018770 File Offset: 0x00016970
		public IEdmTypeReference DeclaredType
		{
			get
			{
				return this.declaredType;
			}
		}

		/// <summary>
		/// Gets the constructed element values.
		/// </summary>
		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00018778 File Offset: 0x00016978
		public IEnumerable<IEdmExpression> Elements
		{
			get
			{
				return this.elements;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00018780 File Offset: 0x00016980
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.Collection;
			}
		}

		// Token: 0x0400046E RID: 1134
		private readonly IEdmTypeReference declaredType;

		// Token: 0x0400046F RID: 1135
		private readonly IEnumerable<IEdmExpression> elements;
	}
}
