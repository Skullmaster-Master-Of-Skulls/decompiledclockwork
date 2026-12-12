using System;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Defines the general types of delivery statuses in delivery notification messages.
	/// <seealso cref="P:MailBee.BounceMail.RecipientStatus.Common" />
	/// <seealso cref="P:MailBee.BounceMail.RecipientStatus.IsBounced" />
	/// <seealso cref="P:MailBee.BounceMail.DsnRecipient.Action" />
	/// </summary>
	/// <remarks>
	/// <para>Since a delivery status notification (DSN) message may contain delivery reports for multiple recipients
	/// of the original e-mail message, the delivery status might be available for each recipient separately.</para>
	/// <para>To determine if an e-mail is a bounce (non-delivery report) for the given recipient, use <see cref="P:MailBee.BounceMail.RecipientStatus.Common" /> or
	/// <see cref="P:MailBee.BounceMail.RecipientStatus.IsBounced" /> properties if you have <see cref="T:MailBee.BounceMail.RecipientStatus" /> object for that recipient.</para>
	/// <para><see cref="M:MailBee.BounceMail.DeliveryStatusParser.Process(MailBee.Mime.MailMessage)" /> method returns the collection of <see cref="T:MailBee.BounceMail.RecipientStatus" /> objects
	/// in <see cref="P:MailBee.BounceMail.Result.Recipients" /> property. This collection contains delivery statuses for all recipients in the DSN message.
	/// To get the e-mail address of the particular recipient, use <see cref="P:MailBee.BounceMail.RecipientStatus.EmailAddress" />
	/// property of the <see cref="T:MailBee.BounceMail.RecipientStatus" /> object. For autoreply messages, it can be not available and you'll need to use <see cref="P:MailBee.Mime.MailMessage.From" /> property.</para>
	/// <para>If, for some reason, you are using <see cref="T:MailBee.BounceMail.DsnRecipient" /> class instead of <see cref="T:MailBee.BounceMail.RecipientStatus" />, you can use
	/// <see cref="P:MailBee.BounceMail.DsnRecipient.Action" /> property to learn the delivery status. <see cref="P:MailBee.BounceMail.DsnRecipient.Action" /> property uses values of
	/// <see cref="T:MailBee.BounceMail.DsnAction" /> type which provides DSN statuses exactly as they are specified in the DSN attachment of the DSN message.
	/// <see cref="P:MailBee.BounceMail.DsnRecipient.Action" /> property value won't be available in the case if the DSN message does not have a DSN attachment
	/// (see <see cref="T:MailBee.BounceMail.DsnAttachment" /> topic for details). <see cref="P:MailBee.BounceMail.RecipientStatus.Common" /> property is more general. If
	/// <see cref="P:MailBee.BounceMail.DsnRecipient.Action" /> is available, MailBee initializes <see cref="P:MailBee.BounceMail.RecipientStatus.Common" /> from it. If the message does not
	/// have a DSN attachment (and <see cref="P:MailBee.BounceMail.DsnRecipient.Action" /> is not available), MailBee extracts this information from the message body.
	/// </para>
	/// </remarks>
	// Token: 0x0200007E RID: 126
	public enum CommonType
	{
		/// <summary>
		/// The message was not delivered to the recipient.
		/// </summary>
		// Token: 0x040001D6 RID: 470
		Undeliverable,
		/// <summary>
		/// The message was blocked by the client side.
		/// </summary>
		// Token: 0x040001D7 RID: 471
		Blocked,
		/// <summary>
		/// An informational notification was issued to the sender.
		/// </summary>
		// Token: 0x040001D8 RID: 472
		Information,
		/// <summary>
		/// Mail transfer software issued a warning while delivering the message.
		/// </summary>
		// Token: 0x040001D9 RID: 473
		Warning,
		/// <summary>
		/// The receipt generated after delivering the message.
		/// </summary>
		// Token: 0x040001DA RID: 474
		Receipt,
		/// <summary>
		/// You can find the type of the delivery notification message using
		/// <see cref="P:MailBee.BounceMail.RecipientStatus.UserDefined">ResultItem.UserDefined</see> property.
		/// </summary>
		// Token: 0x040001DB RID: 475
		UserDefined,
		/// <summary>
		/// An unknown notification message.
		/// </summary>
		// Token: 0x040001DC RID: 476
		Unknown
	}
}
