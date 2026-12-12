using System;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the razor code generator for VB.</summary>
	// Token: 0x02000099 RID: 153
	public class VBRazorCodeGenerator : RazorCodeGenerator
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Generator.VBRazorCodeGenerator" /> class.</summary>
		/// <param name="className">The name of the class.</param>
		/// <param name="rootNamespaceName">The root namespace.</param>
		/// <param name="sourceFileName">The file name of the asset source.</param>
		/// <param name="host">The host.</param>
		// Token: 0x060006E5 RID: 1765 RVA: 0x00018D2F File Offset: 0x00016F2F
		public VBRazorCodeGenerator(string className, string rootNamespaceName, string sourceFileName, RazorEngineHost host)
			: base(className, rootNamespaceName, sourceFileName, host)
		{
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x00018D43 File Offset: 0x00016F43
		internal override Func<CodeWriter> CodeWriterFactory
		{
			get
			{
				return () => new VBCodeWriter();
			}
		}
	}
}
