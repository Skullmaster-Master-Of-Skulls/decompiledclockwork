using System;
using System.IO;
using System.Xml;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout
{
	/// <summary>
	/// Layout that formats the log events as XML elements.
	/// </summary>
	/// <remarks>
	/// <para>
	/// This is an abstract class that must be subclassed by an implementation 
	/// to conform to a specific schema.
	/// </para>
	/// <para>
	/// Deriving classes must implement the <see cref="M:log4net.Layout.XmlLayoutBase.FormatXml(System.Xml.XmlWriter,log4net.Core.LoggingEvent)" /> method.
	/// </para>
	/// </remarks>
	/// <author>Nicko Cadell</author>
	/// <author>Gert Driesen</author>
	// Token: 0x020000B3 RID: 179
	public abstract class XmlLayoutBase : LayoutSkeleton
	{
		/// <summary>
		/// Protected constructor to support subclasses
		/// </summary>
		/// <remarks>
		/// <para>
		/// Initializes a new instance of the <see cref="T:log4net.Layout.XmlLayoutBase" /> class
		/// with no location info.
		/// </para>
		/// </remarks>
		// Token: 0x06000515 RID: 1301 RVA: 0x0000FFFD File Offset: 0x0000E1FD
		protected XmlLayoutBase()
			: this(false)
		{
			this.IgnoresException = false;
		}

		/// <summary>
		/// Protected constructor to support subclasses
		/// </summary>
		/// <remarks>
		/// <para>
		/// The <paramref name="locationInfo" /> parameter determines whether 
		/// location information will be output by the layout. If 
		/// <paramref name="locationInfo" /> is set to <c>true</c>, then the 
		/// file name and line number of the statement at the origin of the log 
		/// statement will be output. 
		/// </para>
		/// <para>
		/// If you are embedding this layout within an SMTPAppender
		/// then make sure to set the <b>LocationInfo</b> option of that 
		/// appender as well.
		/// </para>
		/// </remarks>
		// Token: 0x06000516 RID: 1302 RVA: 0x0001000D File Offset: 0x0000E20D
		protected XmlLayoutBase(bool locationInfo)
		{
			this.IgnoresException = false;
			this.m_locationInfo = locationInfo;
		}

		/// <summary>
		/// Gets a value indicating whether to include location information in 
		/// the XML events.
		/// </summary>
		/// <value>
		/// <c>true</c> if location information should be included in the XML 
		/// events; otherwise, <c>false</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// If <see cref="P:log4net.Layout.XmlLayoutBase.LocationInfo" /> is set to <c>true</c>, then the file 
		/// name and line number of the statement at the origin of the log 
		/// statement will be output. 
		/// </para>
		/// <para>
		/// If you are embedding this layout within an <c>SMTPAppender</c>
		/// then make sure to set the <b>LocationInfo</b> option of that 
		/// appender as well.
		/// </para>
		/// </remarks>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x0001002E File Offset: 0x0000E22E
		// (set) Token: 0x06000518 RID: 1304 RVA: 0x00010036 File Offset: 0x0000E236
		public bool LocationInfo
		{
			get
			{
				return this.m_locationInfo;
			}
			set
			{
				this.m_locationInfo = value;
			}
		}

		/// <summary>
		/// The string to replace characters that can not be expressed in XML with.
		/// <remarks>
		/// <para>
		/// Not all characters may be expressed in XML. This property contains the
		/// string to replace those that can not with. This defaults to a ?. Set it
		/// to the empty string to simply remove offending characters. For more
		/// details on the allowed character ranges see http://www.w3.org/TR/REC-xml/#charsets
		/// Character replacement will occur in  the log message, the property names 
		/// and the property values.
		/// </para>
		/// </remarks>
		/// </summary>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x0001003F File Offset: 0x0000E23F
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x00010047 File Offset: 0x0000E247
		public string InvalidCharReplacement
		{
			get
			{
				return this.m_invalidCharReplacement;
			}
			set
			{
				this.m_invalidCharReplacement = value;
			}
		}

		/// <summary>
		/// Initialize layout options
		/// </summary>
		/// <remarks>
		/// <para>
		/// This is part of the <see cref="T:log4net.Core.IOptionHandler" /> delayed object
		/// activation scheme. The <see cref="M:log4net.Layout.XmlLayoutBase.ActivateOptions" /> method must 
		/// be called on this object after the configuration properties have
		/// been set. Until <see cref="M:log4net.Layout.XmlLayoutBase.ActivateOptions" /> is called this
		/// object is in an undefined state and must not be used. 
		/// </para>
		/// <para>
		/// If any of the configuration properties are modified then 
		/// <see cref="M:log4net.Layout.XmlLayoutBase.ActivateOptions" /> must be called again.
		/// </para>
		/// </remarks>
		// Token: 0x0600051B RID: 1307 RVA: 0x00010050 File Offset: 0x0000E250
		public override void ActivateOptions()
		{
		}

		/// <summary>
		/// Gets the content type output by this layout. 
		/// </summary>
		/// <value>
		/// As this is the XML layout, the value is always <c>"text/xml"</c>.
		/// </value>
		/// <remarks>
		/// <para>
		/// As this is the XML layout, the value is always <c>"text/xml"</c>.
		/// </para>
		/// </remarks>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x00010052 File Offset: 0x0000E252
		public override string ContentType
		{
			get
			{
				return "text/xml";
			}
		}

		/// <summary>
		/// Produces a formatted string.
		/// </summary>
		/// <param name="loggingEvent">The event being logged.</param>
		/// <param name="writer">The TextWriter to write the formatted event to</param>
		/// <remarks>
		/// <para>
		/// Format the <see cref="T:log4net.Core.LoggingEvent" /> and write it to the <see cref="T:System.IO.TextWriter" />.
		/// </para>
		/// <para>
		/// This method creates an <see cref="T:System.Xml.XmlTextWriter" /> that writes to the
		/// <paramref name="writer" />. The <see cref="T:System.Xml.XmlTextWriter" /> is passed 
		/// to the <see cref="M:log4net.Layout.XmlLayoutBase.FormatXml(System.Xml.XmlWriter,log4net.Core.LoggingEvent)" /> method. Subclasses should override the
		/// <see cref="M:log4net.Layout.XmlLayoutBase.FormatXml(System.Xml.XmlWriter,log4net.Core.LoggingEvent)" /> method rather than this method.
		/// </para>
		/// </remarks>
		// Token: 0x0600051D RID: 1309 RVA: 0x0001005C File Offset: 0x0000E25C
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new ProtectCloseTextWriter(writer));
			xmlTextWriter.Formatting = Formatting.None;
			xmlTextWriter.Namespaces = false;
			this.FormatXml(xmlTextWriter, loggingEvent);
			xmlTextWriter.WriteWhitespace(SystemInfo.NewLine);
			xmlTextWriter.Close();
		}

		/// <summary>
		/// Does the actual writing of the XML.
		/// </summary>
		/// <param name="writer">The writer to use to output the event to.</param>
		/// <param name="loggingEvent">The event to write.</param>
		/// <remarks>
		/// <para>
		/// Subclasses should override this method to format
		/// the <see cref="T:log4net.Core.LoggingEvent" /> as XML.
		/// </para>
		/// </remarks>
		// Token: 0x0600051E RID: 1310
		protected abstract void FormatXml(XmlWriter writer, LoggingEvent loggingEvent);

		/// <summary>
		/// Flag to indicate if location information should be included in
		/// the XML events.
		/// </summary>
		// Token: 0x04000214 RID: 532
		private bool m_locationInfo;

		/// <summary>
		/// The string to replace invalid chars with
		/// </summary>
		// Token: 0x04000215 RID: 533
		private string m_invalidCharReplacement = "?";
	}
}
