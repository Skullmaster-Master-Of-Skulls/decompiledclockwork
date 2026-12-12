using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections;
using System.Globalization;
using System.IO;

namespace System.Data.Design
{
	/// <summary>This class is used to generate a database query method signature, as it will be created by the typed dataset generator.</summary>
	// Token: 0x02000250 RID: 592
	public class MethodSignatureGenerator
	{
		/// <summary>Gets or sets the <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> object.</summary>
		/// <returns>The <see cref="T:System.CodeDom.Compiler.CodeDomProvider" /> object, which provides code generation and code compilation interfaces for generating code and managing compilation for a single programming language. Code generators can be used to generate code in a particular language, and code compilers can be used to compile code into assemblies.</returns>
		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x060016C5 RID: 5829 RVA: 0x0007D1F6 File Offset: 0x0007B3F6
		// (set) Token: 0x060016C6 RID: 5830 RVA: 0x0007D1FE File Offset: 0x0007B3FE
		public CodeDomProvider CodeProvider
		{
			get
			{
				return this.codeProvider;
			}
			set
			{
				this.codeProvider = value;
			}
		}

		/// <summary>Gets or sets the type of object that the query will fill.</summary>
		/// <returns>The type of object that the query will fill. The type will be either <see cref="T:System.Data.DataSet" /> or <see cref="T:System.Data.DataTable" />.</returns>
		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x060016C7 RID: 5831 RVA: 0x0007D207 File Offset: 0x0007B407
		// (set) Token: 0x060016C8 RID: 5832 RVA: 0x0007D20F File Offset: 0x0007B40F
		public Type ContainerParameterType
		{
			get
			{
				return this.containerParameterType;
			}
			set
			{
				if (value != typeof(DataSet) && value != typeof(DataTable))
				{
					throw new InternalException("Unsupported container parameter type.");
				}
				this.containerParameterType = value;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the signature generated needs to return a <see cref="T:System.Data.DataTable" /> object.</summary>
		/// <returns>
		///   <see langword="true" /> if the signature generated needs to return a data table; otherwise, <see langword="false" />.</returns>
		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x060016C9 RID: 5833 RVA: 0x0007D247 File Offset: 0x0007B447
		// (set) Token: 0x060016CA RID: 5834 RVA: 0x0007D24F File Offset: 0x0007B44F
		public bool IsGetMethod
		{
			get
			{
				return this.getMethod;
			}
			set
			{
				this.getMethod = value;
			}
		}

		/// <summary>Gets or sets a Boolean value specifying whether the method supports paging.</summary>
		/// <returns>A Boolean value specifying whether the method supports paging: <see langword="True" /> if the method supports paging; <see langword="False" /> if it does not.</returns>
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060016CB RID: 5835 RVA: 0x0007D258 File Offset: 0x0007B458
		// (set) Token: 0x060016CC RID: 5836 RVA: 0x0007D260 File Offset: 0x0007B460
		public bool PagingMethod
		{
			get
			{
				return this.pagingMethod;
			}
			set
			{
				this.pagingMethod = value;
			}
		}

		/// <summary>Gets or sets the category of types to use for parameters.</summary>
		/// <returns>A <see langword="ParameterGenerationOption" /> value specifying the category of types to use for parameters: <see cref="F:System.Data.Design.ParameterGenerationOption.ClrTypes" /> (the default), <see cref="F:System.Data.Design.ParameterGenerationOption.SqlTypes" />, or <see cref="F:System.Data.Design.ParameterGenerationOption.Objects" />.</returns>
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x0007D269 File Offset: 0x0007B469
		// (set) Token: 0x060016CE RID: 5838 RVA: 0x0007D271 File Offset: 0x0007B471
		public ParameterGenerationOption ParameterOption
		{
			get
			{
				return this.parameterOption;
			}
			set
			{
				this.parameterOption = value;
			}
		}

		/// <summary>Gets or sets the type name of the typed table to fill.</summary>
		/// <returns>A string indicating the type name of the typed table to fill.</returns>
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x0007D27A File Offset: 0x0007B47A
		// (set) Token: 0x060016D0 RID: 5840 RVA: 0x0007D282 File Offset: 0x0007B482
		public string TableClassName
		{
			get
			{
				return this.tableClassName;
			}
			set
			{
				this.tableClassName = value;
			}
		}

		/// <summary>Gets or sets the type name of the typed dataset to be filled.</summary>
		/// <returns>A string representing the type name of the typed dataset to be filled.</returns>
		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x0007D28B File Offset: 0x0007B48B
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x0007D293 File Offset: 0x0007B493
		public string DataSetClassName
		{
			get
			{
				return this.datasetClassName;
			}
			set
			{
				this.datasetClassName = value;
			}
		}

		/// <summary>Sets the schema of the design table for which the database query method will be generated.</summary>
		/// <param name="designTableContent">A string representation of the table schema.</param>
		// Token: 0x060016D3 RID: 5843 RVA: 0x0007D29C File Offset: 0x0007B49C
		public void SetDesignTableContent(string designTableContent)
		{
			DesignDataSource designDataSource = new DesignDataSource();
			StringReader stringReader = new StringReader(designTableContent);
			designDataSource.ReadXmlSchema(stringReader, null);
			if (designDataSource.DesignTables == null || designDataSource.DesignTables.Count != 1)
			{
				throw new InternalException("Unexpected number of sources in deserialized DataSource.");
			}
			IEnumerator enumerator = designDataSource.DesignTables.GetEnumerator();
			enumerator.MoveNext();
			this.designTable = (DesignTable)enumerator.Current;
		}

		/// <summary>Sets the database query for which the method signature will be generated.</summary>
		/// <param name="methodSourceContent">A string representation of the database query.</param>
		// Token: 0x060016D4 RID: 5844 RVA: 0x0007D304 File Offset: 0x0007B504
		public void SetMethodSourceContent(string methodSourceContent)
		{
			DesignDataSource designDataSource = new DesignDataSource();
			StringReader stringReader = new StringReader(methodSourceContent);
			designDataSource.ReadXmlSchema(stringReader, null);
			if (designDataSource.Sources == null || designDataSource.Sources.Count != 1)
			{
				throw new InternalException("Unexpected number of sources in deserialized DataSource.");
			}
			IEnumerator enumerator = designDataSource.Sources.GetEnumerator();
			enumerator.MoveNext();
			this.methodSource = (DbSource)enumerator.Current;
		}

		/// <summary>Returns a string representing the database query method signature, as generated by the typed dataset generator.</summary>
		/// <returns>A string representing the database query method signature, as generated by the typed dataset generator.</returns>
		// Token: 0x060016D5 RID: 5845 RVA: 0x0007D36C File Offset: 0x0007B56C
		public string GenerateMethodSignature()
		{
			if (this.codeProvider == null)
			{
				throw new ArgumentException("codeProvider");
			}
			if (this.methodSource == null)
			{
				throw new ArgumentException("MethodSource");
			}
			string text = null;
			CodeTypeDeclaration codeTypeDeclaration = this.GenerateMethodWrapper(out text);
			StringWriter stringWriter = new StringWriter(CultureInfo.CurrentCulture);
			this.codeProvider.GenerateCodeFromType(codeTypeDeclaration, stringWriter, null);
			string text2 = stringWriter.GetStringBuilder().ToString();
			string[] array = text2.Split(Environment.NewLine.ToCharArray());
			foreach (string text3 in array)
			{
				if (text3.Contains(text))
				{
					return text3.Trim().TrimEnd(new char[] { MethodSignatureGenerator.endOfStatement });
				}
			}
			return null;
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x0007D428 File Offset: 0x0007B628
		private CodeTypeDeclaration GenerateMethodWrapper(out string methodName)
		{
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("Wrapper");
			codeTypeDeclaration.IsInterface = true;
			CodeMemberMethod codeMemberMethod = this.GenerateMethod();
			codeTypeDeclaration.Members.Add(codeMemberMethod);
			methodName = codeMemberMethod.Name;
			return codeTypeDeclaration;
		}

		/// <summary>Returns the code member method representing the database query, as generated by the typed dataset generator.</summary>
		/// <returns>The <see cref="T:System.CodeDom.CodeMemberMethod" /> object representing the database query, as generated by the typed dataset generator.</returns>
		// Token: 0x060016D7 RID: 5847 RVA: 0x0007D464 File Offset: 0x0007B664
		public CodeMemberMethod GenerateMethod()
		{
			if (this.codeProvider == null)
			{
				throw new ArgumentException("codeProvider");
			}
			if (this.methodSource == null)
			{
				throw new ArgumentException("MethodSource");
			}
			QueryGeneratorBase queryGeneratorBase;
			if (this.methodSource.QueryType == QueryType.Rowset && this.methodSource.CommandOperation == CommandOperation.Select)
			{
				queryGeneratorBase = new QueryGenerator(null);
				queryGeneratorBase.ContainerParameterTypeName = this.GetParameterTypeName();
				queryGeneratorBase.ContainerParameterName = this.GetParameterName();
				queryGeneratorBase.ContainerParameterType = this.containerParameterType;
			}
			else
			{
				queryGeneratorBase = new FunctionGenerator(null);
			}
			queryGeneratorBase.DeclarationOnly = true;
			queryGeneratorBase.CodeProvider = this.codeProvider;
			queryGeneratorBase.MethodSource = this.methodSource;
			queryGeneratorBase.MethodName = this.GetMethodName();
			queryGeneratorBase.ParameterOption = this.parameterOption;
			queryGeneratorBase.GeneratePagingMethod = this.pagingMethod;
			queryGeneratorBase.GenerateGetMethod = this.getMethod;
			return queryGeneratorBase.Generate();
		}

		/// <summary>Returns a code type declaration containing the Insert, Update, and Delete methods associated with the database query.</summary>
		/// <returns>A <see cref="T:System.CodeDom.CodeTypeDeclaration" /> object containing the <see langword="Insert" />, <see langword="Update" />, and <see langword="Delete" /> methods associated with the database query.</returns>
		// Token: 0x060016D8 RID: 5848 RVA: 0x0007D540 File Offset: 0x0007B740
		public CodeTypeDeclaration GenerateUpdatingMethods()
		{
			if (this.designTable == null)
			{
				throw new InternalException("DesignTable should not be null.");
			}
			if (StringUtil.Empty(this.datasetClassName))
			{
				throw new InternalException("DatasetClassName should not be empty.");
			}
			CodeTypeDeclaration codeTypeDeclaration = new CodeTypeDeclaration("wrapper");
			codeTypeDeclaration.IsInterface = true;
			new QueryHandler(this.codeProvider, this.designTable)
			{
				DeclarationsOnly = true
			}.AddUpdateQueriesToDataComponent(codeTypeDeclaration, this.datasetClassName, this.codeProvider);
			return codeTypeDeclaration;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x0007D5B7 File Offset: 0x0007B7B7
		private string GetParameterName()
		{
			if (this.containerParameterType == typeof(DataTable))
			{
				return "dataTable";
			}
			return "dataSet";
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x0007D5DC File Offset: 0x0007B7DC
		private string GetParameterTypeName()
		{
			if (StringUtil.Empty(this.datasetClassName))
			{
				throw new InternalException("DatasetClassName should not be empty.");
			}
			if (!(this.containerParameterType == typeof(DataTable)))
			{
				return this.datasetClassName;
			}
			if (StringUtil.Empty(this.tableClassName))
			{
				throw new InternalException("TableClassName should not be empty.");
			}
			return CodeGenHelper.GetTypeName(this.codeProvider, this.datasetClassName, this.tableClassName);
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0007D650 File Offset: 0x0007B850
		private string GetMethodName()
		{
			if (this.methodSource.QueryType == QueryType.Rowset)
			{
				if (this.getMethod)
				{
					if (this.pagingMethod)
					{
						if (this.methodSource.GeneratorGetMethodNameForPaging != null)
						{
							return this.methodSource.GeneratorGetMethodNameForPaging;
						}
						return this.methodSource.GetMethodName + DataComponentNameHandler.PagingMethodSuffix;
					}
					else
					{
						if (this.methodSource.GeneratorGetMethodName != null)
						{
							return this.methodSource.GeneratorGetMethodName;
						}
						return this.methodSource.GetMethodName;
					}
				}
				else if (this.pagingMethod)
				{
					if (this.methodSource.GeneratorSourceNameForPaging != null)
					{
						return this.methodSource.GeneratorSourceNameForPaging;
					}
					return this.methodSource.Name + DataComponentNameHandler.PagingMethodSuffix;
				}
				else
				{
					if (this.methodSource.GeneratorSourceName != null)
					{
						return this.methodSource.GeneratorSourceName;
					}
					return this.methodSource.Name;
				}
			}
			else
			{
				if (this.methodSource.GeneratorSourceName != null)
				{
					return this.methodSource.GeneratorSourceName;
				}
				return this.methodSource.Name;
			}
		}

		// Token: 0x04000BA1 RID: 2977
		private static readonly char endOfStatement = ';';

		// Token: 0x04000BA2 RID: 2978
		private CodeDomProvider codeProvider;

		// Token: 0x04000BA3 RID: 2979
		private DbSource methodSource;

		// Token: 0x04000BA4 RID: 2980
		private Type containerParameterType = typeof(DataSet);

		// Token: 0x04000BA5 RID: 2981
		private bool pagingMethod;

		// Token: 0x04000BA6 RID: 2982
		private bool getMethod;

		// Token: 0x04000BA7 RID: 2983
		private ParameterGenerationOption parameterOption;

		// Token: 0x04000BA8 RID: 2984
		private string tableClassName;

		// Token: 0x04000BA9 RID: 2985
		private string datasetClassName;

		// Token: 0x04000BAA RID: 2986
		private DesignTable designTable;
	}
}
