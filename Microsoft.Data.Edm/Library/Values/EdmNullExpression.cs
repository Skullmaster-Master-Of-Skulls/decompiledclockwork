using System;
using Microsoft.Data.Edm.Expressions;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm.Library.Values
{
	/// <summary>
	/// Represents an EDM null.
	/// </summary>
	// Token: 0x02000186 RID: 390
	public class EdmNullExpression : EdmValue, IEdmNullExpression, IEdmExpression, IEdmNullValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmNullExpression" /> class.
		/// </summary>
		// Token: 0x0600089B RID: 2203 RVA: 0x000180B8 File Offset: 0x000162B8
		private EdmNullExpression()
			: base(null)
		{
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x17000393 RID: 915
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x000180C1 File Offset: 0x000162C1
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.Null;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x17000394 RID: 916
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x000180C5 File Offset: 0x000162C5
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.Null;
			}
		}

		/// <summary>
		/// Singleton <see cref="T:Microsoft.Data.Edm.Library.Values.EdmNullExpression" /> instance.
		/// </summary>
		// Token: 0x04000444 RID: 1092
		public static EdmNullExpression Instance = new EdmNullExpression();
	}
}
