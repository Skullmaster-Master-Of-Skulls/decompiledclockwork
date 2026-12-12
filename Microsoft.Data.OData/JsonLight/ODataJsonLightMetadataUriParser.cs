using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// Parser for odata metadata URIs used in JSON Lite.
	/// </summary>
	// Token: 0x02000167 RID: 359
	internal sealed class ODataJsonLightMetadataUriParser
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Microsoft.Data.OData.JsonLight.ODataJsonLightMetadataUriParseResult" /> class.
		/// </summary>
		/// <param name="model">The model to use when resolving the target of the URI.</param>
		/// <param name="metadataUriFromPayload">The metadata URI read from the payload.</param>
		// Token: 0x060009F3 RID: 2547 RVA: 0x000205B2 File Offset: 0x0001E7B2
		private ODataJsonLightMetadataUriParser(IEdmModel model, Uri metadataUriFromPayload)
		{
			if (!model.IsUserModel())
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_NoModel);
			}
			this.model = model;
			this.parseResult = new ODataJsonLightMetadataUriParseResult(metadataUriFromPayload);
		}

		/// <summary>
		/// Creates a metadata URI parser and parses the metadata URI read from the payload.
		/// </summary>
		/// <param name="model">The model to use when resolving the target of the URI.</param>
		/// <param name="metadataUriFromPayload">The string value of the odata.metadata annotation read from the payload.</param>
		/// <param name="payloadKind">The payload kind we expect the metadata URI to conform to.</param>
		/// <param name="version">The OData version to use for determining the set of built-in functions available.</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <returns>The result from parsing the metadata URI.</returns>
		// Token: 0x060009F4 RID: 2548 RVA: 0x000205E0 File Offset: 0x0001E7E0
		internal static ODataJsonLightMetadataUriParseResult Parse(IEdmModel model, string metadataUriFromPayload, ODataPayloadKind payloadKind, ODataVersion version, ODataReaderBehavior readerBehavior)
		{
			if (metadataUriFromPayload == null)
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_NullMetadataDocumentUri);
			}
			Uri uri = new Uri(metadataUriFromPayload, UriKind.Absolute);
			ODataJsonLightMetadataUriParser odataJsonLightMetadataUriParser = new ODataJsonLightMetadataUriParser(model, uri);
			odataJsonLightMetadataUriParser.TokenizeMetadataUri();
			odataJsonLightMetadataUriParser.ParseMetadataUri(payloadKind, readerBehavior, version);
			return odataJsonLightMetadataUriParser.parseResult;
		}

		/// <summary>
		/// Extracts the value of the $select query option from the specified fragment.
		/// </summary>
		/// <param name="fragment">The fragment to extract the $select query option from.</param>
		/// <returns>The value of the $select query option or null if none exists.</returns>
		// Token: 0x060009F5 RID: 2549 RVA: 0x00020624 File Offset: 0x0001E824
		private static string ExtractSelectQueryOption(string fragment)
		{
			int num = fragment.IndexOf(ODataJsonLightMetadataUriParser.SelectQueryOptionStart, StringComparison.Ordinal);
			if (num < 0)
			{
				return null;
			}
			int num2 = num + ODataJsonLightMetadataUriParser.SelectQueryOptionStart.Length;
			int num3 = fragment.IndexOf('&', num2);
			string text;
			if (num3 < 0)
			{
				text = fragment.Substring(num2);
			}
			else
			{
				text = fragment.Substring(num2, num3 - num2);
			}
			return text.Trim();
		}

		/// <summary>
		/// Parses a metadata URI read from the payload into its parts.
		/// </summary>
		// Token: 0x060009F6 RID: 2550 RVA: 0x0002067C File Offset: 0x0001E87C
		private void TokenizeMetadataUri()
		{
			Uri metadataUri = this.parseResult.MetadataUri;
			UriBuilder uriBuilder = new UriBuilder(metadataUri)
			{
				Fragment = null
			};
			this.parseResult.MetadataDocumentUri = uriBuilder.Uri;
			this.parseResult.Fragment = metadataUri.GetComponents(UriComponents.Fragment, UriFormat.Unescaped);
		}

		/// <summary>
		/// Applies the model and validates the metadata URI against it.
		/// </summary>
		/// <param name="expectedPayloadKind">The payload kind we expect the metadata URI to conform to.</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <param name="version">The version of the payload being read.</param>
		// Token: 0x060009F7 RID: 2551 RVA: 0x000206CC File Offset: 0x0001E8CC
		private void ParseMetadataUri(ODataPayloadKind expectedPayloadKind, ODataReaderBehavior readerBehavior, ODataVersion version)
		{
			ODataPayloadKind odataPayloadKind = this.ParseMetadataUriFragment(this.parseResult.Fragment, readerBehavior, version);
			bool flag = odataPayloadKind == expectedPayloadKind || expectedPayloadKind == ODataPayloadKind.Unsupported;
			if (odataPayloadKind == ODataPayloadKind.Collection)
			{
				this.parseResult.DetectedPayloadKinds = new ODataPayloadKind[]
				{
					ODataPayloadKind.Collection,
					ODataPayloadKind.Property
				};
				if (expectedPayloadKind == ODataPayloadKind.Property)
				{
					flag = true;
				}
			}
			else
			{
				this.parseResult.DetectedPayloadKinds = new ODataPayloadKind[] { odataPayloadKind };
			}
			if (!flag)
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_MetadataUriDoesNotMatchExpectedPayloadKind(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), expectedPayloadKind.ToString()));
			}
			string selectQueryOption = this.parseResult.SelectQueryOption;
			if (selectQueryOption != null && odataPayloadKind != ODataPayloadKind.Feed && odataPayloadKind != ODataPayloadKind.Entry)
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidPayloadKindWithSelectQueryOption(expectedPayloadKind.ToString()));
			}
		}

		/// <summary>
		/// Parses the fragment of a metadata URI.
		/// </summary>
		/// <param name="fragment">The fragment to parse</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <param name="version">The OData version to use for determining the set of built-in functions available.</param>
		/// <returns>The detected payload kind based on parsing the fragment.</returns>
		// Token: 0x060009F8 RID: 2552 RVA: 0x00020870 File Offset: 0x0001EA70
		private ODataPayloadKind ParseMetadataUriFragment(string fragment, ODataReaderBehavior readerBehavior, ODataVersion version)
		{
			int num = fragment.IndexOf('&');
			if (num > 0)
			{
				string text = fragment.Substring(num);
				this.parseResult.SelectQueryOption = ODataJsonLightMetadataUriParser.ExtractSelectQueryOption(text);
				fragment = fragment.Substring(0, num);
			}
			string[] parts = fragment.Split(new char[] { '/' });
			int num2 = parts.Length;
			EdmTypeResolver edmTypeResolver = new EdmTypeReaderResolver(this.model, readerBehavior, version);
			int num3 = fragment.IndexOf("$links", StringComparison.Ordinal);
			ODataPayloadKind odataPayloadKind;
			if (num3 > -1)
			{
				odataPayloadKind = this.ParseAssociationLinks(edmTypeResolver, num2, parts, readerBehavior, version);
			}
			else
			{
				switch (num2)
				{
				case 1:
					if (fragment.Length == 0)
					{
						odataPayloadKind = ODataPayloadKind.ServiceDocument;
					}
					else if (parts[0].Equals("Edm.Null", StringComparison.OrdinalIgnoreCase))
					{
						odataPayloadKind = ODataPayloadKind.Property;
						this.parseResult.IsNullProperty = true;
					}
					else
					{
						IEdmEntitySet edmEntitySet = this.model.ResolveEntitySet(parts[0]);
						if (edmEntitySet != null)
						{
							this.parseResult.EntitySet = edmEntitySet;
							this.parseResult.EdmType = edmTypeResolver.GetElementType(edmEntitySet);
							odataPayloadKind = ODataPayloadKind.Feed;
						}
						else
						{
							this.parseResult.EdmType = this.ResolveType(parts[0], readerBehavior, version);
							odataPayloadKind = ((this.parseResult.EdmType is IEdmCollectionType) ? ODataPayloadKind.Collection : ODataPayloadKind.Property);
						}
					}
					break;
				case 2:
					odataPayloadKind = this.ResolveEntitySet(parts[0], delegate(IEdmEntitySet resolvedEntitySet)
					{
						IEdmEntityType elementType = edmTypeResolver.GetElementType(resolvedEntitySet);
						if (string.CompareOrdinal("@Element", parts[1]) == 0)
						{
							this.parseResult.EdmType = elementType;
							return ODataPayloadKind.Entry;
						}
						this.parseResult.EdmType = this.ResolveTypeCast(resolvedEntitySet, parts[1], readerBehavior, version, elementType);
						return ODataPayloadKind.Feed;
					});
					break;
				case 3:
					odataPayloadKind = this.ResolveEntitySet(parts[0], delegate(IEdmEntitySet resolvedEntitySet)
					{
						IEdmEntityType elementType2 = edmTypeResolver.GetElementType(resolvedEntitySet);
						this.parseResult.EdmType = this.ResolveTypeCast(resolvedEntitySet, parts[1], readerBehavior, version, elementType2);
						this.ValidateMetadataUriFragmentItemSelector(parts[2]);
						return ODataPayloadKind.Entry;
					});
					break;
				default:
					throw new ODataException(Strings.ODataJsonLightMetadataUriParser_FragmentWithInvalidNumberOfParts(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), num2, 3));
				}
			}
			return odataPayloadKind;
		}

		/// <summary>
		/// Returns the parse results of the metadata uri if it has a AssociationLink in the uri
		/// </summary>
		/// <param name="edmTypeResolver">Edm Type Resolver to determine entityset type element.</param>
		/// <param name="partCount">Number of split parts the metadata fragment is split into.</param>
		/// <param name="parts">The  actual metadata fragment parts.</param>
		/// <param name="readerBehavior">The reader behavior.</param>
		/// <param name="version">The odata version.</param>
		/// <returns>Returns with an EntityReferenceLink or Links depending on the Uri, sets the parse results with the navigation, and set</returns>
		// Token: 0x060009F9 RID: 2553 RVA: 0x00020CE8 File Offset: 0x0001EEE8
		private ODataPayloadKind ParseAssociationLinks(EdmTypeResolver edmTypeResolver, int partCount, string[] parts, ODataReaderBehavior readerBehavior, ODataVersion version)
		{
			return this.ResolveEntitySet(parts[0], delegate(IEdmEntitySet resolvedEntitySet)
			{
				ODataPayloadKind odataPayloadKind;
				switch (partCount)
				{
				case 3:
				{
					if (string.CompareOrdinal("$links", parts[1]) != 0)
					{
						throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidAssociationLink(UriUtilsCommon.UriToString(this.parseResult.MetadataUri)));
					}
					IEdmNavigationProperty edmNavigationProperty = this.ResolveEntityReferenceLinkMetadataFragment(edmTypeResolver, resolvedEntitySet, null, parts[2], readerBehavior, version);
					odataPayloadKind = this.SetEntityLinkParseResults(edmNavigationProperty, null);
					break;
				}
				case 4:
					if (string.CompareOrdinal("$links", parts[1]) == 0)
					{
						IEdmNavigationProperty edmNavigationProperty = this.ResolveEntityReferenceLinkMetadataFragment(edmTypeResolver, resolvedEntitySet, null, parts[2], readerBehavior, version);
						this.ValidateLinkMetadataUriFragmentItemSelector(parts[3]);
						odataPayloadKind = this.SetEntityLinkParseResults(edmNavigationProperty, parts[3]);
					}
					else
					{
						if (string.CompareOrdinal("$links", parts[2]) != 0)
						{
							throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidAssociationLink(UriUtilsCommon.UriToString(this.parseResult.MetadataUri)));
						}
						IEdmNavigationProperty edmNavigationProperty = this.ResolveEntityReferenceLinkMetadataFragment(edmTypeResolver, resolvedEntitySet, parts[1], parts[3], readerBehavior, version);
						odataPayloadKind = this.SetEntityLinkParseResults(edmNavigationProperty, null);
					}
					break;
				case 5:
				{
					if (string.CompareOrdinal("$links", parts[2]) != 0)
					{
						throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidAssociationLink(UriUtilsCommon.UriToString(this.parseResult.MetadataUri)));
					}
					IEdmNavigationProperty edmNavigationProperty = this.ResolveEntityReferenceLinkMetadataFragment(edmTypeResolver, resolvedEntitySet, parts[1], parts[3], readerBehavior, version);
					this.ValidateLinkMetadataUriFragmentItemSelector(parts[2]);
					odataPayloadKind = this.SetEntityLinkParseResults(edmNavigationProperty, parts[4]);
					break;
				}
				default:
					throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidAssociationLink(UriUtilsCommon.UriToString(this.parseResult.MetadataUri)));
				}
				return odataPayloadKind;
			});
		}

		/// <summary>
		/// Set the EntityLinks Parse results.
		/// </summary>
		/// <param name="navigationProperty">Navigation property to add to the results.</param>
		/// <param name="singleElement">Single element string, used to confirm if this is an error case or not.</param>
		/// <returns>Returns ReferenceLink or Collection Link based on the navigation and at element</returns>
		// Token: 0x060009FA RID: 2554 RVA: 0x00020D44 File Offset: 0x0001EF44
		private ODataPayloadKind SetEntityLinkParseResults(IEdmNavigationProperty navigationProperty, string singleElement)
		{
			this.parseResult.NavigationProperty = navigationProperty;
			ODataPayloadKind odataPayloadKind = (navigationProperty.Type.IsCollection() ? ODataPayloadKind.EntityReferenceLinks : ODataPayloadKind.EntityReferenceLink);
			if (singleElement != null && string.CompareOrdinal("@Element", singleElement) == 0)
			{
				if (!navigationProperty.Type.IsCollection())
				{
					throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidSingletonNavPropertyForEntityReferenceLinkUri(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), navigationProperty.Name, singleElement));
				}
				odataPayloadKind = ODataPayloadKind.EntityReferenceLink;
			}
			return odataPayloadKind;
		}

		/// <summary>
		/// Parses the fragment of an entity reference link metadata URI.
		/// </summary>
		/// <param name="edmTypeResolver">Edm Type Resolver used to get the ElementType of the entity set.</param>
		/// <param name="entitySet">Entity Set used as a starting point to find the navigation property</param>
		/// <param name="typeName">The name of the type declaring the navigation property.</param>
		/// <param name="propertyName">The name of the navigation property.</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <returns>The resolved navigation property.</returns>
		// Token: 0x060009FB RID: 2555 RVA: 0x00020DBC File Offset: 0x0001EFBC
		private IEdmNavigationProperty ResolveEntityReferenceLinkMetadataFragment(EdmTypeResolver edmTypeResolver, IEdmEntitySet entitySet, string typeName, string propertyName, ODataReaderBehavior readerBehavior, ODataVersion version)
		{
			IEdmEntityType edmEntityType = edmTypeResolver.GetElementType(entitySet);
			if (typeName != null)
			{
				edmEntityType = this.ResolveTypeCast(entitySet, typeName, readerBehavior, version, edmEntityType);
			}
			return this.ResolveNavigationProperty(edmEntityType, propertyName);
		}

		/// <summary>
		/// Validate the Metadata Uri Fragment is @Element for a $links metadata uri, will throw a $links specific error
		/// </summary>
		/// <param name="elementSelector">Element selector.</param>
		// Token: 0x060009FC RID: 2556 RVA: 0x00020DED File Offset: 0x0001EFED
		private void ValidateLinkMetadataUriFragmentItemSelector(string elementSelector)
		{
			if (string.CompareOrdinal("@Element", elementSelector) != 0)
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidEntityReferenceLinkUriSuffix(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), elementSelector, "@Element"));
			}
		}

		/// <summary>
		/// Validate the Metadata Uri Fragment is @Element for a non $links metadata uri, throws if its not correct
		/// </summary>
		/// <param name="elementSelector">Element selector.</param>
		// Token: 0x060009FD RID: 2557 RVA: 0x00020E1D File Offset: 0x0001F01D
		private void ValidateMetadataUriFragmentItemSelector(string elementSelector)
		{
			if (string.CompareOrdinal("@Element", elementSelector) != 0)
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidEntityWithTypeCastUriSuffix(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), elementSelector, "@Element"));
			}
		}

		/// <summary>
		/// Resolves a navigation property name to an IEdmNavigationProperty.
		/// </summary>
		/// <param name="entityType">Entity Type to look for the navigation property on.</param>
		/// <param name="navigationPropertyName">Navigation property name to find.</param>
		/// <returns>Returns the navigation property of throws an exception if it cannot be found.</returns>
		// Token: 0x060009FE RID: 2558 RVA: 0x00020E50 File Offset: 0x0001F050
		private IEdmNavigationProperty ResolveNavigationProperty(IEdmEntityType entityType, string navigationPropertyName)
		{
			IEdmProperty edmProperty = entityType.FindProperty(navigationPropertyName);
			IEdmNavigationProperty edmNavigationProperty = edmProperty as IEdmNavigationProperty;
			if (edmNavigationProperty == null)
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidPropertyForEntityReferenceLinkUri(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), navigationPropertyName));
			}
			return edmNavigationProperty;
		}

		/// <summary>
		/// Resolves the entity set.
		/// </summary>
		/// <param name="entitySetPart">The entity set part.</param>
		/// <param name="resolvedEntitySet">The resolved entity set.</param>
		/// <returns>Returns the OData Payload Kind</returns>
		// Token: 0x060009FF RID: 2559 RVA: 0x00020E90 File Offset: 0x0001F090
		private ODataPayloadKind ResolveEntitySet(string entitySetPart, Func<IEdmEntitySet, ODataPayloadKind> resolvedEntitySet)
		{
			IEdmEntitySet edmEntitySet = this.model.ResolveEntitySet(entitySetPart);
			if (edmEntitySet != null)
			{
				this.parseResult.EntitySet = edmEntitySet;
				return resolvedEntitySet(edmEntitySet);
			}
			throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidEntitySetName(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), entitySetPart));
		}

		/// <summary>
		/// Resolves an entity set with an optional type cast and updates the parse result.
		/// </summary>
		/// <param name="entitySet">The entity set to resolve the type cast against.</param>
		/// <param name="typeCast">The optional type cast.</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <param name="entitySetElementType">The type of the given entity set.</param>
		/// <returns>The resolved entity type.</returns>
		// Token: 0x06000A00 RID: 2560 RVA: 0x00020EDC File Offset: 0x0001F0DC
		private IEdmEntityType ResolveTypeCast(IEdmEntitySet entitySet, string typeCast, ODataReaderBehavior readerBehavior, ODataVersion version, IEdmEntityType entitySetElementType)
		{
			IEdmEntityType edmEntityType = entitySetElementType;
			if (!string.IsNullOrEmpty(typeCast))
			{
				EdmTypeKind edmTypeKind;
				edmEntityType = MetadataUtils.ResolveTypeNameForRead(this.model, null, typeCast, readerBehavior, version, out edmTypeKind) as IEdmEntityType;
				if (edmEntityType == null)
				{
					throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidEntityTypeInTypeCast(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), typeCast));
				}
				if (!entitySetElementType.IsAssignableFrom(edmEntityType))
				{
					throw new ODataException(Strings.ODataJsonLightMetadataUriParser_IncompatibleEntityTypeInTypeCast(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), typeCast, entitySetElementType.FullName(), entitySet.FullName()));
				}
			}
			return edmEntityType;
		}

		/// <summary>
		/// Resolves a type.
		/// </summary>
		/// <param name="typeName">The type name.</param>
		/// <param name="readerBehavior">Reader behavior if the caller is a reader, null if no reader behavior is available.</param>
		/// <param name="version">The version of the payload being read.</param>
		/// <returns>The resolved Edm type.</returns>
		// Token: 0x06000A01 RID: 2561 RVA: 0x00020F60 File Offset: 0x0001F160
		private IEdmType ResolveType(string typeName, ODataReaderBehavior readerBehavior, ODataVersion version)
		{
			string text = EdmLibraryExtensions.GetCollectionItemTypeName(typeName) ?? typeName;
			EdmTypeKind edmTypeKind;
			IEdmType edmType = MetadataUtils.ResolveTypeNameForRead(this.model, null, text, readerBehavior, version, out edmTypeKind);
			if (edmType == null || (edmType.TypeKind != EdmTypeKind.Primitive && edmType.TypeKind != EdmTypeKind.Complex))
			{
				throw new ODataException(Strings.ODataJsonLightMetadataUriParser_InvalidEntitySetNameOrTypeName(UriUtilsCommon.UriToString(this.parseResult.MetadataUri), typeName));
			}
			return (text == typeName) ? edmType : EdmLibraryExtensions.GetCollectionType(edmType.ToTypeReference(true));
		}

		/// <summary>The start of the select query option (including the '=' character).</summary>
		// Token: 0x040003A5 RID: 933
		private static readonly string SelectQueryOptionStart = "$select" + '=';

		/// <summary>The model to use when resolving the target of the URI.</summary>
		// Token: 0x040003A6 RID: 934
		private readonly IEdmModel model;

		/// <summary>The result of parsing the metadata URI.</summary>
		// Token: 0x040003A7 RID: 935
		private readonly ODataJsonLightMetadataUriParseResult parseResult;
	}
}
