using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006A7 RID: 1703
	internal sealed class CompiledRegexRunner : RegexRunner
	{
		// Token: 0x06003FB2 RID: 16306 RVA: 0x0010BEDD File Offset: 0x0010A0DD
		internal CompiledRegexRunner()
		{
		}

		// Token: 0x06003FB3 RID: 16307 RVA: 0x0010BEE5 File Offset: 0x0010A0E5
		internal void SetDelegates(NoParamDelegate go, FindFirstCharDelegate firstChar, NoParamDelegate trackCount)
		{
			this.goMethod = go;
			this.findFirstCharMethod = firstChar;
			this.initTrackCountMethod = trackCount;
		}

		// Token: 0x06003FB4 RID: 16308 RVA: 0x0010BEFC File Offset: 0x0010A0FC
		protected override void Go()
		{
			this.goMethod(this);
		}

		// Token: 0x06003FB5 RID: 16309 RVA: 0x0010BF0A File Offset: 0x0010A10A
		protected override bool FindFirstChar()
		{
			return this.findFirstCharMethod(this);
		}

		// Token: 0x06003FB6 RID: 16310 RVA: 0x0010BF18 File Offset: 0x0010A118
		protected override void InitTrackCount()
		{
			this.initTrackCountMethod(this);
		}

		// Token: 0x04002E6B RID: 11883
		private NoParamDelegate goMethod;

		// Token: 0x04002E6C RID: 11884
		private FindFirstCharDelegate findFirstCharMethod;

		// Token: 0x04002E6D RID: 11885
		private NoParamDelegate initTrackCountMethod;
	}
}
