using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.Serialization.Formatters;

namespace System.Runtime.Remoting.MetadataServices
{
	// Token: 0x0200007A RID: 122
	internal static class Util
	{
		// Token: 0x06000396 RID: 918 RVA: 0x000119D9 File Offset: 0x000109D9
		[Conditional("_LOGGING")]
		internal static void Log(string message)
		{
		}

		// Token: 0x06000397 RID: 919 RVA: 0x000119DC File Offset: 0x000109DC
		[Conditional("_LOGGING")]
		internal static void LogInput(ref TextReader input)
		{
			if (InternalRM.SoapCheckEnabled())
			{
				string text = input.ReadToEnd();
				input = new StringReader(text);
			}
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00011A00 File Offset: 0x00010A00
		[Conditional("_LOGGING")]
		internal static void LogString(string strbuffer)
		{
		}

		// Token: 0x040002D1 RID: 721
		internal static StreamWriter writer;
	}
}
