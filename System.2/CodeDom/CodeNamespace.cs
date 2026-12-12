using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	/// <summary>Represents a namespace declaration.</summary>
	// Token: 0x02000642 RID: 1602
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeNamespace : CodeObject
	{
		/// <summary>An event that will be raised the first time the <see cref="P:System.CodeDom.CodeNamespace.Comments" /> collection is accessed.</summary>
		// Token: 0x1400006D RID: 109
		// (add) Token: 0x06003A2A RID: 14890 RVA: 0x000F3148 File Offset: 0x000F1348
		// (remove) Token: 0x06003A2B RID: 14891 RVA: 0x000F3180 File Offset: 0x000F1380
		public event EventHandler PopulateComments;

		/// <summary>An event that will be raised the first time the <see cref="P:System.CodeDom.CodeNamespace.Imports" /> collection is accessed.</summary>
		// Token: 0x1400006E RID: 110
		// (add) Token: 0x06003A2C RID: 14892 RVA: 0x000F31B8 File Offset: 0x000F13B8
		// (remove) Token: 0x06003A2D RID: 14893 RVA: 0x000F31F0 File Offset: 0x000F13F0
		public event EventHandler PopulateImports;

		/// <summary>An event that will be raised the first time the <see cref="P:System.CodeDom.CodeNamespace.Types" /> collection is accessed.</summary>
		// Token: 0x1400006F RID: 111
		// (add) Token: 0x06003A2E RID: 14894 RVA: 0x000F3228 File Offset: 0x000F1428
		// (remove) Token: 0x06003A2F RID: 14895 RVA: 0x000F3260 File Offset: 0x000F1460
		public event EventHandler PopulateTypes;

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeNamespace" /> class.</summary>
		// Token: 0x06003A30 RID: 14896 RVA: 0x000F3295 File Offset: 0x000F1495
		public CodeNamespace()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeNamespace" /> class using the specified name.</summary>
		/// <param name="name">The name of the namespace being declared.</param>
		// Token: 0x06003A31 RID: 14897 RVA: 0x000F32C9 File Offset: 0x000F14C9
		public CodeNamespace(string name)
		{
			this.Name = name;
		}

		// Token: 0x06003A32 RID: 14898 RVA: 0x000F3304 File Offset: 0x000F1504
		private CodeNamespace(SerializationInfo info, StreamingContext context)
		{
		}

		/// <summary>Gets the collection of types that the namespace contains.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeDeclarationCollection" /> that indicates the types contained in the namespace.</returns>
		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06003A33 RID: 14899 RVA: 0x000F3338 File Offset: 0x000F1538
		public CodeTypeDeclarationCollection Types
		{
			get
			{
				if ((this.populated & 4) == 0)
				{
					this.populated |= 4;
					if (this.PopulateTypes != null)
					{
						this.PopulateTypes(this, EventArgs.Empty);
					}
				}
				return this.classes;
			}
		}

		/// <summary>Gets the collection of namespace import directives used by the namespace.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeNamespaceImportCollection" /> that indicates the namespace import directives used by the namespace.</returns>
		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06003A34 RID: 14900 RVA: 0x000F3371 File Offset: 0x000F1571
		public CodeNamespaceImportCollection Imports
		{
			get
			{
				if ((this.populated & 1) == 0)
				{
					this.populated |= 1;
					if (this.PopulateImports != null)
					{
						this.PopulateImports(this, EventArgs.Empty);
					}
				}
				return this.imports;
			}
		}

		/// <summary>Gets or sets the name of the namespace.</summary>
		/// <returns>The name of the namespace.</returns>
		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003A35 RID: 14901 RVA: 0x000F33AA File Offset: 0x000F15AA
		// (set) Token: 0x06003A36 RID: 14902 RVA: 0x000F33C0 File Offset: 0x000F15C0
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

		/// <summary>Gets the comments for the namespace.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeCommentStatementCollection" /> that indicates the comments for the namespace.</returns>
		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06003A37 RID: 14903 RVA: 0x000F33C9 File Offset: 0x000F15C9
		public CodeCommentStatementCollection Comments
		{
			get
			{
				if ((this.populated & 2) == 0)
				{
					this.populated |= 2;
					if (this.PopulateComments != null)
					{
						this.PopulateComments(this, EventArgs.Empty);
					}
				}
				return this.comments;
			}
		}

		// Token: 0x04002BD9 RID: 11225
		private string name;

		// Token: 0x04002BDA RID: 11226
		private CodeNamespaceImportCollection imports = new CodeNamespaceImportCollection();

		// Token: 0x04002BDB RID: 11227
		private CodeCommentStatementCollection comments = new CodeCommentStatementCollection();

		// Token: 0x04002BDC RID: 11228
		private CodeTypeDeclarationCollection classes = new CodeTypeDeclarationCollection();

		// Token: 0x04002BDD RID: 11229
		private CodeNamespaceCollection namespaces = new CodeNamespaceCollection();

		// Token: 0x04002BDE RID: 11230
		private int populated;

		// Token: 0x04002BDF RID: 11231
		private const int ImportsCollection = 1;

		// Token: 0x04002BE0 RID: 11232
		private const int CommentsCollection = 2;

		// Token: 0x04002BE1 RID: 11233
		private const int TypesCollection = 4;
	}
}
