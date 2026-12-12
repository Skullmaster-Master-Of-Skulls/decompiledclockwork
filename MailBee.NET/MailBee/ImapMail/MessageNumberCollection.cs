using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents a list of ordinal message numbers of mail messages.
	/// <seealso cref="T:MailBee.ImapMail.MessageIndexCollection" />
	/// <seealso cref="T:MailBee.ImapMail.UidCollection" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
	/// </summary>
	/// <remarks>
	/// <para>This class implements <see cref="T:MailBee.ImapMail.MessageIndexCollection" /> as a collection
	/// of <see cref="T:System.Int32" /> values.</para>
	/// <note>Although .NET collections are zero-based, message indices (ordinal message numbers
	/// and UIDs) are one-based. E.g. if this collection contains a single item referencing the first
	/// message in the folder, the index of this item in the collection will be 0, while its value
	/// (message number) will be 1.
	/// </note>
	/// </remarks>
	// Token: 0x02000199 RID: 409
	public class MessageNumberCollection : MessageIndexCollection
	{
		// Token: 0x06000EA8 RID: 3752 RVA: 0x000366AB File Offset: 0x000356AB
		public MessageNumberCollection()
		{
		}

		// Token: 0x06000EA9 RID: 3753 RVA: 0x000366B3 File Offset: 0x000356B3
		internal MessageNumberCollection(int A_0)
		{
			base.InnerList.Capacity = A_0;
		}

		/// <summary>
		/// Gets the ordinal message number at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index of the ordinal message number in the collection.</param>
		/// <value>
		/// An <see cref="T:System.Int32" /> value having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x17000487 RID: 1159
		public int this[int index]
		{
			get
			{
				return (int)base.List[index];
			}
		}

		/// <summary>
		/// Adds the specified ordinal message number to the collection.
		/// </summary>
		/// <param name="messageNumber">The ordinal message number.</param>
		// Token: 0x06000EAB RID: 3755 RVA: 0x000366DA File Offset: 0x000356DA
		public void Add(int messageNumber)
		{
			base.List.Add(messageNumber);
		}

		/// <summary>
		/// Adds the specified range of message numbers to the collection.
		/// </summary>
		/// <param name="startIndex">The string containing the lower message number in the range.</param>
		/// <param name="endIndex">The string containing the higher message number in the range.</param>
		/// <exception cref="T:System.Exception">Parsing the supplied strings into message numbers failed.</exception>
		/// <remarks><paramref name="endIndex" /> must be not less than <paramref name="startIndex" />.</remarks>
		// Token: 0x06000EAC RID: 3756 RVA: 0x000366F0 File Offset: 0x000356F0
		public override void AddRange(string startIndex, string endIndex)
		{
			int num = int.Parse(startIndex);
			int num2 = int.Parse(endIndex);
			for (int i = num; i <= num2; i++)
			{
				this.Add(i);
			}
		}

		/// <summary>
		/// Adds the ordinal message number specified as string, to the collection.
		/// </summary>
		/// <param name="index">The string containing the ordinal message number to be added.</param>
		/// <exception cref="T:System.Exception">Parsing the supplied string into an ordinal message number failed.</exception>
		// Token: 0x06000EAD RID: 3757 RVA: 0x0003671C File Offset: 0x0003571C
		public override void AddIndex(string index)
		{
			this.Add(int.Parse(index));
		}

		/// <summary>
		/// This member is not intended to be used directly from your code.
		/// </summary>
		/// <param name="index">Index.</param>
		/// <returns>Boolean value.</returns>
		// Token: 0x06000EAE RID: 3758 RVA: 0x0003672A File Offset: 0x0003572A
		protected override bool IsPartOfRange(int index)
		{
			return (int)base.List[index - 1] == (int)base.List[index] - 1;
		}

		/// <summary>
		/// Creates a new <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> from the specified message number sequence.
		/// </summary>
		/// <param name="messageNumberString">The string containing the sequence of ordinal message numbers in IMAP4 format.</param>
		/// <returns>A reference to the <see cref="T:MailBee.ImapMail.MessageNumberCollection" /> object representing
		/// the specified message number sequence, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the message number sequence could not be parsed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="messageNumberString" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>The <paramref name="messageNumberString" /> must conform to the rules described
		/// in <see cref="M:MailBee.ImapMail.MessageIndexCollection.AddSet(System.String)" /> method remarks.</remarks>
		// Token: 0x06000EAF RID: 3759 RVA: 0x00036754 File Offset: 0x00035754
		public static MessageNumberCollection Parse(string messageNumberString)
		{
			if (messageNumberString == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			MessageNumberCollection messageNumberCollection = new MessageNumberCollection(messageNumberString.Length / 4);
			try
			{
				messageNumberCollection.AddSet(messageNumberString);
			}
			catch
			{
				return null;
			}
			return messageNumberCollection;
		}

		/// <summary>
		/// Gets all the items in the collection as an array.
		/// </summary>
		/// <returns>The array containing all the ordinal message numbers in the collection.</returns>
		// Token: 0x06000EB0 RID: 3760 RVA: 0x0003679C File Offset: 0x0003579C
		public int[] ToArray()
		{
			return (int[])base.InnerList.ToArray(typeof(int));
		}

		/// <summary>
		/// Returns the zero-based index of the first occurrence of the specified ordinal message number in the collection.
		/// </summary>
		/// <param name="messageNumber">The ordinal message number to be searched for.</param>
		/// <returns>A zero-based index of the first occurrence of the specified ordinal message number in the collection, or -1 if not found.</returns>
		/// <remarks>The collection is zero-based (the first item has the position of 0) but the item values are 1-based (because message numbers in IMAP start from 1).</remarks>
		// Token: 0x06000EB1 RID: 3761 RVA: 0x000367B8 File Offset: 0x000357B8
		public int IndexOf(int messageNumber)
		{
			return base.List.IndexOf(messageNumber);
		}
	}
}
