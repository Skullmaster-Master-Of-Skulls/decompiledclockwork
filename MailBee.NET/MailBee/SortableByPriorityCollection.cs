using System;
using System.Collections;
using a;

namespace MailBee
{
	/// <summary>
	/// Represents an abstract parent for all MailBee collections sorted by
	/// <b>Priority</b> value of their elements.
	/// <seealso cref="T:MailBee.DnsMX.DnsServerCollection" />
	/// <seealso cref="T:MailBee.SmtpMail.SmtpServerCollection" />
	/// </summary>
	/// <remarks>
	/// <para>Sorting by priority is used to sort <see cref="T:MailBee.DnsMX.DnsServer" />
	/// and <see cref="T:MailBee.SmtpMail.SmtpServer" /> objects in their corresponding collections
	/// so that servers with higher priority (also called preference) would be used first.
	/// </para>
	/// <para>In send mail scenarios, having servers sorted by the priority value allows MailBee
	/// to send mails to high-priority servers while low priority servers are used as backup
	/// servers in the case if the primary servers fail.</para>
	/// </remarks>
	// Token: 0x02000036 RID: 54
	public abstract class SortableByPriorityCollection : CollectionBase
	{
		// Token: 0x06000171 RID: 369 RVA: 0x00007DD6 File Offset: 0x00006DD6
		internal int i()
		{
			if (base.List.Count <= 0)
			{
				return 999;
			}
			return ((ax)base.List[0]).get_Priority();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00007E04 File Offset: 0x00006E04
		internal int c(int A_0)
		{
			int num = 0;
			for (int i = 0; i < base.List.Count; i++)
			{
				if (((ax)base.List[i]).get_Priority() <= A_0)
				{
					num++;
				}
				else if (num > 0)
				{
					return num;
				}
			}
			return num;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00007E4F File Offset: 0x00006E4F
		internal int h()
		{
			return this.c(this.i());
		}

		/// <summary>
		/// Sorts the items in the collection by their priority value.
		/// </summary>
		/// <remarks>
		/// <para>Lower values are preferred. For instance, if the collection had
		/// 4 elements with the following priority values: 1, 0, 3, 0, then after calling
		/// this method, the elements would be reordered as: 0, 0, 1, 3.</para>
		/// <para>If this method detects the collection is already sorted, no elements will be
		/// reordered. In other words, this method performs stable sort (in contrast to
		/// unstable sort when equal elements may be reordered).</para>
		/// <para>This method can be used if the developer changes priority of elements already
		/// added to the collection and wants to get the collection re-ordered accordingly new
		/// values of priority.</para>
		/// </remarks>
		// Token: 0x06000174 RID: 372 RVA: 0x00007E60 File Offset: 0x00006E60
		public void SortByPriority()
		{
			if (base.List.Count > 1)
			{
				int num = ((ax)base.List[0]).get_Priority();
				int num2 = num;
				for (int i = 1; i < base.List.Count; i++)
				{
					num = ((ax)base.List[i]).get_Priority();
					if (num < num2)
					{
						base.InnerList.Sort(ar.a());
						return;
					}
					num2 = num;
				}
			}
		}
	}
}
