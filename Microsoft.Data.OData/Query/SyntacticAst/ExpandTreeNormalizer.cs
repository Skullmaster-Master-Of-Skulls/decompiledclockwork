using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Data.OData.Query.SyntacticAst
{
	/// <summary>
	/// Translator from the old expand syntax tree to the new Expand Option syntax tree
	/// </summary>
	// Token: 0x02000027 RID: 39
	internal static class ExpandTreeNormalizer
	{
		/// <summary>
		/// Normalize an expand syntax tree into the new ExpandOption syntax.
		/// </summary>
		/// <param name="treeToNormalize">the tree to normalize</param>
		/// <returns>a new tree, in the new ExpandOption syntax</returns>
		// Token: 0x060000FD RID: 253 RVA: 0x00004C90 File Offset: 0x00002E90
		public static ExpandToken NormalizeExpandTree(ExpandToken treeToNormalize)
		{
			ExpandToken expandToken = ExpandTreeNormalizer.InvertPaths(treeToNormalize);
			return ExpandTreeNormalizer.CombineTerms(expandToken);
		}

		/// <summary>
		/// Invert the all of the paths in an expandToken, such that they are now in the same order as they are present in the 
		/// base url
		/// </summary>
		/// <param name="treeToInvert">the tree to invert paths on</param>
		/// <returns>a new tree with all of its paths inverted</returns>
		// Token: 0x060000FE RID: 254 RVA: 0x00004CAC File Offset: 0x00002EAC
		public static ExpandToken InvertPaths(ExpandToken treeToInvert)
		{
			List<ExpandTermToken> list = new List<ExpandTermToken>();
			foreach (ExpandTermToken expandTermToken in treeToInvert.ExpandTerms)
			{
				PathReverser pathReverser = new PathReverser();
				PathSegmentToken pathSegmentToken = expandTermToken.PathToNavProp.Accept<PathSegmentToken>(pathReverser);
				ExpandTermToken expandTermToken2 = new ExpandTermToken(pathSegmentToken, expandTermToken.FilterOption, expandTermToken.OrderByOption, expandTermToken.TopOption, expandTermToken.SkipOption, expandTermToken.InlineCountOption, expandTermToken.SelectOption, expandTermToken.ExpandOption);
				list.Add(expandTermToken2);
			}
			return new ExpandToken(list);
		}

		/// <summary>
		/// Collapse all redundant terms in an expand tree
		/// </summary>
		/// <param name="treeToCollapse">the tree to collapse</param>
		/// <returns>A new tree with all redundant terms collapsed.</returns>
		// Token: 0x060000FF RID: 255 RVA: 0x00004D50 File Offset: 0x00002F50
		public static ExpandToken CombineTerms(ExpandToken treeToCollapse)
		{
			Dictionary<PathSegmentToken, ExpandTermToken> dictionary = new Dictionary<PathSegmentToken, ExpandTermToken>(new PathSegmentTokenEqualityComparer());
			foreach (ExpandTermToken expandTermToken in treeToCollapse.ExpandTerms)
			{
				ExpandTermToken expandTermToken2 = ExpandTreeNormalizer.BuildSubExpandTree(expandTermToken);
				ExpandTreeNormalizer.AddOrCombine(dictionary, expandTermToken2);
			}
			return new ExpandToken(dictionary.Values);
		}

		/// <summary>
		/// Expand all the PathTokens in a particular term into their own separate terms.
		/// </summary>
		/// <param name="termToExpand">the term to expand</param>
		/// <returns>a new ExpandTermToken with each PathToken at its own level.</returns>
		// Token: 0x06000100 RID: 256 RVA: 0x00004DBC File Offset: 0x00002FBC
		public static ExpandTermToken BuildSubExpandTree(ExpandTermToken termToExpand)
		{
			if (termToExpand.PathToNavProp.NextToken == null)
			{
				return termToExpand;
			}
			PathSegmentToken pathToNavProp = termToExpand.PathToNavProp;
			PathSegmentToken pathSegmentToken = pathToNavProp;
			while (pathSegmentToken.IsNamespaceOrContainerQualified())
			{
				pathSegmentToken = pathSegmentToken.NextToken;
				if (pathSegmentToken == null)
				{
					throw new ODataException(Strings.ExpandTreeNormalizer_NonPathInPropertyChain);
				}
			}
			PathSegmentToken nextToken = pathSegmentToken.NextToken;
			pathSegmentToken.SetNextToken(null);
			ExpandToken expandToken;
			if (nextToken != null)
			{
				ExpandTermToken expandTermToken = new ExpandTermToken(nextToken, termToExpand.FilterOption, termToExpand.OrderByOption, termToExpand.TopOption, termToExpand.SkipOption, termToExpand.InlineCountOption, termToExpand.SelectOption, null);
				ExpandTermToken expandTermToken2 = ExpandTreeNormalizer.BuildSubExpandTree(expandTermToken);
				expandToken = new ExpandToken(new ExpandTermToken[] { expandTermToken2 });
			}
			else
			{
				expandToken = new ExpandToken(new ExpandTermToken[0]);
			}
			return new ExpandTermToken(pathToNavProp, termToExpand.FilterOption, termToExpand.OrderByOption, termToExpand.TopOption, termToExpand.SkipOption, termToExpand.InlineCountOption, termToExpand.SelectOption, expandToken);
		}

		/// <summary>
		/// add a new expandTermToken into an exisiting token, adding any additional levels and trees along the way.
		/// </summary>
		/// <param name="existingToken">the exisiting (already expanded) token</param>
		/// <param name="newToken">the new (already expanded) token</param>
		/// <returns>the combined token, or, if the two are mutually exclusive, the same tokens</returns>
		// Token: 0x06000101 RID: 257 RVA: 0x00004E98 File Offset: 0x00003098
		public static ExpandTermToken CombineTerms(ExpandTermToken existingToken, ExpandTermToken newToken)
		{
			List<ExpandTermToken> list = ExpandTreeNormalizer.CombineChildNodes(existingToken, newToken).ToList<ExpandTermToken>();
			return new ExpandTermToken(existingToken.PathToNavProp, existingToken.FilterOption, existingToken.OrderByOption, existingToken.TopOption, existingToken.SkipOption, existingToken.InlineCountOption, existingToken.SelectOption, new ExpandToken(list));
		}

		/// <summary>
		/// Combine the child nodes of twoExpandTermTokens into one list of tokens
		/// </summary>
		/// <param name="existingToken">the existing token to to</param>
		/// <param name="newToken">the new token containing terms to add</param>
		/// <returns>a combined list of the all child nodes of the two tokens.</returns>
		// Token: 0x06000102 RID: 258 RVA: 0x00004EE8 File Offset: 0x000030E8
		public static IEnumerable<ExpandTermToken> CombineChildNodes(ExpandTermToken existingToken, ExpandTermToken newToken)
		{
			if (existingToken.ExpandOption == null && newToken.ExpandOption == null)
			{
				return new List<ExpandTermToken>();
			}
			Dictionary<PathSegmentToken, ExpandTermToken> dictionary = new Dictionary<PathSegmentToken, ExpandTermToken>(new PathSegmentTokenEqualityComparer());
			if (existingToken.ExpandOption != null)
			{
				ExpandTreeNormalizer.AddChildOptionsToDictionary(existingToken, dictionary);
			}
			if (newToken.ExpandOption != null)
			{
				ExpandTreeNormalizer.AddChildOptionsToDictionary(newToken, dictionary);
			}
			return dictionary.Values;
		}

		/// <summary>
		/// Add child options to a new dictionary
		/// </summary>
		/// <param name="newToken">the token with child nodes to add to the dictionary</param>
		/// <param name="combinedTerms">dictionary to add child nodes to</param>
		// Token: 0x06000103 RID: 259 RVA: 0x00004F3C File Offset: 0x0000313C
		private static void AddChildOptionsToDictionary(ExpandTermToken newToken, Dictionary<PathSegmentToken, ExpandTermToken> combinedTerms)
		{
			foreach (ExpandTermToken expandTermToken in newToken.ExpandOption.ExpandTerms)
			{
				ExpandTreeNormalizer.AddOrCombine(combinedTerms, expandTermToken);
			}
		}

		/// <summary>
		/// Adds the expand token to the dictionary or combines it with an existing  or combines it with another existing token with an equivalent path.
		/// </summary>
		/// <param name="combinedTerms">The combined terms dictionary.</param>
		/// <param name="expandedTerm">The expanded term to add or combine.</param>
		// Token: 0x06000104 RID: 260 RVA: 0x00004F90 File Offset: 0x00003190
		private static void AddOrCombine(IDictionary<PathSegmentToken, ExpandTermToken> combinedTerms, ExpandTermToken expandedTerm)
		{
			ExpandTermToken expandTermToken;
			if (combinedTerms.TryGetValue(expandedTerm.PathToNavProp, out expandTermToken))
			{
				combinedTerms[expandedTerm.PathToNavProp] = ExpandTreeNormalizer.CombineTerms(expandedTerm, expandTermToken);
				return;
			}
			combinedTerms.Add(expandedTerm.PathToNavProp, expandedTerm);
		}
	}
}
