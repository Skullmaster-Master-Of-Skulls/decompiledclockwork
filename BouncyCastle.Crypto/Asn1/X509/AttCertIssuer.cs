using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000148 RID: 328
	public class AttCertIssuer : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060007EF RID: 2031 RVA: 0x00020518 File Offset: 0x0001F518
		public static AttCertIssuer GetInstance(object obj)
		{
			if (obj is AttCertIssuer)
			{
				return (AttCertIssuer)obj;
			}
			if (obj is V2Form)
			{
				return new AttCertIssuer(V2Form.GetInstance(obj));
			}
			if (obj is GeneralNames)
			{
				return new AttCertIssuer((GeneralNames)obj);
			}
			if (obj is Asn1TaggedObject)
			{
				return new AttCertIssuer(V2Form.GetInstance((Asn1TaggedObject)obj, false));
			}
			if (obj is Asn1Sequence)
			{
				return new AttCertIssuer(GeneralNames.GetInstance(obj));
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x000205A4 File Offset: 0x0001F5A4
		public static AttCertIssuer GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return AttCertIssuer.GetInstance(obj.GetObject());
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x000205BC File Offset: 0x0001F5BC
		public AttCertIssuer(GeneralNames names)
		{
			this.obj = names;
			this.choiceObj = this.obj.ToAsn1Object();
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x000205E8 File Offset: 0x0001F5E8
		public AttCertIssuer(V2Form v2Form)
		{
			this.obj = v2Form;
			this.choiceObj = new DerTaggedObject(false, 0, this.obj);
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00020618 File Offset: 0x0001F618
		public Asn1Encodable Issuer
		{
			get
			{
				return this.obj;
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x0002062C File Offset: 0x0001F62C
		public override Asn1Object ToAsn1Object()
		{
			return this.choiceObj;
		}

		// Token: 0x04000594 RID: 1428
		internal readonly Asn1Encodable obj;

		// Token: 0x04000595 RID: 1429
		internal readonly Asn1Object choiceObj;
	}
}
