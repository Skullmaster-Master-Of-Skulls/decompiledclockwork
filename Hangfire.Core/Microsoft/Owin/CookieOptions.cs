using System;

namespace Microsoft.Owin
{
	// Token: 0x0200016B RID: 363
	internal class CookieOptions
	{
		// Token: 0x06000A27 RID: 2599 RVA: 0x00020A3C File Offset: 0x0001EC3C
		public CookieOptions()
		{
			this.Path = "/";
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x00020A50 File Offset: 0x0001EC50
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x00020A58 File Offset: 0x0001EC58
		public string Domain { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x00020A64 File Offset: 0x0001EC64
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x00020A6C File Offset: 0x0001EC6C
		public string Path { get; set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x00020A78 File Offset: 0x0001EC78
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x00020A80 File Offset: 0x0001EC80
		public DateTime? Expires { get; set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00020A8C File Offset: 0x0001EC8C
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x00020A94 File Offset: 0x0001EC94
		public bool Secure { get; set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x00020AA0 File Offset: 0x0001ECA0
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x00020AA8 File Offset: 0x0001ECA8
		public bool HttpOnly { get; set; }
	}
}
