using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight deserializer for parameter payloads.
	/// </summary>
	// Token: 0x02000166 RID: 358
	internal sealed class ODataJsonLightParameterDeserializer : ODataJsonLightPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="parameterReader">The JSON Light parameter reader.</param>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x060009EF RID: 2543 RVA: 0x000202A1 File Offset: 0x0001E4A1
		internal ODataJsonLightParameterDeserializer(ODataJsonLightParameterReader parameterReader, ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
			this.parameterReader = parameterReader;
		}

		/// <summary>
		/// Reads the next parameter from the parameters payload.
		/// </summary>
		/// <param name="duplicatePropertyNamesChecker">The duplicate property names checker used to read a parameter payload.</param>
		/// <returns>true if a parameter was read from the payload; otherwise false.</returns>
		/// <remarks>
		/// Pre-Condition:  Property or EndObject   the property node of the parameter to read or the end object node if there are not parameters
		/// Post-Condition: Property or EndObject   the node after the property value of a primitive, complex or null collection parameter
		///                 Any                     the start of the value representing a non-null collection parameter (the collection reader will fail if this is not a StartArray node)
		/// </remarks>
		// Token: 0x060009F0 RID: 2544 RVA: 0x000204AC File Offset: 0x0001E6AC
		internal bool ReadNextParameter(DuplicatePropertyNamesChecker duplicatePropertyNamesChecker)
		{
			bool parameterRead = false;
			if (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				bool foundCustomInstanceAnnotation = false;
				base.ProcessProperty(duplicatePropertyNamesChecker, ODataJsonLightParameterDeserializer.propertyAnnotationValueReader, delegate(ODataJsonLightDeserializer.PropertyParsingResult propertyParsingResult, string parameterName)
				{
					switch (propertyParsingResult)
					{
					case ODataJsonLightDeserializer.PropertyParsingResult.EndOfObject:
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithValue:
					{
						IEdmTypeReference parameterTypeReference = this.parameterReader.GetParameterTypeReference(parameterName);
						object obj;
						ODataParameterReaderState odataParameterReaderState;
						switch (parameterTypeReference.TypeKind())
						{
						case EdmTypeKind.Primitive:
						{
							IEdmPrimitiveTypeReference edmPrimitiveTypeReference = parameterTypeReference.AsPrimitive();
							if (edmPrimitiveTypeReference.PrimitiveKind() == EdmPrimitiveTypeKind.Stream)
							{
								throw new ODataException(Strings.ODataJsonLightParameterDeserializer_UnsupportedPrimitiveParameterType(parameterName, edmPrimitiveTypeReference.PrimitiveKind()));
							}
							obj = this.ReadNonEntityValue(null, edmPrimitiveTypeReference, null, null, true, false, false, parameterName);
							odataParameterReaderState = ODataParameterReaderState.Value;
							goto IL_01A4;
						}
						case EdmTypeKind.Complex:
							obj = this.ReadNonEntityValue(null, parameterTypeReference, null, null, true, false, false, parameterName);
							odataParameterReaderState = ODataParameterReaderState.Value;
							goto IL_01A4;
						case EdmTypeKind.Collection:
							obj = null;
							if (this.JsonReader.NodeType == JsonNodeType.PrimitiveValue)
							{
								obj = this.JsonReader.ReadPrimitiveValue();
								if (obj != null)
								{
									throw new ODataException(Strings.ODataJsonLightParameterDeserializer_NullCollectionExpected(JsonNodeType.PrimitiveValue, obj));
								}
								odataParameterReaderState = ODataParameterReaderState.Value;
								goto IL_01A4;
							}
							else
							{
								if (((IEdmCollectionType)parameterTypeReference.Definition).ElementType.TypeKind() == EdmTypeKind.Entity)
								{
									throw new ODataException(Strings.ODataJsonLightParameterDeserializer_UnsupportedParameterTypeKind(parameterName, "Entity Collection"));
								}
								odataParameterReaderState = ODataParameterReaderState.Collection;
								goto IL_01A4;
							}
							break;
						}
						throw new ODataException(Strings.ODataJsonLightParameterDeserializer_UnsupportedParameterTypeKind(parameterName, parameterTypeReference.TypeKind()));
						IL_01A4:
						parameterRead = true;
						this.parameterReader.EnterScope(odataParameterReaderState, parameterName, obj);
						return;
					}
					case ODataJsonLightDeserializer.PropertyParsingResult.PropertyWithoutValue:
						throw new ODataException(Strings.ODataJsonLightParameterDeserializer_PropertyAnnotationWithoutPropertyForParameters(parameterName));
					case ODataJsonLightDeserializer.PropertyParsingResult.ODataInstanceAnnotation:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedAnnotationProperties(parameterName));
					case ODataJsonLightDeserializer.PropertyParsingResult.CustomInstanceAnnotation:
						this.JsonReader.SkipValue();
						foundCustomInstanceAnnotation = true;
						return;
					case ODataJsonLightDeserializer.PropertyParsingResult.MetadataReferenceProperty:
						throw new ODataException(Strings.ODataJsonLightPropertyAndValueDeserializer_UnexpectedMetadataReferenceProperty(parameterName));
					default:
						throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataJsonLightParameterDeserializer_ReadNextParameter));
					}
				});
				if (foundCustomInstanceAnnotation)
				{
					return this.ReadNextParameter(duplicatePropertyNamesChecker);
				}
			}
			if (!parameterRead && base.JsonReader.NodeType == JsonNodeType.EndObject)
			{
				base.JsonReader.ReadEndObject();
				base.ReadPayloadEnd(false);
				if (this.parameterReader.State != ODataParameterReaderState.Start)
				{
					this.parameterReader.PopScope(this.parameterReader.State);
				}
				this.parameterReader.PopScope(ODataParameterReaderState.Start);
				this.parameterReader.EnterScope(ODataParameterReaderState.Completed, null, null);
			}
			return parameterRead;
		}

		/// <summary>OData property annotation reader for parameter payloads.</summary>
		/// <remarks>OData property annotations are not supported in parameter payloads.</remarks>
		// Token: 0x040003A2 RID: 930
		private static readonly Func<string, object> propertyAnnotationValueReader = delegate(string annotationName)
		{
			throw new ODataException(Strings.ODataJsonLightParameterDeserializer_PropertyAnnotationForParameters);
		};

		/// <summary>The JSON Light parameter reader.</summary>
		// Token: 0x040003A3 RID: 931
		private readonly ODataJsonLightParameterReader parameterReader;
	}
}
