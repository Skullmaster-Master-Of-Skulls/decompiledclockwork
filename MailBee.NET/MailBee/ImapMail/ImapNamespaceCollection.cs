using System;
using System.Collections;
using System.Text;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Provides properties and methods for examining the collection of <see cref="T:MailBee.ImapMail.ImapNamespace" /> objects.
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetNamespaces" />
	/// </summary>
	/// <remarks>A single <see cref="T:MailBee.ImapMail.ImapNamespaceCollection" /> object lists all the namespaces which are defined for
	/// the current account and belong to a certain category. There are 3 categories (Personal, Other Users, Shared) and thus
	/// <see cref="M:MailBee.ImapMail.Imap.GetNamespaces" /> method may return up to 3 <see cref="T:MailBee.ImapMail.ImapNamespaceCollection" /> objects within
	/// <see cref="T:MailBee.ImapMail.ImapNamespaceCollectionSet" /> object (which represents ALL the namespaces for the current e-mail account).</remarks>
	// Token: 0x02000193 RID: 403
	public class ImapNamespaceCollection : CollectionBase
	{
		// Token: 0x06000E72 RID: 3698 RVA: 0x00035C0C File Offset: 0x00034C0C
		internal ImapNamespaceCollection()
		{
		}

		/// <summary>
		/// Gets the <see cref="T:MailBee.ImapMail.ImapNamespace" /> object at the specified zero-based index in the collection.
		/// <seealso cref="T:MailBee.ImapMail.ImapNamespace" />
		/// </summary>
		/// <param name="index">The zero-based index of the <see cref="T:MailBee.ImapMail.ImapNamespace" /> object in the collection.</param>
		/// <value>
		/// A <see cref="T:MailBee.ImapMail.ImapNamespace" /> object having the specified zero-based index in the collection.
		/// </value>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The specified index does not exist.</exception>
		// Token: 0x1700047E RID: 1150
		public ImapNamespace this[int index]
		{
			get
			{
				return (ImapNamespace)base.List[index];
			}
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x00035C27 File Offset: 0x00034C27
		internal void a(ImapNamespace A_0)
		{
			base.List.Add(A_0);
		}

		/// <summary>
		/// Returns <b>true</b> if all the responses with the namespace data received from the mail server were correctly parsed.
		/// </summary>
		/// <value><b>true</b> if all the responses with the namespace data received from the mail server were correctly parsed. Otherwise,
		/// <b>false</b>.</value>
		/// <remarks>Other items in this collection may return a <b>null reference</b> (<b>Nothing</b> in Visual Basic)
		/// if this value is <b>false</b>. This may happen if the mail server incorrectly returns some parts of the namespace information.</remarks>
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00035C38 File Offset: 0x00034C38
		public bool IsValid
		{
			get
			{
				foreach (object obj in base.List)
				{
					if (obj != null && !((ImapNamespace)obj).IsValid)
					{
						return false;
					}
				}
				return true;
			}
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x00035C9C File Offset: 0x00034C9C
		internal static ImapNamespaceCollection a(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null)
			{
				return null;
			}
			ImapNamespaceCollection imapNamespaceCollection = new ImapNamespaceCollection();
			foreach (object obj in A_0)
			{
				if (obj == null)
				{
					imapNamespaceCollection.a(null);
				}
				else
				{
					if (!(obj is ArrayList))
					{
						return null;
					}
					ImapNamespace imapNamespace = ImapNamespace.a((ArrayList)obj, A_1);
					if (imapNamespace == null)
					{
						return null;
					}
					imapNamespaceCollection.a(imapNamespace);
				}
			}
			return imapNamespaceCollection;
		}
	}
}
