using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to a field.</summary>
	// Token: 0x02000635 RID: 1589
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeFieldReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeFieldReferenceExpression" /> class.</summary>
		// Token: 0x060039C8 RID: 14792 RVA: 0x000F2958 File Offset: 0x000F0B58
		public CodeFieldReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeFieldReferenceExpression" /> class using the specified target object and field name.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the field.</param>
		/// <param name="fieldName">The name of the field.</param>
		// Token: 0x060039C9 RID: 14793 RVA: 0x000F2960 File Offset: 0x000F0B60
		public CodeFieldReferenceExpression(CodeExpression targetObject, string fieldName)
		{
			this.TargetObject = targetObject;
			this.FieldName = fieldName;
		}

		/// <summary>Gets or sets the object that contains the field to reference.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the field to reference.</returns>
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x060039CA RID: 14794 RVA: 0x000F2976 File Offset: 0x000F0B76
		// (set) Token: 0x060039CB RID: 14795 RVA: 0x000F297E File Offset: 0x000F0B7E
		public CodeExpression TargetObject
		{
			get
			{
				return this.targetObject;
			}
			set
			{
				this.targetObject = value;
			}
		}

		/// <summary>Gets or sets the name of the field to reference.</summary>
		/// <returns>A string containing the field name.</returns>
		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x060039CC RID: 14796 RVA: 0x000F2987 File Offset: 0x000F0B87
		// (set) Token: 0x060039CD RID: 14797 RVA: 0x000F299D File Offset: 0x000F0B9D
		public string FieldName
		{
			get
			{
				if (this.fieldName != null)
				{
					return this.fieldName;
				}
				return string.Empty;
			}
			set
			{
				this.fieldName = value;
			}
		}

		// Token: 0x04002BAB RID: 11179
		private CodeExpression targetObject;

		// Token: 0x04002BAC RID: 11180
		private string fieldName;
	}
}
