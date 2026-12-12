using System;
using System.Collections;
using System.Text;
using a;
using a.f;

namespace MailBee.ImapMail
{
	/// <summary>
	/// Represents a resource usage and quota indicator for the entire account or
	/// a single folder of this account.
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetAccountQuota" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetFolderQuota(System.String)" />
	/// <seealso cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" />
	/// </summary>
	/// <remarks>
	/// <para>
	/// Quotas provide the convenient way of determining the maximum and used size of account/folder storage.
	/// To obtain quotas, the developer can use <see cref="M:MailBee.ImapMail.Imap.GetAccountQuota" /> or <see cref="M:MailBee.ImapMail.Imap.GetFolderQuota(System.String)" /> methods.
	/// </para>
	/// <para>
	/// However, the IMAP4 server must support QUOTA capability in order to take advantage of quotas.
	/// The developer may check if the server supports QUOTA using <see cref="M:MailBee.ImapMail.Imap.GetExtension(System.String)" /> method
	/// passing "QUOTA" as <i>name</i> parameter value. See <see cref="M:MailBee.ImapMail.Imap.GetAccountQuota" /> topic for
	/// the sample code.
	/// </para>
	/// <note>Even if the servers supports QUOTA capability, there is no guarantee all the properties
	/// of <see cref="T:MailBee.ImapMail.FolderQuota" /> object will be set. This is not error, it just means the account
	/// or folder has no restrictions on the particular resource usage. For instance, <see cref="P:MailBee.ImapMail.FolderQuota.MaxMessageCount" />
	/// and <see cref="P:MailBee.ImapMail.FolderQuota.CurrentMessageCount" /> may return -1 which means the mail server does not care
	/// about number of messages in the account. Also, <see cref="P:MailBee.ImapMail.FolderQuota.QuotaName" /> can return
	/// a null reference (<b>Nothing</b> in Visual Basic) if there is no quota set for this particular account or folder.</note>
	/// </remarks>
	// Token: 0x02000177 RID: 375
	public class FolderQuota
	{
		// Token: 0x06000CD8 RID: 3288 RVA: 0x00032FB3 File Offset: 0x00031FB3
		internal FolderQuota(string A_0, long A_1, long A_2, int A_3, int A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
		}

		/// <summary>
		/// Gets the name of the quota.
		/// </summary>
		/// <value>The string containing the name assigned by the mail server to the quota, or a null reference (<b>Nothing</b> in Visual Basic)
		/// if there is no quota assigned for this accout or a folder.</value>
		/// <remarks>Since the account can have multiple quotas assigned (for instance, one quota per folder),
		/// it's possible to distinguish between individual quota objects using the quota name.
		/// Most applications, however, can safely ignore this property value.</remarks>
		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00032FE0 File Offset: 0x00031FE0
		public string QuotaName
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the size (in bytes) of the currently used space in the account or folder the quota applies to. 
		/// </summary>
		/// <value>The non-negative <see cref="T:System.Int64" /> value containing the size (in bytes) of the currently used space in the account or folder the quota applies to,
		/// or -1 if this information is not available.</value>
		/// <remarks>This value, if non-negative, is a multiple of 1024 (this is because the mail server actually
		/// returns this value in kilobytes). Thus, the developer can divide it by 1024 to get the value returned by the server.</remarks>
		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x00032FE8 File Offset: 0x00031FE8
		public long CurrentStorageSize
		{
			get
			{
				return this.b;
			}
		}

		/// <summary>
		/// Gets the storage limit (in bytes) for the account or folder the quota applies to. 
		/// </summary>
		/// <value>The non-negative <see cref="T:System.Int64" /> value containing the storage limit (in bytes) for the account or folder the quota applies to,
		/// or -1 if this information is not available.</value>
		/// <remarks>This value, if non-negative, is a multiple of 1024 (this is because the mail server actually
		/// returns this value in kilobytes). Thus, the developer can divide it by 1024 to get the value returned by the server.</remarks>
		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00032FF0 File Offset: 0x00031FF0
		public long MaxStorageSize
		{
			get
			{
				return this.c;
			}
		}

