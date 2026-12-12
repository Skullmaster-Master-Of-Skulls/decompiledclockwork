using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents an attendee to a meeting.
	/// </summary>
	// Token: 0x0200003B RID: 59
	public sealed class Attendee : EmailAddress
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.Attendee" /> class.
		/// </summary>
		// Token: 0x060002B4 RID: 692 RVA: 0x0000B256 File Offset: 0x0000A256
		public Attendee()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.Attendee" /> class.
		/// </summary>
		/// <param name="smtpAddress">The SMTP address used to initialize the Attendee.</param>
		// Token: 0x060002B5 RID: 693 RVA: 0x0000B25E File Offset: 0x0000A25E
		public Attendee(string smtpAddress)
			: base(smtpAddress)
		{
			EwsUtilities.ValidateParam(smtpAddress, "smtpAddress");
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.Attendee" /> class.
		/// </summary>
		/// <param name="name">The name used to initialize the Attendee.</param>
		/// <param name="smtpAddress">The SMTP address used to initialize the Attendee.</param>
		// Token: 0x060002B6 RID: 694 RVA: 0x0000B272 File Offset: 0x0000A272
		public Attendee(string name, string smtpAddress)
			: base(name, smtpAddress)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.Attendee" /> class.
		/// </summary>
		/// <param name="name">The name used to initialize the Attendee.</param>
		/// <param name="smtpAddress">The SMTP address used to initialize the Attendee.</param>
		/// <param name="routingType">The routing type used to initialize the Attendee.</param>
		// Token: 0x060002B7 RID: 695 RVA: 0x0000B27C File Offset: 0x0000A27C
		public Attendee(string name, string smtpAddress, string routingType)
			: base(name, smtpAddress, routingType)
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.Attendee" /> class from an EmailAddress.
		/// </summary>
		/// <param name="mailbox">The mailbox used to initialize the Attendee.</param>
		// Token: 0x060002B8 RID: 696 RVA: 0x0000B287 File Offset: 0x0000A287
		public Attendee(EmailAddress mailbox)
			: base(mailbox)
		{
		}

		/// <summary>
		/// Gets the type of response the attendee gave to the meeting invitation it received.
		/// </summary>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000B290 File Offset: 0x0000A290
		public MeetingResponseType? ResponseType
		{
			get
			{
				return this.responseType;
			}
		}

		/// <summary>
		/// Gets the date and time when the attendee last responded to a meeting invitation or update.
		/// </summary>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000B298 File Offset: 0x0000A298
		public DateTime? LastResponseTime
		{
			get
			{
				return this.lastResponseTime;
			}
		}

		/// <summary>
		/// Tries to read element from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>True if element was read.</returns>
		// Token: 0x060002BB RID: 699 RVA: 0x0000B2A0 File Offset: 0x0000A2A0
		internal override bool TryReadElementFromXml(EwsServiceXmlReader reader)
		{
			string localName;
			if ((localName = reader.LocalName) != null)
			{
				if (localName == "Mailbox")
				{
					this.LoadFromXml(reader, reader.LocalName);
					return true;
				}
				if (localName == "ResponseType")
				{
					this.responseType = new MeetingResponseType?(reader.ReadElementValue<MeetingResponseType>());
					return true;
				}
				if (localName == "LastResponseTime")
				{
					this.lastResponseTime = reader.ReadElementValueAsDateTime();
					return true;
				}
			}
			return base.TryReadElementFromXml(reader);
		}

		/// <summary>
		/// Writes the elements to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x060002BC RID: 700 RVA: 0x0000B317 File Offset: 0x0000A317
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(base.Namespace, "Mailbox");
			base.WriteElementsToXml(writer);
			writer.WriteEndElement();
		}

		// Token: 0x04000133 RID: 307
		private MeetingResponseType? responseType;

		// Token: 0x04000134 RID: 308
		private DateTime? lastResponseTime;
	}
}
