using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a change on a folder as returned by a synchronization operation.
	/// </summary>
	// Token: 0x02000307 RID: 775
	public sealed class FolderChange : Change
	{
		/// <summary>
		/// Initializes a new instance of FolderChange.
		/// </summary>
		// Token: 0x06001B91 RID: 7057 RVA: 0x00049970 File Offset: 0x00048970
		internal FolderChange()
		{
		}

		/// <summary>
		/// Creates a FolderId instance.
		/// </summary>
		/// <returns>A FolderId.</returns>
		// Token: 0x06001B92 RID: 7058 RVA: 0x00049978 File Offset: 0x00048978
		internal override ServiceId CreateId()
		{
			return new FolderId();
		}

		/// <summary>
		/// Gets the folder the change applies to. Folder is null when ChangeType is equal to
		/// ChangeType.Delete. In that case, use the FolderId property to retrieve the Id of
		/// the folder that was deleted.
		/// </summary>
		// Token: 0x1700068E RID: 1678
		// (get) Token: 0x06001B93 RID: 7059 RVA: 0x0004997F File Offset: 0x0004897F
		public Folder Folder
		{
			get
			{
				return (Folder)base.ServiceObject;
			}
		}

		/// <summary>
		/// Gets the Id of the folder the change applies to.
		/// </summary>
		// Token: 0x1700068F RID: 1679
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x0004998C File Offset: 0x0004898C
		public FolderId FolderId
		{
			get
			{
				return (FolderId)base.Id;
			}
		}
	}
}
