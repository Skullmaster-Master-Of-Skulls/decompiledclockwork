using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a collection of folder Ids.
	/// </summary>
	// Token: 0x02000061 RID: 97
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class FolderIdCollection : ComplexPropertyCollection<FolderId>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.FolderIdCollection" /> class.
		/// </summary>
		// Token: 0x06000457 RID: 1111 RVA: 0x0000FED1 File Offset: 0x0000EED1
		internal FolderIdCollection()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.FolderIdCollection" /> class.
		/// </summary>
		/// <param name="folderIds">The folder ids to include.</param>
		// Token: 0x06000458 RID: 1112 RVA: 0x0000FEE4 File Offset: 0x0000EEE4
		internal FolderIdCollection(IEnumerable<FolderId> folderIds)
		{
			if (folderIds != null)
			{
				folderIds.ForEach<FolderId>(delegate(FolderId folderId)
				{
					base.InternalAdd(folderId);
				});
			}
		}

		/// <summary>
		/// Creates the complex property.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>FolderId.</returns>
		// Token: 0x06000459 RID: 1113 RVA: 0x0000FF13 File Offset: 0x0000EF13
		internal override FolderId CreateComplexProperty(string xmlElementName)
		{
			return new FolderId();
		}

		/// <summary>
		/// Creates the default complex property.
		/// </summary>
		/// <returns>FolderId.</returns>
		// Token: 0x0600045A RID: 1114 RVA: 0x0000FF1A File Offset: 0x0000EF1A
		internal override FolderId CreateDefaultComplexProperty()
		{
			return new FolderId();
		}

		/// <summary>
		/// Gets the name of the collection item XML element.
		/// </summary>
		/// <param name="complexProperty">The complex property.</param>
		/// <returns>XML element name.</returns>
		// Token: 0x0600045B RID: 1115 RVA: 0x0000FF21 File Offset: 0x0000EF21
		internal override string GetCollectionItemXmlElementName(FolderId complexProperty)
		{
			return complexProperty.GetXmlElementName();
		}

		/// <summary>
		/// Adds a folder Id to the collection.
		/// </summary>
		/// <param name="folderId">The folder Id to add.</param>
		// Token: 0x0600045C RID: 1116 RVA: 0x0000FF29 File Offset: 0x0000EF29
		public void Add(FolderId folderId)
		{
			EwsUtilities.ValidateParam(folderId, "folderId");
			if (base.Contains(folderId))
			{
				throw new ArgumentException(Strings.IdAlreadyInList, "folderId");
			}
			base.InternalAdd(folderId);
		}

		/// <summary>
		/// Adds a well-known folder to the collection.
		/// </summary>
		/// <param name="folderName">The well known folder to add.</param>
		/// <returns>A FolderId encapsulating the specified Id.</returns>
		// Token: 0x0600045D RID: 1117 RVA: 0x0000FF5C File Offset: 0x0000EF5C
		public FolderId Add(WellKnownFolderName folderName)
		{
			if (base.Contains(folderName))
			{
				throw new ArgumentException(Strings.IdAlreadyInList, "folderName");
			}
			FolderId folderId = new FolderId(folderName);
			base.InternalAdd(folderId);
			return folderId;
		}

		/// <summary>
		/// Clears the collection.
		/// </summary>
		// Token: 0x0600045E RID: 1118 RVA: 0x0000FF9B File Offset: 0x0000EF9B
		public void Clear()
		{
			base.InternalClear();
		}

		/// <summary>
		/// Removes the folder Id at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index of the folder Id to remove.</param>
		// Token: 0x0600045F RID: 1119 RVA: 0x0000FFA3 File Offset: 0x0000EFA3
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= base.Count)
			{
				throw new ArgumentOutOfRangeException("index", Strings.IndexIsOutOfRange);
			}
			base.InternalRemoveAt(index);
		}

		/// <summary>
		/// Removes the specified folder Id from the collection.
		/// </summary>
		/// <param name="folderId">The folder Id to remove from the collection.</param>
		/// <returns>True if the folder id was successfully removed from the collection, false otherwise.</returns>
		// Token: 0x06000460 RID: 1120 RVA: 0x0000FFCE File Offset: 0x0000EFCE
		public bool Remove(FolderId folderId)
		{
			EwsUtilities.ValidateParam(folderId, "folderId");
			return base.InternalRemove(folderId);
		}

		/// <summary>
		/// Removes the specified well-known folder from the collection.
		/// </summary>
		/// <param name="folderName">The well-knwon folder to remove from the collection.</param>
		/// <returns>True if the well-known folder was successfully removed from the collection, false otherwise.</returns>
		// Token: 0x06000461 RID: 1121 RVA: 0x0000FFE2 File Offset: 0x0000EFE2
		public bool Remove(WellKnownFolderName folderName)
		{
			return base.InternalRemove(folderName);
		}
	}
}
