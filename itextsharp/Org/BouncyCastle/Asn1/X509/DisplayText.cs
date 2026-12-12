using System;

namespace Org.BouncyCastle.Asn1.X509
{
	/// <code>DisplayText</code> class, used in
	/// <code>CertificatePolicies</code> X509 V3 extensions (in policy qualifiers).
	///
	/// <p>It stores a string in a chosen encoding.
	/// <pre>
	/// DisplayText ::= CHOICE {
	///      ia5String        IA5String      (SIZE (1..200)),
	///      visibleString    VisibleString  (SIZE (1..200)),
	///      bmpString        BMPString      (SIZE (1..200)),
	///      utf8String       UTF8String     (SIZE (1..200)) }
	/// </pre></p>
	/// @see PolicyQualifierInfo
	/// @see PolicyInformation
	// Token: 0x020001AB RID: 427
	public class DisplayText : Asn1Encodable, IAsn1Choice
	{
		/// Creates a new <code>DisplayText</code> instance.
		///
		/// @param type the desired encoding type for the text.
		/// @param text the text to store. Strings longer than 200
		/// characters are truncated.
		// Token: 0x0600103D RID: 4157 RVA: 0x0005DB8C File Offset: 0x0005CB8C
		public DisplayText(int type, string text)
		{
			if (text.Length > 200)
			{
				text = text.Substring(0, 200);
			}
			this.contentType = type;
			switch (type)
			{
			case 0:
				this.contents = new DerIA5String(text);
				return;
			case 1:
				this.contents = new DerBmpString(text);
				return;
			case 2:
				this.contents = new DerUtf8String(text);
				return;
			case 3:
				this.contents = new DerVisibleString(text);
				return;
			default:
				this.contents = new DerUtf8String(text);
				return;
			}
		}

		/// Creates a new <code>DisplayText</code> instance.
		///
		/// @param text the text to encapsulate. Strings longer than 200
		/// characters are truncated.
		// Token: 0x0600103E RID: 4158 RVA: 0x0005DC1B File Offset: 0x0005CC1B
		public DisplayText(string text)
		{
			if (text.Length > 200)
			{
				text = text.Substring(0, 200);
			}
			this.contentType = 2;
			this.contents = new DerUtf8String(text);
		}

		/// Creates a new <code>DisplayText</code> instance.
		/// <p>Useful when reading back a <code>DisplayText</code> class
		/// from it's Asn1Encodable form.</p>
		///
		/// @param contents an <code>Asn1Encodable</code> instance.
		// Token: 0x0600103F RID: 4159 RVA: 0x0005DC51 File Offset: 0x0005CC51
		public DisplayText(IAsn1String contents)
		{
			this.contents = contents;
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0005DC60 File Offset: 0x0005CC60
		public static DisplayText GetInstance(object obj)
		{
			if (obj is IAsn1String)
			{
				return new DisplayText((IAsn1String)obj);
			}
			if (obj is DisplayText)
			{
				return (DisplayText)obj;
			}
			throw new ArgumentException("unknown object in factory: " + obj.GetType().Name, "obj");
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x0005DCAF File Offset: 0x0005CCAF
		public override Asn1Object ToAsn1Object()
		{
			return (Asn1Object)this.contents;
		}

		/// Returns the stored <code>string</code> object.
		///
		/// @return the stored text as a <code>string</code>.
		// Token: 0x06001042 RID: 4162 RVA: 0x0005DCBC File Offset: 0x0005CCBC
		public string GetString()
		{
			return this.contents.GetString();
		}

		/// Constant corresponding to ia5String encoding.
		// Token: 0x04000BF4 RID: 3060
		public const int ContentTypeIA5String = 0;

		/// Constant corresponding to bmpString encoding.
		// Token: 0x04000BF5 RID: 3061
		public const int ContentTypeBmpString = 1;

		/// Constant corresponding to utf8String encoding.
		// Token: 0x04000BF6 RID: 3062
		public const int ContentTypeUtf8String = 2;

		/// Constant corresponding to visibleString encoding.
		// Token: 0x04000BF7 RID: 3063
		public const int ContentTypeVisibleString = 3;

		/// Describe constant <code>DisplayTextMaximumSize</code> here.
		// Token: 0x04000BF8 RID: 3064
		public const int DisplayTextMaximumSize = 200;

		// Token: 0x04000BF9 RID: 3065
		internal readonly int contentType;

		// Token: 0x04000BFA RID: 3066
		internal readonly IAsn1String contents;
	}
}
