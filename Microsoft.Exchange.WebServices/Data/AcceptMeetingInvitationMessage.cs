using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a meeting acceptance message.
	/// </summary>
	// Token: 0x020001A4 RID: 420
	public sealed class AcceptMeetingInvitationMessage : CalendarResponseMessage<MeetingResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AcceptMeetingInvitationMessage" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		/// <param name="tentative">if set to <c>true</c> accept invitation tentatively.</param>
		// Token: 0x06001444 RID: 5188 RVA: 0x00037290 File Offset: 0x00036290
		internal AcceptMeetingInvitationMessage(Item referenceItem, bool tentative)
			: base(referenceItem)
		{
			this.tentative = tentative;
		}

		/// <summary>
		/// This methods lets subclasses of ServiceObject override the default mechanism
		/// by which the XML element name associated with their type is retrieved.
		/// </summary>
		/// <returns>
		/// The XML element name associated with this type.
		/// If this method returns null or empty, the XML element name associated with this
		/// type is determined by the EwsObjectDefinition attribute that decorates the type,
		/// if present.
		/// </returns>
		/// <remarks>
		/// Item and folder classes that can be returned by EWS MUST rely on the EwsObjectDefinition
		/// attribute for XML element name determination.
		/// </remarks>
		// Token: 0x06001445 RID: 5189 RVA: 0x000372A0 File Offset: 0x000362A0
		internal override string GetXmlElementNameOverride()
		{
			if (this.tentative)
			{
				return "TentativelyAcceptItem";
			}
			return "AcceptItem";
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x06001446 RID: 5190 RVA: 0x000372B5 File Offset: 0x000362B5
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Gets a value indicating whether the associated meeting is tentatively accepted.
		/// </summary>
		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x000372B8 File Offset: 0x000362B8
		public bool Tentative
		{
			get
			{
				return this.tentative;
			}
		}

		// Token: 0x04000A0B RID: 2571
		private bool tentative;
	}
}
