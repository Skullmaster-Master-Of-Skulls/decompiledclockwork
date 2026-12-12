using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the abstraction of a folder Id.
	/// </summary>
	// Token: 0x02000288 RID: 648
	internal abstract class AbstractFolderIdWrapper : IJsonSerializable
	{
		/// <summary>
		/// Obtains the Folder object associated with the wrapper.
		/// </summary>
		/// <returns>The Folder object associated with the wrapper.</returns>
		// Token: 0x060016F7 RID: 5879 RVA: 0x0003ED48 File Offset: 0x0003DD48
		public virtual Folder GetFolder()
		{
			return null;
		}

		/// <summary>
		/// Initializes a new instance of AbstractFolderIdWrapper.
		/// </summary>
		// Token: 0x060016F8 RID: 5880 RVA: 0x0003ED4B File Offset: 0x0003DD4B
		internal AbstractFolderIdWrapper()
		{
		}

		/// <summary>
		/// Writes the Id encapsulated in the wrapper to XML.
		/// </summary>
		/// <param name="writer">The writer to write the Id to.</param>
		// Token: 0x060016F9 RID: 5881
		internal abstract void WriteToXml(EwsServiceXmlWriter writer);

		/// <summary>
		/// Validates folderId against specified version.
		/// </summary>
		/// <param name="version">The version.</param>
		// Token: 0x060016FA RID: 5882 RVA: 0x0003ED53 File Offset: 0x0003DD53
		internal virtual void Validate(ExchangeVersion version)
		{
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x060016FB RID: 5883 RVA: 0x0003ED55 File Offset: 0x0003DD55
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			return this.InternalToJson(service);
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x060016FC RID: 5884
		internal abstract object InternalToJson(ExchangeService service);
	}
}
