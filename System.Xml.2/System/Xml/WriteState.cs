using System;

namespace System.Xml
{
	/// <summary>Specifies the state of the <see cref="T:System.Xml.XmlWriter" />.</summary>
	// Token: 0x020000E4 RID: 228
	[__DynamicallyInvokable]
	public enum WriteState
	{
		/// <summary>Indicates that a Write method has not yet been called.</summary>
		// Token: 0x04000442 RID: 1090
		[__DynamicallyInvokable]
		Start,
		/// <summary>Indicates that the prolog is being written.</summary>
		// Token: 0x04000443 RID: 1091
		[__DynamicallyInvokable]
		Prolog,
		/// <summary>Indicates that an element start tag is being written.</summary>
		// Token: 0x04000444 RID: 1092
		[__DynamicallyInvokable]
		Element,
		/// <summary>Indicates that an attribute value is being written.</summary>
		// Token: 0x04000445 RID: 1093
		[__DynamicallyInvokable]
		Attribute,
		/// <summary>Indicates that element content is being written.</summary>
		// Token: 0x04000446 RID: 1094
		[__DynamicallyInvokable]
		Content,
		/// <summary>Indicates that the <see cref="M:System.Xml.XmlWriter.Close" /> method has been called.</summary>
		// Token: 0x04000447 RID: 1095
		[__DynamicallyInvokable]
		Closed,
		/// <summary>An exception has been thrown, which has left the <see cref="T:System.Xml.XmlWriter" /> in an invalid state. You can call the <see cref="M:System.Xml.XmlWriter.Close" /> method to put the <see cref="T:System.Xml.XmlWriter" /> in the <see cref="F:System.Xml.WriteState.Closed" /> state. Any other <see cref="T:System.Xml.XmlWriter" /> method calls results in an <see cref="T:System.InvalidOperationException" />.</summary>
		// Token: 0x04000448 RID: 1096
		[__DynamicallyInvokable]
		Error
	}
}
