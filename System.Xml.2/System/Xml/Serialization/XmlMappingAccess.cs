using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies whether a mapping is read, write, or both.</summary>
	// Token: 0x02000197 RID: 407
	[Flags]
	[__DynamicallyInvokable]
	public enum XmlMappingAccess
	{
		/// <summary>Both read and write methods are generated.</summary>
		// Token: 0x04000BF7 RID: 3063
		[__DynamicallyInvokable]
		None = 0,
		/// <summary>Read methods are generated.</summary>
		// Token: 0x04000BF8 RID: 3064
		[__DynamicallyInvokable]
		Read = 1,
		/// <summary>Write methods are generated.</summary>
		// Token: 0x04000BF9 RID: 3065
		[__DynamicallyInvokable]
		Write = 2
	}
}
