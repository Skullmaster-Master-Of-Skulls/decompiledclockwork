using System;
using System.Web.Util;

namespace System.Web.UI
{
	/// <summary>Encapsulates the output cache initialization settings parsed from an @ OutputCache page directive by ASP.NET. This class cannot be inherited.</summary>
	// Token: 0x020002D0 RID: 720
	public sealed class OutputCacheParameters
	{
		// Token: 0x06002059 RID: 8281 RVA: 0x00067DA3 File Offset: 0x00065FA3
		internal bool IsParameterSet(OutputCacheParameter value)
		{
			return this._flags[(int)value];
		}

		/// <summary>Gets or sets a value indicating whether output caching is enabled for the current content.</summary>
		/// <returns>
		///     <see langword="true" /> if output caching is enabled for the current content; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600205A RID: 8282 RVA: 0x00067DB1 File Offset: 0x00065FB1
		// (set) Token: 0x0600205B RID: 8283 RVA: 0x00067DB9 File Offset: 0x00065FB9
		public bool Enabled
		{
			get
			{
				return this._enabled;
			}
			set
			{
				this._flags[4] = true;
				this._enabled = value;
			}
		}

		/// <summary>Gets or sets the amount of time that a cache entry is to remain in the output cache.</summary>
		/// <returns>The amount of time, in seconds, that a cache entry is to remain in the output cache. The default is 0, which indicates an infinite duration.</returns>
		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x0600205C RID: 8284 RVA: 0x00067DCF File Offset: 0x00065FCF
		// (set) Token: 0x0600205D RID: 8285 RVA: 0x00067DD7 File Offset: 0x00065FD7
		public int Duration
		{
			get
			{
				return this._duration;
			}
			set
			{
				this._flags[2] = true;
				this._duration = value;
			}
		}

		/// <summary>Gets or sets a value that determines the location of the cache entry.</summary>
		/// <returns>One of the <see cref="T:System.Web.UI.OutputCacheLocation" /> values.</returns>
		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x0600205E RID: 8286 RVA: 0x00067DED File Offset: 0x00065FED
		// (set) Token: 0x0600205F RID: 8287 RVA: 0x00067DF5 File Offset: 0x00065FF5
		public OutputCacheLocation Location
		{
			get
			{
				return this._location;
			}
			set
			{
				this._flags[8] = true;
				this._location = value;
			}
		}

		/// <summary>Gets a list of custom strings that the output cache uses to vary the cache entry.</summary>
		/// <returns>The list of custom strings.</returns>
		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002060 RID: 8288 RVA: 0x00067E0B File Offset: 0x0006600B
		// (set) Token: 0x06002061 RID: 8289 RVA: 0x00067E13 File Offset: 0x00066013
		public string VaryByCustom
		{
			get
			{
				return this._varyByCustom;
			}
			set
			{
				this._flags[128] = true;
				this._varyByCustom = value;
			}
		}

		/// <summary>Gets a semicolon-delimited list of query string or form POST parameters that the output cache uses to vary the cache entry.</summary>
		/// <returns>The list of query string or form POST parameters.</returns>
		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06002062 RID: 8290 RVA: 0x00067E2D File Offset: 0x0006602D
		// (set) Token: 0x06002063 RID: 8291 RVA: 0x00067E35 File Offset: 0x00066035
		public string VaryByParam
		{
			get
			{
				return this._varyByParam;
			}
			set
			{
				this._flags[512] = true;
				this._varyByParam = value;
			}
		}

		/// <summary>Gets or sets a comma-delimited set of character sets (content encodings) used to vary the cache entry.</summary>
		/// <returns>A list of character sets by which to vary the content.</returns>
		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06002064 RID: 8292 RVA: 0x00067E4F File Offset: 0x0006604F
		// (set) Token: 0x06002065 RID: 8293 RVA: 0x00067E57 File Offset: 0x00066057
		public string VaryByContentEncoding
		{
			get
			{
				return this._varyByContentEncoding;
			}
			set
			{
				this._flags[1024] = true;
				this._varyByContentEncoding = value;
			}
		}

