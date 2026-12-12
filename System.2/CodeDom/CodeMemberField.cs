using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for a field of a type.</summary>
	// Token: 0x0200063C RID: 1596
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMemberField : CodeTypeMember
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class.</summary>
		// Token: 0x060039F3 RID: 14835 RVA: 0x000F2BC6 File Offset: 0x000F0DC6
		public CodeMemberField()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class using the specified field type and field name.</summary>
		/// <param name="type">An object that indicates the type of the field.</param>
		/// <param name="name">The name of the field.</param>
		// Token: 0x060039F4 RID: 14836 RVA: 0x000F2BCE File Offset: 0x000F0DCE
		public CodeMemberField(CodeTypeReference type, string name)
		{
			this.Type = type;
			base.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class using the specified field type and field name.</summary>
		/// <param name="type">The type of the field.</param>
		/// <param name="name">The name of the field.</param>
		// Token: 0x060039F5 RID: 14837 RVA: 0x000F2BE4 File Offset: 0x000F0DE4
		public CodeMemberField(string type, string name)
		{
			this.Type = new CodeTypeReference(type);
			base.Name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeMemberField" /> class using the specified field type and field name.</summary>
		/// <param name="type">The type of the field.</param>
		/// <param name="name">The name of the field.</param>
		// Token: 0x060039F6 RID: 14838 RVA: 0x000F2BFF File Offset: 0x000F0DFF
		public CodeMemberField(Type type, string name)
		{
			this.Type = new CodeTypeReference(type);
			base.Name = name;
		}

		/// <summary>Gets or sets the type of the field.</summary>
		/// <returns>The type of the field.</returns>
		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060039F7 RID: 14839 RVA: 0x000F2C1A File Offset: 0x000F0E1A
		// (set) Token: 0x060039F8 RID: 14840 RVA: 0x000F2C3A File Offset: 0x000F0E3A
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

		/// <summary>Gets or sets the initialization expression for the field.</summary>
		/// <returns>The initialization expression for the field.</returns>
		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060039F9 RID: 14841 RVA: 0x000F2C43 File Offset: 0x000F0E43
		// (set) Token: 0x060039FA RID: 14842 RVA: 0x000F2C4B File Offset: 0x000F0E4B
		public CodeExpression InitExpression
		{
			get
			{
				return this.initExpression;
			}
			set
			{
				this.initExpression = value;
			}
		}

		// Token: 0x04002BBB RID: 11195
		private CodeTypeReference type;

		// Token: 0x04002BBC RID: 11196
		private CodeExpression initExpression;
	}
}
