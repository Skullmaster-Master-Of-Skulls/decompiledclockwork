using System;
using System.Diagnostics;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Base class for all OData ATOM deserializers.
	/// </summary>
	// Token: 0x020000EB RID: 235
	internal abstract class ODataAtomDeserializer : ODataDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x060005D7 RID: 1495 RVA: 0x0001449C File Offset: 0x0001269C
		protected ODataAtomDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			this.atomInputContext = atomInputContext;
		}

		/// <summary>
		/// The XML reader to read the input from.
		/// </summary>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060005D8 RID: 1496 RVA: 0x000144AC File Offset: 0x000126AC
		internal BufferingXmlReader XmlReader
		{
			get
			{
				return this.atomInputContext.XmlReader;
			}
		}

		/// <summary>
		/// The ATOM input context to use for reading.
		/// </summary>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060005D9 RID: 1497 RVA: 0x000144B9 File Offset: 0x000126B9
		protected ODataAtomInputContext AtomInputContext
		{
			get
			{
				return this.atomInputContext;
			}
		}

		/// <summary>
		/// Reads the start of the payload. Wraps the call to XmlReaderExtensions.ReadPayloadStart().
		/// </summary>
		// Token: 0x060005DA RID: 1498 RVA: 0x000144C1 File Offset: 0x000126C1
		internal void ReadPayloadStart()
		{
			this.XmlReader.ReadPayloadStart();
		}

		/// <summary>
		/// Reads till the end of the payload. Wraps the call to XmlReaderExtensions.ReadPayloadEnd().
		/// </summary>
		// Token: 0x060005DB RID: 1499 RVA: 0x000144CE File Offset: 0x000126CE
		internal void ReadPayloadEnd()
		{
			this.XmlReader.ReadPayloadEnd();
		}

		/// <summary>
		/// Given a URI from the payload, this method will try to make it absolute, or fail otherwise.
		/// </summary>
		/// <param name="uriFromPayload">The URI string from the payload to process.</param>
		/// <param name="xmlBaseUri">The (optional) Xml base URI as specified in the payload.</param>
		/// <returns>An absolute URI to report.</returns>
		// Token: 0x060005DC RID: 1500 RVA: 0x000144DB File Offset: 0x000126DB
		internal Uri ProcessUriFromPayload(string uriFromPayload, Uri xmlBaseUri)
		{
			return this.ProcessUriFromPayload(uriFromPayload, xmlBaseUri, true);
		}

		/// <summary>
		/// Given a string representation of a URI from the payload, this method will return an absolute or relative URI.
		/// </summary>
		/// <param name="uriFromPayload">The URI string from the payload to process.</param>
		/// <param name="xmlBaseUri">The (optional) Xml base URI as specified in the payload.</param>
		/// <param name="makeAbsolute">If true, then this method will try to make the URI absolute, or fail otherwise.</param>
		/// <returns>An absolute or relative URI to report based on the value of the <paramref name="makeAbsolute" /> parameter.</returns>
		// Token: 0x060005DD RID: 1501 RVA: 0x000144E8 File Offset: 0x000126E8
		internal Uri ProcessUriFromPayload(string uriFromPayload, Uri xmlBaseUri, bool makeAbsolute)
		{
			Uri uri = xmlBaseUri;
			if (!(uri != null))
			{
				uri = base.MessageReaderSettings.BaseUri;
				uri != null;
			}
			Uri uri2 = new Uri(uriFromPayload, UriKind.RelativeOrAbsolute);
			Uri uri3 = this.AtomInputContext.ResolveUri(uri, uri2);
			if (uri3 != null)
			{
				return uri3;
			}
			if (!uri2.IsAbsoluteUri && makeAbsolute)
			{
				if (!(uri != null))
				{
					throw new ODataException(Strings.ODataAtomDeserializer_RelativeUriUsedWithoutBaseUriSpecified(uriFromPayload));
				}
				uri2 = UriUtils.UriToAbsoluteUri(uri, uri2);
			}
			return uri2;
		}

		/// <summary>
		/// Asserts that the XML reader is positioned on one of the specified node types.
		/// </summary>
		/// <param name="allowedNodeTypes">The node types which should appear at this point.</param>
		// Token: 0x060005DE RID: 1502 RVA: 0x00014560 File Offset: 0x00012760
		[Conditional("DEBUG")]
		internal void AssertXmlCondition(params XmlNodeType[] allowedNodeTypes)
		{
		}

		/// <summary>
		/// Asserts that the XML reader is positioned on one of the specified node types.
		/// </summary>
		/// <param name="allowEmptyElement">True if an empty element node should be added to the list.</param>
		/// <param name="allowedNodeTypes">The node types which should appear at this point.</param>
		// Token: 0x060005DF RID: 1503 RVA: 0x00014562 File Offset: 0x00012762
		[Conditional("DEBUG")]
		internal void AssertXmlCondition(bool allowEmptyElement, params XmlNodeType[] allowedNodeTypes)
		{
		}

		/// <summary>The ATOM input context to use for reading.</summary>
		// Token: 0x04000269 RID: 617
		private readonly ODataAtomInputContext atomInputContext;
	}
}
