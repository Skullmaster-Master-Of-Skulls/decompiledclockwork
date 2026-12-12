using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Encapsulates information on the deleted occurrence of a recurring appointment.
	/// </summary>
	// Token: 0x0200004F RID: 79
	public class DeletedOccurrenceInfo : ComplexProperty
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.DeletedOccurrenceInfo" /> class.
		/// </summary>
		// Token: 0x0600038C RID: 908 RVA: 0x0000D29D File Offset: 0x0000C29D
		internal DeletedOccurrenceInfo()
		{
		}

		/// <summary>
		/// Tries to read element from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <returns>True if element was read.</returns>
		// Token: 0x0600038D RID: 909 RVA: 0x0000D2A8 File Offset: 0x0000C2A8
		internal override bool TryReadElementFromXml(EwsServiceXmlReader reader)
		{
			string localName;
			if ((localName = reader.LocalName) != null && localName == "Start")
			{
				this.originalStart = reader.ReadElementValueAsDateTime().Value;
				return true;
			}
			return false;
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="service"></param>
		// Token: 0x0600038E RID: 910 RVA: 0x0000D2E4 File Offset: 0x0000C2E4
		internal override void LoadFromJson(JsonObject jsonProperty, ExchangeService service)
		{
			if (jsonProperty.ContainsKey("Start"))
			{
				this.originalStart = service.ConvertUniversalDateTimeStringToLocalDateTime(jsonProperty.ReadAsString("Start")).Value;
			}
		}

		/// <summary>
		/// Gets the original start date and time of the deleted occurrence.
		/// </summary>
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000D31D File Offset: 0x0000C31D
		public DateTime OriginalStart
		{
			get
			{
				return this.originalStart;
			}
		}

		/// <summary>
		/// The original start date and time of the deleted occurrence.
		/// </summary>
		/// <remarks>
		/// The EWS schema contains a Start property for deleted occurrences but it's
		/// really the original start date and time of the occurrence.
		/// </remarks>
		// Token: 0x04000179 RID: 377
		private DateTime originalStart;
	}
}
