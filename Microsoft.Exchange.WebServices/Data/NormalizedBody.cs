using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the normalized body of an item - the HTML fragment representation of the body.
	/// </summary>
	// Token: 0x0200007C RID: 124
	public sealed class NormalizedBody : ComplexProperty
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.NormalizedBody" /> class.
		/// </summary>
		// Token: 0x06000593 RID: 1427 RVA: 0x00013444 File Offset: 0x00012444
		internal NormalizedBody()
		{
		}

		/// <summary>
		/// Defines an implicit conversion of NormalizedBody into a string.
		/// </summary>
		/// <param name="messageBody">The NormalizedBody to convert to a string.</param>
		/// <returns>A string containing the text of the UniqueBody.</returns>
		// Token: 0x06000594 RID: 1428 RVA: 0x0001344C File Offset: 0x0001244C
		public static implicit operator string(NormalizedBody messageBody)
		{
			EwsUtilities.ValidateParam(messageBody, "messageBody");
			return messageBody.Text;
		}

		/// <summary>
		/// Reads attributes from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x06000595 RID: 1429 RVA: 0x00013460 File Offset: 0x00012460
		internal override void ReadAttributesFromXml(EwsServiceXmlReader reader)
		{
			this.bodyType = reader.ReadAttributeValue<BodyType>("BodyType");
			string text = reader.ReadAttributeValue("IsTruncated");
			if (!string.IsNullOrEmpty(text))
			{
				this.isTruncated = bool.Parse(text);
			}
		}

		/// <summary>
		/// Reads text value from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x06000596 RID: 1430 RVA: 0x0001349E File Offset: 0x0001249E
		internal override void ReadTextValueFromXml(EwsServiceXmlReader reader)
		{
			this.text = reader.ReadValue();
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="jsonProperty">The json property.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06000597 RID: 1431 RVA: 0x000134AC File Offset: 0x000124AC
		internal override void LoadFromJson(JsonObject jsonProperty, ExchangeService service)
		{
			foreach (string text in jsonProperty.Keys)
			{
				string text2;
				if ((text2 = text) != null)
				{
					if (!(text2 == "BodyType"))
					{
						if (!(text2 == "IsTruncated"))
						{
							if (text2 == "Value")
							{
								this.text = jsonProperty.ReadAsString(text);
							}
						}
						else
						{
							this.isTruncated = jsonProperty.ReadAsBool(text);
						}
					}
					else
					{
						this.bodyType = jsonProperty.ReadEnumValue<BodyType>(text);
					}
				}
			}
		}

		/// <summary>
		/// Writes attributes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000598 RID: 1432 RVA: 0x00013554 File Offset: 0x00012554
		internal override void WriteAttributesToXml(EwsServiceXmlWriter writer)
		{
			writer.WriteAttributeValue("BodyType", this.BodyType);
		}

		/// <summary>
		/// Writes elements to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06000599 RID: 1433 RVA: 0x0001356C File Offset: 0x0001256C
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			if (!string.IsNullOrEmpty(this.Text))
			{
				writer.WriteValue(this.Text, "NormalizedBody");
			}
		}

		/// <summary>
		/// Serializes the property to a Json value.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x0600059A RID: 1434 RVA: 0x0001358C File Offset: 0x0001258C
		internal override object InternalToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.Add("BodyType", this.BodyType);
			jsonObject.Add("IsTruncated", this.IsTruncated);
			if (!string.IsNullOrEmpty(this.Text))
			{
				jsonObject.Add("Value", this.Text);
			}
			return jsonObject;
		}

		/// <summary>
		/// Gets the type of the normalized body's text.
		/// </summary>
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x0600059B RID: 1435 RVA: 0x000135E5 File Offset: 0x000125E5
		// (set) Token: 0x0600059C RID: 1436 RVA: 0x000135ED File Offset: 0x000125ED
		public BodyType BodyType
		{
			get
			{
				return this.bodyType;
			}
			internal set
			{
				this.bodyType = value;
			}
		}

		/// <summary>
		/// Gets the text of the normalized body.
		/// </summary>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600059D RID: 1437 RVA: 0x000135F6 File Offset: 0x000125F6
		// (set) Token: 0x0600059E RID: 1438 RVA: 0x000135FE File Offset: 0x000125FE
		public string Text
		{
			get
			{
				return this.text;
			}
			internal set
			{
				this.text = value;
			}
		}

		/// <summary>
		/// Gets whether the body is truncated.
		/// </summary>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x00013607 File Offset: 0x00012607
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001360F File Offset: 0x0001260F
		public bool IsTruncated
		{
			get
			{
				return this.isTruncated;
			}
			internal set
			{
				this.isTruncated = value;
			}
		}

		/// <summary>
		/// Returns a <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </summary>
		/// <returns>
		/// A <see cref="T:System.String" /> that represents the current <see cref="T:System.Object" />.
		/// </returns>
		// Token: 0x060005A1 RID: 1441 RVA: 0x00013618 File Offset: 0x00012618
		public override string ToString()
		{
			if (this.Text != null)
			{
				return this.Text;
			}
			return string.Empty;
		}

		// Token: 0x040001E2 RID: 482
		private BodyType bodyType;

		// Token: 0x040001E3 RID: 483
		private string text;

		// Token: 0x040001E4 RID: 484
		private bool isTruncated;
	}
}
