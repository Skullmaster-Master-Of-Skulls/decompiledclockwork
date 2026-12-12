using System;

namespace MailBee.Mime
{
	/// <summary>
	/// Defines the modes which specify if (and how) the values of string properties of <see cref="T:MailBee.Mime.MailMessage" /> and
	/// dependent objects should be charset-converted when being returned to the application.
	/// <seealso cref="P:MailBee.Mime.MessageParserConfig.CharsetConverter" />
	/// </summary>
	/// <remarks>
	/// <para>By default, all string properties of <see cref="T:MailBee.Mime.MailMessage" /> and dependent objects (such as <see cref="T:MailBee.Mime.Attachment" />,
	/// <see cref="T:MailBee.Mime.MimePart" />, etc) return string values in Unicode. Most applications live fine with that.</para>
	/// <para>However, if you are developing non-Unicode web application (i.e. it can use the charset different from UTF-8), you can use
	/// <see cref="P:MailBee.Mime.StringConversionConfig.ConversionMode">MailMessage.Parser.CharsetConverter.ConversionMode</see> property
	/// to tell MailBee to return strings in another charset encoding.</para>
	/// <para>The modes defined in this enumeration control if the message data will be returned as Unicode
	/// or will retain the same encoding it has in the message or will be converted using another encoding.</para>
	/// </remarks>
	// Token: 0x02000567 RID: 1383
	public enum StringConversionMode
	{
		/// <summary>
		/// The strings will be returned as Unicode. This is normal behavior suitable for most applications.
		/// </summary>
		// Token: 0x04001FA3 RID: 8099
		NoConversion,
		/// <summary>
		/// The original encoding of the string data should be kept.
		/// </summary>
		// Token: 0x04001FA4 RID: 8100
		KeepOriginalByteEncoding,
		/// <summary>
		/// Convert the string data into Windows version of the original encoding.
		/// </summary>
		// Token: 0x04001FA5 RID: 8101
		ConvertToWinByteEncoding,
		/// <summary>
		/// Convert the string data into the specified <see cref="P:MailBee.Mime.StringConversionConfig.DestinationEncoding" />.
		/// </summary>
		// Token: 0x04001FA6 RID: 8102
		ConvertToDestinationEncoding
	}
}
