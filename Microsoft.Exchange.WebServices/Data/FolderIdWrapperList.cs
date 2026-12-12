using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a list a abstracted folder Ids.
	/// </summary>
	// Token: 0x02000296 RID: 662
	internal class FolderIdWrapperList : IEnumerable<AbstractFolderIdWrapper>, IEnumerable
	{
		/// <summary>
		/// Adds the specified folder.
		/// </summary>
		/// <param name="folder">The folder.</param>
		// Token: 0x06001751 RID: 5969 RVA: 0x0003F7EF File Offset: 0x0003E7EF
		internal void Add(Folder folder)
		{
			this.ids.Add(new FolderWrapper(folder));
		}

		/// <summary>
		/// Adds the range.
		/// </summary>
		/// <param name="folders">The folders.</param>
		// Token: 0x06001752 RID: 5970 RVA: 0x0003F804 File Offset: 0x0003E804
		internal void AddRange(IEnumerable<Folder> folders)
		{
			if (folders != null)
			{
				foreach (Folder folder in folders)
				{
					this.Add(folder);
				}
			}
		}

		/// <summary>
		/// Adds the specified folder id.
		/// </summary>
		/// <param name="folderId">The folder id.</param>
		// Token: 0x06001753 RID: 5971 RVA: 0x0003F850 File Offset: 0x0003E850
		internal void Add(FolderId folderId)
		{
			this.ids.Add(new FolderIdWrapper(folderId));
		}

		/// <summary>
		/// Adds the range of folder ids.
		/// </summary>
		/// <param name="folderIds">The folder ids.</param>
		// Token: 0x06001754 RID: 5972 RVA: 0x0003F864 File Offset: 0x0003E864
		internal void AddRange(IEnumerable<FolderId> folderIds)
		{
			if (folderIds != null)
			{
				foreach (FolderId folderId in folderIds)
				{
					this.Add(folderId);
				}
			}
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="ewsNamesapce">The ews namesapce.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		// Token: 0x06001755 RID: 5973 RVA: 0x0003F8B0 File Offset: 0x0003E8B0
		internal void WriteToXml(EwsServiceXmlWriter writer, XmlNamespace ewsNamesapce, string xmlElementName)
		{
			if (this.Count > 0)
			{
				writer.WriteStartElement(ewsNamesapce, xmlElementName);
				foreach (AbstractFolderIdWrapper abstractFolderIdWrapper in this.ids)
				{
					abstractFolderIdWrapper.WriteToXml(writer);
				}
				writer.WriteEndElement();
			}
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001756 RID: 5974 RVA: 0x0003F91C File Offset: 0x0003E91C
		internal object InternalToJson(ExchangeService service)
		{
			List<object> list = new List<object>();
			foreach (AbstractFolderIdWrapper abstractFolderIdWrapper in this.ids)
			{
				list.Add(((IJsonSerializable)abstractFolderIdWrapper).ToJson(service));
			}
			return list.ToArray();
		}

		/// <summary>
		/// Gets the id count.
		/// </summary>
		/// <value>The count.</value>
		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001757 RID: 5975 RVA: 0x0003F984 File Offset: 0x0003E984
		internal int Count
		{
			get
			{
				return this.ids.Count;
			}
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Exchange.WebServices.Data.AbstractFolderIdWrapper" /> at the specified index.
		/// </summary>
		/// <param name="index">the index</param>
		// Token: 0x170005B0 RID: 1456
		internal AbstractFolderIdWrapper this[int index]
		{
			get
			{
				return this.ids[index];
			}
		}

		/// <summary>
		/// Validates list of folderIds against a specified request version.
		/// </summary>
		/// <param name="version">The version.</param>
		// Token: 0x06001759 RID: 5977 RVA: 0x0003F9A0 File Offset: 0x0003E9A0
		internal void Validate(ExchangeVersion version)
		{
			foreach (AbstractFolderIdWrapper abstractFolderIdWrapper in this.ids)
			{
				abstractFolderIdWrapper.Validate(version);
			}
		}

		/// <summary>
		/// Gets an enumerator that iterates through the elements of the collection.
		/// </summary>
		/// <returns>An IEnumerator for the collection.</returns>
		// Token: 0x0600175A RID: 5978 RVA: 0x0003F9F4 File Offset: 0x0003E9F4
		public IEnumerator<AbstractFolderIdWrapper> GetEnumerator()
		{
			return this.ids.GetEnumerator();
		}

		/// <summary>
		/// Gets an enumerator that iterates through the elements of the collection.
		/// </summary>
		/// <returns>An IEnumerator for the collection.</returns>
		// Token: 0x0600175B RID: 5979 RVA: 0x0003FA06 File Offset: 0x0003EA06
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.ids.GetEnumerator();
		}

		/// <summary>
		/// List of <see cref="T:Microsoft.Exchange.WebServices.Data.AbstractFolderIdWrapper" />.
		/// </summary>
		// Token: 0x04001351 RID: 4945
		private List<AbstractFolderIdWrapper> ids = new List<AbstractFolderIdWrapper>();
	}
}
