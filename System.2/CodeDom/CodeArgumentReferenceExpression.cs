using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a reference to the value of an argument passed to a method.</summary>
	// Token: 0x02000614 RID: 1556
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeArgumentReferenceExpression : CodeExpression
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArgumentReferenceExpression" /> class.</summary>
		// Token: 0x060038DF RID: 14559 RVA: 0x000F18B7 File Offset: 0x000EFAB7
		public CodeArgumentReferenceExpression()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeArgumentReferenceExpression" /> class using the specified parameter name.</summary>
		/// <param name="parameterName">The name of the parameter to reference.</param>
		// Token: 0x060038E0 RID: 14560 RVA: 0x000F18BF File Offset: 0x000EFABF
		public CodeArgumentReferenceExpression(string parameterName)
		{
			this.parameterName = parameterName;
		}

		/// <summary>Gets or sets the name of the parameter this expression references.</summary>
		/// <returns>The name of the parameter to reference.</returns>
		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x060038E1 RID: 14561 RVA: 0x000F18CE File Offset: 0x000EFACE
		// (set) Token: 0x060038E2 RID: 14562 RVA: 0x000F18E4 File Offset: 0x000EFAE4
		public string ParameterName
		{
			get
			{
				if (this.parameterName != null)
				{
					return this.parameterName;
				}
				return string.Empty;
			}
			set
			{
				this.parameterName = value;
			}
		}

		// Token: 0x04002B66 RID: 11110
		private string parameterName;
	}
}
