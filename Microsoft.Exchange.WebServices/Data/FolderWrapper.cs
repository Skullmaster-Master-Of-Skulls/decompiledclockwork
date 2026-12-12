using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a folder Id provided by a Folder object.
	/// </summary>
	// Token: 0x02000297 RID: 663
	internal class FolderWrapper : AbstractFolderIdWrapper
	{
		/// <summary>
		/// Initializes a new instance of FolderWrapper.
		/// </summary>
		/// <param name="folder">The Folder object provinding the Id.</param>
		// Token: 0x0600175D RID: 5981 RVA: 0x0003FA2B File Offset: 0x0003EA2B
		internal FolderWrapper(Folder folder)
		{
			EwsUtilities.Assert(folder != null, "FolderWrapper.ctor", "folder is null");
			EwsUtilities.Assert(!folder.IsNew, "FolderWrapper.ctor", "folder does not have an Id");
			this.folder = folder;
		}

		/// <summary>
		/// Obtains the Folder object associated with the wrapper.
		/// </summary>
		/// <returns>The Folder object associated with the wrapper.</returns>
		// Token: 0x0600175E RID: 5982 RVA: 0x0003FA68 File Offset: 0x0003EA68
		public override Folder GetFolder()
		{
			return this.folder;
		}

		/// <summary>
		/// Writes the Id encapsulated in the wrapper to XML.
		/// </summary>
		/// <param name="writer">The writer to write the Id to.</param>
		// Token: 0x0600175F RID: 5983 RVA: 0x0003FA70 File Offset: 0x0003EA70
		internal override void WriteToXml(EwsServiceXmlWriter writer)
		{
			this.folder.Id.WriteToXml(writer);
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001760 RID: 5984 RVA: 0x0003FA83 File Offset: 0x0003EA83
		internal override object InternalToJson(ExchangeService service)
		{
			return this.folder.Id.InternalToJson(service);
		}

		/// <summary>
		/// The Folder object providing the Id.
		/// </summary>
		// Token: 0x04001352 RID: 4946
		private Folder folder;
	}
}
