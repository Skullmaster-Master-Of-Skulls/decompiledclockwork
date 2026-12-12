using System;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents a list of UIDs of mail messages.
	/// <seealso cref="T:MailBee.ImapMail.MessageIndexCollection" />
	/// <seealso cref="T:MailBee.ImapMail.MessageNumberCollection" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.Search(System.Boolean,System.String,System.String)" />
	/// </summary>
	/// <remarks>
	/// <para>This class implements <see cref="T:MailBee.ImapMail.MessageIndexCollection" /> as a collection
	/// of <see cref="T:System.Int64" /> values.</para>
	/// <note>In MailBee, UID is represented as a <see cref="T:System.Int64" /> value. Actually,
	/// UID is a 32-bit unsigned value. Due to this, it's possible to get UID value
	/// which won't fit in the range of values allowed for <see cref="T:System.Int32" /> type (which
	/// is 32-bit signed). Although .NET framework supports <see cref="T:System.UInt32" /> type (32-bit
	/// unsigned), not all .NET languages support this type (i.e. it's not CLS-compliant).
	/// Also, with <see cref="T:System.UInt32" /> it's not possible to represent negative values which
	/// are used by MailBee to represent invalid data (such as when certain value cannot be parsed).
	/// </note>
	/// </remarks>
	// Token: 0x02000198 RID: 408
	public class UidCollection : MessageIndexCollection
	{
		// Token: 0x06000E9E RID: 3742 RVA: 0x00036588 File Offset: 0x00035588
		public UidCollection()
		{
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x00036590 File Offset: 0x00035590
		internal UidCollection(int A_0)
		{
			base.InnerList.Capacity = A_0;
		}

		/// <summary>
		/// Gets the UID at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index of the UID in the collection.</param>
		/// <value>
		/// A <see cref="T:System.Int64" /> value having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x17000486 RID: 1158
		public long this[int index]
		{
			get
			{
				return (long)base.List[index];
			}
		}

		/// <summary>
		/// Adds the specified UID to the collection.
		/// </summary>
		/// <param name="uid">The UID value.</param>
		// Token: 0x06000EA1 RID: 3745 RVA: 0x000365B7 File Offset: 0x000355B7
		public void Add(long uid)
		{
			base.List.Add(uid);
		}

		/// <summary>
		/// Adds the specified range of UIDs to the collection.
		/// </summary>
		/// <param name="startIndex">The string containing the lower UID in the range.</param>
		/// <param name="endIndex">The string containing the higher UID in the range.</param>
		/// <exception cref="T:System.Exception">Parsing the supplied strings into UIDs failed.</exception>
		/// <remarks><paramref name="endIndex" /> must be not less than <paramref name="startIndex" />.</remarks>
		// Token: 0x06000EA2 RID: 3746 RVA: 0x000365CC File Offset: 0x000355CC
		public override void AddRange(string startIndex, string endIndex)
		{
			long num = long.Parse(startIndex);
			long num2 = long.Parse(endIndex);
			for (long num3 = num; num3 <= num2; num3 += 1L)
			{
				this.Add(num3);
			}
		}

		/// <summary>
		/// Adds the UID specified as string, to the collection.
		/// </summary>
		/// <param name="index">The string containing the UID to be added.</param>
		/// <exception cref="T:System.Exception">Parsing the supplied string into UID failed.</exception>
		// Token: 0x06000EA3 RID: 3747 RVA: 0x000365F9 File Offset: 0x000355F9
		public override void AddIndex(string index)
		{
			this.Add(long.Parse(index));
		}

		/// <summary>
		/// This member is not intended to be used directly from your code.
		/// </summary>
		/// <param name="index">Index.</param>
		/// <returns>Boolean value.</returns>
		// Token: 0x06000EA4 RID: 3748 RVA: 0x00036607 File Offset: 0x00035607
		protected override bool IsPartOfRange(int index)
		{
			return (long)base.List[index - 1] == (long)base.List[index] - 1L;
		}

		/// <summary>
		/// Creates a new <see cref="T:MailBee.ImapMail.UidCollection" /> from the specified UID sequence.
		/// </summary>
		/// <param name="uidString">The UID sequence string in IMAP4 format.</param>
		/// <returns>A reference to the <see cref="T:MailBee.ImapMail.UidCollection" /> object representing
		/// the specified UID sequence, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if the UID sequence could not be parsed.</returns>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="uidString" /> is a null reference
		/// (<b>Nothing</b> in Visual Basic).</exception>
		/// <remarks>The <paramref name="uidString" /> must conform to the rules described
		/// in <see cref="M:MailBee.ImapMail.MessageIndexCollection.AddSet(System.String)" /> method remarks.</remarks>
		// Token: 0x06000EA5 RID: 3749 RVA: 0x00036634 File Offset: 0x00035634
		public static UidCollection Parse(string uidString)
		{
			if (uidString == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			UidCollection uidCollection = new UidCollection(uidString.Length / 4);
			try
			{
				uidCollection.AddSet(uidString);
			}
			catch
			{
				return null;
			}
			return uidCollection;
		}

		/// <summary>
		/// Gets all the items in the collection as an array.
		/// </summary>
		/// <returns>The array containing all the UIDs in the collection.</returns>
		// Token: 0x06000EA6 RID: 3750 RVA: 0x0003667C File Offset: 0x0003567C
		public long[] ToArray()
		{
			return (long[])base.InnerList.ToArray(typeof(long));
		}

		/// <summary>
		/// Returns the zero-based index of the first occurrence of the specified UID in the collection.
		/// </summary>
		/// <param name="uid">The UID to be searched for.</param>
		/// <returns>A zero-based index of the first occurrence of the specified UID in the collection, or -1 if not found.</returns>
		/// <remarks>The collection is zero-based (the first item has the position of 0) but the item values are 1-based (because UIDs in IMAP start from 1).</remarks>
		// Token: 0x06000EA7 RID: 3751 RVA: 0x00036698 File Offset: 0x00035698
		public int IndexOf(long uid)
		{
			return base.List.IndexOf(uid);
		}
	}
}
