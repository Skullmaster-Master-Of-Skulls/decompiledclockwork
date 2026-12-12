using System;

namespace System.Xml
{
	/// <summary>Specifies the options for processing DTDs. The <see cref="T:System.Xml.DtdProcessing" /> enumeration is used by the <see cref="T:System.Xml.XmlReaderSettings" /> class.</summary>
	// Token: 0x0200009E RID: 158
	[__DynamicallyInvokable]
	public enum DtdProcessing
	{
		/// <summary>Specifies that when a DTD is encountered, an <see cref="T:System.Xml.XmlException" /> is thrown with a message that states that DTDs are prohibited. This is the default behavior.</summary>
		// Token: 0x04000258 RID: 600
		[__DynamicallyInvokable]
		Prohibit,
		/// <summary>Causes the DOCTYPE element to be ignored. No DTD processing occurs. </summary>
		// Token: 0x04000259 RID: 601
		[__DynamicallyInvokable]
		Ignore,
		/// <summary>Used for parsing DTDs.</summary>
		// Token: 0x0400025A RID: 602
		Parse
	}
}
