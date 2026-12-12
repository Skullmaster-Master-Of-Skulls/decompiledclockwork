using System;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Defines from which parts of the DSN message MailBee should load <see cref="T:MailBee.BounceMail.RecipientStatus" /> object.
	/// <seealso cref="P:MailBee.BounceMail.RecipientStatus.Source" />
	/// </summary>
	/// <remarks>
	/// <para>Because DSN messages may contain duplicated information in different formats, you can tell MailBee
	/// the exact order of obtaining such information. Usually, more detailed and precise data is contained in DSN attachment
	/// while text description is less formal and less reliable.</para>
	/// <para>You can set this mode using <see cref="P:MailBee.BounceMail.RecipientStatus.Source" /> property.</para>
	/// </remarks>
	// Token: 0x02000080 RID: 128
	public enum RecipientStatusSource
	{
		/// <summary>
		/// Loads <see cref="T:MailBee.BounceMail.RecipientStatus" /> object from the DSN attachment if available; otherwise, from the message body text.
		/// </summary>
		// Token: 0x040001F0 RID: 496
		DsnThenText,
		/// <summary>
		/// Always loads <see cref="T:MailBee.BounceMail.RecipientStatus" /> object only from the DSN attachment. If the DSN attachment is missing in the
		/// notification message, most <see cref="T:MailBee.BounceMail.RecipientStatus" /> properties will return a null reference.
		/// </summary>
		// Token: 0x040001F1 RID: 497
		Dsn,
		/// <summary>
		/// Loads <see cref="T:MailBee.BounceMail.RecipientStatus" /> object from the message body text if available; otherwise, from the DSN attachment.
		/// </summary>
		// Token: 0x040001F2 RID: 498
		TextThenDsn,
		/// <summary>
		/// Always loads <see cref="T:MailBee.BounceMail.RecipientStatus" /> object only from the message body text. If the message body text is missing in the
		/// notification message, most <see cref="T:MailBee.BounceMail.RecipientStatus" /> properties will return a null reference.
		/// </summary>
		// Token: 0x040001F3 RID: 499
		Text
	}
}
