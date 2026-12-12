using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CE RID: 206
	internal class RootFilter : PathFilter
	{
		// Token: 0x06000BD3 RID: 3027 RVA: 0x0002F96E File Offset: 0x0002DB6E
		private RootFilter()
		{
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0002F976 File Offset: 0x0002DB76
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			return new JToken[] { root };
		}

		// Token: 0x040003B0 RID: 944
		public static readonly RootFilter Instance = new RootFilter();
	}
}
