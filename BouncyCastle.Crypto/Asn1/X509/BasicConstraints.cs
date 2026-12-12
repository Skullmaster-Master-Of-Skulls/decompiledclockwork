using System;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200014F RID: 335
	public class BasicConstraints : Asn1Encodable
	{
		// Token: 0x0600082C RID: 2092 RVA: 0x000211FC File Offset: 0x000201FC
		public static BasicConstraints GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return BasicConstraints.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x00021218 File Offset: 0x00020218
		public static BasicConstraints GetInstance(object obj)
		{
			if (obj == null || obj is BasicConstraints)
			{
				return (BasicConstraints)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new BasicConstraints((Asn1Sequence)obj);
			}
			if (obj is X509Extension)
			{
				return BasicConstraints.GetInstance(X509Extension.ConvertValueToObject((X509Extension)obj));
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600082E RID: 2094 RVA: 0x00021280 File Offset: 0x00020280
		private BasicConstraints(Asn1Sequence seq)
		{
			if (seq.Count > 0)
			{
				if (seq[0] is DerBoolean)
				{
					this.cA = DerBoolean.GetInstance(seq[0]);
				}
				else
				{
					this.pathLenConstraint = DerInteger.GetInstance(seq[0]);
				}
				if (seq.Count > 1)
				{
					if (this.cA == null)
					{
						throw new ArgumentException("wrong sequence in constructor", "seq");
					}
					this.pathLenConstraint = DerInteger.GetInstance(seq[1]);
				}
			}
		}

		// Token: 0x0600082F RID: 2095 RVA: 0x00021304 File Offset: 0x00020304
		public BasicConstraints(bool cA)
		{
			if (cA)
			{
				this.cA = DerBoolean.True;
			}
		}

		// Token: 0x06000830 RID: 2096 RVA: 0x00021328 File Offset: 0x00020328
		public BasicConstraints(int pathLenConstraint)
		{
			this.cA = DerBoolean.True;
			this.pathLenConstraint = new DerInteger(pathLenConstraint);
		}

		// Token: 0x06000831 RID: 2097 RVA: 0x00021354 File Offset: 0x00020354
		public bool IsCA()
		{
			return this.cA != null && this.cA.IsTrue;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000832 RID: 2098 RVA: 0x00021378 File Offset: 0x00020378
		public BigInteger PathLenConstraint
		{
			get
			{
				if (this.pathLenConstraint != null)
				{
					return this.pathLenConstraint.Value;
				}
				return null;
			}
		}

		// Token: 0x06000833 RID: 2099 RVA: 0x0002139C File Offset: 0x0002039C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.cA != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.cA });
			}
			if (this.pathLenConstraint != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[] { this.pathLenConstraint });
			}
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x000213FC File Offset: 0x000203FC
		public override string ToString()
		{
			if (this.pathLenConstraint == null)
			{
				return "BasicConstraints: isCa(" + this.IsCA() + ")";
			}
			return string.Concat(new object[]
			{
				"BasicConstraints: isCa(",
				this.IsCA(),
				"), pathLenConstraint = ",
				this.pathLenConstraint.Value
			});
		}

		// Token: 0x040005A9 RID: 1449
		private readonly DerBoolean cA;

		// Token: 0x040005AA RID: 1450
		private readonly DerInteger pathLenConstraint;
	}
}
