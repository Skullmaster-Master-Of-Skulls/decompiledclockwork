using System;
using System.Collections;
using System.Text;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Provides access to the lists of namespaces defined for the current e-mail account.
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetNamespaces" />
	/// </summary>
	/// <remarks>This is the top object in the hierarchy of namespaces. It provides 3 collections which list
	/// all the defined namespaces in Personal, Other Users and Shared categories.</remarks>
	// Token: 0x02000194 RID: 404
	public class ImapNamespaceCollectionSet
	{
		// Token: 0x06000E77 RID: 3703 RVA: 0x00035D30 File Offset: 0x00034D30
		internal ImapNamespaceCollectionSet(ImapNamespaceCollection A_0, ImapNamespaceCollection A_1, ImapNamespaceCollection A_2, bool A_3)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
		}

		/// <summary>
		/// Gets the reference to the list of Personal namespaces defined for the current e-mail account.
		/// </summary>
		/// <value>The reference to the collection of all personal namespaces defined for the current e-mail account.</value>
		/// <remarks>Usually, the returned collection contains only a single element. If the returned value is
		/// a <b>null reference</b> (<b>Nothing</b> in Visual Basic), <b>IsValid</b> is <b>true</b> because it's an error that
		/// the e-mail account has no personal namespace. Usually, this means the data returned by the mail server
		/// could not be correctly parsed. This behaviour is different for <see cref="P:MailBee.ImapMail.ImapNamespaceCollectionSet.OtherUser" /> and <see cref="P:MailBee.ImapMail.ImapNamespaceCollectionSet.Shared" />
		/// namespaces because they are optional and there is no error if any of them is missing.</remarks>
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00035D55 File Offset: 0x00034D55
		public ImapNamespaceCollection Personal
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the reference to the list of Other Users' namespaces defined for the current e-mail account.
		/// </summary>
		/// <value>The reference to the collection of all other users' namespaces defined for the current e-mail account,
		/// or a <b>null reference</b> (<b>Nothing</b> in Visual Basic) if no Other Users' namespaces are defined.</value>
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00035D5D File Offset: 0x00034D5D
		public ImapNamespaceCollection OtherUser
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the reference to the list of Shared (Public) namespaces defined for the current e-mail account.
		/// </summary>
		/// <value>The reference to the collection of all Shared namespaces defined for the current e-mail account,
		/// or a <b>null reference</b> (<b>Nothing</b> in Visual Basic) if no Shared namespaces are defined.</value>
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00035D65 File Offset: 0x00034D65
		public ImapNamespaceCollection Shared
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Returns <b>true</b> if all the responses with the namespace data received from the mail server were correctly parsed.
		/// </summary>
		/// <value><b>true</b> if all the responses with the namespace data received from the mail server were correctly parsed. Otherwise,
		/// <b>false</b>.</value>
		/// <remarks>Any properties of this object may return a <b>null reference</b> (<b>Nothing</b> in Visual Basic)
		/// if this value is <b>false</b>. This may happen if the mail server incorrectly returns some parts of the namespace information.
		/// However, <see cref="P:MailBee.ImapMail.ImapNamespaceCollectionSet.Shared" /> and <see cref="P:MailBee.ImapMail.ImapNamespaceCollectionSet.OtherUser" /> are optional and can return null even if <see cref="P:MailBee.ImapMail.ImapNamespaceCollectionSet.IsValid" /> is <b>true</b>.</remarks>
		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00035D6D File Offset: 0x00034D6D
		public bool IsValid
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x00035D78 File Offset: 0x00034D78
		internal static ImapNamespaceCollectionSet a(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null || A_0.Count == 0)
			{
				return null;
			}
			bool flag = A_0.Count >= 3;
			ImapNamespaceCollection imapNamespaceCollection = null;
			ImapNamespaceCollection imapNamespaceCollection2 = null;
			ImapNamespaceCollection imapNamespaceCollection3 = null;
			if (A_0.Count >= 1)
			{
				if (A_0[0] is ArrayList)
				{
					imapNamespaceCollection = ImapNamespaceCollection.a((ArrayList)A_0[0], A_1);
					if (imapNamespaceCollection == null)
					{
						flag = false;
					}
				}
				else if (A_0[0] != null)
				{
					flag = false;
				}
				if (A_0.Count >= 2)
				{
					if (A_0[1] is ArrayList)
					{
						imapNamespaceCollection2 = ImapNamespaceCollection.a((ArrayList)A_0[1], A_1);
						if (imapNamespaceCollection2 == null)
						{
							flag = false;
						}
					}
					else if (A_0[1] != null)
					{
						flag = false;
					}
					if (A_0.Count >= 2)
					{
						if (A_0[2] is ArrayList)
						{
							imapNamespaceCollection3 = ImapNamespaceCollection.a((ArrayList)A_0[2], A_1);
							if (imapNamespaceCollection3 == null)
							{
								flag = false;
							}
						}
						else if (A_0[2] != null)
						{
							flag = false;
						}
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
				return new ImapNamespaceCollectionSet(imapNamespaceCollection, imapNamespaceCollection2, imapNamespaceCollection3, flag);
			}
			return null;
		}

		// Token: 0x04000948 RID: 2376
		private ImapNamespaceCollection a;

		// Token: 0x04000949 RID: 2377
		private ImapNamespaceCollection b;

		// Token: 0x0400094A RID: 2378
		private ImapNamespaceCollection c;

		// Token: 0x0400094B RID: 2379
		private bool d;
	}
}
