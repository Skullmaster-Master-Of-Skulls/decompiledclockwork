using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000CF RID: 207
	internal class ScanFilter : PathFilter
	{
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x0002F98E File Offset: 0x0002DB8E
		// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x0002F996 File Offset: 0x0002DB96
		public string Name { get; set; }

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0002F99F File Offset: 0x0002DB9F
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken c in current)
			{
				if (this.Name == null)
				{
					yield return c;
				}
				JToken value = c;
				JContainer jcontainer = c as JContainer;
				for (;;)
				{
					value = PathFilter.GetNextScanValue(c, jcontainer, value);
					if (value == null)
					{
						break;
					}
					JProperty jproperty = value as JProperty;
					if (jproperty != null)
					{
						if (jproperty.Name == this.Name)
						{
							yield return jproperty.Value;
						}
					}
					else if (this.Name == null)
					{
						yield return value;
					}
					jcontainer = value as JContainer;
				}
				value = null;
				c = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}
	}
}
