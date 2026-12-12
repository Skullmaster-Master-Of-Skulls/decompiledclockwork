using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to an index of an array.</summary>
	// Token: 0x02000616 RID: 1558
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeArrayIndexerExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayIndexerExpression" /> class.</summary>
		// Token: 0x060038F4 RID: 14580 RVA: 0x000F1AA9 File Offset: 0x000EFCA9
		public CodeArrayIndexerExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArrayIndexerExpression" /> class using the specified target object and indexes.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the array the indexer targets.</param>
		/// <param name="indices">The index or indexes to reference.</param>
		// Token: 0x060038F5 RID: 14581 RVA: 0x000F1AB1 File Offset: 0x000EFCB1
		public CodeArrayIndexerExpression(CodeExpression targetObject, params CodeExpression[] indices)
		{
			this.targetObject = targetObject;
			this.indices = new CodeExpressionCollection();
			this.indices.AddRange(indices);
		}

		/// <summary>Gets or sets the target object of the array indexer.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that represents the array being indexed.</returns>
		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x060038F6 RID: 14582 RVA: 0x000F1AD7 File Offset: 0x000EFCD7
		// (set) Token: 0x060038F7 RID: 14583 RVA: 0x000F1ADF File Offset: 0x000EFCDF
		public CodeExpression TargetObject
		{
			get
			{
				return this.targetObject;
			}
			set
			{
				this.targetObject = value;
			}
		}

		/// <summary>Gets or sets the index or indexes of the indexer expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the index or indexes of the indexer expression.</returns>
		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060038F8 RID: 14584 RVA: 0x000F1AE8 File Offset: 0x000EFCE8
		public CodeExpressionCollection Indices
		{
			get
			{
				if (this.indices == null)
				{
					this.indices = new CodeExpressionCollection();
				}
				return this.indices;
			}
		}

		// Token: 0x04002B6B RID: 11115
		private CodeExpression targetObject;

		// Token: 0x04002B6C RID: 11116
		private CodeExpressionCollection indices;
	}
}
