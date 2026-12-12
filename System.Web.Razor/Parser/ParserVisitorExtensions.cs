using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Parser
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Provides extension methods for parser visitor.</summary>
	// Token: 0x02000044 RID: 68
	public static class ParserVisitorExtensions
	{
		// Token: 0x06000346 RID: 838 RVA: 0x0000DBF4 File Offset: 0x0000BDF4
		public static void Visit(this ParserVisitor self, ParserResults result)
		{
			if (self == null)
			{
				throw new ArgumentNullException("self");
			}
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			result.Document.Accept(self);
			foreach (RazorError razorError in result.ParserErrors)
			{
				self.VisitError(razorError);
			}
			self.OnComplete();
		}
	}
}
