using System;

namespace System.Xml
{
	/// <summary>Specifies the state of the reader.</summary>
	// Token: 0x020000BD RID: 189
	[__DynamicallyInvokable]
	public enum ReadState
	{
		/// <summary>The <see langword="Read" /> method has not been called.</summary>
		// Token: 0x040002BE RID: 702
		[__DynamicallyInvokable]
		Initial,
		/// <summary>The <see langword="Read" /> method has been called. Additional methods may be called on the reader.</summary>
		// Token: 0x040002BF RID: 703
		[__DynamicallyInvokable]
		Interactive,
		/// <summary>An error occurred that prevents the read operation from continuing.</summary>
		// Token: 0x040002C0 RID: 704
		[__DynamicallyInvokable]
		Error,
		/// <summary>The end of the file has been reached successfully.</summary>
		// Token: 0x040002C1 RID: 705
		[__DynamicallyInvokable]
		EndOfFile,
		/// <summary>The <see cref="M:System.Xml.XmlReader.Close" /> method has been called.</summary>
		// Token: 0x040002C2 RID: 706
		[__DynamicallyInvokable]
		Closed
	}
}
