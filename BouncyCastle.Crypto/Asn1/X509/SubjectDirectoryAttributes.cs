using System;
using System.Collections;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000172 RID: 370
	public class SubjectDirectoryAttributes : Asn1Encodable
	{
		// Token: 0x0600093E RID: 2366 RVA: 0x00025740 File Offset: 0x00024740
		public static SubjectDirectoryAttributes GetInstance(object obj)
		{
			if (obj == null || obj is SubjectDirectoryAttributes)
			{
				return (SubjectDirectoryAttributes)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new SubjectDirectoryAttributes((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00025790 File Offset: 0x00024790
		private SubjectDirectoryAttributes(Asn1Sequence seq)
		{
			this.attributes = Platform.CreateArrayList();
			foreach (object obj in seq)
			{
				Asn1Sequence instance = Asn1Sequence.GetInstance(obj);
				this.attributes.Add(AttributeX509.GetInstance(instance));
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00025810 File Offset: 0x00024810
		[Obsolete]
		public SubjectDirectoryAttributes(ArrayList attributes)
			: this(attributes)
		{
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00025824 File Offset: 0x00024824
		public SubjectDirectoryAttributes(IList attributes)
		{
			this.attributes = Platform.CreateArrayList(attributes);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00025844 File Offset: 0x00024844
		public override Asn1Object ToAsn1Object()
		{
			AttributeX509[] array = new AttributeX509[this.attributes.Count];
			for (int i = 0; i < this.attributes.Count; i++)
			{
				array[i] = (AttributeX509)this.attributes[i];
			}
			return new DerSequence(array);
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000943 RID: 2371 RVA: 0x00025894 File Offset: 0x00024894
		public IEnumerable Attributes
		{
			get
			{
				return new EnumerableProxy(this.attributes);
			}
		}

		// Token: 0x04000630 RID: 1584
		private readonly IList attributes;
	}
}
