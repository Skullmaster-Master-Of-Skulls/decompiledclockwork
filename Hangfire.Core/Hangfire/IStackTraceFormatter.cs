using System;

namespace Hangfire
{
	// Token: 0x02000011 RID: 17
	internal interface IStackTraceFormatter<T>
	{
		// Token: 0x06000080 RID: 128
		T Text(string text);

		// Token: 0x06000081 RID: 129
		T Type(T markup);

		// Token: 0x06000082 RID: 130
		T Method(T markup);

		// Token: 0x06000083 RID: 131
		T ParameterType(T markup);

		// Token: 0x06000084 RID: 132
		T ParameterName(T markup);

		// Token: 0x06000085 RID: 133
		T File(T markup);

		// Token: 0x06000086 RID: 134
		T Line(T markup);

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000087 RID: 135
		T BeforeFrame { get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000088 RID: 136
		T AfterFrame { get; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000089 RID: 137
		T BeforeParameters { get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008A RID: 138
		T AfterParameters { get; }
	}
}
