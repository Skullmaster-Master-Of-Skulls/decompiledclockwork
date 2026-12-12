using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Editor
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the editing result of the Editor.</summary>
	// Token: 0x0200001B RID: 27
	public class EditResult
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Editor.EditResult" /> class.</summary>
		/// <param name="result">The partial parse result.</param>
		/// <param name="editedSpan">The edited span builder.</param>
		// Token: 0x060000B4 RID: 180 RVA: 0x00003CB7 File Offset: 0x00001EB7
		public EditResult(PartialParseResult result, SpanBuilder editedSpan)
		{
			this.Result = result;
			this.EditedSpan = editedSpan;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the partial parse result.</summary>
		/// <returns>The partial parse result.</returns>
		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003CCD File Offset: 0x00001ECD
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00003CD5 File Offset: 0x00001ED5
		public PartialParseResult Result { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the edited span of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.SpanBuilder" />.</summary>
		/// <returns>The edited span of the <see cref="T:System.Web.Razor.Parser.SyntaxTree.SpanBuilder" />.</returns>
		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003CDE File Offset: 0x00001EDE
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00003CE6 File Offset: 0x00001EE6
		public SpanBuilder EditedSpan { get; set; }
	}
}
