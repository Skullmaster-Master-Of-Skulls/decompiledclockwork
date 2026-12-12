using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Microsoft.Owin.Host.SystemWeb.CallEnvironment
{
	// Token: 0x02000007 RID: 7
	internal class TraceTextWriter : TextWriter
	{
		// Token: 0x0600002D RID: 45 RVA: 0x0000336A File Offset: 0x0000156A
		public TraceTextWriter()
			: base(CultureInfo.InvariantCulture)
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00003377 File Offset: 0x00001577
		public override Encoding Encoding
		{
			get
			{
				return Encoding.Default;
			}
		}

		// Token: 0x0600002F RID: 47
		[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
		private static extern void OutputDebugString(string message);

		// Token: 0x06000030 RID: 48 RVA: 0x0000337E File Offset: 0x0000157E
		public override void Write(char value)
		{
			this.Write(value.ToString());
		}

		// Token: 0x06000031 RID: 49 RVA: 0x0000338D File Offset: 0x0000158D
		public override void Write(char[] buffer, int index, int count)
		{
			this.Write(new string(buffer, index, count));
		}

		// Token: 0x06000032 RID: 50 RVA: 0x0000339D File Offset: 0x0000159D
		public override void WriteLine(string value)
		{
			this.Write(value + Environment.NewLine);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x000033B0 File Offset: 0x000015B0
		public override void Write(string value)
		{
			if (Debugger.IsLogging())
			{
				Debugger.Log(0, null, value);
				return;
			}
			TraceTextWriter.OutputDebugString(value ?? string.Empty);
		}

		// Token: 0x04000012 RID: 18
		internal static TraceTextWriter Instance = new TraceTextWriter();
	}
}
