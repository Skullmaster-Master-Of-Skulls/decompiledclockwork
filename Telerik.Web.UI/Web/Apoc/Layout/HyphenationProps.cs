using System;

namespace Telerik.Web.Apoc.Layout
{
	/// Store all hyphenation related properties on an FO.
	/// Public "structure" allows direct member access.
	// Token: 0x020015EA RID: 5610
	internal class HyphenationProps
	{
		// Token: 0x04003CDC RID: 15580
		public int hyphenate;

		// Token: 0x04003CDD RID: 15581
		public char hyphenationChar;

		// Token: 0x04003CDE RID: 15582
		public int hyphenationPushCharacterCount;

		// Token: 0x04003CDF RID: 15583
		public int hyphenationRemainCharacterCount;

		// Token: 0x04003CE0 RID: 15584
		public string language;

		// Token: 0x04003CE1 RID: 15585
		public string country;
	}
}
