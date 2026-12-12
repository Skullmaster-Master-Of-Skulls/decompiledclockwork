using System;
using System.IO;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001EB RID: 491
	public class DerExternal : Asn1Object
	{
		// Token: 0x06000C34 RID: 3124 RVA: 0x00030948 File Offset: 0x0002F948
		public DerExternal(Asn1EncodableVector vector)
		{
			int num = 0;
			Asn1Object asn1Object = DerExternal.GetObjFromVector(vector, num);
			if (asn1Object is DerObjectIdentifier)
			{
				this.directReference = (DerObjectIdentifier)asn1Object;
				num++;
				asn1Object = DerExternal.GetObjFromVector(vector, num);
			}
			if (asn1Object is DerInteger)
			{
				this.indirectReference = (DerInteger)asn1Object;
				num++;
				asn1Object = DerExternal.GetObjFromVector(vector, num);
			}
			if (!(asn1Object is Asn1TaggedObject))
			{
				this.dataValueDescriptor = asn1Object;
				num++;
				asn1Object = DerExternal.GetObjFromVector(vector, num);
			}
			if (vector.Count != num + 1)
			{
				throw new ArgumentException("input vector too large", "vector");
			}
			if (!(asn1Object is Asn1TaggedObject))
			{
				throw new ArgumentException("No tagged object found in vector. Structure doesn't seem to be of type External", "vector");
			}
			Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)asn1Object;
			this.Encoding = asn1TaggedObject.TagNo;
			if (this.encoding < 0 || this.encoding > 2)
			{
				throw new InvalidOperationException("invalid encoding value");
			}
			this.externalContent = asn1TaggedObject.GetObject();
		}

		// Token: 0x06000C35 RID: 3125 RVA: 0x00030A30 File Offset: 0x0002FA30
		public DerExternal(DerObjectIdentifier directReference, DerInteger indirectReference, Asn1Object dataValueDescriptor, DerTaggedObject externalData)
			: this(directReference, indirectReference, dataValueDescriptor, externalData.TagNo, externalData.ToAsn1Object())
		{
		}

		// Token: 0x06000C36 RID: 3126 RVA: 0x00030A54 File Offset: 0x0002FA54
		public DerExternal(DerObjectIdentifier directReference, DerInteger indirectReference, Asn1Object dataValueDescriptor, int encoding, Asn1Object externalData)
		{
			this.DirectReference = directReference;
			this.IndirectReference = indirectReference;
			this.DataValueDescriptor = dataValueDescriptor;
			this.Encoding = encoding;
			this.ExternalContent = externalData.ToAsn1Object();
		}

		// Token: 0x06000C37 RID: 3127 RVA: 0x00030A94 File Offset: 0x0002FA94
		internal override void Encode(DerOutputStream derOut)
		{
			MemoryStream memoryStream = new MemoryStream();
			DerExternal.WriteEncodable(memoryStream, this.directReference);
			DerExternal.WriteEncodable(memoryStream, this.indirectReference);
			DerExternal.WriteEncodable(memoryStream, this.dataValueDescriptor);
			DerExternal.WriteEncodable(memoryStream, new DerTaggedObject(8, this.externalContent));
			derOut.WriteEncoded(32, 8, memoryStream.ToArray());
		}

		// Token: 0x06000C38 RID: 3128 RVA: 0x00030AEC File Offset: 0x0002FAEC
		protected override int Asn1GetHashCode()
		{
			int num = this.externalContent.GetHashCode();
			if (this.directReference != null)
			{
				num ^= this.directReference.GetHashCode();
			}
			if (this.indirectReference != null)
			{
				num ^= this.indirectReference.GetHashCode();
			}
			if (this.dataValueDescriptor != null)
			{
				num ^= this.dataValueDescriptor.GetHashCode();
			}
			return num;
		}

		// Token: 0x06000C39 RID: 3129 RVA: 0x00030B48 File Offset: 0x0002FB48
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			if (this == asn1Object)
			{
				return true;
			}
			DerExternal derExternal = asn1Object as DerExternal;
			return derExternal != null && (object.Equals(this.directReference, derExternal.directReference) && object.Equals(this.indirectReference, derExternal.indirectReference) && object.Equals(this.dataValueDescriptor, derExternal.dataValueDescriptor)) && this.externalContent.Equals(derExternal.externalContent);
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x06000C3A RID: 3130 RVA: 0x00030BB4 File Offset: 0x0002FBB4
		// (set) Token: 0x06000C3B RID: 3131 RVA: 0x00030BC8 File Offset: 0x0002FBC8
		public Asn1Object DataValueDescriptor
		{
			get
			{
				return this.dataValueDescriptor;
			}
			set
			{
				this.dataValueDescriptor = value;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x00030BDC File Offset: 0x0002FBDC
		// (set) Token: 0x06000C3D RID: 3133 RVA: 0x00030BF0 File Offset: 0x0002FBF0
		public DerObjectIdentifier DirectReference
		{
			get
			{
				return this.directReference;
			}
			set
			{
				this.directReference = value;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000C3E RID: 3134 RVA: 0x00030C04 File Offset: 0x0002FC04
		// (set) Token: 0x06000C3F RID: 3135 RVA: 0x00030C18 File Offset: 0x0002FC18
		public int Encoding
		{
			get
			{
				return this.encoding;
			}
			set
			{
				if (this.encoding < 0 || this.encoding > 2)
				{
					throw new InvalidOperationException("invalid encoding value: " + this.encoding);
				}
				this.encoding = value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000C40 RID: 3136 RVA: 0x00030C5C File Offset: 0x0002FC5C
		// (set) Token: 0x06000C41 RID: 3137 RVA: 0x00030C70 File Offset: 0x0002FC70
		public Asn1Object ExternalContent
		{
			get
			{
				return this.externalContent;
			}
			set
			{
				this.externalContent = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000C42 RID: 3138 RVA: 0x00030C84 File Offset: 0x0002FC84
		// (set) Token: 0x06000C43 RID: 3139 RVA: 0x00030C98 File Offset: 0x0002FC98
		public DerInteger IndirectReference
		{
			get
			{
				return this.indirectReference;
			}
			set
			{
				this.indirectReference = value;
			}
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x00030CAC File Offset: 0x0002FCAC
		private static Asn1Object GetObjFromVector(Asn1EncodableVector v, int index)
		{
			if (v.Count <= index)
			{
				throw new ArgumentException("too few objects in input vector", "v");
			}
			return v[index].ToAsn1Object();
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00030CE0 File Offset: 0x0002FCE0
		private static void WriteEncodable(MemoryStream ms, Asn1Encodable e)
		{
			if (e != null)
			{
				byte[] derEncoded = e.GetDerEncoded();
				ms.Write(derEncoded, 0, derEncoded.Length);
			}
		}

		// Token: 0x040007BF RID: 1983
		private DerObjectIdentifier directReference;

		// Token: 0x040007C0 RID: 1984
		private DerInteger indirectReference;

		// Token: 0x040007C1 RID: 1985
		private Asn1Object dataValueDescriptor;

		// Token: 0x040007C2 RID: 1986
		private int encoding;

		// Token: 0x040007C3 RID: 1987
		private Asn1Object externalContent;
	}
}
