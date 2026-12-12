using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a labeled statement or a stand-alone label.</summary>
	// Token: 0x02000639 RID: 1593
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeLabeledStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLabeledStatement" /> class.</summary>
		// Token: 0x060039E0 RID: 14816 RVA: 0x000F2ABE File Offset: 0x000F0CBE
		public CodeLabeledStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLabeledStatement" /> class using the specified label name.</summary>
		/// <param name="label">The name of the label.</param>
		// Token: 0x060039E1 RID: 14817 RVA: 0x000F2AC6 File Offset: 0x000F0CC6
		public CodeLabeledStatement(string label)
		{
			this.label = label;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeLabeledStatement" /> class using the specified label name and statement.</summary>
		/// <param name="label">The name of the label.</param>
		/// <param name="statement">The <see cref="T:System.CodeDom.CodeStatement" /> to associate with the label.</param>
		// Token: 0x060039E2 RID: 14818 RVA: 0x000F2AD5 File Offset: 0x000F0CD5
		public CodeLabeledStatement(string label, CodeStatement statement)
		{
			this.label = label;
			this.statement = statement;
		}

		/// <summary>Gets or sets the name of the label.</summary>
		/// <returns>The name of the label.</returns>
		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x060039E3 RID: 14819 RVA: 0x000F2AEB File Offset: 0x000F0CEB
		// (set) Token: 0x060039E4 RID: 14820 RVA: 0x000F2B01 File Offset: 0x000F0D01
		public string Label
		{
			get
			{
				if (this.label != null)
				{
					return this.label;
				}
				return string.Empty;
			}
			set
			{
				this.label = value;
			}
		}

		/// <summary>Gets or sets the optional associated statement.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeStatement" /> that indicates the statement associated with the label.</returns>
		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x060039E5 RID: 14821 RVA: 0x000F2B0A File Offset: 0x000F0D0A
		// (set) Token: 0x060039E6 RID: 14822 RVA: 0x000F2B12 File Offset: 0x000F0D12
		public CodeStatement Statement
		{
			get
			{
				return this.statement;
			}
			set
			{
				this.statement = value;
			}
		}

		// Token: 0x04002BB4 RID: 11188
		private string label;

		// Token: 0x04002BB5 RID: 11189
		private CodeStatement statement;
	}
}
