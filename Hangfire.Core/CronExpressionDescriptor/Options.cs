using System;
using System.Globalization;
using System.Threading;

namespace CronExpressionDescriptor
{
	// Token: 0x02000136 RID: 310
	internal class Options
	{
		// Token: 0x06000811 RID: 2065 RVA: 0x0001BBEC File Offset: 0x00019DEC
		public Options()
		{
			this.ThrowExceptionOnParseError = true;
			this.CasingType = CasingTypeEnum.Sentence;
			this.Verbose = false;
			this.DayOfWeekStartIndexZero = true;
			this.Use24HourTimeFormat = false;
			CultureInfo currentUICulture = Thread.CurrentThread.CurrentUICulture;
			if (currentUICulture.Equals(new CultureInfo("ru-RU")) || currentUICulture.Equals(new CultureInfo("uk-UA")) || currentUICulture.Equals(new CultureInfo("de-DE")) || currentUICulture.Equals(new CultureInfo("it-IT")) || currentUICulture.Equals(new CultureInfo("tr-TR")) || currentUICulture.Equals(new CultureInfo("pl-PL")) || currentUICulture.Equals(new CultureInfo("ro-RO")))
			{
				this.Use24HourTimeFormat = true;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000812 RID: 2066 RVA: 0x0001BCE4 File Offset: 0x00019EE4
		// (set) Token: 0x06000813 RID: 2067 RVA: 0x0001BD04 File Offset: 0x00019F04
		public bool ThrowExceptionOnParseError { get; set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000814 RID: 2068 RVA: 0x0001BD10 File Offset: 0x00019F10
		// (set) Token: 0x06000815 RID: 2069 RVA: 0x0001BD30 File Offset: 0x00019F30
		public CasingTypeEnum CasingType { get; set; }

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x0001BD3C File Offset: 0x00019F3C
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x0001BD5C File Offset: 0x00019F5C
		public bool Verbose { get; set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0001BD68 File Offset: 0x00019F68
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x0001BD88 File Offset: 0x00019F88
		public bool DayOfWeekStartIndexZero { get; set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0001BD94 File Offset: 0x00019F94
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x0001BDB4 File Offset: 0x00019FB4
		public bool Use24HourTimeFormat { get; set; }
	}
}
