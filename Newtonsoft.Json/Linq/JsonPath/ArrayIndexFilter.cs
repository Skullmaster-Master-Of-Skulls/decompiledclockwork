using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C1 RID: 193
	internal class ArrayIndexFilter : PathFilter
	{
		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x0002E25D File Offset: 0x0002C45D
		// (set) Token: 0x06000B89 RID: 2953 RVA: 0x0002E265 File Offset: 0x0002C465
		public int? Index { get; set; }

		// Token: 0x06000B8A RID: 2954 RVA: 0x0002E26E File Offset: 0x0002C46E
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken t in current)
			{
				if (this.Index != null)
				{
					JToken tokenIndex = PathFilter.GetTokenIndex(t, errorWhenNoMatch, this.Index.GetValueOrDefault());
					if (tokenIndex != null)
					{
						yield return tokenIndex;
					}
				}
				else if (t is JArray || t is JConstructor)
				{
					foreach (JToken jtoken in ((IEnumerable<JToken>)t))
					{
						yield return jtoken;
					}
					IEnumerator<JToken> enumerator2 = null;
				}
				else if (errorWhenNoMatch)
				{
					throw new JsonException("Index * not valid on {0}.".FormatWith(CultureInfo.InvariantCulture, t.GetType().Name));
				}
				t = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
