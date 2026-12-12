using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq.JsonPath
{
	// Token: 0x020000C3 RID: 195
	internal class ArraySliceFilter : PathFilter
	{
		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0002E2CB File Offset: 0x0002C4CB
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x0002E2D3 File Offset: 0x0002C4D3
		public int? Start { get; set; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x0002E2DC File Offset: 0x0002C4DC
		// (set) Token: 0x06000B93 RID: 2963 RVA: 0x0002E2E4 File Offset: 0x0002C4E4
		public int? End { get; set; }

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x0002E2ED File Offset: 0x0002C4ED
		// (set) Token: 0x06000B95 RID: 2965 RVA: 0x0002E2F5 File Offset: 0x0002C4F5
		public int? Step { get; set; }

		// Token: 0x06000B96 RID: 2966 RVA: 0x0002E2FE File Offset: 0x0002C4FE
		public override IEnumerable<JToken> ExecuteFilter(JToken root, IEnumerable<JToken> current, bool errorWhenNoMatch)
		{
			if (this.Step == 0)
			{
				throw new JsonException("Step cannot be zero.");
			}
			foreach (JToken t in current)
			{
				JArray a = t as JArray;
				if (a != null)
				{
					int stepCount = this.Step ?? 1;
					int num = this.Start ?? ((stepCount > 0) ? 0 : (a.Count - 1));
					int stopIndex = this.End ?? ((stepCount > 0) ? a.Count : (-1));
					if (this.Start < 0)
					{
						num = a.Count + num;
					}
					if (this.End < 0)
					{
						stopIndex = a.Count + stopIndex;
					}
					num = Math.Max(num, (stepCount > 0) ? 0 : int.MinValue);
					num = Math.Min(num, (stepCount > 0) ? a.Count : (a.Count - 1));
					stopIndex = Math.Max(stopIndex, -1);
					stopIndex = Math.Min(stopIndex, a.Count);
					bool positiveStep = stepCount > 0;
					if (this.IsValid(num, stopIndex, positiveStep))
					{
						int i = num;
						while (this.IsValid(i, stopIndex, positiveStep))
						{
							yield return a[i];
							i += stepCount;
						}
					}
					else if (errorWhenNoMatch)
					{
						throw new JsonException("Array slice of {0} to {1} returned no results.".FormatWith(CultureInfo.InvariantCulture, (this.Start != null) ? this.Start.GetValueOrDefault().ToString(CultureInfo.InvariantCulture) : "*", (this.End != null) ? this.End.GetValueOrDefault().ToString(CultureInfo.InvariantCulture) : "*"));
					}
				}
				else if (errorWhenNoMatch)
				{
					throw new JsonException("Array slice is not valid on {0}.".FormatWith(CultureInfo.InvariantCulture, t.GetType().Name));
				}
				a = null;
				t = null;
			}
			IEnumerator<JToken> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06000B97 RID: 2967 RVA: 0x0002E31C File Offset: 0x0002C51C
		private bool IsValid(int index, int stopIndex, bool positiveStep)
		{
			if (positiveStep)
			{
				return index < stopIndex;
			}
			return index > stopIndex;
		}
	}
}
