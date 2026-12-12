using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a <see langword="goto" /> statement.</summary>
	// Token: 0x02000636 RID: 1590
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeGotoStatement : CodeStatement
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeGotoStatement" /> class.</summary>
		// Token: 0x060039CE RID: 14798 RVA: 0x000F29A6 File Offset: 0x000F0BA6
		public CodeGotoStatement()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeGotoStatement" /> class using the specified label name.</summary>
		/// <param name="label">The name of the label at which to continue program execution.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="Label" /> is <see langword="null" />.</exception>
		// Token: 0x060039CF RID: 14799 RVA: 0x000F29AE File Offset: 0x000F0BAE
		public CodeGotoStatement(string label)
		{
			this.Label = label;
		}

		/// <summary>Gets or sets the name of the label at which to continue program execution.</summary>
		/// <returns>A string that indicates the name of the label at which to continue program execution.</returns>
		/// <exception cref="T:System.ArgumentNullException">The label cannot be set because <paramref name="value" /> is <see langword="null" /> or an empty string.</exception>
		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x060039D0 RID: 14800 RVA: 0x000F29BD File Offset: 0x000F0BBD
		// (set) Token: 0x060039D1 RID: 14801 RVA: 0x000F29C5 File Offset: 0x000F0BC5
		public string Label
		{
			get
			{
				return this.label;
			}
			set
			{
				if (string.IsNullOrEmpty(value))
				{
					throw new ArgumentNullException("value");
				}
				this.label = value;
			}
		}

		// Token: 0x04002BAD RID: 11181
		private string label;
	}
}
