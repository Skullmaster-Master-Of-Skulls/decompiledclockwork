using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Web.Razor.Generator;
using System.Web.Razor.Parser;
using System.Web.Razor.Text;

namespace System.Web.Razor
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents an entry-point to the Razor Template Engine.</summary>
	// Token: 0x02000059 RID: 89
	public class RazorTemplateEngine
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.RazorTemplateEngine" /> class.</summary>
		/// <param name="host">The host.</param>
		// Token: 0x06000436 RID: 1078 RVA: 0x00011874 File Offset: 0x0000FA74
		public RazorTemplateEngine(RazorEngineHost host)
		{
			if (host == null)
			{
				throw new ArgumentNullException("host");
			}
			this.Host = host;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the <see cref="T:System.Web.Razor.RazorEngineHost" /> which defines the environment in which the generated template code will live.</summary>
		/// <returns>The <see cref="T:System.Web.Razor.RazorEngineHost" /> which defines the environment in which the generated template code will live.</returns>
		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00011891 File Offset: 0x0000FA91
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x00011899 File Offset: 0x0000FA99
		public RazorEngineHost Host { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer and returns its result.</summary>
		/// <returns>The resulting parse tree.</returns>
		/// <param name="input">The input text to parse.</param>
		// Token: 0x06000439 RID: 1081 RVA: 0x000118A4 File Offset: 0x0000FAA4
		public ParserResults ParseTemplate(ITextBuffer input)
		{
			return this.ParseTemplate(input, null);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer and returns its result.</summary>
		/// <returns>The resulting parse tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x0600043A RID: 1082 RVA: 0x000118C1 File Offset: 0x0000FAC1
		public ParserResults ParseTemplate(ITextBuffer input, CancellationToken? cancelToken)
		{
			return this.ParseTemplateCore(input.ToDocument(), cancelToken);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer and returns its result.</summary>
		/// <returns>The resulting parse tree.</returns>
		/// <param name="input">The input text to parse.</param>
		// Token: 0x0600043B RID: 1083 RVA: 0x000118D0 File Offset: 0x0000FAD0
		public ParserResults ParseTemplate(TextReader input)
		{
			return this.ParseTemplate(input, null);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer and returns its result.</summary>
		/// <returns>The resulting parse tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x0600043C RID: 1084 RVA: 0x000118ED File Offset: 0x0000FAED
		public ParserResults ParseTemplate(TextReader input, CancellationToken? cancelToken)
		{
			return this.ParseTemplateCore(new SeekableTextReader(input), cancelToken);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template core.</summary>
		/// <returns>The resulting parse tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x0600043D RID: 1085 RVA: 0x000118FC File Offset: 0x0000FAFC
		protected internal virtual ParserResults ParseTemplateCore(ITextDocument input, CancellationToken? cancelToken)
		{
			RazorParser razorParser = this.CreateParser();
			return razorParser.Parse(input);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		// Token: 0x0600043E RID: 1086 RVA: 0x00011918 File Offset: 0x0000FB18
		public GeneratorResults GenerateCode(ITextBuffer input)
		{
			return this.GenerateCode(input, null, null, null, null);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x0600043F RID: 1087 RVA: 0x00011938 File Offset: 0x0000FB38
		public GeneratorResults GenerateCode(ITextBuffer input, CancellationToken? cancelToken)
		{
			return this.GenerateCode(input, null, null, null, cancelToken);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="className">The name of the generated class, overriding whatever is specified in the host.</param>
		/// <param name="rootNamespace">The namespace in which the generated class will reside.</param>
		/// <param name="sourceFileName">The file name to use in line pragmas.</param>
		// Token: 0x06000440 RID: 1088 RVA: 0x00011948 File Offset: 0x0000FB48
		public GeneratorResults GenerateCode(ITextBuffer input, string className, string rootNamespace, string sourceFileName)
		{
			return this.GenerateCode(input, className, rootNamespace, sourceFileName, null);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="className">The name of the generated class, overriding whatever is specified in the host.</param>
		/// <param name="rootNamespace">The namespace in which the generated class will reside.</param>
		/// <param name="sourceFileName">The file name to use in line pragmas.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x06000441 RID: 1089 RVA: 0x00011969 File Offset: 0x0000FB69
		public GeneratorResults GenerateCode(ITextBuffer input, string className, string rootNamespace, string sourceFileName, CancellationToken? cancelToken)
		{
			return this.GenerateCodeCore(input.ToDocument(), className, rootNamespace, sourceFileName, cancelToken);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		// Token: 0x06000442 RID: 1090 RVA: 0x00011980 File Offset: 0x0000FB80
		public GeneratorResults GenerateCode(TextReader input)
		{
			return this.GenerateCode(input, null, null, null, null);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x06000443 RID: 1091 RVA: 0x000119A0 File Offset: 0x0000FBA0
		public GeneratorResults GenerateCode(TextReader input, CancellationToken? cancelToken)
		{
			return this.GenerateCode(input, null, null, null, cancelToken);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="className">The name of the generated class, overriding whatever is specified in the host.</param>
		/// <param name="rootNamespace">The namespace in which the generated class will reside.</param>
		/// <param name="sourceFileName">The file name to use in line pragmas.</param>
		// Token: 0x06000444 RID: 1092 RVA: 0x000119B0 File Offset: 0x0000FBB0
		public GeneratorResults GenerateCode(TextReader input, string className, string rootNamespace, string sourceFileName)
		{
			return this.GenerateCode(input, className, rootNamespace, sourceFileName, null);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Parses the template specified by the TextBuffer, generates code for it, and returns the constructed CodeDOM tree.</summary>
		/// <returns>The resulting parse tree AND generated Code DOM tree.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="className">The name of the generated class, overriding whatever is specified in the host.</param>
		/// <param name="rootNamespace">The namespace in which the generated class will reside.</param>
		/// <param name="sourceFileName">The file name to use in line pragmas.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x06000445 RID: 1093 RVA: 0x000119D1 File Offset: 0x0000FBD1
		public GeneratorResults GenerateCode(TextReader input, string className, string rootNamespace, string sourceFileName, CancellationToken? cancelToken)
		{
			return this.GenerateCodeCore(new SeekableTextReader(input), className, rootNamespace, sourceFileName, cancelToken);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Generates a code core.</summary>
		/// <returns>The results of the generated core.</returns>
		/// <param name="input">The input text to parse.</param>
		/// <param name="className">The name of the generated class, overriding whatever is specified in the host.</param>
		/// <param name="rootNamespace">The namespace in which the generated class will reside.</param>
		/// <param name="sourceFileName">The file name to use in line pragmas.</param>
		/// <param name="cancelToken">A token used to cancel the parser.</param>
		// Token: 0x06000446 RID: 1094 RVA: 0x000119E8 File Offset: 0x0000FBE8
		protected internal virtual GeneratorResults GenerateCodeCore(ITextDocument input, string className, string rootNamespace, string sourceFileName, CancellationToken? cancelToken)
		{
			className = (className ?? this.Host.DefaultClassName) ?? RazorTemplateEngine.DefaultClassName;
			rootNamespace = (rootNamespace ?? this.Host.DefaultNamespace) ?? RazorTemplateEngine.DefaultNamespace;
			RazorParser razorParser = this.CreateParser();
			ParserResults parserResults = razorParser.Parse(input);
			RazorCodeGenerator razorCodeGenerator = this.CreateCodeGenerator(className, rootNamespace, sourceFileName);
			razorCodeGenerator.DesignTimeMode = this.Host.DesignTimeMode;
			razorCodeGenerator.Visit(parserResults);
			this.Host.PostProcessGeneratedCode(razorCodeGenerator.Context);
			IDictionary<int, GeneratedCodeMapping> dictionary = null;
			if (this.Host.DesignTimeMode)
			{
				dictionary = razorCodeGenerator.Context.CodeMappings;
			}
			return new GeneratorResults(parserResults, razorCodeGenerator.Context.CompileUnit, dictionary);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Creates a code generator.</summary>
		/// <returns>The created <see cref="T:System.Web.Razor.Generator.RazorCodeGenerator" />.</returns>
		/// <param name="className">The name of the generated class.</param>
		/// <param name="rootNamespace">The namespace in which the generated class will reside.</param>
		/// <param name="sourceFileName">The file name to use in line pragmas.</param>
		// Token: 0x06000447 RID: 1095 RVA: 0x00011A9B File Offset: 0x0000FC9B
		protected internal virtual RazorCodeGenerator CreateCodeGenerator(string className, string rootNamespace, string sourceFileName)
		{
			return this.Host.DecorateCodeGenerator(this.Host.CodeLanguage.CreateCodeGenerator(className, rootNamespace, sourceFileName, this.Host));
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Creates a <see cref="T:System.Web.Razor.Parser.RazorParser" />.</summary>
		/// <returns>The created <see cref="T:System.Web.Razor.Parser.RazorParser" />.</returns>
		// Token: 0x06000448 RID: 1096 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		protected internal virtual RazorParser CreateParser()
		{
			ParserBase parserBase = this.Host.CodeLanguage.CreateCodeParser();
			ParserBase parserBase2 = this.Host.CreateMarkupParser();
			return new RazorParser(this.Host.DecorateCodeParser(parserBase), this.Host.DecorateMarkupParser(parserBase2))
			{
				DesignTimeMode = this.Host.DesignTimeMode
			};
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates the default class name of the template.</summary>
		// Token: 0x04000133 RID: 307
		public static readonly string DefaultClassName = "Template";

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates the default namespace for the template.</summary>
		// Token: 0x04000134 RID: 308
		public static readonly string DefaultNamespace = string.Empty;
	}
}
