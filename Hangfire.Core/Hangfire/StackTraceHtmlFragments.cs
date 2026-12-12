using System;
using System.Net;

namespace Hangfire
{
	// Token: 0x02000010 RID: 16
	internal class StackTraceHtmlFragments : IStackTraceFormatter<string>
	{
		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00003374 File Offset: 0x00001574
		// (set) Token: 0x06000055 RID: 85 RVA: 0x0000337C File Offset: 0x0000157C
		public string BeforeType { get; set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00003388 File Offset: 0x00001588
		// (set) Token: 0x06000057 RID: 87 RVA: 0x00003390 File Offset: 0x00001590
		public string AfterType { get; set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000058 RID: 88 RVA: 0x0000339C File Offset: 0x0000159C
		// (set) Token: 0x06000059 RID: 89 RVA: 0x000033A4 File Offset: 0x000015A4
		public string BeforeMethod { get; set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000033B0 File Offset: 0x000015B0
		// (set) Token: 0x0600005B RID: 91 RVA: 0x000033B8 File Offset: 0x000015B8
		public string AfterMethod { get; set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600005C RID: 92 RVA: 0x000033C4 File Offset: 0x000015C4
		// (set) Token: 0x0600005D RID: 93 RVA: 0x000033CC File Offset: 0x000015CC
		public string BeforeParameterType { get; set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600005E RID: 94 RVA: 0x000033D8 File Offset: 0x000015D8
		// (set) Token: 0x0600005F RID: 95 RVA: 0x000033E0 File Offset: 0x000015E0
		public string AfterParameterType { get; set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000060 RID: 96 RVA: 0x000033EC File Offset: 0x000015EC
		// (set) Token: 0x06000061 RID: 97 RVA: 0x000033F4 File Offset: 0x000015F4
		public string BeforeParameterName { get; set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003400 File Offset: 0x00001600
		// (set) Token: 0x06000063 RID: 99 RVA: 0x00003408 File Offset: 0x00001608
		public string AfterParameterName { get; set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000064 RID: 100 RVA: 0x00003414 File Offset: 0x00001614
		// (set) Token: 0x06000065 RID: 101 RVA: 0x0000341C File Offset: 0x0000161C
		public string BeforeFile { get; set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00003428 File Offset: 0x00001628
		// (set) Token: 0x06000067 RID: 103 RVA: 0x00003430 File Offset: 0x00001630
		public string AfterFile { get; set; }

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000068 RID: 104 RVA: 0x0000343C File Offset: 0x0000163C
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00003444 File Offset: 0x00001644
		public string BeforeLine { get; set; }

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00003450 File Offset: 0x00001650
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00003458 File Offset: 0x00001658
		public string AfterLine { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00003464 File Offset: 0x00001664
		// (set) Token: 0x0600006D RID: 109 RVA: 0x0000346C File Offset: 0x0000166C
		public string BeforeFrame { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003478 File Offset: 0x00001678
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00003480 File Offset: 0x00001680
		public string AfterFrame { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000070 RID: 112 RVA: 0x0000348C File Offset: 0x0000168C
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00003494 File Offset: 0x00001694
		public string BeforeParameters { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000072 RID: 114 RVA: 0x000034A0 File Offset: 0x000016A0
		// (set) Token: 0x06000073 RID: 115 RVA: 0x000034A8 File Offset: 0x000016A8
		public string AfterParameters { get; set; }

		// Token: 0x06000074 RID: 116 RVA: 0x000034B4 File Offset: 0x000016B4
		string IStackTraceFormatter<string>.Text(string text)
		{
			if (!string.IsNullOrEmpty(text))
			{
				return WebUtility.HtmlEncode(text);
			}
			return string.Empty;
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000034D0 File Offset: 0x000016D0
		string IStackTraceFormatter<string>.Type(string markup)
		{
			return this.BeforeType + markup + this.AfterType;
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000034E4 File Offset: 0x000016E4
		string IStackTraceFormatter<string>.Method(string markup)
		{
			return this.BeforeMethod + markup + this.AfterMethod;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000034F8 File Offset: 0x000016F8
		string IStackTraceFormatter<string>.ParameterType(string markup)
		{
			return this.BeforeParameterType + markup + this.AfterParameterType;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x0000350C File Offset: 0x0000170C
		string IStackTraceFormatter<string>.ParameterName(string markup)
		{
			return this.BeforeParameterName + markup + this.AfterParameterName;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003520 File Offset: 0x00001720
		string IStackTraceFormatter<string>.File(string markup)
		{
			return this.BeforeFile + markup + this.AfterFile;
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003534 File Offset: 0x00001734
		string IStackTraceFormatter<string>.Line(string markup)
		{
			return this.BeforeLine + markup + this.AfterLine;
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00003548 File Offset: 0x00001748
		string IStackTraceFormatter<string>.BeforeFrame
		{
			get
			{
				return this.BeforeFrame ?? string.Empty;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600007C RID: 124 RVA: 0x0000355C File Offset: 0x0000175C
		string IStackTraceFormatter<string>.AfterFrame
		{
			get
			{
				return this.AfterFrame ?? string.Empty;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00003570 File Offset: 0x00001770
		string IStackTraceFormatter<string>.BeforeParameters
		{
			get
			{
				return this.BeforeParameters ?? string.Empty;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003584 File Offset: 0x00001784
		string IStackTraceFormatter<string>.AfterParameters
		{
			get
			{
				return this.AfterParameters ?? string.Empty;
			}
		}
	}
}
