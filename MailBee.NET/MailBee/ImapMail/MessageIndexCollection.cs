using System;
using System.Collections;
using System.Text;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents an abstract list of indices (such as ordinal message numbers or UIDs) of mail messages.
	/// <seealso cref="T:MailBee.ImapMail.MessageNumberCollection" />
	/// <seealso cref="T:MailBee.ImapMail.UidCollection" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
	/// </summary>
	/// <remarks>
	/// <para>This class is an abstract parent of <see cref="T:MailBee.ImapMail.MessageNumberCollection" />
	/// and <see cref="T:MailBee.ImapMail.UidCollection" /> classes.</para>
	/// <para>Some methods of the <see cref="T:MailBee.ImapMail.Imap" /> object (such as <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />)  can return
	/// both a collection of ordinal message numbers (<see cref="T:MailBee.ImapMail.MessageNumberCollection" />)
	/// and a collection of UIDs (<see cref="T:MailBee.ImapMail.UidCollection" />). The type of the returned collection
	/// is contolled via <i>indexIsUid</i> parameter value of these methods. Also,
	/// the developer should typecast the returned value to the appropriate type
	/// (<see cref="T:MailBee.ImapMail.MessageNumberCollection" /> or <see cref="T:MailBee.ImapMail.UidCollection" />). See
	/// the sample code in <see cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" /> topic for more information.</para>
	/// <para><see cref="T:MailBee.ImapMail.MessageNumberCollection" /> and <see cref="T:MailBee.ImapMail.UidCollection" />
	/// classes can also be used to build and parse sequences of UIDs or message numbers
	/// in IMAP4 format (e.g. "5,8,14:22,24:26,35").</para>
	/// </remarks>
	// Token: 0x02000197 RID: 407
	public abstract class MessageIndexCollection : CollectionBase
	{
		/// <summary>
		/// Adds the specified sequence of message numbers or UIDs to the collection.
		/// </summary>
		/// <param name="messageIndexSet">The message sequence in IMAP4 format.</param>
		/// <exception cref="T:System.Exception">The message sequence parsing failed.</exception>
		/// <remarks>The sequence to be parsed can contain the following characters only:
		/// digits (0-9), commas (,), and colon (:). Also, the sequence must be monotonically increasing.
		/// Examples of valid sequences: "1", "4:5,7,9", "1:135", "15,29".
		/// </remarks>
		// Token: 0x06000E98 RID: 3736 RVA: 0x00036444 File Offset: 0x00035444
		public void AddSet(string messageIndexSet)
		{
			foreach (string text in messageIndexSet.Split(new char[] { ',' }))
			{
				if (text.IndexOf(':') > -1)
				{
					string[] array2 = text.Split(new char[] { ':' });
					this.AddRange(array2[0], array2[1]);
				}
				else
				{
					this.AddIndex(text);
				}
			}
		}

		/// <summary>
		/// When overridden in a derived class, should add the specified range of message numbers or UIDs to the collection.
		/// <seealso cref="T:MailBee.ImapMail.MessageNumberCollection" />
		/// <seealso cref="T:MailBee.ImapMail.UidCollection" />
		/// </summary>
		/// <param name="startIndex">The lower index of the range.</param>
		/// <param name="endIndex">The higher index of the range.</param>
		// Token: 0x06000E99 RID: 3737
		public abstract void AddRange(string startIndex, string endIndex);

		/// <summary>
		/// When overridden in a derived class, should add the message index (ordinal message number or UID) specified as string, to the collection.
		/// <seealso cref="T:MailBee.ImapMail.MessageNumberCollection" />
		/// <seealso cref="T:MailBee.ImapMail.UidCollection" />
		/// </summary>
		/// <param name="index">The message index.</param>
		// Token: 0x06000E9A RID: 3738
		public abstract void AddIndex(string index);

		/// <summary>
		/// This member is not intended to be used directly from your code.
		/// </summary>
		/// <param name="index">Index.</param>
		/// <returns>Boolean value.</returns>
		// Token: 0x06000E9B RID: 3739
		protected abstract bool IsPartOfRange(int index);

		/// <summary>
		/// Returns the message sequence as a string in IMAP4 format.
		/// </summary>
		/// <returns>The string containing the message sequence in IMAP4 format.</returns>
		/// <remarks>For instance, if the collection contains message indices 5, 8, 11, 12, 13, 67, 68,
		/// this method returns "5,8,11:13,67:68".</remarks>
		// Token: 0x06000E9C RID: 3740 RVA: 0x000364A8 File Offset: 0x000354A8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(base.List.Count * 4);
			int num = 0;
			bool flag = false;
			for (int i = 0; i < base.List.Count; i++)
			{
				if (i < base.List.Count - 1 && this.IsPartOfRange(i + 1))
				{
					if (!flag)
					{
						num = i;
						flag = true;
					}
				}
				else
				{
					if (flag)
					{
						stringBuilder.Append(base.List[num].ToString() + ":" + base.List[i].ToString());
						flag = false;
					}
					else
					{
						stringBuilder.Append(base.List[i].ToString());
					}
					if (i < base.List.Count - 1)
					{
						stringBuilder.Append(",");
					}
				}
			}
			return stringBuilder.ToString();
		}
	}
}
