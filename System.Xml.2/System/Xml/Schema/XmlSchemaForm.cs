using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Indicates if attributes or elements need to be qualified with a namespace prefix.</summary>
	// Token: 0x02000295 RID: 661
	[__DynamicallyInvokable]
	public enum XmlSchemaForm
	{
		/// <summary>Element and attribute form is not specified in the schema.</summary>
		// Token: 0x040010FC RID: 4348
		[XmlIgnore]
		[__DynamicallyInvokable]
		None,
		/// <summary>Elements and attributes must be qualified with a namespace prefix.</summary>
		// Token: 0x040010FD RID: 4349
		[XmlEnum("qualified")]
		[__DynamicallyInvokable]
		Qualified,
		/// <summary>Elements and attributes are not required to be qualified with a namespace prefix.</summary>
		// Token: 0x040010FE RID: 4350
		[XmlEnum("unqualified")]
		[__DynamicallyInvokable]
		Unqualified
	}
}
