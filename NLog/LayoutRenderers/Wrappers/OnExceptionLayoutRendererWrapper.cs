using System;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Only outputs the inner layout when exception has been defined for log message.
	/// </summary>
	// Token: 0x02000100 RID: 256
	[LayoutRenderer("onexception")]
	[ThreadAgnostic]
	public sealed class OnExceptionLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Transforms the output of another layout.
		/// </summary>
		/// <param name="text">Output to be transform.</param>
		/// <returns>Transformed text.</returns>
		// Token: 0x0600072E RID: 1838 RVA: 0x0000FFF7 File Offset: 0x0000E1F7
		protected override string Transform(string text)
		{
			return text;
		}

		/// <summary>
		/// Renders the inner layout contents.
		/// </summary>
		/// <param name="logEvent">The log event.</param>
		/// <returns>
		/// Contents of inner layout.
		/// </returns>
		// Token: 0x0600072F RID: 1839 RVA: 0x0000FFFA File Offset: 0x0000E1FA
		protected override string RenderInner(LogEventInfo logEvent)
		{
			if (logEvent.Exception != null)
			{
				return base.RenderInner(logEvent);
			}
			return string.Empty;
		}
	}
}
