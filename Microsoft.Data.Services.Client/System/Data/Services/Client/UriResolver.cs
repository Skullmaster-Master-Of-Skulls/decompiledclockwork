using System;

namespace System.Data.Services.Client
{
	/// <summary>
	/// This immutable class is responsible for knowing how to correctly resolve base uri requests
	/// </summary>
	// Token: 0x02000127 RID: 295
	internal class UriResolver
	{
		/// <summary>
		/// Ctor for BaseUriResolver
		/// </summary>
		/// <param name="baseUri">The baseUri provided by the user.</param>
		/// <param name="resolveEntitySet">The function provider by the user to resolve the baseUri of the entity sets.</param>
		// Token: 0x060009D9 RID: 2521 RVA: 0x00028248 File Offset: 0x00026448
		private UriResolver(Uri baseUri, Func<string, Uri> resolveEntitySet)
		{
			this.baseUri = baseUri;
			this.resolveEntitySet = resolveEntitySet;
			if (this.baseUri != null)
			{
				this.baseUriWithSlash = UriResolver.ForceSlashTerminatedUri(this.baseUri);
			}
		}

		/// <summary>Gets the ResolveEntitySet value.</summary>
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0002827D File Offset: 0x0002647D
		internal Func<string, Uri> ResolveEntitySet
		{
			get
			{
				return this.resolveEntitySet;
			}
		}

		/// <summary>
		/// This property returns the baseUri value with no validation at all
		///
		/// NOTE: this property should only be used to show the user what the BaseUri value is, all
		///       other access should go through the GetBaseUriWithSlash() method
		/// </summary>
		/// <value> the baseUri value </value>
		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x00028285 File Offset: 0x00026485
		internal Uri RawBaseUriValue
		{
			get
			{
				return this.baseUri;
			}
		}

		/// <summary>
		/// Gets the base URI of the resolver regardless of whether or not it is null.
		/// </summary>
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0002828D File Offset: 0x0002648D
		internal Uri BaseUriOrNull
		{
			get
			{
				return this.baseUriWithSlash;
			}
		}

		/// <summary>
		/// Creates a UriResolver from a baseUri
		/// </summary>
		/// <param name="baseUri">The baseUri to use in the UriResolver</param>
		/// <param name="parameterName">The name of the paramter that the user passed the baseUri in from.</param>
		/// <returns>The new UriResolver using the passed in baseUri</returns>
		// Token: 0x060009DD RID: 2525 RVA: 0x00028295 File Offset: 0x00026495
		internal static UriResolver CreateFromBaseUri(Uri baseUri, string parameterName)
		{
			UriResolver.ConvertToAbsoluteAndValidateBaseUri(ref baseUri, parameterName);
			return new UriResolver(baseUri, null);
		}

		/// <summary>
		/// Creates a new BaseUriResolver with all the same values except a new BaseUri value
		/// </summary>
		/// <param name="overrideBaseUriValue">The new BaseUri value</param>
		/// <param name="parameterName">The name of the paramter that the user passed the baseUri in from.</param>
		/// <returns>A new BaseUriResolver with the BaseUri property set to the new value.</returns>
		// Token: 0x060009DE RID: 2526 RVA: 0x000282A6 File Offset: 0x000264A6
		internal UriResolver CloneWithOverrideValue(Uri overrideBaseUriValue, string parameterName)
		{
			UriResolver.ConvertToAbsoluteAndValidateBaseUri(ref overrideBaseUriValue, parameterName);
			return new UriResolver(overrideBaseUriValue, this.resolveEntitySet);
		}

		/// <summary>
		/// Creates a new BaseUriResolver with all the same values except a new ResolveEntitySet value
		/// </summary>
		/// <param name="overrideResolveEntitySetValue">The new BaseUri value</param>
		/// <returns>A new BaseUriResolver with the ResolveEntitySet property set to the new value.</returns>
		// Token: 0x060009DF RID: 2527 RVA: 0x000282BC File Offset: 0x000264BC
		internal UriResolver CloneWithOverrideValue(Func<string, Uri> overrideResolveEntitySetValue)
		{
			return new UriResolver(this.baseUri, overrideResolveEntitySetValue);
		}

