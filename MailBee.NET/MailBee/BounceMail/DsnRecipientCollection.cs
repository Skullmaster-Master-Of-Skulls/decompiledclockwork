using System;
using System.Collections;

namespace MailBee.BounceMail
{
	/// <summary>
	/// Represents a collection of delivery status information objects for all recipients listed
	/// in the DSN attachment.
	/// <seealso cref="T:MailBee.BounceMail.DsnRecipient" />
	/// </summary>
	/// <remarks>
	/// <para>Because an e-mail message can be addressed to multiple recipients,
	/// a DSN attachment may contain more than one delivery status notification.</para>
	/// <para>Because some DSN messages do not contain any DSN attachment, it's more reliable to use
	/// <see cref="T:MailBee.BounceMail.RecipientStatusCollection" /> as the list of the recipients in the DSN.</para>
	/// </remarks>
	// Token: 0x0200007D RID: 125
	public class DsnRecipientCollection : CollectionBase
	{
		/// <summary>
		/// Gets the <see cref="T:MailBee.BounceMail.DsnRecipient" /> object at the specified
		/// zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index number of the element in the collection.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// The specified index does not exist.
		/// </exception>
		/// <returns>An <see cref="T:MailBee.BounceMail.DsnRecipient" /> object having the specified zero-based index
		/// in the collection.</returns>
		// Token: 0x17000257 RID: 599
		public DsnRecipient this[int index]
		{
			get
			{
				return (DsnRecipient)base.List[index];
			}
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000AC7F File Offset: 0x00009C7F
		internal DsnRecipientCollection()
		{
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000AC87 File Offset: 0x00009C87
		internal void a(DsnRecipient A_0)
		{
			base.List.Add(A_0);
		}
	}
}
