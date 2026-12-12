using System;

namespace Telerik.Web.Apoc.Render
{
	/// <summary>
	///     Specifies the output format that Apoc XSL-FO should render to.
	/// </summary>
	/// <remarks>
	///     Currently the only useful format supported is PDF.  The
	///     XML format is intended for informational/debugging purposes
	///     only.
	///     <seealso cref="P:Telerik.Web.Apoc.ApocDriver.Renderer" />
	/// </remarks>
	// Token: 0x020016A1 RID: 5793
	public enum RendererEngine
	{
		/// <summary>
		///     Instructs Apoc to output an XML representation.
		/// </summary>
		/// <remarks>
		///     This format is useful only for informational/debugging purposes.
		/// </remarks>
		// Token: 0x040040B1 RID: 16561
		XML,
		/// <summary>
		///     Instructs Apoc to output PDF.
		/// </summary>
		// Token: 0x040040B2 RID: 16562
		PDF
	}
}
