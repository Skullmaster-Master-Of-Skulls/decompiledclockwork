using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CC RID: 204
	internal class QueryFilter : PathFilter
	{
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x0002F900 File Offset: 0x0002DB00
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x0002F908 File Offset: 0x0002DB08
		public QueryExpression Expression { get; set; }

		// Token: 0x06000BCD RID: 3021 RVA: 0x0002F911 File Offset: 0x0002DB11
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken jtoken in current)
			{
				foreach (JToken jtoken2 in ((IEnumerable<JToken>)jtoken))
				{
					if (this.Expression.IsMatch(root, jtoken2))
					{
						yield return jtoken2;
					}
				}
				IEnumerator<JToken> enumerator2 = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
