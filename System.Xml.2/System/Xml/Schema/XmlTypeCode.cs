using System;

namespace System.Xml.Schema
{
	/// <summary>Represents the W3C XML Schema Definition Language (XSD) schema types.</summary>
	// Token: 0x020002BF RID: 703
	public enum XmlTypeCode
	{
		/// <summary>No type information.</summary>
		// Token: 0x040011C0 RID: 4544
		None,
		/// <summary>An item such as a node or atomic value.</summary>
		// Token: 0x040011C1 RID: 4545
		Item,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C2 RID: 4546
		Node,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C3 RID: 4547
		Document,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C4 RID: 4548
		Element,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C5 RID: 4549
		Attribute,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C6 RID: 4550
		Namespace,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C7 RID: 4551
		ProcessingInstruction,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C8 RID: 4552
		Comment,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011C9 RID: 4553
		Text,
		/// <summary>Any atomic value of a union.</summary>
		// Token: 0x040011CA RID: 4554
		AnyAtomicType,
		/// <summary>An untyped atomic value.</summary>
		// Token: 0x040011CB RID: 4555
		UntypedAtomic,
		/// <summary>A W3C XML Schema <see langword="xs:string" /> type.</summary>
		// Token: 0x040011CC RID: 4556
		String,
		/// <summary>A W3C XML Schema <see langword="xs:boolean" /> type.</summary>
		// Token: 0x040011CD RID: 4557
		Boolean,
		/// <summary>A W3C XML Schema <see langword="xs:decimal" /> type.</summary>
		// Token: 0x040011CE RID: 4558
		Decimal,
		/// <summary>A W3C XML Schema <see langword="xs:float" /> type.</summary>
		// Token: 0x040011CF RID: 4559
		Float,
		/// <summary>A W3C XML Schema <see langword="xs:double" /> type.</summary>
		// Token: 0x040011D0 RID: 4560
		Double,
		/// <summary>A W3C XML Schema <see langword="xs:Duration" /> type.</summary>
		// Token: 0x040011D1 RID: 4561
		Duration,
		/// <summary>A W3C XML Schema <see langword="xs:dateTime" /> type.</summary>
		// Token: 0x040011D2 RID: 4562
		DateTime,
		/// <summary>A W3C XML Schema <see langword="xs:time" /> type.</summary>
		// Token: 0x040011D3 RID: 4563
		Time,
		/// <summary>A W3C XML Schema <see langword="xs:date" /> type.</summary>
		// Token: 0x040011D4 RID: 4564
		Date,
		/// <summary>A W3C XML Schema <see langword="xs:gYearMonth" /> type.</summary>
		// Token: 0x040011D5 RID: 4565
		GYearMonth,
		/// <summary>A W3C XML Schema <see langword="xs:gYear" /> type.</summary>
		// Token: 0x040011D6 RID: 4566
		GYear,
		/// <summary>A W3C XML Schema <see langword="xs:gMonthDay" /> type.</summary>
		// Token: 0x040011D7 RID: 4567
		GMonthDay,
		/// <summary>A W3C XML Schema <see langword="xs:gDay" /> type.</summary>
		// Token: 0x040011D8 RID: 4568
		GDay,
		/// <summary>A W3C XML Schema <see langword="xs:gMonth" /> type.</summary>
		// Token: 0x040011D9 RID: 4569
		GMonth,
		/// <summary>A W3C XML Schema <see langword="xs:hexBinary" /> type.</summary>
		// Token: 0x040011DA RID: 4570
		HexBinary,
		/// <summary>A W3C XML Schema <see langword="xs:base64Binary" /> type.</summary>
		// Token: 0x040011DB RID: 4571
		Base64Binary,
		/// <summary>A W3C XML Schema <see langword="xs:anyURI" /> type.</summary>
		// Token: 0x040011DC RID: 4572
		AnyUri,
		/// <summary>A W3C XML Schema <see langword="xs:QName" /> type.</summary>
		// Token: 0x040011DD RID: 4573
		QName,
		/// <summary>A W3C XML Schema <see langword="xs:NOTATION" /> type.</summary>
		// Token: 0x040011DE RID: 4574
		Notation,
		/// <summary>A W3C XML Schema <see langword="xs:normalizedString" /> type.</summary>
		// Token: 0x040011DF RID: 4575
		NormalizedString,
		/// <summary>A W3C XML Schema <see langword="xs:token" /> type.</summary>
		// Token: 0x040011E0 RID: 4576
		Token,
		/// <summary>A W3C XML Schema <see langword="xs:language" /> type.</summary>
		// Token: 0x040011E1 RID: 4577
		Language,
		/// <summary>A W3C XML Schema <see langword="xs:NMTOKEN" /> type.</summary>
		// Token: 0x040011E2 RID: 4578
		NmToken,
		/// <summary>A W3C XML Schema <see langword="xs:Name" /> type.</summary>
		// Token: 0x040011E3 RID: 4579
		Name,
		/// <summary>A W3C XML Schema <see langword="xs:NCName" /> type.</summary>
		// Token: 0x040011E4 RID: 4580
		NCName,
		/// <summary>A W3C XML Schema <see langword="xs:ID" /> type.</summary>
		// Token: 0x040011E5 RID: 4581
		Id,
		/// <summary>A W3C XML Schema <see langword="xs:IDREF" /> type.</summary>
		// Token: 0x040011E6 RID: 4582
		Idref,
		/// <summary>A W3C XML Schema <see langword="xs:ENTITY" /> type.</summary>
		// Token: 0x040011E7 RID: 4583
		Entity,
		/// <summary>A W3C XML Schema <see langword="xs:integer" /> type.</summary>
		// Token: 0x040011E8 RID: 4584
		Integer,
		/// <summary>A W3C XML Schema <see langword="xs:nonPositiveInteger" /> type.</summary>
		// Token: 0x040011E9 RID: 4585
		NonPositiveInteger,
		/// <summary>A W3C XML Schema <see langword="xs:negativeInteger" /> type.</summary>
		// Token: 0x040011EA RID: 4586
		NegativeInteger,
		/// <summary>A W3C XML Schema <see langword="xs:long" /> type.</summary>
		// Token: 0x040011EB RID: 4587
		Long,
		/// <summary>A W3C XML Schema <see langword="xs:int" /> type.</summary>
		// Token: 0x040011EC RID: 4588
		Int,
		/// <summary>A W3C XML Schema <see langword="xs:short" /> type.</summary>
		// Token: 0x040011ED RID: 4589
		Short,
		/// <summary>A W3C XML Schema <see langword="xs:byte" /> type.</summary>
		// Token: 0x040011EE RID: 4590
		Byte,
		/// <summary>A W3C XML Schema <see langword="xs:nonNegativeInteger" /> type.</summary>
		// Token: 0x040011EF RID: 4591
		NonNegativeInteger,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedLong" /> type.</summary>
		// Token: 0x040011F0 RID: 4592
		UnsignedLong,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedInt" /> type.</summary>
		// Token: 0x040011F1 RID: 4593
		UnsignedInt,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedShort" /> type.</summary>
		// Token: 0x040011F2 RID: 4594
		UnsignedShort,
		/// <summary>A W3C XML Schema <see langword="xs:unsignedByte" /> type.</summary>
		// Token: 0x040011F3 RID: 4595
		UnsignedByte,
		/// <summary>A W3C XML Schema <see langword="xs:positiveInteger" /> type.</summary>
		// Token: 0x040011F4 RID: 4596
		PositiveInteger,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011F5 RID: 4597
		YearMonthDuration,
		/// <summary>This value supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x040011F6 RID: 4598
		DayTimeDuration
	}
}
