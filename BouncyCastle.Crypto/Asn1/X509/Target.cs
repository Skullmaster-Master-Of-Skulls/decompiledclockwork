using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000175 RID: 373
	public class Target : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000957 RID: 2391 RVA: 0x00025BDC File Offset: 0x00024BDC
		public static Target GetInstance(object obj)
		{
			if (obj is Target)
			{
				return (Target)obj;
			}
			if (obj is Asn1TaggedObject)
			{
				return new Target((Asn1TaggedObject)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00025C28 File Offset: 0x00024C28
		private Target(Asn1TaggedObject tagObj)
		{
			switch (tagObj.TagNo)
			{
			case 0:
				this.targetName = GeneralName.GetInstance(tagObj, true);
				return;
			case 1:
				this.targetGroup = GeneralName.GetInstance(tagObj, true);
				return;
			default:
				throw new ArgumentException("unknown tag: " + tagObj.TagNo);
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x00025C88 File Offset: 0x00024C88
		public Target(Target.Choice type, GeneralName name)
			: this(new DerTaggedObject((int)type, name))
		{
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x00025CA4 File Offset: 0x00024CA4
		public virtual GeneralName TargetGroup
		{
			get
			{
				return this.targetGroup;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00025CB8 File Offset: 0x00024CB8
		public virtual GeneralName TargetName
		{
			get
			{
				return this.targetName;
			}
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x00025CCC File Offset: 0x00024CCC
		public override Asn1Object ToAsn1Object()
		{
			if (this.targetName != null)
			{
				return new DerTaggedObject(true, 0, this.targetName);
			}
			return new DerTaggedObject(true, 1, this.targetGroup);
		}

		// Token: 0x04000634 RID: 1588
		private readonly GeneralName targetName;

		// Token: 0x04000635 RID: 1589
		private readonly GeneralName targetGroup;

		// Token: 0x02000176 RID: 374
		public enum Choice
		{
			// Token: 0x04000637 RID: 1591
			Name,
			// Token: 0x04000638 RID: 1592
			Group
		}
	}
}
