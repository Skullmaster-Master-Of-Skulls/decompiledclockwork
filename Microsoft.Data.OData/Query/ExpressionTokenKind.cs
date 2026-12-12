using System;

namespace Microsoft.Data.OData.Query
{
	/// <summary>Enumeration values for token kinds.</summary>
	// Token: 0x020000C8 RID: 200
	internal enum ExpressionTokenKind
	{
		/// <summary>Unknown.</summary>
		// Token: 0x040001AE RID: 430
		Unknown,
		/// <summary>End of text.</summary>
		// Token: 0x040001AF RID: 431
		End,
		/// <summary>'=' - equality character.</summary>
		// Token: 0x040001B0 RID: 432
		Equal,
		/// <summary>Identifier.</summary>
		// Token: 0x040001B1 RID: 433
		Identifier,
		/// <summary>NullLiteral.</summary>
		// Token: 0x040001B2 RID: 434
		NullLiteral,
		/// <summary>BooleanLiteral.</summary>
		// Token: 0x040001B3 RID: 435
		BooleanLiteral,
		/// <summary>StringLiteral.</summary>
		// Token: 0x040001B4 RID: 436
		StringLiteral,
		/// <summary>IntegerLiteral.</summary>
		// Token: 0x040001B5 RID: 437
		IntegerLiteral,
		/// <summary>Int64 literal.</summary>
		// Token: 0x040001B6 RID: 438
		Int64Literal,
		/// <summary>Single literal.</summary>
		// Token: 0x040001B7 RID: 439
		SingleLiteral,
		/// <summary>DateTime literal.</summary>
		// Token: 0x040001B8 RID: 440
		DateTimeLiteral,
		/// <summary>DateTimeOffset literal.</summary>
		// Token: 0x040001B9 RID: 441
		DateTimeOffsetLiteral,
		/// <summary>Time literal.</summary>
		// Token: 0x040001BA RID: 442
		TimeLiteral,
		/// <summary>Decimal literal.</summary>
		// Token: 0x040001BB RID: 443
		DecimalLiteral,
		/// <summary>Double literal.</summary>
		// Token: 0x040001BC RID: 444
		DoubleLiteral,
		/// <summary>GUID literal.</summary>
		// Token: 0x040001BD RID: 445
		GuidLiteral,
		/// <summary>Binary literal.</summary>
		// Token: 0x040001BE RID: 446
		BinaryLiteral,
		/// <summary>Geography literal.</summary>
		// Token: 0x040001BF RID: 447
		GeographyLiteral,
		/// <summary>Geometry literal.</summary>
		// Token: 0x040001C0 RID: 448
		GeometryLiteral,
		/// <summary>Exclamation.</summary>
		// Token: 0x040001C1 RID: 449
		Exclamation,
		/// <summary>OpenParen.</summary>
		// Token: 0x040001C2 RID: 450
		OpenParen,
		/// <summary>CloseParen.</summary>
		// Token: 0x040001C3 RID: 451
		CloseParen,
		/// <summary>Comma.</summary>
		// Token: 0x040001C4 RID: 452
		Comma,
		/// <summary>Colon.</summary>
		// Token: 0x040001C5 RID: 453
		Colon,
		/// <summary>Minus.</summary>
		// Token: 0x040001C6 RID: 454
		Minus,
		/// <summary>Slash.</summary>
		// Token: 0x040001C7 RID: 455
		Slash,
		/// <summary>Question.</summary>
		// Token: 0x040001C8 RID: 456
		Question,
		/// <summary>Dot.</summary>
		// Token: 0x040001C9 RID: 457
		Dot,
		/// <summary>Star.</summary>
		// Token: 0x040001CA RID: 458
		Star,
		/// <summary>SemiColon</summary>
		// Token: 0x040001CB RID: 459
		SemiColon,
		/// <summary>ParameterAlias</summary>
		// Token: 0x040001CC RID: 460
		ParameterAlias,
		/// <summary>A Brace BracketedExpression is an expression within brackets or braces. It contains a JSON object or array.</summary>
		// Token: 0x040001CD RID: 461
		BracketedExpression
	}
}
