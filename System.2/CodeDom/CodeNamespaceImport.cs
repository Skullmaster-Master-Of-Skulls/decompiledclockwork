using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a namespace import directive that indicates a namespace to use.</summary>
	// Token: 0x02000644 RID: 1604
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeNamespaceImport : CodeObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeNamespaceImport" /> class.</summary>
		// Token: 0x06003A45 RID: 14917 RVA: 0x000F3510 File Offset: 0x000F1710
		public CodeNamespaceImport()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeNamespaceImport" /> class using the specified namespace to import.</summary>
		/// <param name="nameSpace">The name of the namespace to import.</param>
		// Token: 0x06003A46 RID: 14918 RVA: 0x000F3518 File Offset: 0x000F1718
		public CodeNamespaceImport(string nameSpace)
		{
			this.Namespace = nameSpace;
		}

		/// <summary>Gets or sets the line and file the statement occurs on.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> that indicates the context of the statement.</returns>
		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003A47 RID: 14919 RVA: 0x000F3527 File Offset: 0x000F1727
		// (set) Token: 0x06003A48 RID: 14920 RVA: 0x000F352F File Offset: 0x000F172F
		public CodeLinePragma LinePragma
		{
			get
			{
				return this.linePragma;
			}
			set
			{
				this.linePragma = value;
			}
		}

		/// <summary>Gets or sets the namespace to import.</summary>
		/// <returns>The name of the namespace to import.</returns>
		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003A49 RID: 14921 RVA: 0x000F3538 File Offset: 0x000F1738
		// (set) Token: 0x06003A4A RID: 14922 RVA: 0x000F354E File Offset: 0x000F174E
		public string Namespace
		{
			get
			{
				if (this.nameSpace != null)
				{
					return this.nameSpace;
				}
				return string.Empty;
			}
			set
			{
				this.nameSpace = value;
			}
		}

		// Token: 0x04002BE5 RID: 11237
		private string nameSpace;

		// Token: 0x04002BE6 RID: 11238
		private CodeLinePragma linePragma;
	}
}
