using System;
using System.Security.Permissions;
using System.Web.Compilation;

namespace System.Web.UI
{
	/// <summary>Provides a parser for Web service handlers. </summary>
	// Token: 0x020002FB RID: 763
	public class WebServiceParser : SimpleWebHandlerParser
	{
		/// <summary>Returns the compiled type for a given input file.</summary>
		/// <param name="inputFile">The file to be compiled. </param>
		/// <param name="context">The <see cref="T:System.Web.HttpContext" /> object for the current request. </param>
		/// <returns>A <see cref="T:System.Type" /> as specified by the <see cref="T:System.Web.HttpContext" />.</returns>
		// Token: 0x06002347 RID: 9031 RVA: 0x00072E6C File Offset: 0x0007106C
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static Type GetCompiledType(string inputFile, HttpContext context)
		{
			BuildResultCompiledType buildResultCompiledType = (BuildResultCompiledType)BuildManager.GetVPathBuildResult(context, VirtualPath.Create(inputFile));
			return buildResultCompiledType.ResultType;
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x00072E45 File Offset: 0x00071045
		internal WebServiceParser(string virtualPath)
			: base(null, virtualPath, null)
		{
		}

		/// <summary>Gets the default directive name.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the default directive name.</returns>
		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06002349 RID: 9033 RVA: 0x00072E91 File Offset: 0x00071091
		protected override string DefaultDirectiveName
		{
			get
			{
				return "webservice";
			}
		}
	}
}
