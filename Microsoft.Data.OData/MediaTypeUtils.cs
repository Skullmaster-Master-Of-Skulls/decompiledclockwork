using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Class with utility methods to work with media types.
	/// </summary>
	// Token: 0x0200025A RID: 602
	internal static class MediaTypeUtils
	{
		/// <summary>UTF-8 encoding, without the BOM preamble.</summary>
		/// <remarks>
		/// While a BOM preamble on UTF8 is generally benign, it seems that some MIME handlers under IE6 will not 
		/// process the payload correctly when included.
		///
		/// Because the data service should include the encoding as part of the Content-Type in the response,
		/// there should be no ambiguity as to what encoding is being used.
		///
		/// For further information, see http://www.unicode.org/faq/utf_bom.html#BOM.
		/// </remarks>
		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060013D1 RID: 5073 RVA: 0x0004A9F5 File Offset: 0x00048BF5
		internal static UTF8Encoding EncodingUtf8NoPreamble
		{
			get
			{
				return MediaTypeUtils.encodingUtf8NoPreamble;
			}
		}

		/// <summary>
		/// Given the Accept and the Accept-Charset headers of the request message computes the media type, encoding and <see cref="T:Microsoft.Data.OData.ODataFormat" />
		/// to be used for the response message.
		/// </summary>
		/// <param name="settings">The message writer settings to use for serializing the response payload.</param>
		/// <param name="payloadKind">The kind of payload to be serialized as part of the response message.</param>
		/// <param name="mediaTypeResolver">The media type resolver to use when interpreting the content type.</param>
		/// <param name="mediaType">The media type to be used in the response message.</param>
		/// <param name="encoding">The encoding to be used in the response message.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataFormat" /> used when serializing the response.</returns>
		// Token: 0x060013D2 RID: 5074 RVA: 0x0004AA1C File Offset: 0x00048C1C
		internal static ODataFormat GetContentTypeFromSettings(ODataMessageWriterSettings settings, ODataPayloadKind payloadKind, MediaTypeResolver mediaTypeResolver, out MediaType mediaType, out Encoding encoding)
		{
			IList<MediaTypeWithFormat> mediaTypesForPayloadKind = mediaTypeResolver.GetMediaTypesForPayloadKind(payloadKind);
			if (mediaTypesForPayloadKind == null || mediaTypesForPayloadKind.Count == 0)
			{
				throw new ODataContentTypeException(Strings.MediaTypeUtils_DidNotFindMatchingMediaType(null, settings.AcceptableMediaTypes));
			}
			ODataFormat format;
			if (settings.UseFormat == true)
			{
				mediaType = MediaTypeUtils.GetDefaultMediaType(mediaTypesForPayloadKind, settings.Format, out format);
				encoding = mediaType.SelectEncoding();
			}
			else
			{
				IList<KeyValuePair<MediaType, string>> list = HttpUtils.MediaTypesFromString(settings.AcceptableMediaTypes);
				if (settings.Version >= ODataVersion.V3)
				{
					MediaTypeUtils.ConvertApplicationJsonInAcceptableMediaTypes(list);
				}
				string text = null;
				MediaTypeWithFormat mediaTypeWithFormat;
				if (list == null || list.Count == 0)
				{
					mediaTypeWithFormat = mediaTypesForPayloadKind[0];
				}
				else
				{
					MediaTypeUtils.MediaTypeMatchInfo mediaTypeMatchInfo = MediaTypeUtils.MatchMediaTypes(list.Select<KeyValuePair<MediaType, string>, MediaType>((KeyValuePair<MediaType, string> kvp) => kvp.Key), mediaTypesForPayloadKind.Select<MediaTypeWithFormat, MediaType>((MediaTypeWithFormat smt) => smt.MediaType).ToArray<MediaType>());
					if (mediaTypeMatchInfo == null)
					{
						string text2 = string.Join(", ", mediaTypesForPayloadKind.Select<MediaTypeWithFormat, string>((MediaTypeWithFormat mt) => mt.MediaType.ToText()).ToArray<string>());
						throw new ODataContentTypeException(Strings.MediaTypeUtils_DidNotFindMatchingMediaType(text2, settings.AcceptableMediaTypes));
					}
					mediaTypeWithFormat = mediaTypesForPayloadKind[mediaTypeMatchInfo.TargetTypeIndex];
					text = list[mediaTypeMatchInfo.SourceTypeIndex].Value;
				}
				format = mediaTypeWithFormat.Format;
				mediaType = mediaTypeWithFormat.MediaType;
				string text3 = settings.AcceptableCharsets;
				if (text != null)
				{
					text3 = ((text3 == null) ? text : (text + "," + text3));
				}
				encoding = MediaTypeUtils.GetEncoding(text3, payloadKind, mediaType, true);
			}
			return format;
		}

		/// <summary>
		/// Determine the <see cref="T:Microsoft.Data.OData.ODataFormat" /> to use for the given <paramref name="contentTypeHeader" />. If no supported content type
		/// is found an exception is thrown.
		/// </summary>
		/// <param name="contentTypeHeader">The name of the content type to be checked.</param>
		/// <param name="supportedPayloadKinds">All possiblel kinds of payload that can be read with this content type.</param>
		/// <param name="mediaTypeResolver">The media type resolver to use when interpreting the content type.</param>
		/// <param name="mediaType">The media type parsed from the <paramref name="contentTypeHeader" />.</param>
		/// <param name="encoding">The encoding from the content type or the default encoding for the <paramref name="mediaType" />.</param>
		/// <param name="selectedPayloadKind">
		/// The payload kind that was selected form the list of <paramref name="supportedPayloadKinds" /> for the 
		/// specified <paramref name="contentTypeHeader" />.
		/// </param>
		/// <param name="batchBoundary">The batch boundary read from the content type for batch payloads; otherwise null.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataFormat" /> for the <paramref name="contentTypeHeader" />.</returns>
		// Token: 0x060013D3 RID: 5075 RVA: 0x0004ABF0 File Offset: 0x00048DF0
		internal static ODataFormat GetFormatFromContentType(string contentTypeHeader, ODataPayloadKind[] supportedPayloadKinds, MediaTypeResolver mediaTypeResolver, out MediaType mediaType, out Encoding encoding, out ODataPayloadKind selectedPayloadKind, out string batchBoundary)
		{
			ODataFormat formatFromContentType = MediaTypeUtils.GetFormatFromContentType(contentTypeHeader, supportedPayloadKinds, mediaTypeResolver, out mediaType, out encoding, out selectedPayloadKind);
			if (selectedPayloadKind == ODataPayloadKind.Batch)
			{
				KeyValuePair<string, string> keyValuePair = default(KeyValuePair<string, string>);
				IEnumerable<KeyValuePair<string, string>> parameters = mediaType.Parameters;
				if (parameters != null)
				{
					bool flag = false;
					foreach (KeyValuePair<string, string> keyValuePair2 in parameters.Where<KeyValuePair<string, string>>((KeyValuePair<string, string> p) => HttpUtils.CompareMediaTypeParameterNames("boundary", p.Key)))
					{
						if (flag)
						{
							throw new ODataException(Strings.MediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads(contentTypeHeader, "boundary"));
						}
						keyValuePair = keyValuePair2;
						flag = true;
					}
				}
				if (keyValuePair.Key == null)
				{
					throw new ODataException(Strings.MediaTypeUtils_BoundaryMustBeSpecifiedForBatchPayloads(contentTypeHeader, "boundary"));
				}
				batchBoundary = keyValuePair.Value;
				ValidationUtils.ValidateBoundaryString(batchBoundary);
			}
			else
			{
				batchBoundary = null;
			}
			return formatFromContentType;
		}

		/// <summary>
		/// Gets all payload kinds and their corresponding formats that match the specified content type header.
		/// </summary>
		/// <param name="contentTypeHeader">The content type header to get the payload kinds for.</param>
		/// <param name="mediaTypeResolver">The media type resolver to use when interpreting the content type.</param>
		/// <param name="contentType">The parsed content type as <see cref="T:Microsoft.Data.OData.MediaType" />.</param>
		/// <param name="encoding">The encoding from the content type or the default encoding from <see cref="T:Microsoft.Data.OData.MediaType" />.</param>
		/// <returns>The list of payload kinds and formats supported for the specified <paramref name="contentTypeHeader" />.</returns>
		// Token: 0x060013D4 RID: 5076 RVA: 0x0004ACDC File Offset: 0x00048EDC
		internal static IList<ODataPayloadKindDetectionResult> GetPayloadKindsForContentType(string contentTypeHeader, MediaTypeResolver mediaTypeResolver, out MediaType contentType, out Encoding encoding)
		{
			encoding = null;
			string text;
			contentType = MediaTypeUtils.ParseContentType(contentTypeHeader, out text);
			MediaType[] array = new MediaType[] { contentType };
			List<ODataPayloadKindDetectionResult> list = new List<ODataPayloadKindDetectionResult>();
			for (int i = 0; i < MediaTypeUtils.allSupportedPayloadKinds.Length; i++)
			{
				ODataPayloadKind odataPayloadKind = MediaTypeUtils.allSupportedPayloadKinds[i];
				IList<MediaTypeWithFormat> mediaTypesForPayloadKind = mediaTypeResolver.GetMediaTypesForPayloadKind(odataPayloadKind);
				MediaTypeUtils.MediaTypeMatchInfo mediaTypeMatchInfo = MediaTypeUtils.MatchMediaTypes(mediaTypesForPayloadKind.Select<MediaTypeWithFormat, MediaType>((MediaTypeWithFormat smt) => smt.MediaType), array);
				if (mediaTypeMatchInfo != null)
				{
					list.Add(new ODataPayloadKindDetectionResult(odataPayloadKind, mediaTypesForPayloadKind[mediaTypeMatchInfo.SourceTypeIndex].Format));
				}
			}
			if (!string.IsNullOrEmpty(text))
			{
				encoding = HttpUtils.GetEncodingFromCharsetName(text);
			}
			return list;
		}

		/// <summary>
		/// Checks whether two media types with subtypes (but without parameters) are equal.
		/// </summary>
		/// <param name="firstTypeAndSubtype">The first media type and subtype.</param>
		/// <param name="secondTypeAndSubtype">The second media type and subtype.</param>
		/// <returns>true if the <paramref name="firstTypeAndSubtype" /> is equal to <paramref name="secondTypeAndSubtype" />; otherwise false.</returns>
		// Token: 0x060013D5 RID: 5077 RVA: 0x0004AD97 File Offset: 0x00048F97
		internal static bool MediaTypeAndSubtypeAreEqual(string firstTypeAndSubtype, string secondTypeAndSubtype)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(firstTypeAndSubtype, "firstTypeAndSubtype");
			ExceptionUtils.CheckArgumentNotNull<string>(secondTypeAndSubtype, "secondTypeAndSubtype");
			return HttpUtils.CompareMediaTypeNames(firstTypeAndSubtype, secondTypeAndSubtype);
		}

		/// <summary>
		/// Checks whether a media type starts with the expected type and subtype.
		/// </summary>
		/// <param name="mediaType">The media type to check.</param>
		/// <param name="typeAndSubtype">The type and subtype the <paramref name="mediaType" /> should start with.</param>
		/// <returns>true if the <paramref name="mediaType" /> starts with <paramref name="typeAndSubtype" />; otherwise false.</returns>
		// Token: 0x060013D6 RID: 5078 RVA: 0x0004ADB6 File Offset: 0x00048FB6
		internal static bool MediaTypeStartsWithTypeAndSubtype(string mediaType, string typeAndSubtype)
		{
			ExceptionUtils.CheckArgumentNotNull<string>(mediaType, "mediaType");
			ExceptionUtils.CheckArgumentNotNull<string>(typeAndSubtype, "typeAndSubtype");
			return mediaType.StartsWith(typeAndSubtype, StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>
		/// Checks whether the specified media type has a parameter with the expected value.
		/// </summary>
		/// <param name="mediaType">The media type to check the parameters for.</param>
		/// <param name="parameterName">The name of the expected parameter.</param>
		/// <param name="parameterValue">The value of the expected parameter.</param>
		/// <returns>true if the <paramref name="mediaType" /> has a parameter called <paramref name="parameterName" /> 
		/// with value <paramref name="parameterValue" />; otherwise false.</returns>
		// Token: 0x060013D7 RID: 5079 RVA: 0x0004AE0C File Offset: 0x0004900C
		internal static bool MediaTypeHasParameterWithValue(this MediaType mediaType, string parameterName, string parameterValue)
		{
			return mediaType.Parameters != null && mediaType.Parameters.Any<KeyValuePair<string, string>>((KeyValuePair<string, string> p) => HttpUtils.CompareMediaTypeParameterNames(p.Key, parameterName) && string.Compare(p.Value, parameterValue, StringComparison.OrdinalIgnoreCase) == 0);
		}

		/// <summary>
		/// Determines whether the media type has a 'streaming' parameter with the value 'true'.
		/// </summary>
		/// <param name="mediaType">The media type to check.</param>
		/// <returns>
		///   <c>true</c> if  the media type has a 'streaming' parameter with the value 'true'; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x060013D8 RID: 5080 RVA: 0x0004AE4E File Offset: 0x0004904E
		internal static bool HasStreamingSetToTrue(this MediaType mediaType)
		{
			return mediaType.MediaTypeHasParameterWithValue("streaming", "true");
		}

		/// <summary>
		/// Checks for wildcard characters in the <see cref="T:Microsoft.Data.OData.MediaType" />.
		/// </summary>
		/// <param name="mediaType">The <see cref="T:Microsoft.Data.OData.MediaType" /> to check.</param>
		// Token: 0x060013D9 RID: 5081 RVA: 0x0004AE60 File Offset: 0x00049060
		internal static void CheckMediaTypeForWildCards(MediaType mediaType)
		{
			if (HttpUtils.CompareMediaTypeNames("*", mediaType.TypeName) || HttpUtils.CompareMediaTypeNames("*", mediaType.SubTypeName))
			{
				throw new ODataContentTypeException(Strings.ODataMessageReader_WildcardInContentType(mediaType.FullTypeName));
			}
		}

		/// <summary>
		/// JSONP - instead of writing 'application/json', we write 'text/javascript'. In all other ways we pretend it is JSON
		/// </summary>
		/// <param name="contentType">Original content-type value string.</param>
		/// <returns>New content-type value string.</returns>
		// Token: 0x060013DA RID: 5082 RVA: 0x0004AE98 File Offset: 0x00049098
		internal static string AlterContentTypeForJsonPadding(string contentType)
		{
			if (contentType.StartsWith("application/json", StringComparison.OrdinalIgnoreCase))
			{
				return contentType.Remove(0, "application/json".Length).Insert(0, "text/javascript");
			}
			if (contentType.StartsWith("text/plain", StringComparison.OrdinalIgnoreCase))
			{
				return contentType.Remove(0, "text/plain".Length).Insert(0, "text/javascript");
			}
			throw new ODataException(Strings.ODataMessageWriter_JsonPaddingOnInvalidContentType(contentType));
		}

		/// <summary>
		/// Determine the <see cref="T:Microsoft.Data.OData.ODataFormat" /> to use for the given <paramref name="contentTypeName" />. If no supported content type
		/// is found an exception is thrown.
		/// </summary>
		/// <param name="contentTypeName">The name of the content type to be checked.</param>
		/// <param name="supportedPayloadKinds">All possiblel kinds of payload that can be read with this content type.</param>
		/// <param name="mediaTypeResolver">The media type resolver to use when interpreting the content type.</param>
		/// <param name="mediaType">The media type parsed from the <paramref name="contentTypeName" />.</param>
		/// <param name="encoding">The encoding from the content type or the default encoding for the <paramref name="mediaType" />.</param>
		/// <param name="selectedPayloadKind">
		/// The payload kind that was selected form the list of <paramref name="supportedPayloadKinds" /> for the 
		/// specified <paramref name="contentTypeName" />.
		/// </param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataFormat" /> for the <paramref name="contentTypeName" />.</returns>
		// Token: 0x060013DB RID: 5083 RVA: 0x0004AF54 File Offset: 0x00049154
		private static ODataFormat GetFormatFromContentType(string contentTypeName, ODataPayloadKind[] supportedPayloadKinds, MediaTypeResolver mediaTypeResolver, out MediaType mediaType, out Encoding encoding, out ODataPayloadKind selectedPayloadKind)
		{
			string text;
			mediaType = MediaTypeUtils.ParseContentType(contentTypeName, out text);
			if (!mediaTypeResolver.IsIllegalMediaType(mediaType))
			{
				foreach (ODataPayloadKind odataPayloadKind in supportedPayloadKinds)
				{
					IList<MediaTypeWithFormat> mediaTypesForPayloadKind = mediaTypeResolver.GetMediaTypesForPayloadKind(odataPayloadKind);
					MediaTypeUtils.MediaTypeMatchInfo mediaTypeMatchInfo = MediaTypeUtils.MatchMediaTypes(mediaTypesForPayloadKind.Select<MediaTypeWithFormat, MediaType>((MediaTypeWithFormat smt) => smt.MediaType), new MediaType[] { mediaType });
					if (mediaTypeMatchInfo != null)
					{
						selectedPayloadKind = odataPayloadKind;
						encoding = MediaTypeUtils.GetEncoding(text, selectedPayloadKind, mediaType, false);
						return mediaTypesForPayloadKind[mediaTypeMatchInfo.SourceTypeIndex].Format;
					}
				}
			}
			string text2 = string.Join(", ", supportedPayloadKinds.SelectMany<ODataPayloadKind, string>((ODataPayloadKind pk) => from mt in mediaTypeResolver.GetMediaTypesForPayloadKind(pk)
				select mt.MediaType.ToText()).ToArray<string>());
			throw new ODataContentTypeException(Strings.MediaTypeUtils_CannotDetermineFormatFromContentType(text2, contentTypeName));
		}

		/// <summary>
		/// Parses the specified content type header into a media type instance.
		/// </summary>
		/// <param name="contentTypeHeader">The content type header to parse.</param>
		/// <param name="charset">The optional charset specified with the content type.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.MediaType" /> of the parsed <paramref name="contentTypeHeader" />.</returns>
		// Token: 0x060013DC RID: 5084 RVA: 0x0004B044 File Offset: 0x00049244
		private static MediaType ParseContentType(string contentTypeHeader, out string charset)
		{
			IList<KeyValuePair<MediaType, string>> list = HttpUtils.MediaTypesFromString(contentTypeHeader);
			if (list.Count != 1)
			{
				throw new ODataContentTypeException(Strings.MediaTypeUtils_NoOrMoreThanOneContentTypeSpecified(contentTypeHeader));
			}
			MediaType key = list[0].Key;
			MediaTypeUtils.CheckMediaTypeForWildCards(key);
			charset = list[0].Value;
			return key;
		}

		/// <summary>
		/// Gets the default media type for a given payload kind in a given format.
		/// </summary>
		/// <param name="supportedMediaTypes">A list of supported media types and formats.</param>
		/// <param name="specifiedFormat">The user-specified format in which to write the payload (can be null).</param>
		/// <param name="actualFormat">The default format for the specified payload kind</param>
		/// <returns>The default media type for the given payload kind and format.</returns>
		// Token: 0x060013DD RID: 5085 RVA: 0x0004B098 File Offset: 0x00049298
		private static MediaType GetDefaultMediaType(IList<MediaTypeWithFormat> supportedMediaTypes, ODataFormat specifiedFormat, out ODataFormat actualFormat)
		{
			for (int i = 0; i < supportedMediaTypes.Count; i++)
			{
				MediaTypeWithFormat mediaTypeWithFormat = supportedMediaTypes[i];
				if (specifiedFormat == null || mediaTypeWithFormat.Format == specifiedFormat)
				{
					actualFormat = mediaTypeWithFormat.Format;
					return mediaTypeWithFormat.MediaType;
				}
			}
			throw new ODataException(Strings.ODataUtils_DidNotFindDefaultMediaType(specifiedFormat));
		}

		/// <summary>
		/// Parses the accepted charsets and matches them against the supported encodings for the given <paramref name="payloadKind" />.
		/// </summary>
		/// <param name="acceptCharsetHeader">The Accept-Charset header of the request.</param>
		/// <param name="payloadKind">The <see cref="T:Microsoft.Data.OData.ODataPayloadKind" /> for which to compute the encoding.</param>
		/// <param name="mediaType">The media type used to compute the default encoding for the payload.</param>
		/// <param name="useDefaultEncoding">true if the default encoding should be returned if no acceptable charset is found; otherwise false.</param>
		/// <returns>The encoding to be used for the response.</returns>
		// Token: 0x060013DE RID: 5086 RVA: 0x0004B0E4 File Offset: 0x000492E4
		private static Encoding GetEncoding(string acceptCharsetHeader, ODataPayloadKind payloadKind, MediaType mediaType, bool useDefaultEncoding)
		{
			if (payloadKind == ODataPayloadKind.BinaryValue)
			{
				return null;
			}
			return HttpUtils.EncodingFromAcceptableCharsets(acceptCharsetHeader, mediaType, MediaTypeUtils.encodingUtf8NoPreamble, useDefaultEncoding ? MediaTypeUtils.encodingUtf8NoPreamble : null);
		}

		/// <summary>
		/// Matches the supported media types against the list of media types specified in the Accept header or ContentType header of the message. Matching follows the
		/// rules for media type matching as described in RFC 2616.
		/// </summary>
		/// <param name="sourceTypes">The set of media types to be matched against the <paramref name="targetTypes" />.</param>
		/// <param name="targetTypes">The set of media types the <paramref name="sourceTypes" /> will be matched against.</param>
		/// <returns>The best <see cref="T:Microsoft.Data.OData.MediaTypeUtils.MediaTypeMatchInfo" /> found during the matching process or null if no match was found.</returns>
		// Token: 0x060013DF RID: 5087 RVA: 0x0004B104 File Offset: 0x00049304
		private static MediaTypeUtils.MediaTypeMatchInfo MatchMediaTypes(IEnumerable<MediaType> sourceTypes, MediaType[] targetTypes)
		{
			MediaTypeUtils.MediaTypeMatchInfo mediaTypeMatchInfo = null;
			int num = 0;
			if (sourceTypes != null)
			{
				foreach (MediaType mediaType in sourceTypes)
				{
					int num2 = 0;
					foreach (MediaType mediaType2 in targetTypes)
					{
						MediaTypeUtils.MediaTypeMatchInfo mediaTypeMatchInfo2 = new MediaTypeUtils.MediaTypeMatchInfo(mediaType, mediaType2, num, num2);
						if (!mediaTypeMatchInfo2.IsMatch)
						{
							num2++;
						}
						else
						{
							if (mediaTypeMatchInfo == null)
							{
								mediaTypeMatchInfo = mediaTypeMatchInfo2;
							}
							else
							{
								int num3 = mediaTypeMatchInfo.CompareTo(mediaTypeMatchInfo2);
								if (num3 < 0)
								{
									mediaTypeMatchInfo = mediaTypeMatchInfo2;
								}
							}
							num2++;
						}
					}
					num++;
				}
			}
			if (mediaTypeMatchInfo == null)
			{
				return null;
			}
			return mediaTypeMatchInfo;
		}

		/// <summary>
		/// Converts all occurrences of the 'application/json' media type to 'application/json;odata=minimalmetadata'.
		/// This is necessary because for an accept header 'application/json, application/json;odata=verbose' 
		/// we want the result to be 'application/json;odata=minimalmetadata' although this is not compliant with the 
		/// default conneg rules (where application/json;odata=verbose would win).
		/// </summary>
		/// <param name="specifiedTypes">The parsed acceptable media types.</param>
		// Token: 0x060013E0 RID: 5088 RVA: 0x0004B1CC File Offset: 0x000493CC
		private static void ConvertApplicationJsonInAcceptableMediaTypes(IList<KeyValuePair<MediaType, string>> specifiedTypes)
		{
			if (specifiedTypes == null)
			{
				return;
			}
			for (int i = 0; i < specifiedTypes.Count; i++)
			{
				MediaType key = specifiedTypes[i].Key;
				if (HttpUtils.CompareMediaTypeNames(key.SubTypeName, "json") && HttpUtils.CompareMediaTypeNames(key.TypeName, "application"))
				{
					if (key.Parameters != null)
					{
						if (key.Parameters.Any<KeyValuePair<string, string>>((KeyValuePair<string, string> p) => HttpUtils.CompareMediaTypeParameterNames(p.Key, "odata")))
						{
							goto IL_00E6;
						}
					}
					IList<KeyValuePair<string, string>> parameters = key.Parameters;
					int num = ((parameters == null) ? 1 : (parameters.Count + 1));
					List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>(num);
					list.Add(new KeyValuePair<string, string>("odata", "minimalmetadata"));
					if (parameters != null)
					{
						list.AddRange(parameters);
					}
					specifiedTypes[i] = new KeyValuePair<MediaType, string>(new MediaType(key.TypeName, key.SubTypeName, list), specifiedTypes[i].Value);
				}
				IL_00E6:;
			}
		}

		/// <summary>An array of all the supported payload kinds.</summary>
		// Token: 0x0400070A RID: 1802
		private static readonly ODataPayloadKind[] allSupportedPayloadKinds = new ODataPayloadKind[]
		{
			ODataPayloadKind.Feed,
			ODataPayloadKind.Entry,
			ODataPayloadKind.Property,
			ODataPayloadKind.MetadataDocument,
			ODataPayloadKind.ServiceDocument,
			ODataPayloadKind.Value,
			ODataPayloadKind.BinaryValue,
			ODataPayloadKind.Collection,
			ODataPayloadKind.EntityReferenceLinks,
			ODataPayloadKind.EntityReferenceLink,
			ODataPayloadKind.Batch,
			ODataPayloadKind.Error,
			ODataPayloadKind.Parameter
		};

		/// <summary>UTF-8 encoding, without the BOM preamble.</summary>
		/// <remarks>
		/// While a BOM preamble on UTF8 is generally benign, it seems that some MIME handlers under IE6 will not 
		/// process the payload correctly when included.
		///
		/// Because the data service should include the encoding as part of the Content-Type in the response,
		/// there should be no ambiguity as to what encoding is being used.
		///
		/// For further information, see http://www.unicode.org/faq/utf_bom.html#BOM.
		/// </remarks>
		// Token: 0x0400070B RID: 1803
		private static readonly UTF8Encoding encodingUtf8NoPreamble = new UTF8Encoding(false, true);

		/// <summary>
		/// Class representing the result of matching two <see cref="T:Microsoft.Data.OData.MediaType" /> instances.
		/// </summary>
		// Token: 0x0200025B RID: 603
		private sealed class MediaTypeMatchInfo : IComparable<MediaTypeUtils.MediaTypeMatchInfo>
		{
			/// <summary>
			/// Constructor.
			/// </summary>
			/// <param name="sourceType">The source <see cref="T:Microsoft.Data.OData.MediaType" /> to match against the target type.</param>
			/// <param name="targetType">The target <see cref="T:Microsoft.Data.OData.MediaType" /> to match against the source type.</param>
			/// <param name="sourceIndex">Index of the source type in the list of all source types.</param>
			/// <param name="targetIndex">Index of the target type in the list of all target types.</param>
			// Token: 0x060013E9 RID: 5097 RVA: 0x0004B32F File Offset: 0x0004952F
			public MediaTypeMatchInfo(MediaType sourceType, MediaType targetType, int sourceIndex, int targetIndex)
			{
				this.sourceIndex = sourceIndex;
				this.targetIndex = targetIndex;
				this.MatchTypes(sourceType, targetType);
			}

			/// <summary>
			/// Index of the source type in the list of all source types.
			/// </summary>
			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x060013EA RID: 5098 RVA: 0x0004B34E File Offset: 0x0004954E
			public int SourceTypeIndex
			{
				get
				{
					return this.sourceIndex;
				}
			}

			/// <summary>
			/// Index of the target type in the list of all target types.
			/// </summary>
			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x060013EB RID: 5099 RVA: 0x0004B356 File Offset: 0x00049556
			public int TargetTypeIndex
			{
				get
				{
					return this.targetIndex;
				}
			}

			/// <summary>
			/// Represents the number of non-* matching type name parts or -1 if not matching at all.
			/// </summary>
			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x060013EC RID: 5100 RVA: 0x0004B35E File Offset: 0x0004955E
			// (set) Token: 0x060013ED RID: 5101 RVA: 0x0004B366 File Offset: 0x00049566
			public int MatchingTypeNamePartCount { get; private set; }

			/// <summary>
			/// Represents the number of matching parameters or -1 if neither the source type nor the target type have parameters.
			/// </summary>
			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x060013EE RID: 5102 RVA: 0x0004B36F File Offset: 0x0004956F
			// (set) Token: 0x060013EF RID: 5103 RVA: 0x0004B377 File Offset: 0x00049577
			public int MatchingParameterCount { get; private set; }

			/// <summary>The quality value of the target type (or -1 if none is specified).</summary>
			// Token: 0x17000408 RID: 1032
			// (get) Token: 0x060013F0 RID: 5104 RVA: 0x0004B380 File Offset: 0x00049580
			// (set) Token: 0x060013F1 RID: 5105 RVA: 0x0004B388 File Offset: 0x00049588
			public int QualityValue { get; private set; }

			/// <summary>
			/// The number of parameters of the source type that are used for comparison. All accept-parameters are ignored.
			/// </summary>
			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x060013F2 RID: 5106 RVA: 0x0004B391 File Offset: 0x00049591
			// (set) Token: 0x060013F3 RID: 5107 RVA: 0x0004B399 File Offset: 0x00049599
			public int SourceTypeParameterCountForMatching { get; private set; }

			/// <summary>
			/// true if this <see cref="T:Microsoft.Data.OData.MediaTypeUtils.MediaTypeMatchInfo" /> represents a valid match (i.e., the source and target types match/are compatible); otherwise false.
			/// </summary>
			/// <remarks>
			/// Two types are considered compatible if at least one type name part matches (or we are dealing with a wildcard)
			/// and all the parameters in the source type have been matched.
			/// </remarks>
			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x060013F4 RID: 5108 RVA: 0x0004B3A2 File Offset: 0x000495A2
			public bool IsMatch
			{
				get
				{
					return this.QualityValue != 0 && this.MatchingTypeNamePartCount >= 0 && (this.MatchingTypeNamePartCount <= 1 || this.MatchingParameterCount == -1 || this.MatchingParameterCount >= this.SourceTypeParameterCountForMatching);
				}
			}

			/// <summary>
			/// Implementation of <see cref="T:System.IComparable`1" />.
			/// </summary>
			/// <param name="other">The <see cref="T:Microsoft.Data.OData.MediaTypeUtils.MediaTypeMatchInfo" /> to compare against.</param>
			/// <returns>
			/// -1 if this instance is a worse match than <paramref name="other" />.
			/// 0 if both matches are the same.
			/// 1 if <paramref name="other" /> is a better match than this instance.
			/// </returns>
			// Token: 0x060013F5 RID: 5109 RVA: 0x0004B3DC File Offset: 0x000495DC
			public int CompareTo(MediaTypeUtils.MediaTypeMatchInfo other)
			{
				ExceptionUtils.CheckArgumentNotNull<MediaTypeUtils.MediaTypeMatchInfo>(other, "other");
				if (this.MatchingTypeNamePartCount > other.MatchingTypeNamePartCount)
				{
					return 1;
				}
				if (this.MatchingTypeNamePartCount == other.MatchingTypeNamePartCount)
				{
					if (this.MatchingParameterCount > other.MatchingParameterCount)
					{
						return 1;
					}
					if (this.MatchingParameterCount == other.MatchingParameterCount)
					{
						int num = this.QualityValue.CompareTo(other.QualityValue);
						if (num != 0)
						{
							return num;
						}
						if (other.TargetTypeIndex >= this.TargetTypeIndex)
						{
							return 1;
						}
						return -1;
					}
				}
				return -1;
			}

			/// <summary>Selects a quality value for the specified type.</summary>
			/// <param name="qualityValueText">The text representation of the quality value.</param>
			/// <returns>The quality value, in range from 0 through 1000.</returns>
			/// <remarks>See http://tools.ietf.org/html/rfc2616#section-14.1 for further details.</remarks>
			// Token: 0x060013F6 RID: 5110 RVA: 0x0004B460 File Offset: 0x00049660
			private static int ParseQualityValue(string qualityValueText)
			{
				int num = 1000;
				if (qualityValueText.Length > 0)
				{
					int num2 = 0;
					HttpUtils.ReadQualityValue(qualityValueText, ref num2, out num);
				}
				return num;
			}

			/// <summary>
			/// Tries to find a parameter with the specified <paramref name="parameterName" /> in the given list <paramref name="parameters" /> of parameters.
			/// Does not include accept extensions (i.e., parameters after the q quality value parameter)
			/// </summary>
			/// <param name="parameters">The list of parameters to search.</param>
			/// <param name="parameterName">The name of the parameter to find.</param>
			/// <param name="parameterValue">The parameter value of the parameter with the specified <paramref name="parameterName" />.</param>
			/// <returns>True if a parameter with the specified <paramref name="parameterName" /> was found; otherwise false.</returns>
			// Token: 0x060013F7 RID: 5111 RVA: 0x0004B48C File Offset: 0x0004968C
			private static bool TryFindMediaTypeParameter(IList<KeyValuePair<string, string>> parameters, string parameterName, out string parameterValue)
			{
				parameterValue = null;
				if (parameters != null)
				{
					for (int i = 0; i < parameters.Count; i++)
					{
						string key = parameters[i].Key;
						if (HttpUtils.CompareMediaTypeParameterNames(parameterName, key))
						{
							parameterValue = parameters[i].Value;
							return true;
						}
					}
				}
				return false;
			}

			/// <summary>
			/// Returns a flag indicating whether a given media type parameter name is the Http quality value parameter.
			/// </summary>
			/// <param name="parameterName">The parameter name to check.</param>
			/// <returns>True if the parameter name is for the quality value; otherwise false.</returns>
			// Token: 0x060013F8 RID: 5112 RVA: 0x0004B4DD File Offset: 0x000496DD
			private static bool IsQualityValueParameter(string parameterName)
			{
				return HttpUtils.CompareMediaTypeParameterNames("q", parameterName);
			}

			/// <summary>
			/// Matches the source type against the media type.
			/// </summary>
			/// <param name="sourceType">The source <see cref="T:Microsoft.Data.OData.MediaType" /> to match against the target type.</param>
			/// <param name="targetType">The target <see cref="T:Microsoft.Data.OData.MediaType" /> to match against the source type.</param>
			// Token: 0x060013F9 RID: 5113 RVA: 0x0004B4EC File Offset: 0x000496EC
			private void MatchTypes(MediaType sourceType, MediaType targetType)
			{
				this.MatchingTypeNamePartCount = -1;
				if (sourceType.TypeName == "*")
				{
					this.MatchingTypeNamePartCount = 0;
				}
				else if (HttpUtils.CompareMediaTypeNames(sourceType.TypeName, targetType.TypeName))
				{
					if (sourceType.SubTypeName == "*")
					{
						this.MatchingTypeNamePartCount = 1;
					}
					else if (HttpUtils.CompareMediaTypeNames(sourceType.SubTypeName, targetType.SubTypeName))
					{
						this.MatchingTypeNamePartCount = 2;
					}
				}
				this.QualityValue = 1000;
				this.SourceTypeParameterCountForMatching = 0;
				this.MatchingParameterCount = 0;
				IList<KeyValuePair<string, string>> parameters = sourceType.Parameters;
				IList<KeyValuePair<string, string>> parameters2 = targetType.Parameters;
				bool flag = parameters2 != null && parameters2.Count > 0;
				bool flag2 = parameters != null && parameters.Count > 0;
				if (flag2)
				{
					for (int i = 0; i < parameters.Count; i++)
					{
						string key = parameters[i].Key;
						if (MediaTypeUtils.MediaTypeMatchInfo.IsQualityValueParameter(key))
						{
							this.QualityValue = MediaTypeUtils.MediaTypeMatchInfo.ParseQualityValue(parameters[i].Value.Trim());
							break;
						}
						this.SourceTypeParameterCountForMatching = i + 1;
						string text;
						if (flag && MediaTypeUtils.MediaTypeMatchInfo.TryFindMediaTypeParameter(parameters2, key, out text) && string.Compare(parameters[i].Value.Trim(), text.Trim(), StringComparison.OrdinalIgnoreCase) == 0)
						{
							this.MatchingParameterCount++;
						}
					}
				}
				if (!flag2 || this.SourceTypeParameterCountForMatching == 0 || this.MatchingParameterCount == this.SourceTypeParameterCountForMatching)
				{
					this.MatchingParameterCount = -1;
				}
			}

			/// <summary>The default quality value (in the normalized range from 0 .. 1000).</summary>
			// Token: 0x04000713 RID: 1811
			private const int DefaultQualityValue = 1000;

			/// <summary>Index of the source type in the list of all source types.</summary>
			// Token: 0x04000714 RID: 1812
			private readonly int sourceIndex;

			/// <summary>Index of the target type in the list of all target types.</summary>
			// Token: 0x04000715 RID: 1813
			private readonly int targetIndex;
		}
	}
}
