using System;
using System.CodeDom;

namespace System.ComponentModel.Design.Serialization
{
	/// <summary>A <see cref="T:System.ComponentModel.Design.Serialization.CodeDomSerializer" /> adds a root context to provide a definition of the root object. This class cannot be inherited</summary>
	// Token: 0x020001E9 RID: 489
	public sealed class RootContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.ComponentModel.Design.Serialization.RootContext" /> class.</summary>
		/// <param name="expression">The expression representing the root object in the object graph.</param>
		/// <param name="value">The root object of the object graph.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="expression" /> or <paramref name="value" /> is <see langword="null" />.</exception>
		// Token: 0x0600125B RID: 4699 RVA: 0x0006A438 File Offset: 0x00068638
		public RootContext(CodeExpression expression, object value)
		{
			if (expression == null)
			{
				throw new ArgumentNullException("expression");
			}
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.expression = expression;
			this.value = value;
		}

		/// <summary>Gets the expression representing the root object in the object graph.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> representing the root object in the object graph.</returns>
		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x0006A46A File Offset: 0x0006866A
		public CodeExpression Expression
		{
			get
			{
				return this.expression;
			}
		}

		/// <summary>Gets the root object of the object graph.</summary>
		/// <returns>The root object of the object graph.</returns>
		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x0006A472 File Offset: 0x00068672
		public object Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x04000A03 RID: 2563
		private CodeExpression expression;

		// Token: 0x04000A04 RID: 2564
		private object value;
	}
}
