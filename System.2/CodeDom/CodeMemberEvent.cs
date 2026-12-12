using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a declaration for an event of a type.</summary>
	// Token: 0x0200063B RID: 1595
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeMemberEvent : CodeTypeMember
	{
		/// <summary>Gets or sets the data type of the delegate type that handles the event.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the delegate type that handles the event.</returns>
		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060039EE RID: 14830 RVA: 0x000F2B71 File Offset: 0x000F0D71
		// (set) Token: 0x060039EF RID: 14831 RVA: 0x000F2B91 File Offset: 0x000F0D91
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

		/// <summary>Gets or sets the privately implemented data type, if any.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReference" /> that indicates the data type that the event privately implements.</returns>
		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060039F0 RID: 14832 RVA: 0x000F2B9A File Offset: 0x000F0D9A
		// (set) Token: 0x060039F1 RID: 14833 RVA: 0x000F2BA2 File Offset: 0x000F0DA2
		public CodeTypeReference PrivateImplementationType
		{
			get
			{
				return this.privateImplements;
			}
			set
			{
				this.privateImplements = value;
			}
		}

		/// <summary>Gets or sets the data type that the member event implements.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeReferenceCollection" /> that indicates the data type or types that the member event implements.</returns>
		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060039F2 RID: 14834 RVA: 0x000F2BAB File Offset: 0x000F0DAB
		public CodeTypeReferenceCollection ImplementationTypes
		{
			get
			{
				if (this.implementationTypes == null)
				{
					this.implementationTypes = new CodeTypeReferenceCollection();
				}
				return this.implementationTypes;
			}
		}

		// Token: 0x04002BB8 RID: 11192
		private CodeTypeReference type;

		// Token: 0x04002BB9 RID: 11193
		private CodeTypeReference privateImplements;

		// Token: 0x04002BBA RID: 11194
		private CodeTypeReferenceCollection implementationTypes;
	}
}
