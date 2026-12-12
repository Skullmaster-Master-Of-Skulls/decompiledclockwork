using System;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.CodeDom
{
	/// <summary>Represents the <see langword="abstract" /> base class from which all code statements derive.</summary>
	// Token: 0x02000654 RID: 1620
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeStatement : CodeObject
	{
		/// <summary>Gets or sets the line on which the code statement occurs.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeLinePragma" /> object that indicates the context of the code statement.</returns>
		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06003AB0 RID: 15024 RVA: 0x000F3C7A File Offset: 0x000F1E7A
		// (set) Token: 0x06003AB1 RID: 15025 RVA: 0x000F3C82 File Offset: 0x000F1E82
		public CodeLinePragma LinePragma
		{
			get
			{
				return this.linePragma;
			}
			set
			{
				this.linePragma = value;
			}
		}

		/// <summary>Gets a <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object that contains start directives.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing start directives.</returns>
		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06003AB2 RID: 15026 RVA: 0x000F3C8B File Offset: 0x000F1E8B
		public CodeDirectiveCollection StartDirectives
		{
			get
			{
				if (this.startDirectives == null)
				{
					this.startDirectives = new CodeDirectiveCollection();
				}
				return this.startDirectives;
			}
		}

		/// <summary>Gets a <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object that contains end directives.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeDirectiveCollection" /> object containing end directives.</returns>
		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06003AB3 RID: 15027 RVA: 0x000F3CA6 File Offset: 0x000F1EA6
		public CodeDirectiveCollection EndDirectives
		{
			get
			{
				if (this.endDirectives == null)
				{
					this.endDirectives = new CodeDirectiveCollection();
				}
				return this.endDirectives;
			}
		}

		// Token: 0x04002C01 RID: 11265
		private CodeLinePragma linePragma;

		// Token: 0x04002C02 RID: 11266
		[OptionalField]
		private CodeDirectiveCollection startDirectives;

		// Token: 0x04002C03 RID: 11267
		[OptionalField]
		private CodeDirectiveCollection endDirectives;
	}
}
