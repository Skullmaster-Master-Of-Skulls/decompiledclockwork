using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the response to an individual folder retrieval operation.
	/// </summary>
	// Token: 0x02000169 RID: 361
	public sealed class GetFolderResponse : ServiceResponse
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.GetFolderResponse" /> class.
		/// </summary>
		/// <param name="folder">The folder.</param>
		/// <param name="propertySet">The property set from the request.</param>
		// Token: 0x060010AF RID: 4271 RVA: 0x000311EA File Offset: 0x000301EA
		internal GetFolderResponse(Folder folder, PropertySet propertySet)
		{
			this.folder = folder;
			this.propertySet = propertySet;
			EwsUtilities.Assert(this.propertySet != null, "GetFolderResponse.ctor", "PropertySet should not be null");
		}

		/// <summary>
		/// Reads response elements from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x060010B0 RID: 4272 RVA: 0x0003121C File Offset: 0x0003021C
		internal override void ReadElementsFromXml(EwsServiceXmlReader reader)
		{
			base.ReadElementsFromXml(reader);
			List<Folder> list = reader.ReadServiceObjectsCollectionFromXml<Folder>("Folders", new GetObjectInstanceDelegate<Folder>(this.GetObjectInstance), true, this.propertySet, false);
			this.folder = list[0];
		}

		/// <summary>
		/// Reads response elements from Json.
		/// </summary>
		/// <param name="responseObject">The response object.</param>
		/// <param name="service">The service.</param>
		// Token: 0x060010B1 RID: 4273 RVA: 0x00031260 File Offset: 0x00030260
		internal override void ReadElementsFromJson(JsonObject responseObject, ExchangeService service)
		{
			base.ReadElementsFromJson(responseObject, service);
			List<Folder> list = new EwsServiceJsonReader(service).ReadServiceObjectsCollectionFromJson<Folder>(responseObject, "Folders", new GetObjectInstanceDelegate<Folder>(this.GetObjectInstance), true, this.propertySet, false);
			this.folder = list[0];
		}

		/// <summary>
		/// Gets the folder instance.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <returns>Folder.</returns>
		// Token: 0x060010B2 RID: 4274 RVA: 0x000312A8 File Offset: 0x000302A8
		private Folder GetObjectInstance(ExchangeService service, string xmlElementName)
		{
			if (this.Folder != null)
			{
				return this.Folder;
			}
			return EwsUtilities.CreateEwsObjectFromXmlElementName<Folder>(service, xmlElementName);
		}

		/// <summary>
		/// Gets the folder that was retrieved.
		/// </summary>
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x000312C0 File Offset: 0x000302C0
		public Folder Folder
		{
			get
			{
				return this.folder;
			}
		}

		// Token: 0x040009C0 RID: 2496
		private Folder folder;

		// Token: 0x040009C1 RID: 2497
		private PropertySet propertySet;
	}
}
