using System;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Constant values related to the ATOM format.
	/// </summary>
	// Token: 0x02000289 RID: 649
	internal static class AtomConstants
	{
		/// <summary>'http://www.w3.org/2000/xmlns/' - namespace for namespace declarations.</summary>
		// Token: 0x040007D9 RID: 2009
		internal const string XmlNamespacesNamespace = "http://www.w3.org/2000/xmlns/";

		/// <summary>Attribute use to add xml: namespaces specific attributes.</summary>
		// Token: 0x040007DA RID: 2010
		internal const string XmlNamespace = "http://www.w3.org/XML/1998/namespace";

		/// <summary> Schema Namespace prefix For xmlns.</summary>
		// Token: 0x040007DB RID: 2011
		internal const string XmlnsNamespacePrefix = "xmlns";

		/// <summary> Schema Namespace prefix For xml.</summary>
		// Token: 0x040007DC RID: 2012
		internal const string XmlNamespacePrefix = "xml";

		/// <summary>XML attribute value to indicate the base URI for a document or element.</summary>
		// Token: 0x040007DD RID: 2013
		internal const string XmlBaseAttributeName = "base";

		/// <summary>Name of the xml:lang attribute.</summary>
		// Token: 0x040007DE RID: 2014
		internal const string XmlLangAttributeName = "lang";

		/// <summary>Name of the xml:space attribute.</summary>
		// Token: 0x040007DF RID: 2015
		internal const string XmlSpaceAttributeName = "space";

		/// <summary>'preserve' value for the xml:space attribute.</summary>
		// Token: 0x040007E0 RID: 2016
		internal const string XmlPreserveSpaceAttributeValue = "preserve";

		/// <summary>XML namespace for data service annotations.</summary>
		// Token: 0x040007E1 RID: 2017
		internal const string ODataMetadataNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/metadata";

		/// <summary>XML namespace prefix for data service annotations.</summary>
		// Token: 0x040007E2 RID: 2018
		internal const string ODataMetadataNamespacePrefix = "m";

		/// <summary>XML namespace for data services.</summary>
		// Token: 0x040007E3 RID: 2019
		internal const string ODataNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices";

		/// <summary>Prefix for data services namespace.</summary>
		// Token: 0x040007E4 RID: 2020
		internal const string ODataNamespacePrefix = "d";

		/// <summary>OData attribute which indicates the etag value for the declaring entry element.</summary>
		// Token: 0x040007E5 RID: 2021
		internal const string ODataETagAttributeName = "etag";

		/// <summary>OData attribute which indicates the null value for the element.</summary>
		// Token: 0x040007E6 RID: 2022
		internal const string ODataNullAttributeName = "null";

		/// <summary>OData element name for the 'count' element</summary>
		// Token: 0x040007E7 RID: 2023
		internal const string ODataCountElementName = "count";

		/// <summary>OData scheme namespace for data services category scheme in atom:category elements.</summary>
		// Token: 0x040007E8 RID: 2024
		internal const string ODataSchemeNamespace = "http://schemas.microsoft.com/ado/2007/08/dataservices/scheme";

		/// <summary>OData stream property 'mediaresource' Uri segment name used in named stream link relations.</summary>
		// Token: 0x040007E9 RID: 2025
		internal const string ODataStreamPropertyMediaResourceSegmentName = "mediaresource";

		/// <summary>OData stream property 'edit-media' Uri segment name used in named stream link relations.</summary>
		// Token: 0x040007EA RID: 2026
		internal const string ODataStreamPropertyEditMediaSegmentName = "edit-media";

		/// <summary>OData stream property prefix for named stream 'mediaresource' related link relations.</summary>
		// Token: 0x040007EB RID: 2027
		internal const string ODataStreamPropertyMediaResourceRelatedLinkRelationPrefix = "http://schemas.microsoft.com/ado/2007/08/dataservices/mediaresource/";

		/// <summary>OData stream property prefix for named stream 'edit-media' related link relations.</summary>
		// Token: 0x040007EC RID: 2028
		internal const string ODataStreamPropertyEditMediaRelatedLinkRelationPrefix = "http://schemas.microsoft.com/ado/2007/08/dataservices/edit-media/";

		/// <summary>OData navigation properties 'related' Uri segment name used in navigation link relations.</summary>
		// Token: 0x040007ED RID: 2029
		internal const string ODataNavigationPropertiesRelatedSegmentName = "related";

		/// <summary>OData navigation properties prefix for navigation link relations.</summary>
		// Token: 0x040007EE RID: 2030
		internal const string ODataNavigationPropertiesRelatedLinkRelationPrefix = "http://schemas.microsoft.com/ado/2007/08/dataservices/related/";

		/// <summary>OData navigation properties 'relatedlinks' Uri segment name used in association link relations.</summary>
		// Token: 0x040007EF RID: 2031
		internal const string ODataNavigationPropertiesAssociationRelatedSegmentName = "relatedlinks";

		/// <summary>OData association link prefix for relation attribute.</summary>
		// Token: 0x040007F0 RID: 2032
		internal const string ODataNavigationPropertiesAssociationLinkRelationPrefix = "http://schemas.microsoft.com/ado/2007/08/dataservices/relatedlinks/";

		/// <summary>'Inline' - wrapping element for inlined entry/feed content.</summary>
		// Token: 0x040007F1 RID: 2033
		internal const string ODataInlineElementName = "inline";

		/// <summary>Name of the error element for Xml error responses.</summary>
		// Token: 0x040007F2 RID: 2034
		internal const string ODataErrorElementName = "error";

		/// <summary>Name of the error code element for Xml error responses.</summary>
		// Token: 0x040007F3 RID: 2035
		internal const string ODataErrorCodeElementName = "code";

		/// <summary>Name of the error message element for Xml error responses.</summary>
		// Token: 0x040007F4 RID: 2036
		internal const string ODataErrorMessageElementName = "message";

		/// <summary>Name of the inner error message element for Xml error responses.</summary>
		// Token: 0x040007F5 RID: 2037
		internal const string ODataInnerErrorElementName = "innererror";

		/// <summary>Name of the message element in inner errors for Xml error responses.</summary>
		// Token: 0x040007F6 RID: 2038
		internal const string ODataInnerErrorMessageElementName = "message";

		/// <summary>Name of the type element in inner errors for Xml error responses.</summary>
		// Token: 0x040007F7 RID: 2039
		internal const string ODataInnerErrorTypeElementName = "type";

		/// <summary>Name of the stack trace element in inner errors for Xml error responses.</summary>
		// Token: 0x040007F8 RID: 2040
		internal const string ODataInnerErrorStackTraceElementName = "stacktrace";

		/// <summary>Name of the inner error element nested in inner errors for Xml error responses.</summary>
		// Token: 0x040007F9 RID: 2041
		internal const string ODataInnerErrorInnerErrorElementName = "internalexception";

		/// <summary>Element name for the items in a collection.</summary>
		// Token: 0x040007FA RID: 2042
		internal const string ODataCollectionItemElementName = "element";

		/// <summary>Element name for m:action.</summary>
		// Token: 0x040007FB RID: 2043
		internal const string ODataActionElementName = "action";

		/// <summary>Element name for m:function.</summary>
		// Token: 0x040007FC RID: 2044
		internal const string ODataFunctionElementName = "function";

		/// <summary>Attribute name for m:action|m:function/@metadata.</summary>
		// Token: 0x040007FD RID: 2045
		internal const string ODataOperationMetadataAttribute = "metadata";

		/// <summary>Attribute name for m:action|m:function/@title.</summary>
		// Token: 0x040007FE RID: 2046
		internal const string ODataOperationTitleAttribute = "title";

		/// <summary>Attribute name for m:action|m:function/@target.</summary>
		// Token: 0x040007FF RID: 2047
		internal const string ODataOperationTargetAttribute = "target";

		/// <summary>XML element name for the wrapper 'links' element around a sequence of Uris in response to a $links request.</summary>
		// Token: 0x04000800 RID: 2048
		internal const string ODataLinksElementName = "links";

		/// <summary>XML element name for a Uri response to a $links request.</summary>
		// Token: 0x04000801 RID: 2049
		internal const string ODataUriElementName = "uri";

		/// <summary>XML element name for a next link in a response to a $links request.</summary>
		// Token: 0x04000802 RID: 2050
		internal const string ODataNextLinkElementName = "next";

		/// <summary>XML element name for an annotation in an ATOM payload.</summary>
		// Token: 0x04000803 RID: 2051
		internal const string ODataAnnotationElementName = "annotation";

		/// <summary>Attribute name for m:annotation/@target.</summary>
		// Token: 0x04000804 RID: 2052
		internal const string ODataAnnotationTargetAttribute = "target";

		/// <summary>Attribute name for m:annotation/@term.</summary>
		// Token: 0x04000805 RID: 2053
		internal const string ODataAnnotationTermAttribute = "term";

		/// <summary>Attribute name for m:annotation/@string.</summary>
		// Token: 0x04000806 RID: 2054
		internal const string ODataAnnotationStringAttribute = "string";

		/// <summary>Attribute name for m:annotation/@bool.</summary>
		// Token: 0x04000807 RID: 2055
		internal const string ODataAnnotationBoolAttribute = "bool";

		/// <summary>Attribute name for m:annotation/@decimal.</summary>
		// Token: 0x04000808 RID: 2056
		internal const string ODataAnnotationDecimalAttribute = "decimal";

		/// <summary>Attribute name for m:annotation/@int.</summary>
		// Token: 0x04000809 RID: 2057
		internal const string ODataAnnotationIntAttribute = "int";

		/// <summary>Attribute name for m:annotation/@float.</summary>
		// Token: 0x0400080A RID: 2058
		internal const string ODataAnnotationFloatAttribute = "float";

		/// <summary>Schema namespace for Atom.</summary>
		// Token: 0x0400080B RID: 2059
		internal const string AtomNamespace = "http://www.w3.org/2005/Atom";

		/// <summary>Prefix for the Atom namespace - empty since it is the default namespace.</summary>
		// Token: 0x0400080C RID: 2060
		internal const string AtomNamespacePrefix = "";

		/// <summary>Prefix for the Atom namespace used in cases where we need a non-empty prefix.</summary>
		// Token: 0x0400080D RID: 2061
		internal const string NonEmptyAtomNamespacePrefix = "atom";

		/// <summary>XML element name to mark entry element in Atom.</summary>
		// Token: 0x0400080E RID: 2062
		internal const string AtomEntryElementName = "entry";

		/// <summary>XML element name to mark feed element in Atom.</summary>
		// Token: 0x0400080F RID: 2063
		internal const string AtomFeedElementName = "feed";

		/// <summary>XML element name to mark content element in Atom.</summary>
		// Token: 0x04000810 RID: 2064
		internal const string AtomContentElementName = "content";

		/// <summary>XML element name to mark type attribute in Atom.</summary>
		// Token: 0x04000811 RID: 2065
		internal const string AtomTypeAttributeName = "type";

		/// <summary>Element containing property values when 'content' is used for media link entries</summary>
		// Token: 0x04000812 RID: 2066
		internal const string AtomPropertiesElementName = "properties";

		/// <summary>XML element name to mark id element in Atom.</summary>
		// Token: 0x04000813 RID: 2067
		internal const string AtomIdElementName = "id";

		/// <summary>XML element name to mark title element in Atom.</summary>
		// Token: 0x04000814 RID: 2068
		internal const string AtomTitleElementName = "title";

		/// <summary>XML element name to mark the subtitle element in Atom.</summary>
		// Token: 0x04000815 RID: 2069
		internal const string AtomSubtitleElementName = "subtitle";

		/// <summary>XML element name to mark the summary element in Atom.</summary>
		// Token: 0x04000816 RID: 2070
		internal const string AtomSummaryElementName = "summary";

		/// <summary>XML element name to mark the 'published' element in Atom.</summary>
		// Token: 0x04000817 RID: 2071
		internal const string AtomPublishedElementName = "published";

		/// <summary>XML element name to mark the 'source' element in Atom.</summary>
		// Token: 0x04000818 RID: 2072
		internal const string AtomSourceElementName = "source";

		/// <summary>XML element name to mark the 'rights' element in Atom.</summary>
		// Token: 0x04000819 RID: 2073
		internal const string AtomRightsElementName = "rights";

		/// <summary>XML element name to mark the 'logo' element in Atom.</summary>
		// Token: 0x0400081A RID: 2074
		internal const string AtomLogoElementName = "logo";

		/// <summary>XML element name to mark the 'author' element in Atom.</summary>
		// Token: 0x0400081B RID: 2075
		internal const string AtomAuthorElementName = "author";

		/// <summary>XML element name to mark the 'author name' element in Atom.</summary>
		// Token: 0x0400081C RID: 2076
		internal const string AtomAuthorNameElementName = "name";

		/// <summary>XML element name to mark the 'contributor' element in Atom.</summary>
		// Token: 0x0400081D RID: 2077
		internal const string AtomContributorElementName = "contributor";

		/// <summary>XML element name to mark the 'generator' element in Atom.</summary>
		// Token: 0x0400081E RID: 2078
		internal const string AtomGeneratorElementName = "generator";

		/// <summary>XML attribute name of the 'uri' attribute of a 'generator' element in Atom.</summary>
		// Token: 0x0400081F RID: 2079
		internal const string AtomGeneratorUriAttributeName = "uri";

		/// <summary>XML attribute name of the 'version' attribute of a 'generator' element in Atom.</summary>
		// Token: 0x04000820 RID: 2080
		internal const string AtomGeneratorVersionAttributeName = "version";

		/// <summary>XML element name to mark the 'icon' element in Atom.</summary>
		// Token: 0x04000821 RID: 2081
		internal const string AtomIconElementName = "icon";

		/// <summary>XML element name to mark the 'name' element in an Atom person construct.</summary>
		// Token: 0x04000822 RID: 2082
		internal const string AtomPersonNameElementName = "name";

		/// <summary>XML element name to mark the 'uri' element in an Atom person construct.</summary>
		// Token: 0x04000823 RID: 2083
		internal const string AtomPersonUriElementName = "uri";

		/// <summary>XML element name to mark the 'email' element in an Atom person construct.</summary>
		// Token: 0x04000824 RID: 2084
		internal const string AtomPersonEmailElementName = "email";

		/// <summary>'updated' - XML element name for ATOM 'updated' element for entries.</summary>
		// Token: 0x04000825 RID: 2085
		internal const string AtomUpdatedElementName = "updated";

		/// <summary>'category' - XML element name for ATOM 'category' element for entries.</summary>
		// Token: 0x04000826 RID: 2086
		internal const string AtomCategoryElementName = "category";

		/// <summary>'term' - XML attribute name for ATOM 'term' attribute for categories.</summary>
		// Token: 0x04000827 RID: 2087
		internal const string AtomCategoryTermAttributeName = "term";

		/// <summary>'scheme' - XML attribute name for ATOM 'scheme' attribute for categories.</summary>
		// Token: 0x04000828 RID: 2088
		internal const string AtomCategorySchemeAttributeName = "scheme";

		/// <summary>'scheme' - XML attribute name for ATOM 'label' attribute for categories.</summary>
		// Token: 0x04000829 RID: 2089
		internal const string AtomCategoryLabelAttributeName = "label";

		/// <summary> Atom link relation attribute value for edit links.</summary>
		// Token: 0x0400082A RID: 2090
		internal const string AtomEditRelationAttributeValue = "edit";

		/// <summary> Atom link relation attribute value for self links.</summary>
		// Token: 0x0400082B RID: 2091
		internal const string AtomSelfRelationAttributeValue = "self";

		/// <summary>XML element name to mark link element in Atom.</summary>
		// Token: 0x0400082C RID: 2092
		internal const string AtomLinkElementName = "link";

		/// <summary>XML attribute name of the link relation attribute in Atom.</summary>
		// Token: 0x0400082D RID: 2093
		internal const string AtomLinkRelationAttributeName = "rel";

		/// <summary>XML attribute name of the type attribute of a link in Atom.</summary>
		// Token: 0x0400082E RID: 2094
		internal const string AtomLinkTypeAttributeName = "type";

		/// <summary>XML attribute name of the href attribute of a link in Atom.</summary>
		// Token: 0x0400082F RID: 2095
		internal const string AtomLinkHrefAttributeName = "href";

		/// <summary>XML attribute name of the hreflang attribute of a link in Atom.</summary>
		// Token: 0x04000830 RID: 2096
		internal const string AtomLinkHrefLangAttributeName = "hreflang";

		/// <summary>XML attribute name of the title attribute of a link in Atom.</summary>
		// Token: 0x04000831 RID: 2097
		internal const string AtomLinkTitleAttributeName = "title";

		/// <summary>XML attribute name of the length attribute of a link in Atom.</summary>
		// Token: 0x04000832 RID: 2098
		internal const string AtomLinkLengthAttributeName = "length";

		/// <summary>XML element name to mark href attribute element in Atom.</summary>
		// Token: 0x04000833 RID: 2099
		internal const string AtomHRefAttributeName = "href";

		/// <summary>Atom source attribute name for the content of media link entries.</summary>
		// Token: 0x04000834 RID: 2100
		internal const string MediaLinkEntryContentSourceAttributeName = "src";

		/// <summary>Atom link relation attribute value for edit-media links.</summary>
		// Token: 0x04000835 RID: 2101
		internal const string AtomEditMediaRelationAttributeValue = "edit-media";

		/// <summary>XML attribute value of the link relation attribute for next page links in Atom.</summary>
		// Token: 0x04000836 RID: 2102
		internal const string AtomNextRelationAttributeValue = "next";

		/// <summary>XML attribute value of the link relation attribute for delta links in Atom.</summary>
		// Token: 0x04000837 RID: 2103
		internal const string AtomDeltaRelationAttributeValue = "http://docs.oasis-open.org/odata/ns/delta";

		/// <summary>Link relation: alternate - refers to a substitute for this context.</summary>
		// Token: 0x04000838 RID: 2104
		internal const string AtomAlternateRelationAttributeValue = "alternate";

		/// <summary>Link relation: related - identifies a related resource.</summary>
		// Token: 0x04000839 RID: 2105
		internal const string AtomRelatedRelationAttributeValue = "related";

		/// <summary>Link relation: enclosure - identifies a related resource that is potentially large and might require special handling.</summary>
		// Token: 0x0400083A RID: 2106
		internal const string AtomEnclosureRelationAttributeValue = "enclosure";

		/// <summary>Link relation: via - identifies a resource that is the source of the information in the link's context.</summary>
		// Token: 0x0400083B RID: 2107
		internal const string AtomViaRelationAttributeValue = "via";

		/// <summary>Link relation: describedby - refers to a resource providing information about the link's context.</summary>
		// Token: 0x0400083C RID: 2108
		internal const string AtomDescribedByRelationAttributeValue = "describedby";

		/// <summary>Link relation: service - indicates a URI that can be used to retrieve a service document.</summary>
		// Token: 0x0400083D RID: 2109
		internal const string AtomServiceRelationAttributeValue = "service";

		/// <summary>Atom metadata text construct kind: plain text</summary>
		// Token: 0x0400083E RID: 2110
		internal const string AtomTextConstructTextKind = "text";

		/// <summary>Atom metadata text construct kind: html</summary>
		// Token: 0x0400083F RID: 2111
		internal const string AtomTextConstructHtmlKind = "html";

		/// <summary>Atom metadata text construct kind: xhtml</summary>
		// Token: 0x04000840 RID: 2112
		internal const string AtomTextConstructXHtmlKind = "xhtml";

		/// <summary>Default title for service document workspaces.</summary>
		// Token: 0x04000841 RID: 2113
		internal const string AtomWorkspaceDefaultTitle = "Default";

		/// <summary>'true' literal</summary>
		// Token: 0x04000842 RID: 2114
		internal const string AtomTrueLiteral = "true";

		/// <summary>'false' literal</summary>
		// Token: 0x04000843 RID: 2115
		internal const string AtomFalseLiteral = "false";

		/// <summary>IANA link relations namespace.</summary>
		// Token: 0x04000844 RID: 2116
		internal const string IanaLinkRelationsNamespace = "http://www.iana.org/assignments/relation/";

		/// <summary>The Atom Publishing Protocol (APP) namespace: 'http://www.w3.org/2007/app'.</summary>
		// Token: 0x04000845 RID: 2117
		internal const string AtomPublishingNamespace = "http://www.w3.org/2007/app";

		/// <summary>The name of the top-level 'service' element when writing service documents in Xml format.</summary>
		// Token: 0x04000846 RID: 2118
		internal const string AtomPublishingServiceElementName = "service";

		/// <summary>The name of the 'workspace' element when writing service documents in Xml format.</summary>
		// Token: 0x04000847 RID: 2119
		internal const string AtomPublishingWorkspaceElementName = "workspace";

		/// <summary>The name of the 'collection' element when writing service documents in Xml format.</summary>
		// Token: 0x04000848 RID: 2120
		internal const string AtomPublishingCollectionElementName = "collection";

		/// <summary>The name of the 'categories' element encountered while reading a service document in XML format.</summary>
		// Token: 0x04000849 RID: 2121
		internal const string AtomPublishingCategoriesElementName = "categories";

		/// <summary>The name of the 'accept' element encountered while reading a service document in XML format.</summary>
		// Token: 0x0400084A RID: 2122
		internal const string AtomPublishingAcceptElementName = "accept";

		/// <summary>The name of the 'fixed' attribute of an inline categories element in APP.</summary>
		// Token: 0x0400084B RID: 2123
		internal const string AtomPublishingFixedAttributeName = "fixed";

		/// <summary>The value 'yes' of the 'fixed' attribute of an inline categories element in APP.</summary>
		// Token: 0x0400084C RID: 2124
		internal const string AtomPublishingFixedYesValue = "yes";

		/// <summary>The value 'no' of the 'fixed' attribute of an inline categories element in APP.</summary>
		// Token: 0x0400084D RID: 2125
		internal const string AtomPublishingFixedNoValue = "no";

		/// <summary>XML namespace for GeoRss format</summary>
		// Token: 0x0400084E RID: 2126
		internal const string GeoRssNamespace = "http://www.georss.org/georss";

		/// <summary>XML namespace prefix for GeoRss format</summary>
		// Token: 0x0400084F RID: 2127
		internal const string GeoRssPrefix = "georss";

		/// <summary>XML namespace for GML format</summary>
		// Token: 0x04000850 RID: 2128
		internal const string GmlNamespace = "http://www.opengis.net/gml";

		/// <summary>XML namespace prefix for GML format</summary>
		// Token: 0x04000851 RID: 2129
		internal const string GmlPrefix = "gml";
	}
}
