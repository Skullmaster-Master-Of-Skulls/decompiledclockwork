using System;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Defines actions which have been performed by the Reporting-MTA
	/// as a result of its attempt to deliver the message to the recipient.
	/// </summary>
	/// <remarks>
	/// Reporting MTA is the one which is reporting the results
	/// of delivery attempts described in this DSN. See <see cref="P:MailBee.BounceMail.DsnAttachment.ReportingMtaType" /> topic for details.
	/// </remarks>
	// Token: 0x0200007B RID: 123
	public enum DsnAction
	{
		/// <summary>
		/// The message could not be delivered to the recipient.
		/// </summary>
		// Token: 0x040001C1 RID: 449
		Failed,
		/// <summary>
		/// The Reporting MTA has so far been unable to deliver or relay the message,
		/// but it will continue attempting to do that.
		/// </summary>
		// Token: 0x040001C2 RID: 450
		Delayed,
		/// <summary>
		/// The message was successfully delivered to the recipient.
		/// </summary>
		// Token: 0x040001C3 RID: 451
		Delivered,
		/// <summary>
		/// The message has been relayed or gatewayed.
		/// </summary>
		// Token: 0x040001C4 RID: 452
		Relayed,
		/// <summary>
		/// The recipient list has been expanded.
		/// </summary>
		// Token: 0x040001C5 RID: 453
		Expanded,
		/// <summary>
		/// An unknown DSN action has occured.
		/// </summary>
		// Token: 0x040001C6 RID: 454
		Unknown
	}
}
