using System;
using System.Linq;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a code generator for expression.</summary>
	// Token: 0x02000028 RID: 40
	public class ExpressionCodeGenerator : HybridCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates the start code for the block.</summary>
		/// <param name="target">The target block the start code generation.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x06000174 RID: 372 RVA: 0x00005A10 File Offset: 0x00003C10
		public override void GenerateStartBlockCode(Block target, CodeGeneratorContext context)
		{
			if (context.Host.EnableInstrumentation && context.ExpressionRenderingMode == ExpressionRenderingMode.WriteToOutput)
			{
				Span span = (from s in target.Children.OfType<Span>()
					where s.Kind == SpanKind.Code || s.Kind == SpanKind.Markup
					select s).FirstOrDefault<Span>();
				if (span != null)
				{
					context.AddContextCall(span, context.Host.GeneratedClassContext.BeginContextMethodName, false);
				}
			}
			string text = context.BuildCodeString(delegate(CodeWriter cw)
			{
				if (context.Host.DesignTimeMode)
				{
					context.EnsureExpressionHelperVariable();
					cw.WriteStartAssignment("__o");
					return;
				}
				if (context.ExpressionRenderingMode == ExpressionRenderingMode.WriteToOutput)
				{
					if (!string.IsNullOrEmpty(context.TargetWriterName))
					{
						cw.WriteStartMethodInvoke(context.Host.GeneratedClassContext.WriteToMethodName);
						cw.WriteSnippet(context.TargetWriterName);
						cw.WriteParameterSeparator();
						return;
					}
					cw.WriteStartMethodInvoke(context.Host.GeneratedClassContext.WriteMethodName);
				}
			});
			context.BufferStatementFragment(text);
			context.MarkStartOfGeneratedCode();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates the end code for the block.</summary>
		/// <param name="target">The target block for the end code generation.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x06000175 RID: 373 RVA: 0x00005B28 File Offset: 0x00003D28
		public override void GenerateEndBlockCode(Block target, CodeGeneratorContext context)
		{
			string text = context.BuildCodeString(delegate(CodeWriter cw)
			{
				if (context.ExpressionRenderingMode == ExpressionRenderingMode.WriteToOutput)
				{
					if (!context.Host.DesignTimeMode)
					{
						cw.WriteEndMethodInvoke();
					}
					cw.WriteEndStatement();
					return;
				}
				cw.WriteLineContinuation();
			});
			context.MarkEndOfGeneratedCode();
			context.BufferStatementFragment(text);
			context.FlushBufferedStatement();
			if (context.Host.EnableInstrumentation && context.ExpressionRenderingMode == ExpressionRenderingMode.WriteToOutput)
			{
				Span span = (from s in target.Children.OfType<Span>()
					where s.Kind == SpanKind.Code || s.Kind == SpanKind.Markup
					select s).FirstOrDefault<Span>();
				if (span != null)
				{
					context.AddContextCall(span, context.Host.GeneratedClassContext.EndContextMethodName, false);
				}
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates code for the expression.</summary>
		/// <param name="target">The source span whose content represents an expression.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x06000176 RID: 374 RVA: 0x00005BF8 File Offset: 0x00003DF8
		public override void GenerateCode(Span target, CodeGeneratorContext context)
		{
			Span span = null;
			if (context.CreateCodeWriter().SupportsMidStatementLinePragmas || context.ExpressionRenderingMode == ExpressionRenderingMode.WriteToOutput)
			{
				span = target;
			}
			context.BufferStatementFragment(target.Content, span);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns the string representation of this instance.</summary>
		/// <returns>The string representation of this instance.</returns>
		// Token: 0x06000177 RID: 375 RVA: 0x00005C2B File Offset: 0x00003E2B
		public override string ToString()
		{
			return "Expr";
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates whether this instance and a specified object are equal.</summary>
		/// <returns>true if <paramref name="obj" /> and this instance are the same type and represent the same value; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current instance.</param>
		// Token: 0x06000178 RID: 376 RVA: 0x00005C32 File Offset: 0x00003E32
		public override bool Equals(object obj)
		{
			return obj is ExpressionCodeGenerator;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns the hash code for this instance.</summary>
		/// <returns>The hash code for this instance.</returns>
		// Token: 0x06000179 RID: 377 RVA: 0x00005C3D File Offset: 0x00003E3D
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
