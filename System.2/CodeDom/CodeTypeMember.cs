using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	/// <summary>Provides a base class for a member of a type. Type members include fields, methods, properties, constructors and nested types.</summary>
	// Token: 0x0200065D RID: 1629
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeMember : CodeObject
	{
		/// <summary>Gets or sets the name of the member.</summary>
		/// <returns>The name of the member.</returns>
		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06003AF6 RID: 15094 RVA: 0x000F43AC File Offset: 0x000F25AC
		// (set) Token: 0x06003AF7 RID: 15095 RVA: 0x000F43C2 File Offset: 0x000F25C2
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

		/// <summary>Gets or sets the attributes of the member.</summary>
		/// <returns>A bitwise combination of the <see cref="T:System.CodeDom.MemberAttributes" /> values used to indicate the attributes of the member. The default value is <see cref="F:System.CodeDom.MemberAttributes.Private" /> | <see cref="F:System.CodeDom.MemberAttributes.Final" />.</returns>
		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06003AF8 RID: 15096 RVA: 0x000F43CB File Offset: 0x000F25CB
		// (set) Token: 0x06003AF9 RID: 15097 RVA: 0x000F43D3 File Offset: 0x000F25D3
		public MemberAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
			set
			{
				this.attributes = value;
			}
		}

		/// <summary>Gets or sets the custom attributes of the member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the custom attributes of the member.</returns>
		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06003AFA RID: 15098 RVA: 0x000F43DC File Offset: 0x000F25DC
		// (set) Token: 0x06003AFB RID: 15099 RVA: 0x000F43F7 File Offset: 0x000F25F7
		public CodeAttributeDeclarationCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.customAttributes = new CodeAttributeDeclarationCollection();
				}
				return this.customAttributes;
			}
			set
			{
				this.customAttributes = value;
			}
		}

		/// <summary>Gets or sets the line on which the type member statement occurs.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> object that indicates the location of the type member declaration.</returns>
		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06003AFC RID: 15100 RVA: 0x000F4400 File Offset: 0x000F2600
		// (set) Token: 0x06003AFD RID: 15101 RVA: 0x000F4408 File Offset: 0x000F2608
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

		/// <summary>Gets the collection of comments for the type member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeCommentStatementCollection" /> that indicates the comments for the member.</returns>
		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06003AFE RID: 15102 RVA: 0x000F4411 File Offset: 0x000F2611
		public CodeCommentStatementCollection Comments
		{
			get
			{
				return this.comments;
			}
		}

		/// <summary>Gets the start directives for the member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing start directives.</returns>
		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06003AFF RID: 15103 RVA: 0x000F4419 File Offset: 0x000F2619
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

		/// <summary>Gets the end directives for the member.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing end directives.</returns>
		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06003B00 RID: 15104 RVA: 0x000F4434 File Offset: 0x000F2634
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

		// Token: 0x04002C16 RID: 11286
		private MemberAttributes attributes = (MemberAttributes)20482;

		// Token: 0x04002C17 RID: 11287
		private string name;

		// Token: 0x04002C18 RID: 11288
		private CodeCommentStatementCollection comments = new CodeCommentStatementCollection();

		// Token: 0x04002C19 RID: 11289
		private CodeAttributeDeclarationCollection customAttributes;

		// Token: 0x04002C1A RID: 11290
		private CodeLinePragma linePragma;

		// Token: 0x04002C1B RID: 11291
		[OptionalField]
		private CodeDirectiveCollection startDirectives;

		// Token: 0x04002C1C RID: 11292
		[OptionalField]
		private CodeDirectiveCollection endDirectives;
	}
}
