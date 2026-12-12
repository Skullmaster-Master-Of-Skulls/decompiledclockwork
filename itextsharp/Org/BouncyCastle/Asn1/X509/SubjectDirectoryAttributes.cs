using System;
using System.Collections;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Asn1.X509
{
	/// This extension may contain further X.500 attributes of the subject. See also
	/// RFC 3039.
	///
	/// <pre>
	///     SubjectDirectoryAttributes ::= Attributes
	///     Attributes ::= SEQUENCE SIZE (1..MAX) OF Attribute
	///     Attribute ::= SEQUENCE
	///     {
	///       type AttributeType
	///       values SET OF AttributeValue
	///     }
	///
	///     AttributeType ::= OBJECT IDENTIFIER
	///     AttributeValue ::= ANY DEFINED BY AttributeType
	/// </pre>
	///
	/// @see org.bouncycastle.asn1.x509.X509Name for AttributeType ObjectIdentifiers.
	// Token: 0x0200055D RID: 1373
	public class SubjectDirectoryAttributes : Asn1Encodable
	{
		// Token: 0x06002F47 RID: 12103 RVA: 0x00125C9C File Offset: 0x00124C9C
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
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		/// Constructor from Asn1Sequence.
		///
		/// The sequence is of type SubjectDirectoryAttributes:
		///
		/// <pre>
		///      SubjectDirectoryAttributes ::= Attributes
		///      Attributes ::= SEQUENCE SIZE (1..MAX) OF Attribute
		///      Attribute ::= SEQUENCE
		///      {
		///        type AttributeType
		///        values SET OF AttributeValue
		///      }
		///
		///      AttributeType ::= OBJECT IDENTIFIER
		///      AttributeValue ::= ANY DEFINED BY AttributeType
		/// </pre>
		///
		/// @param seq
		///            The ASN.1 sequence.
		// Token: 0x06002F48 RID: 12104 RVA: 0x00125CF0 File Offset: 0x00124CF0
		private SubjectDirectoryAttributes(Asn1Sequence seq)
		{
			foreach (object obj in seq)
			{
				Asn1Sequence instance = Asn1Sequence.GetInstance(obj);
				this.attributes.Add(AttributeX509.GetInstance(instance));
			}
		}

		/// Constructor from an ArrayList of attributes.
		///
		/// The ArrayList consists of attributes of type {@link Attribute Attribute}
		///
		/// @param attributes The attributes.
		// Token: 0x06002F49 RID: 12105 RVA: 0x00125D64 File Offset: 0x00124D64
		public SubjectDirectoryAttributes(ArrayList attributes)
		{
			this.attributes.AddRange(attributes);
		}

		/// Produce an object suitable for an Asn1OutputStream.
		///
		/// Returns:
		///
		/// <pre>
		///      SubjectDirectoryAttributes ::= Attributes
		///      Attributes ::= SEQUENCE SIZE (1..MAX) OF Attribute
		///      Attribute ::= SEQUENCE
		///      {
		///        type AttributeType
		///        values SET OF AttributeValue
		///      }
		///
		///      AttributeType ::= OBJECT IDENTIFIER
		///      AttributeValue ::= ANY DEFINED BY AttributeType
		/// </pre>
		///
		/// @return a DERObject
		// Token: 0x06002F4A RID: 12106 RVA: 0x00125D84 File Offset: 0x00124D84
		public override Asn1Object ToAsn1Object()
		{
			AttributeX509[] array = (AttributeX509[])this.attributes.ToArray(typeof(AttributeX509));
			return new DerSequence(array);
		}

		/// @return Returns the attributes.
		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06002F4B RID: 12107 RVA: 0x00125DB2 File Offset: 0x00124DB2
		public IEnumerable Attributes
		{
			get
			{
				return new EnumerableProxy(this.attributes);
			}
		}

		// Token: 0x0400209C RID: 8348
		private readonly ArrayList attributes = new ArrayList();
	}
}
