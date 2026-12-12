using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a delegate declaration.</summary>
	// Token: 0x0200065C RID: 1628
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeDelegate : CodeTypeDeclaration
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDelegate" /> class.</summary>
		// Token: 0x06003AF1 RID: 15089 RVA: 0x000F4310 File Offset: 0x000F2510
		public CodeTypeDelegate()
		{
			base.TypeAttributes &= ~TypeAttributes.ClassSemanticsMask;
			base.TypeAttributes |= TypeAttributes.NotPublic;
			base.BaseTypes.Clear();
			base.BaseTypes.Add(new CodeTypeReference("System.Delegate"));
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeDelegate" /> class.</summary>
		/// <param name="name">The name of the delegate.</param>
		// Token: 0x06003AF2 RID: 15090 RVA: 0x000F436C File Offset: 0x000F256C
		public CodeTypeDelegate(string name)
			: this()
		{
			base.Name = name;
		}

		/// <summary>Gets or sets the return type of the delegate.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the return type of the delegate.</returns>
		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06003AF3 RID: 15091 RVA: 0x000F437B File Offset: 0x000F257B
		// (set) Token: 0x06003AF4 RID: 15092 RVA: 0x000F439B File Offset: 0x000F259B
		public CodeTypeReference ReturnType
		{
			get
			{
				if (this.returnType == null)
				{
					this.returnType = new CodeTypeReference("");
				}
				return this.returnType;
			}
			set
			{
				this.returnType = value;
			}
		}

		/// <summary>Gets the parameters of the delegate.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeParameterDeclarationExpressionCollection" /> that indicates the parameters of the delegate.</returns>
		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x000F43A4 File Offset: 0x000F25A4
		public CodeParameterDeclarationExpressionCollection Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x04002C14 RID: 11284
		private CodeParameterDeclarationExpressionCollection parameters = new CodeParameterDeclarationExpressionCollection();

		// Token: 0x04002C15 RID: 11285
		private CodeTypeReference returnType;
	}
}
