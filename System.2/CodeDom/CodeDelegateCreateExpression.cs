using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents an expression that creates a delegate.</summary>
	// Token: 0x0200062B RID: 1579
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeDelegateCreateExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDelegateCreateExpression" /> class.</summary>
		// Token: 0x0600398D RID: 14733 RVA: 0x000F2581 File Offset: 0x000F0781
		public CodeDelegateCreateExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeDelegateCreateExpression" /> class.</summary>
		/// <param name="delegateType">A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the delegate.</param>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object containing the event-handler method.</param>
		/// <param name="methodName">The name of the event-handler method.</param>
		// Token: 0x0600398E RID: 14734 RVA: 0x000F2589 File Offset: 0x000F0789
		public CodeDelegateCreateExpression(CodeTypeReference delegateType, CodeExpression targetObject, string methodName)
		{
			this.delegateType = delegateType;
			this.targetObject = targetObject;
			this.methodName = methodName;
		}

		/// <summary>Gets or sets the data type of the delegate.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type of the delegate.</returns>
		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x0600398F RID: 14735 RVA: 0x000F25A6 File Offset: 0x000F07A6
		// (set) Token: 0x06003990 RID: 14736 RVA: 0x000F25C6 File Offset: 0x000F07C6
		public CodeTypeReference DelegateType
		{
			get
			{
				if (this.delegateType == null)
				{
					this.delegateType = new CodeTypeReference("");
				}
				return this.delegateType;
			}
			set
			{
				this.delegateType = value;
			}
		}

		/// <summary>Gets or sets the object that contains the event-handler method.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object containing the event-handler method.</returns>
		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06003991 RID: 14737 RVA: 0x000F25CF File Offset: 0x000F07CF
		// (set) Token: 0x06003992 RID: 14738 RVA: 0x000F25D7 File Offset: 0x000F07D7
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

		/// <summary>Gets or sets the name of the event handler method.</summary>
		/// <returns>The name of the event handler method.</returns>
		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x06003993 RID: 14739 RVA: 0x000F25E0 File Offset: 0x000F07E0
		// (set) Token: 0x06003994 RID: 14740 RVA: 0x000F25F6 File Offset: 0x000F07F6
		public string MethodName
		{
			get
			{
				if (this.methodName != null)
				{
					return this.methodName;
				}
				return string.Empty;
			}
			set
			{
				this.methodName = value;
			}
		}

		// Token: 0x04002BA1 RID: 11169
		private CodeTypeReference delegateType;

		// Token: 0x04002BA2 RID: 11170
		private CodeExpression targetObject;

		// Token: 0x04002BA3 RID: 11171
		private string methodName;
	}
}
