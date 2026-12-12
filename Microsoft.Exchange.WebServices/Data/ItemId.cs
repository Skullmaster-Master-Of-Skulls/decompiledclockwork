using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the Id of an Exchange item.
	/// </summary>
	// Token: 0x02000031 RID: 49
	public class ItemId : ServiceId, IJsonSerializable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ItemId" /> class.
		/// </summary>
		// Token: 0x06000246 RID: 582 RVA: 0x00009D6D File Offset: 0x00008D6D
		internal ItemId()
		{
		}

		/// <summary>
		/// Defines an implicit conversion between string and ItemId.
		/// </summary>
		/// <param name="uniqueId">The unique Id to convert to ItemId.</param>
		/// <returns>An ItemId initialized with the specified unique Id.</returns>
		// Token: 0x06000247 RID: 583 RVA: 0x00009D75 File Offset: 0x00008D75
		public static implicit operator ItemId(string uniqueId)
		{
			return new ItemId(uniqueId);
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000248 RID: 584 RVA: 0x00009D7D File Offset: 0x00008D7D
		internal override string GetXmlElementName()
		{
			return "ItemId";
		}

		/// <summary>
		/// Initializes a new instance of ItemId.
		/// </summary>
		/// <param name="uniqueId">The unique Id used to initialize the ItemId.</param>
		// Token: 0x06000249 RID: 585 RVA: 0x00009D84 File Offset: 0x00008D84
		public ItemId(string uniqueId)
			: base(uniqueId)
		{
		}
	}
}
