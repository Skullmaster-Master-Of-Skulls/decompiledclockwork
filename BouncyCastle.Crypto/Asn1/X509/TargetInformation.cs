using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000177 RID: 375
	public class TargetInformation : Asn1Encodable
	{
		// Token: 0x0600095D RID: 2397 RVA: 0x00025CFC File Offset: 0x00024CFC
		public static TargetInformation GetInstance(object obj)
		{
			if (obj is TargetInformation)
			{
				return (TargetInformation)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new TargetInformation((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00025D48 File Offset: 0x00024D48
		private TargetInformation(Asn1Sequence targets)
		{
			this.targets = targets;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00025D64 File Offset: 0x00024D64
		public virtual Targets[] GetTargetsObjects()
		{
			Targets[] array = new Targets[this.targets.Count];
			for (int i = 0; i < this.targets.Count; i++)
			{
				array[i] = Targets.GetInstance(this.targets[i]);
			}
			return array;
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00025DB0 File Offset: 0x00024DB0
		public TargetInformation(Targets targets)
		{
			this.targets = new DerSequence(targets);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00025DD0 File Offset: 0x00024DD0
		public TargetInformation(Target[] targets)
			: this(new Targets(targets))
		{
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00025DEC File Offset: 0x00024DEC
		public override Asn1Object ToAsn1Object()
		{
			return this.targets;
		}

		// Token: 0x04000639 RID: 1593
		private readonly Asn1Sequence targets;
	}
}
