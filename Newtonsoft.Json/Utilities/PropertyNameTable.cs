using System;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000059 RID: 89
	internal class PropertyNameTable
	{
		// Token: 0x0600054B RID: 1355 RVA: 0x0001714A File Offset: 0x0001534A
		public PropertyNameTable()
		{
			this._entries = new PropertyNameTable.Entry[this._mask + 1];
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00017170 File Offset: 0x00015370
		public string Get(char[] key, int start, int length)
		{
			if (length == 0)
			{
				return string.Empty;
			}
			int num = length + PropertyNameTable.HashCodeRandomizer;
			num += (num << 7) ^ (int)key[start];
			int num2 = start + length;
			for (int i = start + 1; i < num2; i++)
			{
				num += (num << 7) ^ (int)key[i];
			}
			num -= num >> 17;
			num -= num >> 11;
			num -= num >> 5;
			for (PropertyNameTable.Entry entry = this._entries[num & this._mask]; entry != null; entry = entry.Next)
			{
				if (entry.HashCode == num && PropertyNameTable.TextEquals(entry.Value, key, start, length))
				{
					return entry.Value;
				}
			}
			return null;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00017208 File Offset: 0x00015408
		public string Add(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			int length = key.Length;
			if (length == 0)
			{
				return string.Empty;
			}
			int num = length + PropertyNameTable.HashCodeRandomizer;
			for (int i = 0; i < key.Length; i++)
			{
				num += (num << 7) ^ (int)key[i];
			}
			num -= num >> 17;
			num -= num >> 11;
			num -= num >> 5;
			for (PropertyNameTable.Entry entry = this._entries[num & this._mask]; entry != null; entry = entry.Next)
			{
				if (entry.HashCode == num && entry.Value.Equals(key))
				{
					return entry.Value;
				}
			}
			return this.AddEntry(key, num);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x000172B0 File Offset: 0x000154B0
		private string AddEntry(string str, int hashCode)
		{
			int num = hashCode & this._mask;
			PropertyNameTable.Entry entry = new PropertyNameTable.Entry(str, hashCode, this._entries[num]);
			this._entries[num] = entry;
			int count = this._count;
			this._count = count + 1;
			if (count == this._mask)
			{
				this.Grow();
			}
			return entry.Value;
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00017304 File Offset: 0x00015504
		private void Grow()
		{
			PropertyNameTable.Entry[] entries = this._entries;
			int num = this._mask * 2 + 1;
			PropertyNameTable.Entry[] array = new PropertyNameTable.Entry[num + 1];
			foreach (PropertyNameTable.Entry entry in entries)
			{
				while (entry != null)
				{
					int num2 = entry.HashCode & num;
					PropertyNameTable.Entry next = entry.Next;
					entry.Next = array[num2];
					array[num2] = entry;
					entry = next;
				}
			}
			this._entries = array;
			this._mask = num;
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x0001737C File Offset: 0x0001557C
		private static bool TextEquals(string str1, char[] str2, int str2Start, int str2Length)
		{
			if (str1.Length != str2Length)
			{
				return false;
			}
			for (int i = 0; i < str1.Length; i++)
			{
				if (str1[i] != str2[str2Start + i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x040001E7 RID: 487
		private static readonly int HashCodeRandomizer = Environment.TickCount;

		// Token: 0x040001E8 RID: 488
		private int _count;

		// Token: 0x040001E9 RID: 489
		private PropertyNameTable.Entry[] _entries;

		// Token: 0x040001EA RID: 490
		private int _mask = 31;

		// Token: 0x0200017D RID: 381
		private class Entry
		{
			// Token: 0x06000EA1 RID: 3745 RVA: 0x000414D1 File Offset: 0x0003F6D1
			internal Entry(string value, int hashCode, PropertyNameTable.Entry next)
			{
				this.Value = value;
				this.HashCode = hashCode;
				this.Next = next;
			}

			// Token: 0x040006C5 RID: 1733
			internal readonly string Value;

			// Token: 0x040006C6 RID: 1734
			internal readonly int HashCode;

			// Token: 0x040006C7 RID: 1735
			internal PropertyNameTable.Entry Next;
		}
	}
}
