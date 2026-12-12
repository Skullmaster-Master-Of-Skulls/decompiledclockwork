using System;
using System.Globalization;
using System.Linq;
using System.Xml;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Base class for all OData ATOM Metadata deserializers.
	/// </summary>
	// Token: 0x020001E1 RID: 481
	internal abstract class ODataAtomMetadataDeserializer : ODataAtomDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x06000EDE RID: 3806 RVA: 0x00034B40 File Offset: 0x00032D40
		internal ODataAtomMetadataDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
			XmlNameTable nameTable = base.XmlReader.NameTable;
			this.EmptyNamespace = nameTable.Add(string.Empty);
			this.AtomNamespace = nameTable.Add("http://www.w3.org/2005/Atom");
		}

		/// <summary>
		/// Flag indicating if ATOM metadata is required to be read by the user.
		/// </summary>
		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000EDF RID: 3807 RVA: 0x00034B82 File Offset: 0x00032D82
		protected bool ReadAtomMetadata
		{
			get
			{
				return base.AtomInputContext.MessageReaderSettings.EnableAtomMetadataReading;
			}
		}

		/// <summary>
		/// Reads a person (author/contributor) element.
		/// </summary>
		/// <param name="epmTargetPathSegment">The EPM target path segment for the element to read, or null if no EPM for that element is defined.</param>
		/// <returns>The person metadata object with the read values.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element (atom:contributor/atom:author) - the atom:author/atom:contributor element to read.
		/// Post-Condition: Any                                                - the node after the atom:author/atom:contributor element which was read.
		/// </remarks>
		// Token: 0x06000EE0 RID: 3808 RVA: 0x00034B94 File Offset: 0x00032D94
		protected AtomPersonMetadata ReadAtomPersonConstruct(EpmTargetPathSegment epmTargetPathSegment)
		{
			AtomPersonMetadata atomPersonMetadata = new AtomPersonMetadata();
			if (!base.XmlReader.IsEmptyElement)
			{
				base.XmlReader.Read();
				for (;;)
				{
					XmlNodeType nodeType = base.XmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							goto IL_00FE;
						}
					}
					else
					{
						EpmTargetPathSegment epmTargetPathSegment2;
						string localName;
						if (!base.XmlReader.NamespaceEquals(this.AtomNamespace) || !this.ShouldReadElement(epmTargetPathSegment, base.XmlReader.LocalName, out epmTargetPathSegment2) || (localName = base.XmlReader.LocalName) == null)
						{
							goto IL_00FE;
						}
						if (!(localName == "name"))
						{
							if (!(localName == "uri"))
							{
								if (!(localName == "email"))
								{
									goto IL_00FE;
								}
								atomPersonMetadata.Email = this.ReadElementStringValue();
							}
							else
							{
								Uri xmlBaseUri = base.XmlReader.XmlBaseUri;
								string text = this.ReadElementStringValue();
								if (epmTargetPathSegment2 != null)
								{
									atomPersonMetadata.UriFromEpm = text;
								}
								if (this.ReadAtomMetadata)
								{
									atomPersonMetadata.Uri = base.ProcessUriFromPayload(text, xmlBaseUri);
								}
							}
						}
						else
						{
							atomPersonMetadata.Name = this.ReadElementStringValue();
						}
					}
					IL_0109:
					if (base.XmlReader.NodeType == XmlNodeType.EndElement)
					{
						break;
					}
					continue;
					IL_00FE:
					base.XmlReader.Skip();
					goto IL_0109;
				}
			}
			base.XmlReader.Read();
			return atomPersonMetadata;
		}

		/// <summary>
		/// Reads the element value as DateTimeOffset value.
		/// </summary>
		/// <returns>The DateTimeOffset value of the element.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the element which value to read.
		/// Post-Condition: Any                 - the node after the element.
		///
		/// This method is not used in WCF DS client mode.
		/// </remarks>
		// Token: 0x06000EE1 RID: 3809 RVA: 0x00034CCC File Offset: 0x00032ECC
		protected DateTimeOffset? ReadAtomDateConstruct()
		{
			string text = this.ReadElementStringValue();
			text = text.Trim();
			if (text.Length >= 20)
			{
				if (text[19] == '.')
				{
					int num = 20;
					while (text.Length > num && char.IsDigit(text[num]))
					{
						num++;
					}
					text = text.Substring(0, 19) + text.Substring(num);
				}
				DateTimeOffset dateTimeOffset;
				if (DateTimeOffset.TryParseExact(text, "yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.None, out dateTimeOffset))
				{
					return new DateTimeOffset?(dateTimeOffset);
				}
				if (DateTimeOffset.TryParseExact(text, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out dateTimeOffset))
				{
					return new DateTimeOffset?(dateTimeOffset);
				}
			}
			return new DateTimeOffset?(PlatformHelper.ConvertStringToDateTimeOffset(text));
		}

		/// <summary>
		/// Reads the element value as of a date construct as string value.
		/// </summary>
		/// <returns>The string value of the date construct element.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the element which value to read.
		/// Post-Condition: Any                 - the node after the element.
		///
		/// This method is only used in WCF DS client mode.
		/// </remarks>
		// Token: 0x06000EE2 RID: 3810 RVA: 0x00034D84 File Offset: 0x00032F84
		protected string ReadAtomDateConstructAsString()
		{
			return this.ReadElementStringValue();
		}

		/// <summary>
		/// Read the ATOM text construct element.
		/// </summary>
		/// <returns>The element read represented as ATOM text construct.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the element to read.
		/// Post-Condition: Any                 - the node after the element.
		/// </remarks>
		// Token: 0x06000EE3 RID: 3811 RVA: 0x00034D9C File Offset: 0x00032F9C
		protected AtomTextConstruct ReadAtomTextConstruct()
		{
			AtomTextConstruct atomTextConstruct = new AtomTextConstruct();
			string text = null;
			while (base.XmlReader.MoveToNextAttribute())
			{
				if (base.XmlReader.NamespaceEquals(this.EmptyNamespace) && string.CompareOrdinal(base.XmlReader.LocalName, "type") == 0)
				{
					text = base.XmlReader.Value;
				}
			}
			base.XmlReader.MoveToElement();
			if (text != null)
			{
				string text2;
				if ((text2 = text) != null)
				{
					if (text2 == "text")
					{
						atomTextConstruct.Kind = AtomTextConstructKind.Text;
						goto IL_00C5;
					}
					if (text2 == "html")
					{
						atomTextConstruct.Kind = AtomTextConstructKind.Html;
						goto IL_00C5;
					}
					if (text2 == "xhtml")
					{
						atomTextConstruct.Kind = AtomTextConstructKind.Xhtml;
						goto IL_00C5;
					}
				}
				throw new ODataException(Strings.ODataAtomEntryMetadataDeserializer_InvalidTextConstructKind(text, base.XmlReader.LocalName));
			}
			atomTextConstruct.Kind = AtomTextConstructKind.Text;
			IL_00C5:
			if (atomTextConstruct.Kind == AtomTextConstructKind.Xhtml)
			{
				atomTextConstruct.Text = base.XmlReader.ReadInnerXml();
			}
			else
			{
				atomTextConstruct.Text = this.ReadElementStringValue();
			}
			return atomTextConstruct;
		}

		/// <summary>
		/// Reads the value of the current XML element and returns it as a string.
		/// </summary>
		/// <returns>The string value read.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the element which value to read.
		/// Post-Condition: Any                 - the node after the element.
		/// </remarks>
		// Token: 0x06000EE4 RID: 3812 RVA: 0x00034E97 File Offset: 0x00033097
		protected string ReadElementStringValue()
		{
			if (base.UseClientFormatBehavior)
			{
				return base.XmlReader.ReadFirstTextNodeValue();
			}
			return base.XmlReader.ReadElementValue();
		}

		/// <summary>
		/// Reads an "atom:title" element and returns an <seealso cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" />.
		/// </summary>
		/// <returns>An <seealso cref="T:Microsoft.Data.OData.Atom.AtomTextConstruct" /> with the title information.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - The start of the atom:title element.
		/// Post-Condition: Any                 - The next node after the atom:title element. 
		/// </remarks>
		// Token: 0x06000EE5 RID: 3813 RVA: 0x00034EB8 File Offset: 0x000330B8
		protected AtomTextConstruct ReadTitleElement()
		{
			return this.ReadAtomTextConstruct();
		}

		/// <summary>
		/// Determines if we need to read a child element (either for EPM or for ATOM metadata).
		/// </summary>
		/// <param name="parentSegment">The parent EPM target path segment.</param>
		/// <param name="segmentName">The name of the element/segment to read.</param>
		/// <param name="subSegment">The EPM target path subsegment which describes the element, or null if there's none.</param>
		/// <returns>true if the subelement should be read, false otherwise.</returns>
		// Token: 0x06000EE6 RID: 3814 RVA: 0x00034EE0 File Offset: 0x000330E0
		protected bool ShouldReadElement(EpmTargetPathSegment parentSegment, string segmentName, out EpmTargetPathSegment subSegment)
		{
			subSegment = null;
			if (parentSegment != null)
			{
				subSegment = parentSegment.SubSegments.FirstOrDefault<EpmTargetPathSegment>((EpmTargetPathSegment segment) => string.CompareOrdinal(segment.SegmentName, segmentName) == 0);
				if (subSegment != null && subSegment.EpmInfo != null && subSegment.EpmInfo.Attribute.KeepInContent)
				{
					return this.ReadAtomMetadata;
				}
			}
			return subSegment != null || this.ReadAtomMetadata;
		}

		/// <summary>The empty namespace used for attributes in no namespace.</summary>
		// Token: 0x04000521 RID: 1313
		private readonly string EmptyNamespace;

		/// <summary>Schema namespace for Atom.</summary>
		// Token: 0x04000522 RID: 1314
		private readonly string AtomNamespace;
	}
}
