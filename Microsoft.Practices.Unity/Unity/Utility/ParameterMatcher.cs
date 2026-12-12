using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace Microsoft.Practices.Unity.Utility
{
	/// <summary>
	/// A utility class that handles the logic of matching parameter
	/// lists, so we can find the right constructor and method overloads.
	/// </summary>
	// Token: 0x020000AC RID: 172
	public class ParameterMatcher
	{
		/// <summary>
		/// Create a new <see cref="T:Microsoft.Practices.Unity.Utility.ParameterMatcher" /> that will attempt to
		/// match the given parameter types.
		/// </summary>
		/// <param name="parametersToMatch">Target parameters to match against.</param>
		// Token: 0x06000362 RID: 866 RVA: 0x0000AEE3 File Offset: 0x000090E3
		public ParameterMatcher(IEnumerable<InjectionParameterValue> parametersToMatch)
		{
			this.parametersToMatch = new List<InjectionParameterValue>(parametersToMatch);
		}

		/// <summary>
		/// Tests to see if the given set of types matches the ones
		/// we're looking for.
		/// </summary>
		/// <param name="candidate">parameter list to look for.</param>
		/// <returns>true if they match, false if they don't.</returns>
		// Token: 0x06000363 RID: 867 RVA: 0x0000AEF8 File Offset: 0x000090F8
		public virtual bool Matches(IEnumerable<Type> candidate)
		{
			List<Type> list = new List<Type>(candidate);
			if (this.parametersToMatch.Count == list.Count)
			{
				for (int i = 0; i < this.parametersToMatch.Count; i++)
				{
					if (!this.parametersToMatch[i].MatchesType(list[i]))
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		/// <summary>
		/// Tests to see if the given set of types matches the ones we're looking for.
		/// </summary>
		/// <param name="candidate">Candidate method signature to look for.</param>
		/// <returns>True if they match, false if they don't.</returns>
		// Token: 0x06000364 RID: 868 RVA: 0x0000AF5C File Offset: 0x0000915C
		public virtual bool Matches(IEnumerable<ParameterInfo> candidate)
		{
			return this.Matches(candidate.Select<ParameterInfo, Type>((ParameterInfo pi) => pi.ParameterType));
		}

		// Token: 0x040000C3 RID: 195
		private readonly List<InjectionParameterValue> parametersToMatch;
	}
}
