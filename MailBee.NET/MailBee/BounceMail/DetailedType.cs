using System;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Defines the extended types of delivery notification messages.
	/// <seealso cref="T:MailBee.BounceMail.CommonType" />
	/// <seealso cref="T:MailBee.BounceMail.DsnAction" />
	/// </summary>
	/// <remarks>This is more detailed version of <see cref="T:MailBee.BounceMail.CommonType" />. To obtain the extended status of
	/// the delivery to certain recipient, use <see cref="P:MailBee.BounceMail.RecipientStatus.Detailed" /> property of <see cref="T:MailBee.BounceMail.RecipientStatus" />
	/// object which corresponds to the given recipient. See <see cref="T:MailBee.BounceMail.CommonType" /> topic for more information
	/// on how to obtain <see cref="T:MailBee.BounceMail.RecipientStatus" /> object for the given recipient.</remarks>
	// Token: 0x0200007F RID: 127
	public enum DetailedType
	{
		/// <summary>
		/// Hard bounce. The message could not be delivered to the recipient and it's not worth trying to resend it later.
		/// </summary>
		// Token: 0x040001DE RID: 478
		Hard,
		/// <summary>
		/// Soft bounce. The message was not delivered to the recipient this time, but you can retry to deliver it later.
		/// </summary>
		// Token: 0x040001DF RID: 479
		Soft,
		/// <summary>
		/// The message is treated as spam.
		/// </summary>
		// Token: 0x040001E0 RID: 480
		Spam,
		/// <summary>
		/// The message contains a virus.
		/// </summary>
		// Token: 0x040001E1 RID: 481
		Virus,
		/// <summary>
		/// A challenge response was issued to check whether the original message was sent by a human rather than by a spam robot.
		/// You should follow the instructions in the bounce message to confirm delivery of the original message.
		/// </summary>
		// Token: 0x040001E2 RID: 482
		ChallengeResponse,
		/// <summary>
		/// The message was blocked for undefined reason.
		/// </summary>
		// Token: 0x040001E3 RID: 483
		OtherBlocked,
		/// <summary>
		/// This notification contains auto-reply to the original message.
		/// </summary>
		// Token: 0x040001E4 RID: 484
		AutoReply,
		/// <summary>
		/// The recepient address was changed. Please update your address book.
		/// </summary>
		// Token: 0x040001E5 RID: 485
		AddressChanged,
		/// <summary>
		/// The message was modified.
		/// </summary>
		// Token: 0x040001E6 RID: 486
		Modified,
		/// <summary>
		/// The message was forwarded.
		/// </summary>
		// Token: 0x040001E7 RID: 487
		Forwarded,
		/// <summary>
		/// The notification on subscription event.
		/// </summary>
		// Token: 0x040001E8 RID: 488
		Subscribe,
		/// <summary>
		/// The notification on unsubscription event.
		/// </summary>
		// Token: 0x040001E9 RID: 489
		Unsubscribe,
		/// <summary>
		/// The message is still not delivered to the recipient but you should not yet attempt to resend it because
		/// the mail server will retry to resend it later.
		/// </summary>
		// Token: 0x040001EA RID: 490
		Temporary,
		/// <summary>
		/// The message was successfully delivered to the recepient.
		/// </summary>
		// Token: 0x040001EB RID: 491
		Delivered,
		/// <summary>
		/// The message was read by the recepient.
		/// </summary>
		// Token: 0x040001EC RID: 492
		Read,
		/// <summary>
		/// You can find the type of the delivery notification message using
		/// <see cref="P:MailBee.BounceMail.RecipientStatus.UserDefined">ResultItem.UserDefined</see> property.
		/// </summary>
		// Token: 0x040001ED RID: 493
		UserDefined,
		/// <summary>
		/// An unknown notification message.
		/// </summary>
		// Token: 0x040001EE RID: 494
		Unknown
	}
}
