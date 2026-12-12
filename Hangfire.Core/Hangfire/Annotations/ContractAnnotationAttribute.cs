using System;

namespace Hangfire.Annotations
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
	// Token: 0x02000096 RID: 150
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	public sealed class ContractAnnotationAttribute : Attribute
	{
		// Token: 0x0600044E RID: 1102 RVA: 0x0000B228 File Offset: 0x00009428
		public ContractAnnotationAttribute([NotNull] string contract)
			: this(contract, false)
		{
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0000B234 File Offset: 0x00009434
		public ContractAnnotationAttribute([NotNull] string contract, bool forceFullStates)
		{
			this.Contract = contract;
			this.ForceFullStates = forceFullStates;
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0000B24C File Offset: 0x0000944C
		// (set) Token: 0x06000451 RID: 1105 RVA: 0x0000B254 File Offset: 0x00009454
		public string Contract { get; private set; }

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x0000B260 File Offset: 0x00009460
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0000B268 File Offset: 0x00009468
		public bool ForceFullStates { get; private set; }
	}
}
