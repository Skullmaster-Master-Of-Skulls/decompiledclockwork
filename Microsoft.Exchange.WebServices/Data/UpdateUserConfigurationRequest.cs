using System;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a UpdateUserConfiguration request.
	/// </summary>
	// Token: 0x0200014A RID: 330
	internal class UpdateUserConfigurationRequest : MultiResponseServiceRequest<ServiceResponse>, IJsonSerializable
	{
		/// <summary>
		/// Validate request.
		/// </summary>
		// Token: 0x0600100F RID: 4111 RVA: 0x0002F154 File Offset: 0x0002E154
		internal override void Validate()
		{
			base.Validate();
			EwsUtilities.ValidateParam(this.userConfiguration, "userConfiguration");
		}

		/// <summary>
		/// Creates the service response.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <param name="responseIndex">Index of the response.</param>
		/// <returns>Service response.</returns>
		// Token: 0x06001010 RID: 4112 RVA: 0x0002F16C File Offset: 0x0002E16C
		internal override ServiceResponse CreateServiceResponse(ExchangeService service, int responseIndex)
		{
			return new ServiceResponse();
		}

		/// <summary>
		/// Gets the request version.
		/// </summary>
		/// <returns>Earliest Exchange version in which this request is supported.</returns>
		// Token: 0x06001011 RID: 4113 RVA: 0x0002F173 File Offset: 0x0002E173
		internal override ExchangeVersion GetMinimumRequiredServerVersion()
		{
			return ExchangeVersion.Exchange2010;
		}

		/// <summary>
		/// Gets the expected response message count.
		/// </summary>
		/// <returns>Number of expected response messages.</returns>
		// Token: 0x06001012 RID: 4114 RVA: 0x0002F176 File Offset: 0x0002E176
		internal override int GetExpectedResponseMessageCount()
		{
			return 1;
		}

		/// <summary>
		/// Gets the name of the XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06001013 RID: 4115 RVA: 0x0002F179 File Offset: 0x0002E179
		internal override string GetXmlElementName()
		{
			return "UpdateUserConfiguration";
		}

		/// <summary>
		/// Gets the name of the response XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06001014 RID: 4116 RVA: 0x0002F180 File Offset: 0x0002E180
		internal override string GetResponseXmlElementName()
		{
			return "UpdateUserConfigurationResponse";
		}

		/// <summary>
		/// Gets the name of the response message XML element.
		/// </summary>
		/// <returns>XML element name,</returns>
		// Token: 0x06001015 RID: 4117 RVA: 0x0002F187 File Offset: 0x0002E187
		internal override string GetResponseMessageXmlElementName()
		{
			return "UpdateUserConfigurationResponseMessage";
		}

		/// <summary>
		/// Writes XML elements.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x06001016 RID: 4118 RVA: 0x0002F18E File Offset: 0x0002E18E
		internal override void WriteElementsToXml(EwsServiceXmlWriter writer)
		{
			this.userConfiguration.WriteToXml(writer, XmlNamespace.Messages, "UserConfiguration");
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.UpdateUserConfigurationRequest" /> class.
		/// </summary>
		/// <param name="service">The service.</param>
		// Token: 0x06001017 RID: 4119 RVA: 0x0002F1A2 File Offset: 0x0002E1A2
		internal UpdateUserConfigurationRequest(ExchangeService service)
			: base(service, ServiceErrorHandling.ThrowOnError)
		{
		}

		/// <summary>
		/// Gets or sets the user configuration.
		/// </summary>
		/// <value>The user configuration.</value>
		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x0002F1AC File Offset: 0x0002E1AC
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x0002F1B4 File Offset: 0x0002E1B4
		public UserConfiguration UserConfiguration
		{
			get
			{
				return this.userConfiguration;
			}
			set
			{
				this.userConfiguration = value;
			}
		}

		/// <summary>
		/// Creates a JSON representation of this object.
		/// </summary>
		/// <param name="service">The service.</param>
		/// <returns>
		/// A Json value (either a JsonObject, an array of Json values, or a Json primitive)
		/// </returns>
		// Token: 0x0600101A RID: 4122 RVA: 0x0002F1C0 File Offset: 0x0002E1C0
		object IJsonSerializable.ToJson(ExchangeService service)
		{
			return new JsonObject { 
			{
				"UserConfiguration",
				((IJsonSerializable)this.UserConfiguration).ToJson(service)
			} };
		}

		// Token: 0x04000988 RID: 2440
		protected UserConfiguration userConfiguration;
	}
}
