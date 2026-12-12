using System;

namespace Org.BouncyCastle.Asn1
{
	/// Marker interface for CHOICE objects - if you implement this in a roll-your-own
	/// object, any attempt to tag the object implicitly will convert the tag to an
	/// explicit one as the encoding rules require.
	/// <p>
	/// If you use this interface your class should also implement the getInstance
	/// pattern which takes a tag object and the tagging mode used. 
	/// </p>
	// Token: 0x02000148 RID: 328
	public interface IAsn1Choice
	{
	}
}
