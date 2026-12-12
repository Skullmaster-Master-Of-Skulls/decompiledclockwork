using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C5 RID: 197
	internal class FieldMultipleFilter : PathFilter
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x0002E369 File Offset: 0x0002C569
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x0002E371 File Offset: 0x0002C571
		public List<string> Names { get; set; }

		// Token: 0x06000B9F RID: 2975 RVA: 0x0002E37A File Offset: 0x0002C57A
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken t in current)
			{
				JObject o = t as JObject;
				if (o != null)
				{
					foreach (string name in this.Names)
					{
						JToken jtoken = o[name];
						if (jtoken != null)
						{
							yield return jtoken;
						}
						if (errorWhenNoMatch)
						{
							throw new JsonException("Property '{0}' does not exist on JObject.".FormatWith(CultureInfo.InvariantCulture, name));
						}
						name = null;
					}
					List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
				}
				else if (errorWhenNoMatch)
				{
					throw new JsonException("Properties {0} not valid on {1}.".FormatWith(CultureInfo.InvariantCulture, string.Join(", ", this.Names.Select<string, string>((string n) => "'" + n + "'")), t.GetType().Name));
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