		/// <summary>base uri with no trailing slash</summary>
		/// <param name="entitySetName">the name of the entitSet whose Uri will be retrieved.</param>
		/// <returns>the baseUri ended with a slash for the entitySetName passed in.</returns>
		// Token: 0x060009E0 RID: 2528 RVA: 0x000282CC File Offset: 0x000264CC
		internal Uri GetEntitySetUri(string entitySetName)
		{
			Uri entitySetUriFromResolver = this.GetEntitySetUriFromResolver(entitySetName);
			if (entitySetUriFromResolver != null)
			{
				return UriResolver.ForceNonSlashTerminatedUri(entitySetUriFromResolver);
			}
			if (this.baseUriWithSlash != null)
			{
				return UriUtil.CreateUri(this.baseUriWithSlash, UriUtil.CreateUri(entitySetName, UriKind.Relative));
			}
			throw Error.InvalidOperation(Strings.Context_ResolveEntitySetOrBaseUriRequired(entitySetName));
		}

		/// <summary>
		/// returns the BaseUri property followed by a slash.
		///
		/// if the BaseUri property is null, an InvalidOperationException is thrown
		/// </summary>
		/// <returns>The BaseUri property with a slash.</returns>
		// Token: 0x060009E1 RID: 2529 RVA: 0x00028324 File Offset: 0x00026524
		internal Uri GetBaseUriWithSlash()
		{
			return this.GetBaseUriWithSlash(() => Strings.Context_BaseUriRequired);
		}

		/// <summary>
		/// If necessary will create an absolute uri by combining the BaseUri and requestUri
		/// </summary>
		/// <param name="requestUri">The uri specified by the user</param>
		/// <returns>An absolute Uri based on the requestUri and if nessesary the BaseUri</returns>
		// Token: 0x060009E2 RID: 2530 RVA: 0x00028350 File Offset: 0x00026550
		internal Uri GetOrCreateAbsoluteUri(Uri requestUri)
		{
			Util.CheckArgumentNull<Uri>(requestUri, "requestUri");
			if (!requestUri.IsAbsoluteUri)
			{
				return UriUtil.CreateUri(this.GetBaseUriWithSlash(() => Strings.Context_RequestUriIsRelativeBaseUriRequired), requestUri);
			}
			return requestUri;
		}

		/// <summary>
		/// Converts the baseUri passed in to an absolute Uri and then validates that it is 
		/// usable by the system.
		/// </summary>
		/// <param name="baseUri">The user provided baseUri value.</param>
		/// <param name="parameterName">The name of the paramter that the user passed the baseUri in from.</param>
		// Token: 0x060009E3 RID: 2531 RVA: 0x0002839C File Offset: 0x0002659C
		private static void ConvertToAbsoluteAndValidateBaseUri(ref Uri baseUri, string parameterName)
		{
			baseUri = UriResolver.ConvertToAbsoluteUri(baseUri);
			if (UriResolver.IsValidBaseUri(baseUri))
			{
				return;
			}
			if (parameterName != null)
			{
				throw Error.Argument(Strings.Context_BaseUri, parameterName);
			}
			throw Error.InvalidOperation(Strings.Context_BaseUri);
		}

		/// <summary>
		/// Validates that the passed in BaseUri
		/// </summary>
		/// <param name="baseUri">the baseUri that needs to be validated</param>
		/// <returns>True if the baseUri is valid, otherwise false</returns>
		// Token: 0x060009E4 RID: 2532 RVA: 0x000283CC File Offset: 0x000265CC
		private static bool IsValidBaseUri(Uri baseUri)
		{
			return baseUri == null || (baseUri.IsAbsoluteUri && Uri.IsWellFormedUriString(UriUtil.UriToString(baseUri), UriKind.Absolute) && string.IsNullOrEmpty(baseUri.Query) && string.IsNullOrEmpty(baseUri.Fragment) && (!(baseUri.Scheme != "http") || !(baseUri.Scheme != "https")));
		}

