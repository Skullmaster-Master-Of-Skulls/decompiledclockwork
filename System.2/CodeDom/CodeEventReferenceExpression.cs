using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to an event.</summary>
	// Token: 0x02000631 RID: 1585
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeEventReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeEventReferenceExpression" /> class.</summary>
		// Token: 0x060039B0 RID: 14768 RVA: 0x000F27CC File Offset: 0x000F09CC
		public CodeEventReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeEventReferenceExpression" /> class using the specified target object and event name.</summary>
		/// <param name="targetObject">A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the event.</param>
		/// <param name="eventName">The name of the event to reference.</param>
		// Token: 0x060039B1 RID: 14769 RVA: 0x000F27D4 File Offset: 0x000F09D4
		public CodeEventReferenceExpression(CodeExpression targetObject, string eventName)
		{
			this.targetObject = targetObject;
			this.eventName = eventName;
		}

		/// <summary>Gets or sets the object that contains the event.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeExpression" /> that indicates the object that contains the event.</returns>
		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x060039B2 RID: 14770 RVA: 0x000F27EA File Offset: 0x000F09EA
		// (set) Token: 0x060039B3 RID: 14771 RVA: 0x000F27F2 File Offset: 0x000F09F2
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

		/// <summary>Gets or sets the name of the event.</summary>
		/// <returns>The name of the event.</returns>
		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x060039B4 RID: 14772 RVA: 0x000F27FB File Offset: 0x000F09FB
		// (set) Token: 0x060039B5 RID: 14773 RVA: 0x000F2811 File Offset: 0x000F0A11
		public string EventName
		{
			get
			{
				if (this.eventName != null)
				{
					return this.eventName;
				}
				return string.Empty;
			}
			set
			{
				this.eventName = value;
			}
		}

		// Token: 0x04002BA8 RID: 11176
		private CodeExpression targetObject;

		// Token: 0x04002BA9 RID: 11177
		private string eventName;
	}
}
