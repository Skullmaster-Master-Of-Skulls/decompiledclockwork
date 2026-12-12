using System;

namespace Telerik.Web.UI
{
	/// <summary>
	/// For internal use only.
	/// </summary>
	/// <exclude />
	/// <excludetoc />
	// Token: 0x020007EF RID: 2031
	internal interface ISchedulerData
	{
		// Token: 0x170016D2 RID: 5842
		// (get) Token: 0x06004698 RID: 18072
		// (set) Token: 0x06004699 RID: 18073
		string DataRecurrenceParentKeyField { get; set; }

		// Token: 0x170016D3 RID: 5843
		// (get) Token: 0x0600469A RID: 18074
		// (set) Token: 0x0600469B RID: 18075
		string DataRecurrenceField { get; set; }

		// Token: 0x170016D4 RID: 5844
		// (get) Token: 0x0600469C RID: 18076
		// (set) Token: 0x0600469D RID: 18077
		string DataStartField { get; set; }

		// Token: 0x170016D5 RID: 5845
		// (get) Token: 0x0600469E RID: 18078
		// (set) Token: 0x0600469F RID: 18079
		string DataEndField { get; set; }

		// Token: 0x170016D6 RID: 5846
		// (get) Token: 0x060046A0 RID: 18080
		// (set) Token: 0x060046A1 RID: 18081
		string DataDescriptionField { get; set; }

		// Token: 0x170016D7 RID: 5847
		// (get) Token: 0x060046A2 RID: 18082
		// (set) Token: 0x060046A3 RID: 18083
		string DataSubjectField { get; set; }

		// Token: 0x170016D8 RID: 5848
		// (get) Token: 0x060046A4 RID: 18084
		// (set) Token: 0x060046A5 RID: 18085
		string DataKeyField { get; set; }
	}
}
