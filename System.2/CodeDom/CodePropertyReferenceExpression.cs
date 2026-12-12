using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to the value of a property.</summary>
	// Token: 0x0200064B RID: 1611
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodePropertyReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePropertyReferenceExpression" /> class.</summary>
		// Token: 0x06003A8A RID: 14986 RVA: 0x000F3A68 File Offset: 0x000F1C68
		public CodePropertyReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodePropertyReferenceExpression" /> class using the specified target object and property name.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the property to reference.</param>
		/// <param name="propertyName">The name of the property to reference.</param>
		// Token: 0x06003A8B RID: 14987 RVA: 0x000F3A7B File Offset: 0x000F1C7B
		public CodePropertyReferenceExpression(CodeExpression targetObject, string propertyName)
		{
			this.TargetObject = targetObject;
			this.PropertyName = propertyName;
		}

		/// <summary>Gets or sets the object that contains the property to reference.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the property to reference.</returns>
		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06003A8C RID: 14988 RVA: 0x000F3A9C File Offset: 0x000F1C9C
		// (set) Token: 0x06003A8D RID: 14989 RVA: 0x000F3AA4 File Offset: 0x000F1CA4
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

		/// <summary>Gets or sets the name of the property to reference.</summary>
		/// <returns>The name of the property to reference.</returns>
		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06003A8E RID: 14990 RVA: 0x000F3AAD File Offset: 0x000F1CAD
		// (set) Token: 0x06003A8F RID: 14991 RVA: 0x000F3AC3 File Offset: 0x000F1CC3
		public string PropertyName
		{
			get
			{
				if (this.propertyName != null)
				{
					return this.propertyName;
				}
				return string.Empty;
			}
			set
			{
				this.propertyName = value;
			}
		}

		// Token: 0x04002BF1 RID: 11249
		private CodeExpression targetObject;

		// Token: 0x04002BF2 RID: 11250
		private string propertyName;

		// Token: 0x04002BF3 RID: 11251
		private CodeExpressionCollection parameters = new CodeExpressionCollection();
	}
}
