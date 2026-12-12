using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200015F RID: 351
	public class GeneralNames : Asn1Encodable
	{
		// Token: 0x060008B9 RID: 2233 RVA: 0x00023508 File Offset: 0x00022508
		public static GeneralNames GetInstance(object obj)
		{
			if (obj == null || obj is GeneralNames)
			{
				return (GeneralNames)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new GeneralNames((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00023558 File Offset: 0x00022558
		public static GeneralNames GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return GeneralNames.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00023574 File Offset: 0x00022574
		public GeneralNames(GeneralName name)
		{
			this.names = new GeneralName[] { name };
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0002359C File Offset: 0x0002259C
		public GeneralNames(GeneralName[] names)
		{
			this.names = (GeneralName[])names.Clone();
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x000235C0 File Offset: 0x000225C0
		private GeneralNames(Asn1Sequence seq)
		{
			this.names = new GeneralName[seq.Count];
			for (int num = 0; num != seq.Count; num++)
			{
				this.names[num] = GeneralName.GetInstance(seq[num]);
			}
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x0002360C File Offset: 0x0002260C
		public GeneralName[] GetNames()
		{
			return (GeneralName[])this.names.Clone();
		}

		// Token: 0x060008BF RID: 2239 RVA: 0x0002362C File Offset: 0x0002262C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(this.names);
		}

		// Token: 0x060008C0 RID: 2240 RVA: 0x00023644 File Offset: 0x00022644
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Platform.NewLine;
			stringBuilder.Append("GeneralNames:");
			stringBuilder.Append(newLine);
			foreach (GeneralName generalName in this.names)
			{
				stringBuilder.Append("    ");
				stringBuilder.Append(generalName);
				stringBuilder.Append(newLine);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040005E1 RID: 1505
		private readonly GeneralName[] names;
	}
}
