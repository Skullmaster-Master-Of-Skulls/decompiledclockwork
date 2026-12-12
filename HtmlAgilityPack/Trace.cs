using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000021 RID: 33
	internal class Trace
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000213 RID: 531 RVA: 0x000102F6 File Offset: 0x0000E4F6
		internal static Trace Current
		{
			get
			{
				if (Trace._current == null)
				{
					Trace._current = new Trace();
				}
				return Trace._current;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0001030E File Offset: 0x0000E50E
		private void WriteLineIntern(string message, string category)
		{
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00010310 File Offset: 0x0000E510
		public static void WriteLine(string message, string category)
		{
			Trace.Current.WriteLineIntern(message, category);
		}

		// Token: 0x040000BC RID: 188
		internal static Trace _current;
	}
}
