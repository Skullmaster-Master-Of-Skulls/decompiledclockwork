using System;
using System.Linq;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents response object property defintion.
	/// </summary>
	// Token: 0x020002D9 RID: 729
	internal sealed class ResponseObjectsPropertyDefinition : PropertyDefinition
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ResponseObjectsPropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="version">The version.</param>
		// Token: 0x060019D5 RID: 6613 RVA: 0x00046350 File Offset: 0x00045350
		internal ResponseObjectsPropertyDefinition(string xmlElementName, string uri, ExchangeVersion version)
			: base(xmlElementName, uri, version)
		{
		}

		/// <summary>
		/// Loads from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="propertyBag">The property bag.</param>
		// Token: 0x060019D6 RID: 6614 RVA: 0x0004635C File Offset: 0x0004535C
		internal sealed override void LoadPropertyValueFromXml(EwsServiceXmlReader reader, PropertyBag propertyBag)
		{
			ResponseActions responseActions = ResponseActions.None;
			reader.EnsureCurrentNodeIsStartElement(XmlNamespace.Types, base.XmlElementName);
			if (!reader.IsEmptyElement)
			{
				do
				{
					reader.Read();
					if (reader.IsStartElement())
					{
						responseActions |= ResponseObjectsPropertyDefinition.GetResponseAction(reader.LocalName);
					}
				}
				while (!reader.IsEndElement(XmlNamespace.Types, base.XmlElementName));
			}
			propertyBag[this] = responseActions;
		}

		/// <summary>
		/// Loads the property value from json.
		/// </summary>
		/// <param name="value">The JSON value.  Can be a JsonObject, string, number, bool, array, or null.</param>
		/// <param name="service">The service.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <remarks>
		/// The ResponseActions collection is returned as an array of values of derived ResponseObject types. For example:
		/// "ResponseObjects" : [ { "__type" : "CancelCalendarItem:#Exchange" }, { "__type" : "ForwardItem:#Exchange" } ]
		/// </remarks>
		// Token: 0x060019D7 RID: 6615 RVA: 0x000463B8 File Offset: 0x000453B8
		internal override void LoadPropertyValueFromJson(object value, ExchangeService service, PropertyBag propertyBag)
		{
			ResponseActions responseActions = ResponseActions.None;
			object[] array = value as object[];
			if (array != null)
			{
				foreach (JsonObject jsonObject in array.OfType<JsonObject>())
				{
					if (jsonObject.HasTypeProperty())
					{
						string text = jsonObject.ReadTypeString();
						if (!string.IsNullOrEmpty(text))
						{
							responseActions |= ResponseObjectsPropertyDefinition.GetResponseAction(text);
						}
					}
				}
			}
			propertyBag[this] = responseActions;
		}

		/// <summary>
		/// Gets the response action.
		/// </summary>
		/// <param name="responseActionString">The response action string.</param>
		/// <returns></returns>
		// Token: 0x060019D8 RID: 6616 RVA: 0x0004643C File Offset: 0x0004543C
		private static ResponseActions GetResponseAction(string responseActionString)
		{
			ResponseActions responseActions = ResponseActions.None;
			switch (responseActionString)
			{
			case "AcceptItem":
				responseActions = ResponseActions.Accept;
				break;
			case "TentativelyAcceptItem":
				responseActions = ResponseActions.TentativelyAccept;
				break;
			case "DeclineItem":
				responseActions = ResponseActions.Decline;
				break;
			case "ReplyToItem":
				responseActions = ResponseActions.Reply;
				break;
			case "ForwardItem":
				responseActions = ResponseActions.Forward;
				break;
			case "ReplyAllToItem":
				responseActions = ResponseActions.ReplyAll;
				break;
			case "CancelCalendarItem":
				responseActions = ResponseActions.Cancel;
				break;
			case "RemoveItem":
				responseActions = ResponseActions.RemoveFromCalendar;
				break;
			case "SuppressReadReceipt":
				responseActions = ResponseActions.SuppressReadReceipt;
				break;
			case "PostReplyItem":
				responseActions = ResponseActions.PostReply;
				break;
			}
			return responseActions;
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="isUpdateOperation">Indicates whether the context is an update operation.</param>
		// Token: 0x060019D9 RID: 6617 RVA: 0x0004655D File Offset: 0x0004555D
		internal override void WritePropertyValueToXml(EwsServiceXmlWriter writer, PropertyBag propertyBag, bool isUpdateOperation)
		{
		}

		/// <summary>
		/// Writes the json value.
		/// </summary>
		/// <param name="jsonObject">The json object.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="service">The service.</param>
		/// <param name="isUpdateOperation">if set to <c>true</c> [is update operation].</param>
		// Token: 0x060019DA RID: 6618 RVA: 0x0004655F File Offset: 0x0004555F
		internal override void WriteJsonValue(JsonObject jsonObject, PropertyBag propertyBag, ExchangeService service, bool isUpdateOperation)
		{
		}

		/// <summary>
		/// Gets a value indicating whether this property definition is for a nullable type (ref, int?, bool?...).
		/// </summary>
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x00046561 File Offset: 0x00045561
		internal override bool IsNullable
		{
			get
			{
				return false;
			}
		}

		/// <summary>
		/// Gets the property type.
		/// </summary>
		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060019DC RID: 6620 RVA: 0x00046564 File Offset: 0x00045564
		public override Type Type
		{
			get
			{
				return typeof(ResponseActions);
			}
		}
	}
}
