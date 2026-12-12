using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C4 RID: 196
	internal class FieldFilter : PathFilter
	{
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x0002E332 File Offset: 0x0002C532
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x0002E33A File Offset: 0x0002C53A
		public string Name { get; set; }

		// Token: 0x06000B9B RID: 2971 RVA: 0x0002E343 File Offset: 0x0002C543
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken t in current)
			{
				JObject o = t as JObject;
				if (o != null)
				{
					if (this.Name != null)
					{
						JToken jtoken = o[this.Name];
						if (jtoken != null)
						{
							yield return jtoken;
						}
						else if (errorWhenNoMatch)
						{
							throw new JsonException("Property '{0}' does not exist on JObject.".FormatWith(CultureInfo.InvariantCulture, this.Name));
						}
					}
					else
					{
						foreach (KeyValuePair<string, JToken> keyValuePair in o)
						{
							yield return keyValuePair.Value;
						}
						IEnumerator<KeyValuePair<string, JToken>> enumerator2 = null;
					}
				}
				else if (errorWhenNoMatch)
				{
					throw new JsonException("Property '{0}' not valid on {1}.".FormatWith(CultureInfo.InvariantCulture, this.Name ?? "*", t.GetType().Name));
				}
				o = null;
				t = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
