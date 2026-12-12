using System;

namespace System.Web.Configuration
{
	// Token: 0x020006B5 RID: 1717
	internal class CapabilitiesUse : CapabilitiesRule
	{
		// Token: 0x0600531E RID: 21278 RVA: 0x00124511 File Offset: 0x00122711
		internal CapabilitiesUse(string var, string asParam)
		{
			this._var = var;
			this._as = asParam;
		}

		// Token: 0x0600531F RID: 21279 RVA: 0x00124527 File Offset: 0x00122727
		internal override void Evaluate(CapabilitiesState state)
		{
			state.SetVariable(this._as, state.ResolveServerVariable(this._var));
			state.Exit = false;
		}

		// Token: 0x04002B9D RID: 11165
		internal string _var;

		// Token: 0x04002B9E RID: 11166
		internal string _as;
	}
}
