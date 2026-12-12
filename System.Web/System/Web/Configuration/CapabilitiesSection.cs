using System;
using System.Collections;
using System.Text.RegularExpressions;

namespace System.Web.Configuration
{
	// Token: 0x020006B3 RID: 1715
	internal class CapabilitiesSection : CapabilitiesRule
	{
		// Token: 0x0600530F RID: 21263 RVA: 0x00124257 File Offset: 0x00122457
		internal CapabilitiesSection(int type, DelayedRegex regex, CapabilitiesPattern expr, ArrayList rulelist)
		{
			this._type = type;
			this._regex = regex;
			this._expr = expr;
			this._rules = (CapabilitiesRule[])rulelist.ToArray(typeof(CapabilitiesRule));
		}

		// Token: 0x06005310 RID: 21264 RVA: 0x00124290 File Offset: 0x00122490
		internal override void Evaluate(CapabilitiesState state)
		{
			state.Exit = false;
			if (this._regex != null)
			{
				Match match = this._regex.Match(this._expr.Expand(state));
				if (!match.Success)
				{
					return;
				}
				state.AddMatch(this._regex, match);
			}
			for (int i = 0; i < this._rules.Length; i++)
			{
				this._rules[i].Evaluate(state);
				if (state.Exit)
				{
					break;
				}
			}
			if (this._regex != null)
			{
				state.PopMatch();
			}
			state.Exit = this.Type == 3;
		}

		// Token: 0x04002B94 RID: 11156
		internal CapabilitiesPattern _expr;

		// Token: 0x04002B95 RID: 11157
		internal DelayedRegex _regex;

		// Token: 0x04002B96 RID: 11158
		internal CapabilitiesRule[] _rules;
	}
}
