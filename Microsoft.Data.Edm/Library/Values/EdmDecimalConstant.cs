using System;
using Microsoft.Data.Edm.Expressions;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm.Library.Values
{
	/// <summary>
	/// Represents an EDM decimal constant.
	/// </summary>
	// Token: 0x02000194 RID: 404
	public class EdmDecimalConstant : EdmValue, IEdmDecimalConstantExpression, IEdmExpression, IEdmDecimalValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmDecimalConstant" /> class.
		/// </summary>
		/// <param name="value">Decimal value represented by this value.</param>
		// Token: 0x060008DB RID: 2267 RVA: 0x0001843F File Offset: 0x0001663F
		public EdmDecimalConstant(decimal value)
			: this(null, value)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmDecimalConstant" /> class.
		/// </summary>
		/// <param name="type">Type of the decimal.</param>
		/// <param name="value">Decimal value represented by this value.</param>
		// Token: 0x060008DC RID: 2268 RVA: 0x00018449 File Offset: 0x00016649
		public EdmDecimalConstant(IEdmDecimalTypeReference type, decimal value)
			: base(type)
		{
			this.value = value;
		}

		/// <summary>
		/// Gets the definition of this value.
		/// </summary>
		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00018459 File Offset: 0x00016659
		public decimal Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x00018461 File Offset: 0x00016661
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.DecimalConstant;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00018464 File Offset: 0x00016664
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.Decimal;
			}
		}

		// Token: 0x0400045A RID: 1114
		private readonly decimal value;
	}
}
