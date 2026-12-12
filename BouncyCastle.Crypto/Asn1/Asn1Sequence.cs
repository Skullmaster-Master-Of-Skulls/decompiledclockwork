using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001C0 RID: 448
	public abstract class Asn1Sequence : Asn1Object, IEnumerable
	{
		// Token: 0x06000B35 RID: 2869 RVA: 0x0002D6B8 File Offset: 0x0002C6B8
		public static Asn1Sequence GetInstance(object obj)
		{
			if (obj == null || obj is Asn1Sequence)
			{
				return (Asn1Sequence)obj;
			}
			if (obj is Asn1SequenceParser)
			{
				return Asn1Sequence.GetInstance(((Asn1SequenceParser)obj).ToAsn1Object());
			}
			if (obj is byte[])
			{
				try
				{
					return Asn1Sequence.GetInstance(Asn1Object.FromByteArray((byte[])obj));
				}
				catch (IOException ex)
				{
					throw new ArgumentException("failed to construct sequence from byte[]: " + ex.Message);
				}
			}
			if (obj is Asn1Encodable)
			{
				Asn1Object asn1Object = ((Asn1Encodable)obj).ToAsn1Object();
				if (asn1Object is Asn1Sequence)
				{
					return (Asn1Sequence)asn1Object;
				}
			}
			throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0002D780 File Offset: 0x0002C780
		public static Asn1Sequence GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			Asn1Object @object = obj.GetObject();
			if (explicitly)
			{
				if (!obj.IsExplicit())
				{
					throw new ArgumentException("object implicit - explicit expected.");
				}
				return (Asn1Sequence)@object;
			}
			else if (obj.IsExplicit())
			{
				if (obj is BerTaggedObject)
				{
					return new BerSequence(@object);
				}
				return new DerSequence(@object);
			}
			else
			{
				if (@object is Asn1Sequence)
				{
					return (Asn1Sequence)@object;
				}
				throw new ArgumentException("Unknown object in GetInstance: " + Platform.GetTypeName(obj), "obj");
			}
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0002D7F8 File Offset: 0x0002C7F8
		protected internal Asn1Sequence(int capacity)
		{
			this.seq = Platform.CreateArrayList(capacity);
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0002D818 File Offset: 0x0002C818
		public virtual IEnumerator GetEnumerator()
		{
			return this.seq.GetEnumerator();
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0002D830 File Offset: 0x0002C830
		[Obsolete("Use GetEnumerator() instead")]
		public IEnumerator GetObjects()
		{
			return this.GetEnumerator();
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000B3A RID: 2874 RVA: 0x0002D844 File Offset: 0x0002C844
		public virtual Asn1SequenceParser Parser
		{
			get
			{
				return new Asn1Sequence.Asn1SequenceParserImpl(this);
			}
		}

		// Token: 0x170002AD RID: 685
		public virtual Asn1Encodable this[int index]
		{
			get
			{
				return (Asn1Encodable)this.seq[index];
			}
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0002D878 File Offset: 0x0002C878
		[Obsolete("Use 'object[index]' syntax instead")]
		public Asn1Encodable GetObjectAt(int index)
		{
			return this[index];
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000B3D RID: 2877 RVA: 0x0002D88C File Offset: 0x0002C88C
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x0002D8A0 File Offset: 0x0002C8A0
		public virtual int Count
		{
			get
			{
				return this.seq.Count;
			}
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0002D8B8 File Offset: 0x0002C8B8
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

		// Token: 0x06000B40 RID: 2880 RVA: 0x0002D934 File Offset: 0x0002C934
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			Asn1Sequence asn1Sequence = asn1Object as Asn1Sequence;
			if (asn1Sequence == null)
			{
				return false;
			}
			if (this.Count != asn1Sequence.Count)
			{
				return false;
			}
			IEnumerator enumerator = this.GetEnumerator();
			IEnumerator enumerator2 = asn1Sequence.GetEnumerator();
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

		// Token: 0x06000B41 RID: 2881 RVA: 0x0002D9A8 File Offset: 0x0002C9A8
		private Asn1Encodable GetCurrent(IEnumerator e)
		{
			Asn1Encodable asn1Encodable = (Asn1Encodable)e.Current;
			if (asn1Encodable == null)
			{
				return DerNull.Instance;
			}
			return asn1Encodable;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0002D9CC File Offset: 0x0002C9CC
		protected internal void AddObject(Asn1Encodable obj)
		{
			this.seq.Add(obj);
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0002D9E8 File Offset: 0x0002C9E8
		public override string ToString()
		{
			return CollectionUtilities.ToString(this.seq);
		}

		// Token: 0x0400076C RID: 1900
		private readonly IList seq;

		// Token: 0x020001C2 RID: 450
		private class Asn1SequenceParserImpl : Asn1SequenceParser, IAsn1Convertible
		{
			// Token: 0x06000B45 RID: 2885 RVA: 0x0002DA00 File Offset: 0x0002CA00
			public Asn1SequenceParserImpl(Asn1Sequence outer)
			{
				this.outer = outer;
				this.max = outer.Count;
			}

			// Token: 0x06000B46 RID: 2886 RVA: 0x0002DA28 File Offset: 0x0002CA28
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

			// Token: 0x06000B47 RID: 2887 RVA: 0x0002DA8C File Offset: 0x0002CA8C
			public Asn1Object ToAsn1Object()
			{
				return this.outer;
			}

			// Token: 0x0400076D RID: 1901
			private readonly Asn1Sequence outer;

			// Token: 0x0400076E RID: 1902
			private readonly int max;

			// Token: 0x0400076F RID: 1903
			private int index;
		}
	}
}
