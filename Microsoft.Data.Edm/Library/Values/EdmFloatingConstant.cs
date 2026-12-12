using System;
using Microsoft.Data.Edm.Expressions;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm.Library.Values
{
	/// <summary>
	/// Represents an EDM floating point constant.
	/// </summary>
	// Token: 0x020001A1 RID: 417
	public class EdmFloatingConstant : EdmValue, IEdmFloatingConstantExpression, IEdmExpression, IEdmFloatingValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmFloatingConstant" /> class.
		/// </summary>
		/// <param name="value">Floating point value represented by this value.</param>
		// Token: 0x06000916 RID: 2326 RVA: 0x000187C6 File Offset: 0x000169C6
		public EdmFloatingConstant(double value)
			: this(null, value)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmFloatingConstant" /> class.
		/// </summary>
		/// <param name="type">Type of the floating point.</param>
		/// <param name="value">Floating point value represented by this value.</param>
		// Token: 0x06000917 RID: 2327 RVA: 0x000187D0 File Offset: 0x000169D0
		public EdmFloatingConstant(IEdmPrimitiveTypeReference type, double value)
			: base(type)
		{
			this.value = value;
		}

		/// <summary>
		/// Gets the definition of this value.
		/// </summary>
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x000187E0 File Offset: 0x000169E0
		public double Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x000187E8 File Offset: 0x000169E8
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.FloatingConstant;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000187EB File Offset: 0x000169EB
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.Floating;
			}
		}

		// Token: 0x04000472 RID: 1138
		private readonly double value;
	}
}
