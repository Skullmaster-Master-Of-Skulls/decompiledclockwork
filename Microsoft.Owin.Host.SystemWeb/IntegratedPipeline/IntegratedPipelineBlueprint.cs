using System;

namespace Microsoft.Owin.Host.SystemWeb.IntegratedPipeline
{
	// Token: 0x0200001C RID: 28
	internal class IntegratedPipelineBlueprint
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x00004B9D File Offset: 0x00002D9D
		public IntegratedPipelineBlueprint(OwinAppContext appContext, IntegratedPipelineBlueprintStage firstStage, string pathBase)
		{
			this._appContext = appContext;
			this._firstStage = firstStage;
			this._pathBase = pathBase;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004BBA File Offset: 0x00002DBA
		public OwinAppContext AppContext
		{
			get
			{
				return this._appContext;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004BC2 File Offset: 0x00002DC2
		public IntegratedPipelineBlueprintStage FirstStage
		{
			get
			{
				return this._firstStage;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004BCA File Offset: 0x00002DCA
		public string PathBase
		{
			get
			{
				return this._pathBase;
			}
		}

		// Token: 0x04000051 RID: 81
		private readonly OwinAppContext _appContext;

		// Token: 0x04000052 RID: 82
		private readonly IntegratedPipelineBlueprintStage _firstStage;

		// Token: 0x04000053 RID: 83
		private readonly string _pathBase;
	}
}
