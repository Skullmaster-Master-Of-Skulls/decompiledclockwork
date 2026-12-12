using System;

namespace System.Web.Configuration
{
	// Token: 0x020006B0 RID: 1712
	internal class CapabilitiesAssignment : CapabilitiesRule
	{
		// Token: 0x06005306 RID: 21254 RVA: 0x00123F58 File Offset: 0x00122158
		internal CapabilitiesAssignment(string var, CapabilitiesPattern pat)
		{
			this._type = 1;
			this._var = var;
			this._pat = pat;
		}

		// Token: 0x06005307 RID: 21255 RVA: 0x00123F75 File Offset: 0x00122175
		internal override void Evaluate(CapabilitiesState state)
		{
			state.SetVariable(this._var, this._pat.Expand(state));
			state.Exit = false;
		}

		// Token: 0x04002B83 RID: 11139
		internal string _var;

		// Token: 0x04002B84 RID: 11140
		internal CapabilitiesPattern _pat;
	}
}
