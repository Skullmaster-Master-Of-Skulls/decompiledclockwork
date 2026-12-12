using System;
using System.CodeDom;
using System.Linq;
using System.Web.Razor.Parser;
using System.Web.Razor.Parser.SyntaxTree;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents a Razor code generator.</summary>
	// Token: 0x02000055 RID: 85
	public abstract class RazorCodeGenerator : ParserVisitor
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Generator.RazorCodeGenerator" /> class.</summary>
		/// <param name="className">The class name.</param>
		/// <param name="rootNamespaceName">The root namespace name.</param>
		/// <param name="sourceFileName">The source file name.</param>
		/// <param name="host">The host.</param>
		// Token: 0x060003EF RID: 1007 RVA: 0x0001132C File Offset: 0x0000F52C
		protected RazorCodeGenerator(string className, string rootNamespaceName, string sourceFileName, RazorEngineHost host)
		{
			if (string.IsNullOrEmpty(className))
			{
				throw new ArgumentException(CommonResources.Argument_Cannot_Be_Null_Or_Empty, "className");
			}
			if (rootNamespaceName == null)
			{
				throw new ArgumentNullException("rootNamespaceName");
			}
			if (host == null)
			{
				throw new ArgumentNullException("host");
			}
			this.ClassName = className;
			this.RootNamespaceName = rootNamespaceName;
			this.SourceFileName = sourceFileName;
			this.GenerateLinePragmas = !string.IsNullOrEmpty(this.SourceFileName);
			this.Host = host;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the class name for this code.</summary>
		/// <returns>The class name for this code.</returns>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000113A8 File Offset: 0x0000F5A8
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x000113B0 File Offset: 0x0000F5B0
		public string ClassName { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the name of the root namespace.</summary>
		/// <returns>The name of the root namespace.</returns>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x000113B9 File Offset: 0x0000F5B9
		// (set) Token: 0x060003F3 RID: 1011 RVA: 0x000113C1 File Offset: 0x0000F5C1
		public string RootNamespaceName { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the name of the source file.</summary>
		/// <returns>The name of the source file.</returns>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x000113CA File Offset: 0x0000F5CA
		// (set) Token: 0x060003F5 RID: 1013 RVA: 0x000113D2 File Offset: 0x0000F5D2
		public string SourceFileName { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets the razor engine host.</summary>
		/// <returns>The razor engine host.</returns>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060003F6 RID: 1014 RVA: 0x000113DB File Offset: 0x0000F5DB
		// (set) Token: 0x060003F7 RID: 1015 RVA: 0x000113E3 File Offset: 0x0000F5E3
		public RazorEngineHost Host { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets a value indicating whether the generator should generate line pragmas in the Razor code.</summary>
		/// <returns>true if the generator should generate line pragmas in the Razor code; otherwise, false.</returns>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060003F8 RID: 1016 RVA: 0x000113EC File Offset: 0x0000F5EC
		// (set) Token: 0x060003F9 RID: 1017 RVA: 0x000113F4 File Offset: 0x0000F5F4
		public bool GenerateLinePragmas { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets or sets a value indicating whether the code generator is in design-time mode.</summary>
		/// <returns>true if the code generator is in design-time mode; otherwise, false.</returns>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060003FA RID: 1018 RVA: 0x000113FD File Offset: 0x0000F5FD
		// (set) Token: 0x060003FB RID: 1019 RVA: 0x00011405 File Offset: 0x0000F605
		public bool DesignTimeMode { get; set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the context of this code generator.</summary>
		/// <returns>The context of this code generator.</returns>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060003FC RID: 1020 RVA: 0x0001140E File Offset: 0x0000F60E
		public CodeGeneratorContext Context
		{
			get
			{
				this.EnsureContextInitialized();
				return this._context;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060003FD RID: 1021 RVA: 0x0001141C File Offset: 0x0000F61C
		internal virtual Func<CodeWriter> CodeWriterFactory
		{
			get
			{
				return null;
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Visits the start block.</summary>
		/// <param name="block">The block to visit.</param>
		// Token: 0x060003FE RID: 1022 RVA: 0x0001141F File Offset: 0x0000F61F
		public override void VisitStartBlock(Block block)
		{
			block.CodeGenerator.GenerateStartBlockCode(block, this.Context);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Visits the end block.</summary>
		/// <param name="block">The block to visit.</param>
		// Token: 0x060003FF RID: 1023 RVA: 0x00011433 File Offset: 0x0000F633
		public override void VisitEndBlock(Block block)
		{
			block.CodeGenerator.GenerateEndBlockCode(block, this.Context);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Visits the span.</summary>
		/// <param name="span">The span to visit.</param>
		// Token: 0x06000400 RID: 1024 RVA: 0x00011447 File Offset: 0x0000F647
		public override void VisitSpan(Span span)
		{
			span.CodeGenerator.GenerateCode(span, this.Context);
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Raises the Complete event.</summary>
		// Token: 0x06000401 RID: 1025 RVA: 0x0001145B File Offset: 0x0000F65B
		public override void OnComplete()
		{
			this.Context.FlushBufferedStatement();
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x00011468 File Offset: 0x0000F668
		private void EnsureContextInitialized()
		{
			if (this._context == null)
			{
				this._context = CodeGeneratorContext.Create(this.Host, this.CodeWriterFactory, this.ClassName, this.RootNamespaceName, this.SourceFileName, this.GenerateLinePragmas);
				this.Initialize(this._context);
			}
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes the current <see cref="T:System.Web.Razor.Generator.RazorCodeGenerator" /> instance.</summary>
		/// <param name="context">The context.</param>
		// Token: 0x06000403 RID: 1027 RVA: 0x000114C0 File Offset: 0x0000F6C0
		protected virtual void Initialize(CodeGeneratorContext context)
		{
			context.Namespace.Imports.AddRange(this.Host.NamespaceImports.Select<string, CodeNamespaceImport>((string s) => new CodeNamespaceImport(s)).ToArray<CodeNamespaceImport>());
			if (!string.IsNullOrEmpty(this.Host.DefaultBaseClass))
			{
				context.GeneratedClass.BaseTypes.Add(new CodeTypeReference(this.Host.DefaultBaseClass));
			}
			context.GeneratedClass.Members.Add(new CodeConstructor
			{
				Attributes = MemberAttributes.Public
			});
		}

		// Token: 0x04000116 RID: 278
		private CodeGeneratorContext _context;
	}
}
