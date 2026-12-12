using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the Id of a public folder item expressed in a specific format.
	/// </summary>
	// Token: 0x020002B2 RID: 690
	public class AlternatePublicFolderItemId : AlternatePublicFolderId
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AlternatePublicFolderItemId" /> class.
		/// </summary>
		// Token: 0x060018A9 RID: 6313 RVA: 0x00043515 File Offset: 0x00042515
		public AlternatePublicFolderItemId()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.AlternatePublicFolderItemId" /> class.
		/// </summary>
		/// <param name="format">The format in which the public folder item Id is expressed.</param>
		/// <param name="folderId">The Id of the parent public folder of the public folder item.</param>
		/// <param name="itemId">The Id of the public folder item.</param>
		// Token: 0x060018AA RID: 6314 RVA: 0x0004351D File Offset: 0x0004251D
		public AlternatePublicFolderItemId(IdFormat format, string folderId, string itemId)
			: base(format, folderId)
		{
			this.itemId = itemId;
		}

		/// <summary>
		/// The Id of the public folder item.
		/// </summary>
		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060018AB RID: 6315 RVA: 0x0004352E File Offset: 0x0004252E
		// (set) Token: 0x060018AC RID: 6316 RVA: 0x00043536 File Offset: 0x00042536
		public string ItemId
		{
			get
			{
				return this.itemId;
			}
			set
			{
				this.itemId = value;
			}
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x060018AD RID: 6317 RVA: 0x0004353F File Offset: 0x0004253F
		internal override string GetXmlElementName()
		{
			return "AlternatePublicFolderItemId";
		}

		/// <summary>
		/// Writes the attributes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x060018AE RID: 6318 RVA: 0x00043546 File Offset: 0x00042546
		internal override void WriteAttributesToXml(EwsServiceXmlWriter writer)
		{
			base.WriteAttributesToXml(writer);
			writer.WriteAttributeValue("ItemId", this.ItemId);
		}

		/// <summary>
		/// Creates a JSON representation of this object..
		/// </summary>
		/// <param name="jsonObject">The json object.</param>
		// Token: 0x060018AF RID: 6319 RVA: 0x00043560 File Offset: 0x00042560
		internal override void InternalToJson(JsonObject jsonObject)
		{
			base.InternalToJson(jsonObject);
			jsonObject.Add("ItemId", this.ItemId);
		}

		/// <summary>
		/// Loads the attributes from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060018B0 RID: 6320 RVA: 0x0004357A File Offset: 0x0004257A
		internal override void LoadAttributesFromXml(EwsServiceXmlReader reader)
		{
			base.LoadAttributesFromXml(reader);
			this.itemId = reader.ReadAttributeValue("ItemId");
		}

		/// <summary>
		/// Loads the attributes from json.
		/// </summary>
		/// <param name="responseObject">The response object.</param>
		// Token: 0x060018B1 RID: 6321 RVA: 0x00043594 File Offset: 0x00042594
		internal override void LoadAttributesFromJson(JsonObject responseObject)
		{
			base.LoadAttributesFromJson(responseObject);
			this.itemId = responseObject.ReadAsString("ItemId");
		}

		/// <summary>
		/// Schema type associated with AlternatePublicFolderItemId.
		/// </summary>
		// Token: 0x040013C7 RID: 5063
		internal new const string SchemaTypeName = "AlternatePublicFolderItemIdType";

		/// <summary>
		/// Item id.
		/// </summary>
		// Token: 0x040013C8 RID: 5064
		private string itemId;
	}
}
