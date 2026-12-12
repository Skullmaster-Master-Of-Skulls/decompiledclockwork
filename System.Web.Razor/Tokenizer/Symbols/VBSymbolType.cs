using System;

namespace System.Web.Razor.Tokenizer.Symbols
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x0200007C RID: 124
	public enum VBSymbolType
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000226 RID: 550
		Unknown,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000227 RID: 551
		WhiteSpace,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000228 RID: 552
		NewLine,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000229 RID: 553
		LineContinuation,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400022A RID: 554
		Comment,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400022B RID: 555
		Identifier,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400022C RID: 556
		Keyword,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400022D RID: 557
		IntegerLiteral,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400022E RID: 558
		FloatingPointLiteral,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400022F RID: 559
		StringLiteral,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000230 RID: 560
		CharacterLiteral,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000231 RID: 561
		DateLiteral,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000232 RID: 562
		LeftParenthesis,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000233 RID: 563
		RightBrace,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000234 RID: 564
		LeftBrace,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000235 RID: 565
		RightParenthesis,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000236 RID: 566
		Hash,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000237 RID: 567
		Bang,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000238 RID: 568
		Comma,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000239 RID: 569
		Dot,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400023A RID: 570
		Colon,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400023B RID: 571
		Concatenation,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400023C RID: 572
		QuestionMark,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400023D RID: 573
		Subtract,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400023E RID: 574
		Multiply,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400023F RID: 575
		Add,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000240 RID: 576
		Divide,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000241 RID: 577
		IntegerDivide,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000242 RID: 578
		Exponentiation,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000243 RID: 579
		LessThan,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000244 RID: 580
		GreaterThan,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000245 RID: 581
		Equal,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000246 RID: 582
		RightBracket,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000247 RID: 583
		LeftBracket,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000248 RID: 584
		Dollar,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x04000249 RID: 585
		Transition,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400024A RID: 586
		RazorCommentTransition,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400024B RID: 587
		RazorCommentStar,
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x0400024C RID: 588
		RazorComment
	}
}
