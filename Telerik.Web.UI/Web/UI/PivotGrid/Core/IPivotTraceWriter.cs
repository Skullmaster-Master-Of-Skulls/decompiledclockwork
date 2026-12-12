using System;

namespace Telerik.Web.UI.PivotGrid.Core
{
	/// <summary>
	/// Represents a trace writer for RadPivotGrid-related information.
	/// </summary>
	// Token: 0x02000CA0 RID: 3232
	public interface IPivotTraceWriter
	{
		/// <summary>
		/// Writes a trace text.
		/// </summary>
		/// <param name="text">The text.</param>
		// Token: 0x0600796A RID: 31082
		void WriteLine(string text);
	}
}
