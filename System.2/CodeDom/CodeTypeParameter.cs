using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a type parameter of a generic type or method.</summary>
	// Token: 0x02000660 RID: 1632
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeParameter : CodeObject
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeParameter" /> class.</summary>
		// Token: 0x06003B15 RID: 15125 RVA: 0x000F45E4 File Offset: 0x000F27E4
		public CodeTypeParameter()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeParameter" /> class with the specified type parameter name.</summary>
		/// <param name="name">The name of the type parameter.</param>
		// Token: 0x06003B16 RID: 15126 RVA: 0x000F45EC File Offset: 0x000F27EC
		public CodeTypeParameter(string name)
		{
			this.name = name;
		}

		/// <summary>Gets or sets the name of the type parameter.</summary>
		/// <returns>The name of the type parameter. The default is an empty string ("").</returns>
		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06003B17 RID: 15127 RVA: 0x000F45FB File Offset: 0x000F27FB
		// (set) Token: 0x06003B18 RID: 15128 RVA: 0x000F4611 File Offset: 0x000F2811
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

		/// <summary>Gets the constraints for the type parameter.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> object that contains the constraints for the type parameter.</returns>
		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06003B19 RID: 15129 RVA: 0x000F461A File Offset: 0x000F281A
		public CodeTypeReferenceCollection Constraints
		{
			get
			{
				if (this.constraints == null)
				{
					this.constraints = new CodeTypeReferenceCollection();
				}
				return this.constraints;
			}
		}

		/// <summary>Gets the custom attributes of the type parameter.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeAttributeDeclarationCollection" /> that indicates the custom attributes of the type parameter. The default is <see langword="null" />.</returns>
		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06003B1A RID: 15130 RVA: 0x000F4635 File Offset: 0x000F2835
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
		}

		/// <summary>Gets or sets a value indicating whether the type parameter has a constructor constraint.</summary>
		/// <returns>
		///   <see langword="true" /> if the type parameter has a constructor constraint; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06003B1B RID: 15131 RVA: 0x000F4650 File Offset: 0x000F2850
		// (set) Token: 0x06003B1C RID: 15132 RVA: 0x000F4658 File Offset: 0x000F2858
		public bool HasConstructorConstraint
		{
			get
			{
				return this.hasConstructorConstraint;
			}
			set
			{
				this.hasConstructorConstraint = value;
			}
		}

		// Token: 0x04002C1E RID: 11294
		private string name;

		// Token: 0x04002C1F RID: 11295
		private CodeAttributeDeclarationCollection customAttributes;

		// Token: 0x04002C20 RID: 11296
		private CodeTypeReferenceCollection constraints;

		// Token: 0x04002C21 RID: 11297
		private bool hasConstructorConstraint;
	}
}
