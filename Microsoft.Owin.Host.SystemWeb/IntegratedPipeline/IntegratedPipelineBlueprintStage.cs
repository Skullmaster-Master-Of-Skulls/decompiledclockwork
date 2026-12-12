using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline
{
	// Token: 0x0200001D RID: 29
	internal class IntegratedPipelineBlueprintStage
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00004BD2 File Offset: 0x00002DD2
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00004BDA File Offset: 0x00002DDA
		public string Name { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00004BE3 File Offset: 0x00002DE3
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00004BEB File Offset: 0x00002DEB
		public IntegratedPipelineBlueprintStage NextStage { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004BF4 File Offset: 0x00002DF4
		// (set) Token: 0x060000BD RID: 189 RVA: 0x00004BFC File Offset: 0x00002DFC
		public Func<IDictionary<string, object>, Task> EntryPoint { get; set; }
	}
}