		/// <summary>Gets or sets a comma-delimited set of header names used to vary the cache entry. The header names identify HTTP headers associated with the request.</summary>
		/// <returns>A list of headers by which to vary the content.</returns>
		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002066 RID: 8294 RVA: 0x00067E71 File Offset: 0x00066071
		// (set) Token: 0x06002067 RID: 8295 RVA: 0x00067E79 File Offset: 0x00066079
		public string VaryByHeader
		{
			get
			{
				return this._varyByHeader;
			}
			set
			{
				this._flags[256] = true;
				this._varyByHeader = value;
			}
		}

		/// <summary>Gets or sets a value that determines whether the HTTP <see langword="Cache-Control: no-store" /> directive is set.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see langword="Cache-Control: no-store" /> directive is set on <see cref="T:System.Web.HttpResponse" />; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002068 RID: 8296 RVA: 0x00067E93 File Offset: 0x00066093
		// (set) Token: 0x06002069 RID: 8297 RVA: 0x00067E9B File Offset: 0x0006609B
		public bool NoStore
		{
			get
			{
				return this._noStore;
			}
			set
			{
				this._flags[16] = true;
				this._noStore = value;
			}
		}

		/// <summary>Gets or sets a set of database and table name pairs that the cache entry depends on.</summary>
		/// <returns>A string that identifies a set of database and table name pairs that the cache entry depends on. The cache entry is expired when the table's data is updated or changes.</returns>
		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x0600206A RID: 8298 RVA: 0x00067EB2 File Offset: 0x000660B2
		// (set) Token: 0x0600206B RID: 8299 RVA: 0x00067EBA File Offset: 0x000660BA
		public string SqlDependency
		{
			get
			{
				return this._sqlDependency;
			}
			set
			{
				this._flags[32] = true;
				this._sqlDependency = value;
			}
		}

		/// <summary>Gets or sets a semicolon-delimited set of control identifiers contained within the current page or user control used to vary the current cache entry.</summary>
		/// <returns>A semicolon-separated list of strings used to vary an entry's output cache. The <see cref="P:System.Web.UI.OutputCacheParameters.VaryByControl" /> property is set to fully qualified control identifiers, where the identifier is a concatenation of control IDs starting from the top-level parent control and delimited with a dollar sign ($) character.</returns>
		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x00067ED1 File Offset: 0x000660D1
		// (set) Token: 0x0600206D RID: 8301 RVA: 0x00067ED9 File Offset: 0x000660D9
		public string VaryByControl
		{
			get
			{
				return this._varyByControl;
			}
			set
			{
				this._flags[64] = true;
				this._varyByControl = value;
			}
		}

		/// <summary>Gets or sets an <see cref="T:System.Web.Configuration.OutputCacheProfile" /> name that is associated with the settings of the output cache entry.</summary>
		/// <returns>An <see cref="T:System.Web.Configuration.OutputCacheProfile" /> name that is associated with the settings of the output cache entry.</returns>
		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x00067EF0 File Offset: 0x000660F0
		// (set) Token: 0x0600206F RID: 8303 RVA: 0x00067EF8 File Offset: 0x000660F8
		public string CacheProfile
		{
			get
			{
				return this._cacheProfile;
			}
			set
			{
				this._flags[1] = true;
				this._cacheProfile = value;
			}
		}

		// Token: 0x04001B21 RID: 6945
		private SimpleBitVector32 _flags;

		// Token: 0x04001B22 RID: 6946
		private bool _enabled = true;

		// Token: 0x04001B23 RID: 6947
		private int _duration;

		// Token: 0x04001B24 RID: 6948
		private OutputCacheLocation _location;

		// Token: 0x04001B25 RID: 6949
		private string _varyByCustom;

		// Token: 0x04001B26 RID: 6950
		private string _varyByParam;

		// Token: 0x04001B27 RID: 6951
		private string _varyByContentEncoding;

		// Token: 0x04001B28 RID: 6952
		private string _varyByHeader;

		// Token: 0x04001B29 RID: 6953
		private bool _noStore;

		// Token: 0x04001B2A RID: 6954
		private string _sqlDependency;

		// Token: 0x04001B2B RID: 6955
		private string _varyByControl;

		// Token: 0x04001B2C RID: 6956
		private string _cacheProfile;
	}
}
