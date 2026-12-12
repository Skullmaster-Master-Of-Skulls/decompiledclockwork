using System;
using System.Collections.Generic;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000D0 RID: 208
	internal class ScanMultipleFilter : PathFilter
	{
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x0002F9BE File Offset: 0x0002DBBE
		// (set) Token: 0x06000BDB RID: 3035 RVA: 0x0002F9C6 File Offset: 0x0002DBC6
		public List<string> Names { get; set; }

		// Token: 0x06000BDC RID: 3036 RVA: 0x0002F9CF File Offset: 0x0002DBCF
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			foreach (JToken c in current)
			{
				JToken value = c;
				JContainer jcontainer = c as JContainer;
				for (;;)
				{
					value = PathFilter.GetNextScanValue(c, jcontainer, value);
					if (value == null)
					{
						break;
					}
					JProperty e = value as JProperty;
					if (e != null)
					{
						foreach (string text in this.Names)
						{
							if (e.Name == text)
							{
								yield return e.Value;
							}
						}
						List<string>.Enumerator enumerator2 = default(List<string>.Enumerator);
					}
					jcontainer = value as JContainer;
					e = null;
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
