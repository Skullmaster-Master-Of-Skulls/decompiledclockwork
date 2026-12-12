using System;
using a.l;
using Microsoft.Exchange.WebServices.Data;

namespace MailBee.EwsMail
{
	/// <summary>
	/// Represents a folder in Exchange account.
	/// </summary>
	/// <remarks>This is a wrapper around EWS <see cref="T:Microsoft.Exchange.WebServices.Data.Folder" /> class.</remarks>
	// Token: 0x02000524 RID: 1316
	public class EwsFolder
	{
		// Token: 0x06002B44 RID: 11076 RVA: 0x000CC56E File Offset: 0x000CB56E
		internal EwsFolder(Folder A_0, global::a.l.b<char> A_1)
		{
			this.a = A_0;
			this.b = A_1;
		}

		/// <summary>
		/// Gets the folder's own name.
		/// </summary>
		/// <value>Display name of the folder as provided by EWS.</value>
		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x06002B45 RID: 11077 RVA: 0x000CC584 File Offset: 0x000CB584
		public string ShortName
		{
			get
			{
				return this.a.DisplayName;
			}
		}

		/// <summary>
		/// Gets the folder's ID object.
		/// </summary>
		/// <value>A reference to EWS Managed API's folder ID object.</value>
		/// <remarks>The <see cref="T:Microsoft.Exchange.WebServices.Data.FolderId" /> object can be used in many methods to efficiently specify the folder to process. Using IDs is more efficient than using names or full names.</remarks>
		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x06002B46 RID: 11078 RVA: 0x000CC591 File Offset: 0x000CB591
		public FolderId Id
		{
			get
			{
				return this.a.Id;
			}
		}

		/// <summary>
		/// Gets EWS Managed API object for this folder.
		/// </summary>
		/// <value>A reference to EWS Managed API's folder object.</value>
		/// <remarks><see cref="T:MailBee.EwsMail.EwsFolder" /> class is a wrapper around <see cref="T:Microsoft.Exchange.WebServices.Data.Folder" /> class. You can use this property to access all the properties and methods EWS Managed API supports.</remarks>
		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x06002B47 RID: 11079 RVA: 0x000CC59E File Offset: 0x000CB59E
		public Folder NativeFolder
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>
		/// Gets the number of unread items in the folder.
		/// </summary>
		/// <value>The number of unread items in the folder, or -1 if the value is not available.</value>
		/// <remarks>You may get the value of -1 when acccessing this property in case if you downloaded folders using custom <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" />
		/// which didn't request this property from the server.</remarks>
		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x06002B48 RID: 11080 RVA: 0x000CC5A8 File Offset: 0x000CB5A8
		public int UnreadCount
		{
			get
			{
				int num;
				try
				{
					num = this.a.UnreadCount;
				}
				catch (ServiceObjectPropertyException)
				{
					num = -1;
				}
				return num;
			}
		}

		/// <summary>
		/// Gets the total number of all items in the folder.
		/// </summary>
		/// <value>The total number of all items in the folder, or -1 if the value is not available.</value>
		/// <remarks>You may get the value of -1 when acccessing this property in case if you downloaded folders using custom <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" />
		/// which didn't request this property from the server.</remarks>
		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06002B49 RID: 11081 RVA: 0x000CC5DC File Offset: 0x000CB5DC
		public int TotalCount
		{
			get
			{
				int num;
				try
				{
					num = this.a.TotalCount;
				}
				catch (ServiceObjectPropertyException)
				{
					num = -1;
				}
				return num;
			}
		}

		/// <summary>
		/// Gets the total size of all items in the folder.
		/// </summary>
		/// <value>The total size of all items in the folder in bytes, or -1 if the value is not available.</value>
		/// <remarks>You may get the value of -1 when acccessing this property in case if you downloaded folders using custom <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" />
		/// which didn't request this property from the server.</remarks>
		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06002B4A RID: 11082 RVA: 0x000CC610 File Offset: 0x000CB610
		public long Size
		{
			get
			{
				long num;
				if (this.a.TryGetProperty<long>(d.a, out num))
				{
					return num;
				}
				return -1L;
			}
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x000CC638 File Offset: 0x000CB638
		private string a(string A_0)
		{
			if (string.IsNullOrEmpty(A_0))
			{
				return A_0;
			}
			char c = A_0[0];
			return A_0.Replace(c, this.b.a()).TrimStart(new char[] { this.b.a() });
		}

		/// <summary>
		/// Gets the folder's full name.
		/// </summary>
		/// <value>Full path of the folder, or a null reference (<b>Nothing</b> in Visual Basic) if the value is not available.</value>
		/// <remarks>
		/// <para>This property will have the value like "Inbox/Sub-folder/Deeply nested folder" if <see cref="P:MailBee.EwsMail.Ews.FolderLevelDelimiter" /> is '/'.</para>
		/// <para>You may get the value of -1 when acccessing this property in case if you downloaded folders using custom <see cref="T:Microsoft.Exchange.WebServices.Data.FolderView" />
		/// which didn't request this property from the server.</para>
		/// </remarks>
		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06002B4C RID: 11084 RVA: 0x000CC684 File Offset: 0x000CB684
		public string FullName
		{
			get
			{
				string text = null;
				if (this.a.TryGetProperty<string>(d.d, out text))
				{
					return this.a(text);
				}
				return null;
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06002B4D RID: 11085 RVA: 0x000CC6B0 File Offset: 0x000CB6B0
		internal string FullNameSafe
		{
			get
			{
				string fullName = this.FullName;
				if (fullName == null)
				{
					return string.Empty;
				}
				return fullName;
			}
		}

		// Token: 0x04001DDC RID: 7644
		private Folder a;

		// Token: 0x04001DDD RID: 7645
		private global::a.l.b<char> b;
	}
}
