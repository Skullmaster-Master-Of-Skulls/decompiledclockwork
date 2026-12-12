using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for an instance constructor of a type.</summary>
	// Token: 0x02000629 RID: 1577
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeConstructor : CodeMemberMethod
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeConstructor" /> class.</summary>
		// Token: 0x06003986 RID: 14726 RVA: 0x000F2508 File Offset: 0x000F0708
		public CodeConstructor()
		{
			base.Name = ".ctor";
		}

		/// <summary>Gets the collection of base constructor arguments.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that contains the base constructor arguments.</returns>
		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06003987 RID: 14727 RVA: 0x000F2531 File Offset: 0x000F0731
		public CodeExpressionCollection BaseConstructorArgs
		{
			get
			{
				return this.baseConstructorArgs;
			}
		}

		/// <summary>Gets the collection of chained constructor arguments.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpressionCollection" /> that contains the chained constructor arguments.</returns>
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x06003988 RID: 14728 RVA: 0x000F2539 File Offset: 0x000F0739
		public CodeExpressionCollection ChainedConstructorArgs
		{
			get
			{
				return this.chainedConstructorArgs;
			}
		}

		// Token: 0x04002B9E RID: 11166
		private CodeExpressionCollection baseConstructorArgs = new CodeExpressionCollection();

		// Token: 0x04002B9F RID: 11167
		private CodeExpressionCollection chainedConstructorArgs = new CodeExpressionCollection();
	}
}
