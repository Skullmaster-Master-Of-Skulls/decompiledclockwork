using System;
using Microsoft.Data.Edm.Expressions;
using Microsoft.Data.Edm.Values;

namespace Microsoft.Data.Edm.Library.Values
{
	/// <summary>
	/// Represents an EDM datetime with offset constant.
	/// </summary>
	// Token: 0x02000193 RID: 403
	public class EdmDateTimeOffsetConstant : EdmValue, IEdmDateTimeOffsetConstantExpression, IEdmExpression, IEdmDateTimeOffsetValue, IEdmPrimitiveValue, IEdmValue, IEdmElement
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmDateTimeOffsetConstant" /> class.
		/// </summary>
		/// <param name="value">DateTimeOffset value represented by this value.</param>
		// Token: 0x060008D6 RID: 2262 RVA: 0x00018410 File Offset: 0x00016610
		public EdmDateTimeOffsetConstant(DateTimeOffset value)
			: this(null, value)
		{
			this.value = value;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.Edm.Library.Values.EdmDateTimeOffsetConstant" /> class.
		/// </summary>
		/// <param name="type">Type of the DateTimeOffset.</param>
		/// <param name="value">DateTimeOffset value represented by this value.</param>
		// Token: 0x060008D7 RID: 2263 RVA: 0x00018421 File Offset: 0x00016621
		public EdmDateTimeOffsetConstant(IEdmTemporalTypeReference type, DateTimeOffset value)
			: base(type)
		{
			this.value = value;
		}

		/// <summary>
		/// Gets the definition of this value.
		/// </summary>
		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x00018431 File Offset: 0x00016631
		public DateTimeOffset Value
		{
			get
			{
				return this.value;
			}
		}

		/// <summary>
		/// Gets the kind of this expression.
		/// </summary>
		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00018439 File Offset: 0x00016639
		public EdmExpressionKind ExpressionKind
		{
			get
			{
				return EdmExpressionKind.DateTimeOffsetConstant;
			}
		}

		/// <summary>
		/// Gets the kind of this value.
		/// </summary>
		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x0001843C File Offset: 0x0001663C
		public override EdmValueKind ValueKind
		{
			get
			{
				return EdmValueKind.DateTimeOffset;
			}
		}

		// Token: 0x04000459 RID: 1113
		private readonly DateTimeOffset value;
	}
}
