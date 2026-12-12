using System;
using System.ComponentModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the base view class for search operations.
	/// </summary>
	// Token: 0x020002F2 RID: 754
	[EditorBrowsable(EditorBrowsableState.Never)]
	public abstract class ViewBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ViewBase" /> class.
		/// </summary>
		// Token: 0x06001A8C RID: 6796 RVA: 0x00047FF4 File Offset: 0x00046FF4
		internal ViewBase()
		{
		}

		/// <summary>
		/// Validates this view.
		/// </summary>
		/// <param name="request">The request using this view.</param>
		// Token: 0x06001A8D RID: 6797 RVA: 0x00047FFC File Offset: 0x00046FFC
		internal virtual void InternalValidate(ServiceRequestBase request)
		{
			if (this.PropertySet != null)
			{
				this.PropertySet.InternalValidate();
				this.PropertySet.ValidateForRequest(request, true);
			}
		}

		/// <summary>
		/// Writes this view to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001A8E RID: 6798 RVA: 0x00048020 File Offset: 0x00047020
		internal virtual void InternalWriteViewToXml(EwsServiceXmlWriter writer)
		{
			int? maxEntriesReturned = this.GetMaxEntriesReturned();
			if (maxEntriesReturned != null)
			{
				writer.WriteAttributeValue("MaxEntriesReturned", maxEntriesReturned.Value);
			}
		}

		/// <summary>
		/// Writes the search settings to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="groupBy">The group by clause.</param>
		// Token: 0x06001A8F RID: 6799
		internal abstract void InternalWriteSearchSettingsToXml(EwsServiceXmlWriter writer, Grouping groupBy);

		/// <summary>
		/// Writes OrderBy property to XML.
		/// </summary>
		/// <param name="writer">The writer</param>
		// Token: 0x06001A90 RID: 6800
		internal abstract void WriteOrderByToXml(EwsServiceXmlWriter writer);

		/// <summary>
		/// Gets the name of the view XML element.
		/// </summary>
		/// <returns>XML element name.</returns>
		// Token: 0x06001A91 RID: 6801
		internal abstract string GetViewXmlElementName();

		/// <summary>
		/// Gets the name of the view json type.
		/// </summary>
		/// <returns></returns>
		// Token: 0x06001A92 RID: 6802 RVA: 0x00048054 File Offset: 0x00047054
		internal virtual string GetViewJsonTypeName()
		{
			return this.GetViewXmlElementName();
		}

		/// <summary>
		/// Gets the maximum number of items or folders the search operation should return.
		/// </summary>
		/// <returns>The maximum number of items or folders that should be returned by the search operation.</returns>
		// Token: 0x06001A93 RID: 6803
		internal abstract int? GetMaxEntriesReturned();

		/// <summary>
		/// Gets the type of service object this view applies to.
		/// </summary>
		/// <returns>A ServiceObjectType value.</returns>
		// Token: 0x06001A94 RID: 6804
		internal abstract ServiceObjectType GetServiceObjectType();

		/// <summary>
		/// Writes the attributes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001A95 RID: 6805
		internal abstract void WriteAttributesToXml(EwsServiceXmlWriter writer);

		/// <summary>
		/// Adds the json properties.
		/// </summary>
		/// <param name="jsonRequest">The json request.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06001A96 RID: 6806
		internal abstract void AddJsonProperties(JsonObject jsonRequest, ExchangeService service);

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="groupBy">The group by clause.</param>
		// Token: 0x06001A97 RID: 6807 RVA: 0x0004805C File Offset: 0x0004705C
		internal virtual void WriteToXml(EwsServiceXmlWriter writer, Grouping groupBy)
		{
			this.GetPropertySetOrDefault().WriteToXml(writer, this.GetServiceObjectType());
			writer.WriteStartElement(XmlNamespace.Messages, this.GetViewXmlElementName());
			this.InternalWriteViewToXml(writer);
			writer.WriteEndElement();
			this.InternalWriteSearchSettingsToXml(writer, groupBy);
		}

		/// <summary>
		/// Writes the shape to json.
		/// </summary>
		/// <param name="jsonRequest">The json request.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06001A98 RID: 6808 RVA: 0x00048092 File Offset: 0x00047092
		internal void WriteShapeToJson(JsonObject jsonRequest, ExchangeService service)
		{
			this.GetPropertySetOrDefault().WriteGetShapeToJson(jsonRequest, service, this.GetServiceObjectType());
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x06001A99 RID: 6809 RVA: 0x000480A8 File Offset: 0x000470A8
		internal object WritePagingToJson(ExchangeService service)
		{
			JsonObject jsonObject = new JsonObject();
			jsonObject.AddTypeParameter(this.GetViewJsonTypeName());
			this.InternalWritePagingToJson(jsonObject, service);
			return jsonObject;
		}

		/// <summary>
		/// Internals the write paging to json.
		/// </summary>
		/// <param name="jsonView">The json view.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06001A9A RID: 6810 RVA: 0x000480D0 File Offset: 0x000470D0
		internal virtual void InternalWritePagingToJson(JsonObject jsonView, ExchangeService service)
		{
			int? maxEntriesReturned = this.GetMaxEntriesReturned();
			if (maxEntriesReturned != null)
			{
				jsonView.Add("MaxEntriesReturned", maxEntriesReturned.Value);
			}
		}

		/// <summary>
		/// Writes the grouping to json.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="groupBy">The group by.</param>
		/// <returns></returns>
		// Token: 0x06001A9B RID: 6811
		internal abstract object WriteGroupingToJson(ExchangeService service, Grouping groupBy);

		/// <summary>
		/// Gets the property set or the default.
		/// </summary>
		/// <returns>PropertySet</returns>
		// Token: 0x06001A9C RID: 6812 RVA: 0x000480FF File Offset: 0x000470FF
		internal PropertySet GetPropertySetOrDefault()
		{
			return this.PropertySet ?? PropertySet.FirstClassProperties;
		}

		/// <summary>
		/// Gets or sets the property set. PropertySet determines which properties will be loaded on found items. If PropertySet is null,
		/// all first class properties are loaded on found items.
		/// </summary>
		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x00048110 File Offset: 0x00047110
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x00048118 File Offset: 0x00047118
		public PropertySet PropertySet
		{
			get
			{
				return this.propertySet;
			}
			set
			{
				this.propertySet = value;
			}
		}

		// Token: 0x0400141D RID: 5149
		private PropertySet propertySet;
	}
}
