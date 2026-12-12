using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security
{
	// Token: 0x0200004C RID: 76
	internal class AuthenticationManager : IAuthenticationManager
	{
		// Token: 0x06000271 RID: 625 RVA: 0x00007822 File Offset: 0x00005A22
		public AuthenticationManager(IOwinContext context)
		{
			this._context = context;
			this._request = this._context.Request;
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00007844 File Offset: 0x00005A44
		// (set) Token: 0x06000273 RID: 627 RVA: 0x00007872 File Offset: 0x00005A72
		public ClaimsPrincipal User
		{
			get
			{
				IPrincipal user = this._request.User;
				if (user == null)
				{
					return null;
				}
				return (user as ClaimsPrincipal) ?? new ClaimsPrincipal(user);
			}
			set
			{
				this._request.User = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000274 RID: 628 RVA: 0x00007880 File Offset: 0x00005A80
		internal Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task> AuthenticateDelegate
		{
			get
			{
				return this._context.Get<Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task>>("security.Authenticate");
			}
		}

		/// <summary>
		/// Exposes the security.Challenge environment value as a strong type.
		/// </summary>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000275 RID: 629 RVA: 0x00007894 File Offset: 0x00005A94
		// (set) Token: 0x06000276 RID: 630 RVA: 0x000078C3 File Offset: 0x00005AC3
		public AuthenticationResponseChallenge AuthenticationResponseChallenge
		{
			get
			{
				Tuple<string[], IDictionary<string, string>> challengeEntry = this.ChallengeEntry;
				if (challengeEntry == null)
				{
					return null;
				}
				return new AuthenticationResponseChallenge(challengeEntry.Item1, new AuthenticationProperties(challengeEntry.Item2));
			}
			set
			{
				if (value == null)
				{
					this.ChallengeEntry = null;
					return;
				}
				this.ChallengeEntry = Tuple.Create<string[], IDictionary<string, string>>(value.AuthenticationTypes, value.Properties.Dictionary);
			}
		}

		/// <summary>
		/// Exposes the security.SignIn environment value as a strong type.
		/// </summary>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000277 RID: 631 RVA: 0x000078EC File Offset: 0x00005AEC
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0000792F File Offset: 0x00005B2F
		public AuthenticationResponseGrant AuthenticationResponseGrant
		{
			get
			{
				Tuple<IPrincipal, IDictionary<string, string>> signInEntry = this.SignInEntry;
				if (signInEntry == null)
				{
					return null;
				}
				return new AuthenticationResponseGrant((signInEntry.Item1 as ClaimsPrincipal) ?? new ClaimsPrincipal(signInEntry.Item1), new AuthenticationProperties(signInEntry.Item2));
			}
			set
			{
				if (value == null)
				{
					this.SignInEntry = null;
					return;
				}
				this.SignInEntry = Tuple.Create<IPrincipal, IDictionary<string, string>>(value.Principal, value.Properties.Dictionary);
			}
		}

		/// <summary>
		/// Exposes the security.SignOut environment value as a strong type.
		/// </summary>
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000279 RID: 633 RVA: 0x00007958 File Offset: 0x00005B58
		// (set) Token: 0x0600027A RID: 634 RVA: 0x00007982 File Offset: 0x00005B82
		public AuthenticationResponseRevoke AuthenticationResponseRevoke
		{
			get
			{
				string[] signOutEntry = this.SignOutEntry;
				if (signOutEntry == null)
				{
					return null;
				}
				return new AuthenticationResponseRevoke(signOutEntry, new AuthenticationProperties(this.SignOutPropertiesEntry));
			}
			set
			{
				if (value == null)
				{
					this.SignOutEntry = null;
					this.SignOutPropertiesEntry = null;
					return;
				}
				this.SignOutEntry = value.AuthenticationTypes;
				this.SignOutPropertiesEntry = value.Properties.Dictionary;
			}
		}

		// Token: 0x0600027B RID: 635 RVA: 0x000079B6 File Offset: 0x00005BB6
		public IEnumerable<AuthenticationDescription> GetAuthenticationTypes()
		{
			return this.GetAuthenticationTypes((AuthenticationDescription _) => true);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00007A14 File Offset: 0x00005C14
		public IEnumerable<AuthenticationDescription> GetAuthenticationTypes(Func<AuthenticationDescription, bool> predicate)
		{
			List<AuthenticationDescription> descriptions = new List<AuthenticationDescription>();
			this.GetAuthenticationTypes(delegate(IDictionary<string, object> rawDescription)
			{
				AuthenticationDescription authenticationDescription = new AuthenticationDescription(rawDescription);
				if (predicate(authenticationDescription))
				{
					descriptions.Add(authenticationDescription);
				}
			}).Wait();
			return descriptions;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00007A6C File Offset: 0x00005C6C
		private Task GetAuthenticationTypes(Action<IDictionary<string, object>> callback)
		{
			return this.Authenticate(null, delegate(IIdentity _, IDictionary<string, string> __, IDictionary<string, object> description, object ___)
			{
				callback(description);
			}, null);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00007B88 File Offset: 0x00005D88
		public async Task<AuthenticateResult> AuthenticateAsync(string authenticationType)
		{
			return (await this.AuthenticateAsync(new string[] { authenticationType })).SingleOrDefault<AuthenticateResult>();
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00007CD4 File Offset: 0x00005ED4
		public async Task<IEnumerable<AuthenticateResult>> AuthenticateAsync(string[] authenticationTypes)
		{
			List<AuthenticateResult> results = new List<AuthenticateResult>();
			await this.Authenticate(authenticationTypes, new Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>(AuthenticationManager.AuthenticateAsyncCallback), results);
			return results;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00007D24 File Offset: 0x00005F24
		private static void AuthenticateAsyncCallback(IIdentity identity, IDictionary<string, string> properties, IDictionary<string, object> description, object state)
		{
			List<AuthenticateResult> list = (List<AuthenticateResult>)state;
			list.Add(new AuthenticateResult(identity, new AuthenticationProperties(properties), new AuthenticationDescription(description)));
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00007D50 File Offset: 0x00005F50
		public void Challenge(AuthenticationProperties properties, params string[] authenticationTypes)
		{
			this._context.Response.StatusCode = 401;
			AuthenticationResponseChallenge authenticationResponseChallenge = this.AuthenticationResponseChallenge;
			if (authenticationResponseChallenge == null)
			{
				this.AuthenticationResponseChallenge = new AuthenticationResponseChallenge(authenticationTypes, properties);
				return;
			}
			string[] array = authenticationResponseChallenge.AuthenticationTypes.Concat<string>(authenticationTypes).ToArray<string>();
			if (properties != null && !object.ReferenceEquals(properties.Dictionary, authenticationResponseChallenge.Properties.Dictionary))
			{
				foreach (KeyValuePair<string, string> keyValuePair in properties.Dictionary)
				{
					authenticationResponseChallenge.Properties.Dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			this.AuthenticationResponseChallenge = new AuthenticationResponseChallenge(array, authenticationResponseChallenge.Properties);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00007E20 File Offset: 0x00006020
		public void Challenge(params string[] authenticationTypes)
		{
			this.Challenge(new AuthenticationProperties(), authenticationTypes);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00007E90 File Offset: 0x00006090
		public void SignIn(AuthenticationProperties properties, params ClaimsIdentity[] identities)
		{
			AuthenticationResponseRevoke authenticationResponseRevoke = this.AuthenticationResponseRevoke;
			if (authenticationResponseRevoke != null)
			{
				string[] array = authenticationResponseRevoke.AuthenticationTypes.Where<string>((string authType) => !identities.Any<ClaimsIdentity>((ClaimsIdentity identity) => identity.AuthenticationType.Equals(authType, StringComparison.Ordinal))).ToArray<string>();
				if (array.Length < authenticationResponseRevoke.AuthenticationTypes.Length)
				{
					if (array.Length == 0)
					{
						this.AuthenticationResponseRevoke = null;
					}
					else
					{
						this.AuthenticationResponseRevoke = new AuthenticationResponseRevoke(array);
					}
				}
			}
			AuthenticationResponseGrant authenticationResponseGrant = this.AuthenticationResponseGrant;
			if (authenticationResponseGrant == null)
			{
				this.AuthenticationResponseGrant = new AuthenticationResponseGrant(new ClaimsPrincipal(identities), properties);
				return;
			}
			ClaimsIdentity[] array2 = authenticationResponseGrant.Principal.Identities.Concat<ClaimsIdentity>(identities).ToArray<ClaimsIdentity>();
			if (properties != null && !object.ReferenceEquals(properties.Dictionary, authenticationResponseGrant.Properties.Dictionary))
			{
				foreach (KeyValuePair<string, string> keyValuePair in properties.Dictionary)
				{
					authenticationResponseGrant.Properties.Dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			this.AuthenticationResponseGrant = new AuthenticationResponseGrant(new ClaimsPrincipal(array2), authenticationResponseGrant.Properties);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00007FD8 File Offset: 0x000061D8
		public void SignIn(params ClaimsIdentity[] identities)
		{
			this.SignIn(new AuthenticationProperties(), identities);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000800C File Offset: 0x0000620C
		public void SignOut(AuthenticationProperties properties, string[] authenticationTypes)
		{
			AuthenticationResponseGrant authenticationResponseGrant = this.AuthenticationResponseGrant;
			if (authenticationResponseGrant != null)
			{
				ClaimsIdentity[] array = authenticationResponseGrant.Principal.Identities.Where<ClaimsIdentity>((ClaimsIdentity identity) => !authenticationTypes.Contains(identity.AuthenticationType, StringComparer.Ordinal)).ToArray<ClaimsIdentity>();
				if (array.Length < authenticationResponseGrant.Principal.Identities.Count<ClaimsIdentity>())
				{
					if (array.Length == 0)
					{
						this.AuthenticationResponseGrant = null;
					}
					else
					{
						this.AuthenticationResponseGrant = new AuthenticationResponseGrant(new ClaimsPrincipal(array), authenticationResponseGrant.Properties);
					}
				}
			}
			AuthenticationResponseRevoke authenticationResponseRevoke = this.AuthenticationResponseRevoke;
			if (authenticationResponseRevoke == null)
			{
				this.AuthenticationResponseRevoke = new AuthenticationResponseRevoke(authenticationTypes, properties);
				return;
			}
			if (properties != null && !object.ReferenceEquals(properties.Dictionary, authenticationResponseRevoke.Properties.Dictionary))
			{
				foreach (KeyValuePair<string, string> keyValuePair in properties.Dictionary)
				{
					authenticationResponseRevoke.Properties.Dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			string[] array2 = authenticationResponseRevoke.AuthenticationTypes.Concat<string>(authenticationTypes).ToArray<string>();
			this.AuthenticationResponseRevoke = new AuthenticationResponseRevoke(array2, authenticationResponseRevoke.Properties);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000815C File Offset: 0x0000635C
		public void SignOut(string[] authenticationTypes)
		{
			this.SignOut(new AuthenticationProperties(), authenticationTypes);
		}

		/// <summary>
		///
		/// </summary>
		/// <param name="authenticationTypes"></param>
		/// <param name="callback"></param>
		/// <param name="state"></param>
		/// <returns></returns>
		// Token: 0x06000287 RID: 647 RVA: 0x00008264 File Offset: 0x00006464
		public async Task Authenticate(string[] authenticationTypes, Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object> callback, object state)
		{
			Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task> authenticateDelegate = this.AuthenticateDelegate;
			if (authenticateDelegate != null)
			{
				await authenticateDelegate(authenticationTypes, callback, state);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000288 RID: 648 RVA: 0x000082C2 File Offset: 0x000064C2
		// (set) Token: 0x06000289 RID: 649 RVA: 0x000082D4 File Offset: 0x000064D4
		public Tuple<IPrincipal, IDictionary<string, string>> SignInEntry
		{
			get
			{
				return this._context.Get<Tuple<IPrincipal, IDictionary<string, string>>>("security.SignIn");
			}
			set
			{
				this._context.Set<Tuple<IPrincipal, IDictionary<string, string>>>("security.SignIn", value);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600028A RID: 650 RVA: 0x000082E8 File Offset: 0x000064E8
		// (set) Token: 0x0600028B RID: 651 RVA: 0x000082FA File Offset: 0x000064FA
		public string[] SignOutEntry
		{
			get
			{
				return this._context.Get<string[]>("security.SignOut");
			}
			set
			{
				this._context.Set<string[]>("security.SignOut", value);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000830E File Offset: 0x0000650E
		// (set) Token: 0x0600028D RID: 653 RVA: 0x00008320 File Offset: 0x00006520
		public IDictionary<string, string> SignOutPropertiesEntry
		{
			get
			{
				return this._context.Get<IDictionary<string, string>>("security.SignOutProperties");
			}
			set
			{
				this._context.Set<IDictionary<string, string>>("security.SignOutProperties", value);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00008334 File Offset: 0x00006534
		// (set) Token: 0x0600028F RID: 655 RVA: 0x00008346 File Offset: 0x00006546
		public Tuple<string[], IDictionary<string, string>> ChallengeEntry
		{
			get
			{
				return this._context.Get<Tuple<string[], IDictionary<string, string>>>("security.Challenge");
			}
			set
			{
				this._context.Set<Tuple<string[], IDictionary<string, string>>>("security.Challenge", value);
			}
		}

		// Token: 0x040000BF RID: 191
		private readonly IOwinContext _context;

		// Token: 0x040000C0 RID: 192
		private readonly IOwinRequest _request;
	}
}
