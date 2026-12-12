using System;
using System.Collections;

namespace System.Web.Configuration
{
	// Token: 0x02000771 RID: 1905
	internal class WebBaseEventKeyComparer : IEqualityComparer
	{
		// Token: 0x06005BB5 RID: 23477 RVA: 0x0013D7D0 File Offset: 0x0013B9D0
		public bool Equals(object x, object y)
		{
			CustomWebEventKey customWebEventKey = (CustomWebEventKey)x;
			CustomWebEventKey customWebEventKey2 = (CustomWebEventKey)y;
			return customWebEventKey._eventCode == customWebEventKey2._eventCode && customWebEventKey._type.Equals(customWebEventKey2._type);
		}

		// Token: 0x06005BB6 RID: 23478 RVA: 0x0013D80F File Offset: 0x0013BA0F
		public int GetHashCode(object obj)
		{
			return ((CustomWebEventKey)obj)._eventCode ^ ((CustomWebEventKey)obj)._type.GetHashCode();
		}

		// Token: 0x06005BB7 RID: 23479 RVA: 0x0013D830 File Offset: 0x0013BA30
		public int Compare(object x, object y)
		{
			CustomWebEventKey customWebEventKey = (CustomWebEventKey)x;
			CustomWebEventKey customWebEventKey2 = (CustomWebEventKey)y;
			int eventCode = customWebEventKey._eventCode;
			int eventCode2 = customWebEventKey2._eventCode;
			if (eventCode == eventCode2)
			{
				Type type = customWebEventKey._type;
				Type type2 = customWebEventKey2._type;
				if (type.Equals(type2))
				{
					return 0;
				}
				return Comparer.Default.Compare(type.ToString(), type2.ToString());
			}
			else
			{
				if (eventCode > eventCode2)
				{
					return 1;
				}
				return -1;
			}
		}
	}
}
