using System;
using System.Runtime.InteropServices;

namespace System.CodeDom
{
	/// <summary>Defines identifiers used to indicate the direction of parameter and argument declarations.</summary>
	// Token: 0x02000668 RID: 1640
	[ComVisible(true)]
	[Serializable]
	public enum FieldDirection
	{
		/// <summary>An incoming field.</summary>
		// Token: 0x04002C32 RID: 11314
		In,
		/// <summary>An outgoing field.</summary>
		// Token: 0x04002C33 RID: 11315
		Out,
		/// <summary>A field by reference.</summary>
		// Token: 0x04002C34 RID: 11316
		Ref
	}
}
