using System;
using System.Web.Compilation;

namespace System.Web.UI
{
	// Token: 0x020002F7 RID: 759
	internal class SimpleHandlerFactory : IHttpHandlerFactory2, IHttpHandlerFactory
	{
		// Token: 0x0600231B RID: 8987 RVA: 0x000030B5 File Offset: 0x000012B5
		internal SimpleHandlerFactory()
		{
		}

		// Token: 0x0600231C RID: 8988 RVA: 0x000724D4 File Offset: 0x000706D4
		public virtual IHttpHandler GetHandler(HttpContext context, string requestType, string virtualPath, string path)
		{
			return ((IHttpHandlerFactory2)this).GetHandler(context, requestType, VirtualPath.CreateNonRelative(virtualPath), path);
		}

		// Token: 0x0600231D RID: 8989 RVA: 0x000724E8 File Offset: 0x000706E8
		IHttpHandler IHttpHandlerFactory2.GetHandler(HttpContext context, string requestType, VirtualPath virtualPath, string physicalPath)
		{
			BuildResultCompiledType buildResultCompiledType = (BuildResultCompiledType)BuildManager.GetVPathBuildResult(context, virtualPath);
			Util.CheckAssignableType(typeof(IHttpHandler), buildResultCompiledType.ResultType);
			return (IHttpHandler)buildResultCompiledType.CreateInstance();
		}

		// Token: 0x0600231E RID: 8990 RVA: 0x00006164 File Offset: 0x00004364
		public virtual void ReleaseHandler(IHttpHandler handler)
		{
		}
	}
}
