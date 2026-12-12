using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the response to a folder items synchronization operation.
	/// </summary>
	// Token: 0x02000186 RID: 390
	public sealed class SyncFolderItemsResponse : SyncResponse<Item, ItemChange>
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.SyncFolderItemsResponse" /> class.
		/// </summary>
		/// <param name="propertySet">PropertySet from request.</param>
		// Token: 0x0600112B RID: 4395 RVA: 0x0003243E File Offset: 0x0003143E
		internal SyncFolderItemsResponse(PropertySet propertySet)
			: base(propertySet)
		{
		}

		/// <summary>
		/// Gets the name of the includes last in range XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x0600112C RID: 4396 RVA: 0x00032447 File Offset: 0x00031447
		internal override string GetIncludesLastInRangeXmlElementName()
		{
			return "IncludesLastItemInRange";
		}

		/// <summary>
		/// Creates an item change instance.
		/// </summary>
		/// <returns>ItemChange instance</returns>
		// Token: 0x0600112D RID: 4397 RVA: 0x0003244E File Offset: 0x0003144E
		internal override ItemChange CreateChangeInstance()
		{
			return new ItemChange();
		}

		/// <summary>
		/// Gets the name of the change element.
		/// </summary>
		/// <returns>Change element name.</returns>
		// Token: 0x0600112E RID: 4398 RVA: 0x00032455 File Offset: 0x00031455
		internal override string GetChangeElementName()
		{
			return "Item";
		}

		/// <summary>
		/// Gets the name of the change id element.
		/// </summary>
		/// <returns>Change id element name.</returns>
		// Token: 0x0600112F RID: 4399 RVA: 0x0003245C File Offset: 0x0003145C
		internal override string GetChangeIdElementName()
		{
			return "ItemId";
		}

		/// <summary>
		/// Gets a value indicating whether this request returns full or summary properties.
		/// </summary>
		/// <value>
		/// <c>true</c> if summary properties only; otherwise, <c>false</c>.
		/// </value>
		// Token: 0x17000398 RID: 920
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x00032463 File Offset: 0x00031463
		internal override bool SummaryPropertiesOnly
		{
			get
			{
				return true;
			}
		}
	}
}
