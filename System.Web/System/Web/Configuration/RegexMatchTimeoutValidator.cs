using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x020006C8 RID: 1736
	internal sealed class RegexMatchTimeoutValidator : TimeSpanValidator
	{
		// Token: 0x060053C9 RID: 21449 RVA: 0x001264F7 File Offset: 0x001246F7
		public RegexMatchTimeoutValidator()
			: base(RegexMatchTimeoutValidator._minValue, RegexMatchTimeoutValidator._maxValue)
		{
		}

		// Token: 0x04002C11 RID: 11281
		private static readonly TimeSpan _minValue = TimeSpan.Zero;

		// Token: 0x04002C12 RID: 11282
		private static readonly TimeSpan _maxValue = TimeSpan.FromMilliseconds(2147483646.0);
	}
}
