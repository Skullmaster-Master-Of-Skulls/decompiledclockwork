using System;

namespace Org.BouncyCastle.Asn1.X509
{
	/// Targets structure used in target information extension for attribute
	/// certificates from RFC 3281.
	///
	/// <pre>
	///            Targets ::= SEQUENCE OF Target
	///
	///            Target  ::= CHOICE {
	///              targetName          [0] GeneralName,
	///              targetGroup         [1] GeneralName,
	///              targetCert          [2] TargetCert
	///            }
	///
	///            TargetCert  ::= SEQUENCE {
	///              targetCertificate    IssuerSerial,
	///              targetName           GeneralName OPTIONAL,
	///              certDigestInfo       ObjectDigestInfo OPTIONAL
	///            }
	/// </pre>
	///
	/// @see org.bouncycastle.asn1.x509.Target
	/// @see org.bouncycastle.asn1.x509.TargetInformation
	// Token: 0x02000624 RID: 1572
	public class Targets : Asn1Encodable
	{
		/// Creates an instance of a Targets from the given object.
		/// <p>
		/// <code>obj</code> can be a Targets or a {@link Asn1Sequence}</p>
		///
		/// @param obj The object.
		/// @return A Targets instance.
		/// @throws ArgumentException if the given object cannot be interpreted as Target.
		// Token: 0x06003567 RID: 13671 RVA: 0x0014B590 File Offset: 0x0014A590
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
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		/// Constructor from Asn1Sequence.
		///
		/// @param targets The ASN.1 SEQUENCE.
		/// @throws ArgumentException if the contents of the sequence are
		///             invalid.
		// Token: 0x06003568 RID: 13672 RVA: 0x0014B5DF File Offset: 0x0014A5DF
		private Targets(Asn1Sequence targets)
		{
			this.targets = targets;
		}

		/// Constructor from given targets.
		/// <p>
		/// The ArrayList is copied.</p>
		///
		/// @param targets An <code>ArrayList</code> of {@link Target}s.
		/// @see Target
		/// @throws ArgumentException if the ArrayList contains not only Targets.
		// Token: 0x06003569 RID: 13673 RVA: 0x0014B5EE File Offset: 0x0014A5EE
		public Targets(Target[] targets)
		{
			this.targets = new DerSequence(targets);
		}

		/// Returns the targets in an <code>ArrayList</code>.
		/// <p>
		/// The ArrayList is cloned before it is returned.</p>
		///
		/// @return Returns the targets.
		// Token: 0x0600356A RID: 13674 RVA: 0x0014B604 File Offset: 0x0014A604
		public virtual Target[] GetTargets()
		{
			Target[] array = new Target[this.targets.Count];
			for (int i = 0; i < this.targets.Count; i++)
			{
				array[i] = Target.GetInstance(this.targets[i]);
			}
			return array;
		}

		/// Produce an object suitable for an Asn1OutputStream.
		///
		/// Returns:
		///
		/// <pre>
		///            Targets ::= SEQUENCE OF Target
		/// </pre>
		///
		/// @return an Asn1Object
		// Token: 0x0600356B RID: 13675 RVA: 0x0014B64D File Offset: 0x0014A64D
		public override Asn1Object ToAsn1Object()
		{
			return this.targets;
		}

		// Token: 0x040023AD RID: 9133
		private readonly Asn1Sequence targets;
	}
}
