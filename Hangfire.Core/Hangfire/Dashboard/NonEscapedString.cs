using System;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C6 RID: 198
	public class NonEscapedString
	{
		// Token: 0x06000529 RID: 1321 RVA: 0x0000E590 File Offset: 0x0000C790
		public NonEscapedString(string value)
		{
			this._value = value;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0000E5A0 File Offset: 0x0000C7A0
		public override string ToString()
		{
			return this._value;
		}

		// Token: 0x040001C5 RID: 453
		private readonly string _value;
	}
}
