using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000023 RID: 35
	public class PkiFreeText : Asn1Encodable
	{
		// Token: 0x060000B8 RID: 184 RVA: 0x000047AC File Offset: 0x000037AC
		public static PkiFreeText GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return PkiFreeText.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x000047C8 File Offset: 0x000037C8
		public static PkiFreeText GetInstance(object obj)
		{
			if (obj is PkiFreeText)
			{
				return (PkiFreeText)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PkiFreeText((Asn1Sequence)obj);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004814 File Offset: 0x00003814
		public PkiFreeText(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				if (!(obj is DerUtf8String))
				{
					throw new ArgumentException("attempt to insert non UTF8 STRING into PkiFreeText");
				}
			}
			this.strings = seq;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004888 File Offset: 0x00003888
		public PkiFreeText(DerUtf8String p)
		{
			this.strings = new DerSequence(p);
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000048A8 File Offset: 0x000038A8
		[Obsolete("Use 'Count' property instead")]
		public int Size
		{
			get
			{
				return this.strings.Count;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000BD RID: 189 RVA: 0x000048C0 File Offset: 0x000038C0
		public int Count
		{
			get
			{
				return this.strings.Count;
			}
		}

		// Token: 0x17000028 RID: 40
		public DerUtf8String this[int index]
		{
			get
			{
				return (DerUtf8String)this.strings[index];
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x000048F8 File Offset: 0x000038F8
		[Obsolete("Use 'object[index]' syntax instead")]
		public DerUtf8String GetStringAt(int index)
		{
			return this[index];
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0000490C File Offset: 0x0000390C
		public override Asn1Object ToAsn1Object()
		{
			return this.strings;
		}

		// Token: 0x04000099 RID: 153
		internal Asn1Sequence strings;
	}
}
