using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000009 RID: 9
	public class CAKeyUpdAnnContent : Asn1Encodable
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002640 File Offset: 0x00001640
		private CAKeyUpdAnnContent(Asn1Sequence seq)
		{
			this.oldWithNew = CmpCertificate.GetInstance(seq[0]);
			this.newWithOld = CmpCertificate.GetInstance(seq[1]);
			this.newWithNew = CmpCertificate.GetInstance(seq[2]);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x0000268C File Offset: 0x0000168C
		public static CAKeyUpdAnnContent GetInstance(object obj)
		{
			if (obj is CAKeyUpdAnnContent)
			{
				return (CAKeyUpdAnnContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CAKeyUpdAnnContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000026D8 File Offset: 0x000016D8
		public virtual CmpCertificate OldWithNew
		{
			get
			{
				return this.oldWithNew;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000026EC File Offset: 0x000016EC
		public virtual CmpCertificate NewWithOld
		{
			get
			{
				return this.newWithOld;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002700 File Offset: 0x00001700
		public virtual CmpCertificate NewWithNew
		{
			get
			{
				return this.newWithNew;
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002714 File Offset: 0x00001714
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.oldWithNew, this.newWithOld, this.newWithNew });
		}

		// Token: 0x0400001A RID: 26
		private readonly CmpCertificate oldWithNew;

		// Token: 0x0400001B RID: 27
		private readonly CmpCertificate newWithOld;

		// Token: 0x0400001C RID: 28
		private readonly CmpCertificate newWithNew;
	}
}
