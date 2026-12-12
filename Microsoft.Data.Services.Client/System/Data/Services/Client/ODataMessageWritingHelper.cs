using System;
using System.Xml;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Helper class for creating ODataLib writers, settings, and other write-related classes based on an instance of <see cref="T:System.Data.Services.Client.RequestInfo" />.
	/// </summary>
	// Token: 0x02000078 RID: 120
	internal class ODataMessageWritingHelper
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:System.Data.Services.Client.ODataMessageWritingHelper" /> class.
		/// </summary>
		/// <param name="requestInfo">The request info.</param>
		// Token: 0x06000407 RID: 1031 RVA: 0x00011332 File Offset: 0x0000F532
		internal ODataMessageWritingHelper(RequestInfo requestInfo)
		{
			this.requestInfo = requestInfo;
		}

		/// <summary>
		/// Create message writer settings for producing requests.
		/// </summary>
		/// <param name="startEntryXmlCustomizationCallback">Optional XML entry customization callback to be used for the start of entries.</param>
		/// <param name="endEntryXmlCustomizationCallback">Optional XML entry customization callback to be used for the end of entries.</param>
		/// <param name="isBatchPartRequest">if set to <c>true</c> indicates that this is a part of a batch request.</param>
		/// <returns>Newly created message writer settings.</returns>
		// Token: 0x06000408 RID: 1032 RVA: 0x00011344 File Offset: 0x0000F544
		internal ODataMessageWriterSettings CreateSettings(Func<ODataEntry, XmlWriter, XmlWriter> startEntryXmlCustomizationCallback, Action<ODataEntry, XmlWriter, XmlWriter> endEntryXmlCustomizationCallback, bool isBatchPartRequest)
		{
			ODataMessageWriterSettings odataMessageWriterSettings = new ODataMessageWriterSettings
			{
				CheckCharacters = false,
				Indent = false,
				DisableMessageStreamDisposal = !isBatchPartRequest
			};
			CommonUtil.SetDefaultMessageQuotas(odataMessageWriterSettings.MessageQuotas);
			if (!this.requestInfo.HasWritingEventHandlers)
			{
				startEntryXmlCustomizationCallback = null;
				endEntryXmlCustomizationCallback = null;
			}
			odataMessageWriterSettings.EnableWcfDataServicesClientBehavior(startEntryXmlCustomizationCallback, endEntryXmlCustomizationCallback, this.requestInfo.DataNamespace, this.requestInfo.TypeScheme.AbsoluteUri);
			this.requestInfo.Configurations.RequestPipeline.ExecuteWriterSettingsConfiguration(odataMessageWriterSettings);
			return odataMessageWriterSettings;
		}

		/// <summary>
		/// Creates a writer for the given request message and settings.
		/// </summary>
		/// <param name="requestMessage">The request message.</param>
		/// <param name="writerSettings">The writer settings.</param>
		/// <param name="isParameterPayload">true if the writer is intended to for a parameter payload, false otherwise.</param>
		/// <returns>Newly created writer.</returns>
		// Token: 0x06000409 RID: 1033 RVA: 0x000113C9 File Offset: 0x0000F5C9
		internal ODataMessageWriter CreateWriter(IODataRequestMessage requestMessage, ODataMessageWriterSettings writerSettings, bool isParameterPayload)
		{
			this.requestInfo.Context.Format.ValidateCanWriteRequestFormat(requestMessage, isParameterPayload);
			return new ODataMessageWriter(requestMessage, writerSettings, this.requestInfo.Model);
		}

		/// <summary>
		/// Creates a request message with the given arguments.
		/// </summary>
		/// <param name="requestMessageArgs">The request message args.</param>
		/// <returns>Newly created request message.</returns>
		// Token: 0x0600040A RID: 1034 RVA: 0x000113F4 File Offset: 0x0000F5F4
		internal ODataRequestMessageWrapper CreateRequestMessage(BuildingRequestEventArgs requestMessageArgs)
		{
			return ODataRequestMessageWrapper.CreateRequestMessageWrapper(requestMessageArgs, this.requestInfo);
		}

		/// <summary>The current request info.</summary>
		// Token: 0x040002BF RID: 703
		private readonly RequestInfo requestInfo;
	}
}
