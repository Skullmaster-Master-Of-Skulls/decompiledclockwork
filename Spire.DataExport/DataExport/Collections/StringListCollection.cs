using System;
using System.Collections;
using System.Text;
using System.Windows.Forms;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.ResourceMgr;

namespace Spire.DataExport.Collections
{
	/// <summary>
	///
	/// </summary>
	// Token: 0x02000207 RID: 519
	public class StringListCollection : CollectionBase, ICloneable
	{
		// Token: 0x06000F8B RID: 3979 RVA: 0x000A68F4 File Offset: 0x000A58F4
		public object Clone()
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				StringListCollection stringListCollection = new StringListCollection();
				stringListCollection.Duplicates = this.Duplicates;
				stringListCollection.Sorted = this.Sorted;
				IEnumerator enumerator = base.GetEnumerator();
				try
				{
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							string text = (string)enumerator.Current;
							stringListCollection.Add(text);
							num = 1;
							continue;
						}
						case 3:
							goto IL_00B3;
						}
						IL_008E:
						num = 2;
						continue;
						goto IL_008E;
					}
					IL_00B3:;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00F7;
							case 1:
								disposable.Dispose();
								num = 0;
								continue;
							case 2:
								if (disposable != null)
								{
									num = 1;
									continue;
								}
								goto IL_0115;
							}
							break;
						}
					}
					IL_00F7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						break;
					}
					IL_0115:;
				}
				return stringListCollection;
			}
			}
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x000A6A28 File Offset: 0x000A5A28
		public int Add(object Item)
		{
			int num = 15;
			Duplicates duplicates;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0073:
				duplicates = this.ᜁ;
				num2 = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_004D;
			}
			int num3;
			for (;;)
			{
				IL_0027:
				switch (num2)
				{
				case 0:
					goto IL_00B5;
				case 1:
					switch (duplicates)
					{
					case Duplicates.Ignore:
						return num3;
					case Duplicates.Accept:
						goto IL_0117;
					case Duplicates.Error:
						goto IL_00B7;
					default:
						num2 = 2;
						continue;
					}
					break;
				case 2:
					num2 = 5;
					continue;
				case 3:
					num3 = base.InnerList.Count;
					num2 = 0;
					continue;
				case 4:
					if (this.Find((string)Item, ref num3))
					{
						num2 = 6;
						continue;
					}
					goto IL_0117;
				case 5:
					goto IL_0115;
				case 6:
					goto IL_0105;
				case 7:
					if (!this.ᜀ)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					num2 = 4;
					continue;
				}
				goto IL_004D;
			}
			return num3;
			IL_00B5:
			goto IL_0117;
			IL_00B7:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊ\u094c㩎⅐㽒㱔㑖㡘⽚㡜\u0c5eᕠᅢ\u0c64०\u0e68", num)));
			IL_0105:
			goto IL_0073;
			IL_0115:
			IL_0117:
			base.InnerList.Insert(num3, Item);
			return num3;
			IL_004D:
			num3 = 0;
			num2 = 7;
			goto IL_0027;
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x000A6B5C File Offset: 0x000A5B5C
		public void AddRange(object[] Items)
		{
			int num = 0;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 1:
					goto IL_0068;
				case 2:
					return;
				case 3:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003F;
					default:
						goto IL_009E;
					}
					break;
				case 4:
					if (num2 >= Items.Length)
					{
						num = 3;
						continue;
					}
					goto IL_003F;
				case 5:
					goto IL_0068;
				}
				if (Items == null)
				{
					num = 2;
					continue;
				}
				num2 = 0;
				num = 1;
				continue;
				IL_003F:
				object obj = Items[num2];
				this.Add(obj);
				num2++;
				num = 5;
				continue;
				IL_0068:
				num = 4;
			}
			return;
			IL_009E:
			if (false)
			{
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x000A6C10 File Offset: 0x000A5C10
		public void Insert(int Index, object Item)
		{
			int num = 7;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜀ)
					{
						num2 = 1;
						continue;
					}
					goto IL_00F7;
				case 1:
					goto IL_0076;
				case 2:
					goto IL_00D7;
				case 3:
					num2 = 4;
					continue;
				case 4:
					if (Index > base.InnerList.Count)
					{
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				}
				if (Index < 0)
				{
					goto IL_0078;
				}
				num2 = 3;
			}
			IL_0076:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("樢䬤儦䠨䜪䐬䬮縰䌲倴䔶堸伺吼倾⽀᱂ᙄ⡆㭈㽊⡌⭎ᵐ㩒♔⍖", num)));
			IL_0078:
			throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("樢䬤儦䠨䜪䐬䬮縰䌲倴䔶堸伺吼倾⽀᱂\u0c44⥆ⵈ⹊㕌N\u2450❒ᩔㅖ᭘㑚⡜ㅞՠ\u1062", num)), Index));
			IL_00D7:
			goto IL_0078;
			IL_00F7:
			base.InnerList.Insert(Index, Item);
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x000A6D24 File Offset: 0x000A5D24
		public void Delete(int Index)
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
			base.InnerList.RemoveAt(Index);
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x000A6D6C File Offset: 0x000A5D6C
		public bool Find(string Str, ref int Index)
		{
			int num;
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
				num = base.InnerList.BinarySearch(Str, new StringListCollection.ᜀ(SortOrder.Ascending));
				if (num >= 0)
				{
					Index = num;
					return true;
				}
				break;
			}
			Index = ~num;
			return false;
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x000A6DCC File Offset: 0x000A5DCC
		public int IndexOf(string Str)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						IL_004C:
						num = base.InnerList.IndexOf(Str);
						num2 = 4;
						continue;
					case 1:
						num = -1;
						num2 = 5;
						continue;
					case 2:
						if (!this.ᜀ)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						num2 = 3;
						continue;
					case 3:
						if (!this.Find(Str, ref num))
						{
							num2 = 1;
							continue;
						}
						goto IL_008E;
					case 4:
						goto IL_008E;
					case 5:
						goto IL_008E;
					}
					break;
					IL_008E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_004C;
					default:
						goto IL_00A4;
					}
				}
			}
			IL_00A4:
			if (false)
			{
			}
			return num;
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x000A6E84 File Offset: 0x000A5E84
		public int IndexOfName(string Name)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006F;
					case 1:
						goto IL_0065;
					case 2:
						if (num >= base.InnerList.Count)
						{
							num2 = 4;
							continue;
						}
						num2 = 3;
						continue;
					case 3:
						if (string.Compare(Name, this.GetName(num)) == 0)
						{
							num2 = 1;
							continue;
						}
						num++;
						goto IL_003A;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003A;
						default:
							goto IL_00A8;
						}
						break;
					case 5:
						goto IL_006F;
					}
					break;
					IL_003A:
					num2 = 0;
					continue;
					IL_006F:
					num2 = 2;
				}
			}
			IL_0065:
			if (true)
			{
			}
			return num;
			IL_00A8:
			if (false)
			{
			}
			return -1;
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x000A6F40 File Offset: 0x000A5F40
		public int IndexOfValue(string Value)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return num;
					case 1:
						if (true)
						{
						}
						goto IL_006F;
					case 2:
						goto IL_006F;
					case 3:
						if (num >= base.InnerList.Count)
						{
							num2 = 4;
							continue;
						}
						num2 = 5;
						continue;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0042;
						default:
							goto IL_00A8;
						}
						break;
					case 5:
						if (string.Compare(Value, this.GetValueByIndex(num)) == 0)
						{
							num2 = 0;
							continue;
						}
						num++;
						goto IL_0042;
					}
					break;
					IL_0042:
					num2 = 2;
					continue;
					IL_006F:
					num2 = 3;
				}
			}
			return num;
			IL_00A8:
			if (false)
			{
			}
			return -1;
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x000A6FFC File Offset: 0x000A5FFC
		public string GetName(int Index)
		{
			int num = 14;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0055:
				if (Index < 0)
				{
					goto IL_00F9;
				}
				num2 = 6;
				break;
			default:
				if (false)
				{
				}
				num2 = 7;
				break;
			}
			string[] array;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					string text;
					if (text.IndexOf('=') > 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0122;
				}
				case 1:
				{
					if (true)
					{
					}
					if (Index >= base.InnerList.Count)
					{
						num2 = 5;
						continue;
					}
					string text = this[Index];
					num2 = 0;
					continue;
				}
				case 2:
				{
					string text;
					array = text.Split(new char[] { '=' });
					num2 = 4;
					continue;
				}
				case 3:
					goto IL_0093;
				case 4:
					if (array.Length == 2)
					{
						num2 = 3;
						continue;
					}
					goto IL_0122;
				case 5:
					goto IL_00F3;
				case 6:
					num2 = 1;
					continue;
				}
				break;
			}
			goto IL_0055;
			IL_0093:
			return array[0];
			IL_00F3:
			goto IL_00F9;
			IL_0122:
			return string.Empty;
			IL_00F9:
			throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("挩䈫堭儯帱崳刵眷䨹夻䰽ℿ㙁ⵃ⥅♇ᕉՋ⁍㑏㝑ⱓᥕⵗ⹙\u135b㡝≟ൡᅣࡥ౧ᥩ", num)), Index));
		}

		// Token: 0x06000F95 RID: 3989 RVA: 0x000A7130 File Offset: 0x000A6130
		public void SetName(int Index, string Name)
		{
			for (;;)
			{
				IL_001C:
				int num;
				string name;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0082:
					num = 0;
					break;
				default:
					if (false)
					{
					}
					name = this.GetName(Index);
					num = 1;
					break;
				}
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						return;
					case 1:
						if (name.Length > 0)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						goto IL_0059;
					}
					goto IL_001C;
				}
				IL_0059:
				string text = Name + '=' + this.GetValueByIndex(Index);
				this[Index] = text;
				goto IL_0082;
			}
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x000A71CC File Offset: 0x000A61CC
		public string GetValueByIndex(int Index)
		{
			int num = 2;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0055:
				if (Index < 0)
				{
					goto IL_00FC;
				}
				num2 = 5;
				break;
			default:
				if (false)
				{
				}
				num2 = 0;
				break;
			}
			string[] array;
			for (;;)
			{
				switch (num2)
				{
				case 1:
				{
					string text;
					array = text.Split(new char[] { '=' });
					num2 = 4;
					continue;
				}
				case 2:
					goto IL_00F6;
				case 3:
				{
					string text;
					if (text.IndexOf('=') > 0)
					{
						num2 = 1;
						continue;
					}
					return text;
				}
				case 4:
				{
					if (array.Length == 2)
					{
						num2 = 7;
						continue;
					}
					string text;
					return text;
				}
				case 5:
					if (true)
					{
					}
					num2 = 6;
					continue;
				case 6:
				{
					if (Index >= base.InnerList.Count)
					{
						num2 = 2;
						continue;
					}
					string text = this[Index];
					num2 = 3;
					continue;
				}
				case 7:
					goto IL_009B;
				}
				break;
			}
			goto IL_0055;
			IL_009B:
			return array[1];
			IL_00F6:
			IL_00FC:
			throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("圝丟吡䔣䨥䄧丩挫席唯䀱唳䈵儷唹刻愽\u093fⱁ⁃⍅ぇՉ㥋㩍\u1f4f㑑ᙓ㥕ⵗ㑙㡛ⵝ", num)), Index));
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x000A7300 File Offset: 0x000A6300
		public void SetValueByIndex(int Index, string Value)
		{
			string text;
			for (;;)
			{
				text = this[Index];
				string valueByIndex = this.GetValueByIndex(Index);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004D;
						default:
							goto IL_006B;
						}
						break;
					case 1:
						if (true)
						{
						}
						if (string.Compare(text, valueByIndex) != 0)
						{
							num = 2;
							continue;
						}
						text = Value;
						goto IL_004D;
					case 2:
						text = this.GetName(Index) + '=' + Value;
						num = 3;
						continue;
					case 3:
						goto IL_0093;
					}
					break;
					IL_004D:
					num = 0;
				}
			}
			IL_006B:
			if (false)
			{
			}
			IL_0093:
			this[Index] = text;
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x000A73B4 File Offset: 0x000A63B4
		public string GetValue(string Name)
		{
			int num;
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
				num = this.IndexOfName(Name);
				if (num <= -1)
				{
					return string.Empty;
				}
				break;
			}
			return this.GetValueByIndex(num);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x000A740C File Offset: 0x000A640C
		public void SetValue(string Name, string Value)
		{
			for (;;)
			{
				IL_0014:
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0077:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num2 = this.IndexOfName(Name);
					if (true)
					{
					}
					num = 1;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0054;
					case 1:
						if (num2 > -1)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						return;
					}
					goto IL_0014;
				}
				IL_0054:
				string text = Name + '=' + Value;
				this[num2] = text;
				goto IL_0077;
			}
		}

		// Token: 0x06000F9A RID: 3994 RVA: 0x000A749C File Offset: 0x000A649C
		public void Sort(SortOrder SortOrder)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.InnerList.Sort(new StringListCollection.ᜀ(SortOrder));
		}

		// Token: 0x06000F9B RID: 3995 RVA: 0x000A74E8 File Offset: 0x000A64E8
		public string[] GetStrings()
		{
			string[] array;
			for (;;)
			{
				array = new string[base.Count];
				int num = 0;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0030;
					case 1:
						if (num < base.Count)
						{
							if (true)
							{
							}
							array[num] = this[num];
							num++;
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0030;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						return array;
					case 3:
						goto IL_0030;
					}
					break;
					IL_0030:
					num2 = 1;
				}
			}
			return array;
		}

		// Token: 0x06000F9C RID: 3996 RVA: 0x000A758C File Offset: 0x000A658C
		public void SetStrings(string[] Strings)
		{
			for (;;)
			{
				base.Clear();
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num < Strings.Length)
						{
							string text = Strings[num];
							this.Add(text);
							num++;
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002C;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 1:
						goto IL_002C;
					case 2:
						return;
					case 3:
						goto IL_002C;
					}
					break;
					IL_002C:
					if (true)
					{
					}
					num2 = 0;
				}
			}
		}

		// Token: 0x06000F9D RID: 3997 RVA: 0x000A7628 File Offset: 0x000A6628
		public void SetStrings(string[] Strings, bool Sorted)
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
			this.Sorted = Sorted;
			this.SetStrings(Strings);
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x000A7674 File Offset: 0x000A6674
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x000A76B8 File Offset: 0x000A66B8
		public bool Sorted
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
			set
			{
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value)
						{
							num = 4;
							continue;
						}
						goto IL_003B;
					case 1:
						num = 0;
						continue;
					case 2:
						return;
					case 4:
						if (true)
						{
						}
						this.Sort(SortOrder.Ascending);
						num = 5;
						continue;
					case 5:
						goto IL_003B;
					}
					if (value != this.ᜀ)
					{
						num = 1;
						continue;
					}
					break;
					IL_003B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						this.ᜀ = value;
						num = 2;
						break;
					}
				}
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x000A776C File Offset: 0x000A676C
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x000A77B0 File Offset: 0x000A67B0
		public Duplicates Duplicates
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
				return this.ᜁ;
			}
			set
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Use this indexer to access the string object by Index
		/// </summary>
		// Token: 0x17000217 RID: 535
		public string this[int Index]
		{
			get
			{
				int num = 15;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0035;
					case 1:
						if (Index < base.InnerList.Count)
						{
							goto IL_00B1;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0035;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 2:
						goto IL_00AF;
					}
					if (Index >= 0)
					{
						num2 = 0;
						continue;
					}
					break;
					IL_0035:
					num2 = 1;
				}
				IL_0037:
				throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("截䌬央倰弲尴匶瘸䬺堼䴾\u2040㝂ⱄ⡆❈ᑊьⅎ㕐㙒ⵔᡖⱘ⽚ቜ㥞⍠\u0c62\u1064०൨ᡪ", num)), Index));
				IL_00AF:
				goto IL_0037;
				IL_00B1:
				return (string)base.InnerList[Index];
			}
			set
			{
				int num = 6;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A7;
					case 1:
						goto IL_0035;
					case 3:
						if (Index < base.InnerList.Count)
						{
							goto IL_00A9;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0035;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					}
					if (Index >= 0)
					{
						num2 = 1;
						continue;
					}
					break;
					IL_0035:
					num2 = 3;
				}
				IL_0037:
				throw new ArgumentOutOfRangeException(string.Format(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("次䨣倥䤧䘩䔫䨭缯䈱儳䐵夷丹唻儽⸿ᵁ\u0d43⡅ⱇ⽉㑋ō╏♑᭓さ\u1a57㕙⥛そџᅡ", num)), Index));
				IL_00A7:
				goto IL_0037;
				IL_00A9:
				if (true)
				{
				}
				base.InnerList[Index] = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x000A7990 File Offset: 0x000A6990
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x000A7A7C File Offset: 0x000A6A7C
		public string Text
		{
			get
			{
				int num = 11;
				switch (0)
				{
				default:
				{
					StringBuilder stringBuilder;
					for (;;)
					{
						string[] strings = this.GetStrings();
						stringBuilder = new StringBuilder(strings.Length);
						string[] array = strings;
						int num2 = 0;
						int num3 = 3;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0060;
								default:
									goto IL_007F;
								}
								break;
							case 1:
								goto IL_0050;
							case 2:
							{
								if (num2 >= array.Length)
								{
									goto IL_0060;
								}
								string text = array[num2];
								stringBuilder.AppendFormat(HyperlinksCollectionEditor.b("尦\u1928嘪嘬Ḯ䰰", num), text, HyperlinksCollectionEditor.b("⨦⌨", num));
								num2++;
								if (true)
								{
								}
								num3 = 1;
								continue;
							}
							case 3:
								goto IL_0050;
							}
							break;
							IL_0050:
							num3 = 2;
							continue;
							IL_0060:
							num3 = 0;
						}
					}
					IL_007F:
					if (false)
					{
					}
					return stringBuilder.ToString();
				}
				}
			}
			set
			{
				int num = 8;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				string text = value.TrimEnd(new char[] { '\r', '\n' });
				StringBuilder stringBuilder = new StringBuilder(text);
				stringBuilder.Replace(HyperlinksCollectionEditor.b("⤣Ⱕ", num), HyperlinksCollectionEditor.b("␣", num));
				string text2 = stringBuilder.ToString();
				char[] array = new char[1];
				string[] array2 = text2.Split(array);
				this.SetStrings(array2);
			}
		}

		// Token: 0x04000B81 RID: 2945
		private bool ᜀ;

		// Token: 0x04000B82 RID: 2946
		private Duplicates ᜁ;

		// Token: 0x02000208 RID: 520
		private class ᜀ : IComparer
		{
			// Token: 0x06000FA6 RID: 4006 RVA: 0x000A7B20 File Offset: 0x000A6B20
			public ᜀ(SortOrder A_0)
			{
				this.ᜀ = A_0;
			}

			// Token: 0x06000FA7 RID: 4007 RVA: 0x000A7B3C File Offset: 0x000A6B3C
			int IComparer.ᜁ(object A_0, object A_1)
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0079;
					case 2:
						return 0;
					case 3:
						if (this.ᜀ != SortOrder.Ascending)
						{
							num = 0;
							continue;
						}
						goto IL_0087;
					}
					if (this.ᜀ != SortOrder.None)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
					}
					if (true)
					{
					}
					num = 2;
				}
				return 0;
				IL_0079:
				return -this.ᜀ(A_0, A_1);
				IL_0087:
				return this.ᜀ(A_0, A_1);
			}

			// Token: 0x06000FA8 RID: 4008 RVA: 0x000A7BD8 File Offset: 0x000A6BD8
			private int ᜀ(object A_0, object A_1)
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
				return string.Compare((string)A_0, (string)A_1);
			}

			// Token: 0x04000B83 RID: 2947
			private SortOrder ᜀ;
		}
	}
}
