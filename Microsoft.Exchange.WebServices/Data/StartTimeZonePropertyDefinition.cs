using System;
using System.Collections.Generic;

namespace Microsoft.Exchange.WebServices.Data
{
	/// <summary>
	/// Represents a property definition for properties of type TimeZoneInfo.
	/// </summary>
	// Token: 0x020002DD RID: 733
	internal class StartTimeZonePropertyDefinition : TimeZonePropertyDefinition
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Exchange.WebServices.Data.StartTimeZonePropertyDefinition" /> class.
		/// </summary>
		/// <param name="xmlElementName">Name of the XML element.</param>
		/// <param name="uri">The URI.</param>
		/// <param name="flags">The flags.</param>
		/// <param name="version">The version.</param>
		// Token: 0x060019EA RID: 6634 RVA: 0x000467A4 File Offset: 0x000457A4
		internal StartTimeZonePropertyDefinition(string xmlElementName, string uri, PropertyDefinitionFlags flags, ExchangeVersion version)
			: base(xmlElementName, uri, flags, version)
		{
		}

		/// <summary>
		/// Registers associated internal properties.
		/// </summary>
		/// <param name="properties">The list in which to add the associated properties.</param>
		// Token: 0x060019EB RID: 6635 RVA: 0x000467B1 File Offset: 0x000457B1
		internal override void RegisterAssociatedInternalProperties(List<PropertyDefinition> properties)
		{
			base.RegisterAssociatedInternalProperties(properties);
			properties.Add(AppointmentSchema.MeetingTimeZone);
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		/// <param name="propertyBag">The property bag.</param>
		/// <param name="isUpdateOperation">Indicates whether the context is an update operation.</param>
		// Token: 0x060019EC RID: 6636 RVA: 0x000467C8 File Offset: 0x000457C8
		internal override void WritePropertyValueToXml(EwsServiceXmlWriter writer, PropertyBag propertyBag, bool isUpdateOperation)
		{
			object obj = propertyBag[this];
			if (obj != null)
			{
				if (writer.Service.RequestedServerVersion == ExchangeVersion.Exchange2007_SP1)
				{
					ExchangeService exchangeService = writer.Service as ExchangeService;
					if (exchangeService != null && !exchangeService.Exchange2007CompatibilityMode)
					{
						MeetingTimeZone meetingTimeZone = new MeetingTimeZone((TimeZoneInfo)obj);
						meetingTimeZone.WriteToXml(writer, "MeetingTimeZone");
						return;
					}
				}
				else
				{
					base.WritePropertyValueToXml(writer, propertyBag, isUpdateOperation);
				}
			}
		}

		/// <summary>
		/// Writes to XML.
		/// </summary>
		/// <param name="writer">The writer.</param>
		// Token: 0x060019ED RID: 6637 RVA: 0x00046826 File Offset: 0x00045826
		internal override void WriteToXml(EwsServiceXmlWriter writer)
		{
			if (writer.Service.RequestedServerVersion == ExchangeVersion.Exchange2007_SP1)
			{
				AppointmentSchema.MeetingTimeZone.WriteToXml(writer);
				return;
			}
			base.WriteToXml(writer);
		}

		/// <summary>
		/// Determines whether the specified flag is set.
		/// </summary>
		/// <param name="flag">The flag.</param>
		/// <param name="version">Requested version.</param>
		/// <returns>
		///     <c>true</c> if the specified flag is set; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060019EE RID: 6638 RVA: 0x00046848 File Offset: 0x00045848
		internal override bool HasFlag(PropertyDefinitionFlags flag, ExchangeVersion? version)
		{
			if (version != null && version.Value == ExchangeVersion.Exchange2007_SP1)
			{
				return AppointmentSchema.MeetingTimeZone.HasFlag(flag, version);
			}
			return base.HasFlag(flag, version);
		}
	}
}
