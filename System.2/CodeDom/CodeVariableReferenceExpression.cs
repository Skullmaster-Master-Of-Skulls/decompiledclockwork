using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to a local variable.</summary>
	// Token: 0x02000667 RID: 1639
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeVariableReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableReferenceExpression" /> class.</summary>
		// Token: 0x06003B65 RID: 15205 RVA: 0x000F50CE File Offset: 0x000F32CE
		public CodeVariableReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableReferenceExpression" /> class using the specified local variable name.</summary>
		/// <param name="variableName">The name of the local variable to reference.</param>
		// Token: 0x06003B66 RID: 15206 RVA: 0x000F50D6 File Offset: 0x000F32D6
		public CodeVariableReferenceExpression(string variableName)
		{
			this.variableName = variableName;
		}

		/// <summary>Gets or sets the name of the local variable to reference.</summary>
		/// <returns>The name of the local variable to reference.</returns>
		// Token: 0x17000E4C RID: 3660
		// (get) Token: 0x06003B67 RID: 15207 RVA: 0x000F50E5 File Offset: 0x000F32E5
		// (set) Token: 0x06003B68 RID: 15208 RVA: 0x000F50FB File Offset: 0x000F32FB
		public string VariableName
		{
			get
			{
				if (this.variableName != null)
				{
					return this.variableName;
				}
				return string.Empty;
			}
			set
			{
				this.variableName = value;
			}
		}

		// Token: 0x04002C30 RID: 11312
		private string variableName;
	}
}
