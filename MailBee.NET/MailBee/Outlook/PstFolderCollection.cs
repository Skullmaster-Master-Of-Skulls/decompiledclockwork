using System;
using System.Collections;

namespace MailBee.Outlook
{
	/// <summary>
	/// Provides properties and methods for examining the collection of <see cref="T:MailBee.Outlook.PstFolder" /> objects.
	/// </summary>
	// Token: 0x020005B5 RID: 1461
	public class PstFolderCollection : CollectionBase
	{
		// Token: 0x06003114 RID: 12564 RVA: 0x000E6614 File Offset: 0x000E5614
		internal PstFolderCollection()
		{
		}

		/// <summary>
		/// Gets or sets the <see cref="T:MailBee.Outlook.PstFolder" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index number of the element in the collection.</param>
		/// <value>
		/// An <see cref="T:MailBee.Outlook.PstFolder" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		/// <exception cref="T:MailBee.MailBeeInvalidArgumentException"><paramref name="value" /> is a null reference (<b>Nothing</b> in Visual Basic).</exception>
		// Token: 0x17000668 RID: 1640
		public PstFolder this[int index]
		{
			get
			{
				return (PstFolder)base.List[index];
			}
			set
			{
				if (value == null)
				{
					throw new MailBeeInvalidArgumentException(21);
				}
				base.List[index] = value;
			}
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x000E6649 File Offset: 0x000E5649
		internal void a(PstFolder A_0)
		{
			if (A_0 == null)
			{
				throw new MailBeeInvalidArgumentException(21);
			}
			base.List.Add(A_0);
		}
	}
}
