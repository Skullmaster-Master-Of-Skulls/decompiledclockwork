using System;
using System.CodeDom;
using Microsoft.Internal.Web.Utils;

namespace System.Web.Razor.Generator
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents the completion of event arguments for the code generation.</summary>
	// Token: 0x02000053 RID: 83
	public class CodeGenerationCompleteEventArgs : EventArgs
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Initializes a new instance of the <see cref="T:System.Web.Razor.Generator.CodeGenerationCompleteEventArgs" /> class.</summary>
		/// <param name="virtualPath">The virtual path string.</param>
		/// <param name="physicalPath">The physical path string.</param>
		/// <param name="generatedCode">The generated code compile unit.</param>
		// Token: 0x060003D6 RID: 982 RVA: 0x00010F54 File Offset: 0x0000F154
		public CodeGenerationCompleteEventArgs(string virtualPath, string physicalPath, CodeCompileUnit generatedCode)
		{
			if (string.IsNullOrEmpty(virtualPath))
			{
				throw new ArgumentException(CommonResources.Argument_Cannot_Be_Null_Or_Empty, "virtualPath");
			}
			if (generatedCode == null)
			{
				throw new ArgumentNullException("generatedCode");
			}
			this.VirtualPath = virtualPath;
			this.PhysicalPath = physicalPath;
			this.GeneratedCode = generatedCode;
		}

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the generated code to complete the event argument.</summary>
		/// <returns>The generated code to complete the event argument.</returns>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x00010FA2 File Offset: 0x0000F1A2
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x00010FAA File Offset: 0x0000F1AA
		public CodeCompileUnit GeneratedCode { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the virtual path of the code generation.</summary>
		/// <returns>The virtual path of the code generation.</returns>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060003D9 RID: 985 RVA: 0x00010FB3 File Offset: 0x0000F1B3
		// (set) Token: 0x060003DA RID: 986 RVA: 0x00010FBB File Offset: 0x0000F1BB
		public string VirtualPath { get; private set; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the physical path for the code generation.</summary>
		/// <returns>The physical path for the code generation.</returns>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060003DB RID: 987 RVA: 0x00010FC4 File Offset: 0x0000F1C4
		// (set) Token: 0x060003DC RID: 988 RVA: 0x00010FCC File Offset: 0x0000F1CC
		public string PhysicalPath { get; private set; }
	}
}
