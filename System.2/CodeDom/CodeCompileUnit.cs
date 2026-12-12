using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	/// <summary>Provides a container for a CodeDOM program graph.</summary>
	// Token: 0x02000627 RID: 1575
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeCompileUnit : CodeObject
	{
		/// <summary>Gets the collection of namespaces.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeNamespaceCollection" /> that indicates the namespaces that the compile unit uses.</returns>
		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x0600397A RID: 14714 RVA: 0x000F23E7 File Offset: 0x000F05E7
		public CodeNamespaceCollection Namespaces
		{
			get
			{
				return this.namespaces;
			}
		}

		/// <summary>Gets the referenced assemblies.</summary>
		/// <returns>A <see cref="T:System.Collections.Specialized.StringCollection" /> that contains the file names of the referenced assemblies.</returns>
		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x0600397B RID: 14715 RVA: 0x000F23EF File Offset: 0x000F05EF
		public StringCollection ReferencedAssemblies
		{
			get
			{
				if (this.assemblies == null)
				{
					this.assemblies = new StringCollection();
				}
				return this.assemblies;
			}
		}

		/// <summary>Gets a collection of custom attributes for the generated assembly.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the custom attributes for the generated assembly.</returns>
		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x0600397C RID: 14716 RVA: 0x000F240A File Offset: 0x000F060A
		public CodeAttributeDeclarationCollection AssemblyCustomAttributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new CodeAttributeDeclarationCollection();
				}
				return this.attributes;
			}
		}

		/// <summary>Gets a <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing start directives.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing start directives.</returns>
		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x0600397D RID: 14717 RVA: 0x000F2425 File Offset: 0x000F0625
		public CodeDirectiveCollection StartDirectives
		{
			get
			{
				if (this.startDirectives == null)
				{
					this.startDirectives = new CodeDirectiveCollection();
				}
				return this.startDirectives;
			}
		}

		/// <summary>Gets a <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing end directives.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing end directives.</returns>
		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x0600397E RID: 14718 RVA: 0x000F2440 File Offset: 0x000F0640
		public CodeDirectiveCollection EndDirectives
		{
			get
			{
				if (this.endDirectives == null)
				{
					this.endDirectives = new CodeDirectiveCollection();
				}
				return this.endDirectives;
			}
		}

		// Token: 0x04002B96 RID: 11158
		private CodeNamespaceCollection namespaces = new CodeNamespaceCollection();

		// Token: 0x04002B97 RID: 11159
		private StringCollection assemblies;

		// Token: 0x04002B98 RID: 11160
		private CodeAttributeDeclarationCollection attributes;

		// Token: 0x04002B99 RID: 11161
		[OptionalField]
		private CodeDirectiveCollection startDirectives;

		// Token: 0x04002B9A RID: 11162
		[OptionalField]
		private CodeDirectiveCollection endDirectives;
	}
}
