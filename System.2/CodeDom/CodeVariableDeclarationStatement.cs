using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a variable declaration.</summary>
	// Token: 0x02000666 RID: 1638
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeVariableDeclarationStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class.</summary>
		// Token: 0x06003B58 RID: 15192 RVA: 0x000F4FC0 File Offset: 0x000F31C0
		public CodeVariableDeclarationStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class using the specified type and name.</summary>
		/// <param name="type">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the variable.</param>
		/// <param name="name">The name of the variable.</param>
		// Token: 0x06003B59 RID: 15193 RVA: 0x000F4FC8 File Offset: 0x000F31C8
		public CodeVariableDeclarationStatement(CodeTypeReference type, string name)
		{
			this.Type = type;
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class using the specified data type name and variable name.</summary>
		/// <param name="type">The name of the data type of the variable.</param>
		/// <param name="name">The name of the variable.</param>
		// Token: 0x06003B5A RID: 15194 RVA: 0x000F4FDE File Offset: 0x000F31DE
		public CodeVariableDeclarationStatement(string type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class using the specified data type and variable name.</summary>
		/// <param name="type">The data type for the variable.</param>
		/// <param name="name">The name of the variable.</param>
		// Token: 0x06003B5B RID: 15195 RVA: 0x000F4FF9 File Offset: 0x000F31F9
		public CodeVariableDeclarationStatement(Type type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class using the specified data type, variable name, and initialization expression.</summary>
		/// <param name="type">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the type of the variable.</param>
		/// <param name="name">The name of the variable.</param>
		/// <param name="initExpression">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the initialization expression for the variable.</param>
		// Token: 0x06003B5C RID: 15196 RVA: 0x000F5014 File Offset: 0x000F3214
		public CodeVariableDeclarationStatement(CodeTypeReference type, string name, CodeExpression initExpression)
		{
			this.Type = type;
			this.Name = name;
			this.InitExpression = initExpression;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class using the specified data type, variable name, and initialization expression.</summary>
		/// <param name="type">The name of the data type of the variable.</param>
		/// <param name="name">The name of the variable.</param>
		/// <param name="initExpression">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the initialization expression for the variable.</param>
		// Token: 0x06003B5D RID: 15197 RVA: 0x000F5031 File Offset: 0x000F3231
		public CodeVariableDeclarationStatement(string type, string name, CodeExpression initExpression)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
			this.InitExpression = initExpression;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeVariableDeclarationStatement" /> class using the specified data type, variable name, and initialization expression.</summary>
		/// <param name="type">The data type of the variable.</param>
		/// <param name="name">The name of the variable.</param>
		/// <param name="initExpression">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the initialization expression for the variable.</param>
		// Token: 0x06003B5E RID: 15198 RVA: 0x000F5053 File Offset: 0x000F3253
		public CodeVariableDeclarationStatement(Type type, string name, CodeExpression initExpression)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
			this.InitExpression = initExpression;
		}

		/// <summary>Gets or sets the initialization expression for the variable.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the initialization expression for the variable.</returns>
		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06003B5F RID: 15199 RVA: 0x000F5075 File Offset: 0x000F3275
		// (set) Token: 0x06003B60 RID: 15200 RVA: 0x000F507D File Offset: 0x000F327D
		public CodeExpression InitExpression
		{
			get
			{
				return this.initExpression;
			}
			set
			{
				this.initExpression = value;
			}
		}

		/// <summary>Gets or sets the name of the variable.</summary>
		/// <returns>The name of the variable.</returns>
		// Token: 0x17000E4A RID: 3658
		// (get) Token: 0x06003B61 RID: 15201 RVA: 0x000F5086 File Offset: 0x000F3286
		// (set) Token: 0x06003B62 RID: 15202 RVA: 0x000F509C File Offset: 0x000F329C
		public string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets the data type of the variable.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the variable.</returns>
		// Token: 0x17000E4B RID: 3659
		// (get) Token: 0x06003B63 RID: 15203 RVA: 0x000F50A5 File Offset: 0x000F32A5
		// (set) Token: 0x06003B64 RID: 15204 RVA: 0x000F50C5 File Offset: 0x000F32C5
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

		// Token: 0x04002C2D RID: 11309
		private CodeTypeReference type;

		// Token: 0x04002C2E RID: 11310
		private string name;

		// Token: 0x04002C2F RID: 11311
		private CodeExpression initExpression;
	}
}
