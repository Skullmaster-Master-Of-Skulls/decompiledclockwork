using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Represents a code generator for markup.</summary>
	// Token: 0x0200002A RID: 42
	public class MarkupCodeGenerator : SpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Generates the code for the markup.</summary>
		/// <param name="target">The source span whose content represents the markup.</param>
		/// <param name="context">The context of the code generator.</param>
		// Token: 0x060001A3 RID: 419 RVA: 0x00006154 File Offset: 0x00004354
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			if (!context.Host.DesignTimeMode && string.IsNullOrEmpty(target.Content))
			{
				return;
			}
			if (context.Host.EnableInstrumentation)
			{
				context.AddContextCall(target, context.Host.GeneratedClassContext.BeginContextMethodName, true);
			}
			if (!string.IsNullOrEmpty(target.Content) && !context.Host.DesignTimeMode)
			{
				string text = context.BuildCodeString(delegate(CodeWriter cw)
				{
					if (!string.IsNullOrEmpty(context.TargetWriterName))
					{
						cw.WriteStartMethodInvoke(context.Host.GeneratedClassContext.WriteLiteralToMethodName);
						cw.WriteSnippet(context.TargetWriterName);
						cw.WriteParameterSeparator();
					}
					else
					{
						cw.WriteStartMethodInvoke(context.Host.GeneratedClassContext.WriteLiteralMethodName);
					}
					cw.WriteStringLiteral(target.Content);
					cw.WriteEndMethodInvoke();
					cw.WriteEndStatement();
				});
				context.AddStatement(text);
			}
			if (context.Host.EnableInstrumentation)
			{
				context.AddContextCall(target, context.Host.GeneratedClassContext.EndContextMethodName, true);
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the string representation for this instance.</summary>
		/// <returns>The string representation for this instance.</returns>
		// Token: 0x060001A4 RID: 420 RVA: 0x00006262 File Offset: 0x00004462
		public override string ToString()
		{
			return "Markup";
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Determines whether the specified object is equal to this instance.</summary>
		/// <returns>true if the specified object is equal to this instance; otherwise, false.</returns>
		/// <param name="obj">The object to compare to this instance.</param>
		// Token: 0x060001A5 RID: 421 RVA: 0x00006269 File Offset: 0x00004469
		public override bool Equals(object obj)
		{
			return obj is MarkupCodeGenerator;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code. Returns the hash code for this instance.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x060001A6 RID: 422 RVA: 0x00006274 File Offset: 0x00004474
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
