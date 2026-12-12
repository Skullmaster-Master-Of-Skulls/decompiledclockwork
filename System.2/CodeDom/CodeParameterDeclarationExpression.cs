using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a parameter declaration for a method, property, or constructor.</summary>
	// Token: 0x02000648 RID: 1608
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeParameterDeclarationExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class.</summary>
		// Token: 0x06003A6D RID: 14957 RVA: 0x000F3861 File Offset: 0x000F1A61
		public CodeParameterDeclarationExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class using the specified parameter type and name.</summary>
		/// <param name="type">An object that indicates the type of the parameter to declare.</param>
		/// <param name="name">The name of the parameter to declare.</param>
		// Token: 0x06003A6E RID: 14958 RVA: 0x000F3869 File Offset: 0x000F1A69
		public CodeParameterDeclarationExpression(CodeTypeReference type, string name)
		{
			this.Type = type;
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class using the specified parameter type and name.</summary>
		/// <param name="type">The type of the parameter to declare.</param>
		/// <param name="name">The name of the parameter to declare.</param>
		// Token: 0x06003A6F RID: 14959 RVA: 0x000F387F File Offset: 0x000F1A7F
		public CodeParameterDeclarationExpression(string type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeParameterDeclarationExpression" /> class using the specified parameter type and name.</summary>
		/// <param name="type">The type of the parameter to declare.</param>
		/// <param name="name">The name of the parameter to declare.</param>
		// Token: 0x06003A70 RID: 14960 RVA: 0x000F389A File Offset: 0x000F1A9A
		public CodeParameterDeclarationExpression(Type type, string name)
		{
			this.Type = new CodeTypeReference(type);
			this.Name = name;
		}

		/// <summary>Gets or sets the custom attributes for the parameter declaration.</summary>
		/// <returns>An object that indicates the custom attributes.</returns>
		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06003A71 RID: 14961 RVA: 0x000F38B5 File Offset: 0x000F1AB5
		// (set) Token: 0x06003A72 RID: 14962 RVA: 0x000F38D0 File Offset: 0x000F1AD0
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

		/// <summary>Gets or sets the direction of the field.</summary>
		/// <returns>An object that indicates the direction of the field.</returns>
		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06003A73 RID: 14963 RVA: 0x000F38D9 File Offset: 0x000F1AD9
		// (set) Token: 0x06003A74 RID: 14964 RVA: 0x000F38E1 File Offset: 0x000F1AE1
		public FieldDirection Direction
		{
			get
			{
				return this.dir;
			}
			set
			{
				this.dir = value;
			}
		}

		/// <summary>Gets or sets the type of the parameter.</summary>
		/// <returns>The type of the parameter.</returns>
		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06003A75 RID: 14965 RVA: 0x000F38EA File Offset: 0x000F1AEA
		// (set) Token: 0x06003A76 RID: 14966 RVA: 0x000F390A File Offset: 0x000F1B0A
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

		/// <summary>Gets or sets the name of the parameter.</summary>
		/// <returns>The name of the parameter.</returns>
		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06003A77 RID: 14967 RVA: 0x000F3913 File Offset: 0x000F1B13
		// (set) Token: 0x06003A78 RID: 14968 RVA: 0x000F3929 File Offset: 0x000F1B29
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

		// Token: 0x04002BEC RID: 11244
		private CodeTypeReference type;

		// Token: 0x04002BED RID: 11245
		private string name;

		// Token: 0x04002BEE RID: 11246
		private CodeAttributeDeclarationCollection customAttributes;

		// Token: 0x04002BEF RID: 11247
		private FieldDirection dir;
	}
}
