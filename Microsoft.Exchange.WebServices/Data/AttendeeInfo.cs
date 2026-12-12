using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents information about an attendee for which to request availability information.
	/// </summary>
	// Token: 0x020002A8 RID: 680
	public sealed class AttendeeInfo : ISelfValidate
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AttendeeInfo" /> class.
		/// </summary>
		// Token: 0x06001824 RID: 6180 RVA: 0x00041FE6 File Offset: 0x00040FE6
		public AttendeeInfo()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AttendeeInfo" /> class.
		/// </summary>
		/// <param name="smtpAddress">The SMTP address of the attendee.</param>
		/// <param name="attendeeType">The yype of the attendee.</param>
		/// <param name="excludeConflicts">Indicates whether times when this attendee is not available should be returned.</param>
		// Token: 0x06001825 RID: 6181 RVA: 0x00041FF5 File Offset: 0x00040FF5
		public AttendeeInfo(string smtpAddress, MeetingAttendeeType attendeeType, bool excludeConflicts)
			: this()
		{
			this.smtpAddress = smtpAddress;
			this.attendeeType = attendeeType;
			this.excludeConflicts = excludeConflicts;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AttendeeInfo" /> class.
		/// </summary>
		/// <param name="smtpAddress">The SMTP address of the attendee.</param>
		// Token: 0x06001826 RID: 6182 RVA: 0x00042012 File Offset: 0x00041012
		public AttendeeInfo(string smtpAddress)
			: this(smtpAddress, MeetingAttendeeType.Required, false)
		{
			this.smtpAddress = smtpAddress;
		}

		/// <summary>
		/// Defines an implicit conversion between a string representing an SMTP address and AttendeeInfo.
		/// </summary>
		/// <param name="smtpAddress">The SMTP address to convert to AttendeeInfo.</param>
		/// <returns>An AttendeeInfo initialized with the specified SMTP address.</returns>
		// Token: 0x06001827 RID: 6183 RVA: 0x00042024 File Offset: 0x00041024
		public static implicit operator AttendeeInfo(string smtpAddress)
		{
			return new AttendeeInfo(smtpAddress);
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001828 RID: 6184 RVA: 0x0004202C File Offset: 0x0004102C
		internal void WriteToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteStartElement(XmlNamespace.Types, "MailboxData");
			writer.WriteStartElement(XmlNamespace.Types, "Email");
			writer.WriteElementValue(XmlNamespace.Types, "Address", this.SmtpAddress);
			writer.WriteEndElement();
			writer.WriteElementValue(XmlNamespace.Types, "AttendeeType", this.attendeeType);
			writer.WriteElementValue(XmlNamespace.Types, "ExcludeConflicts", this.excludeConflicts);
			writer.WriteEndElement();
		}

		/// <summary>
		/// Gets or sets the SMTP address of this attendee.
		/// </summary>
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x06001829 RID: 6185 RVA: 0x0004209D File Offset: 0x0004109D
		// (set) Token: 0x0600182A RID: 6186 RVA: 0x000420A5 File Offset: 0x000410A5
		public string SmtpAddress
		{
			get
			{
				return this.smtpAddress;
			}
			set
			{
				this.smtpAddress = value;
			}
		}

		/// <summary>
		/// Gets or sets the type of this attendee.
		/// </summary>
		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x0600182B RID: 6187 RVA: 0x000420AE File Offset: 0x000410AE
		// (set) Token: 0x0600182C RID: 6188 RVA: 0x000420B6 File Offset: 0x000410B6
		public MeetingAttendeeType AttendeeType
		{
			get
			{
				return this.attendeeType;
			}
			set
			{
				this.attendeeType = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether times when this attendee is not available should be returned.
		/// </summary>
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x0600182D RID: 6189 RVA: 0x000420BF File Offset: 0x000410BF
		// (set) Token: 0x0600182E RID: 6190 RVA: 0x000420C7 File Offset: 0x000410C7
		public bool ExcludeConflicts
		{
			get
			{
				return this.excludeConflicts;
			}
			set
			{
				this.excludeConflicts = value;
			}
		}

		/// <summary>
		/// Validates this instance.
		/// </summary>
		// Token: 0x0600182F RID: 6191 RVA: 0x000420D0 File Offset: 0x000410D0
		void ISelfValidate.Validate()
		{
			EwsUtilities.ValidateParam(this.smtpAddress, "SmtpAddress");
		}

		// Token: 0x040013A4 RID: 5028
		private string smtpAddress;

		// Token: 0x040013A5 RID: 5029
		private MeetingAttendeeType attendeeType = MeetingAttendeeType.Required;

		// Token: 0x040013A6 RID: 5030
		private bool excludeConflicts;
	}
}
