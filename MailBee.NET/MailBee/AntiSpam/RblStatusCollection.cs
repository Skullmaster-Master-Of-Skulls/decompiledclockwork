using System;
using System.Collections;

namespace MailBee.AntiSpam
{
	/// <summary>
	/// Provides properties and methods for examining the collection of <see cref="T:MailBee.AntiSpam.RblStatus" /> objects.
	/// </summary>
	// Token: 0x0200012E RID: 302
	public class RblStatusCollection : CollectionBase
	{
		// Token: 0x060009B0 RID: 2480 RVA: 0x0002D24D File Offset: 0x0002C24D
		internal RblStatusCollection()
		{
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.AntiSpam.RblStatus" /> object at the specified zero-based index in the collection.
		/// </summary>
		/// <param name="index">The zero-based index of the <see cref="T:MailBee.AntiSpam.RblStatus" /> object in the collection.</param>
		/// <value>
		/// An <see cref="T:MailBee.AntiSpam.RblStatus" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x170002EF RID: 751
		public RblStatus this[int index]
		{
			get
			{
				return (RblStatus)base.List[index];
			}
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x0002D268 File Offset: 0x0002C268
		internal void a(RblStatus A_0)
		{
			base.List.Add(A_0);
		}

		/// <summary>
		/// Returns <b>true</b> if at least one <see cref="P:MailBee.AntiSpam.RblStatus.IsIPAddressInRbl" /> value in the collection is <b>true</b>.
		/// </summary>
		/// <value><b>true</b> if the collection contains at least one item whose <see cref="P:MailBee.AntiSpam.RblStatus.IsIPAddressInRbl" /> is <b>true</b>; otherwise, <b>false</b>.</value>
		/// <remarks>You can use this property to quickly check if the IP address in question was found in at least one RBL.</remarks>
		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060009B3 RID: 2483 RVA: 0x0002D278 File Offset: 0x0002C278
		public bool IsInRbls
		{
			get
			{
				using (IEnumerator enumerator = base.List.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((RblStatus)enumerator.Current).IsIPAddressInRbl)
						{
							return true;
						}
					}
				}
				return false;
			}
		}
	}
}
