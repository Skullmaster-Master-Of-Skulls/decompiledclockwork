using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CD RID: 205
	internal class QueryScanFilter : PathFilter
	{
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0002F937 File Offset: 0x0002DB37
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x0002F93F File Offset: 0x0002DB3F
		public QueryExpression Expression { get; set; }

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0002F948 File Offset: 0x0002DB48
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken t in current)
			{
				JContainer jcontainer;
				if ((jcontainer = t as JContainer) != null)
				{
					foreach (JToken jtoken in jcontainer.DescendantsAndSelf())
					{
						if (this.Expression.IsMatch(root, jtoken))
						{
							yield return jtoken;
						}
					}
					IEnumerator<JToken> enumerator2 = null;
				}
				else if (this.Expression.IsMatch(root, t))
				{
					yield return t;
				}
				t = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
