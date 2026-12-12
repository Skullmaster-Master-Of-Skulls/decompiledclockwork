using System;

namespace NLog.Internal
{
	/// <summary>
	/// Interface implemented by layouts and layout renderers.
	/// </summary>
	// Token: 0x02000092 RID: 146
	internal interface IRenderable
	{
		/// <summary>
		/// Renders the the value of layout or layout renderer in the context of the specified log event.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>String representation of a layout.</returns>
		// Token: 0x060004B2 RID: 1202
		string Render(LogEventInfo logEvent);
	}
}
