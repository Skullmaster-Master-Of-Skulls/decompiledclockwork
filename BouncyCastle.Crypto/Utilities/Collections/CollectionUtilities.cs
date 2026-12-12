using System;
using System.Collections;
using System.Text;

namespace Org.BouncyCastle.Utilities.Collections
{
	// Token: 0x02000616 RID: 1558
	public abstract class CollectionUtilities
	{
		// Token: 0x06003112 RID: 12562 RVA: 0x0010AFC8 File Offset: 0x00109FC8
		public static void AddRange(IList to, IEnumerable range)
		{
			foreach (object obj in range)
			{
				to.Add(obj);
			}
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x0010B024 File Offset: 0x0010A024
		public static bool CheckElementsAreOfType(IEnumerable e, Type t)
		{
			foreach (object obj in e)
			{
				if (!t.IsInstanceOfType(obj))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x0010B088 File Offset: 0x0010A088
		public static IDictionary ReadOnly(IDictionary d)
		{
			return new UnmodifiableDictionaryProxy(d);
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x0010B09C File Offset: 0x0010A09C
		public static IList ReadOnly(IList l)
		{
			return new UnmodifiableListProxy(l);
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x0010B0B0 File Offset: 0x0010A0B0
		public static ISet ReadOnly(ISet s)
		{
			return new UnmodifiableSetProxy(s);
		}

		// Token: 0x06003117 RID: 12567 RVA: 0x0010B0C4 File Offset: 0x0010A0C4
		public static string ToString(IEnumerable c)
		{
			StringBuilder stringBuilder = new StringBuilder("[");
			IEnumerator enumerator = c.GetEnumerator();
			if (enumerator.MoveNext())
			{
				stringBuilder.Append(enumerator.Current.ToString());
				while (enumerator.MoveNext())
				{
					stringBuilder.Append(", ");
					stringBuilder.Append(enumerator.Current.ToString());
				}
			}
			stringBuilder.Append(']');
			return stringBuilder.ToString();
		}
	}
}
