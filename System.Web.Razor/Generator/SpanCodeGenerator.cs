using System;
using System.Web.Razor.Parser.SyntaxTree;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the span code generator for the razor.</summary>
	// Token: 0x02000015 RID: 21
	public abstract class SpanCodeGenerator : ISpanCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates a code for the specified target and context parameters.</summary>
		/// <param name="target">The target span.</param>
		/// <param name="context">The code generator context.</param>
		// Token: 0x06000093 RID: 147 RVA: 0x00003805 File Offset: 0x00001A05
		public virtual void GenerateCode(Span target, CodeGeneratorContext context)
		{
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Determines whether the specified object is equal to the current object.</summary>
		/// <returns>true if the specified object is equal to the current object; otherwise, false.</returns>
		/// <param name="obj">The object to compare with the current object.</param>
		// Token: 0x06000094 RID: 148 RVA: 0x00003807 File Offset: 0x00001A07
		public override bool Equals(object obj)
		{
			return obj is ISpanCodeGenerator;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Returns a hash code for the span code generator.</summary>
		/// <returns>A hash code for the span code generator.</returns>
		// Token: 0x06000095 RID: 149 RVA: 0x00003815 File Offset: 0x00001A15
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a null value for the span code generator.</summary>
		// Token: 0x04000031 RID: 49
		public static readonly ISpanCodeGenerator Null = new SpanCodeGenerator.NullSpanCodeGenerator();

		// Token: 0x02000016 RID: 22
		private class NullSpanCodeGenerator : ISpanCodeGenerator
		{
			// Token: 0x06000098 RID: 152 RVA: 0x00003831 File Offset: 0x00001A31
			public void GenerateCode(Span target, CodeGeneratorContext context)
			{
			}

			// Token: 0x06000099 RID: 153 RVA: 0x00003833 File Offset: 0x00001A33
			public override string ToString()
			{
				return "None";
			}
		}
	}
}
