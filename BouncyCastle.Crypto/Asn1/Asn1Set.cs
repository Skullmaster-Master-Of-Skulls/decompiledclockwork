using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001C3 RID: 451
	public abstract class Asn1Set : Asn1Object, IEnumerable
	{
		// Token: 0x06000B48 RID: 2888 RVA: 0x0002DAA0 File Offset: 0x0002CAA0
		public static Asn1Set GetInstance(object obj)
		{
			if (obj == null || obj is Asn1Set)
			{
				return (Asn1Set)obj;
			}
			if (obj is Asn1SetParser)
			{
				return Asn1Set.GetInstance(((Asn1SetParser)obj).ToAsn1Object());
			}
			if (obj is byte[])
			{
				try
				{
					return Asn1Set.GetInstance(Asn1Object.FromByteArray((byte[])obj));
				}
				catch (IOException ex)
				{
					throw new ArgumentException("failed to construct set from byte[]: " + ex.Message);
				}
			}
			if (obj is Asn1Encodable)
			{
				Asn1Object asn1Object = ((Asn1Encodable)obj).ToAsn1Object();
				if (asn1Object is Asn1Set)
				{
					return (Asn1Set)asn1Object;
				}
			}
			throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000B49 RID: 2889 RVA: 0x0002DB68 File Offset: 0x0002CB68
		public static Asn1Set GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			Asn1Object @object = obj.GetObject();
			if (explicitly)
			{
				if (!obj.IsExplicit())
				{
					throw new ArgumentException("object implicit - explicit expected.");
				}
				return (Asn1Set)@object;
			}
			else
			{
				if (obj.IsExplicit())
				{
					return new DerSet(@object);
				}
				if (@object is Asn1Set)
				{
					return (Asn1Set)@object;
				}
				if (@object is Asn1Sequence)
				{
					Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
					Asn1Sequence asn1Sequence = (Asn1Sequence)@object;
					foreach (object obj2 in asn1Sequence)
					{
						Asn1Encodable asn1Encodable = (Asn1Encodable)obj2;
						asn1EncodableVector.Add(new Asn1Encodable[] { asn1Encodable });
					}
					return new DerSet(asn1EncodableVector, false);
				}
				throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
			}
		}

		// Token: 0x06000B4A RID: 2890 RVA: 0x0002DC5C File Offset: 0x0002CC5C
		protected internal Asn1Set(int capacity)
		{
			this._set = Platform.CreateArrayList(capacity);
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0002DC7C File Offset: 0x0002CC7C
		public virtual IEnumerator GetEnumerator()
		{
			return this._set.GetEnumerator();
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0002DC94 File Offset: 0x0002CC94
		[Obsolete("Use GetEnumerator() instead")]
		public IEnumerator GetObjects()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170002B0 RID: 688
		public virtual Asn1Encodable this[int index]
		{
			get
			{
				return (Asn1Encodable)this._set[index];
			}
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0002DCC8 File Offset: 0x0002CCC8
		[Obsolete("Use 'object[index]' syntax instead")]
		public Asn1Encodable GetObjectAt(int index)
		{
			return this[index];
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0002DCDC File Offset: 0x0002CCDC
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000B50 RID: 2896 RVA: 0x0002DCF0 File Offset: 0x0002CCF0
		public virtual int Count
		{
			get
			{
				return this._set.Count;
			}
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0002DD08 File Offset: 0x0002CD08
		public virtual Asn1Encodable[] ToArray()
		{
			Asn1Encodable[] array = new Asn1Encodable[this.Count];
			for (int i = 0; i < this.Count; i++)
			{
				array[i] = this[i];
			}
			return array;
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000B52 RID: 2898 RVA: 0x0002DD40 File Offset: 0x0002CD40
		public Asn1SetParser Parser
		{
			get
			{
				return new Asn1Set.Asn1SetParserImpl(this);
			}
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0002DD54 File Offset: 0x0002CD54
		protected override int Asn1GetHashCode()
		{
			int num = this.Count;
			foreach (object obj in this)
			{
				num *= 17;
				if (obj == null)
				{
					num ^= DerNull.Instance.GetHashCode();
				}
				else
				{
					num ^= obj.GetHashCode();
				}
			}
			return num;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x0002DDD0 File Offset: 0x0002CDD0
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			Asn1Set asn1Set = asn1Object as Asn1Set;
			if (asn1Set == null)
			{
				return false;
			}
			if (this.Count != asn1Set.Count)
			{
				return false;
			}
			IEnumerator enumerator = this.GetEnumerator();
			IEnumerator enumerator2 = asn1Set.GetEnumerator();
			while (enumerator.MoveNext() && enumerator2.MoveNext())
			{
				Asn1Object asn1Object2 = this.GetCurrent(enumerator).ToAsn1Object();
				Asn1Object asn1Object3 = this.GetCurrent(enumerator2).ToAsn1Object();
				if (!asn1Object2.Equals(asn1Object3))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x0002DE44 File Offset: 0x0002CE44
		private Asn1Encodable GetCurrent(IEnumerator e)
		{
			Asn1Encodable asn1Encodable = (Asn1Encodable)e.Current;
			if (asn1Encodable == null)
			{
				return DerNull.Instance;
			}
			return asn1Encodable;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0002DE68 File Offset: 0x0002CE68
		protected internal void Sort()
		{
			if (this._set.Count < 2)
			{
				return;
			}
			Asn1Encodable[] array = new Asn1Encodable[this._set.Count];
			byte[][] array2 = new byte[this._set.Count][];
			for (int i = 0; i < this._set.Count; i++)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)this._set[i];
				array[i] = asn1Encodable;
				array2[i] = asn1Encodable.GetEncoded("DER");
			}
			Array.Sort(array2, array, new Asn1Set.DerComparer());
			for (int j = 0; j < this._set.Count; j++)
			{
				this._set[j] = array[j];
			}
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0002DF18 File Offset: 0x0002CF18
		protected internal void AddObject(Asn1Encodable obj)
		{
			this._set.Add(obj);
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x0002DF34 File Offset: 0x0002CF34
		public override string ToString()
		{
			return CollectionUtilities.ToString(this._set);
		}

		// Token: 0x04000770 RID: 1904
		private readonly IList _set;

		// Token: 0x020001C5 RID: 453
		private class Asn1SetParserImpl : Asn1SetParser, IAsn1Convertible
		{
			// Token: 0x06000B5A RID: 2906 RVA: 0x0002DF4C File Offset: 0x0002CF4C
			public Asn1SetParserImpl(Asn1Set outer)
			{
				this.outer = outer;
				this.max = outer.Count;
			}

			// Token: 0x06000B5B RID: 2907 RVA: 0x0002DF74 File Offset: 0x0002CF74
			public IAsn1Convertible ReadObject()
			{
				if (this.index == this.max)
				{
					return null;
				}
				Asn1Encodable asn1Encodable = this.outer[this.index++];
				if (asn1Encodable is Asn1Sequence)
				{
					return ((Asn1Sequence)asn1Encodable).Parser;
				}
				if (asn1Encodable is Asn1Set)
				{
					return ((Asn1Set)asn1Encodable).Parser;
				}
				return asn1Encodable;
			}

			// Token: 0x06000B5C RID: 2908 RVA: 0x0002DFD8 File Offset: 0x0002CFD8
			public virtual Asn1Object ToAsn1Object()
			{
				return this.outer;
			}

			// Token: 0x04000771 RID: 1905
			private readonly Asn1Set outer;

			// Token: 0x04000772 RID: 1906
			private readonly int max;

			// Token: 0x04000773 RID: 1907
			private int index;
		}

		// Token: 0x020001C6 RID: 454
		private class DerComparer : IComparer
		{
			// Token: 0x06000B5D RID: 2909 RVA: 0x0002DFEC File Offset: 0x0002CFEC
			public int Compare(object x, object y)
			{
				byte[] array = (byte[])x;
				byte[] array2 = (byte[])y;
				int num = Math.Min(array.Length, array2.Length);
				int num2 = 0;
				while (num2 != num)
				{
					byte b = array[num2];
					byte b2 = array2[num2];
					if (b != b2)
					{
						if (b >= b2)
						{
							return 1;
						}
						return -1;
					}
					else
					{
						num2++;
					}
				}
				if (array.Length > array2.Length)
				{
					if (!this.AllZeroesFrom(array, num))
					{
						return 1;
					}
					return 0;
				}
				else
				{
					if (array.Length >= array2.Length)
					{
						return 0;
					}
					if (!this.AllZeroesFrom(array2, num))
					{
						return -1;
					}
					return 0;
				}
			}

			// Token: 0x06000B5E RID: 2910 RVA: 0x0002E068 File Offset: 0x0002D068
			private bool AllZeroesFrom(byte[] bs, int pos)
			{
				while (pos < bs.Length)
				{
					if (bs[pos++] != 0)
					{
						return false;
					}
				}
				return true;
			}
		}
	}
}
