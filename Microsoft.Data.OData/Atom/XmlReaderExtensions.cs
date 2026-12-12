using System;
using System.Diagnostics;
using System.Text;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Extension methods for the XML reader.
	/// </summary>
	// Token: 0x0200022D RID: 557
	internal static class XmlReaderExtensions
	{
		/// <summary>
		/// Asserts that the reader is not buffer.
		/// </summary>
		/// <param name="bufferedXmlReader">The <see cref="T:Microsoft.Data.OData.Atom.BufferingXmlReader" /> to read from.</param>
		// Token: 0x060011B0 RID: 4528 RVA: 0x0004201A File Offset: 0x0004021A
		[Conditional("DEBUG")]
		internal static void AssertNotBuffering(this BufferingXmlReader bufferedXmlReader)
		{
		}

		/// <summary>
		/// Asserts that the reader is buffer.
		/// </summary>
		/// <param name="bufferedXmlReader">The <see cref="T:Microsoft.Data.OData.Atom.BufferingXmlReader" /> to read from.</param>
		// Token: 0x060011B1 RID: 4529 RVA: 0x0004201C File Offset: 0x0004021C
		[Conditional("DEBUG")]
		internal static void AssertBuffering(this BufferingXmlReader bufferedXmlReader)
		{
		}

		/// <summary>
		/// Reads the value of the element as a string.
		/// </summary>
		/// <param name="reader">The reader to read from.</param>
		/// <returns>The string value of the element.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element   - the element to read the value for.
		///                  XmlNodeType.Attribute - an attribute on the element to read the value for.
		/// Post-Condition:  Any                   - the node after the element.
		///
		/// This method is similar to ReadElementContentAsString with one difference:
		/// - It ignores Whitespace nodes - this is needed for compatiblity, WCF DS ignores insignificant whitespaces
		///     it does that by setting the IgnoreWhitespace option on reader settings, ODataLib can't do that
		///     cause it doesn't always control the creation of the XmlReader, so it has to explicitely ignore
		///     insignificant whitespaces.
		/// </remarks>
		// Token: 0x060011B2 RID: 4530 RVA: 0x00042020 File Offset: 0x00040220
		internal static string ReadElementValue(this XmlReader reader)
		{
			string text = reader.ReadElementContentValue();
			reader.Read();
			return text;
		}

		/// <summary>
		/// Reads the value of the first text, CDATA or significant whitespace node.
		/// </summary>
		/// <param name="reader">The reader to read from.</param>
		/// <returns>The value of the first text, CDATA or significant whitespace node.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element   - the element to read the value for.
		/// Post-Condition:  Any                   - the node after the element.
		/// </remarks>
		// Token: 0x060011B3 RID: 4531 RVA: 0x0004203C File Offset: 0x0004023C
		internal static string ReadFirstTextNodeValue(this XmlReader reader)
		{
			reader.MoveToElement();
			string text = null;
			if (!reader.IsEmptyElement)
			{
				bool flag = false;
				while (!flag && reader.Read())
				{
					XmlNodeType nodeType = reader.NodeType;
					switch (nodeType)
					{
					case XmlNodeType.Element:
						reader.SkipElementContent();
						continue;
					case XmlNodeType.Attribute:
						continue;
					case XmlNodeType.Text:
					case XmlNodeType.CDATA:
						break;
					default:
						switch (nodeType)
						{
						case XmlNodeType.SignificantWhitespace:
							break;
						case XmlNodeType.EndElement:
							flag = true;
							continue;
						default:
							continue;
						}
						break;
					}
					if (text == null)
					{
						text = reader.Value;
					}
				}
			}
			reader.Read();
			return text ?? string.Empty;
		}

		/// <summary>
		/// Reads the value of the element as a string.
		/// </summary>
		/// <param name="reader">The reader to read from.</param>
		/// <returns>The string value of the element.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element   - the element to read the value for.
		///                  XmlNodeType.Attribute - an attribute on the element to read the value for.
		/// Post-Condition:  XmlNodeType.Element    - the element was empty.
		///                  XmlNodeType.EndElement - the element had some value.
		///
		/// This method is similar to ReadElementContentAsString with two differences:
		/// - It ignores Whitespace nodes - this is needed for compatiblity, WCF DS ignores insignificant whitespaces
		///     it does that by setting the IgnoreWhitespace option on reader settings, ODataLib can't do that
		///     cause it doesn't always control the creation of the XmlReader, so it has to explicitely ignore
		///     insignificant whitespaces.
		/// - It leaves the reader positioned on the EndElement node (or the start node if it was empty).
		/// </remarks>
		// Token: 0x060011B4 RID: 4532 RVA: 0x000420C4 File Offset: 0x000402C4
		internal static string ReadElementContentValue(this XmlReader reader)
		{
			reader.MoveToElement();
			string text = null;
			if (reader.IsEmptyElement)
			{
				text = string.Empty;
			}
			else
			{
				StringBuilder stringBuilder = null;
				bool flag = false;
				while (!flag && reader.Read())
				{
					switch (reader.NodeType)
					{
					case XmlNodeType.Text:
					case XmlNodeType.CDATA:
					case XmlNodeType.SignificantWhitespace:
						if (text == null)
						{
							text = reader.Value;
							continue;
						}
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder();
							stringBuilder.Append(text);
							stringBuilder.Append(reader.Value);
							continue;
						}
						stringBuilder.Append(reader.Value);
						continue;
					case XmlNodeType.ProcessingInstruction:
					case XmlNodeType.Comment:
					case XmlNodeType.Whitespace:
						continue;
					case XmlNodeType.EndElement:
						flag = true;
						continue;
					}
					throw new ODataException(Strings.XmlReaderExtension_InvalidNodeInStringValue(reader.NodeType));
				}
				if (stringBuilder != null)
				{
					text = stringBuilder.ToString();
				}
				else if (text == null)
				{
					text = string.Empty;
				}
			}
			return text;
		}

		/// <summary>
		/// Reads from the XML reader skipping insignificant nodes.
		/// </summary>
		/// <param name="reader">The XML reader to read from.</param>
		/// <remarks>Do not use MoveToContent since for backward compatibility reasons we skip over nodes reported as Text which have
		/// whitespace only content (even though the XmlReader should report those as Whitespace).</remarks>
		// Token: 0x060011B5 RID: 4533 RVA: 0x000421B4 File Offset: 0x000403B4
		internal static void SkipInsignificantNodes(this XmlReader reader)
		{
			for (;;)
			{
				XmlNodeType nodeType = reader.NodeType;
				switch (nodeType)
				{
				case XmlNodeType.None:
				case XmlNodeType.ProcessingInstruction:
				case XmlNodeType.Comment:
					break;
				case XmlNodeType.Element:
					return;
				case XmlNodeType.Attribute:
				case XmlNodeType.CDATA:
				case XmlNodeType.EntityReference:
				case XmlNodeType.Entity:
					return;
				case XmlNodeType.Text:
					if (!XmlReaderExtensions.IsNullOrWhitespace(reader.Value))
					{
						return;
					}
					break;
				default:
					if (nodeType != XmlNodeType.Whitespace && nodeType != XmlNodeType.XmlDeclaration)
					{
						return;
					}
					break;
				}
				if (!reader.Read())
				{
					return;
				}
			}
		}

		/// <summary>
		/// Skips the content of the element and leaves the reader on the end element (or empty start element)
		/// </summary>
		/// <param name="reader">The reader to read from.</param>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element - the element to read
		///                  XmlNodeType.Attribute - attribute on the element to read
		/// Post-Condition:  XmlNodeType.Element - if the element was empty element with no content.
		///                  XmlNodeType.EndElement - if the element was element with empty content.
		/// </remarks>
		// Token: 0x060011B6 RID: 4534 RVA: 0x00042213 File Offset: 0x00040413
		internal static void SkipElementContent(this XmlReader reader)
		{
			reader.MoveToElement();
			if (!reader.IsEmptyElement)
			{
				reader.Read();
				while (reader.NodeType != XmlNodeType.EndElement)
				{
					reader.Skip();
				}
			}
		}

		/// <summary>
		/// Reads from the input until the first element is found.
		/// </summary>
		/// <param name="reader">The XML reader to read from.</param>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.None    - the reader hasn't been used yet.
		/// Post-Condition: XmlNodeType.Element - the reader is positioned on the root/first element.
		/// Note that the method will fail if the top-level contains any significant node other than the root element
		/// or if no root element is found.
		/// </remarks>
		// Token: 0x060011B7 RID: 4535 RVA: 0x0004223D File Offset: 0x0004043D
		internal static void ReadPayloadStart(this XmlReader reader)
		{
			reader.SkipInsignificantNodes();
			if (reader.NodeType != XmlNodeType.Element)
			{
				throw new ODataException(Strings.XmlReaderExtension_InvalidRootNode(reader.NodeType));
			}
		}

		/// <summary>
		/// Reads till the end of the input payload.
		/// </summary>
		/// <param name="reader">The XML reader to read from.</param>
		/// <remarks>
		/// Pre-Condition:  any               - the reader will verify that only insignificant node is present.
		/// Post-Condition: XmlNodeType.None  - the reader is at the end of the input.
		/// </remarks>
		// Token: 0x060011B8 RID: 4536 RVA: 0x00042264 File Offset: 0x00040464
		internal static void ReadPayloadEnd(this XmlReader reader)
		{
			reader.SkipInsignificantNodes();
			if (reader.NodeType != XmlNodeType.None && !reader.EOF)
			{
				throw new ODataException(Strings.XmlReaderExtension_InvalidRootNode(reader.NodeType));
			}
		}

		/// <summary>
		/// Determines if the current node's namespace equals to the specified <paramref name="namespaceUri" />
		/// </summary>
		/// <param name="reader">The XML reader to get the current node from.</param>
		/// <param name="namespaceUri">The namespace URI to compare, this must be a string already atomized in the <paramref name="reader" /> name table.</param>
		/// <returns>true if the current node is in the specified namespace; false otherwise.</returns>
		// Token: 0x060011B9 RID: 4537 RVA: 0x00042292 File Offset: 0x00040492
		internal static bool NamespaceEquals(this XmlReader reader, string namespaceUri)
		{
			return object.ReferenceEquals(reader.NamespaceURI, namespaceUri);
		}

		/// <summary>
		/// Determines if the current node's local name equals to the specified <paramref name="localName" />
		/// </summary>
		/// <param name="reader">The XML reader to get the current node from.</param>
		/// <param name="localName">The local name to compare, this must be a string already atomized in the <paramref name="reader" /> name table.</param>
		/// <returns>true if the current node has the specified local name; false otherwise.</returns>
		// Token: 0x060011BA RID: 4538 RVA: 0x000422A0 File Offset: 0x000404A0
		internal static bool LocalNameEquals(this XmlReader reader, string localName)
		{
			return object.ReferenceEquals(reader.LocalName, localName);
		}

		/// <summary>
		/// Tries to read the current element as an empty element (no or empty content).
		/// </summary>
		/// <param name="reader">The XML reader to read from.</param>
		/// <returns>true if the reader was on an empty element; false otherwise.</returns>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element - the element to read
		///                  XmlNodeType.Attribute - attribute on the element to read
		/// Post-Condition:  XmlNodeType.Element - if the element was empty element with no content.
		///                  XmlNodeType.EndElement - if the element was element with empty content.
		///                  any other - the first child node of the element, in this case the method returns false.
		/// </remarks>
		// Token: 0x060011BB RID: 4539 RVA: 0x000422AE File Offset: 0x000404AE
		internal static bool TryReadEmptyElement(this XmlReader reader)
		{
			reader.MoveToElement();
			return reader.IsEmptyElement || (reader.Read() && reader.NodeType == XmlNodeType.EndElement);
		}

		/// <summary>
		/// Reads to the next element encountered in an Xml payload.
		/// </summary>
		/// <param name="reader">The <see cref="T:System.Xml.XmlReader" /> to read from.</param>
		/// <returns>true if the method reached the next element; otherwise false.</returns>
		// Token: 0x060011BC RID: 4540 RVA: 0x000422D6 File Offset: 0x000404D6
		internal static bool TryReadToNextElement(this XmlReader reader)
		{
			while (reader.Read())
			{
				if (reader.NodeType == XmlNodeType.Element)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>
		/// Checks whether the specifies string is null or blank.
		/// </summary>
		/// <param name="text">Text to check.</param>
		/// <returns>true if text is null, empty, or all whitespace characters.</returns>
		// Token: 0x060011BD RID: 4541 RVA: 0x000422EE File Offset: 0x000404EE
		private static bool IsNullOrWhitespace(string text)
		{
			return string.IsNullOrWhiteSpace(text);
		}
	}
}
