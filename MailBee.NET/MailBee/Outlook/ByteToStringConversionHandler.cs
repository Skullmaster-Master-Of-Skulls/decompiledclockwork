using System;

namespace MailBee.Outlook
{
	/// <summary>
	/// Defines the signature of a method supplied by the application in order to get string from SINGLE bytes data when making MSG-to-EML conversion.
	/// </summary>
	/// <param name="data">A byte array for conversion to string.</param>
	/// <returns>A string after conversion from bytes with user-defined encoding.</returns>
	// Token: 0x02000588 RID: 1416
	// (Invoke) Token: 0x06002F59 RID: 12121
	public delegate string ByteToStringConversionHandler(byte[] data);
}
