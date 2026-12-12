using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Spire.CompoundFile.Doc;

namespace Spire.Doc.Collections
{
	/// <summary>
	///
	/// </summary>
	/// <typeparam name="TKey"></typeparam>
	/// <typeparam name="TValue"></typeparam>
	// Token: 0x02000536 RID: 1334
	public class TypedSortedListEx<TKey, TValue> : IDictionary<TKey, TValue>, IDictionary where TKey : IComparable
	{
		/// <summary>
		/// Capacity of internal buffers.
		/// </summary>
		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600459A RID: 17818 RVA: 0x00409E94 File Offset: 0x00408E94
		// (set) Token: 0x0600459B RID: 17819 RVA: 0x00409ED8 File Offset: 0x00408ED8
		public virtual int Capacity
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
				return this.ᜁ.Length;
			}
			set
			{
				int num = 14;
				int num2 = 2;
				TKey[] array;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 6;
						continue;
					case 1:
						if (true)
						{
						}
						array = new TKey[value];
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0122;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 3:
						goto IL_00FF;
					case 4:
						if (this.ᜃ > 0)
						{
							num2 = 9;
							continue;
						}
						goto IL_0122;
					case 5:
						goto IL_0120;
					case 6:
						if (value < this.ᜃ)
						{
							num2 = 5;
							continue;
						}
						num2 = 8;
						continue;
					case 7:
						goto IL_0078;
					case 8:
						if (value > 0)
						{
							num2 = 1;
							continue;
						}
						this.ᜁ = new TKey[16];
						num2 = 3;
						continue;
					case 9:
						Array.Copy(this.ᜁ, 0, array, 0, this.ᜃ);
						num2 = 7;
						continue;
					}
					if (value == this.ᜁ.Length)
					{
						return;
					}
					num2 = 0;
				}
				IL_0078:
				goto IL_0122;
				IL_00FF:
				return;
				IL_0120:
				throw new ArgumentOutOfRangeException(ClipboardData.b("ɳ\u1775ᑷ\u0f79\u197b", num));
				IL_0122:
				this.ᜁ = array;
			}
		}

		/// <summary>
		/// FontSize of the collection. Read-only.
		/// </summary>
		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600459C RID: 17820 RVA: 0x0040A030 File Offset: 0x00409030
		public virtual int Count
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// List of keys. Read-only.
		/// </summary>
		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600459D RID: 17821 RVA: 0x0040A074 File Offset: 0x00409074
		public virtual IList<TKey> Keys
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
				return this.GetKeyList();
			}
		}

		/// <summary>
		/// List of values. Read-only.
		/// </summary>
		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600459E RID: 17822 RVA: 0x0040A0B8 File Offset: 0x004090B8
		public virtual IList<TValue> Values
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
				return this.GetValueList();
			}
		}

		/// <summary>
		/// Returns True if list is readonly, False otherwise. Read-only.
		/// </summary>
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600459F RID: 17823 RVA: 0x0040A0FC File Offset: 0x004090FC
		public virtual bool IsReadOnly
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
				return false;
			}
		}

		/// <summary>
		/// Returns True if collection has fixed size, False otherwise.
		/// </summary>
		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x060045A0 RID: 17824 RVA: 0x0040A138 File Offset: 0x00409138
		public virtual bool IsFixedSize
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
				return false;
			}
		}

		/// <summary>
		/// Returns True if the collection is synchronized, False otherwise.
		/// </summary>
		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x060045A1 RID: 17825 RVA: 0x0040A174 File Offset: 0x00409174
		public virtual bool IsSynchronized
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
				return false;
			}
		}

		/// <summary>
		/// Returns the object that can be used to synchronize access to the collection.
		/// Read-only.
		/// </summary>
		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x060045A2 RID: 17826 RVA: 0x0040A1B0 File Offset: 0x004091B0
		public virtual object SyncRoot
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
				return this;
			}
		}

		/// <summary>
		/// Gets or sets the value associated with the specified key.
		/// </summary>
		// Token: 0x17000547 RID: 1351
		public virtual TValue this[TKey key]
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
				TValue tvalue;
				this.ᜂ.TryGetValue(key, out tvalue);
				return tvalue;
			}
			set
			{
				int num = 15;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜂ[key] = value;
						num2 = 2;
						continue;
					case 1:
						goto IL_0049;
					case 2:
						goto IL_0060;
					case 3:
						goto IL_00CF;
					case 4:
						if (true)
						{
						}
						break;
					case 5:
						if (this.ᜂ.ContainsKey(key))
						{
							num2 = 0;
							continue;
						}
						this.Add(key, value);
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					if (key == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 5;
					}
				}
				IL_0049:
				throw new ArgumentNullException(ClipboardData.b("Ṵቶx", num));
				IL_0060:
				IL_00CF:
				this.ᜄ++;
			}
		}

		/// <summary>
		/// Default constructor.
		/// </summary>
		// Token: 0x060045A5 RID: 17829 RVA: 0x0040A324 File Offset: 0x00409324
		public TypedSortedListEx()
		{
			this.ᜁ = new TKey[16];
			this.ᜂ = new Dictionary<TKey, TValue>(16);
			this.ᜅ = Comparer<TKey>.Default;
		}

		/// <summary>
		/// Creates an empty list with the specified initial capacity.
		/// </summary>
		/// <param name="initialCapacity">Initial capacity.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// When initialCapacity is less than zero.
		/// </exception>
		// Token: 0x060045A6 RID: 17830 RVA: 0x0040A35C File Offset: 0x0040935C
		public TypedSortedListEx(int initialCapacity)
		{
			int num = 11;
			base..ctor();
			if (initialCapacity < 0)
			{
				throw new ArgumentOutOfRangeException(ClipboardData.b("ᡰᵲᱴͶၸ\u1a7aᅼ㱾\ue080\uf382\ue484\ue486\ue088ﾊ\uf48c", num));
			}
			this.ᜁ = new TKey[initialCapacity];
			this.ᜂ = new Dictionary<TKey, TValue>(initialCapacity);
			this.ᜅ = Comparer<TKey>.Default;
		}

		/// <summary>
		/// Creates an empty SortedList with the default initial capacity
		/// and specified comparer.
		/// </summary>
		/// <param name="comparer">
		/// The IComparer is used to determine whether two keys are equal.
		/// </param>
		// Token: 0x060045A7 RID: 17831 RVA: 0x0040A3B8 File Offset: 0x004093B8
		public TypedSortedListEx(IComparer<TKey> comparer)
			: this()
		{
			if (comparer != null)
			{
				this.ᜅ = comparer;
			}
		}

		/// <summary>
		/// Creates an empty SortedList with the specified initial capacity
		/// and specified comparer.
		/// </summary>
		/// <param name="comparer">Initial capacity.</param>
		/// <param name="capacity">
		/// The IComparer is used to determine whether two keys are equal.
		/// </param>
		// Token: 0x060045A8 RID: 17832 RVA: 0x0040A3DC File Offset: 0x004093DC
		public TypedSortedListEx(IComparer<TKey> comparer, int capacity)
			: this(comparer)
		{
			this.Capacity = capacity;
		}

		/// <summary>
		/// Copies the elements from the specified dictionary to a new list
		/// with the same initial capacity as the number of elements copied.
		/// </summary>
		/// <param name="d">The IDictionary to copy.</param>
		// Token: 0x060045A9 RID: 17833 RVA: 0x0040A3F8 File Offset: 0x004093F8
		public TypedSortedListEx(IDictionary<TKey, TValue> d)
			: this(d, null)
		{
		}

		/// <summary>
		/// Copies the elements from the specified dictionary to a new list with the same
		/// initial capacity as the number of elements copied and with the specified comparer.
		/// </summary>
		/// <param name="d">The IDictionary to copy.</param>
		/// <param name="comparer">
		/// The IComparer to use to determine whether two keys are equal.
		/// </param>
		/// <exception cref="T:System.ArgumentNullException">
		/// When argument d is null.
		/// </exception>
		// Token: 0x060045AA RID: 17834 RVA: 0x0040A410 File Offset: 0x00409410
		public TypedSortedListEx(IDictionary<TKey, TValue> d, IComparer<TKey> comparer)
		{
			int num = 8;
			this..ctor(comparer, (d != null) ? d.Count : 0);
			if (d == null)
			{
				throw new ArgumentNullException(ClipboardData.b("੭", num));
			}
			d.Keys.CopyTo(this.ᜁ, 0);
			this.ᜂ = new Dictionary<TKey, TValue>(d);
			Array.Sort<TKey>(this.ᜁ, comparer);
			this.ᜃ = d.Count;
		}

		/// <summary>
		/// Returns a synchronized (thread-safe) wrapper for the SortedList.
		/// </summary>
		/// <param name="list">The SortedList to synchronize.</param>
		/// <returns>A synchronized (thread-safe) wrapper for the SortedList.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// When list is null.
		/// </exception>
		// Token: 0x060045AB RID: 17835 RVA: 0x0040A48C File Offset: 0x0040948C
		public static TypedSortedListEx<TKey, TValue> Synchronized(TypedSortedListEx<TKey, TValue> list)
		{
			int num = 6;
			if (list == null)
			{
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
					throw new ArgumentNullException(ClipboardData.b("kݭ\u036fٱ", num));
				}
			}
			throw new NotImplementedException();
		}

		/// <summary>
		/// Adds an element with the provided key and value to the list.
		/// </summary>
		/// <param name="key">The Object to use as the key of the element to add.</param>
		/// <param name="value">The Object to use as the value of the element to add.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// When key is null.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		/// When list already contains specified key.
		/// </exception>
		// Token: 0x060045AC RID: 17836 RVA: 0x0040A4F0 File Offset: 0x004094F0
		public virtual void Add(TKey key, TValue value)
		{
			int num = 9;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0075;
				case 2:
					goto IL_0041;
				case 3:
					if (!this.ᜂ.ContainsKey(key))
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_00A1;
						}
					}
					num2 = 0;
					continue;
				}
				if (true)
				{
				}
				if (key == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0041:
			throw new ArgumentNullException(ClipboardData.b("Ѯᑰੲ", num));
			IL_0075:
			throw new ArgumentException(ClipboardData.b("⭮ѰͲᥴṶ\u1a78\u1a7aॼ\u1a7e\ue580", num));
			IL_00A1:
			if (false)
			{
			}
			int num3 = Array.BinarySearch<TKey>(this.ᜁ, 0, this.ᜃ, key, this.ᜅ);
			this.ᜀ(~num3, key, value);
		}

		/// <summary>
		/// Removes all elements from the collection.
		/// </summary>
		// Token: 0x060045AD RID: 17837 RVA: 0x0040A5D4 File Offset: 0x004095D4
		public virtual void Clear()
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
			this.ᜄ++;
			this.ᜃ = 0;
			this.ᜁ = new TKey[16];
			this.ᜂ = new Dictionary<TKey, TValue>(16);
		}

		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <returns>Copy of the current instance.</returns>
		// Token: 0x060045AE RID: 17838 RVA: 0x0040A640 File Offset: 0x00409640
		public virtual object Clone()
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
			TypedSortedListEx<TKey, TValue> typedSortedListEx = new TypedSortedListEx<TKey, TValue>(this.ᜃ);
			Array.Copy(this.ᜁ, 0, typedSortedListEx.ᜁ, 0, this.ᜃ);
			typedSortedListEx.ᜂ = new Dictionary<TKey, TValue>(this.ᜂ);
			typedSortedListEx.ᜃ = this.ᜃ;
			typedSortedListEx.ᜄ = this.ᜄ;
			typedSortedListEx.ᜅ = this.ᜅ;
			return typedSortedListEx;
		}

		/// <summary>
		/// Clone current instance.
		/// </summary>
		/// <returns>Returns clone of current object.</returns>
		// Token: 0x060045AF RID: 17839 RVA: 0x0040A6D8 File Offset: 0x004096D8
		public TypedSortedListEx<TKey, TValue> CloneAll()
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				TypedSortedListEx<TKey, TValue> typedSortedListEx;
				for (;;)
				{
					int count = this.Count;
					typedSortedListEx = (TypedSortedListEx<TKey, TValue>)base.MemberwiseClone();
					typedSortedListEx.ᜁ = new TKey[count];
					typedSortedListEx.ᜂ = new Dictionary<TKey, TValue>(count);
					typedSortedListEx.ᜆ = null;
					typedSortedListEx.ᜇ = null;
					typedSortedListEx.ᜃ = 0;
					int num = 0;
					int num2 = 4;
					for (;;)
					{
						TKey key;
						TValue tvalue;
						switch (num2)
						{
						case 0:
						{
							IDocCloneable docCloneable;
							if (docCloneable != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0092;
						}
						case 1:
							if (num < count)
							{
								key = this.GetKey(num);
								tvalue = this.ᜂ[key];
								IDocCloneable docCloneable = tvalue as IDocCloneable;
								num2 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0090;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 2:
							return typedSortedListEx;
						case 3:
							goto IL_010B;
						case 4:
							goto IL_0090;
						case 5:
						{
							IDocCloneable docCloneable;
							tvalue = (TValue)((object)docCloneable.Clone());
							num2 = 6;
							continue;
						}
						case 6:
							goto IL_0092;
						}
						break;
						IL_0092:
						typedSortedListEx.Add(key, tvalue);
						num++;
						num2 = 3;
						continue;
						IL_010B:
						num2 = 1;
						continue;
						IL_0090:
						goto IL_010B;
					}
				}
				return typedSortedListEx;
			}
			}
		}

		/// <summary>
		/// Determines whether the list contains an element with the specified key.
		/// </summary>
		/// <param name="key">Key of the element to search.</param>
		/// <returns>True if list contains specified key.</returns>
		// Token: 0x060045B0 RID: 17840 RVA: 0x0040A82C File Offset: 0x0040982C
		public virtual bool Contains(TKey key)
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
			return this.ᜂ.ContainsKey(key);
		}

		/// <summary>
		/// Determines whether the list contains an element with the specified key.
		/// </summary>
		/// <param name="key">Key of the element to search.</param>
		/// <returns>True if list contains specified key.</returns>
		// Token: 0x060045B1 RID: 17841 RVA: 0x0040A874 File Offset: 0x00409874
		public virtual bool ContainsKey(TKey key)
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
			return this.ᜂ.ContainsKey(key);
		}

		/// <summary>
		/// Determines whether the list contains the specified value.
		/// </summary>
		/// <param name="value">Value of the element to search.</param>
		/// <returns>True if list contains specified value.</returns>
		// Token: 0x060045B2 RID: 17842 RVA: 0x0040A8BC File Offset: 0x004098BC
		public virtual bool ContainsValue(TValue value)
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
			return this.ᜂ.ContainsValue(value);
		}

		/// <summary>
		/// Copies all the elements of the SortedListEx to the specified one-dimensional Array
		/// starting at the specified destination Array index.
		/// </summary>
		/// <param name="array">The one-dimensional Array that is the destination of the
		/// elements copied from the current list.</param>
		/// <param name="arrayIndex">The index in array at which copying begins.</param>
		/// <exception cref="T:System.ArgumentNullException">
		/// If specified array is null.
		/// </exception>
		/// <exception cref="T:System.ArgumentException">
		/// If rank of the array is not 1 or there are not enough elements.
		/// </exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// If specified arrayIndex is less than zero.
		/// </exception>
		// Token: 0x060045B3 RID: 17843 RVA: 0x0040A904 File Offset: 0x00409904
		public virtual void CopyTo(Array array, int arrayIndex)
		{
			int num = 8;
			int num2 = 10;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (array.Rank != 1)
					{
						num2 = 4;
						continue;
					}
					num2 = 3;
					continue;
				case 1:
					goto IL_0149;
				case 2:
					goto IL_009D;
				case 3:
					goto IL_0175;
				case 4:
					goto IL_00E0;
				case 5:
					return;
				case 6:
					goto IL_0149;
				case 7:
				{
					if (array.Length - arrayIndex < this.Count)
					{
						num2 = 2;
						continue;
					}
					int num3 = 0;
					num2 = 1;
					continue;
				}
				case 8:
				{
					int num3;
					if (num3 >= this.Count)
					{
						num2 = 5;
						continue;
					}
					KeyValuePair<TKey, TValue> keyValuePair = new KeyValuePair<TKey, TValue>(this.ᜁ[num3], this.ᜂ[this.ᜁ[num3]]);
					array.SetValue(keyValuePair, num3 + arrayIndex);
					num3++;
					num2 = 6;
					continue;
				}
				case 9:
					goto IL_0187;
				case 11:
					goto IL_005C;
				}
				if (array == null)
				{
					if (true)
					{
					}
					num2 = 11;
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
				IL_0175:
				if (arrayIndex < 0)
				{
					num2 = 9;
					continue;
				}
				num2 = 7;
				continue;
				IL_0149:
				num2 = 8;
			}
			IL_005C:
			throw new ArgumentNullException(ClipboardData.b("\u0f6dɯqᕳ\u0f75", num));
			IL_009D:
			throw new ArgumentException();
			IL_00E0:
			throw new ArgumentException(ClipboardData.b("\u0f6dɯqᕳ\u0f75", num));
			IL_0187:
			throw new ArgumentOutOfRangeException(ClipboardData.b("\u0f6dɯqᕳ\u0f75ㅷᑹ\u187b᭽\uf87f", num));
		}

		/// <summary>
		/// Gets the value at the specified index of the SortedListEx.
		/// </summary>
		/// <param name="index">The zero-based index of the value to get.</param>
		/// <returns>The value at the specified index of the SortedListEx.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// When index is less than zero or greater than size of the list.
		/// </exception>
		// Token: 0x060045B4 RID: 17844 RVA: 0x0040AAC4 File Offset: 0x00409AC4
		public virtual TValue GetByIndex(int index)
		{
			int num = 17;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0076;
				case 2:
					if (index >= this.ᜃ)
					{
						if (true)
						{
						}
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002D;
					default:
						goto IL_008E;
					}
					break;
				case 3:
					num2 = 2;
					continue;
				}
				goto IL_0029;
				IL_002D:
				num2 = 3;
				continue;
				IL_0029:
				if (index >= 0)
				{
					goto IL_002D;
				}
				break;
			}
			IL_0037:
			throw new ArgumentOutOfRangeException(ClipboardData.b("Ṷ\u1778ὺ\u187cݾ", num));
			IL_0076:
			goto IL_0037;
			IL_008E:
			if (false)
			{
			}
			return this.ᜂ[this.ᜁ[index]];
		}

		/// <summary>
		/// Gets the key at the specified index of the SortedListEx.
		/// </summary>
		/// <param name="index">The zero-based index of the key to get.</param>
		/// <returns>The key at the specified index of the SortedListEx.</returns>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// When index is less than zero or greater than size of the list.
		/// </exception>
		// Token: 0x060045B5 RID: 17845 RVA: 0x0040AB7C File Offset: 0x00409B7C
		public virtual TKey GetKey(int index)
		{
			int num = 18;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (index >= this.ᜃ)
					{
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002D;
					default:
						goto IL_0086;
					}
					break;
				case 2:
					num2 = 1;
					continue;
				case 3:
					goto IL_006E;
				}
				goto IL_0029;
				IL_002D:
				num2 = 2;
				continue;
				IL_0029:
				if (index >= 0)
				{
					goto IL_002D;
				}
				break;
			}
			IL_0037:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ᅷᑹ\u187b᭽\uf87f", num));
			IL_006E:
			goto IL_0037;
			IL_0086:
			if (true)
			{
			}
			if (false)
			{
			}
			return this.ᜁ[index];
		}

		/// <summary>
		/// Gets the keys in the SortedListEx.
		/// </summary>
		/// <returns>An IList containing the keys in the SortedListEx.</returns>
		// Token: 0x060045B6 RID: 17846 RVA: 0x0040AC2C File Offset: 0x00409C2C
		public virtual IList<TKey> GetKeyList()
		{
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.ᜆ = new TypedSortedListEx<TKey, TValue>.ᜃ(this);
					num = 2;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0060;
					}
					break;
				}
				IL_0024:
				if (this.ᜆ == null)
				{
					num = 0;
					continue;
				}
				goto IL_0072;
				goto IL_0024;
			}
			IL_0060:
			if (false)
			{
			}
			IL_0072:
			return this.ᜆ;
		}

		/// <summary>
		/// Gets the values in the SortedListEx.
		/// </summary>
		/// <returns>An IList containing the values in the SortedListEx.</returns>
		// Token: 0x060045B7 RID: 17847 RVA: 0x0040ACB4 File Offset: 0x00409CB4
		public virtual IList<TValue> GetValueList()
		{
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005D;
				case 1:
					goto IL_005D;
				case 2:
					goto IL_0047;
				}
				if (this.ᜇ == null)
				{
					num = 2;
					continue;
				}
				this.ᜇ.ᜀ();
				num = 0;
				continue;
				IL_0047:
				this.ᜇ = new TypedSortedListEx<TKey, TValue>.ᜂ(this);
				num = 1;
				continue;
				IL_005D:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0047;
				default:
					goto IL_007B;
				}
			}
			IL_007B:
			if (false)
			{
			}
			return this.ᜇ;
		}

		/// <summary>
		/// Returns the zero-based index of the specified key.
		/// </summary>
		/// <param name="key">The key to locate.</param>
		/// <returns>The zero-based index of key, if key is found; otherwise, -1.</returns>
		/// <exception cref="T:System.ArgumentNullException">
		/// If specified key is null.
		/// </exception>
		// Token: 0x060045B8 RID: 17848 RVA: 0x0040AD54 File Offset: 0x00409D54
		public virtual int IndexOfKey(TKey key)
		{
			int num = 17;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_006B;
				case 2:
				{
					int num3;
					if (num3 < 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A7;
				}
				case 3:
					goto IL_0039;
				}
				if (key == null)
				{
					num2 = 3;
				}
				else
				{
					int num3 = Array.BinarySearch<TKey>(this.ᜁ, 0, this.ᜃ, key, this.ᜅ);
					num2 = 2;
				}
			}
			IL_0039:
			throw new ArgumentNullException(ClipboardData.b("ᱶᱸɺ", num));
			IL_006B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_00A7:
				if (true)
				{
				}
				int num3;
				return num3;
			}
			default:
				if (false)
				{
				}
				return -1;
			}
		}

		/// <summary>
		/// Returns the zero-based index of the first occurrence of the specified value.
		/// </summary>
		/// <param name="value">The value to locate (can be NULL).</param>
		/// <returns>
		/// The zero-based index of the first occurrence of value, if value is found;
		/// otherwise, -1.
		/// </returns>
		// Token: 0x060045B9 RID: 17849 RVA: 0x0040AE14 File Offset: 0x00409E14
		public virtual int IndexOfValue(TValue value)
		{
			object obj;
			for (;;)
			{
				obj = null;
				IDictionaryEnumerator dictionaryEnumerator = this.ᜂ.GetEnumerator();
				dictionaryEnumerator.Reset();
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return -1;
					case 1:
						goto IL_0055;
					case 2:
						obj = dictionaryEnumerator.Key;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0055;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 3:
						if (dictionaryEnumerator.Value.Equals(value))
						{
							num = 2;
							continue;
						}
						goto IL_006D;
					case 4:
						goto IL_0055;
					case 5:
						if (!dictionaryEnumerator.MoveNext())
						{
							num = 4;
							continue;
						}
						num = 3;
						continue;
					case 6:
						goto IL_006D;
					case 7:
						if (obj == null)
						{
							num = 0;
							continue;
						}
						goto IL_00F2;
					}
					break;
					IL_0055:
					num = 7;
					continue;
					IL_006D:
					num = 5;
				}
			}
			return -1;
			IL_00F2:
			return Array.IndexOf(this.ᜁ, obj, 0, this.ᜃ);
		}

		/// <summary>
		/// Removes the element at the specified index.
		/// </summary>
		/// <param name="index">The zero-based index of the element to remove.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// When index is less than zero or greater than size of the list.
		/// </exception>
		// Token: 0x060045BA RID: 17850 RVA: 0x0040AF28 File Offset: 0x00409F28
		public virtual void RemoveAt(int index)
		{
			int num = 18;
			int num2 = 0;
			TKey tkey;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					if (index >= this.ᜃ)
					{
						num2 = 3;
						continue;
					}
					this.ᜃ--;
					tkey = this.ᜁ[index];
					goto IL_0070;
				case 2:
					if (true)
					{
					}
					num2 = 1;
					continue;
				case 3:
					goto IL_00C1;
				case 4:
					if (index < this.ᜃ)
					{
						num2 = 5;
						continue;
					}
					goto IL_0109;
				case 5:
					Array.Copy(this.ᜁ, index + 1, this.ᜁ, index, this.ᜃ - index);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0070;
					default:
						if (false)
						{
						}
						num2 = 6;
						continue;
					}
					break;
				case 6:
					goto IL_0107;
				}
				if (index >= 0)
				{
					num2 = 2;
					continue;
				}
				break;
				IL_0070:
				num2 = 4;
			}
			IL_008E:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ᅷᑹ\u187b᭽\uf87f", num));
			IL_00C1:
			goto IL_008E;
			IL_0107:
			IL_0109:
			this.ᜁ[this.ᜃ] = default(TKey);
			this.ᜂ.Remove(tkey);
			this.ᜄ++;
		}

		// Token: 0x060045BB RID: 17851 RVA: 0x0040B074 File Offset: 0x0040A074
		public virtual bool Remove(TKey key)
		{
			bool flag;
			for (;;)
			{
				int num = this.IndexOfKey(key);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return flag;
					case 1:
						this.RemoveAt(num);
						flag = true;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 2:
						if (num >= 0)
						{
							num2 = 1;
							continue;
						}
						flag = false;
						num2 = 3;
						continue;
					case 3:
						return flag;
					}
					break;
				}
			}
			return flag;
		}

		/// <summary>
		/// Replaces the value at the specific index.
		/// </summary>
		/// <param name="index">The zero-based index at which to save value.</param>
		/// <param name="value">The Object to save into. Can be NULL.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		/// When index is less than zero or greater than size of the list.
		/// </exception>
		// Token: 0x060045BC RID: 17852 RVA: 0x0040B108 File Offset: 0x0040A108
		public virtual void SetByIndex(int index, TValue value)
		{
			int num = 19;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_006E;
				case 2:
					if (index >= this.ᜃ)
					{
						num2 = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002D;
					default:
						goto IL_0086;
					}
					break;
				case 3:
					num2 = 2;
					continue;
				}
				goto IL_0029;
				IL_002D:
				num2 = 3;
				continue;
				IL_0029:
				if (index >= 0)
				{
					goto IL_002D;
				}
				break;
			}
			IL_0037:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ၸᕺ\u197c\u1a7e呂", num));
			IL_006E:
			goto IL_0037;
			IL_0086:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ[this.ᜁ[index]] = value;
			this.ᜄ++;
		}

		/// <summary>
		/// Sets the capacity to the actual number of elements.
		/// </summary>
		// Token: 0x060045BD RID: 17853 RVA: 0x0040B1D0 File Offset: 0x0040A1D0
		public virtual void TrimToSize()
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
			this.Capacity = this.ᜃ;
		}

		// Token: 0x060045BE RID: 17854 RVA: 0x0040B218 File Offset: 0x0040A218
		IEnumerator IEnumerable.GetEnumerator()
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
			throw new NotImplementedException();
		}

		/// <summary>
		///
		/// </summary>
		/// <returns></returns>
		// Token: 0x060045BF RID: 17855 RVA: 0x0040B258 File Offset: 0x0040A258
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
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
			return new TypedSortedListEx<TKey, TValue>.ᜁ(this, 0, this.ᜃ);
		}

		// Token: 0x060045C0 RID: 17856 RVA: 0x0040B2A0 File Offset: 0x0040A2A0
		private void ᜀ(int A_0, TKey A_1, TValue A_2)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0097;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
					default:
						if (false)
						{
						}
						goto IL_007B;
					}
					break;
				case 3:
					this.ᜀ(this.ᜃ + 1);
					num = 1;
					continue;
				case 4:
					if (A_0 < this.ᜃ)
					{
						num = 0;
						continue;
					}
					goto IL_00D0;
				case 5:
					goto IL_0079;
				}
				if (this.ᜃ == this.ᜁ.Length)
				{
					if (true)
					{
					}
					num = 3;
					continue;
				}
				IL_007B:
				num = 4;
				continue;
				IL_0097:
				Array.Copy(this.ᜁ, A_0, this.ᜁ, A_0 + 1, this.ᜃ - A_0);
				num = 5;
			}
			IL_0079:
			IL_00D0:
			this.ᜁ[A_0] = A_1;
			this.ᜂ[A_1] = A_2;
			this.ᜃ++;
			this.ᜄ++;
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x0040B3B4 File Offset: 0x0040A3B4
		private void ᜀ(int A_0)
		{
			int num = 0;
			int num3;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 1:
					num2 = 16;
					goto IL_0072;
				case 2:
					num2 = this.ᜁ.Length * 2;
					goto IL_0072;
				case 3:
					goto IL_0068;
				case 4:
					num = 2;
					continue;
				case 5:
					goto IL_005E;
				case 6:
					if (num3 >= A_0)
					{
						goto IL_00B7;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005E;
					default:
						if (false)
						{
						}
						num = 5;
						continue;
					}
					break;
				}
				if (this.ᜁ.Length != 0)
				{
					num = 4;
					continue;
				}
				num = 1;
				continue;
				IL_005E:
				num3 = A_0;
				num = 3;
				continue;
				IL_0072:
				num3 = num2;
				num = 6;
			}
			IL_0068:
			if (true)
			{
			}
			IL_00B7:
			this.Capacity = num3;
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x0040B480 File Offset: 0x0040A480
		public void Add(object key, object value)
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
			TKey tkey = (TKey)((object)key);
			TValue tvalue = (TValue)((object)value);
			this.Add(tkey, tvalue);
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x0040B4D4 File Offset: 0x0040A4D4
		public bool Contains(object key)
		{
			int num = 1;
			bool flag;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0083;
				case 2:
				{
					TKey tkey = (TKey)((object)key);
					flag = this.ContainsKey(tkey);
					num = 0;
					continue;
				}
				case 3:
					goto IL_004E;
				}
				if (true)
				{
				}
				if (key is TKey)
				{
					num = 2;
				}
				else
				{
					flag = false;
					num = 3;
				}
			}
			IL_004E:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0083:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return flag;
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x0040B568 File Offset: 0x0040A568
		IDictionaryEnumerator IDictionary.GetEnumerator()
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
			return ((IDictionary)this.ᜂ).GetEnumerator();
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x060045C5 RID: 17861 RVA: 0x0040B5B0 File Offset: 0x0040A5B0
		ICollection IDictionary.Keys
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
				return this.ᜂ.Keys;
			}
		}

		// Token: 0x060045C6 RID: 17862 RVA: 0x0040B5F8 File Offset: 0x0040A5F8
		public void Remove(object key)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0036;
					default:
						goto IL_006B;
					}
					break;
				case 1:
					this.Remove((TKey)((object)key));
					num = 0;
					continue;
				}
				goto IL_001C;
				IL_0036:
				num = 1;
				continue;
				IL_001C:
				if (true)
				{
				}
				if (key is TKey)
				{
					goto IL_0036;
				}
				return;
			}
			IL_006B:
			if (false)
			{
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x060045C7 RID: 17863 RVA: 0x0040B678 File Offset: 0x0040A678
		ICollection IDictionary.Values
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
				return this.ᜂ.Values;
			}
		}

		// Token: 0x1700054A RID: 1354
		public object this[object key]
		{
			get
			{
				int num = 2;
				TValue tvalue;
				for (;;)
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
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							tvalue = default(TValue);
							goto IL_0074;
						case 1:
							goto IL_005E;
						case 3:
							goto IL_007C;
						}
						if (!(key is TKey))
						{
							num = 0;
							continue;
						}
						num = 1;
						continue;
					}
					IL_0074:
					num = 3;
				}
				IL_005E:
				TValue tvalue2 = this[(TKey)((object)key)];
				goto IL_0089;
				IL_007C:
				tvalue2 = tvalue;
				IL_0089:
				return tvalue2;
			}
			set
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
				this[(TKey)((object)key)] = (TValue)((object)value);
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060045CA RID: 17866 RVA: 0x0040B7AC File Offset: 0x0040A7AC
		ICollection<TKey> IDictionary<TKey, TValue>.Keys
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
				return this.Keys;
			}
		}

		// Token: 0x060045CB RID: 17867 RVA: 0x0040B7F0 File Offset: 0x0040A7F0
		public bool TryGetValue(TKey key, out TValue value)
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
			return this.ᜂ.TryGetValue(key, out value);
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060045CC RID: 17868 RVA: 0x0040B838 File Offset: 0x0040A838
		ICollection<TValue> IDictionary<TKey, TValue>.Values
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
				return this.ᜂ.Values;
			}
		}

		// Token: 0x060045CD RID: 17869 RVA: 0x0040B880 File Offset: 0x0040A880
		public void Add(KeyValuePair<TKey, TValue> item)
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
			this.Add(item.Key, item.Value);
		}

		// Token: 0x060045CE RID: 17870 RVA: 0x0040B8D0 File Offset: 0x0040A8D0
		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			int num = 2;
			bool flag;
			for (;;)
			{
				TValue tvalue;
				switch (num)
				{
				case 0:
					goto IL_009A;
				case 1:
					if (true)
					{
					}
					flag = tvalue.Equals(item.Value);
					num = 0;
					continue;
				case 3:
					goto IL_0057;
				}
				if (this.TryGetValue(item.Key, out tvalue))
				{
					num = 1;
				}
				else
				{
					flag = false;
					num = 3;
				}
			}
			IL_0057:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_009A:
				break;
			default:
				if (false)
				{
				}
				break;
			}
			return flag;
		}

		// Token: 0x060045CF RID: 17871 RVA: 0x0040B97C File Offset: 0x0040A97C
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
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
			((ICollection<KeyValuePair<TKey, TValue>>)this.ᜂ).CopyTo(array, arrayIndex);
		}

		// Token: 0x060045D0 RID: 17872 RVA: 0x0040B9C4 File Offset: 0x0040A9C4
		public bool Remove(KeyValuePair<TKey, TValue> item)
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
			return this.Remove(item.Key);
		}

		// Token: 0x04003670 RID: 13936
		private const int ᜀ = 16;

		// Token: 0x04003671 RID: 13937
		private TKey[] ᜁ;

		// Token: 0x04003672 RID: 13938
		private Dictionary<TKey, TValue> ᜂ;

		// Token: 0x04003673 RID: 13939
		private int ᜃ;

		// Token: 0x04003674 RID: 13940
		private int ᜄ;

		// Token: 0x04003675 RID: 13941
		private IComparer<TKey> ᜅ;

		// Token: 0x04003676 RID: 13942
		private TypedSortedListEx<TKey, TValue>.ᜃ ᜆ;

		// Token: 0x04003677 RID: 13943
		private TypedSortedListEx<TKey, TValue>.ᜂ ᜇ;

		// Token: 0x02000537 RID: 1335
		[Serializable]
		private class ᜁ : IEnumerator<KeyValuePair<ᜀ, ᜁ>>, IDocCloneable
		{
			// Token: 0x060045D1 RID: 17873 RVA: 0x0040BA0C File Offset: 0x0040AA0C
			internal ᜁ(TypedSortedListEx<ᜀ, ᜁ> A_0, int A_1, int A_2)
			{
				this.ᜀ = A_0;
				this.ᜃ = A_1;
				this.ᜄ = A_1;
				this.ᜅ = A_1 + A_2;
				this.ᜆ = this.ᜀ.ᜄ;
				this.ᜇ = false;
			}

			// Token: 0x060045D2 RID: 17874 RVA: 0x0040BA58 File Offset: 0x0040AA58
			public void Dispose()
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
			}

			// Token: 0x060045D3 RID: 17875 RVA: 0x0040BA94 File Offset: 0x0040AA94
			public object ᜀ()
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
				return base.MemberwiseClone();
			}

			// Token: 0x060045D4 RID: 17876 RVA: 0x0040BAD8 File Offset: 0x0040AAD8
			public virtual ᜀ ᜃ()
			{
				int num = 0;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0061;
					}
					if (false)
					{
					}
					switch (num)
					{
					case 1:
						goto IL_0061;
					case 2:
						if (!this.ᜇ)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_0091;
					case 3:
						goto IL_0089;
					}
					if (this.ᜆ != this.ᜀ.ᜄ)
					{
						num = 1;
					}
					else
					{
						num = 2;
					}
				}
				IL_0061:
				throw new InvalidOperationException();
				IL_0089:
				throw new InvalidOperationException();
				IL_0091:
				return this.ᜁ;
			}

			// Token: 0x060045D5 RID: 17877 RVA: 0x0040BB7C File Offset: 0x0040AB7C
			public virtual bool MoveNext()
			{
				int num = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0061;
					}
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						goto IL_00D6;
					case 1:
						goto IL_0061;
					case 2:
						if (this.ᜃ < this.ᜅ)
						{
							num = 0;
							continue;
						}
						goto IL_00E6;
					}
					if (this.ᜆ != this.ᜀ.ᜄ)
					{
						num = 1;
					}
					else
					{
						num = 2;
					}
				}
				IL_0061:
				throw new InvalidOperationException();
				IL_00D6:
				if (true)
				{
				}
				this.ᜁ = this.ᜀ.ᜁ[this.ᜃ];
				this.ᜂ = this.ᜀ.ᜂ[this.ᜁ];
				this.ᜃ++;
				this.ᜇ = true;
				return true;
				IL_00E6:
				this.ᜁ = default(ᜀ);
				this.ᜂ = default(ᜁ);
				this.ᜇ = false;
				return false;
			}

			// Token: 0x060045D6 RID: 17878 RVA: 0x0040BC90 File Offset: 0x0040AC90
			public virtual KeyValuePair<ᜀ, ᜁ> ᜂ()
			{
				int num = 3;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0057;
					default:
						if (false)
						{
						}
						switch (num)
						{
						case 0:
							goto IL_0089;
						case 1:
							if (!this.ᜇ)
							{
								num = 0;
								continue;
							}
							goto IL_0091;
						case 2:
							goto IL_0057;
						}
						if (this.ᜆ != this.ᜀ.ᜄ)
						{
							num = 2;
						}
						else
						{
							if (true)
							{
							}
							num = 1;
						}
						break;
					}
				}
				IL_0057:
				throw new InvalidOperationException();
				IL_0089:
				throw new InvalidOperationException();
				IL_0091:
				return new KeyValuePair<ᜀ, ᜁ>(this.ᜁ, this.ᜂ);
			}

			// Token: 0x060045D7 RID: 17879 RVA: 0x0040BD40 File Offset: 0x0040AD40
			public virtual KeyValuePair<ᜀ, ᜁ> ᜁ()
			{
				if (!this.ᜇ)
				{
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
						throw new InvalidOperationException();
					}
				}
				return new KeyValuePair<ᜀ, ᜁ>(this.ᜁ, this.ᜂ);
			}

			// Token: 0x060045D8 RID: 17880 RVA: 0x0040BD9C File Offset: 0x0040AD9C
			object IEnumerator.ᜄ()
			{
				if (!this.ᜇ)
				{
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
						throw new InvalidOperationException();
					}
				}
				return new KeyValuePair<ᜀ, ᜁ>(this.ᜁ, this.ᜂ);
			}

			// Token: 0x060045D9 RID: 17881 RVA: 0x0040BE00 File Offset: 0x0040AE00
			public virtual object ᜅ()
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_003B;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0079;
						default:
							goto IL_0053;
						}
						break;
					case 3:
						goto IL_0079;
					}
					if (this.ᜆ != this.ᜀ.ᜄ)
					{
						num = 1;
						continue;
					}
					num = 3;
					continue;
					IL_0079:
					if (this.ᜇ)
					{
						goto IL_0091;
					}
					num = 2;
				}
				IL_003B:
				throw new InvalidOperationException();
				IL_0053:
				if (false)
				{
				}
				if (true)
				{
				}
				throw new InvalidOperationException();
				IL_0091:
				return this.ᜂ;
			}

			// Token: 0x060045DA RID: 17882 RVA: 0x0040BEAC File Offset: 0x0040AEAC
			public virtual void Reset()
			{
				if (this.ᜆ != this.ᜀ.ᜄ)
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
						if (false)
						{
						}
						throw new InvalidOperationException();
					}
				}
				this.ᜃ = this.ᜄ;
				this.ᜇ = false;
				this.ᜁ = default(ᜀ);
				this.ᜂ = default(ᜁ);
			}

			// Token: 0x04003678 RID: 13944
			private TypedSortedListEx<ᜀ, ᜁ> ᜀ;

			// Token: 0x04003679 RID: 13945
			private ᜀ ᜁ;

			// Token: 0x0400367A RID: 13946
			private ᜁ ᜂ;

			// Token: 0x0400367B RID: 13947
			private int ᜃ;

			// Token: 0x0400367C RID: 13948
			private int ᜄ;

			// Token: 0x0400367D RID: 13949
			private int ᜅ;

			// Token: 0x0400367E RID: 13950
			private int ᜆ;

			// Token: 0x0400367F RID: 13951
			private bool ᜇ;
		}

		// Token: 0x02000538 RID: 1336
		private class ᜀ : IEnumerator<ᜀ>
		{
			// Token: 0x060045DB RID: 17883 RVA: 0x0040BF30 File Offset: 0x0040AF30
			public ᜀ(TypedSortedListEx<ᜀ, ᜁ> A_0)
			{
				int num = 19;
				this.ᜁ = -1;
				base..ctor();
				if (A_0 == null)
				{
					throw new ArgumentNullException(ClipboardData.b("ᕸቺ\u0e7c\u0b7e", num));
				}
				this.ᜀ = A_0;
				this.ᜂ = this.ᜀ.ᜄ;
			}

			// Token: 0x060045DC RID: 17884 RVA: 0x0040BF84 File Offset: 0x0040AF84
			public ᜀ ᜀ()
			{
				int num = 5;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num2 = 2;
						continue;
					case 1:
						goto IL_0083;
					case 2:
						if (this.ᜁ >= this.ᜀ.ᜃ)
						{
							num2 = 1;
							continue;
						}
						goto IL_00D9;
					case 4:
						goto IL_0056;
					case 5:
						if (this.ᜁ >= 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_00B7;
					}
					if (this.ᜂ != this.ᜀ.ᜄ)
					{
						num2 = 4;
					}
					else
					{
						num2 = 5;
					}
				}
				IL_0056:
				if (true)
				{
				}
				goto IL_00A3;
				IL_0083:
				goto IL_00B7;
				IL_00A3:
				throw new InvalidOperationException(ClipboardData.b("㭪౬ᵮᑰᵲŴ坶\u1a78ᑺᅼ\u137e\ue480\ue082\uf184\uee86\ue688\ue58a권\uf88e\uf090\ue092떔\uf496\uf198漢\uf39c\uf89e쒠잢", num));
				IL_00B7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A3;
				default:
					if (false)
					{
					}
					throw new InvalidOperationException();
				}
				IL_00D9:
				return this.ᜀ.ᜁ[this.ᜁ];
			}

			// Token: 0x060045DD RID: 17885 RVA: 0x0040C080 File Offset: 0x0040B080
			public void Dispose()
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
			}

			// Token: 0x060045DE RID: 17886 RVA: 0x0040C0BC File Offset: 0x0040B0BC
			object IEnumerator.ᜁ()
			{
				int num = 18;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.ᜁ >= this.ᜀ.ᜃ)
						{
							num2 = 1;
							continue;
						}
						num2 = 4;
						continue;
					case 1:
						goto IL_009F;
					case 3:
						num2 = 0;
						continue;
					case 4:
						if (this.ᜂ != this.ᜀ.ᜄ)
						{
							num2 = 5;
							continue;
						}
						goto IL_00D9;
					case 5:
						goto IL_0071;
					}
					if (this.ᜁ < 0)
					{
						goto IL_0073;
					}
					num2 = 3;
				}
				IL_0071:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_009F:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new InvalidOperationException(ClipboardData.b("⡷᭹\u0e7b᭽\uee7f\uf681ꒃ\ue585\ue787\ue689\ue08b\ueb8d\uf38f\ue691ﶓ秊\uf697몙\ueb9bﾝ펟芡잣캥즧쒩쮫쮭풯", num));
				}
				IL_0073:
				throw new InvalidOperationException();
				IL_00D9:
				return this.ᜀ.ᜁ[this.ᜁ];
			}

			// Token: 0x060045DF RID: 17887 RVA: 0x0040C1C0 File Offset: 0x0040B1C0
			public bool MoveNext()
			{
				int num = 12;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜁ = -1;
						num2 = 2;
						continue;
					case 1:
						if (this.ᜁ < 0)
						{
							num2 = 6;
							continue;
						}
						goto IL_0113;
					case 2:
						goto IL_00E8;
					case 3:
						goto IL_005D;
					case 4:
						if (this.ᜁ < this.ᜀ.ᜃ)
						{
							goto IL_0131;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0113;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 5:
						goto IL_005B;
					case 6:
						if (true)
						{
						}
						this.ᜁ = 0;
						num2 = 8;
						continue;
					case 8:
						goto IL_005D;
					}
					if (this.ᜂ != this.ᜀ.ᜄ)
					{
						num2 = 5;
						continue;
					}
					num2 = 1;
					continue;
					IL_005D:
					num2 = 4;
					continue;
					IL_0113:
					this.ᜁ++;
					num2 = 3;
				}
				IL_005B:
				throw new InvalidOperationException(ClipboardData.b("≱ᕳѵᵷᑹࡻ幽\ue37f\ued81\ue883\uea85\ued87\ue989\uf88b\ue78dﾏﲑ뒓\ue195聯\ue999벛ﶝ좟쎡쪣솥춧캩", num));
				IL_00E8:
				IL_0131:
				return this.ᜁ >= 0;
			}

			// Token: 0x060045E0 RID: 17888 RVA: 0x0040C30C File Offset: 0x0040B30C
			public void Reset()
			{
				int num = 2;
				if (this.ᜂ != this.ᜀ.ᜄ)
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
						if (true)
						{
						}
						throw new InvalidOperationException(ClipboardData.b("㡧୩ṫ୭ṯٱ味ᕵ\u1777ᙹၻ᭽\ue37f\uf681\ued83\ue985\ue687ꪉﮋ\uef8d\ue38f늑\uf793ﺕ聯\uf499ﮛﮝ쒟", num));
					}
				}
				this.ᜁ = -1;
			}

			// Token: 0x04003680 RID: 13952
			private TypedSortedListEx<ᜀ, ᜁ> ᜀ;

			// Token: 0x04003681 RID: 13953
			private int ᜁ;

			// Token: 0x04003682 RID: 13954
			private int ᜂ;
		}

		// Token: 0x02000539 RID: 1337
		[DefaultMember("Item")]
		[Serializable]
		private class ᜃ : IList<ᜀ>
		{
			// Token: 0x060045E1 RID: 17889 RVA: 0x0040C380 File Offset: 0x0040B380
			internal ᜃ(TypedSortedListEx<ᜀ, ᜁ> A_0)
			{
				this.ᜀ = A_0;
			}

			// Token: 0x060045E2 RID: 17890 RVA: 0x0040C39C File Offset: 0x0040B39C
			public virtual int get_Count()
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
				return this.ᜀ.ᜃ;
			}

			// Token: 0x060045E3 RID: 17891 RVA: 0x0040C3E4 File Offset: 0x0040B3E4
			public virtual bool get_IsReadOnly()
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
				return true;
			}

			// Token: 0x060045E4 RID: 17892 RVA: 0x0040C420 File Offset: 0x0040B420
			public virtual bool ᜁ()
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
				return true;
			}

			// Token: 0x060045E5 RID: 17893 RVA: 0x0040C45C File Offset: 0x0040B45C
			public virtual bool ᜃ()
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
				return this.ᜀ.IsSynchronized;
			}

			// Token: 0x060045E6 RID: 17894 RVA: 0x0040C4A4 File Offset: 0x0040B4A4
			public virtual object ᜂ()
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
				return this.ᜀ.SyncRoot;
			}

			// Token: 0x060045E7 RID: 17895 RVA: 0x0040C4EC File Offset: 0x0040B4EC
			public void Add(ᜀ key)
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
				throw new NotSupportedException();
			}

			// Token: 0x060045E8 RID: 17896 RVA: 0x0040C52C File Offset: 0x0040B52C
			public virtual void Clear()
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
				throw new NotSupportedException();
			}

			// Token: 0x060045E9 RID: 17897 RVA: 0x0040C56C File Offset: 0x0040B56C
			public virtual bool Contains(ᜀ key)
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
				return this.ᜀ.ContainsKey(key);
			}

			// Token: 0x060045EA RID: 17898 RVA: 0x0040C5B4 File Offset: 0x0040B5B4
			public virtual void CopyTo(ᜀ[] array, int arrayIndex)
			{
				int num = 10;
				while (array == null)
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
						if (false)
						{
						}
						throw new ArgumentException(ClipboardData.b("ᅯqٳ\u1775ŷ", num));
					}
				}
				Array.Copy(this.ᜀ.ᜁ, 0, array, arrayIndex, this.ᜀ.Count);
			}

			// Token: 0x060045EB RID: 17899 RVA: 0x0040C630 File Offset: 0x0040B630
			public virtual void ᜀ(Array A_0, int A_1)
			{
				int num = 9;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_006D;
					case 1:
						if (A_0.Rank != 1)
						{
							num2 = 0;
							continue;
						}
						goto IL_00A7;
					case 2:
						goto IL_0034;
					}
					if (A_0 == null)
					{
						num2 = 2;
					}
					else
					{
						num2 = 1;
					}
				}
				IL_0034:
				throw new ArgumentNullException(ClipboardData.b("\u0e6eͰŲᑴ\u0e76", num));
				IL_006D:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new ArgumentException(ClipboardData.b("\u0e6eͰŲᑴ\u0e76", num));
				}
				IL_00A7:
				Array.Copy(this.ᜀ.ᜁ, 0, A_0, A_1, this.ᜀ.Count);
			}

			// Token: 0x060045EC RID: 17900 RVA: 0x0040C704 File Offset: 0x0040B704
			public virtual void ᜁ(int A_0, ᜀ A_1)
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
				throw new NotSupportedException();
			}

			// Token: 0x060045ED RID: 17901 RVA: 0x0040C744 File Offset: 0x0040B744
			public virtual ᜀ ᜀ(int A_0)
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
				return this.ᜀ.GetKey(A_0);
			}

			// Token: 0x060045EE RID: 17902 RVA: 0x0040C78C File Offset: 0x0040B78C
			public virtual void ᜀ(int A_0, ᜀ A_1)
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
				throw new NotSupportedException();
			}

			// Token: 0x060045EF RID: 17903 RVA: 0x0040C7CC File Offset: 0x0040B7CC
			IEnumerator IEnumerable.ᜀ()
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
				return new TypedSortedListEx<ᜀ, ᜁ>.ᜀ(this.ᜀ);
			}

			// Token: 0x060045F0 RID: 17904 RVA: 0x0040C814 File Offset: 0x0040B814
			public IEnumerator<ᜀ> GetEnumerator()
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
				return new TypedSortedListEx<ᜀ, ᜁ>.ᜀ(this.ᜀ);
			}

			// Token: 0x060045F1 RID: 17905 RVA: 0x0040C85C File Offset: 0x0040B85C
			public virtual int ᜀ(ᜀ A_0)
			{
				int num = 14;
				int num2 = 3;
				for (;;)
				{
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
						int num3;
						switch (num2)
						{
						case 0:
							return -1;
						case 1:
							goto IL_0067;
						case 2:
							if (num3 < 0)
							{
								goto IL_00A3;
							}
							return num3;
						case 3:
							if (true)
							{
							}
							break;
						}
						if (A_0 == null)
						{
							num2 = 1;
							continue;
						}
						num3 = Array.BinarySearch<ᜀ>(this.ᜀ.ᜁ, 0, this.ᜀ.Count, A_0, this.ᜀ.ᜅ);
						num2 = 2;
						continue;
					}
					}
					IL_00A3:
					num2 = 0;
				}
				IL_0067:
				throw new ArgumentNullException(ClipboardData.b("έ፵ŷ", num));
			}

			// Token: 0x060045F2 RID: 17906 RVA: 0x0040C930 File Offset: 0x0040B930
			public bool Remove(ᜀ key)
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
				throw new NotSupportedException();
			}

			// Token: 0x060045F3 RID: 17907 RVA: 0x0040C970 File Offset: 0x0040B970
			public virtual void ᜁ(int A_0)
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
				throw new NotSupportedException();
			}

			// Token: 0x04003683 RID: 13955
			private TypedSortedListEx<ᜀ, ᜁ> ᜀ;
		}

		// Token: 0x0200053A RID: 1338
		[DefaultMember("Item")]
		[Serializable]
		private class ᜂ : IList<ᜁ>
		{
			// Token: 0x060045F4 RID: 17908 RVA: 0x0040C9B0 File Offset: 0x0040B9B0
			internal ᜂ(TypedSortedListEx<ᜀ, ᜁ> A_0)
			{
				this.ᜀ = A_0;
				this.ᜀ();
			}

			// Token: 0x060045F5 RID: 17909 RVA: 0x0040C9D0 File Offset: 0x0040B9D0
			public virtual void ᜀ()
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
				int count = this.ᜀ.Count;
				this.ᜁ = new ᜁ[count];
				this.ᜀ.ᜂ.Values.CopyTo(this.ᜁ, 0);
				ᜀ[] array = new ᜀ[count];
				this.ᜀ.ᜂ.Keys.CopyTo(array, 0);
				Array.Sort<ᜀ, ᜁ>(array, this.ᜁ, this.ᜀ.ᜅ);
			}

			// Token: 0x060045F6 RID: 17910 RVA: 0x0040CA74 File Offset: 0x0040BA74
			public virtual int get_Count()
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
				return this.ᜀ.ᜃ;
			}

			// Token: 0x060045F7 RID: 17911 RVA: 0x0040CABC File Offset: 0x0040BABC
			public virtual bool get_IsReadOnly()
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
				return true;
			}

			// Token: 0x060045F8 RID: 17912 RVA: 0x0040CAF8 File Offset: 0x0040BAF8
			public virtual bool ᜂ()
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
				return true;
			}

			// Token: 0x060045F9 RID: 17913 RVA: 0x0040CB34 File Offset: 0x0040BB34
			public virtual bool ᜄ()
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
				return this.ᜀ.IsSynchronized;
			}

			// Token: 0x060045FA RID: 17914 RVA: 0x0040CB7C File Offset: 0x0040BB7C
			public virtual object ᜃ()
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
				return this.ᜀ.SyncRoot;
			}

			// Token: 0x060045FB RID: 17915 RVA: 0x0040CBC4 File Offset: 0x0040BBC4
			public virtual void Add(ᜁ value)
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
				throw new NotSupportedException();
			}

			// Token: 0x060045FC RID: 17916 RVA: 0x0040CC04 File Offset: 0x0040BC04
			public virtual void Clear()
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
				throw new NotSupportedException();
			}

			// Token: 0x060045FD RID: 17917 RVA: 0x0040CC44 File Offset: 0x0040BC44
			public virtual bool Contains(ᜁ value)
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
				return this.ᜀ.ContainsValue(value);
			}

			// Token: 0x060045FE RID: 17918 RVA: 0x0040CC8C File Offset: 0x0040BC8C
			public virtual void CopyTo(ᜁ[] array, int arrayIndex)
			{
				int num = 7;
				for (;;)
				{
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (array.Rank != 1)
							{
								if (true)
								{
								}
								num2 = 1;
								continue;
							}
							goto IL_00A7;
						case 1:
							goto IL_0091;
						case 2:
							goto IL_0034;
						}
						if (array == null)
						{
							num2 = 2;
						}
						else
						{
							num2 = 0;
						}
					}
					IL_0034:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				if (false)
				{
				}
				throw new ArgumentNullException(ClipboardData.b("౬ᵮͰቲ\u0c74", num));
				IL_0091:
				throw new ArgumentException(ClipboardData.b("౬ᵮͰŲᑴ\u0e76", num));
				IL_00A7:
				Array.Copy(this.ᜁ, 0, array, arrayIndex, this.ᜀ.Count);
			}

			// Token: 0x060045FF RID: 17919 RVA: 0x0040CD5C File Offset: 0x0040BD5C
			public virtual void ᜀ(Array A_0, int A_1)
			{
				for (;;)
				{
					IL_0000:
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (A_0.Rank != 1)
							{
								num = 1;
								continue;
							}
							goto IL_007C;
						case 1:
							goto IL_007A;
						case 2:
							num = 0;
							continue;
						case 3:
							if (true)
							{
							}
							break;
						}
						if (A_0 == null)
						{
							goto IL_007C;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
					}
				}
				IL_007A:
				throw new ArgumentException();
				IL_007C:
				Array.Copy(this.ᜁ, 0, A_0, A_1, this.ᜀ.Count);
			}

			// Token: 0x06004600 RID: 17920 RVA: 0x0040CE00 File Offset: 0x0040BE00
			public virtual void ᜁ(int A_0, ᜁ A_1)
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
				throw new NotSupportedException();
			}

			// Token: 0x06004601 RID: 17921 RVA: 0x0040CE40 File Offset: 0x0040BE40
			public virtual ᜁ ᜀ(int A_0)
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
				return this.ᜀ.GetByIndex(A_0);
			}

			// Token: 0x06004602 RID: 17922 RVA: 0x0040CE88 File Offset: 0x0040BE88
			public virtual void ᜀ(int A_0, ᜁ A_1)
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
				this.ᜀ.SetByIndex(A_0, A_1);
			}

			// Token: 0x06004603 RID: 17923 RVA: 0x0040CED0 File Offset: 0x0040BED0
			IEnumerator IEnumerable.ᜁ()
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
				throw new NotImplementedException();
			}

			// Token: 0x06004604 RID: 17924 RVA: 0x0040CF10 File Offset: 0x0040BF10
			public virtual IEnumerator<ᜁ> GetEnumerator()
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
				return ((IEnumerable<ᜁ>)this.ᜁ).GetEnumerator();
			}

			// Token: 0x06004605 RID: 17925 RVA: 0x0040CF5C File Offset: 0x0040BF5C
			public virtual int ᜀ(ᜁ A_0)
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
				return Array.IndexOf<ᜁ>(this.ᜁ, A_0, 0, this.ᜀ.Count);
			}

			// Token: 0x06004606 RID: 17926 RVA: 0x0040CFB0 File Offset: 0x0040BFB0
			public virtual bool Remove(ᜁ value)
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
				throw new NotSupportedException();
			}

			// Token: 0x06004607 RID: 17927 RVA: 0x0040CFF0 File Offset: 0x0040BFF0
			public virtual void ᜁ(int A_0)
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
				throw new NotSupportedException();
			}

			// Token: 0x04003684 RID: 13956
			private TypedSortedListEx<ᜀ, ᜁ> ᜀ;

			// Token: 0x04003685 RID: 13957
			private ᜁ[] ᜁ;
		}
	}
}
