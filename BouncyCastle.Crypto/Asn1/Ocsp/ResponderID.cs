using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Ocsp
{
	// Token: 0x020000D2 RID: 210
	public class ResponderID : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x00015EAC File Offset: 0x00014EAC
		public static ResponderID GetInstance(object obj)
		{
			if (obj == null || obj is ResponderID)
			{
				return (ResponderID)obj;
			}
			if (obj is DerOctetString)
			{
				return new ResponderID((DerOctetString)obj);
			}
			if (!(obj is Asn1TaggedObject))
			{
				return new ResponderID(X509Name.GetInstance(obj));
			}
			Asn1TaggedObject asn1TaggedObject = (Asn1TaggedObject)obj;
			if (asn1TaggedObject.TagNo == 1)
			{
				return new ResponderID(X509Name.GetInstance(asn1TaggedObject, true));
			}
			return new ResponderID(Asn1OctetString.GetInstance(asn1TaggedObject, true));
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00015F1C File Offset: 0x00014F1C
		public ResponderID(Asn1OctetString id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this.id = id;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00015F44 File Offset: 0x00014F44
		public ResponderID(X509Name id)
		{
			if (id == null)
			{
				throw new ArgumentNullException("id");
			}
			this.id = id;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00015F6C File Offset: 0x00014F6C
		public static ResponderID GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return ResponderID.GetInstance(obj.GetObject());
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00015F84 File Offset: 0x00014F84
		public virtual byte[] GetKeyHash()
		{
			if (this.id is Asn1OctetString)
			{
				return ((Asn1OctetString)this.id).GetOctets();
			}
			return null;
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x00015FB0 File Offset: 0x00014FB0
		public virtual X509Name Name
		{
			get
			{
				if (this.id is Asn1OctetString)
				{
					return null;
				}
				return X509Name.GetInstance(this.id);
			}
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00015FD8 File Offset: 0x00014FD8
		public override Asn1Object ToAsn1Object()
		{
			if (this.id is Asn1OctetString)
			{
				return new DerTaggedObject(true, 2, this.id);
			}
			return new DerTaggedObject(true, 1, this.id);
		}

		// Token: 0x0400037F RID: 895
		private readonly Asn1Encodable id;
	}
}
