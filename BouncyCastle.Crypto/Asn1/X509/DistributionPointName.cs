using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200015B RID: 347
	public class DistributionPointName : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x0600088C RID: 2188 RVA: 0x000227FC File Offset: 0x000217FC
		public static DistributionPointName GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return DistributionPointName.GetInstance(Asn1TaggedObject.GetInstance(obj, true));
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00022818 File Offset: 0x00021818
		public static DistributionPointName GetInstance(object obj)
		{
			if (obj == null || obj is DistributionPointName)
			{
				return (DistributionPointName)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new DistributionPointName((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x00022868 File Offset: 0x00021868
		public DistributionPointName(int type, Asn1Encodable name)
		{
			this.type = type;
			this.name = name;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x0002288C File Offset: 0x0002188C
		public DistributionPointName(GeneralNames name)
			: this(0, name)
		{
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x000228A4 File Offset: 0x000218A4
		public int PointType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x000228B8 File Offset: 0x000218B8
		public Asn1Encodable Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000228CC File Offset: 0x000218CC
		public DistributionPointName(Asn1TaggedObject obj)
		{
			this.type = obj.TagNo;
			if (this.type == 0)
			{
				this.name = GeneralNames.GetInstance(obj, false);
				return;
			}
			this.name = Asn1Set.GetInstance(obj, false);
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00022910 File Offset: 0x00021910
		public override Asn1Object ToAsn1Object()
		{
			return new DerTaggedObject(false, this.type, this.name);
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00022930 File Offset: 0x00021930
		public override string ToString()
		{
			string newLine = Platform.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DistributionPointName: [");
			stringBuilder.Append(newLine);
			if (this.type == 0)
			{
				this.appendObject(stringBuilder, newLine, "fullName", this.name.ToString());
			}
			else
			{
				this.appendObject(stringBuilder, newLine, "nameRelativeToCRLIssuer", this.name.ToString());
			}
			stringBuilder.Append("]");
			stringBuilder.Append(newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x000229B4 File Offset: 0x000219B4
		private void appendObject(StringBuilder buf, string sep, string name, string val)
		{
			string text = "    ";
			buf.Append(text);
			buf.Append(name);
			buf.Append(":");
			buf.Append(sep);
			buf.Append(text);
			buf.Append(text);
			buf.Append(val);
			buf.Append(sep);
		}

		// Token: 0x040005CD RID: 1485
		public const int FullName = 0;

		// Token: 0x040005CE RID: 1486
		public const int NameRelativeToCrlIssuer = 1;

		// Token: 0x040005CF RID: 1487
		internal readonly Asn1Encodable name;

		// Token: 0x040005D0 RID: 1488
		internal readonly int type;
	}
}