		/// <summary>
		/// Gets the number of messages currently existing in the account or folder the quota applies to. 
		/// </summary>
		/// <value>The non-negative <see cref="T:System.Int32" /> value containing the number of messages currently existing in the account or folder the quota applies to,
		/// or -1 if this information is not available.</value>
		/// <remarks>
		/// Nowadays, most servers limit maximum storage size only (maximum number of messages is not limited).
		/// Due to this, <see cref="P:MailBee.ImapMail.FolderQuota.CurrentMessageCount" /> and <see cref="P:MailBee.ImapMail.FolderQuota.MaxMessageCount" /> properties usually
		/// return -1.
		/// </remarks>
		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x00032FF8 File Offset: 0x00031FF8
		public int CurrentMessageCount
		{
			get
			{
				return this.d;
			}
		}

		/// <summary>
		/// Gets the maximum message number limit for the account or folder the quota applies to. 
		/// </summary>
		/// <value>The non-negative <see cref="T:System.Int32" /> value containing the maximum message number limit for the account or folder the quota applies to,
		/// or -1 if this information is not available.</value>
		/// <remarks>
		/// Nowadays, most servers limit maximum storage size only (maximum number of messages is not limited).
		/// Due to this, <see cref="P:MailBee.ImapMail.FolderQuota.CurrentMessageCount" /> and <see cref="P:MailBee.ImapMail.FolderQuota.MaxMessageCount" /> properties usually
		/// return -1.
		/// </remarks>
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000CDD RID: 3293 RVA: 0x00033000 File Offset: 0x00032000
		public int MaxMessageCount
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x00033008 File Offset: 0x00032008
		internal static FolderQuota b(ArrayList A_0, Encoding A_1)
		{
			if (A_0 == null || A_0.Count < 2)
			{
				return null;
			}
			Hashtable hashtable = global::a.f.s.b(A_0[1] as ArrayList, A_1);
			FolderQuota folderQuota;
			try
			{
				string text = ((ao)A_0[0]).a(A_1);
				ArrayList arrayList = hashtable["STORAGE"] as ArrayList;
				ArrayList arrayList2 = hashtable["MESSAGES"] as ArrayList;
				long num = -1L;
				long num2 = -1L;
				int num3 = -1;
				int num4 = -1;
				if (arrayList != null)
				{
					num = long.Parse(((ao)arrayList[0]).a(Encoding.ASCII)) * 1024L;
					num2 = long.Parse(((ao)arrayList[1]).a(Encoding.ASCII)) * 1024L;
				}
				if (arrayList2 != null)
				{
					num3 = int.Parse(((ao)arrayList2[0]).a(Encoding.ASCII));
					num4 = int.Parse(((ao)arrayList2[1]).a(Encoding.ASCII));
				}
				folderQuota = new FolderQuota(text, num, num2, num3, num4);
			}
			catch
			{
				folderQuota = null;
			}
			return folderQuota;
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x00033128 File Offset: 0x00032128
		internal static bool a(ArrayList A_0)
		{
			return A_0 != null && A_0.Count > 1;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x00033138 File Offset: 0x00032138
		internal static string a(ArrayList A_0, Encoding A_1)
		{
			string text;
			try
			{
				text = ((ao)A_0[1]).a(A_1);
			}
			catch
			{
				text = null;
			}
			return text;
		}

		// Token: 0x040008C8 RID: 2248
		private string a;

		// Token: 0x040008C9 RID: 2249
		private long b;

		// Token: 0x040008CA RID: 2250
		private long c;

		// Token: 0x040008CB RID: 2251
		private int d;

		// Token: 0x040008CC RID: 2252
		private int e;
	}
}
