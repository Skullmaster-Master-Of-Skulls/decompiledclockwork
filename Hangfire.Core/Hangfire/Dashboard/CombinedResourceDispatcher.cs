using System;
using System.Reflection;
using Hangfire.Annotations;

namespace Hangfire.Dashboard
{
	// Token: 0x020000B0 RID: 176
	internal class CombinedResourceDispatcher : EmbeddedResourceDispatcher
	{
		// Token: 0x060004B0 RID: 1200 RVA: 0x0000B86C File Offset: 0x00009A6C
		public CombinedResourceDispatcher([NotNull] string contentType, [NotNull] Assembly assembly, string baseNamespace, params string[] resourceNames)
			: base(contentType, assembly, null)
		{
			this._assembly = assembly;
			this._baseNamespace = baseNamespace;
			this._resourceNames = resourceNames;
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0000B890 File Offset: 0x00009A90
		protected override void WriteResponse(DashboardResponse response)
		{
			foreach (string text in this._resourceNames)
			{
				base.WriteResource(response, this._assembly, string.Format("{0}.{1}", this._baseNamespace, text));
			}
		}

		// Token: 0x0400017B RID: 379
		private readonly Assembly _assembly;

		// Token: 0x0400017C RID: 380
		private readonly string _baseNamespace;

		// Token: 0x0400017D RID: 381
		private readonly string[] _resourceNames;
	}
}
