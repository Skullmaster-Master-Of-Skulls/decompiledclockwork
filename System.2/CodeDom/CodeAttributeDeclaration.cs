using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	/// <summary>Represents an attribute declaration.</summary>
	// Token: 0x0200061B RID: 1563
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAttributeDeclaration
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> class.</summary>
		// Token: 0x0600391A RID: 14618 RVA: 0x000F1D18 File Offset: 0x000EFF18
		public CodeAttributeDeclaration()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> class using the specified name.</summary>
		/// <param name="name">The name of the attribute.</param>
		// Token: 0x0600391B RID: 14619 RVA: 0x000F1D2B File Offset: 0x000EFF2B
		public CodeAttributeDeclaration(string name)
		{
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> class using the specified name and arguments.</summary>
		/// <param name="name">The name of the attribute.</param>
		/// <param name="arguments">An array of type <see cref="T:System.CodeDom.CodeAttributeArgument" /> that contains the arguments for the attribute.</param>
		// Token: 0x0600391C RID: 14620 RVA: 0x000F1D45 File Offset: 0x000EFF45
		public CodeAttributeDeclaration(string name, params CodeAttributeArgument[] arguments)
		{
			this.Name = name;
			this.Arguments.AddRange(arguments);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> class using the specified code type reference.</summary>
		/// <param name="attributeType">The <see cref="T:System.CodeDom.CodeTypeReference" /> that identifies the attribute.</param>
		// Token: 0x0600391D RID: 14621 RVA: 0x000F1D6B File Offset: 0x000EFF6B
		public CodeAttributeDeclaration(CodeTypeReference attributeType)
			: this(attributeType, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeDeclaration" /> class using the specified code type reference and arguments.</summary>
		/// <param name="attributeType">The <see cref="T:System.CodeDom.CodeTypeReference" /> that identifies the attribute.</param>
		/// <param name="arguments">An array of type <see cref="T:System.CodeDom.CodeAttributeArgument" /> that contains the arguments for the attribute.</param>
		// Token: 0x0600391E RID: 14622 RVA: 0x000F1D75 File Offset: 0x000EFF75
		public CodeAttributeDeclaration(CodeTypeReference attributeType, params CodeAttributeArgument[] arguments)
		{
			this.attributeType = attributeType;
			if (attributeType != null)
			{
				this.name = attributeType.BaseType;
			}
			if (arguments != null)
			{
				this.Arguments.AddRange(arguments);
			}
		}

		/// <summary>Gets or sets the name of the attribute being declared.</summary>
		/// <returns>The name of the attribute.</returns>
		// Token: 0x17000DA9 RID: 3497
		// (get) Token: 0x0600391F RID: 14623 RVA: 0x000F1DAD File Offset: 0x000EFFAD
		// (set) Token: 0x06003920 RID: 14624 RVA: 0x000F1DC3 File Offset: 0x000EFFC3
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
				this.attributeType = new CodeTypeReference(this.name);
			}
		}

		/// <summary>Gets the arguments for the attribute.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeAttributeArgumentCollection" /> that contains the arguments for the attribute.</returns>
		// Token: 0x17000DAA RID: 3498
		// (get) Token: 0x06003921 RID: 14625 RVA: 0x000F1DDD File Offset: 0x000EFFDD
		public CodeAttributeArgumentCollection Arguments
		{
			get
			{
				return this.arguments;
			}
		}

		/// <summary>Gets the code type reference for the code attribute declaration.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that identifies the <see cref="T:System.CodeDom.CodeAttributeDeclaration" />.</returns>
		// Token: 0x17000DAB RID: 3499
		// (get) Token: 0x06003922 RID: 14626 RVA: 0x000F1DE5 File Offset: 0x000EFFE5
		public CodeTypeReference AttributeType
		{
			get
			{
				return this.attributeType;
			}
		}

		// Token: 0x04002B73 RID: 11123
		private string name;

		// Token: 0x04002B74 RID: 11124
		private CodeAttributeArgumentCollection arguments = new CodeAttributeArgumentCollection();

		// Token: 0x04002B75 RID: 11125
		[OptionalField]
		private CodeTypeReference attributeType;
	}
}
