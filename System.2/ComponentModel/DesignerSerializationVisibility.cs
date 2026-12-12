using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	/// <summary>Specifies the visibility a property has to the design-time serializer.</summary>
	// Token: 0x02000541 RID: 1345
	[ComVisible(true)]
	public enum DesignerSerializationVisibility
	{
		/// <summary>The code generator does not produce code for the object.</summary>
		// Token: 0x04002973 RID: 10611
		Hidden,
		/// <summary>The code generator produces code for the object.</summary>
		// Token: 0x04002974 RID: 10612
		Visible,
		/// <summary>The code generator produces code for the contents of the object, rather than for the object itself.</summary>
		// Token: 0x04002975 RID: 10613
		Content
	}
}
