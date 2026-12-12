using System;
using System.Diagnostics;

namespace HtmlAgilityPack
{
	// Token: 0x02000009 RID: 9
	internal class HtmlConsoleListener : TraceListener
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00002B48 File Offset: 0x00000D48
		public override void Write(string Message)
		{
			this.Write(Message, "");
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002B56 File Offset: 0x00000D56
		public override void Write(string Message, string Category)
		{
			Console.Write("T:" + Category + ": " + Message);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002B6E File Offset: 0x00000D6E
		public override void WriteLine(string Message)
		{
			this.Write(Message + "\n");
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002B81 File Offset: 0x00000D81
		public override void WriteLine(string Message, string Category)
		{
			this.Write(Message + "\n", Category);
		}
	}
}
