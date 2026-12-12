using System;
using System.Collections;
using System.Text;
using a;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents the description of a single IMAP namespace.
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetNamespaces" />
	/// </summary>
	/// <remarks>Provides the properties to get the namespace name (prefix to be inserted before the folder name)
	/// and other information about a single namespace. To get all the namespaces defined for the current e-mail account, use
	/// <see cref="M:MailBee.ImapMail.Imap.GetNamespaces" /> method.</remarks>
	// Token: 0x02000192 RID: 402
	public class ImapNamespace
	{
		// Token: 0x06000E6B RID: 3691 RVA: 0x00035AD6 File Offset: 0x00034AD6
		internal ImapNamespace(string A_0, string A_1, ArrayList A_2, bool A_3)
		{
			this.b = A_0;
			this.a = A_1;
			this.c = A_2;
			this.d = A_3;
		}

		/// <summary>
		/// The prefix which needs to be used in the beginning of a folder name to select it within the given namespace.
		/// </summary>
		/// <value>Empty string for Personal namespace, or mail-server dependent value for other namespaces
		/// (such as  "~" for Other Users', "~public/" or "#" for Shared folders).</value>
		/// <remarks>To select a folder within the given namespace, prepend its name with this prefix:
		/// <c>fullFolderName = namespace.Prefix + shortFolderName</c> in C# syntax where <i>shortFolderName</i> is the folder name
		/// within the given namespace. Do NOT insert <see cref="P:MailBee.ImapMail.ImapNamespace.Delimiter" />
		/// value between the prefix and the folder name! <see cref="P:MailBee.ImapMail.ImapNamespace.Delimiter" /> is only to be used levels in folder names
		/// (if folders are nested).</remarks>
		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00035AFB File Offset: 0x00034AFB
		public string Prefix
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the character which is used as a hierarchy delimiter of separate levels of folder names.
		/// </summary>
		/// <value>The string containing a single character used to separate levels of hierarchy of folder names,
		/// or a null reference (<b>Nothing</b> in Visual Basic) if folder names are flat and nested folders
		/// are not supported.</value>
		/// <remarks>
		/// The typical values returned by this property are: "/", ".", "\".
		/// </remarks>
		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00035B03 File Offset: 0x00034B03
		public string Delimiter
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the string list of all items returned by the mail server for the given namespace.
		/// </summary>
		/// <value>The array of strings where each string represents a single value of the list of items returned by the mail server
		/// to describe this namespace.</value>
		/// <remarks>The mail server can return arbitrary information about the namespace in addition to its prefix. MailBee itself
		/// recognizes only <see cref="P:MailBee.ImapMail.ImapNamespace.Prefix" /> and <see cref="P:MailBee.ImapMail.ImapNamespace.Delimiter" />. You can use this property to examine other namespace properties
		/// specific for your mail server.</remarks>
		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00035B0B File Offset: 0x00034B0B
		public ArrayList AllValues
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Returns <b>true</b> if the response with the namespace data received from the mail server was correctly parsed.
		/// </summary>
		/// <value><b>true</b> if the response with the namespace data received from the mail server was correctly parsed. Otherwise,
		/// <b>false</b>.</value>
		/// <remarks>Other properties of this object may return a <b>null reference</b> (<b>Nothing</b> in Visual Basic)
		/// if this value is <b>false</b>. This may happen if the mail server incorrectly returns some parts of the namespace information.</remarks>
		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00035B13 File Offset: 0x00034B13
		public bool IsValid
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x00035B1C File Offset: 0x00034B1C
		internal static ArrayList b(ArrayList A_0, Encoding A_1)
		{
			if (A_0 != null)
			{
				ArrayList arrayList = new ArrayList();
				for (int i = 0; i < A_0.Count; i++)
				{
					object obj = A_0[i];
					if (A_0[i] is ao)
					{
						obj = ((ao)A_0[i]).a(A_1);
					}
					else if (A_0[i] is ArrayList)
					{
						obj = ImapNamespace.b((ArrayList)A_0[i], A_1);
					}
					arrayList.Add(obj);
				}
				return arrayList;
			}
			return null;
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x00035B9C File Offset: 0x00034B9C
		internal static ImapNamespace a(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null || A_0.Count < 2)
			{
				return null;
			}
			ArrayList arrayList = ImapNamespace.b(A_0, A_1);
			string text = null;
			string text2 = null;
			bool flag = true;
			if (arrayList[0] is string)
			{
				text = (string)arrayList[0];
			}
			else
			{
				flag = false;
			}
			if (arrayList[1] is string)
			{
				text2 = (string)arrayList[1];
			}
			else
			{
				flag = false;
			}
			return new ImapNamespace(text, text2, arrayList, flag);
		}

		// Token: 0x04000944 RID: 2372
		private string a;

		// Token: 0x04000945 RID: 2373
		private string b;

		// Token: 0x04000946 RID: 2374
		private ArrayList c;

		// Token: 0x04000947 RID: 2375
		private bool d;
	}
}
