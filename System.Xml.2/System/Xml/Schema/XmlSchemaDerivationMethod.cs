using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Provides different methods for preventing derivation.</summary>
	// Token: 0x02000281 RID: 641
	[Flags]
	public enum XmlSchemaDerivationMethod
	{
		/// <summary>Override default derivation method to allow any derivation.</summary>
		// Token: 0x040010BC RID: 4284
		[XmlEnum("")]
		Empty = 0,
		/// <summary>Refers to derivations by <see langword="Substitution" />.</summary>
		// Token: 0x040010BD RID: 4285
		[XmlEnum("substitution")]
		Substitution = 1,
		/// <summary>Refers to derivations by <see langword="Extension" />.</summary>
		// Token: 0x040010BE RID: 4286
		[XmlEnum("extension")]
		Extension = 2,
		/// <summary>Refers to derivations by <see langword="Restriction" />.</summary>
		// Token: 0x040010BF RID: 4287
		[XmlEnum("restriction")]
		Restriction = 4,
		/// <summary>Refers to derivations by <see langword="List" />.</summary>
		// Token: 0x040010C0 RID: 4288
		[XmlEnum("list")]
		List = 8,
		/// <summary>Refers to derivations by <see langword="Union" />.</summary>
		// Token: 0x040010C1 RID: 4289
		[XmlEnum("union")]
		Union = 16,
		/// <summary>
		///     <see langword="#all" />. Refers to all derivation methods.</summary>
		// Token: 0x040010C2 RID: 4290
		[XmlEnum("#all")]
		All = 255,
		/// <summary>Accepts the default derivation method.</summary>
		// Token: 0x040010C3 RID: 4291
		[XmlIgnore]
		None = 256
	}
}
