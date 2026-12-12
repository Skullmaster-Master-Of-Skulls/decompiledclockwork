using System;

namespace Org.BouncyCastle.Asn1.X509
{
	/// Target information extension for attributes certificates according to RFC
	/// 3281.
	///
	/// <pre>
	///           SEQUENCE OF Targets
	/// </pre>
	// Token: 0x02000141 RID: 321
	public class TargetInformation : Asn1Encodable
	{
		/// Creates an instance of a TargetInformation from the given object.
		/// <p>
		/// <code>obj</code> can be a TargetInformation or a {@link Asn1Sequence}</p>
		///
		/// @param obj The object.
		/// @return A TargetInformation instance.
		/// @throws ArgumentException if the given object cannot be interpreted as TargetInformation.
		// Token: 0x06000BAE RID: 2990 RVA: 0x00040EB8 File Offset: 0x0003FEB8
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
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		/// Constructor from a Asn1Sequence.
		///
		/// @param seq The Asn1Sequence.
		/// @throws ArgumentException if the sequence does not contain
		///             correctly encoded Targets elements.
		// Token: 0x06000BAF RID: 2991 RVA: 0x00040F07 File Offset: 0x0003FF07
		private TargetInformation(Asn1Sequence targets)
		{
			this.targets = targets;
		}

		/// Returns the targets in this target information extension.
		/// <p>
		/// The ArrayList is cloned before it is returned.</p>
		///
		/// @return Returns the targets.
		// Token: 0x06000BB0 RID: 2992 RVA: 0x00040F18 File Offset: 0x0003FF18
		public virtual Targets[] GetTargetsObjects()
		{
			Targets[] array = new Targets[this.targets.Count];
			for (int i = 0; i < this.targets.Count; i++)
			{
				array[i] = Targets.GetInstance(this.targets[i]);
			}
			return array;
		}

		/// Constructs a target information from a single targets element. 
		/// According to RFC 3281 only one targets element must be produced.
		///
		/// @param targets A Targets instance.
		// Token: 0x06000BB1 RID: 2993 RVA: 0x00040F61 File Offset: 0x0003FF61
		public TargetInformation(Targets targets)
		{
			this.targets = new DerSequence(targets);
		}

		/// According to RFC 3281 only one targets element must be produced. If
		/// multiple targets are given they must be merged in
		/// into one targets element.
		///
		/// @param targets An array with {@link Targets}.
		// Token: 0x06000BB2 RID: 2994 RVA: 0x00040F75 File Offset: 0x0003FF75
		public TargetInformation(Target[] targets)
			: this(new Targets(targets))
		{
		}

		/// Produce an object suitable for an Asn1OutputStream.
		///
		/// Returns:
		///
		/// <pre>
		///          SEQUENCE OF Targets
		/// </pre>
		///
		/// <p>
		/// According to RFC 3281 only one targets element must be produced. If
		/// multiple targets are given in the constructor they are merged into one
		/// targets element. If this was produced from a
		/// {@link Org.BouncyCastle.Asn1.Asn1Sequence} the encoding is kept.</p>
		///
		/// @return an Asn1Object
		// Token: 0x06000BB3 RID: 2995 RVA: 0x00040F83 File Offset: 0x0003FF83
		public override Asn1Object ToAsn1Object()
		{
			return this.targets;
		}

		// Token: 0x04000924 RID: 2340
		private readonly Asn1Sequence targets;
	}
}
