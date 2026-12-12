using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Policy;
using Microsoft.Win32.SafeHandles;

namespace System.CodeDom.Compiler
{
	/// <summary>Represents the parameters used to invoke a compiler.</summary>
	// Token: 0x02000676 RID: 1654
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class CompilerParameters
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class.</summary>
		// Token: 0x06003CD9 RID: 15577 RVA: 0x000FA974 File Offset: 0x000F8B74
		public CompilerParameters()
			: this(null, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class using the specified assembly names.</summary>
		/// <param name="assemblyNames">The names of the assemblies to reference.</param>
		// Token: 0x06003CDA RID: 15578 RVA: 0x000FA97E File Offset: 0x000F8B7E
		public CompilerParameters(string[] assemblyNames)
			: this(assemblyNames, null, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class using the specified assembly names and output file name.</summary>
		/// <param name="assemblyNames">The names of the assemblies to reference.</param>
		/// <param name="outputName">The output file name.</param>
		// Token: 0x06003CDB RID: 15579 RVA: 0x000FA989 File Offset: 0x000F8B89
		public CompilerParameters(string[] assemblyNames, string outputName)
			: this(assemblyNames, outputName, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.CodeDom.Compiler.CompilerParameters" /> class using the specified assembly names, output name, and a value indicating whether to include debug information.</summary>
		/// <param name="assemblyNames">The names of the assemblies to reference.</param>
		/// <param name="outputName">The output file name.</param>
		/// <param name="includeDebugInformation">
		///   <see langword="true" /> to include debug information; <see langword="false" /> to exclude debug information.</param>
		// Token: 0x06003CDC RID: 15580 RVA: 0x000FA994 File Offset: 0x000F8B94
		public CompilerParameters(string[] assemblyNames, string outputName, bool includeDebugInformation)
		{
			if (assemblyNames != null)
			{
				this.ReferencedAssemblies.AddRange(assemblyNames);
			}
			this.outputName = outputName;
			this.includeDebugInformation = includeDebugInformation;
		}

		/// <summary>Gets or sets the name of the core or standard assembly that contains basic types such as <see cref="T:System.Object" />, <see cref="T:System.String" />, or <see cref="T:System.Int32" />.</summary>
		/// <returns>The name of the core assembly that contains basic types.</returns>
		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06003CDD RID: 15581 RVA: 0x000FA9F7 File Offset: 0x000F8BF7
		// (set) Token: 0x06003CDE RID: 15582 RVA: 0x000FA9FF File Offset: 0x000F8BFF
		public string CoreAssemblyFileName
		{
			get
			{
				return this.coreAssemblyFileName;
			}
			set
			{
				this.coreAssemblyFileName = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to generate an executable.</summary>
		/// <returns>
		///   <see langword="true" /> if an executable should be generated; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06003CDF RID: 15583 RVA: 0x000FAA08 File Offset: 0x000F8C08
		// (set) Token: 0x06003CE0 RID: 15584 RVA: 0x000FAA10 File Offset: 0x000F8C10
		public bool GenerateExecutable
		{
			get
			{
				return this.generateExecutable;
			}
			set
			{
				this.generateExecutable = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to generate the output in memory.</summary>
		/// <returns>
		///   <see langword="true" /> if the compiler should generate the output in memory; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06003CE1 RID: 15585 RVA: 0x000FAA19 File Offset: 0x000F8C19
		// (set) Token: 0x06003CE2 RID: 15586 RVA: 0x000FAA21 File Offset: 0x000F8C21
		public bool GenerateInMemory
		{
			get
			{
				return this.generateInMemory;
			}
			set
			{
				this.generateInMemory = value;
			}
		}

		/// <summary>Gets the assemblies referenced by the current project.</summary>
		/// <returns>A collection that contains the assembly names that are referenced by the source to compile.</returns>
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003CE3 RID: 15587 RVA: 0x000FAA2A File Offset: 0x000F8C2A
		public StringCollection ReferencedAssemblies
		{
			get
			{
				return this.assemblyNames;
			}
		}

		/// <summary>Gets or sets the name of the main class.</summary>
		/// <returns>The name of the main class.</returns>
		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003CE4 RID: 15588 RVA: 0x000FAA32 File Offset: 0x000F8C32
		// (set) Token: 0x06003CE5 RID: 15589 RVA: 0x000FAA3A File Offset: 0x000F8C3A
		public string MainClass
		{
			get
			{
				return this.mainClass;
			}
			set
			{
				this.mainClass = value;
			}
		}

		/// <summary>Gets or sets the name of the output assembly.</summary>
		/// <returns>The name of the output assembly.</returns>
		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06003CE6 RID: 15590 RVA: 0x000FAA43 File Offset: 0x000F8C43
		// (set) Token: 0x06003CE7 RID: 15591 RVA: 0x000FAA4B File Offset: 0x000F8C4B
		public string OutputAssembly
		{
			get
			{
				return this.outputName;
			}
			set
			{
				this.outputName = value;
			}
		}

		/// <summary>Gets or sets the collection that contains the temporary files.</summary>
		/// <returns>A collection that contains the temporary files.</returns>
		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06003CE8 RID: 15592 RVA: 0x000FAA54 File Offset: 0x000F8C54
		// (set) Token: 0x06003CE9 RID: 15593 RVA: 0x000FAA6F File Offset: 0x000F8C6F
		public TempFileCollection TempFiles
		{
			get
			{
				if (this.tempFiles == null)
				{
					this.tempFiles = new TempFileCollection();
				}
				return this.tempFiles;
			}
			set
			{
				this.tempFiles = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to include debug information in the compiled executable.</summary>
		/// <returns>
		///   <see langword="true" /> if debug information should be generated; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06003CEA RID: 15594 RVA: 0x000FAA78 File Offset: 0x000F8C78
		// (set) Token: 0x06003CEB RID: 15595 RVA: 0x000FAA80 File Offset: 0x000F8C80
		public bool IncludeDebugInformation
		{
			get
			{
				return this.includeDebugInformation;
			}
			set
			{
				this.includeDebugInformation = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to treat warnings as errors.</summary>
		/// <returns>
		///   <see langword="true" /> if warnings should be treated as errors; otherwise, <see langword="false" />.</returns>
		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06003CEC RID: 15596 RVA: 0x000FAA89 File Offset: 0x000F8C89
		// (set) Token: 0x06003CED RID: 15597 RVA: 0x000FAA91 File Offset: 0x000F8C91
		public bool TreatWarningsAsErrors
		{
			get
			{
				return this.treatWarningsAsErrors;
			}
			set
			{
				this.treatWarningsAsErrors = value;
			}
		}

		/// <summary>Gets or sets the warning level at which the compiler aborts compilation.</summary>
		/// <returns>The warning level at which the compiler aborts compilation.</returns>
		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06003CEE RID: 15598 RVA: 0x000FAA9A File Offset: 0x000F8C9A
		// (set) Token: 0x06003CEF RID: 15599 RVA: 0x000FAAA2 File Offset: 0x000F8CA2
		public int WarningLevel
		{
			get
			{
				return this.warningLevel;
			}
			set
			{
				this.warningLevel = value;
			}
		}

		/// <summary>Gets or sets optional command-line arguments to use when invoking the compiler.</summary>
		/// <returns>Any additional command-line arguments for the compiler.</returns>
		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x000FAAAB File Offset: 0x000F8CAB
		// (set) Token: 0x06003CF1 RID: 15601 RVA: 0x000FAAB3 File Offset: 0x000F8CB3
		public string CompilerOptions
		{
			get
			{
				return this.compilerOptions;
			}
			set
			{
				this.compilerOptions = value;
			}
		}

		/// <summary>Gets or sets the file name of a Win32 resource file to link into the compiled assembly.</summary>
		/// <returns>A Win32 resource file that will be linked into the compiled assembly.</returns>
		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003CF2 RID: 15602 RVA: 0x000FAABC File Offset: 0x000F8CBC
		// (set) Token: 0x06003CF3 RID: 15603 RVA: 0x000FAAC4 File Offset: 0x000F8CC4
		public string Win32Resource
		{
			get
			{
				return this.win32Resource;
			}
			set
			{
				this.win32Resource = value;
			}
		}

		/// <summary>Gets the .NET Framework resource files to include when compiling the assembly output.</summary>
		/// <returns>A collection that contains the file paths of .NET Framework resources to include in the generated assembly.</returns>
		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003CF4 RID: 15604 RVA: 0x000FAACD File Offset: 0x000F8CCD
		[ComVisible(false)]
		public StringCollection EmbeddedResources
		{
			get
			{
				return this.embeddedResources;
			}
		}

		/// <summary>Gets the .NET Framework resource files that are referenced in the current source.</summary>
		/// <returns>A collection that contains the file paths of .NET Framework resources that are referenced by the source.</returns>
		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003CF5 RID: 15605 RVA: 0x000FAAD5 File Offset: 0x000F8CD5
		[ComVisible(false)]
		public StringCollection LinkedResources
		{
			get
			{
				return this.linkedResources;
			}
		}

		/// <summary>Gets or sets the user token to use when creating the compiler process.</summary>
		/// <returns>The user token to use.</returns>
		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003CF6 RID: 15606 RVA: 0x000FAADD File Offset: 0x000F8CDD
		// (set) Token: 0x06003CF7 RID: 15607 RVA: 0x000FAAF8 File Offset: 0x000F8CF8
		public IntPtr UserToken
		{
			get
			{
				if (this.userToken != null)
				{
					return this.userToken.DangerousGetHandle();
				}
				return IntPtr.Zero;
			}
			set
			{
				if (this.userToken != null)
				{
					this.userToken.Close();
				}
				this.userToken = new SafeUserTokenHandle(value, false);
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06003CF8 RID: 15608 RVA: 0x000FAB1A File Offset: 0x000F8D1A
		internal SafeUserTokenHandle SafeUserToken
		{
			get
			{
				return this.userToken;
			}
		}

		/// <summary>Specifies an evidence object that represents the security policy permissions to grant the compiled assembly.</summary>
		/// <returns>An  object that represents the security policy permissions to grant the compiled assembly.</returns>
		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06003CF9 RID: 15609 RVA: 0x000FAB24 File Offset: 0x000F8D24
		// (set) Token: 0x06003CFA RID: 15610 RVA: 0x000FAB48 File Offset: 0x000F8D48
		[Obsolete("CAS policy is obsolete and will be removed in a future release of the .NET Framework. Please see http://go2.microsoft.com/fwlink/?LinkId=131738 for more information.")]
		public Evidence Evidence
		{
			get
			{
				Evidence evidence = null;
				if (this.evidence != null)
				{
					evidence = this.evidence.Clone();
				}
				return evidence;
			}
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true)]
			set
			{
				if (value != null)
				{
					this.evidence = value.Clone();
					return;
				}
				this.evidence = null;
			}
		}

		// Token: 0x04002C64 RID: 11364
		[OptionalField]
		private string coreAssemblyFileName = string.Empty;

		// Token: 0x04002C65 RID: 11365
		private StringCollection assemblyNames = new StringCollection();

		// Token: 0x04002C66 RID: 11366
		[OptionalField]
		private StringCollection embeddedResources = new StringCollection();

		// Token: 0x04002C67 RID: 11367
		[OptionalField]
		private StringCollection linkedResources = new StringCollection();

		// Token: 0x04002C68 RID: 11368
		private string outputName;

		// Token: 0x04002C69 RID: 11369
		private string mainClass;

		// Token: 0x04002C6A RID: 11370
		private bool generateInMemory;

		// Token: 0x04002C6B RID: 11371
		private bool includeDebugInformation;

		// Token: 0x04002C6C RID: 11372
		private int warningLevel = -1;

		// Token: 0x04002C6D RID: 11373
		private string compilerOptions;

		// Token: 0x04002C6E RID: 11374
		private string win32Resource;

		// Token: 0x04002C6F RID: 11375
		private bool treatWarningsAsErrors;

		// Token: 0x04002C70 RID: 11376
		private bool generateExecutable;

		// Token: 0x04002C71 RID: 11377
		private TempFileCollection tempFiles;

		// Token: 0x04002C72 RID: 11378
		[NonSerialized]
		private SafeUserTokenHandle userToken;

		// Token: 0x04002C73 RID: 11379
		private Evidence evidence;
	}
}
