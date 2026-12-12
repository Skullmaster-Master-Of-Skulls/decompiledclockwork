using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to a default value.</summary>
	// Token: 0x0200062A RID: 1578
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDefaultValueExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDefaultValueExpression" /> class.</summary>
		// Token: 0x06003989 RID: 14729 RVA: 0x000F2541 File Offset: 0x000F0741
		public CodeDefaultValueExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDefaultValueExpression" /> class using the specified code type reference.</summary>
		/// <param name="type">A <see cref="T:System.CodeDom.CodeTypeReference" /> that specifies the reference to a value type.</param>
		// Token: 0x0600398A RID: 14730 RVA: 0x000F2549 File Offset: 0x000F0749
		public CodeDefaultValueExpression(CodeTypeReference type)
		{
			this.type = type;
		}

		/// <summary>Gets or sets the data type reference for a default value.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> object representing a data type that has a default value.</returns>
		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x0600398B RID: 14731 RVA: 0x000F2558 File Offset: 0x000F0758
		// (set) Token: 0x0600398C RID: 14732 RVA: 0x000F2578 File Offset: 0x000F0778
		public CodeTypeReference Type
		{
			get
			{
				if (this.type == null)
				{
					this.type = new CodeTypeReference("");
				}
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x04002BA0 RID: 11168
		private CodeTypeReference type;
	}
}
