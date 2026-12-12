using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	/// <summary>
	/// Extend this abstract class to create your own log layout format.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is the base implementation of the <see cref="T:log4net.Layout.ILayout" />
	/// interface. Most layout objects should extend this class.
	/// </para>
	/// </remarks>
	/// <remarks>
	/// <note type="inheritinfo">
	/// <para>
	/// Subclasses must implement the <see cref="M:Format(TextWriter,LoggingEvent)" />
	/// method.
	/// </para>
	/// <para>
	/// Subclasses should set the <see cref="P:log4net.Layout.LayoutSkeleton.IgnoresException" /> in their default
	/// constructor.
	/// </para>
	/// </note>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000A7 RID: 167
	public abstract class LayoutSkeleton : ILayout, IOptionHandler
	{
		/// <summary>
		/// Activate component options
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Layout.LayoutSkeleton.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Layout.LayoutSkeleton.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Layout.LayoutSkeleton.ActivateOptions" /> must be called again.
		/// </para>
		/// <para>
		/// This method must be implemented by the subclass.
		/// </para>
		/// </remarks>
		// Token: 0x060004E5 RID: 1253
		public abstract void ActivateOptions();

		/// <summary>
		/// Implement this method to create your own layout format.
		/// </summary>
		/// <param name="writer">The TextWriter to write the formatted event to</param>
		/// <param name="loggingEvent">The event to format</param>
		/// <remarks>
		/// <para>
		/// This method is called by an appender to format
		/// the <paramref name="loggingEvent" /> as text.
		/// </para>
		/// </remarks>
		// Token: 0x060004E6 RID: 1254
		public abstract void Format(TextWriter writer, LoggingEvent loggingEvent);

		/// <summary>
		/// Convenience method for easily formatting the logging event into a string variable.
		/// </summary>
		/// <param name="loggingEvent"></param>
		/// <remarks>
		/// Creates a new StringWriter instance to store the formatted logging event.
		/// </remarks>
		// Token: 0x060004E7 RID: 1255 RVA: 0x0000F638 File Offset: 0x0000D838
		public string Format(LoggingEvent loggingEvent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.Format(stringWriter, loggingEvent);
			return stringWriter.ToString();
		}

		/// <summary>
		/// The content type output by this layout. 
		/// </summary>
		/// <value>The content type is <c>"text/plain"</c></value>
		/// <remarks>
		/// <para>
		/// The content type output by this layout.
		/// </para>
		/// <para>
		/// This base class uses the value <c>"text/plain"</c>.
		/// To change this value a subclass must override this
		/// property.
		/// </para>
		/// </remarks>
		// Token: 0x17000110 RID: 272
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x0000F65E File Offset: 0x0000D85E
		public virtual string ContentType
		{
			get
			{
				return "text/plain";
			}
		}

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
		// Token: 0x17000111 RID: 273
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0000F665 File Offset: 0x0000D865
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0000F66D File Offset: 0x0000D86D
		public virtual string Header
		{
			get
			{
				return this.m_header;
			}
			set
			{
				this.m_header = value;
			}
		}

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
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0000F676 File Offset: 0x0000D876
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x0000F67E File Offset: 0x0000D87E
		public virtual string Footer
		{
			get
			{
				return this.m_footer;
			}
			set
			{
				this.m_footer = value;
			}
		}

		/// <summary>
		/// Flag indicating if this layout handles exceptions
		/// </summary>
		/// <value><c>false</c> if this layout handles exceptions</value>
		/// <remarks>
		/// <para>
		/// If this layout handles the exception object contained within
		/// <see cref="T:log4net.Core.LoggingEvent" />, then the layout should return
		/// <c>false</c>. Otherwise, if the layout ignores the exception
		/// object, then the layout should return <c>true</c>.
		/// </para>
		/// <para>
		/// Set this value to override a this default setting. The default
		/// value is <c>true</c>, this layout does not handle the exception.
		/// </para>
		/// </remarks>
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x0000F687 File Offset: 0x0000D887
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x0000F68F File Offset: 0x0000D88F
		public virtual bool IgnoresException
		{
			get
			{
				return this.m_ignoresException;
			}
			set
			{
				this.m_ignoresException = value;
			}
		}

		/// <summary>
		/// The header text
		/// </summary>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Layout.LayoutSkeleton.Header" /> for more information.
		/// </para>
		/// </remarks>
		// Token: 0x04000207 RID: 519
		private string m_header;

		/// <summary>
		/// The footer text
		/// </summary>
		/// <remarks>
		/// <para>
		/// See <see cref="P:log4net.Layout.LayoutSkeleton.Footer" /> for more information.
		/// </para>
		/// </remarks>
		// Token: 0x04000208 RID: 520
		private string m_footer;

		/// <summary>
		/// Flag indicating if this layout handles exceptions
		/// </summary>
		/// <remarks>
		/// <para>
		/// <c>false</c> if this layout handles exceptions
		/// </para>
		/// </remarks>
		// Token: 0x04000209 RID: 521
		private bool m_ignoresException = true;
	}
}
