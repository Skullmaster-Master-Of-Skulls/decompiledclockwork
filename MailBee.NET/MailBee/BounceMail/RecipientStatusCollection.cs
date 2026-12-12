using System;
using System.Collections;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Represents a collection of delivery status information objects for all recipients listed
	/// in the DSN message.
	/// <seealso cref="T:MailBee.BounceMail.RecipientStatus" />
	/// </summary>
	/// <remarks>
	/// <para>Because an e-mail message can can be addressed to multiple recipients,
	/// a DSN message may contain more than one delivery status notification.</para>
	/// <para>To get this collection, use <see cref="M:MailBee.BounceMail.DeliveryStatusParser.Process(MailBee.Mime.MailMessage)">Notification.Process</see> method to obtain <see cref="T:MailBee.BounceMail.Result" />
	/// object and then examine <see cref="P:MailBee.BounceMail.Result.Recipients" /> property.</para>
	/// </remarks>
	// Token: 0x02000082 RID: 130
	public class RecipientStatusCollection : CollectionBase
	{
		/// <summary>
		/// Gets the <see cref="T:MailBee.BounceMail.RecipientStatus" /> object at the specified
		/// zero-based index in the collection.
		/// <seealso cref="T:MailBee.BounceMail.RecipientStatus" />
		/// </summary>
		/// <param name="index">The zero-based index number of the <see cref="T:MailBee.BounceMail.RecipientStatus" />
		/// object in the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The specified index does not exist.
		/// </exception>
		/// <returns>An <see cref="T:MailBee.BounceMail.RecipientStatus" /> object having the specified zero-based index
		/// in the collection.</returns>
		/// <example>
		/// The example is available in <see cref="T:MailBee.BounceMail.DeliveryStatusParser" /> topic.
		/// </example>
		// Token: 0x1700026B RID: 619
		public RecipientStatus this[int index]
		{
			get
			{
				return (RecipientStatus)base.List[index];
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x0000B3DD File Offset: 0x0000A3DD
		internal RecipientStatusCollection()
		{
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x0000B3E5 File Offset: 0x0000A3E5
		internal void a(RecipientStatus A_0)
		{
			base.List.Add(A_0);
		}
	}
}
