using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Json
{
	/// <summary>
	/// Helper methods used by the OData writer for the JSON format.
	/// </summary>
	// Token: 0x0200028A RID: 650
	internal static class ODataJsonWriterUtils
	{
		/// <summary>
		/// Write an error message.
		/// </summary>
		/// <param name="jsonWriter">The JSON writer to write the error.</param>
		/// <param name="writeInstanceAnnotationsDelegate">Action to write the instance annotations.</param>
		/// <param name="error">The error instance to write.</param>
		/// <param name="includeDebugInformation">A flag indicating whether error details should be written (in debug mode only) or not.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of nested inner errors to allow.</param>
		/// <param name="writingJsonLight">true if we're writing JSON lite, false if we're writing verbose JSON.</param>
		// Token: 0x06001599 RID: 5529 RVA: 0x0004F018 File Offset: 0x0004D218
		internal static void WriteError(IJsonWriter jsonWriter, Action<IEnumerable<ODataInstanceAnnotation>> writeInstanceAnnotationsDelegate, ODataError error, bool includeDebugInformation, int maxInnerErrorDepth, bool writingJsonLight)
		{
			string text;
			string text2;
			string text3;
			ErrorUtils.GetErrorDetails(error, out text, out text2, out text3);
			ODataInnerError odataInnerError = (includeDebugInformation ? error.InnerError : null);
			IEnumerable<ODataInstanceAnnotation> instanceAnnotationsForWriting = error.GetInstanceAnnotationsForWriting();
			ODataJsonWriterUtils.WriteError(jsonWriter, text, text2, text3, odataInnerError, instanceAnnotationsForWriting, writeInstanceAnnotationsDelegate, maxInnerErrorDepth, writingJsonLight);
		}

		/// <summary>
		/// Writes the __metadata property with the specified type name.
		/// </summary>
		/// <param name="jsonWriter">The JSON writer to write to.</param>
		/// <param name="typeName">The type name to write.</param>
		// Token: 0x0600159A RID: 5530 RVA: 0x0004F057 File Offset: 0x0004D257
		internal static void WriteMetadataWithTypeName(IJsonWriter jsonWriter, string typeName)
		{
			jsonWriter.WriteName("__metadata");
			jsonWriter.StartObjectScope();
			jsonWriter.WriteName("type");
			jsonWriter.WriteValue(typeName);
			jsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Will write the function's name and start the JSONP scope if we are writing a response and the 
		/// JSONP function name is not null or empty.
		/// </summary>
		/// <param name="jsonWriter">JsonWriter to write to.</param>
		/// <param name="settings">Writer settings.</param>
		// Token: 0x0600159B RID: 5531 RVA: 0x0004F082 File Offset: 0x0004D282
		internal static void StartJsonPaddingIfRequired(IJsonWriter jsonWriter, ODataMessageWriterSettings settings)
		{
			if (settings.HasJsonPaddingFunction())
			{
				jsonWriter.WritePaddingFunctionName(settings.JsonPCallback);
				jsonWriter.StartPaddingFunctionScope();
			}
		}

		/// <summary>
		/// If we are writing a response and the given Json Padding function name is not null or empty 
		/// this function will close the JSONP scope.
		/// </summary>
		/// <param name="jsonWriter">JsonWriter to write to.</param>
		/// <param name="settings">Writer settings.</param>
		// Token: 0x0600159C RID: 5532 RVA: 0x0004F09E File Offset: 0x0004D29E
		internal static void EndJsonPaddingIfRequired(IJsonWriter jsonWriter, ODataMessageWriterSettings settings)
		{
			if (settings.HasJsonPaddingFunction())
			{
				jsonWriter.EndPaddingFunctionScope();
			}
		}

		/// <summary>
		/// Returns the string representation of the URI; Converts the URI into an absolute URI if the <paramref name="makeAbsolute" /> parameter is set to true.
		/// </summary>
		/// <param name="outputContext">The output context for which to convert the URI.</param>
		/// <param name="uri">The uri to process.</param>
		/// <param name="makeAbsolute">true, if the URI needs to be translated into an absolute URI; false otherwise.</param>
		/// <returns>If the <paramref name="makeAbsolute" /> parameter is set to true, then a string representation of an absolute URI which is either the 
		/// specified <paramref name="uri" /> if it was absolute, or it's a combination of the BaseUri and the relative <paramref name="uri" />; 
		/// otherwise a string representation of the specified <paramref name="uri" />.
		/// </returns>
		/// <remarks>This method will fail if <paramref name="makeAbsolute" /> is set to true and the specified <paramref name="uri" /> is relative and there's no base URI available.</remarks>
		// Token: 0x0600159D RID: 5533 RVA: 0x0004F0B0 File Offset: 0x0004D2B0
		internal static string UriToUriString(ODataOutputContext outputContext, Uri uri, bool makeAbsolute)
		{
			Uri uri2;
			if (outputContext.UrlResolver != null)
			{
				uri2 = outputContext.UrlResolver.ResolveUrl(outputContext.MessageWriterSettings.BaseUri, uri);
				if (uri2 != null)
				{
					return UriUtilsCommon.UriToString(uri2);
				}
			}
			uri2 = uri;
			if (!uri2.IsAbsoluteUri)
			{
				if (makeAbsolute)
				{
					if (outputContext.MessageWriterSettings.BaseUri == null)
					{
						throw new ODataException(Strings.ODataWriter_RelativeUriUsedWithoutBaseUriSpecified(UriUtilsCommon.UriToString(uri)));
					}
					uri2 = UriUtils.UriToAbsoluteUri(outputContext.MessageWriterSettings.BaseUri, uri);
				}
				else
				{
					uri2 = UriUtils.EnsureEscapedRelativeUri(uri2);
				}
			}
			return UriUtilsCommon.UriToString(uri2);
		}

		/// <summary>
		/// Write an error message.
		/// </summary>
		/// <param name="jsonWriter">JSON writer.</param>
		/// <param name="code">The code of the error.</param>
		/// <param name="message">The message of the error.</param>
		/// <param name="messageLanguage">The language of the message.</param>
		/// <param name="innerError">Inner error details that will be included in debug mode (if present).</param>
		/// <param name="instanceAnnotations">Instance annotations for this error.</param>
		/// <param name="writeInstanceAnnotationsDelegate">Action to write the instance annotations.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of nested inner errors to allow.</param>
		/// <param name="writingJsonLight">true if we're writing JSON lite, false if we're writing verbose JSON.</param>
		// Token: 0x0600159E RID: 5534 RVA: 0x0004F140 File Offset: 0x0004D340
		private static void WriteError(IJsonWriter jsonWriter, string code, string message, string messageLanguage, ODataInnerError innerError, IEnumerable<ODataInstanceAnnotation> instanceAnnotations, Action<IEnumerable<ODataInstanceAnnotation>> writeInstanceAnnotationsDelegate, int maxInnerErrorDepth, bool writingJsonLight)
		{
			jsonWriter.StartObjectScope();
			jsonWriter.WriteName(writingJsonLight ? "odata.error" : "error");
			jsonWriter.StartObjectScope();
			jsonWriter.WriteName("code");
			jsonWriter.WriteValue(code);
			jsonWriter.WriteName("message");
			jsonWriter.StartObjectScope();
			jsonWriter.WriteName("lang");
			jsonWriter.WriteValue(messageLanguage);
			jsonWriter.WriteName("value");
			jsonWriter.WriteValue(message);
			jsonWriter.EndObjectScope();
			if (innerError != null)
			{
				ODataJsonWriterUtils.WriteInnerError(jsonWriter, innerError, "innererror", 0, maxInnerErrorDepth);
			}
			if (writingJsonLight)
			{
				writeInstanceAnnotationsDelegate(instanceAnnotations);
			}
			jsonWriter.EndObjectScope();
			jsonWriter.EndObjectScope();
		}

		/// <summary>
		/// Write an inner error property and message.
		/// </summary>
		/// <param name="jsonWriter">The JSON writer to write the error to.</param>
		/// <param name="innerError">Inner error details.</param>
		/// <param name="innerErrorPropertyName">The property name for the inner error property.</param>
		/// <param name="recursionDepth">The number of times this method has been called recursively.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of nested inner errors to allow.</param>
		// Token: 0x0600159F RID: 5535 RVA: 0x0004F1EC File Offset: 0x0004D3EC
		private static void WriteInnerError(IJsonWriter jsonWriter, ODataInnerError innerError, string innerErrorPropertyName, int recursionDepth, int maxInnerErrorDepth)
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, maxInnerErrorDepth);
			jsonWriter.WriteName(innerErrorPropertyName);
			jsonWriter.StartObjectScope();
			jsonWriter.WriteName("message");
			jsonWriter.WriteValue(innerError.Message ?? string.Empty);
			jsonWriter.WriteName("type");
			jsonWriter.WriteValue(innerError.TypeName ?? string.Empty);
			jsonWriter.WriteName("stacktrace");
			jsonWriter.WriteValue(innerError.StackTrace ?? string.Empty);
			if (innerError.InnerError != null)
			{
				ODataJsonWriterUtils.WriteInnerError(jsonWriter, innerError.InnerError, "internalexception", recursionDepth, maxInnerErrorDepth);
			}
			jsonWriter.EndObjectScope();
		}
	}
}
