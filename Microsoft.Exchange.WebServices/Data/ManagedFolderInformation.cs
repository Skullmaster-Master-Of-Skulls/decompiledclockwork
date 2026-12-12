using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents information for a managed folder.
	/// </summary>
	// Token: 0x02000076 RID: 118
	public sealed class ManagedFolderInformation : ComplexProperty
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ManagedFolderInformation" /> class.
		/// </summary>
		// Token: 0x06000544 RID: 1348 RVA: 0x00012743 File Offset: 0x00011743
		internal ManagedFolderInformation()
		{
		}

		/// <summary>
		/// Tries to read element from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>True if element was read.</returns>
		// Token: 0x06000545 RID: 1349 RVA: 0x0001274C File Offset: 0x0001174C
		internal override bool TryReadElementFromXml(EwsServiceXmlReader reader)
		{
			string localName;
			switch (localName = reader.LocalName)
			{
			case "CanDelete":
				this.canDelete = new bool?(reader.ReadValue<bool>());
				return true;
			case "CanRenameOrMove":
				this.canRenameOrMove = new bool?(reader.ReadValue<bool>());
				return true;
			case "MustDisplayComment":
				this.mustDisplayComment = new bool?(reader.ReadValue<bool>());
				return true;
			case "HasQuota":
				this.hasQuota = new bool?(reader.ReadValue<bool>());
				return true;
			case "IsManagedFoldersRoot":
				this.isManagedFoldersRoot = new bool?(reader.ReadValue<bool>());
				return true;
			case "ManagedFolderId":
				this.managedFolderId = reader.ReadValue();
				return true;
			case "Comment":
				reader.TryReadValue(ref this.comment);
				return true;
			case "StorageQuota":
				this.storageQuota = new int?(reader.ReadValue<int>());
				return true;
			case "FolderSize":
				this.folderSize = new int?(reader.ReadValue<int>());
				return true;
			case "HomePage":
				reader.TryReadValue(ref this.homePage);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="service"></param>
		// Token: 0x06000546 RID: 1350 RVA: 0x000128F4 File Offset: 0x000118F4
		internal override void LoadFromJson(JsonObject jsonProperty, ExchangeService service)
		{
			foreach (string text in jsonProperty.Keys)
			{
				string text2;
				switch (text2 = text)
				{
				case "CanDelete":
					this.canDelete = new bool?(jsonProperty.ReadAsBool(text));
					break;
				case "CanRenameOrMove":
					this.canRenameOrMove = new bool?(jsonProperty.ReadAsBool(text));
					break;
				case "MustDisplayComment":
					this.mustDisplayComment = new bool?(jsonProperty.ReadAsBool(text));
					break;
				case "HasQuota":
					this.hasQuota = new bool?(jsonProperty.ReadAsBool(text));
					break;
				case "IsManagedFoldersRoot":
					this.isManagedFoldersRoot = new bool?(jsonProperty.ReadAsBool(text));
					break;
				case "ManagedFolderId":
					this.managedFolderId = jsonProperty.ReadAsString(text);
					break;
				case "Comment":
				{
					string text3 = jsonProperty.ReadAsString(text);
					if (text3 != null)
					{
						this.comment = text3;
					}
					break;
				}
				case "StorageQuota":
					this.storageQuota = new int?(jsonProperty.ReadAsInt(text));
					break;
				case "FolderSize":
					this.folderSize = new int?(jsonProperty.ReadAsInt(text));
					break;
				case "HomePage":
				{
					string text4 = jsonProperty.ReadAsString(text);
					if (text4 != null)
					{
						this.homePage = text4;
					}
					break;
				}
				}
			}
		}

		/// <summary>
		/// Gets a value indicating whether the user can delete objects in the folder.
		/// </summary>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x00012B04 File Offset: 0x00011B04
		public bool? CanDelete
		{
			get
			{
				return this.canDelete;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the user can rename or move objects in the folder.
		/// </summary>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x00012B0C File Offset: 0x00011B0C
		public bool? CanRenameOrMove
		{
			get
			{
				return this.canRenameOrMove;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the client application must display the Comment property to the user.
		/// </summary>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00012B14 File Offset: 0x00011B14
		public bool? MustDisplayComment
		{
			get
			{
				return this.mustDisplayComment;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the folder has a quota.
		/// </summary>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x00012B1C File Offset: 0x00011B1C
		public bool? HasQuota
		{
			get
			{
				return this.hasQuota;
			}
		}

		/// <summary>
		/// Gets a value indicating whether the folder is the root of the managed folder hierarchy.
		/// </summary>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x00012B24 File Offset: 0x00011B24
		public bool? IsManagedFoldersRoot
		{
			get
			{
				return this.isManagedFoldersRoot;
			}
		}

		/// <summary>
		/// Gets the Managed Folder Id of the folder.
		/// </summary>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x00012B2C File Offset: 0x00011B2C
		public string ManagedFolderId
		{
			get
			{
				return this.managedFolderId;
			}
		}

		/// <summary>
		/// Gets the comment associated with the folder.
		/// </summary>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00012B34 File Offset: 0x00011B34
		public string Comment
		{
			get
			{
				return this.comment;
			}
		}

		/// <summary>
		/// Gets the storage quota of the folder.
		/// </summary>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x00012B3C File Offset: 0x00011B3C
		public int? StorageQuota
		{
			get
			{
				return this.storageQuota;
			}
		}

		/// <summary>
		/// Gets the size of the folder.
		/// </summary>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00012B44 File Offset: 0x00011B44
		public int? FolderSize
		{
			get
			{
				return this.folderSize;
			}
		}

		/// <summary>
		/// Gets the home page associated with the folder.
		/// </summary>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x00012B4C File Offset: 0x00011B4C
		public string HomePage
		{
			get
			{
				return this.homePage;
			}
		}

		// Token: 0x040001CA RID: 458
		private bool? canDelete;

		// Token: 0x040001CB RID: 459
		private bool? canRenameOrMove;

		// Token: 0x040001CC RID: 460
		private bool? mustDisplayComment;

		// Token: 0x040001CD RID: 461
		private bool? hasQuota;

		// Token: 0x040001CE RID: 462
		private bool? isManagedFoldersRoot;

		// Token: 0x040001CF RID: 463
		private string managedFolderId;

		// Token: 0x040001D0 RID: 464
		private string comment;

		// Token: 0x040001D1 RID: 465
		private int? storageQuota;

		// Token: 0x040001D2 RID: 466
		private int? folderSize;

		// Token: 0x040001D3 RID: 467
		private string homePage;
	}
}
