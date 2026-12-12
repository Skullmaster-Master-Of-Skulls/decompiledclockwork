using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	/// <summary>
	/// Adapts any <see cref="T:log4net.Layout.ILayout" /> to a <see cref="T:log4net.Layout.IRawLayout" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Where an <see cref="T:log4net.Layout.IRawLayout" /> is required this adapter
	/// allows a <see cref="T:log4net.Layout.ILayout" /> to be specified.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000AC RID: 172
	public class Layout2RawLayoutAdapter : IRawLayout
	{
		/// <summary>
		/// Construct a new adapter
		/// </summary>
		/// <param name="layout">the layout to adapt</param>
		/// <remarks>
		/// <para>
		/// Create the adapter for the specified <paramref name="layout" />.
		/// </para>
		/// </remarks>
		// Token: 0x06000503 RID: 1283 RVA: 0x0000FEDC File Offset: 0x0000E0DC
		public Layout2RawLayoutAdapter(ILayout layout)
		{
			this.m_layout = layout;
		}

		/// <summary>
		/// Format the logging event as an object.
		/// </summary>
		/// <param name="loggingEvent">The event to format</param>
		/// <returns>returns the formatted event</returns>
		/// <remarks>
		/// <para>
		/// Format the logging event as an object.
		/// </para>
		/// <para>
		/// Uses the <see cref="T:log4net.Layout.ILayout" /> object supplied to 
		/// the constructor to perform the formatting.
		/// </para>
		/// </remarks>
		// Token: 0x06000504 RID: 1284 RVA: 0x0000FEEC File Offset: 0x0000E0EC
		public virtual object Format(LoggingEvent loggingEvent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.m_layout.Format(stringWriter, loggingEvent);
			return stringWriter.ToString();
		}

		/// <summary>
		/// The layout to adapt
		/// </summary>
		// Token: 0x04000212 RID: 530
		private ILayout m_layout;
	}
}
