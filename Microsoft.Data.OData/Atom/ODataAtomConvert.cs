using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Data.OData.Atom
{
	/// <summary>
	/// Helper to convert values to strings compliant to the ATOM format
	/// </summary>
	// Token: 0x02000285 RID: 645
	internal static class ODataAtomConvert
	{
		/// <summary>
		/// Converts a boolean to the corresponding ATOM string representation.
		/// </summary>
		/// <param name="b">The boolean value to convert.</param>
		/// <returns>The ATOM strings representing boolean literals.</returns>
		// Token: 0x0600156B RID: 5483 RVA: 0x0004EA53 File Offset: 0x0004CC53
		internal static string ToString(bool b)
		{
			if (!b)
			{
				return "false";
			}
			return "true";
		}

		/// <summary>
		/// Converts a byte to the corresponding ATOM string representation.
		/// </summary>
		/// <param name="b">The byte value to convert.</param>
		/// <returns>The ATOM strings representing the byte value.</returns>
		// Token: 0x0600156C RID: 5484 RVA: 0x0004EA63 File Offset: 0x0004CC63
		internal static string ToString(byte b)
		{
			return XmlConvert.ToString(b);
		}

		/// <summary>
		/// Converts a decimal to the corresponding ATOM string representation.
		/// </summary>
		/// <param name="d">The decimal value to convert.</param>
		/// <returns>The ATOM strings representing the decimal value.</returns>
		// Token: 0x0600156D RID: 5485 RVA: 0x0004EA6B File Offset: 0x0004CC6B
		internal static string ToString(decimal d)
		{
			return XmlConvert.ToString(d);
		}

		/// <summary>
		/// Converts the given date/time value to the string appropriate for Atom format
		/// </summary>
		/// <param name="dt">The date/time value to convert.</param>
		/// <returns>The string version of the date/time value in Atom format.</returns>
		// Token: 0x0600156E RID: 5486 RVA: 0x0004EA73 File Offset: 0x0004CC73
		internal static string ToString(this DateTime dt)
		{
			return PlatformHelper.ConvertDateTimeToString(dt);
		}

		/// <summary>
		/// Converts the given DateTimeOffset value to string appropriate for Atom format.
		/// </summary>
		/// <param name="dateTime">Given DateTimeOffset value.</param>
		/// <returns>Atom format string representation of <paramref name="dateTime" />.</returns>
		// Token: 0x0600156F RID: 5487 RVA: 0x0004EA7B File Offset: 0x0004CC7B
		internal static string ToString(DateTimeOffset dateTime)
		{
			return XmlConvert.ToString(dateTime);
		}

		/// <summary>
		/// Converts the given DateTimeOffset value to string appropriate for Atom format.
		/// ToAtomString is used to write values in atom specific elements like updated, etc.
		/// </summary>
		/// <param name="dateTime">Given DateTimeOffset value.</param>
		/// <returns>Atom format string representation of <paramref name="dateTime" />.</returns>
		// Token: 0x06001570 RID: 5488 RVA: 0x0004EA84 File Offset: 0x0004CC84
		internal static string ToAtomString(DateTimeOffset dateTime)
		{
			if (dateTime.Offset == ODataAtomConvert.zeroOffset)
			{
				return dateTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
			}
			return dateTime.ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture);
		}

		/// <summary>
		/// Converts the given timespan value to the string appropriate for Atom format
		/// </summary>
		/// <param name="ts">The timespan value to convert.</param>
		/// <returns>The string version of the timespan value in Atom format.</returns>
		// Token: 0x06001571 RID: 5489 RVA: 0x0004EACF File Offset: 0x0004CCCF
		internal static string ToString(this TimeSpan ts)
		{
			return XmlConvert.ToString(ts);
		}

		/// <summary>
		/// Converts the given double value to the string appropriate for Atom format
		/// </summary>
		/// <param name="d">The double value to convert.</param>
		/// <returns>The string version of the double value in Atom format.</returns>
		// Token: 0x06001572 RID: 5490 RVA: 0x0004EAD7 File Offset: 0x0004CCD7
		internal static string ToString(this double d)
		{
			return XmlConvert.ToString(d);
		}

		/// <summary>
		/// Converts the given Int16 value to the string appropriate for Atom format
		/// </summary>
		/// <param name="i">The Int16 value to convert.</param>
		/// <returns>The string version of the Int16 value in Atom format.</returns>
		// Token: 0x06001573 RID: 5491 RVA: 0x0004EADF File Offset: 0x0004CCDF
		internal static string ToString(this short i)
		{
			return XmlConvert.ToString(i);
		}

		/// <summary>
		/// Converts the given Int32 value to the string appropriate for Atom format.
		/// </summary>
		/// <param name="i">The Int32 value to convert.</param>
		/// <returns>The string version of the Int32 in Atom format.</returns>
		// Token: 0x06001574 RID: 5492 RVA: 0x0004EAE7 File Offset: 0x0004CCE7
		internal static string ToString(this int i)
		{
			return XmlConvert.ToString(i);
		}

		/// <summary>
		/// Converts the given Int64 value to the string appropriate for Atom format.
		/// </summary>
		/// <param name="i">The Int64 value to convert.</param>
		/// <returns>The string version of the Int64 in Atom format.</returns>
		// Token: 0x06001575 RID: 5493 RVA: 0x0004EAEF File Offset: 0x0004CCEF
		internal static string ToString(this long i)
		{
			return XmlConvert.ToString(i);
		}

		/// <summary>
		/// Converts the given SByte value to the string appropriate for Atom format.
		/// </summary>
		/// <param name="sb">The SByte value to convert.</param>
		/// <returns>The string version of the SByte in Atom format.</returns>
		// Token: 0x06001576 RID: 5494 RVA: 0x0004EAF7 File Offset: 0x0004CCF7
		internal static string ToString(this sbyte sb)
		{
			return XmlConvert.ToString(sb);
		}

		/// <summary>
		/// Converts the given byte array value to the string appropriate for Atom format.
		/// </summary>
		/// <param name="bytes">The byte array to convert.</param>
		/// <returns>The string version of the byte array in Atom format.</returns>
		// Token: 0x06001577 RID: 5495 RVA: 0x0004EAFF File Offset: 0x0004CCFF
		internal static string ToString(this byte[] bytes)
		{
			return Convert.ToBase64String(bytes);
		}

		/// <summary>
		/// Converts the given Single value to the string appropriate for Atom format.
		/// </summary>
		/// <param name="s">The Single value to convert.</param>
		/// <returns>The string version of the Single in Atom format.</returns>
		// Token: 0x06001578 RID: 5496 RVA: 0x0004EB07 File Offset: 0x0004CD07
		internal static string ToString(this float s)
		{
			return XmlConvert.ToString(s);
		}

		/// <summary>
		/// Converts the given Guid value to the string appropriate for Atom format.
		/// </summary>
		/// <param name="guid">The Guid value to convert.</param>
		/// <returns>The string version of the Guid in Atom format.</returns>
		// Token: 0x06001579 RID: 5497 RVA: 0x0004EB0F File Offset: 0x0004CD0F
		internal static string ToString(this Guid guid)
		{
			return XmlConvert.ToString(guid);
		}

		/// <summary>Used for settings the updated element properly.</summary>
		// Token: 0x040007D2 RID: 2002
		private static readonly TimeSpan zeroOffset = new TimeSpan(0, 0, 0);
	}
}
