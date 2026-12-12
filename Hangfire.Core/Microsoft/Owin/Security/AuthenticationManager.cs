using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security
{
	// Token: 0x02000176 RID: 374
	internal class AuthenticationManager : IAuthenticationManager
	{
		// Token: 0x06000AB2 RID: 2738 RVA: 0x00021604 File Offset: 0x0001F804
		public AuthenticationManager(IOwinContext context)
		{
			this._context = context;
			this._request = this._context.Request;
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000AB3 RID: 2739 RVA: 0x00021624 File Offset: 0x0001F824
		// (set) Token: 0x06000AB4 RID: 2740 RVA: 0x0002165C File Offset: 0x0001F85C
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

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000AB5 RID: 2741 RVA: 0x0002166C File Offset: 0x0001F86C
		internal Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task> AuthenticateDelegate
		{
			get
			{
				return this._context.Get<Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task>>("security.Authenticate");
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x00021680 File Offset: 0x0001F880
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x000216B8 File Offset: 0x0001F8B8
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

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x000216F4 File Offset: 0x0001F8F4
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x00021744 File Offset: 0x0001F944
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

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x00021780 File Offset: 0x0001F980
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x000217B4 File Offset: 0x0001F9B4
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

		// Token: 0x06000ABC RID: 2748 RVA: 0x000217F8 File Offset: 0x0001F9F8
		public IEnumerable<AuthenticationDescription> GetAuthenticationTypes()
		{
			return this.GetAuthenticationTypes((AuthenticationDescription _) => true);
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x00021820 File Offset: 0x0001FA20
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

		// Token: 0x06000ABE RID: 2750 RVA: 0x00021868 File Offset: 0x0001FA68
		private Task GetAuthenticationTypes(Action<IDictionary<string, object>> callback)
		{
			return this.Authenticate(null, delegate(IIdentity _, IDictionary<string, string> __, IDictionary<string, object> description, object ___)
			{
				callback(description);
			}, null);
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0002189C File Offset: 0x0001FA9C
		public async Task<AuthenticateResult> AuthenticateAsync(string authenticationType)
		{
			return (await this.AuthenticateAsync(new string[] { authenticationType })).SingleOrDefault<AuthenticateResult>();
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x000218F0 File Offset: 0x0001FAF0
		public async Task<IEnumerable<AuthenticateResult>> AuthenticateAsync(string[] authenticationTypes)
		{
			List<AuthenticateResult> results = new List<AuthenticateResult>();
			await this.Authenticate(authenticationTypes, new Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>(AuthenticationManager.AuthenticateAsyncCallback), results);
			return results;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00021944 File Offset: 0x0001FB44
		private static void AuthenticateAsyncCallback(IIdentity identity, IDictionary<string, string> properties, IDictionary<string, object> description, object state)
		{
			List<AuthenticateResult> list = (List<AuthenticateResult>)state;
			list.Add(new AuthenticateResult(identity, new AuthenticationProperties(properties), new AuthenticationDescription(description)));
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x00021974 File Offset: 0x0001FB74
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

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00021A58 File Offset: 0x0001FC58
		public void Challenge(params string[] authenticationTypes)
		{
			this.Challenge(new AuthenticationProperties(), authenticationTypes);
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00021A68 File Offset: 0x0001FC68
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

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00021BD0 File Offset: 0x0001FDD0
		public void SignIn(params ClaimsIdentity[] identities)
		{
			this.SignIn(new AuthenticationProperties(), identities);
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00021BE0 File Offset: 0x0001FDE0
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

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00021D50 File Offset: 0x0001FF50
		public void SignOut(string[] authenticationTypes)
		{
			this.SignOut(new AuthenticationProperties(), authenticationTypes);
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00021D60 File Offset: 0x0001FF60
		public async Task Authenticate(string[] authenticationTypes, Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object> callback, object state)
		{
			Func<string[], Action<IIdentity, IDictionary<string, string>, IDictionary<string, object>, object>, object, Task> authenticateDelegate = this.AuthenticateDelegate;
			if (authenticateDelegate != null)
			{
				await authenticateDelegate(authenticationTypes, callback, state);
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x00021DC4 File Offset: 0x0001FFC4
		// (set) Token: 0x06000ACA RID: 2762 RVA: 0x00021DD8 File Offset: 0x0001FFD8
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

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x00021DEC File Offset: 0x0001FFEC
		// (set) Token: 0x06000ACC RID: 2764 RVA: 0x00021E00 File Offset: 0x00020000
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

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00021E14 File Offset: 0x00020014
		// (set) Token: 0x06000ACE RID: 2766 RVA: 0x00021E28 File Offset: 0x00020028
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

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x06000ACF RID: 2767 RVA: 0x00021E3C File Offset: 0x0002003C
		// (set) Token: 0x06000AD0 RID: 2768 RVA: 0x00021E50 File Offset: 0x00020050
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

		// Token: 0x04000328 RID: 808
		private readonly IOwinContext _context;

		// Token: 0x04000329 RID: 809
		private readonly IOwinRequest _request;
	}
}
