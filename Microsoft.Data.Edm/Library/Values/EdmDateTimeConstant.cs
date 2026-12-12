using System;
using Microsoft.Data.Edm.Expressions;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm.Library.Values
{
	/// <summary>
	/// Represents an EDM datetime constant.
	/// </summary>
	// Token: 0x02000192 RID: 402
	public class EdmDateTimeConstant : EdmValue, IEdmDateTimeConstantExpression, IEdmExpression, IEdmDateTimeValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmDateTimeConstant" /> class.
		/// </summary>
		/// <param name="value">DateTime value represented by this value.</param>
		// Token: 0x060008D1 RID: 2257 RVA: 0x000183E8 File Offset: 0x000165E8
		public EdmDateTimeConstant(DateTime value)
			: this(null, value)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmDateTimeConstant" /> class.
		/// </summary>
		/// <param name="type">Type of the DateTime.</param>
		/// <param name="value">DateTime value represented by this value.</param>
		// Token: 0x060008D2 RID: 2258 RVA: 0x000183F2 File Offset: 0x000165F2
		public EdmDateTimeConstant(IEdmTemporalTypeReference type, DateTime value)
			: base(type)
		{
			this.value = value;
		}

		/// <summary>
		/// Gets the definition of this value.
		/// </summary>
		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x00018402 File Offset: 0x00016602
		public DateTime Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x0001840A File Offset: 0x0001660A
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.DateTimeConstant;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x0001840D File Offset: 0x0001660D
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.DateTime;
			}
		}

		// Token: 0x04000458 RID: 1112
		private readonly DateTime value;
	}
}
