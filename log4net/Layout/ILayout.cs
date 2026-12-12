using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	/// <summary>
	/// Interface implemented by layout objects
	/// </summary>
	/// <remarks>
	/// <para>
	/// An <see cref="T:log4net.Layout.ILayout" /> object is used to format a <see cref="T:log4net.Core.LoggingEvent" />
	/// as text. The <see cref="M:Format(TextWriter,LoggingEvent)" /> method is called by an
	/// appender to transform the <see cref="T:log4net.Core.LoggingEvent" /> into a string.
	/// </para>
	/// <para>
	/// The layout can also supply <see cref="P:log4net.Layout.ILayout.Header" /> and <see cref="P:log4net.Layout.ILayout.Footer" />
	/// text that is appender before any events and after all the events respectively.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000A6 RID: 166
	public interface ILayout
	{
		/// <summary>
		/// Implement this method to create your own layout format.
		/// </summary>
		/// <param name="writer">The TextWriter to write the formatted event to</param>
		/// <param name="loggingEvent">The event to format</param>
		/// <remarks>
		/// <para>
		/// This method is called by an appender to format
		/// the <paramref name="loggingEvent" /> as text and output to a writer.
		/// </para>
		/// <para>
		/// If the caller does not have a <see cref="T:System.IO.TextWriter" /> and prefers the
		/// event to be formatted as a <see cref="T:System.String" /> then the following
		/// code can be used to format the event into a <see cref="T:System.IO.StringWriter" />.
		/// </para>
		/// <code lang="C#">
		/// StringWriter writer = new StringWriter();
		/// Layout.Format(writer, loggingEvent);
		/// string formattedEvent = writer.ToString();
		/// </code>
		/// </remarks>
		// Token: 0x060004DF RID: 1247
		void Format(TextWriter writer, LoggingEvent loggingEvent);

		/// <summary>
		/// The content type output by this layout. 
		/// </summary>
		/// <value>The content type</value>
		/// <remarks>
		/// <para>
		/// The content type output by this layout.
		/// </para>
		/// <para>
		/// This is a MIME type e.g. <c>"text/plain"</c>.
		/// </para>
		/// </remarks>
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004E0 RID: 1248
		string ContentType { get; }

		/// <summary>
		/// The header for the layout format.
		/// </summary>
		/// <value>the layout header</value>
		/// <remarks>
		/// <para>
		/// The Header text will be appended before any logging events
		/// are formatted and appended.
		/// </para>
		/// </remarks>
		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004E1 RID: 1249
		string Header { get; }

		/// <summary>
		/// The footer for the layout format.
		/// </summary>
		/// <value>the layout footer</value>
		/// <remarks>
		/// <para>
		/// The Footer text will be appended after all the logging events
		/// have been formatted and appended.
		/// </para>
		/// </remarks>
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004E2 RID: 1250
		string Footer { get; }

		/// <summary>
		/// Flag indicating if this layout handle exceptions
		/// </summary>
		/// <value><c>false</c> if this layout handles exceptions</value>
		/// <remarks>
		/// <para>
		/// If this layout handles the exception object contained within
		/// <see cref="T:log4net.Core.LoggingEvent" />, then the layout should return
		/// <c>false</c>. Otherwise, if the layout ignores the exception
		/// object, then the layout should return <c>true</c>.
		/// </para>
		/// </remarks>
		// Token: 0x1700010F RID: 271
		// (get) Token: 0x060004E3 RID: 1251
		bool IgnoresException { get; }
	}
}
