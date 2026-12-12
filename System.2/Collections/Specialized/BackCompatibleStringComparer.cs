using System;
using System.Runtime.CompilerServices;

namespace System.Collections.Specialized
{
	// Token: 0x020003B8 RID: 952
	internal class BackCompatibleStringComparer : IEqualityComparer
	{
		// Token: 0x060023D4 RID: 9172 RVA: 0x000A88B9 File Offset: 0x000A6AB9
		internal BackCompatibleStringComparer()
		{
		}

		// Token: 0x060023D5 RID: 9173 RVA: 0x000A88C4 File Offset: 0x000A6AC4
		public unsafe static int GetHashCode(string obj)
		{
			char* ptr = obj;
			if (ptr != null)
			{
				ptr += RuntimeHelpers.OffsetToStringData / 2;
			}
			int num = 5381;
			char* ptr2 = ptr;
			int num2;
			while ((num2 = (int)(*ptr2)) != 0)
			{
				num = ((num << 5) + num) ^ num2;
				ptr2++;
			}
			return num;
		}

		// Token: 0x060023D6 RID: 9174 RVA: 0x000A8902 File Offset: 0x000A6B02
		bool IEqualityComparer.Equals(object a, object b)
		{
			return object.Equals(a, b);
		}

		// Token: 0x060023D7 RID: 9175 RVA: 0x000A890C File Offset: 0x000A6B0C
		public virtual int GetHashCode(object o)
		{
			string text = o as string;
			if (text == null)
			{
				return o.GetHashCode();
			}
			return BackCompatibleStringComparer.GetHashCode(text);
		}

		// Token: 0x04001FDB RID: 8155
		internal static IEqualityComparer Default = new BackCompatibleStringComparer();
	}
}
