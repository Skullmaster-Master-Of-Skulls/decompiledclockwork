using System;

namespace System.Xml.Serialization
{
	/// <summary>Establishes a <see cref="P:System.Xml.Serialization.IXmlTextParser.Normalized" /> property for use by the .NET Framework infrastructure.</summary>
	// Token: 0x02000145 RID: 325
	public interface IXmlTextParser
	{
		/// <summary>Gets or sets whether white space and attribute values are normalized.</summary>
		/// <returns>
		///     <see langword="true" /> if white space attributes values are normalized; otherwise, <see langword="false" />.</returns>
		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x0600171C RID: 5916
		// (set) Token: 0x0600171D RID: 5917
		bool Normalized { get; set; }

		/// <summary>Gets or sets how white space is handled when parsing XML.</summary>
		/// <returns>A member of the <see cref="T:System.Xml.WhitespaceHandling" /> enumeration that describes how whites pace is handled when parsing XML.</returns>
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x0600171E RID: 5918
		// (set) Token: 0x0600171F RID: 5919
		WhitespaceHandling WhitespaceHandling { get; set; }
	}
}
