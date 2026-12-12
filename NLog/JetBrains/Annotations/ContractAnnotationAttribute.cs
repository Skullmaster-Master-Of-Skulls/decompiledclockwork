using System;

namespace JetBrains.Annotations
{
	/// <summary>
	/// Describes dependency between method input and output
	/// </summary>
	/// <syntax>
	/// <p>Function Definition Table syntax:</p>
	/// <list>
	/// <item>FDT      ::= FDTRow [;FDTRow]*</item>
	/// <item>FDTRow   ::= Input =&gt; Output | Output &lt;= Input</item>
	/// <item>Input    ::= ParameterName: Value [, Input]*</item>
	/// <item>Output   ::= [ParameterName: Value]* {halt|stop|void|nothing|Value}</item>
	/// <item>Value    ::= true | false | null | notnull | canbenull</item>
	/// </list>
	/// If method has single input parameter, it's name could be omitted.<br />
	/// Using <c>halt</c> (or <c>void</c>/<c>nothing</c>, which is the same)
	/// for method output means that the methos doesn't return normally.<br />
	/// <c>canbenull</c> annotation is only applicable for output parameters.<br />
	/// You can use multiple <c>[ContractAnnotation]</c> for each FDT row,
	/// or use single attribute with rows separated by semicolon.<br />
	/// </syntax>
	/// <examples><list>
	/// <item><code>
	/// [ContractAnnotation("=&gt; halt")]
	/// public void TerminationMethod()
	/// </code></item>
	/// <item><code>
	/// [ContractAnnotation("halt &lt;= condition: false")]
	/// public void Assert(bool condition, string text) // regular assertion method
	/// </code></item>
	/// <item><code>
	/// [ContractAnnotation("s:null =&gt; true")]
	/// public bool IsNullOrEmpty(string s) // string.IsNullOrEmpty()
	/// </code></item>
	/// <item><code>
	/// // A method that returns null if the parameter is null, and not null if the parameter is not null
	/// [ContractAnnotation("null =&gt; null; notnull =&gt; notnull")]
	/// public object Transform(object data) 
	/// </code></item>
	/// <item><code>
	/// [ContractAnnotation("s:null=&gt;false; =&gt;true,result:notnull; =&gt;false, result:null")]
	/// public bool TryParse(string s, out Person result)
	/// </code></item>
	/// </list></examples>
	// Token: 0x02000007 RID: 7
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
	internal sealed class ContractAnnotationAttribute : Attribute
	{
		// Token: 0x0600000B RID: 11 RVA: 0x00002130 File Offset: 0x00000330
		public ContractAnnotationAttribute([NotNull] string contract)
			: this(contract, false)
		{
		}

		// Token: 0x0600000C RID: 12 RVA: 0x0000213A File Offset: 0x0000033A
		public ContractAnnotationAttribute([NotNull] string contract, bool forceFullStates)
		{
			this.Contract = contract;
			this.ForceFullStates = forceFullStates;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002150 File Offset: 0x00000350
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002158 File Offset: 0x00000358
		public string Contract { get; private set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002161 File Offset: 0x00000361
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002169 File Offset: 0x00000369
		public bool ForceFullStates { get; private set; }
	}
}
