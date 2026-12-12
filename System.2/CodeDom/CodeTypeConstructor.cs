using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Represents a static constructor for a class.</summary>
	// Token: 0x02000659 RID: 1625
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[ComVisible(true)]
	[Serializable]
	public class CodeTypeConstructor : CodeMemberMethod
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.CodeTypeConstructor" /> class.</summary>
		// Token: 0x06003ACE RID: 15054 RVA: 0x000F3F00 File Offset: 0x000F2100
		public CodeTypeConstructor()
		{
			base.Name = ".cctor";
		}
	}
}
