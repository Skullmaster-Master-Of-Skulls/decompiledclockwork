using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to an indexer property of an object.</summary>
	// Token: 0x02000637 RID: 1591
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeIndexerExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeIndexerExpression" /> class.</summary>
		// Token: 0x060039D2 RID: 14802 RVA: 0x000F29E1 File Offset: 0x000F0BE1
		public CodeIndexerExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeIndexerExpression" /> class using the specified target object and index.</summary>
		/// <param name="targetObject">The target object.</param>
		/// <param name="indices">The index or indexes of the indexer expression.</param>
		// Token: 0x060039D3 RID: 14803 RVA: 0x000F29E9 File Offset: 0x000F0BE9
		public CodeIndexerExpression(CodeExpression targetObject, params CodeExpression[] indices)
		{
			this.targetObject = targetObject;
			this.indices = new CodeExpressionCollection();
			this.indices.AddRange(indices);
		}

		/// <summary>Gets or sets the target object that can be indexed.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the indexer object.</returns>
		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x060039D4 RID: 14804 RVA: 0x000F2A0F File Offset: 0x000F0C0F
		// (set) Token: 0x060039D5 RID: 14805 RVA: 0x000F2A17 File Offset: 0x000F0C17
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

		/// <summary>Gets the collection of indexes of the indexer expression.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that indicates the index or indexes of the indexer expression.</returns>
		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x060039D6 RID: 14806 RVA: 0x000F2A20 File Offset: 0x000F0C20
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

		// Token: 0x04002BAE RID: 11182
		private CodeExpression targetObject;

		// Token: 0x04002BAF RID: 11183
		private CodeExpressionCollection indices;
	}
}
