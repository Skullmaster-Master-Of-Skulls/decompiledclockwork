using System;
using System.Text;
using System.Threading;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The name of the current thread.
	/// </summary>
	// Token: 0x020000F4 RID: 244
	[LayoutRenderer("threadname")]
	public class ThreadNameLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Renders the current thread name and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060006F4 RID: 1780 RVA: 0x0000F907 File Offset: 0x0000DB07
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(Thread.CurrentThread.Name);
		}
	}
}
