using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Defines identifiers for supported binary operators.</summary>
	// Token: 0x0200061F RID: 1567
	[ComVisible(true)]
	[Serializable]
	public enum CodeBinaryOperatorType
	{
		/// <summary>Addition operator.</summary>
		// Token: 0x04002B7A RID: 11130
		Add,
		/// <summary>Subtraction operator.</summary>
		// Token: 0x04002B7B RID: 11131
		Subtract,
		/// <summary>Multiplication operator.</summary>
		// Token: 0x04002B7C RID: 11132
		Multiply,
		/// <summary>Division operator.</summary>
		// Token: 0x04002B7D RID: 11133
		Divide,
		/// <summary>Modulus operator.</summary>
		// Token: 0x04002B7E RID: 11134
		Modulus,
		/// <summary>Assignment operator.</summary>
		// Token: 0x04002B7F RID: 11135
		Assign,
		/// <summary>Identity not equal operator.</summary>
		// Token: 0x04002B80 RID: 11136
		IdentityInequality,
		/// <summary>Identity equal operator.</summary>
		// Token: 0x04002B81 RID: 11137
		IdentityEquality,
		/// <summary>Value equal operator.</summary>
		// Token: 0x04002B82 RID: 11138
		ValueEquality,
		/// <summary>Bitwise or operator.</summary>
		// Token: 0x04002B83 RID: 11139
		BitwiseOr,
		/// <summary>Bitwise and operator.</summary>
		// Token: 0x04002B84 RID: 11140
		BitwiseAnd,
		/// <summary>Boolean or operator. This represents a short circuiting operator. A short circuiting operator will evaluate only as many expressions as necessary before returning a correct value.</summary>
		// Token: 0x04002B85 RID: 11141
		BooleanOr,
		/// <summary>Boolean and operator. This represents a short circuiting operator. A short circuiting operator will evaluate only as many expressions as necessary before returning a correct value.</summary>
		// Token: 0x04002B86 RID: 11142
		BooleanAnd,
		/// <summary>Less than operator.</summary>
		// Token: 0x04002B87 RID: 11143
		LessThan,
		/// <summary>Less than or equal operator.</summary>
		// Token: 0x04002B88 RID: 11144
		LessThanOrEqual,
		/// <summary>Greater than operator.</summary>
		// Token: 0x04002B89 RID: 11145
		GreaterThan,
		/// <summary>Greater than or equal operator.</summary>
		// Token: 0x04002B8A RID: 11146
		GreaterThanOrEqual
	}
}
