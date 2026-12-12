using System;
using System.Diagnostics;
using Spire.CompoundFile.Doc;

namespace Spire.Doc.Fields.Shape
{
	// Token: 0x0200001A RID: 26
	[DebuggerStepThrough]
	public class SortedIntegerList
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00005C60 File Offset: 0x00004C60
		public SortedIntegerList()
		{
			this.ᜁ = new int[16];
			this.ᜂ = new object[16];
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00005C90 File Offset: 0x00004C90
		public SortedIntegerList(int initialCapacity)
		{
			int num = 15;
			base..ctor();
			if (initialCapacity < 0)
			{
				throw new ArgumentOutOfRangeException(ClipboardData.b("ᱴ\u1976ၸ\u0f7aᑼṾ\ued80삂\ue484\uf786\ue888\ue88a\ue48cﮎ\ue890", num));
			}
			this.ᜁ = new int[initialCapacity];
			this.ᜂ = new object[initialCapacity];
		}

		// Token: 0x0600000E RID: 14 RVA: 0x00005CE0 File Offset: 0x00004CE0
		public static int BinarySearch(int[] array, int index, int length, int value)
		{
			switch (0)
			{
			default:
			{
				int num;
				int num5;
				for (;;)
				{
					for (;;)
					{
						num = index;
						int num2 = index + length - 1;
						int num3 = 4;
						for (;;)
						{
							switch (num3)
							{
							case 0:
							{
								int num4;
								if (num4 == value)
								{
									num3 = 1;
									continue;
								}
								num3 = 8;
								continue;
							}
							case 1:
								return num5;
							case 2:
								goto IL_00D4;
							case 3:
							{
								if (num > num2)
								{
									num3 = 6;
									continue;
								}
								num5 = num + num2 >> 1;
								int num4 = array[num5];
								num3 = 0;
								continue;
							}
							case 4:
								goto IL_00D4;
							case 5:
								goto IL_00D4;
							case 6:
								goto IL_00F0;
							case 7:
								num = num5 + 1;
								num3 = 2;
								continue;
							case 8:
							{
								int num4;
								if (num4 < value)
								{
									num3 = 7;
									continue;
								}
								num2 = num5 - 1;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (true)
									{
									}
									if (false)
									{
									}
									num3 = 5;
									continue;
								}
								break;
							}
							}
							break;
							IL_00D4:
							num3 = 3;
						}
					}
				}
				return num5;
				IL_00F0:
				return ~num;
			}
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00005DF8 File Offset: 0x00004DF8
		public void Add(int key, object value)
		{
			int num = 1;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (true)
				{
				}
				if (false)
				{
				}
				int num2 = SortedIntegerList.BinarySearch(this.ᜁ, 0, this.ᜃ, key);
				if (num2 < 0)
				{
					this.ᜀ(~num2, key, value);
					return;
				}
				break;
			}
			}
			throw new ArgumentException(ClipboardData.b("\u0366ᱨ᭪ŬٮተቲŴቶ", num));
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000010 RID: 16 RVA: 0x00005E74 File Offset: 0x00004E74
		// (set) Token: 0x06000011 RID: 17 RVA: 0x00005EB8 File Offset: 0x00004EB8
		public int Capacity
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ.Length;
			}
			set
			{
				int num = 8;
				int num2 = 8;
				int[] array;
				object[] array2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 5;
						continue;
					case 1:
						goto IL_008C;
					case 2:
						if (this.ᜃ > 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_013B;
					case 3:
						goto IL_0118;
					case 4:
						Array.Copy(this.ᜁ, 0, array, 0, this.ᜃ);
						Array.Copy(this.ᜂ, 0, array2, 0, this.ᜃ);
						num2 = 1;
						continue;
					case 5:
						if (value < this.ᜃ)
						{
							num2 = 9;
							continue;
						}
						if (true)
						{
						}
						num2 = 7;
						continue;
					case 6:
						array = new int[value];
						array2 = new object[value];
						num2 = 2;
						continue;
					case 7:
						if (value > 0)
						{
							num2 = 6;
							continue;
						}
						this.ᜁ = new int[16];
						this.ᜂ = new object[16];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 9:
						goto IL_0139;
					}
					if (value == this.ᜁ.Length)
					{
						return;
					}
					num2 = 0;
				}
				IL_008C:
				goto IL_013B;
				IL_0118:
				return;
				IL_0139:
				throw new ArgumentOutOfRangeException(ClipboardData.b("ᡭᅯṱų፵", num));
				IL_013B:
				this.ᜁ = array;
				this.ᜂ = array2;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000012 RID: 18 RVA: 0x00006044 File Offset: 0x00005044
		public int Count
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜃ;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00006088 File Offset: 0x00005088
		public void Clear()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜃ = 0;
			this.ᜁ = new int[16];
			this.ᜂ = new object[16];
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000060E4 File Offset: 0x000050E4
		protected SortedIntegerList CreateEmptyCopy()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			SortedIntegerList sortedIntegerList = (SortedIntegerList)base.MemberwiseClone();
			sortedIntegerList.ᜃ = 0;
			sortedIntegerList.ᜁ = new int[this.ᜁ.Length];
			sortedIntegerList.ᜂ = new object[this.ᜂ.Length];
			return sortedIntegerList;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000615C File Offset: 0x0000515C
		public bool Contains(int key)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.IndexOfKey(key) >= 0;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000061A4 File Offset: 0x000051A4
		public bool ContainsKey(int key)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.IndexOfKey(key) >= 0;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x000061EC File Offset: 0x000051EC
		public bool ContainsValue(object value)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.IndexOfValue(value) >= 0;
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00006234 File Offset: 0x00005234
		private void ᜀ(int A_0)
		{
			int num = 6;
			int num2;
			for (;;)
			{
				int num3;
				switch (num)
				{
				case 0:
					goto IL_00B3;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B3;
					default:
						if (false)
						{
						}
						if (num2 < A_0)
						{
							num = 4;
							continue;
						}
						goto IL_00B7;
					}
					break;
				case 2:
					num = 5;
					continue;
				case 3:
					goto IL_0070;
				case 4:
					num2 = A_0;
					num = 3;
					continue;
				case 5:
					num3 = this.ᜁ.Length * 2;
					goto IL_0072;
				case 6:
					if (true)
					{
					}
					break;
				}
				if (this.ᜁ.Length != 0)
				{
					num = 2;
					continue;
				}
				num = 0;
				continue;
				IL_0072:
				num2 = num3;
				num = 1;
				continue;
				IL_00B3:
				num3 = 16;
				goto IL_0072;
			}
			IL_0070:
			IL_00B7:
			this.Capacity = num2;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00006300 File Offset: 0x00005300
		public object GetByIndex(int index)
		{
			int num = 15;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (index >= this.ᜃ)
					{
						num2 = 3;
						continue;
					}
					goto IL_0094;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 3:
					goto IL_0092;
				}
				IL_0029:
				if (index >= 0)
				{
					if (true)
					{
					}
					num2 = 1;
					continue;
				}
				break;
				goto IL_0029;
			}
			IL_005B:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ᱴ\u1976ᵸṺռ", num));
			IL_0092:
			goto IL_005B;
			IL_0094:
			return this.ᜂ[index];
		}

		// Token: 0x0600001A RID: 26 RVA: 0x000063AC File Offset: 0x000053AC
		public int GetKey(int index)
		{
			int num = 4;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0092;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					if (index >= this.ᜃ)
					{
						num2 = 1;
						continue;
					}
					goto IL_0094;
				}
				IL_0029:
				if (true)
				{
				}
				if (index >= 0)
				{
					num2 = 2;
					continue;
				}
				break;
				goto IL_0029;
			}
			IL_005B:
			throw new ArgumentOutOfRangeException(ClipboardData.b("\u0369ɫ੭ᕯ\u0a71", num));
			IL_0092:
			goto IL_005B;
			IL_0094:
			return this.ᜁ[index];
		}

		// Token: 0x17000006 RID: 6
		public object this[int key]
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (true)
					{
					}
					if (false)
					{
					}
					int num = this.IndexOfKey(key);
					if (num >= 0)
					{
						return this.ᜂ[num];
					}
					break;
				}
				}
				return null;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					num = sprὊ.ᜀ(this.ᜁ, 0, this.ᜃ, key);
					if (num < 0)
					{
						this.ᜀ(~num, key, value);
						return;
					}
					break;
				}
				this.ᜂ[num] = value;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00006518 File Offset: 0x00005518
		public int IndexOfKey(int key)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				int num = sprὊ.ᜀ(this.ᜁ, 0, this.ᜃ, key);
				if (num >= 0)
				{
					return num;
				}
				break;
			}
			}
			return -1;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00006570 File Offset: 0x00005570
		public int IndexOfValue(object value)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return Array.IndexOf<object>(this.ᜂ, value, 0, this.ᜃ);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000065C0 File Offset: 0x000055C0
		private void ᜀ(int A_0, int A_1, object A_2)
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_009E;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0038;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						Array.Copy(this.ᜁ, A_0, this.ᜁ, A_0 + 1, this.ᜃ - A_0);
						Array.Copy(this.ᜂ, A_0, this.ᜂ, A_0 + 1, this.ᜃ - A_0);
						num = 3;
						continue;
					}
					break;
				case 2:
					if (A_0 < this.ᜃ)
					{
						num = 1;
						continue;
					}
					goto IL_00F9;
				case 3:
					goto IL_009C;
				case 5:
					this.ᜀ(this.ᜃ + 1);
					num = 0;
					continue;
				}
				goto IL_0028;
				IL_0038:
				num = 5;
				continue;
				IL_0028:
				if (this.ᜃ == this.ᜁ.Length)
				{
					goto IL_0038;
				}
				IL_009E:
				num = 2;
			}
			IL_009C:
			IL_00F9:
			this.ᜁ[A_0] = A_1;
			this.ᜂ[A_0] = A_2;
			this.ᜃ++;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000066E8 File Offset: 0x000056E8
		public void RemoveAt(int index)
		{
			int num = 9;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C8;
				case 1:
					goto IL_010F;
				case 2:
					num2 = 6;
					continue;
				case 4:
					Array.Copy(this.ᜁ, index + 1, this.ᜁ, index, this.ᜃ - index);
					Array.Copy(this.ᜂ, index + 1, this.ᜂ, index, this.ᜃ - index);
					num2 = 1;
					continue;
				case 5:
					if (index < this.ᜃ)
					{
						num2 = 4;
						continue;
					}
					goto IL_0111;
				case 6:
					if (index < this.ᜃ)
					{
						this.ᜃ--;
						num2 = 5;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				if (index < 0)
				{
					break;
				}
				num2 = 2;
			}
			IL_0079:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ٮὰ\u1772\u1074\u0f76", num));
			IL_00C8:
			goto IL_0079;
			IL_010F:
			IL_0111:
			if (true)
			{
			}
			this.ᜁ[this.ᜃ] = 0;
			this.ᜂ[this.ᜃ] = null;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000682C File Offset: 0x0000582C
		public void Remove(int key)
		{
			for (;;)
			{
				IL_0000:
				for (;;)
				{
					IL_0042:
					int num = this.IndexOfKey(key);
					int num2 = 1;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							switch (num2)
							{
							case 0:
								this.RemoveAt(num);
								num2 = 2;
								continue;
							case 1:
								if (num >= 0)
								{
									num2 = 0;
									continue;
								}
								return;
							case 2:
								return;
							}
							goto IL_0042;
						}
					}
				}
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000068AC File Offset: 0x000058AC
		public void SetByIndex(int index, object value)
		{
			int num = 7;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0092;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 3:
					if (index >= this.ᜃ)
					{
						num2 = 0;
						continue;
					}
					goto IL_0094;
				}
				IL_0029:
				if (index >= 0)
				{
					num2 = 1;
					continue;
				}
				break;
				goto IL_0029;
			}
			IL_0053:
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(ClipboardData.b("ѬŮᕰᙲ൴", num));
			IL_0092:
			goto IL_0053;
			IL_0094:
			this.ᜂ[index] = value;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00006958 File Offset: 0x00005958
		public void TrimToSize()
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.Capacity = this.ᜃ;
		}

		// Token: 0x040000C6 RID: 198
		private const int ᜀ = 16;

		// Token: 0x040000C7 RID: 199
		private float[] \u2593\u00AE\u00A2\u0082;

		// Token: 0x040000C8 RID: 200
		private string \u2593\u00A0\u00AD\u00A4;

		// Token: 0x040000C9 RID: 201
		private int[] ᜁ;

		// Token: 0x040000CA RID: 202
		private int \u25D9\u0080\u0095\u0085;

		// Token: 0x040000CB RID: 203
		private string \u25D9\u00A5\u0099\u008B;

		// Token: 0x040000CC RID: 204
		private float[] \u25D8\u00A6\u008B\u0090;

		// Token: 0x040000CD RID: 205
		private object[] ᜂ;

		// Token: 0x040000CE RID: 206
		private long \u25D8\u0084\u0096ª;

		// Token: 0x040000CF RID: 207
		private int ᜃ;
	}
}
