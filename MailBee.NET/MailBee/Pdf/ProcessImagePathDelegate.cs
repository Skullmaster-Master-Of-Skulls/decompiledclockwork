using System;

namespace MailBee.Pdf
{
	/// <summary>
	/// Defines the delegate for processing of absent images or images with incorrect path.
	/// </summary>
	/// <param name="imgPath">A string with URI or full path to the image.</param>
	/// <returns>A string with URI or full path to the image corrected by the application.</returns>
	/// <remarks>To set this delegate, use <see cref="P:MailBee.Pdf.HtmlToPdf.OnProcessImagePath" /> property.</remarks>
	// Token: 0x02000016 RID: 22
	// (Invoke) Token: 0x060000DE RID: 222
	public delegate string ProcessImagePathDelegate(string imgPath);
}
