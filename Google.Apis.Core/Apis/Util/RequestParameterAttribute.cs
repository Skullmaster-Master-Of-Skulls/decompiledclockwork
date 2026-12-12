using System;

namespace Google.Apis.Util
{
	/// <summary>
	/// An attribute which is used to specially mark a property for reflective purposes, 
	/// assign a name to the property and indicate it's location in the request as either
	/// in the path or query portion of the request URL.
	/// </summary>
	// Token: 0x0200000A RID: 10
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
	public class RequestParameterAttribute : Attribute
	{
		/// <summary>Gets the name of the parameter.</summary>
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000022AC File Offset: 0x000004AC
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets the type of the parameter, Path or Query.</summary>
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000022B4 File Offset: 0x000004B4
		public RequestParameterType Type
		{
			get
			{
				return this.type;
			}
		}

		/// <summary>
		/// Constructs a new property attribute to be a part of a REST URI. 
		/// This constructor uses <see cref="F:Google.Apis.Util.RequestParameterType.Query" /> as the parameter's type.
		/// </summary>
		/// <param name="name">
		/// The name of the parameter. If the parameter is a path parameter this name will be used to substitute the 
		/// string value into the path, replacing {name}. If the parameter is a query parameter, this parameter will be
		/// added to the query string, in the format "name=value".
		/// </param>
		// Token: 0x06000026 RID: 38 RVA: 0x000022BC File Offset: 0x000004BC
		public RequestParameterAttribute(string name)
			: this(name, RequestParameterType.Query)
		{
		}

		/// <summary>Constructs a new property attribute to be a part of a REST URI.</summary>
		/// <param name="name">
		/// The name of the parameter. If the parameter is a path parameter this name will be used to substitute the 
		/// string value into the path, replacing {name}. If the parameter is a query parameter, this parameter will be
		/// added to the query string, in the format "name=value".
		/// </param>
		/// <param name="type">The type of the parameter, either Path, Query or UserDefinedQueries.</param>
		// Token: 0x06000027 RID: 39 RVA: 0x000022C6 File Offset: 0x000004C6
		public RequestParameterAttribute(string name, RequestParameterType type)
		{
			this.name = name;
			this.type = type;
		}

		// Token: 0x0400000B RID: 11
		private readonly string name;

		// Token: 0x0400000C RID: 12
		private readonly RequestParameterType type;
	}
}
