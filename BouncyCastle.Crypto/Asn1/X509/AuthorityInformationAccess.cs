using System;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200014D RID: 333
	public class AuthorityInformationAccess : Asn1Encodable
	{
		// Token: 0x06000818 RID: 2072 RVA: 0x00020CDC File Offset: 0x0001FCDC
		public static AuthorityInformationAccess GetInstance(object obj)
		{
			if (obj is AuthorityInformationAccess)
			{
				return (AuthorityInformationAccess)obj;
			}
			if (obj == null)
			{
				return null;
			}
			return new AuthorityInformationAccess(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00020D08 File Offset: 0x0001FD08
		private AuthorityInformationAccess(Asn1Sequence seq)
		{
			if (seq.Count < 1)
			{
				throw new ArgumentException("sequence may not be empty");
			}
			this.descriptions = new AccessDescription[seq.Count];
			for (int i = 0; i < seq.Count; i++)
			{
				this.descriptions[i] = AccessDescription.GetInstance(seq[i]);
			}
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x00020D68 File Offset: 0x0001FD68
		public AuthorityInformationAccess(AccessDescription description)
		{
			this.descriptions = new AccessDescription[] { description };
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00020D90 File Offset: 0x0001FD90
		public AuthorityInformationAccess(DerObjectIdentifier oid, GeneralName location)
			: this(new AccessDescription(oid, location))
		{
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00020DAC File Offset: 0x0001FDAC
		public AccessDescription[] GetAccessDescriptions()
		{
			return (AccessDescription[])this.descriptions.Clone();
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00020DCC File Offset: 0x0001FDCC
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(this.descriptions);
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00020DE4 File Offset: 0x0001FDE4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			string newLine = Platform.NewLine;
			stringBuilder.Append("AuthorityInformationAccess:");
			stringBuilder.Append(newLine);
			foreach (AccessDescription accessDescription in this.descriptions)
			{
				stringBuilder.Append("    ");
				stringBuilder.Append(accessDescription);
				stringBuilder.Append(newLine);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040005A5 RID: 1445
		private readonly AccessDescription[] descriptions;
	}
}
