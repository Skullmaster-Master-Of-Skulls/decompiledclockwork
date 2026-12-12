using System;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// OData ATOM deserializer for error payloads.
	/// </summary>
	// Token: 0x020001F3 RID: 499
	internal sealed class ODataAtomErrorDeserializer : ODataAtomDeserializer
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="atomInputContext">The ATOM input context to read from.</param>
		// Token: 0x06000F56 RID: 3926 RVA: 0x00036DF2 File Offset: 0x00034FF2
		internal ODataAtomErrorDeserializer(ODataAtomInputContext atomInputContext)
			: base(atomInputContext)
		{
		}

		/// <summary>
		/// Reads the content of an error element.
		/// </summary>
		/// <param name="xmlReader">The Xml reader to read the error payload from.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of recursive internalexception elements to allow.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataError" /> representing the error.</returns>
		/// <remarks>
		/// This method is used to read top-level errors as well as in-stream errors (from inside the buffering Xml reader).
		/// Pre-Condition:  XmlNodeType.Element   - The m:error start element.
		/// Post-Condition: XmlNodeType.EndElement - The m:error end-element.
		///                 XmlNodeType.Element    - The empty m:error start element.
		/// </remarks>
		// Token: 0x06000F57 RID: 3927 RVA: 0x00036DFC File Offset: 0x00034FFC
		internal static ODataError ReadErrorElement(BufferingXmlReader xmlReader, int maxInnerErrorDepth)
		{
			ODataError odataError = new ODataError();
			ODataAtomErrorDeserializer.DuplicateErrorElementPropertyBitMask duplicateErrorElementPropertyBitMask = ODataAtomErrorDeserializer.DuplicateErrorElementPropertyBitMask.None;
			if (!xmlReader.IsEmptyElement)
			{
				xmlReader.Read();
				for (;;)
				{
					XmlNodeType nodeType = xmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							goto IL_00E4;
						}
					}
					else
					{
						string localName;
						if (!xmlReader.NamespaceEquals(xmlReader.ODataMetadataNamespace) || (localName = xmlReader.LocalName) == null)
						{
							goto IL_00E4;
						}
						if (!(localName == "code"))
						{
							if (!(localName == "message"))
							{
								if (!(localName == "innererror"))
								{
									goto IL_00E4;
								}
								ODataAtomErrorDeserializer.VerifyErrorElementNotFound(ref duplicateErrorElementPropertyBitMask, ODataAtomErrorDeserializer.DuplicateErrorElementPropertyBitMask.InnerError, "innererror");
								odataError.InnerError = ODataAtomErrorDeserializer.ReadInnerErrorElement(xmlReader, 0, maxInnerErrorDepth);
							}
							else
							{
								ODataAtomErrorDeserializer.VerifyErrorElementNotFound(ref duplicateErrorElementPropertyBitMask, ODataAtomErrorDeserializer.DuplicateErrorElementPropertyBitMask.Message, "message");
								odataError.MessageLanguage = xmlReader.GetAttribute(xmlReader.XmlLangAttributeName, xmlReader.XmlNamespace);
								odataError.Message = xmlReader.ReadElementValue();
							}
						}
						else
						{
							ODataAtomErrorDeserializer.VerifyErrorElementNotFound(ref duplicateErrorElementPropertyBitMask, ODataAtomErrorDeserializer.DuplicateErrorElementPropertyBitMask.Code, "code");
							odataError.ErrorCode = xmlReader.ReadElementValue();
						}
					}
					IL_00EA:
					if (xmlReader.NodeType == XmlNodeType.EndElement)
					{
						break;
					}
					continue;
					IL_00E4:
					xmlReader.Skip();
					goto IL_00EA;
				}
			}
			return odataError;
		}

		/// <summary>
		/// Reads a top-level error.
		/// </summary>
		/// <returns>An <see cref="T:Microsoft.Data.OData.ODataError" /> representing the read error.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.None    - assumes that the Xml reader has not been used yet.
		/// Post-Condition: Any                 - the next node after the m:error end element or the empty m:error element node.
		/// </remarks>
		// Token: 0x06000F58 RID: 3928 RVA: 0x00036F04 File Offset: 0x00035104
		internal ODataError ReadTopLevelError()
		{
			ODataError odataError2;
			try
			{
				base.XmlReader.DisableInStreamErrorDetection = true;
				base.ReadPayloadStart();
				if (!base.XmlReader.NamespaceEquals(base.XmlReader.ODataMetadataNamespace) || !base.XmlReader.LocalNameEquals(base.XmlReader.ODataErrorElementName))
				{
					throw new ODataErrorException(Strings.ODataAtomErrorDeserializer_InvalidRootElement(base.XmlReader.Name, base.XmlReader.NamespaceURI));
				}
				ODataError odataError = ODataAtomErrorDeserializer.ReadErrorElement(base.XmlReader, base.MessageReaderSettings.MessageQuotas.MaxNestingDepth);
				base.XmlReader.Read();
				base.ReadPayloadEnd();
				odataError2 = odataError;
			}
			finally
			{
				base.XmlReader.DisableInStreamErrorDetection = false;
			}
			return odataError2;
		}

		/// <summary>
		/// Verifies that the specified element was not yet found in a top-level error element.
		/// </summary>
		/// <param name="elementsFoundBitField">
		/// The bit field which stores which elements of an error were found so far.
		/// </param>
		/// <param name="elementFoundBitMask">The bit mask for the element to check.</param>
		/// <param name="elementName">The name of the element to check (used for error reporting).</param>
		// Token: 0x06000F59 RID: 3929 RVA: 0x00036FC4 File Offset: 0x000351C4
		private static void VerifyErrorElementNotFound(ref ODataAtomErrorDeserializer.DuplicateErrorElementPropertyBitMask elementsFoundBitField, ODataAtomErrorDeserializer.DuplicateErrorElementPropertyBitMask elementFoundBitMask, string elementName)
		{
			if ((elementsFoundBitField & elementFoundBitMask) == elementFoundBitMask)
			{
				throw new ODataException(Strings.ODataAtomErrorDeserializer_MultipleErrorElementsWithSameName(elementName));
			}
			elementsFoundBitField |= elementFoundBitMask;
		}

		/// <summary>
		/// Verifies that the specified element was not yet found in an inner error element.
		/// </summary>
		/// <param name="elementsFoundBitField">
		/// The bit field which stores which elements of an inner error were found so far.
		/// </param>
		/// <param name="elementFoundBitMask">The bit mask for the element to check.</param>
		/// <param name="elementName">The name of the element to check (used for error reporting).</param>
		// Token: 0x06000F5A RID: 3930 RVA: 0x00036FDF File Offset: 0x000351DF
		private static void VerifyInnerErrorElementNotFound(ref ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask elementsFoundBitField, ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask elementFoundBitMask, string elementName)
		{
			if ((elementsFoundBitField & elementFoundBitMask) == elementFoundBitMask)
			{
				throw new ODataException(Strings.ODataAtomErrorDeserializer_MultipleInnerErrorElementsWithSameName(elementName));
			}
			elementsFoundBitField |= elementFoundBitMask;
		}

		/// <summary>
		/// Reads the content of an inner error element.
		/// </summary>
		/// <param name="xmlReader">The (buffering) Xml reader to read the error payload from.</param>
		/// <param name="recursionDepth">The number of times this function has been called recursively.</param>
		/// <param name="maxInnerErrorDepth">The maximumum number of recursive internalexception elements to allow.</param>
		/// <returns>The <see cref="T:Microsoft.Data.OData.ODataInnerError" /> representing the inner error.</returns>
		/// <remarks>
		/// Pre-Condition:  XmlNodeType.Element - the m:innererror or m:internalexception element
		/// Post-Condition: Any                 - the node after the m:innererror/m:internalexception end element or the node after the empty m:innererror/m:internalexception element node.
		/// </remarks>
		// Token: 0x06000F5B RID: 3931 RVA: 0x00036FFC File Offset: 0x000351FC
		private static ODataInnerError ReadInnerErrorElement(BufferingXmlReader xmlReader, int recursionDepth, int maxInnerErrorDepth)
		{
			ValidationUtils.IncreaseAndValidateRecursionDepth(ref recursionDepth, maxInnerErrorDepth);
			ODataInnerError odataInnerError = new ODataInnerError();
			ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask duplicateInnerErrorElementPropertyBitMask = ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask.None;
			if (!xmlReader.IsEmptyElement)
			{
				xmlReader.Read();
				for (;;)
				{
					XmlNodeType nodeType = xmlReader.NodeType;
					if (nodeType != XmlNodeType.Element)
					{
						if (nodeType != XmlNodeType.EndElement)
						{
							goto IL_00FC;
						}
					}
					else
					{
						string localName;
						if (!xmlReader.NamespaceEquals(xmlReader.ODataMetadataNamespace) || (localName = xmlReader.LocalName) == null)
						{
							goto IL_00FC;
						}
						if (!(localName == "message"))
						{
							if (!(localName == "type"))
							{
								if (!(localName == "stacktrace"))
								{
									if (!(localName == "internalexception"))
									{
										goto IL_00FC;
									}
									ODataAtomErrorDeserializer.VerifyInnerErrorElementNotFound(ref duplicateInnerErrorElementPropertyBitMask, ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask.InternalException, "internalexception");
									odataInnerError.InnerError = ODataAtomErrorDeserializer.ReadInnerErrorElement(xmlReader, recursionDepth, maxInnerErrorDepth);
								}
								else
								{
									ODataAtomErrorDeserializer.VerifyInnerErrorElementNotFound(ref duplicateInnerErrorElementPropertyBitMask, ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask.StackTrace, "stacktrace");
									odataInnerError.StackTrace = xmlReader.ReadElementValue();
								}
							}
							else
							{
								ODataAtomErrorDeserializer.VerifyInnerErrorElementNotFound(ref duplicateInnerErrorElementPropertyBitMask, ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask.TypeName, "type");
								odataInnerError.TypeName = xmlReader.ReadElementValue();
							}
						}
						else
						{
							ODataAtomErrorDeserializer.VerifyInnerErrorElementNotFound(ref duplicateInnerErrorElementPropertyBitMask, ODataAtomErrorDeserializer.DuplicateInnerErrorElementPropertyBitMask.Message, "message");
							odataInnerError.Message = xmlReader.ReadElementValue();
						}
					}
					IL_0102:
					if (xmlReader.NodeType == XmlNodeType.EndElement)
					{
						break;
					}
					continue;
					IL_00FC:
					xmlReader.Skip();
					goto IL_0102;
				}
			}
			xmlReader.Read();
			return odataInnerError;
		}

		/// <summary>
		/// An enumeration of the various kinds of elements in an m:error element.
		/// </summary>
		// Token: 0x020001F4 RID: 500
		[Flags]
		private enum DuplicateErrorElementPropertyBitMask
		{
			/// <summary>No duplicates.</summary>
			// Token: 0x04000567 RID: 1383
			None = 0,
			/// <summary>The 'code' element of the error element.</summary>
			// Token: 0x04000568 RID: 1384
			Code = 1,
			/// <summary>The 'message' element of the error element.</summary>
			// Token: 0x04000569 RID: 1385
			Message = 2,
			/// <summary>The 'innererror' element of the error element.</summary>
			// Token: 0x0400056A RID: 1386
			InnerError = 4
		}

		/// <summary>
		/// An enumeration of the various kinds of elements in an internal error element.
		/// </summary>
		// Token: 0x020001F5 RID: 501
		[Flags]
		private enum DuplicateInnerErrorElementPropertyBitMask
		{
			/// <summary>No duplicates.</summary>
			// Token: 0x0400056C RID: 1388
			None = 0,
			/// <summary>The 'message' element of the inner error element.</summary>
			// Token: 0x0400056D RID: 1389
			Message = 1,
			/// <summary>The 'type' element of the inner error element.</summary>
			// Token: 0x0400056E RID: 1390
			TypeName = 2,
			/// <summary>The 'stacktrace' element of the inner error element.</summary>
			// Token: 0x0400056F RID: 1391
			StackTrace = 4,
			/// <summary>The 'internalexception' element of the inner error element.</summary>
			// Token: 0x04000570 RID: 1392
			InternalException = 8
		}
	}
}
