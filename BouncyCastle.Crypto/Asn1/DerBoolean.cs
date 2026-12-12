using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1
{
	// Token: 0x020001EA RID: 490
	public class DerBoolean : Asn1Object
	{
		// Token: 0x06000C28 RID: 3112 RVA: 0x00030758 File Offset: 0x0002F758
		public static DerBoolean GetInstance(object obj)
		{
			if (obj == null || obj is DerBoolean)
			{
				return (DerBoolean)obj;
			}
			throw new ArgumentException("illegal object in GetInstance: " + Platform.GetTypeName(obj));
		}

		// Token: 0x06000C29 RID: 3113 RVA: 0x0003078C File Offset: 0x0002F78C
		public static DerBoolean GetInstance(bool value)
		{
			if (!value)
			{
				return DerBoolean.False;
			}
			return DerBoolean.True;
		}

		// Token: 0x06000C2A RID: 3114 RVA: 0x000307A8 File Offset: 0x0002F7A8
		public static DerBoolean GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			Asn1Object @object = obj.GetObject();
			if (isExplicit || @object is DerBoolean)
			{
				return DerBoolean.GetInstance(@object);
			}
			return DerBoolean.FromOctetString(((Asn1OctetString)@object).GetOctets());
		}

		// Token: 0x06000C2B RID: 3115 RVA: 0x000307E0 File Offset: 0x0002F7E0
		public DerBoolean(byte[] val)
		{
			if (val.Length != 1)
			{
				throw new ArgumentException("byte value should have 1 byte in it", "val");
			}
			this.value = val[0];
		}

		// Token: 0x06000C2C RID: 3116 RVA: 0x00030814 File Offset: 0x0002F814
		private DerBoolean(bool value)
		{
			this.value = (value ? byte.MaxValue : 0);
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00030838 File Offset: 0x0002F838
		public bool IsTrue
		{
			get
			{
				return this.value != 0;
			}
		}

		// Token: 0x06000C2E RID: 3118 RVA: 0x00030854 File Offset: 0x0002F854
		internal override void Encode(DerOutputStream derOut)
		{
			derOut.WriteEncoded(1, new byte[] { this.value });
		}

		// Token: 0x06000C2F RID: 3119 RVA: 0x0003087C File Offset: 0x0002F87C
		protected override bool Asn1Equals(Asn1Object asn1Object)
		{
			DerBoolean derBoolean = asn1Object as DerBoolean;
			return derBoolean != null && this.IsTrue == derBoolean.IsTrue;
		}

		// Token: 0x06000C30 RID: 3120 RVA: 0x000308A4 File Offset: 0x0002F8A4
		protected override int Asn1GetHashCode()
		{
			return this.IsTrue.GetHashCode();
		}

		// Token: 0x06000C31 RID: 3121 RVA: 0x000308C0 File Offset: 0x0002F8C0
		public override string ToString()
		{
			if (!this.IsTrue)
			{
				return "FALSE";
			}
			return "TRUE";
		}

		// Token: 0x06000C32 RID: 3122 RVA: 0x000308E0 File Offset: 0x0002F8E0
		internal static DerBoolean FromOctetString(byte[] value)
		{
			if (value.Length != 1)
			{
				throw new ArgumentException("BOOLEAN value should have 1 byte in it", "value");
			}
			byte b = value[0];
			if (b == 0)
			{
				return DerBoolean.False;
			}
			if (b != 255)
			{
				return new DerBoolean(value);
			}
			return DerBoolean.True;
		}

		// Token: 0x040007BC RID: 1980
		private readonly byte value;

		// Token: 0x040007BD RID: 1981
		public static readonly DerBoolean False = new DerBoolean(false);

		// Token: 0x040007BE RID: 1982
		public static readonly DerBoolean True = new DerBoolean(true);
	}
}
