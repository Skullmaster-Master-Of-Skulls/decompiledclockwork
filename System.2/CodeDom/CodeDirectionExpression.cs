using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents an expression used as a method invoke parameter along with a reference direction indicator.</summary>
	// Token: 0x0200062D RID: 1581
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDirectionExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDirectionExpression" /> class.</summary>
		// Token: 0x0600399B RID: 14747 RVA: 0x000F266B File Offset: 0x000F086B
		public CodeDirectionExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDirectionExpression" /> class using the specified field direction and expression.</summary>
		/// <param name="direction">A <see cref="T:System.CodeDom.FieldDirection" /> that indicates the field direction of the expression.</param>
		/// <param name="expression">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the code expression to represent.</param>
		// Token: 0x0600399C RID: 14748 RVA: 0x000F2673 File Offset: 0x000F0873
		public CodeDirectionExpression(FieldDirection direction, CodeExpression expression)
		{
			this.expression = expression;
			this.direction = direction;
		}

		/// <summary>Gets or sets the code expression to represent.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the expression to represent.</returns>
		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x0600399D RID: 14749 RVA: 0x000F2689 File Offset: 0x000F0889
		// (set) Token: 0x0600399E RID: 14750 RVA: 0x000F2691 File Offset: 0x000F0891
		public CodeExpression Expression
		{
			get
			{
				return this.expression;
			}
			set
			{
				this.expression = value;
			}
		}

		/// <summary>Gets or sets the field direction for this direction expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.FieldDirection" /> that indicates the field direction for this direction expression.</returns>
		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x0600399F RID: 14751 RVA: 0x000F269A File Offset: 0x000F089A
		// (set) Token: 0x060039A0 RID: 14752 RVA: 0x000F26A2 File Offset: 0x000F08A2
		public FieldDirection Direction
		{
			get
			{
				return this.direction;
			}
			set
			{
				this.direction = value;
			}
		}

		// Token: 0x04002BA6 RID: 11174
		private CodeExpression expression;

		// Token: 0x04002BA7 RID: 11175
		private FieldDirection direction;
	}
}
