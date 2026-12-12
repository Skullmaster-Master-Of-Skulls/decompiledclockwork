using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C2 RID: 194
	internal class ArrayMultipleIndexFilter : PathFilter
	{
		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x0002E294 File Offset: 0x0002C494
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x0002E29C File Offset: 0x0002C49C
		public List<int> Indexes { get; set; }

		// Token: 0x06000B8E RID: 2958 RVA: 0x0002E2A5 File Offset: 0x0002C4A5
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken t in current)
			{
				foreach (int num in this.Indexes)
				{
					JToken tokenIndex = PathFilter.GetTokenIndex(t, errorWhenNoMatch, num);
					if (tokenIndex != null)
					{
						yield return tokenIndex;
					}
				}
				List<int>.Enumerator enumerator2 = default(List<int>.Enumerator);
				t = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
