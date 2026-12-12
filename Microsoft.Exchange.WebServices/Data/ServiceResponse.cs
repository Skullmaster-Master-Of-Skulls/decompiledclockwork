using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents the standard response to an Exchange Web Services operation.
	/// </summary>
	// Token: 0x0200014B RID: 331
	[Serializable]
	public class ServiceResponse
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ServiceResponse" /> class.
		/// </summary>
		// Token: 0x0600101B RID: 4123 RVA: 0x0002F1EB File Offset: 0x0002E1EB
		internal ServiceResponse()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ServiceResponse" /> class.
		/// </summary>
		/// <param name="soapFaultDetails">The SOAP fault details.</param>
		// Token: 0x0600101C RID: 4124 RVA: 0x0002F20C File Offset: 0x0002E20C
		internal ServiceResponse(SoapFaultDetails soapFaultDetails)
		{
			this.result = ServiceResult.Error;
			this.errorCode = soapFaultDetails.ResponseCode;
			this.errorMessage = soapFaultDetails.FaultString;
			this.errorDetails = soapFaultDetails.ErrorDetails;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.ServiceResponse" /> class.
		/// This is intended to be used by unit tests to create a fake service error response
		/// </summary>
		/// <param name="responseCode">Response code</param>
		/// <param name="errorMessage">Detailed error message</param>
		// Token: 0x0600101D RID: 4125 RVA: 0x0002F260 File Offset: 0x0002E260
		internal ServiceResponse(ServiceError responseCode, string errorMessage)
		{
			this.result = ServiceResult.Error;
			this.errorCode = responseCode;
			this.errorMessage = errorMessage;
			this.errorDetails = null;
		}

		/// <summary>
		/// Loads response from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="xmlElementName">Name of the XML element.</param>
		// Token: 0x0600101E RID: 4126 RVA: 0x0002F29C File Offset: 0x0002E29C
		internal void LoadFromXml(EwsServiceXmlReader reader, string xmlElementName)
		{
			if (!reader.IsStartElement(XmlNamespace.Messages, xmlElementName))
			{
				reader.ReadStartElement(XmlNamespace.Messages, xmlElementName);
			}
			this.result = reader.ReadAttributeValue<ServiceResult>("ResponseClass");
			if (this.result == ServiceResult.Success || this.result == ServiceResult.Warning)
			{
				if (this.result == ServiceResult.Warning)
				{
					this.errorMessage = reader.ReadElementValue(XmlNamespace.Messages, "MessageText");
				}
				this.errorCode = reader.ReadElementValue<ServiceError>(XmlNamespace.Messages, "ResponseCode");
				if (this.result == ServiceResult.Warning)
				{
					reader.ReadElementValue<int>(XmlNamespace.Messages, "DescriptiveLinkKey");
				}
				if (this.BatchProcessingStopped)
				{
					do
					{
						reader.Read();
					}
					while (!reader.IsEndElement(XmlNamespace.Messages, xmlElementName));
				}
				else
				{
					this.ReadElementsFromXml(reader);
					reader.ReadEndElementIfNecessary(XmlNamespace.Messages, xmlElementName);
				}
			}
			else
			{
				this.errorMessage = reader.ReadElementValue(XmlNamespace.Messages, "MessageText");
				this.errorCode = reader.ReadElementValue<ServiceError>(XmlNamespace.Messages, "ResponseCode");
				reader.ReadElementValue<int>(XmlNamespace.Messages, "DescriptiveLinkKey");
				while (!reader.IsEndElement(XmlNamespace.Messages, xmlElementName))
				{
					reader.Read();
					if (reader.IsStartElement() && !this.LoadExtraErrorDetailsFromXml(reader, reader.LocalName))
					{
						reader.SkipCurrentElement();
					}
				}
			}
			this.MapErrorCodeToErrorMessage();
			this.Loaded();
		}

		/// <summary>
		/// Loads from json.
		/// </summary>
		/// <param name="responseObject">The response object.</param>
		/// <param name="service">The service.</param>
		// Token: 0x0600101F RID: 4127 RVA: 0x0002F3B8 File Offset: 0x0002E3B8
		internal void LoadFromJson(JsonObject responseObject, ExchangeService service)
		{
			this.result = (ServiceResult)Enum.Parse(typeof(ServiceResult), responseObject.ReadAsString("ResponseClass"));
			this.errorCode = (ServiceError)Enum.Parse(typeof(ServiceError), responseObject.ReadAsString("ResponseCode"));
			if (this.result == ServiceResult.Warning || this.result == ServiceResult.Error)
			{
				this.errorMessage = responseObject.ReadAsString("MessageText");
			}
			if ((this.result == ServiceResult.Success || this.result == ServiceResult.Warning) && !this.BatchProcessingStopped)
			{
				this.ReadElementsFromJson(responseObject, service);
			}
			this.MapErrorCodeToErrorMessage();
			this.Loaded();
		}

		/// <summary>
		/// Parses the message XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x06001020 RID: 4128 RVA: 0x0002F460 File Offset: 0x0002E460
		private void ParseMessageXml(EwsServiceXmlReader reader)
		{
			do
			{
				reader.Read();
				string localName;
				if (reader.IsStartElement() && (localName = reader.LocalName) != null)
				{
					if (!(localName == "Value"))
					{
						if (!(localName == "FieldURI"))
						{
							if (!(localName == "IndexedFieldURI"))
							{
								if (localName == "ExtendedFieldURI")
								{
									ExtendedPropertyDefinition extendedPropertyDefinition = new ExtendedPropertyDefinition();
									extendedPropertyDefinition.LoadFromXml(reader);
									this.errorProperties.Add(extendedPropertyDefinition);
								}
							}
							else
							{
								this.errorProperties.Add(new IndexedPropertyDefinition(reader.ReadAttributeValue("FieldURI"), reader.ReadAttributeValue("FieldIndex")));
							}
						}
						else
						{
							this.errorProperties.Add(ServiceObjectSchema.FindPropertyDefinition(reader.ReadAttributeValue("FieldURI")));
						}
					}
					else
					{
						this.errorDetails.Add(reader.ReadAttributeValue("Name"), reader.ReadElementValue());
					}
				}
			}
			while (!reader.IsEndElement(XmlNamespace.Messages, "MessageXml"));
		}

		/// <summary>
		/// Called when the response has been loaded from XML.
		/// </summary>
		// Token: 0x06001021 RID: 4129 RVA: 0x0002F54E File Offset: 0x0002E54E
		internal virtual void Loaded()
		{
		}

		/// <summary>
		/// Called after the response has been loaded from XML in order to map error codes to "better" error messages.
		/// </summary>
		// Token: 0x06001022 RID: 4130 RVA: 0x0002F550 File Offset: 0x0002E550
		internal void MapErrorCodeToErrorMessage()
		{
			if (this.ErrorCode == ServiceError.ErrorIrresolvableConflict)
			{
				this.ErrorMessage = Strings.ItemIsOutOfDate;
			}
		}

		/// <summary>
		/// Reads response elements from XML.
		/// </summary>
		/// <param name="reader">The reader.</param>
		// Token: 0x06001023 RID: 4131 RVA: 0x0002F56F File Offset: 0x0002E56F
		internal virtual void ReadElementsFromXml(EwsServiceXmlReader reader)
		{
		}

		/// <summary>
		/// Reads response elements from Json.
		/// </summary>
		/// <param name="responseObject">The response object.</param>
		/// <param name="service">The service.</param>
		// Token: 0x06001024 RID: 4132 RVA: 0x0002F571 File Offset: 0x0002E571
		internal virtual void ReadElementsFromJson(JsonObject responseObject, ExchangeService service)
		{
		}

		/// <summary>
		/// Loads extra error details from XML
		/// </summary>
		/// <param name="reader">The reader.</param>
		/// <param name="xmlElementName">The current element name of the extra error details.</param>
		/// <returns>True if the expected extra details is loaded; 
		/// False if the element name does not match the expected element. </returns>
		// Token: 0x06001025 RID: 4133 RVA: 0x0002F573 File Offset: 0x0002E573
		internal virtual bool LoadExtraErrorDetailsFromXml(EwsServiceXmlReader reader, string xmlElementName)
		{
			if (reader.IsStartElement(XmlNamespace.Messages, "MessageXml") && !reader.IsEmptyElement)
			{
				this.ParseMessageXml(reader);
				return true;
			}
			return false;
		}

		/// <summary>
		/// Throws a ServiceResponseException if this response has its Result property set to Error.
		/// </summary>
		// Token: 0x06001026 RID: 4134 RVA: 0x0002F595 File Offset: 0x0002E595
		internal void ThrowIfNecessary()
		{
			this.InternalThrowIfNecessary();
		}

		/// <summary>
		/// Internal method that throws a ServiceResponseException if this response has its Result property set to Error.
		/// </summary>
		// Token: 0x06001027 RID: 4135 RVA: 0x0002F59D File Offset: 0x0002E59D
		internal virtual void InternalThrowIfNecessary()
		{
			if (this.Result == ServiceResult.Error)
			{
				throw new ServiceResponseException(this);
			}
		}

		/// <summary>
		/// Gets a value indicating whether a batch request stopped processing before the end.
		/// </summary>
		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x0002F5AF File Offset: 0x0002E5AF
		internal bool BatchProcessingStopped
		{
			get
			{
				return this.result == ServiceResult.Warning && this.errorCode == ServiceError.ErrorBatchProcessingStopped;
			}
		}

		/// <summary>
		/// Gets the result associated with this response.
		/// </summary>
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0002F5C6 File Offset: 0x0002E5C6
		public ServiceResult Result
		{
			get
			{
				return this.result;
			}
		}

		/// <summary>
		/// Gets the error code associated with this response.
		/// </summary>
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0002F5CE File Offset: 0x0002E5CE
		public ServiceError ErrorCode
		{
			get
			{
				return this.errorCode;
			}
		}

		/// <summary>
		/// Gets a detailed error message associated with the response. If Result is set to Success, ErrorMessage returns null.
		/// ErrorMessage is localized according to the PreferredCulture property of the ExchangeService object that
		/// was used to call the method that generated the response.
		/// </summary>
		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0002F5D6 File Offset: 0x0002E5D6
		// (set) Token: 0x0600102C RID: 4140 RVA: 0x0002F5DE File Offset: 0x0002E5DE
		public string ErrorMessage
		{
			get
			{
				return this.errorMessage;
			}
			internal set
			{
				this.errorMessage = value;
			}
		}

		/// <summary>
		/// Gets error details associated with the response. If Result is set to Success, ErrorDetailsDictionary returns null.
		/// Error details will only available for some error codes. For example, when error code is ErrorRecurrenceHasNoOccurrence, 
		/// the ErrorDetailsDictionary will contain keys for EffectiveStartDate and EffectiveEndDate.
		/// </summary>
		/// <value>The error details dictionary.</value>
		// Token: 0x17000351 RID: 849
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0002F5E7 File Offset: 0x0002E5E7
		public IDictionary<string, string> ErrorDetails
		{
			get
			{
				return this.errorDetails;
			}
		}

		/// <summary>
		/// Gets information about property errors associated with the response. If Result is set to Success, ErrorProperties returns null.
		/// ErrorProperties is only available for some error codes. For example, when the error code is ErrorInvalidPropertyForOperation,
		/// ErrorProperties will contain the definition of the property that was invalid for the request.
		/// </summary>
		/// <value>The error properties list.</value>
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x0002F5EF File Offset: 0x0002E5EF
		public Collection<PropertyDefinitionBase> ErrorProperties
		{
			get
			{
				return this.errorProperties;
			}
		}

		// Token: 0x04000989 RID: 2441
		private ServiceResult result;

		// Token: 0x0400098A RID: 2442
		private ServiceError errorCode;

		// Token: 0x0400098B RID: 2443
		private string errorMessage;

		// Token: 0x0400098C RID: 2444
		private Dictionary<string, string> errorDetails = new Dictionary<string, string>();

		// Token: 0x0400098D RID: 2445
		private Collection<PropertyDefinitionBase> errorProperties = new Collection<PropertyDefinitionBase>();
	}
}
