using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a meeting declination message.
	/// </summary>
	// Token: 0x020001A6 RID: 422
	[ServiceObjectDefinition("DeclineItem", ReturnedByServer = false)]
	public sealed class DeclineMeetingInvitationMessage : CalendarResponseMessage<MeetingResponse>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DeclineMeetingInvitationMessage" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		// Token: 0x0600144D RID: 5197 RVA: 0x000372FD File Offset: 0x000362FD
		internal DeclineMeetingInvitationMessage(Item referenceItem)
			: base(referenceItem)
		{
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x0600144E RID: 5198 RVA: 0x00037306 File Offset: 0x00036306
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}
	}
}
