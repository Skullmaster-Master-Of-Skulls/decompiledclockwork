using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// The character set from which the CaptchaImage text is randomly generated.
	/// </summary>
	// Token: 0x020016CB RID: 5835
	public enum CaptchaPossibleChars
	{
		/// <summary>
		/// The CaptchaImage text will be generated from letters and numbers.
		/// </summary>
		// Token: 0x04004129 RID: 16681
		LettersAndNumbers,
		/// <summary>
		/// The CaptchaImage text will be generated from letters.
		/// </summary>
		// Token: 0x0400412A RID: 16682
		Letters,
		/// <summary>
		/// The CaptchaImage text will be generated from numbers.
		/// </summary>
		// Token: 0x0400412B RID: 16683
		Numbers,
		/// <summary>
		/// The CaptchaImage text will be generated from custom character set (the RadCaptcha property 'CharSet' is used to specify the characters).
		/// </summary>
		// Token: 0x0400412C RID: 16684
		CustomCharSet
	}
}
