using System;
using System.Xml;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Utility methods serializing the xml error payload
	/// </summary>
	// Token: 0x02000232 RID: 562
	internal static class ErrorUtils
	{
		/// <summary>
		/// Extracts error details from an <see cref="T:Microsoft.Data.OData.ODataError" />.
		/// </summary>
		/// <param name="error">The ODataError instance to extract the error details from.</param>
		/// <param name="code">A data service-defined string which serves as a substatus to the HTTP response code.</param>
		/// <param name="message">A human readable message describing the error.</param>
		/// <param name="messageLanguage">The language identifier representing the language the error message is in.</param>
		// Token: 0x060011E9 RID: 4585 RVA: 0x00042A40 File Offset: 0x00040C40
		internal static void GetErrorDetails(ODataError error, out string code, out string message, out string messageLanguage)
		{
			code = error.ErrorCode ?? string.Empty;
			message = error.Message ?? string.Empty;
			messageLanguage = error.MessageLanguage ?? "en-US";
		}

		/// <summary>
		/// Write an error message.
		/// </summary>
		/// <param name="writer">The Xml writer to write to.</param>
		/// <param name="error">The error instance to write.</param>
		/// <param name="includeDebugInformation">A flag indicating whether error details should be written (in debug mode only) or not.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of nested inner errors to allow.</param>
		// Token: 0x060011EA RID: 4586 RVA: 0x00042A78 File Offset: 0x00040C78
		internal static void WriteXmlError(XmlWriter writer, ODataError error, bool includeDebugInformation, int maxInnerErrorDepth)
		{
			string text;
			string text2;
			string text3;
			ErrorUtils.GetErrorDetails(error, out text, out text2, out text3);
			ODataInnerError odataInnerError = (includeDebugInformation ? error.InnerError : null);
			ErrorUtils.WriteXmlError(writer, text, text2, text3, odataInnerError, maxInnerErrorDepth);
		}

		/// <summary>
		/// Write an error message.
		/// </summary>
		/// <param name="writer">The Xml writer to write to.</param>
		/// <param name="code">The code of the error.</param>
		/// <param name="message">The message of the error.</param>
		/// <param name="messageLanguage">The language of the message.</param>
		/// <param name="innerError">Inner error details that will be included in debug mode (if present).</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of nested inner errors to allow.</param>
		// Token: 0x060011EB RID: 4587 RVA: 0x00042AAC File Offset: 0x00040CAC
		private static void WriteXmlError(XmlWriter writer, string code, string message, string messageLanguage, ODataInnerError innerError, int maxInnerErrorDepth)
		{
			writer.WriteStartElement("m", "error", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			writer.WriteElementString("m", "code", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", code);
			writer.WriteStartElement("m", "message", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			writer.WriteAttributeString("xml", "lang", "http://www.w3.org/XML/1998/namespace", messageLanguage);
			writer.WriteString(message);
			writer.WriteEndElement();
			if (innerError != null)
			{
				ErrorUtils.WriteXmlInnerError(writer, innerError, "innererror", 0, maxInnerErrorDepth);
			}
			writer.WriteEndElement();
		}

		/// <summary>
		/// Writes the inner exception information in debug mode.
		/// </summary>
		/// <param name="writer">The Xml writer to write to.</param>
		/// <param name="innerError">The inner error to write.</param>
		/// <param name="innerErrorElementName">The local name of the element representing the inner error.</param>
		/// <param name="recursionDepth">The number of times this method has been called recursively.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of nested inner errors to allow.</param>
		// Token: 0x060011EC RID: 4588 RVA: 0x00042B38 File Offset: 0x00040D38
		private static void WriteXmlInnerError(XmlWriter writer, ODataInnerError innerError, string innerErrorElementName, int recursionDepth, int maxInnerErrorDepth)
		{
			recursionDepth++;
			if (recursionDepth > maxInnerErrorDepth)
			{
				throw new ODataException(Strings.ValidationUtils_RecursionDepthLimitReached(maxInnerErrorDepth));
			}
			writer.WriteStartElement("m", innerErrorElementName, "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			string text = innerError.Message ?? string.Empty;
			writer.WriteStartElement("message", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			writer.WriteString(text);
			writer.WriteEndElement();
			string text2 = innerError.TypeName ?? string.Empty;
			writer.WriteStartElement("type", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			writer.WriteString(text2);
			writer.WriteEndElement();
			string text3 = innerError.StackTrace ?? string.Empty;
			writer.WriteStartElement("stacktrace", "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata");
			writer.WriteString(text3);
			writer.WriteEndElement();
			if (innerError.InnerError != null)
			{
				ErrorUtils.WriteXmlInnerError(writer, innerError.InnerError, "internalexception", recursionDepth, maxInnerErrorDepth);
			}
			writer.WriteEndElement();
		}

		/// <summary>Default language for error messages if not specified.</summary>
		/// <remarks>
		/// This constant is included here since this file is compiled into WCF DS Server as well
		/// so we can't compile in the ODataConstants.
		/// </remarks>
		// Token: 0x0400068E RID: 1678
		internal const string ODataErrorMessageDefaultLanguage = "en-US";
	}
}
