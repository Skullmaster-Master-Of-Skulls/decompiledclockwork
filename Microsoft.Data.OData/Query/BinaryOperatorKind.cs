using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Enumeration of binary operators.
	/// </summary>
	// Token: 0x020000A8 RID: 168
	public enum BinaryOperatorKind
	{
		/// <summary>
		/// The logical or operator.
		/// </summary>
		// Token: 0x04000140 RID: 320
		Or,
		/// <summary>
		/// The logical and operator.
		/// </summary>
		// Token: 0x04000141 RID: 321
		And,
		/// <summary>
		/// The eq operator.
		/// </summary>
		// Token: 0x04000142 RID: 322
		Equal,
		/// <summary>
		/// The ne operator.
		/// </summary>
		// Token: 0x04000143 RID: 323
		NotEqual,
		/// <summary>
		/// The gt operator.
		/// </summary>
		// Token: 0x04000144 RID: 324
		GreaterThan,
		/// <summary>
		/// The ge operator.
		/// </summary>
		// Token: 0x04000145 RID: 325
		GreaterThanOrEqual,
		/// <summary>
		/// The lt operator.
		/// </summary>
		// Token: 0x04000146 RID: 326
		LessThan,
		/// <summary>
		/// The le operator.
		/// </summary>
		// Token: 0x04000147 RID: 327
		LessThanOrEqual,
		/// <summary>
		/// The add operator.
		/// </summary>
		// Token: 0x04000148 RID: 328
		Add,
		/// <summary>
		/// The sub operator.
		/// </summary>
		// Token: 0x04000149 RID: 329
		Subtract,
		/// <summary>
		/// The mul operator.
		/// </summary>
		// Token: 0x0400014A RID: 330
		Multiply,
		/// <summary>
		/// The div operator.
		/// </summary>
		// Token: 0x0400014B RID: 331
		Divide,
		/// <summary>
		/// The mod operator.
		/// </summary>
		// Token: 0x0400014C RID: 332
		Modulo
	}
}
