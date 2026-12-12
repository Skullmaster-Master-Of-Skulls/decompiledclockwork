using System;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Extension methods to IODataRequestMessage and IODataResponseMessage.
	/// </summary>
	// Token: 0x02000133 RID: 307
	public static class ODataMessageExtensions
	{
		/// <summary>
		/// Reads the DataServiceVersion header from the <paramref name="message" /> and parses it.
		/// If no DataServiceVersion header is found it sets the default version to be used for reading.
		/// </summary>
		/// <param name="message">The message to get the data service version header from.</param>
		/// <param name="defaultVersion">The default version to use if the header was not specified.</param>
		/// <returns>
		/// The <see cref="T:Microsoft.Data.OData.ODataVersion" /> retrieved from the DataServiceVersion header of the message.
		/// The default version if none is specified in the header.
		/// </returns>
		// Token: 0x06000808 RID: 2056 RVA: 0x0001A844 File Offset: 0x00018A44
		public static ODataVersion GetDataServiceVersion(this IODataResponseMessage message, ODataVersion defaultVersion)
		{
			ODataMessage odataMessage = new ODataResponseMessage(message, false, false, long.MaxValue);
			return ODataUtilsInternal.GetDataServiceVersion(odataMessage, defaultVersion);
		}

		/// <summary>
		/// Reads the DataServiceVersion header from the <paramref name="message" /> and parses it.
		/// If no DataServiceVersion header is found it sets the default version to be used for reading.
		/// </summary>
		/// <param name="message">The message to get the data service version header from.</param>
		/// <param name="defaultVersion">The default version to use if the header was not specified.</param>
		/// <returns>
		/// The <see cref="T:Microsoft.Data.OData.ODataVersion" /> retrieved from the DataServiceVersion header of the message.
		/// The default version if none is specified in the header.
		/// </returns>
		// Token: 0x06000809 RID: 2057 RVA: 0x0001A86C File Offset: 0x00018A6C
		public static ODataVersion GetDataServiceVersion(this IODataRequestMessage message, ODataVersion defaultVersion)
		{
			ODataMessage odataMessage = new ODataRequestMessage(message, false, false, long.MaxValue);
			return ODataUtilsInternal.GetDataServiceVersion(odataMessage, defaultVersion);
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.OData.ODataPreferenceHeader" /> instance to get or set preferences on the "Prefer" header of the <paramref name="requestMessage" />.
		/// </summary>
		/// <param name="requestMessage">The request message to get or set the "Prefer" header.</param>
		/// <returns>Returns the <see cref="T:Microsoft.Data.OData.ODataPreferenceHeader" /> instance to get or set preferences on the "Prefer" header of the <paramref name="requestMessage" />.</returns>
		// Token: 0x0600080A RID: 2058 RVA: 0x0001A892 File Offset: 0x00018A92
		public static ODataPreferenceHeader PreferHeader(this IODataRequestMessage requestMessage)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataRequestMessage>(requestMessage, "requestMessage");
			return new ODataPreferenceHeader(requestMessage);
		}

		/// <summary>
		/// Gets the <see cref="T:Microsoft.Data.OData.ODataPreferenceHeader" /> instance to get or set preferences on the "Preference-Applied" header of the <paramref name="responseMessage" />.
		/// </summary>
		/// <param name="responseMessage">The response message to get or set the "Preference-Applied" header.</param>
		/// <returns>Returns the <see cref="T:Microsoft.Data.OData.ODataPreferenceHeader" /> instance to get or set preferences on the "Preference-Applied" header of the <paramref name="responseMessage" />.</returns>
		// Token: 0x0600080B RID: 2059 RVA: 0x0001A8A5 File Offset: 0x00018AA5
		public static ODataPreferenceHeader PreferenceAppliedHeader(this IODataResponseMessage responseMessage)
		{
			ExceptionUtils.CheckArgumentNotNull<IODataResponseMessage>(responseMessage, "responseMessage");
			return new ODataPreferenceHeader(responseMessage);
		}
	}
}
