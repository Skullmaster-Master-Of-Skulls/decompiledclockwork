using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using Microsoft.Data.Edm;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for detecting the payload kind of an ATOM payload.
	/// </summary>
	// Token: 0x020000ED RID: 237
	internal sealed class ODataAtomPayloadKindDetectionDeserializer : ODataAtomPropertyAndValueDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x060005F1 RID: 1521 RVA: 0x00014D67 File Offset: 0x00012F67
		internal ODataAtomPayloadKindDetectionDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
		}

		/// <summary>
		/// Detects the payload kind(s) of the payload.
		/// </summary>
		/// <param name="detectionInfo">Additional information available for the payload kind detection.</param>
		/// <returns>An enumerable of zero or more payload kinds depending on what payload kinds were detected.</returns>
		/// <remarks>This method decides the payload kind based on the fully-qualified element name of the top-level Xml element 
		/// in the payload for entry, feed, entity reference link, error and service document payload kinds. It performs more checks
		/// for properties and collection payloads as follows:
		/// * If an m:type attribute is found =&gt; property
		/// * If an m:null attribute is found =&gt; property
		/// Otherwise the shape of the payload decides:
		/// * If we only find d:element child nodes =&gt; collection or property
		/// * If we find no child nodes =&gt; primitive property
		/// * If we find anything else =&gt; complex property
		/// </remarks>
		// Token: 0x060005F2 RID: 1522 RVA: 0x00014D7C File Offset: 0x00012F7C
		internal IEnumerable<ODataPayloadKind> DetectPayloadKind(ODataPayloadKindDetectionInfo detectionInfo)
		{
			base.XmlReader.DisableInStreamErrorDetection = true;
			try
			{
				if (base.XmlReader.TryReadToNextElement())
				{
					if (string.CompareOrdinal("http://www.w3.org/2005/Atom", base.XmlReader.NamespaceURI) == 0)
					{
						if (string.CompareOrdinal("entry", base.XmlReader.LocalName) == 0)
						{
							return new ODataPayloadKind[] { ODataPayloadKind.Entry };
						}
						if (base.ReadingResponse && string.CompareOrdinal("feed", base.XmlReader.LocalName) == 0)
						{
							return new ODataPayloadKind[1];
						}
					}
					else
					{
						if (string.CompareOrdinal("http://schemas.microsoft.com/ado/2007/08/dataservices", base.XmlReader.NamespaceURI) == 0)
						{
							IEnumerable<ODataPayloadKind> possiblePayloadKinds = detectionInfo.PossiblePayloadKinds;
							IEnumerable<ODataPayloadKind> enumerable = (possiblePayloadKinds.Any<ODataPayloadKind>((ODataPayloadKind k) => k == ODataPayloadKind.Property || k == ODataPayloadKind.Collection) ? this.DetectPropertyOrCollectionPayloadKind() : Enumerable.Empty<ODataPayloadKind>());
							if (string.CompareOrdinal("uri", base.XmlReader.LocalName) == 0)
							{
								enumerable = enumerable.Concat<ODataPayloadKind>(new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLink });
							}
							if (base.ReadingResponse && string.CompareOrdinal("links", base.XmlReader.LocalName) == 0)
							{
								enumerable = enumerable.Concat<ODataPayloadKind>(new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLinks });
							}
							return enumerable;
						}
						if (string.CompareOrdinal("http://schemas.microsoft.com/ado/2007/08/dataservices/metadata", base.XmlReader.NamespaceURI) == 0)
						{
							if (base.ReadingResponse && string.CompareOrdinal("error", base.XmlReader.LocalName) == 0)
							{
								return new ODataPayloadKind[] { ODataPayloadKind.Error };
							}
							if (string.CompareOrdinal("uri", base.XmlReader.LocalName) == 0)
							{
								return new ODataPayloadKind[] { ODataPayloadKind.EntityReferenceLink };
							}
						}
						else if (string.CompareOrdinal("http://www.w3.org/2007/app", base.XmlReader.NamespaceURI) == 0 && base.ReadingResponse && string.CompareOrdinal("service", base.XmlReader.LocalName) == 0)
						{
							return new ODataPayloadKind[] { ODataPayloadKind.ServiceDocument };
						}
					}
				}
			}
			catch (XmlException)
			{
			}
			finally
			{
				base.XmlReader.DisableInStreamErrorDetection = false;
			}
			return Enumerable.Empty<ODataPayloadKind>();
		}

		/// <summary>
		/// Detects whether the current element represents a property payload, a collection payload or neither.
		/// </summary>
		/// <returns>An enumerable of zero, one or two payload kinds depending on whether a property, collection, both or neither were detected.</returns>
		// Token: 0x060005F3 RID: 1523 RVA: 0x00014FE4 File Offset: 0x000131E4
		private IEnumerable<ODataPayloadKind> DetectPropertyOrCollectionPayloadKind()
		{
			string text;
			bool flag;
			base.ReadNonEntityValueAttributes(out text, out flag);
			if (flag || text != null)
			{
				return new ODataPayloadKind[] { ODataPayloadKind.Property };
			}
			EdmTypeKind nonEntityValueKind = base.GetNonEntityValueKind();
			if (nonEntityValueKind != EdmTypeKind.Collection || !base.ReadingResponse)
			{
				return new ODataPayloadKind[] { ODataPayloadKind.Property };
			}
			return new ODataPayloadKind[]
			{
				ODataPayloadKind.Property,
				ODataPayloadKind.Collection
			};
		}
	}
}
