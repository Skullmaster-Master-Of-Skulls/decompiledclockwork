using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents an argument used in a metadata attribute declaration.</summary>
	// Token: 0x02000619 RID: 1561
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeAttributeArgument
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeArgument" /> class.</summary>
		// Token: 0x06003906 RID: 14598 RVA: 0x000F1BAD File Offset: 0x000EFDAD
		public CodeAttributeArgument()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeArgument" /> class using the specified value.</summary>
		/// <param name="value">A <see cref="T:System.CodeDom.CodeExpression" /> that represents the value of the argument.</param>
		// Token: 0x06003907 RID: 14599 RVA: 0x000F1BB5 File Offset: 0x000EFDB5
		public CodeAttributeArgument(CodeExpression value)
		{
			this.Value = value;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeAttributeArgument" /> class using the specified name and value.</summary>
		/// <param name="name">The name of the attribute property the argument applies to.</param>
		/// <param name="value">A <see cref="T:System.CodeDom.CodeExpression" /> that represents the value of the argument.</param>
		// Token: 0x06003908 RID: 14600 RVA: 0x000F1BC4 File Offset: 0x000EFDC4
		public CodeAttributeArgument(string name, CodeExpression value)
		{
			this.Name = name;
			this.Value = value;
		}

		/// <summary>Gets or sets the name of the attribute.</summary>
		/// <returns>The name of the attribute property the argument is for.</returns>
		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x06003909 RID: 14601 RVA: 0x000F1BDA File Offset: 0x000EFDDA
		// (set) Token: 0x0600390A RID: 14602 RVA: 0x000F1BF0 File Offset: 0x000EFDF0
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

		/// <summary>Gets or sets the value for the attribute argument.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the value for the attribute argument.</returns>
		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x0600390B RID: 14603 RVA: 0x000F1BF9 File Offset: 0x000EFDF9
		// (set) Token: 0x0600390C RID: 14604 RVA: 0x000F1C01 File Offset: 0x000EFE01
		public CodeExpression Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x04002B71 RID: 11121
		private string name;

		// Token: 0x04002B72 RID: 11122
		private CodeExpression value;
	}
}
