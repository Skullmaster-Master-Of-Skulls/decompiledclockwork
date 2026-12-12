using System;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.Edm;
using Microsoft.Data.Edm.Library;
using Microsoft.Data.OData.Evaluation;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Base class for all OData JsonLight deserializers.
	/// </summary>
	// Token: 0x02000114 RID: 276
	internal abstract class ODataJsonLightDeserializer : ODataDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x06000761 RID: 1889 RVA: 0x000190B0 File Offset: 0x000172B0
		protected ODataJsonLightDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
			this.jsonLightInputContext = jsonLightInputContext;
		}

		/// <summary>
		/// Context for entry metadata centric responsibilities.
		/// </summary>
		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x000190C0 File Offset: 0x000172C0
		internal IODataMetadataContext MetadataContext
		{
			get
			{
				Func<IEdmEntityType, bool> operationsBoundToEntityTypeMustBeContainerQualified = base.MessageReaderSettings.ReaderBehavior.OperationsBoundToEntityTypeMustBeContainerQualified;
				IODataMetadataContext iodataMetadataContext;
				if ((iodataMetadataContext = this.metadataContext) == null)
				{
					iodataMetadataContext = (this.metadataContext = new ODataMetadataContext(base.ReadingResponse, operationsBoundToEntityTypeMustBeContainerQualified, this.JsonLightInputContext.EdmTypeResolver, base.Model, this.MetadataDocumentUri));
				}
				return iodataMetadataContext;
			}
		}

		/// <summary>
		/// Returns the <see cref="T:Microsoft.Data.OData.Json.BufferingJsonReader" /> which is to be used to read the content of the message.
		/// </summary>
		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x00019114 File Offset: 0x00017314
		internal BufferingJsonReader JsonReader
		{
			get
			{
				return this.jsonLightInputContext.JsonReader;
			}
		}

		/// <summary>Result of parsing the metadata URI for the payload (or null if none are available).</summary>
		/// <remarks>This property is only available after the ReadPayloadStart was called.</remarks>
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x00019121 File Offset: 0x00017321
		internal ODataJsonLightMetadataUriParseResult MetadataUriParseResult
		{
			get
			{
				return this.metadataUriParseResult;
			}
		}

		/// <summary>
		/// The Json lite input context to use for reading.
		/// </summary>
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x00019129 File Offset: 0x00017329
		protected ODataJsonLightInputContext JsonLightInputContext
		{
			get
			{
				return this.jsonLightInputContext;
			}
		}

		/// <summary>
		/// Gets the metadata document Uri from the MetadataUriParseResult.
		/// </summary>
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x00019134 File Offset: 0x00017334
		private Uri MetadataDocumentUri
		{
			get
			{
				return (this.MetadataUriParseResult != null && this.MetadataUriParseResult.MetadataDocumentUri != null) ? this.MetadataUriParseResult.MetadataDocumentUri : null;
			}
		}

		/// <summary>
		/// Parses the name of a property and returns the property name and annotation name if the property is a property annotation.
		/// </summary>
		/// <param name="propertyAnnotationName">The property name to parse.</param>
		/// <param name="propertyName">The name of the annotated property, or null if the property is not a property annotation.</param>
		/// <param name="annotationName">The annotation name, or null if the property is not a property annotation.</param>
		/// <returns>true if the <paramref name="propertyAnnotationName" /> is a property annotation, false otherwise.</returns>
		// Token: 0x06000767 RID: 1895 RVA: 0x0001916C File Offset: 0x0001736C
		internal static bool TryParsePropertyAnnotation(string propertyAnnotationName, out string propertyName, out string annotationName)
		{
			int num = propertyAnnotationName.IndexOf('@');
			if (num <= 0 || num == propertyAnnotationName.Length - 1)
			{
				propertyName = null;
				annotationName = null;
				return false;
			}
			propertyName = propertyAnnotationName.Substring(0, num);
			annotationName = propertyAnnotationName.Substring(num + 1);
			return true;
		}

		/// <summary>
		/// Read the start of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="payloadKind">The kind of payload we are reading; this guides the parsing of the metadata URI.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker.</param>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <param name="allowEmptyPayload">true if we allow a comletely empty payload; otherwise false.</param>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first property of the payload after having read (or skipped) the metadata URI property.
		///                 Or the reader is positioned on an end-object node if there are no properties (other than the metadata URI which is required in responses and optional in requests).
		/// </remarks>
		// Token: 0x06000768 RID: 1896 RVA: 0x000191B0 File Offset: 0x000173B0
		internal void ReadPayloadStart(ODataPayloadKind payloadKind, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool isReadingNestedPayload, bool allowEmptyPayload)
		{
			string text = this.ReadPayloadStartImplementation(payloadKind, duplicatePropertyNamesChecker, isReadingNestedPayload, allowEmptyPayload);
			ODataJsonLightMetadataUriParseResult odataJsonLightMetadataUriParseResult = null;
			if (!isReadingNestedPayload && payloadKind != ODataPayloadKind.Error)
			{
				odataJsonLightMetadataUriParseResult = ((this.jsonLightInputContext.PayloadKindDetectionState == null) ? null : this.jsonLightInputContext.PayloadKindDetectionState.MetadataUriParseResult);
				if (odataJsonLightMetadataUriParseResult == null && text != null)
				{
					odataJsonLightMetadataUriParseResult = ODataJsonLightMetadataUriParser.Parse(base.Model, text, payloadKind, base.Version, base.MessageReaderSettings.ReaderBehavior);
				}
			}
			this.metadataUriParseResult = odataJsonLightMetadataUriParseResult;
		}

		/// <summary>
		/// Read the start of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="payloadKind">The kind of payload we are reading; this guides the parsing of the metadata URI.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker.</param>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <param name="allowEmptyPayload">true if we allow a comletely empty payload; otherwise false.</param>
		/// <returns>The parsed metadata URI.</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first property of the payload after having read (or skipped) the metadata URI property.
		///                 Or the reader is positioned on an end-object node if there are no properties (other than the metadata URI which is required in responses and optional in requests).
		/// </remarks>
		// Token: 0x06000769 RID: 1897 RVA: 0x000192F4 File Offset: 0x000174F4
		internal Task ReadPayloadStartAsync(ODataPayloadKind payloadKind, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool isReadingNestedPayload, bool allowEmptyPayload)
		{
			return TaskUtils.GetTaskForSynchronousOperation(delegate
			{
				string text = this.ReadPayloadStartImplementation(payloadKind, duplicatePropertyNamesChecker, isReadingNestedPayload, allowEmptyPayload);
				if (!isReadingNestedPayload && payloadKind != ODataPayloadKind.Error)
				{
					this.metadataUriParseResult = ((this.jsonLightInputContext.PayloadKindDetectionState == null) ? null : this.jsonLightInputContext.PayloadKindDetectionState.MetadataUriParseResult);
					if (this.metadataUriParseResult == null && text != null)
					{
						this.metadataUriParseResult = ODataJsonLightMetadataUriParser.Parse(this.Model, text, payloadKind, this.Version, this.MessageReaderSettings.ReaderBehavior);
					}
				}
			});
		}

		/// <summary>
		/// Reads the end of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <remarks>
		/// Pre-Condition:  any node:                when reading response or a nested payload, will fail if find anything else then EndObject.
		///                 JsonNodeType.EndOfInput: otherwise
		/// Post-Condition: JsonNodeType.EndOfInput
		/// </remarks>
		// Token: 0x0600076A RID: 1898 RVA: 0x0001933C File Offset: 0x0001753C
		internal void ReadPayloadEnd(bool isReadingNestedPayload)
		{
		}

		/// <summary>
		/// Reads and validates a string value from the json reader.
		/// </summary>
		/// <param name="annotationName">The name of the annotation being read (used for error reporting).</param>
		/// <returns>The string that was read.</returns>
		// Token: 0x0600076B RID: 1899 RVA: 0x00019340 File Offset: 0x00017540
		internal string ReadAndValidateAnnotationStringValue(string annotationName)
		{
			string text = this.JsonReader.ReadStringValue(annotationName);
			ODataJsonLightReaderUtils.ValidateAnnotationStringValue(text, annotationName);
			return text;
		}

		/// <summary>
		/// Reads and validates a string value from the json reader and processes it as a Uri.
		/// </summary>
		/// <param name="annotationName">The name of the annotation being read (used for error reporting).</param>
		/// <returns>The Uri that was read.</returns>
		// Token: 0x0600076C RID: 1900 RVA: 0x00019364 File Offset: 0x00017564
		internal Uri ReadAndValidateAnnotationStringValueAsUri(string annotationName)
		{
			string text = this.ReadAndValidateAnnotationStringValue(annotationName);
			return this.ProcessUriFromPayload(text);
		}

		/// <summary>
		/// Reads and validates a string value from the json reader and processes it as a long.
		/// </summary>
		/// <param name="annotationName">The name of the annotation being read (used for error reporting).</param>
		/// <returns>The long that was read.</returns>
		// Token: 0x0600076D RID: 1901 RVA: 0x00019380 File Offset: 0x00017580
		internal long ReadAndValidateAnnotationStringValueAsLong(string annotationName)
		{
			string text = this.ReadAndValidateAnnotationStringValue(annotationName);
			return (long)ODataJsonLightReaderUtils.ConvertValue(text, EdmCoreModel.Instance.GetInt64(false), base.MessageReaderSettings, base.Version, true, annotationName);
		}

		/// <summary>
		/// Given a URI from the payload, this method will try to make it absolute, or fail otherwise.
		/// </summary>
		/// <param name="uriFromPayload">The URI string from the payload to process.</param>
		/// <returns>An absolute URI to report.</returns>
		// Token: 0x0600076E RID: 1902 RVA: 0x000193BC File Offset: 0x000175BC
		internal Uri ProcessUriFromPayload(string uriFromPayload)
		{
			Uri uri = new Uri(uriFromPayload, UriKind.RelativeOrAbsolute);
			Uri metadataDocumentUri = this.MetadataDocumentUri;
			Uri uri2 = this.JsonLightInputContext.ResolveUri(metadataDocumentUri, uri);
			if (uri2 != null)
			{
				return uri2;
			}
			if (!uri.IsAbsoluteUri)
			{
				if (metadataDocumentUri == null)
				{
					throw new ODataException(Strings.ODataJsonLightDeserializer_RelativeUriUsedWithouODataMetadataAnnotation(uriFromPayload, "odata.metadata"));
				}
				uri = UriUtils.UriToAbsoluteUri(metadataDocumentUri, uri);
			}
			return uri;
		}

		/// <summary>
		/// Parses JSON object property starting with the current position of the JSON reader.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use, it will also store the property annotations found.</param>
		/// <param name="readPropertyAnnotationValue">Function called to read property annotation value.</param>
		/// <param name="handleProperty">Function callback to handle to resule of parse property.</param>
		// Token: 0x0600076F RID: 1903 RVA: 0x0001941C File Offset: 0x0001761C
		internal void ProcessProperty(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, Func<string, object> readPropertyAnnotationValue, Action<ODataJsonLightDeserializer.PropertyParsingResult, string> handleProperty)
		{
			string text;
			ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult = this.ParseProperty(duplicatePropertyNamesChecker, readPropertyAnnotationValue, out text);
			while (propertyParsingResult == ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation && this.ShouldSkipCustomInstanceAnnotation(text))
			{
				duplicatePropertyNamesChecker.MarkPropertyAsProcessed(text);
				this.JsonReader.SkipValue();
				propertyParsingResult = this.ParseProperty(duplicatePropertyNamesChecker, readPropertyAnnotationValue, out text);
			}
			handleProperty(propertyParsingResult, text);
			if (propertyParsingResult != ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject)
			{
				duplicatePropertyNamesChecker.MarkPropertyAsProcessed(text);
			}
		}

		/// <summary>
		/// Asserts that the JSON reader is positioned on one of the specified node types.
		/// </summary>
		/// <param name="allowedNodeTypes">The node types which should appear at this point.</param>
		// Token: 0x06000770 RID: 1904 RVA: 0x00019472 File Offset: 0x00017672
		[Conditional("DEBUG")]
		internal void AssertJsonCondition(params JsonNodeType[] allowedNodeTypes)
		{
		}

		/// <summary>
		/// Returns true if <paramref name="annotationName" /> should be skipped by the reader; false otherwise.
		/// </summary>
		/// <param name="annotationName">The custom instance annotation name in question.</param>
		/// <returns>Returns true if <paramref name="annotationName" /> should be skipped by the reader; false otherwise.</returns>
		// Token: 0x06000771 RID: 1905 RVA: 0x00019474 File Offset: 0x00017674
		private bool ShouldSkipCustomInstanceAnnotation(string annotationName)
		{
			return (!(this is ODataJsonLightErrorDeserializer) || base.MessageReaderSettings.ShouldIncludeAnnotation != null) && base.MessageReaderSettings.ShouldSkipAnnotation(annotationName);
		}

		/// <summary>
		/// If <paramref name="annotationName" /> is under the odata namespace but is not known to ODataLib, move the JSON reader forward to skip the
		/// annotation name and value then return true; return false otherwise.
		/// </summary>
		/// <remarks>
		/// The unknown odata annotation is skipped so that when this version of the reader reads a feed produced by a future version of ODataLib
		/// that contains an odata annotation that is not recognized on this version, we would simply ignore the annotation rather than failing.
		/// Note that when we add new odata annotations that cannot be skipped, we would bump the protocol version.
		/// </remarks>
		/// <param name="annotationName">The annotation name in question.</param>
		/// <param name="skippedRawJson">Outputs the skipped raw json string.</param>
		/// <returns>Returns true if the annotation name and value is skipped; returns false otherwise.</returns>
		// Token: 0x06000772 RID: 1906 RVA: 0x0001949C File Offset: 0x0001769C
		private bool SkippedOverUnknownODataAnnotation(string annotationName, out string skippedRawJson)
		{
			if (ODataAnnotationNames.IsUnknownODataAnnotationName(annotationName))
			{
				this.JsonReader.Read();
				StringBuilder stringBuilder = new StringBuilder();
				this.JsonReader.SkipValue(stringBuilder);
				skippedRawJson = stringBuilder.ToString();
				return true;
			}
			skippedRawJson = null;
			return false;
		}

		/// <summary>
		/// Parses JSON object property starting with the current position of the JSON reader.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker to use, it will also store the property annotations found.</param>
		/// <param name="readPropertyAnnotationValue">Function called to read property annotation value.</param>
		/// <param name="parsedPropertyName">The name of the property or instance annotation found.</param>
		/// <returns>
		/// PropertyWithValue - a property with value was found. The <paramref name="parsedPropertyName" /> contains the name of the property.
		///                     The reader is positioned on the property value.
		/// PropertyWithoutValue - a property without a value was found. The <paramref name="parsedPropertyName" /> contains the name of the property.
		///                        The reader is positioned on the node after property annotations (so either a property or end of object).
		/// ODataInstanceAnnotation - an odata instance annotation was found. The <paramref name="parsedPropertyName" /> contains the name of the annotation.
		///                      The reader is positioned on the value of the annotation.
		/// CustomInstanceAnnotation - a custom instance annotation was found. The <paramref name="parsedPropertyName" /> contains the name of the annotation.
		///                      The reader is positioned on the value of the annotation.
		/// MetadataReferenceProperty - a property which is a reference into the metadata was found.
		///                             The reader is positioned on the value of the property.
		/// EndOfObject - end of the object scope was reached and no properties are to be reported. The <paramref name="parsedPropertyName" /> is null.
		///               This can only happen if there's a property annotation which is ignored (for example custom one) at the end of the object.
		/// </returns>
		// Token: 0x06000773 RID: 1907 RVA: 0x000194E0 File Offset: 0x000176E0
		private ODataJsonLightDeserializer.PropertyParsingResult ParseProperty(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, Func<string, object> readPropertyAnnotationValue, out string parsedPropertyName)
		{
			string text = null;
			parsedPropertyName = null;
			while (this.JsonReader.NodeType == JsonNodeType.Property)
			{
				string propertyName = this.JsonReader.GetPropertyName();
				string text2;
				string text3;
				bool flag = ODataJsonLightDeserializer.TryParsePropertyAnnotation(propertyName, out text2, out text3);
				text2 = text2 ?? propertyName;
				if (parsedPropertyName != null && string.CompareOrdinal(parsedPropertyName, text2) != 0)
				{
					if (ODataJsonLightReaderUtils.IsAnnotationProperty(parsedPropertyName))
					{
						throw new ODataException(Strings.ODataJsonLightDeserializer_AnnotationTargetingInstanceAnnotationWithoutValue(text, parsedPropertyName));
					}
					return ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue;
				}
				else
				{
					duplicatePropertyNamesChecker.AnnotationCollector.ShouldCollectAnnotation = base.MessageReaderSettings.UndeclaredPropertyBehaviorKinds == ODataUndeclaredPropertyBehaviorKinds.SupportUndeclaredValueProperty;
					string text4 = null;
					if (flag)
					{
						duplicatePropertyNamesChecker.AnnotationCollector.TryPeekAndCollectAnnotationRawJson(this.JsonReader, text2, text3);
						if (ODataJsonLightReaderUtils.IsAnnotationProperty(text2) || !this.SkippedOverUnknownODataAnnotation(text3, out text4))
						{
							parsedPropertyName = text2;
							text = text3;
							this.ProcessPropertyAnnotation(text2, text3, duplicatePropertyNamesChecker, readPropertyAnnotationValue);
						}
					}
					else if (this.SkippedOverUnknownODataAnnotation(text2, out text4))
					{
						duplicatePropertyNamesChecker.AnnotationCollector.TryAddPropertyAnnotationRawJson("", text2, text4);
					}
					else
					{
						this.JsonReader.Read();
						parsedPropertyName = text2;
						if (ODataJsonLightUtils.IsMetadataReferenceProperty(text2))
						{
							return ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty;
						}
						if (!ODataJsonLightReaderUtils.IsAnnotationProperty(text2))
						{
							return ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue;
						}
						duplicatePropertyNamesChecker.AnnotationCollector.TryPeekAndCollectAnnotationRawJson(this.JsonReader, "", text2);
						if (ODataJsonLightReaderUtils.IsODataAnnotationName(text2))
						{
							return ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation;
						}
						return ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation;
					}
				}
			}
			if (parsedPropertyName == null)
			{
				return ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject;
			}
			if (ODataJsonLightReaderUtils.IsAnnotationProperty(parsedPropertyName))
			{
				throw new ODataException(Strings.ODataJsonLightDeserializer_AnnotationTargetingInstanceAnnotationWithoutValue(text, parsedPropertyName));
			}
			return ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue;
		}

		/// <summary>
		/// Process the current property annotation.
		/// </summary>
		/// <param name="annotatedPropertyName">The name being annotated. Can be a property or an instance annotation.</param>
		/// <param name="annotationName">The annotation targeting the <paramref name="annotatedPropertyName" />.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker.</param>
		/// <param name="readPropertyAnnotationValue">Callback to read the property annotation value.</param>
		// Token: 0x06000774 RID: 1908 RVA: 0x0001962C File Offset: 0x0001782C
		private void ProcessPropertyAnnotation(string annotatedPropertyName, string annotationName, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, Func<string, object> readPropertyAnnotationValue)
		{
			if (ODataJsonLightReaderUtils.IsAnnotationProperty(annotatedPropertyName) && string.CompareOrdinal(annotationName, "odata.type") != 0)
			{
				throw new ODataException(Strings.ODataJsonLightDeserializer_OnlyODataTypeAnnotationCanTargetInstanceAnnotation(annotationName, annotatedPropertyName, "odata.type"));
			}
			this.JsonReader.Read();
			if (ODataJsonLightReaderUtils.IsODataAnnotationName(annotationName))
			{
				duplicatePropertyNamesChecker.AddODataPropertyAnnotation(annotatedPropertyName, annotationName, readPropertyAnnotationValue(annotationName));
				return;
			}
			duplicatePropertyNamesChecker.AddCustomPropertyAnnotation(annotatedPropertyName, annotationName);
			this.JsonReader.SkipValue();
		}

		/// <summary>
		/// Read the start of the top-level data wrapper in JSON responses.
		/// </summary>
		/// <param name="payloadKind">The kind of payload we are reading; this guides the parsing of the metadata URI.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker.</param>
		/// <param name="isReadingNestedPayload">true if we are deserializing a nested payload, e.g. an entry, a feed or a collection within a parameters payload.</param>
		/// <param name="allowEmptyPayload">true if we allow a comletely empty payload; otherwise false.</param>
		/// <returns>The value of the metadata URI annotation (or null if it was not found).</returns>
		/// <remarks>
		/// Pre-Condition:  JsonNodeType.None:      assumes that the JSON reader has not been used yet when not reading a nested payload.
		/// Post-Condition: The reader is positioned on the first property of the payload after having read (or skipped) the metadata URI property.
		///                 Or the reader is positioned on an end-object node if there are no properties (other than the metadata URI which is required in responses and optional in requests).
		/// </remarks>
		// Token: 0x06000775 RID: 1909 RVA: 0x00019698 File Offset: 0x00017898
		private string ReadPayloadStartImplementation(ODataPayloadKind payloadKind, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool isReadingNestedPayload, bool allowEmptyPayload)
		{
			if (!isReadingNestedPayload)
			{
				this.JsonReader.Read();
				if (allowEmptyPayload && this.JsonReader.NodeType == JsonNodeType.EndOfInput)
				{
					return null;
				}
				this.JsonReader.ReadStartObject();
				if (payloadKind != ODataPayloadKind.Error)
				{
					bool flag = this.jsonLightInputContext.ReadingResponse && (this.jsonLightInputContext.PayloadKindDetectionState == null || this.jsonLightInputContext.PayloadKindDetectionState.MetadataUriParseResult == null);
					return this.ReadMetadataUriAnnotation(payloadKind, duplicatePropertyNamesChecker, flag);
				}
			}
			return null;
		}

		/// <summary>
		/// Reads the odata.metadata annotation.
		/// </summary>
		/// <param name="payloadKind">The payload kind for which to read the metadata URI.</param>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker.</param>
		/// <param name="failOnMissingMetadataUriAnnotation">true if the method should fail if the metadata URI annotation is missing, false if that can be ignored.</param>
		/// <returns>The value of the metadata URI annotation.</returns>
		// Token: 0x06000776 RID: 1910 RVA: 0x00019718 File Offset: 0x00017918
		private string ReadMetadataUriAnnotation(ODataPayloadKind payloadKind, DuplicatePropertyNamesChecker duplicatePropertyNamesChecker, bool failOnMissingMetadataUriAnnotation)
		{
			if (this.JsonReader.NodeType != JsonNodeType.Property)
			{
				if (!failOnMissingMetadataUriAnnotation || payloadKind == ODataPayloadKind.Unsupported)
				{
					return null;
				}
				throw new ODataException(Strings.ODataJsonLightDeserializer_MetadataLinkNotFoundAsFirstProperty);
			}
			else
			{
				string propertyName = this.JsonReader.GetPropertyName();
				if (string.CompareOrdinal("odata.metadata", propertyName) == 0)
				{
					if (duplicatePropertyNamesChecker != null)
					{
						duplicatePropertyNamesChecker.MarkPropertyAsProcessed(propertyName);
					}
					this.JsonReader.ReadNext();
					return this.JsonReader.ReadStringValue();
				}
				if (!failOnMissingMetadataUriAnnotation || payloadKind == ODataPayloadKind.Unsupported)
				{
					return null;
				}
				throw new ODataException(Strings.ODataJsonLightDeserializer_MetadataLinkNotFoundAsFirstProperty);
			}
		}

		/// <summary>The JsonLight input context to use for reading.</summary>
		// Token: 0x040002C4 RID: 708
		private readonly ODataJsonLightInputContext jsonLightInputContext;

		/// <summary>Context for entry etadata centric responsibilities.</summary>
		// Token: 0x040002C5 RID: 709
		private IODataMetadataContext metadataContext;

		/// <summary>Result of parsing the metadata URI for the payload (or null if none are available).</summary>
		/// <remarks>This field is only available after the ReadPayloadStart was called.</remarks>
		// Token: 0x040002C6 RID: 710
		private ODataJsonLightMetadataUriParseResult metadataUriParseResult;

		/// <summary>Possible results of parsing JSON object property.</summary>
		// Token: 0x02000115 RID: 277
		internal enum PropertyParsingResult
		{
			/// <summary>An end of object was reached without any property to be reported.</summary>
			// Token: 0x040002C8 RID: 712
			EndOfObject,
			/// <summary>A property with value was found.</summary>
			// Token: 0x040002C9 RID: 713
			PropertyWithValue,
			/// <summary>A property without value was found.</summary>
			// Token: 0x040002CA RID: 714
			PropertyWithoutValue,
			/// <summary>A 'odata' instance annotation was found.</summary>
			// Token: 0x040002CB RID: 715
			ODataInstanceAnnotation,
			/// <summary>A custom instance annotation was found.</summary>
			// Token: 0x040002CC RID: 716
			CustomInstanceAnnotation,
			/// <summary>A metadata reference property was found.</summary>
			// Token: 0x040002CD RID: 717
			MetadataReferenceProperty
		}
	}
}
