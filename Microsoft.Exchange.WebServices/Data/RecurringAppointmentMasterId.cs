using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the Id of an occurrence of a recurring appointment.
	/// </summary>
	// Token: 0x02000088 RID: 136
	public sealed class RecurringAppointmentMasterId : ItemId
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.RecurringAppointmentMasterId" /> class.
		/// </summary>
		/// <param name="occurrenceId">The Id of an occurrence in the recurring series.</param>
		// Token: 0x06000610 RID: 1552 RVA: 0x00014C4B File Offset: 0x00013C4B
		public RecurringAppointmentMasterId(string occurrenceId)
			: base(occurrenceId)
		{
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06000611 RID: 1553 RVA: 0x00014C54 File Offset: 0x00013C54
		internal override string GetXmlElementName()
		{
			return "RecurringMasterItemId";
		}

		/// <summary>
		/// Writes attributes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000612 RID: 1554 RVA: 0x00014C5B File Offset: 0x00013C5B
		internal override void WriteAttributesToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteAttributeValue("OccurrenceId", base.UniqueId);
			writer.WriteAttributeValue("ChangeKey", base.ChangeKey);
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="service"></param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06000613 RID: 1555 RVA: 0x00014C80 File Offset: 0x00013C80
		internal override object InternalToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.AddTypeParameter(this.GetXmlElementName());
			jsonObject.Add("OccurrenceId", base.UniqueId);
			jsonObject.Add("ChangeKey", base.ChangeKey);
			return jsonObject;
		}
	}
}
