using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a meeting cancellation message.
	/// </summary>
	// Token: 0x020001A5 RID: 421
	[ServiceObjectDefinition("CancelCalendarItem", ReturnedByServer = false)]
	public sealed class CancelMeetingMessage : CalendarResponseMessageBase<MeetingCancellation>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.CancelMeetingMessage" /> class.
		/// </summary>
		/// <param name="referenceItem">The reference item.</param>
		// Token: 0x06001448 RID: 5192 RVA: 0x000372C0 File Offset: 0x000362C0
		internal CancelMeetingMessage(Item referenceItem)
			: base(referenceItem)
		{
		}

		/// <summary>
		/// Gets the minimum required server version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this service object type is supported.</returns>
		// Token: 0x06001449 RID: 5193 RVA: 0x000372C9 File Offset: 0x000362C9
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2007_SP1;
		}

		/// <summary>
		/// Internal method to return the schema associated with this type of object.
		/// </summary>
		/// <returns>The schema associated with this type of object.</returns>
		// Token: 0x0600144A RID: 5194 RVA: 0x000372CC File Offset: 0x000362CC
		internal override ServiceObjectSchema GetSchema()
		{
			return CancelMeetingMessageSchema.Instance;
		}

		/// <summary>
		/// Gets or sets the body of the response.
		/// </summary>
		// Token: 0x170004EB RID: 1259
		// (get) Token: 0x0600144B RID: 5195 RVA: 0x000372D3 File Offset: 0x000362D3
		// (set) Token: 0x0600144C RID: 5196 RVA: 0x000372EA File Offset: 0x000362EA
		public MessageBody Body
		{
			get
			{
				return (MessageBody)base.PropertyBag[CancelMeetingMessageSchema.Body];
			}
			set
			{
				base.PropertyBag[CancelMeetingMessageSchema.Body] = value;
			}
		}
	}
}
