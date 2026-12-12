using System;
using System.Collections;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001B5 RID: 437
	public class Asn1EncodableVector : IEnumerable
	{
		// Token: 0x06000AEA RID: 2794 RVA: 0x0002C88C File Offset: 0x0002B88C
		public static Asn1EncodableVector FromEnumerable(IEnumerable e)
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			foreach (object obj in e)
			{
				Asn1Encodable asn1Encodable = (Asn1Encodable)obj;
				asn1EncodableVector.Add(new Asn1Encodable[] { asn1Encodable });
			}
			return asn1EncodableVector;
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x0002C908 File Offset: 0x0002B908
		public Asn1EncodableVector(params Asn1Encodable[] v)
		{
			this.Add(v);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x0002C930 File Offset: 0x0002B930
		public void Add(params Asn1Encodable[] objs)
		{
			foreach (Asn1Encodable asn1Encodable in objs)
			{
				this.v.Add(asn1Encodable);
			}
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x0002C960 File Offset: 0x0002B960
		public void AddOptional(params Asn1Encodable[] objs)
		{
			if (objs != null)
			{
				foreach (Asn1Encodable asn1Encodable in objs)
				{
					if (asn1Encodable != null)
					{
						this.v.Add(asn1Encodable);
					}
				}
			}
		}

		// Token: 0x170002A2 RID: 674
		public Asn1Encodable this[int index]
		{
			get
			{
				return (Asn1Encodable)this.v[index];
			}
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x0002C9B4 File Offset: 0x0002B9B4
		[Obsolete("Use 'object[index]' syntax instead")]
		public Asn1Encodable Get(int index)
		{
			return this[index];
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x0002C9C8 File Offset: 0x0002B9C8
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.v.Count;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000AF1 RID: 2801 RVA: 0x0002C9E0 File Offset: 0x0002B9E0
		public int Count
		{
			get
			{
				return this.v.Count;
			}
		}

		// Token: 0x06000AF2 RID: 2802 RVA: 0x0002C9F8 File Offset: 0x0002B9F8
		public IEnumerator GetEnumerator()
		{
			return this.v.GetEnumerator();
		}

		// Token: 0x04000766 RID: 1894
		private IList v = Platform.CreateArrayList();
	}
}
