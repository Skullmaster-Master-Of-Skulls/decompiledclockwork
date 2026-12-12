using System;

namespace System.Web.UI
{
	// Token: 0x020002FA RID: 762
	internal class WebHandlerParser : SimpleWebHandlerParser
	{
		// Token: 0x06002344 RID: 9028 RVA: 0x00072E45 File Offset: 0x00071045
		internal WebHandlerParser(string virtualPath)
			: base(null, virtualPath, null)
		{
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06002345 RID: 9029 RVA: 0x00072E50 File Offset: 0x00071050
		protected override string DefaultDirectiveName
		{
			get
			{
				return "webhandler";
			}
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x00072E57 File Offset: 0x00071057
		internal override void ValidateBaseType(Type t)
		{
			Util.CheckAssignableType(typeof(IHttpHandler), t);
		}
	}
}
