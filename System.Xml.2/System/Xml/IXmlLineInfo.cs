using System;

namespace System.Xml
{
	/// <summary>Provides an interface to enable a class to return line and position information.</summary>
	// Token: 0x02000071 RID: 113
	[__DynamicallyInvokable]
	public interface IXmlLineInfo
	{
		/// <summary>Gets a value indicating whether the class can return line information.</summary>
		/// <returns>
		///     <see langword="true" /> if <see cref="P:System.Xml.IXmlLineInfo.LineNumber" /> and <see cref="P:System.Xml.IXmlLineInfo.LinePosition" /> can be provided; otherwise, <see langword="false" />.</returns>
		// Token: 0x060003D1 RID: 977
		[__DynamicallyInvokable]
		bool HasLineInfo();

		/// <summary>Gets the current line number.</summary>
		/// <returns>The current line number or 0 if no line information is available (for example, <see cref="M:System.Xml.IXmlLineInfo.HasLineInfo" /> returns <see langword="false" />).</returns>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003D2 RID: 978
		[__DynamicallyInvokable]
		int LineNumber
		{
			[__DynamicallyInvokable]
			get;
		}

		/// <summary>Gets the current line position.</summary>
		/// <returns>The current line position or 0 if no line information is available (for example, <see cref="M:System.Xml.IXmlLineInfo.HasLineInfo" /> returns <see langword="false" />).</returns>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003D3 RID: 979
		[__DynamicallyInvokable]
		int LinePosition
		{
			[__DynamicallyInvokable]
			get;
		}
	}
}
