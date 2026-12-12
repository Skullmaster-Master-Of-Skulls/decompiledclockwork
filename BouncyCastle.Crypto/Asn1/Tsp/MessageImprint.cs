using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Tsp
{
	// Token: 0x02000134 RID: 308
	public class MessageImprint : Asn1Encodable
	{
		// Token: 0x0600075D RID: 1885 RVA: 0x0001D9D8 File Offset: 0x0001C9D8
		public static MessageImprint GetInstance(object o)
		{
			if (o == null || o is MessageImprint)
			{
				return (MessageImprint)o;
			}
			if (o is Asn1Sequence)
			{
				return new MessageImprint((Asn1Sequence)o);
			}
			throw new ArgumentException("Unknown object in 'MessageImprint' factory: " + Platform.GetTypeName(o));
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x0001DA20 File Offset: 0x0001CA20
		private MessageImprint(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.hashAlgorithm = AlgorithmIdentifier.GetInstance(seq[0]);
			this.hashedMessage = Asn1OctetString.GetInstance(seq[1]).GetOctets();
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x0001DA78 File Offset: 0x0001CA78
		public MessageImprint(AlgorithmIdentifier hashAlgorithm, byte[] hashedMessage)
		{
			this.hashAlgorithm = hashAlgorithm;
			this.hashedMessage = hashedMessage;
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x0001DA9C File Offset: 0x0001CA9C
		public AlgorithmIdentifier HashAlgorithm
		{
			get
			{
				return this.hashAlgorithm;
			}
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0001DAB0 File Offset: 0x0001CAB0
		public byte[] GetHashedMessage()
		{
			return this.hashedMessage;
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0001DAC4 File Offset: 0x0001CAC4
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.hashAlgorithm,
				new DerOctetString(this.hashedMessage)
			});
		}

		// Token: 0x0400054D RID: 1357
		private readonly AlgorithmIdentifier hashAlgorithm;

		// Token: 0x0400054E RID: 1358
		private readonly byte[] hashedMessage;
	}
}
