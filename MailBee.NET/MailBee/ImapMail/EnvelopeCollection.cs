using System;
using System.Collections;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Provides properties and methods for examining, extending, and reversing the collection of the <see cref="T:MailBee.ImapMail.Envelope" /> objects.
	/// <seealso cref="T:MailBee.ImapMail.Envelope" />
	/// </summary>
	// Token: 0x02000174 RID: 372
	public class EnvelopeCollection : CollectionBase
	{
		/// <summary>
		/// Gets the <see cref="T:MailBee.ImapMail.Envelope" /> object at the specified zero-based index in the collection.
		/// <seealso cref="T:MailBee.ImapMail.Envelope" />
		/// </summary>
		/// <param name="index">The zero-based index of the <see cref="T:MailBee.ImapMail.Envelope" /> object in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.ImapMail.Envelope" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x17000413 RID: 1043
		public Envelope this[int index]
		{
			get
			{
				return (Envelope)base.List[index];
			}
		}

		/// <summary>
		/// Adds the specified <see cref="T:MailBee.ImapMail.Envelope" /> object to the collection.
		/// <seealso cref="T:MailBee.ImapMail.Envelope" />
		/// </summary>
		/// <param name="item">The <see cref="T:MailBee.ImapMail.Envelope" /> object that should be added to the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="item" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06000CC3 RID: 3267 RVA: 0x0003295D File Offset: 0x0003195D
		public void Add(Envelope item)
		{
			if (item == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Add(item);
		}

		/// <summary>
		/// Adds another <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> to the current collection.
		/// </summary>
		/// <param name="items">The <see cref="T:MailBee.ImapMail.EnvelopeCollection" /> object whose items should be added to the collection.</param>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="items" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x06000CC4 RID: 3268 RVA: 0x00032978 File Offset: 0x00031978
		public void Add(EnvelopeCollection items)
		{
			if (items == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			foreach (object obj in items)
			{
				Envelope envelope = (Envelope)obj;
				base.List.Add(envelope);
			}
		}

		/// <summary>
		/// Reverses the order of the list of the messages that are stored in the collection.
		/// <seealso cref="M:MailBee.Pop3Mail.Pop3.DownloadMessageHeaders(System.Int32,System.Int32,System.Int32)" />
		/// </summary>
		/// <remarks>
		/// <para>
		/// For instance, this method can be used to display the list of message envelopes received from mail server
		/// in descending order (from new to old ones). By default, mail server returns message envelopes in ascending order
		/// (from old to new ones). This method allows the developer to have this collection re-sorted in descending order.
		/// </para>
		/// <para>This method is a counterpart of the similar <see cref="M:MailBee.Mime.MailMessageCollection.Reverse" /> method
		/// of <see cref="T:MailBee.Mime.MailMessageCollection" /> class.</para>
		/// </remarks>
		// Token: 0x06000CC5 RID: 3269 RVA: 0x000329E0 File Offset: 0x000319E0
		public void Reverse()
		{
			base.InnerList.Reverse();
		}
	}
}
