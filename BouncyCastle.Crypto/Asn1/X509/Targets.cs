using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000178 RID: 376
	public class Targets : Asn1Encodable
	{
		// Token: 0x06000963 RID: 2403 RVA: 0x00025E00 File Offset: 0x00024E00
		public static Targets GetInstance(object obj)
		{
			if (obj is Targets)
			{
				return (Targets)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Targets((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00025E4C File Offset: 0x00024E4C
		private Targets(Asn1Sequence targets)
		{
			this.targets = targets;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00025E68 File Offset: 0x00024E68
		public Targets(Target[] targets)
		{
			this.targets = new DerSequence(targets);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00025E88 File Offset: 0x00024E88
		public virtual Target[] GetTargets()
		{
			Target[] array = new Target[this.targets.Count];
			for (int i = 0; i < this.targets.Count; i++)
			{
				array[i] = Target.GetInstance(this.targets[i]);
			}
			return array;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00025ED4 File Offset: 0x00024ED4
		public override Asn1Object ToAsn1Object()
		{
			return this.targets;
		}

		// Token: 0x0400063A RID: 1594
		private readonly Asn1Sequence targets;
	}
}
