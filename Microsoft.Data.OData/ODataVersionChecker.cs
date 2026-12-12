using System;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Utility class to check feature availability in a certain version of OData.
	/// </summary>
	// Token: 0x02000292 RID: 658
	internal static class ODataVersionChecker
	{
		/// <summary>
		/// Check whether the inline count feature is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001631 RID: 5681 RVA: 0x00051497 File Offset: 0x0004F697
		internal static void CheckCount(ODataVersion version)
		{
			if (version < ODataVersion.V2)
			{
				throw new ODataException(Strings.ODataVersionChecker_InlineCountNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether CollectionValue properties are supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		/// <param name="propertyName">The name of the property which holds the collection.</param>
		// Token: 0x06001632 RID: 5682 RVA: 0x000514AE File Offset: 0x0004F6AE
		internal static void CheckCollectionValueProperties(ODataVersion version, string propertyName)
		{
			if (version < ODataVersion.V3)
			{
				throw new ODataException(Strings.ODataVersionChecker_CollectionPropertiesNotSupported(propertyName, ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether CollectionValue is supported in the specified version. 
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001633 RID: 5683 RVA: 0x000514C6 File Offset: 0x0004F6C6
		internal static void CheckCollectionValue(ODataVersion version)
		{
			if (version < ODataVersion.V3)
			{
				throw new ODataException(Strings.ODataVersionChecker_CollectionNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether the next link feature is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001634 RID: 5684 RVA: 0x000514DD File Offset: 0x0004F6DD
		internal static void CheckNextLink(ODataVersion version)
		{
			if (version < ODataVersion.V2)
			{
				throw new ODataException(Strings.ODataVersionChecker_NextLinkNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether the delta link feature is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001635 RID: 5685 RVA: 0x000514F4 File Offset: 0x0004F6F4
		internal static void CheckDeltaLink(ODataVersion version)
		{
			if (version < ODataVersion.V3)
			{
				throw new ODataException(Strings.ODataVersionChecker_DeltaLinkNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether the named streams feature is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001636 RID: 5686 RVA: 0x0005150B File Offset: 0x0004F70B
		internal static void CheckStreamReferenceProperty(ODataVersion version)
		{
			if (version < ODataVersion.V3)
			{
				throw new ODataException(Strings.ODataVersionChecker_StreamPropertiesNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether the association links feature is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001637 RID: 5687 RVA: 0x00051522 File Offset: 0x0004F722
		internal static void CheckAssociationLinks(ODataVersion version)
		{
			if (version < ODataVersion.V3)
			{
				throw new ODataException(Strings.ODataVersionChecker_AssociationLinksNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether the custom Type Scheme feature is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001638 RID: 5688 RVA: 0x00051539 File Offset: 0x0004F739
		internal static void CheckCustomTypeScheme(ODataVersion version)
		{
			if (version > ODataVersion.V2)
			{
				throw new ODataException(Strings.ODataVersionChecker_PropertyNotSupportedForODataVersionGreaterThanX("TypeScheme", ODataUtils.ODataVersionToString(ODataVersion.V2)));
			}
		}

		/// <summary>
		/// Check whether the custom Data Namespace feature is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x06001639 RID: 5689 RVA: 0x00051555 File Offset: 0x0004F755
		internal static void CheckCustomDataNamespace(ODataVersion version)
		{
			if (version > ODataVersion.V2)
			{
				throw new ODataException(Strings.ODataVersionChecker_PropertyNotSupportedForODataVersionGreaterThanX("DataNamespace", ODataUtils.ODataVersionToString(ODataVersion.V2)));
			}
		}

		/// <summary>
		/// Check whether parameters in the payload are supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x0600163A RID: 5690 RVA: 0x00051571 File Offset: 0x0004F771
		internal static void CheckParameterPayload(ODataVersion version)
		{
			if (version < ODataVersion.V3)
			{
				throw new ODataException(Strings.ODataVersionChecker_ParameterPayloadNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether the EPM on the specified entity type is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		/// <param name="entityType">The entity type to check.</param>
		/// <param name="model">The model containing annotations for the entity type.</param>
		// Token: 0x0600163B RID: 5691 RVA: 0x00051588 File Offset: 0x0004F788
		internal static void CheckEntityPropertyMapping(ODataVersion version, IEdmEntityType entityType, IEdmModel model)
		{
			ODataEntityPropertyMappingCache epmCache = model.GetEpmCache(entityType);
			if (epmCache != null && version < epmCache.EpmTargetTree.MinimumODataProtocolVersion)
			{
				throw new ODataException(Strings.ODataVersionChecker_EpmVersionNotSupported(entityType.ODataFullName(), ODataUtils.ODataVersionToString(epmCache.EpmTargetTree.MinimumODataProtocolVersion), ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Check whether the spatial value is supported in the specified version.
		/// </summary>
		/// <param name="version">The version to check.</param>
		// Token: 0x0600163C RID: 5692 RVA: 0x000515D5 File Offset: 0x0004F7D5
		internal static void CheckSpatialValue(ODataVersion version)
		{
			if (version < ODataVersion.V3)
			{
				throw new ODataException(Strings.ODataVersionChecker_GeographyAndGeometryNotSupported(ODataUtils.ODataVersionToString(version)));
			}
		}

		/// <summary>
		/// Checks that the version specified on the request or the response is supported by this library.
		/// </summary>
		/// <param name="version">The version to check.</param>
		/// <param name="messageReaderSettings">The message reader settings specified for the reader.</param>
		/// <remarks>In internal drops we currently do not support protocol version 3.</remarks>
		// Token: 0x0600163D RID: 5693 RVA: 0x000515EC File Offset: 0x0004F7EC
		internal static void CheckVersionSupported(ODataVersion version, ODataMessageReaderSettings messageReaderSettings)
		{
			if (version > messageReaderSettings.MaxProtocolVersion)
			{
				throw new ODataException(Strings.ODataVersionChecker_MaxProtocolVersionExceeded(ODataUtils.ODataVersionToString(version), ODataUtils.ODataVersionToString(messageReaderSettings.MaxProtocolVersion)));
			}
		}
	}
}
