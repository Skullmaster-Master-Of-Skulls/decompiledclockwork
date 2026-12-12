using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.OData.Json;

namespace Microsoft.Data.OData.JsonLight
{
	/// <summary>
	/// OData JsonLight deserializer for detecting the payload kind of a JsonLight payload.
	/// </summary>
	// Token: 0x0200019B RID: 411
	internal sealed class ODataJsonLightPayloadKindDetectionDeserializer : ODataJsonLightPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="jsonLightInputContext">The JsonLight input context to read from.</param>
		// Token: 0x06000C6E RID: 3182 RVA: 0x0002AF1B File Offset: 0x0002911B
		internal ODataJsonLightPayloadKindDetectionDeserializer(ODataJsonLightInputContext jsonLightInputContext)
			: base(jsonLightInputContext)
		{
		}

		/// <summary>
		/// Detects the payload kind(s).
		/// </summary>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000C6F RID: 3183 RVA: 0x0002AF24 File Offset: 0x00029124
		internal IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataPayloadKindDetectionInfo detectionInfo)
		{
			base.JsonReader.DisableInStreamErrorDetection = true;
			IEnumerable<ODataPayloadKind> enumerable;
			try
			{
				base.ReadPayloadStart(ODataPayloadKind.Unsupported, null, false, false);
				enumerable = this.DetectPayloadKindImplementation(detectionInfo);
			}
			catch (ODataException)
			{
				enumerable = Enumerable.Empty<ODataPayloadKind>();
			}
			finally
			{
				base.JsonReader.DisableInStreamErrorDetection = false;
			}
			return enumerable;
		}

		/// <summary>
		/// Detects the payload kind(s).
		/// </summary>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>A task which returns an enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000C70 RID: 3184 RVA: 0x0002AFB8 File Offset: 0x000291B8
		internal Task<IEnumerable<ODataPayloadKind>> DetectPayloadKindAsync(ODataPayloadKindDetectionInfo detectionInfo)
		{
			base.JsonReader.DisableInStreamErrorDetection = true;
			return base.ReadPayloadStartAsync(ODataPayloadKind.Unsupported, null, false, false).FollowOnSuccessWith<IEnumerable<ODataPayloadKind>>((Task t) => this.DetectPayloadKindImplementation(detectionInfo)).FollowOnFaultAndCatchExceptionWith<IEnumerable<ODataPayloadKind>, ODataException>((ODataException t) => Enumerable.Empty<ODataPayloadKind>())
				.FollowAlwaysWith<IEnumerable<ODataPayloadKind>>(delegate(Task<IEnumerable<ODataPayloadKind>> t)
				{
					base.JsonReader.DisableInStreamErrorDetection = false;
				});
		}

		/// <summary>
		/// Detects the payload kind(s).
		/// </summary>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero, one or more payload kinds that were detected from looking at the payload in the message stream.</returns>
		// Token: 0x06000C71 RID: 3185 RVA: 0x0002B038 File Offset: 0x00029238
		private IEnumerable<ODataPayloadKind> DetectPayloadKindImplementation(ODataPayloadKindDetectionInfo detectionInfo)
		{
			if (base.MetadataUriParseResult != null)
			{
				detectionInfo.SetPayloadKindDetectionFormatState(new ODataJsonLightPayloadKindDetectionState(base.MetadataUriParseResult));
				return base.MetadataUriParseResult.DetectedPayloadKinds;
			}
			ODataError odataError = null;
			while (base.JsonReader.NodeType == JsonNodeType.Property)
			{
				string text = base.JsonReader.ReadPropertyName();
				if (!ODataJsonLightReaderUtils.IsAnnotationProperty(text))
				{
					return Enumerable.Empty<ODataPayloadKind>();
				}
				string text2;
				string text3;
				if (ODataJsonLightDeserializer.TryParsePropertyAnnotation(text, out text2, out text3))
				{
					return Enumerable.Empty<ODataPayloadKind>();
				}
				if (ODataJsonLightReaderUtils.IsODataAnnotationName(text))
				{
					if (string.CompareOrdinal("odata.error", text) != 0)
					{
						return Enumerable.Empty<ODataPayloadKind>();
					}
					if (odataError != null || !base.JsonReader.StartBufferingAndTryToReadInStreamErrorPropertyValue(out odataError))
					{
						return Enumerable.Empty<ODataPayloadKind>();
					}
					base.JsonReader.SkipValue();
				}
				else
				{
					base.JsonReader.SkipValue();
				}
			}
			if (odataError == null)
			{
				return Enumerable.Empty<ODataPayloadKind>();
			}
			return new ODataPayloadKind[] { ODataPayloadKind.Error };
		}
	}
}