		/// <summary>
		/// Updates a relative silverlight uri to an absolute uri
		/// </summary>
		/// <param name="baseUri">the uri passed by the client</param>
		/// <returns>the updated absolute uri</returns>
		// Token: 0x060009E5 RID: 2533 RVA: 0x0002843B File Offset: 0x0002663B
		private static Uri ConvertToAbsoluteUri(Uri baseUri)
		{
			if (baseUri == null)
			{
				return null;
			}
			return baseUri;
		}

		/// <summary>
		/// Returns a Uri that is not slash terminated
		///
		/// Will be the passed in one if it is slash termination free, or a new one
		/// if the passed in one is slash terminated.
		/// </summary>
		/// <param name="uri">The Uri to be un slash terminated</param>
		/// <returns>A slash termination free version of the passed in Uri.</returns>
		// Token: 0x060009E6 RID: 2534 RVA: 0x0002844C File Offset: 0x0002664C
		private static Uri ForceNonSlashTerminatedUri(Uri uri)
		{
			string text = UriUtil.UriToString(uri);
			if (text[text.Length - 1] == '/')
			{
				return UriUtil.CreateUri(text.Substring(0, text.Length - 1), UriKind.Absolute);
			}
			return uri;
		}

		/// <summary>
		/// Returns a slash terminated Uri.  
		///
		/// Will be the passed in one if it is already slash terminated, or a new one
		/// if the passed in one is not slash terminated.
		/// </summary>
		/// <param name="uri">The Uri to be slash terminated</param>
		/// <returns>A slash terminated version of the passed in Uri.</returns>
		// Token: 0x060009E7 RID: 2535 RVA: 0x0002848C File Offset: 0x0002668C
		private static Uri ForceSlashTerminatedUri(Uri uri)
		{
			string text = UriUtil.UriToString(uri);
			if (text[text.Length - 1] != '/')
			{
				return UriUtil.CreateUri(text + "/", UriKind.Absolute);
			}
			return uri;
		}

		/// <summary>
		/// returns the BaseUri property followed by a slash.
		///
		/// if the BaseUri property is null, an InvalidOperationException is thrown
		/// </summary>
		/// <param name="getErrorMessage">
		/// Returns the error message to use if the BaseUri is not available. Using a function so we only have to 
		/// look up the resource if an error is actually thrown;
		/// </param>
		/// <returns>The BaseUri property with a slash.</returns>
		// Token: 0x060009E8 RID: 2536 RVA: 0x000284C5 File Offset: 0x000266C5
		private Uri GetBaseUriWithSlash(Func<string> getErrorMessage)
		{
			if (this.baseUriWithSlash == null)
			{
				throw Error.InvalidOperation(getErrorMessage());
			}
			return this.baseUriWithSlash;
		}

		/// <summary>
		/// Gets a Uri from the ResolveEntitySet property if available
		/// </summary>
		/// <param name="entitySetName">The name of the entity set to resolve to a URI</param>
		/// <returns>An absolute URI for the entitySet or null</returns>
		// Token: 0x060009E9 RID: 2537 RVA: 0x000284E8 File Offset: 0x000266E8
		private Uri GetEntitySetUriFromResolver(string entitySetName)
		{
			if (this.resolveEntitySet != null)
			{
				Uri uri = this.resolveEntitySet(entitySetName);
				if (uri != null)
				{
					if (UriResolver.IsValidBaseUri(uri))
					{
						return uri;
					}
					throw Error.InvalidOperation(Strings.Context_ResolveReturnedInvalidUri);
				}
			}
			return null;
		}

		/// <summary>The baseUri provided by the user. can be null.</summary>
		// Token: 0x040005A6 RID: 1446
		private readonly Uri baseUri;

		/// <summary>The function provided by the user to resolve the baseUri of entity sets. can be null</summary>
		// Token: 0x040005A7 RID: 1447
		private readonly Func<string, Uri> resolveEntitySet;

		/// <summary>base uri with guranteed trailing slash</summary>
		// Token: 0x040005A8 RID: 1448
		private readonly Uri baseUriWithSlash;
	}
}
