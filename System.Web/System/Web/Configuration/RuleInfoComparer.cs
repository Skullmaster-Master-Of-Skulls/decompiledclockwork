using System;
using System.Collections;

namespace System.Web.Configuration
{
	// Token: 0x02000749 RID: 1865
	internal class RuleInfoComparer : IComparer
	{
		// Token: 0x060059C3 RID: 22979 RVA: 0x00139608 File Offset: 0x00137808
		public int Compare(object x, object y)
		{
			Type realType = ((HealthMonitoringSectionHelper.RuleInfo)x)._eventMappingSettings.RealType;
			Type realType2 = ((HealthMonitoringSectionHelper.RuleInfo)y)._eventMappingSettings.RealType;
			int num;
			if (realType.Equals(realType2))
			{
				num = 0;
			}
			else if (realType.IsSubclassOf(realType2))
			{
				num = 1;
			}
			else
			{
				if (!realType2.IsSubclassOf(realType))
				{
					return string.Compare(realType.ToString(), realType2.ToString(), StringComparison.Ordinal);
				}
				num = -1;
			}
			return num;
		}
	}
}
