using System;
using System.Xml;
using Microsoft.Data.Edm;
using Microsoft.Data.OData.Atom;
using Microsoft.Data.OData.Metadata;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Utility methods around writing of ATOM values.
	/// </summary>
	// Token: 0x0200029B RID: 667
	internal static class AtomValueUtils
	{
		/// <summary>
		/// Converts the given value to the ATOM string representation
		/// and uses the writer to write it.
		/// </summary>
		/// <param name="writer">The writer to write the stringified value.</param>
		/// <param name="value">The value to be written.</param>
		// Token: 0x0600168B RID: 5771 RVA: 0x0005200C File Offset: 0x0005020C
		internal static void WritePrimitiveValue(XmlWriter writer, object value)
		{
			if (!PrimitiveConverter.Instance.TryWriteAtom(value, writer))
			{
				string text = AtomValueUtils.ConvertPrimitiveToString(value);
				ODataAtomWriterUtils.WriteString(writer, text);
			}
		}

		/// <summary>Converts the specified value to a serializable string in ATOM format, or throws an exception if the value cannot be converted.</summary>
		/// <param name="value">Non-null value to convert.</param>
		/// <returns>The specified value converted to an ATOM string.</returns>
		// Token: 0x0600168C RID: 5772 RVA: 0x00052038 File Offset: 0x00050238
		internal static string ConvertPrimitiveToString(object value)
		{
			string text;
			if (!AtomValueUtils.TryConvertPrimitiveToString(value, out text))
			{
				throw new ODataException(Strings.AtomValueUtils_CannotConvertValueToAtomPrimitive(value.GetType().FullName));
			}
			return text;
		}

		/// <summary>
		/// Reads a value of an XML element and converts it to the target primitive value.
		/// </summary>
		/// <param name="reader">The XML reader to read the value from.</param>
		/// <param name="primitiveTypeReference">The primitive type reference to convert the value to.</param>
		/// <returns>The primitive value read.</returns>
		/// <remarks>This method does not read null values, it only reads the actual element value (not its attributes).</remarks>
		/// <remarks>
		/// Pre-Condition:   XmlNodeType.Element   - the element to read the value for.
		///                  XmlNodeType.Attribute - an attribute on the element to read the value for.
		/// Post-Condition:  XmlNodeType.Element    - the element was empty.
		///                  XmlNodeType.EndElement - the element had some value.
		/// </remarks>
		// Token: 0x0600168D RID: 5773 RVA: 0x00052068 File Offset: 0x00050268
		internal static object ReadPrimitiveValue(XmlReader reader, IEdmPrimitiveTypeReference primitiveTypeReference)
		{
			object obj;
			if (!PrimitiveConverter.Instance.TryTokenizeFromXml(reader, EdmLibraryExtensions.GetPrimitiveClrType(primitiveTypeReference), out obj))
			{
				string text = reader.ReadElementContentValue();
				return AtomValueUtils.ConvertStringToPrimitive(text, primitiveTypeReference);
			}
			return obj;
		}

		/// <summary>
		/// Converts a given <see cref="T:Microsoft.Data.OData.Atom.AtomTextConstructKind" /> to a string appropriate for Atom format.
		/// </summary>
		/// <param name="textConstructKind">The text construct kind to convert.</param>
		/// <returns>The string version of the text construct format in Atom format.</returns>
		// Token: 0x0600168E RID: 5774 RVA: 0x0005209C File Offset: 0x0005029C
		internal static string ToString(AtomTextConstructKind textConstructKind)
		{
			switch (textConstructKind)
			{
			case AtomTextConstructKind.Text:
				return "text";
			case AtomTextConstructKind.Html:
				return "html";
			case AtomTextConstructKind.Xhtml:
				return "xhtml";
			default:
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.ODataAtomConvert_ToString));
			}
		}

		/// <summary>Converts the specified value to a serializable string in ATOM format.</summary>
		/// <param name="value">Non-null value to convert.</param>
		/// <param name="result">The specified value converted to an ATOM string.</param>
		/// <returns>boolean value indicating conversion successful conversion</returns>
		// Token: 0x0600168F RID: 5775 RVA: 0x000520E4 File Offset: 0x000502E4
		internal static bool TryConvertPrimitiveToString(object value, out string result)
		{
			result = null;
			switch (PlatformHelper.GetTypeCode(value.GetType()))
			{
			case TypeCode.Boolean:
				result = ODataAtomConvert.ToString((bool)value);
				return true;
			case TypeCode.SByte:
				result = ((sbyte)value).ToString();
				return true;
			case TypeCode.Byte:
				result = ODataAtomConvert.ToString((byte)value);
				return true;
			case TypeCode.Int16:
				result = ((short)value).ToString();
				return true;
			case TypeCode.Int32:
				result = ((int)value).ToString();
				return true;
			case TypeCode.Int64:
				result = ((long)value).ToString();
				return true;
			case TypeCode.Single:
				result = ((float)value).ToString();
				return true;
			case TypeCode.Double:
				result = ((double)value).ToString();
				return true;
			case TypeCode.Decimal:
				result = ODataAtomConvert.ToString((decimal)value);
				return true;
			case TypeCode.DateTime:
				result = ((DateTime)value).ToString();
				return true;
			case TypeCode.String:
				result = (string)value;
				return true;
			}
			byte[] array = value as byte[];
			if (array != null)
			{
				result = array.ToString();
			}
			else if (value is DateTimeOffset)
			{
				result = ODataAtomConvert.ToString((DateTimeOffset)value);
			}
			else if (value is Guid)
			{
				result = ((Guid)value).ToString();
			}
			else
			{
				if (!(value is TimeSpan))
				{
					return false;
				}
				result = ((TimeSpan)value).ToString();
			}
			return true;
		}

		/// <summary>
		/// Converts a string to a primitive value.
		/// </summary>
		/// <param name="text">The string text to convert.</param>
		/// <param name="targetTypeReference">Type to convert the string to.</param>
		/// <returns>The value converted to the target type.</returns>
		/// <remarks>This method does not convert null value.</remarks>
		// Token: 0x06001690 RID: 5776 RVA: 0x00052264 File Offset: 0x00050464
		internal static object ConvertStringToPrimitive(string text, IEdmPrimitiveTypeReference targetTypeReference)
		{
			try
			{
				switch (targetTypeReference.PrimitiveKind())
				{
				case EdmPrimitiveTypeKind.Binary:
					return Convert.FromBase64String(text);
				case EdmPrimitiveTypeKind.Boolean:
					return AtomValueUtils.ConvertXmlBooleanValue(text);
				case EdmPrimitiveTypeKind.Byte:
					return XmlConvert.ToByte(text);
				case EdmPrimitiveTypeKind.DateTime:
					return PlatformHelper.ConvertStringToDateTime(text);
				case EdmPrimitiveTypeKind.DateTimeOffset:
					return PlatformHelper.ConvertStringToDateTimeOffset(text);
				case EdmPrimitiveTypeKind.Decimal:
					return XmlConvert.ToDecimal(text);
				case EdmPrimitiveTypeKind.Double:
					return XmlConvert.ToDouble(text);
				case EdmPrimitiveTypeKind.Guid:
					return new Guid(text);
				case EdmPrimitiveTypeKind.Int16:
					return XmlConvert.ToInt16(text);
				case EdmPrimitiveTypeKind.Int32:
					return XmlConvert.ToInt32(text);
				case EdmPrimitiveTypeKind.Int64:
					return XmlConvert.ToInt64(text);
				case EdmPrimitiveTypeKind.SByte:
					return XmlConvert.ToSByte(text);
				case EdmPrimitiveTypeKind.Single:
					return XmlConvert.ToSingle(text);
				case EdmPrimitiveTypeKind.String:
					return text;
				case EdmPrimitiveTypeKind.Time:
					return XmlConvert.ToTimeSpan(text);
				}
				throw new ODataException(Strings.General_InternalError(InternalErrorCodes.AtomValueUtils_ConvertStringToPrimitive));
			}
			catch (Exception ex)
			{
				if (!ExceptionUtils.IsCatchableExceptionType(ex))
				{
					throw;
				}
				throw ReaderValidationUtils.GetPrimitiveTypeConversionException(targetTypeReference, ex);
			}
			object obj;
			return obj;
		}

		/// <summary>
		/// Reimplementation of XmlConvert.ToBoolean that accepts 'True' and 'False' in addition
		/// to 'true' and 'false'.
		/// </summary>
		/// <param name="text">The string value read from the Xml reader.</param>
		/// <returns>The converted boolean value.</returns>
		// Token: 0x06001691 RID: 5777 RVA: 0x00052424 File Offset: 0x00050624
		private static bool ConvertXmlBooleanValue(string text)
		{
			text = text.Trim(AtomValueUtils.XmlWhitespaceChars);
			string text2;
			switch (text2 = text)
			{
			case "true":
			case "True":
			case "1":
				return true;
			case "false":
			case "False":
			case "0":
				return false;
			}
			return XmlConvert.ToBoolean(text);
		}

		/// <summary>The characters that are considered to be whitespace by XmlConvert.</summary>
		// Token: 0x04000906 RID: 2310
		private static readonly char[] XmlWhitespaceChars = new char[] { ' ', '\t', '\n', '\r' };
	}
}
