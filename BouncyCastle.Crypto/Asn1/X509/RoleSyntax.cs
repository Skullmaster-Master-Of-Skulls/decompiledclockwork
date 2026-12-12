using System;
using System.Text;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000170 RID: 368
	public class RoleSyntax : Asn1Encodable
	{
		// Token: 0x0600092C RID: 2348 RVA: 0x00025294 File Offset: 0x00024294
		public static RoleSyntax GetInstance(object obj)
		{
			if (obj is RoleSyntax)
			{
				return (RoleSyntax)obj;
			}
			if (obj != null)
			{
				return new RoleSyntax(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x000252C0 File Offset: 0x000242C0
		public RoleSyntax(GeneralNames roleAuthority, GeneralName roleName)
		{
			if (roleName == null || roleName.TagNo != 6 || ((IAsn1String)roleName.Name).GetString().Equals(""))
			{
				throw new ArgumentException("the role name MUST be non empty and MUST use the URI option of GeneralName");
			}
			this.roleAuthority = roleAuthority;
			this.roleName = roleName;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00025314 File Offset: 0x00024314
		public RoleSyntax(GeneralName roleName)
			: this(null, roleName)
		{
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0002532C File Offset: 0x0002432C
		public RoleSyntax(string roleName)
			: this(new GeneralName(6, (roleName == null) ? "" : roleName))
		{
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x00025350 File Offset: 0x00024350
		private RoleSyntax(Asn1Sequence seq)
		{
			if (seq.Count < 1 || seq.Count > 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			for (int num = 0; num != seq.Count; num++)
			{
				Asn1TaggedObject instance = Asn1TaggedObject.GetInstance(seq[num]);
				switch (instance.TagNo)
				{
				case 0:
					this.roleAuthority = GeneralNames.GetInstance(instance, false);
					break;
				case 1:
					this.roleName = GeneralName.GetInstance(instance, true);
					break;
				default:
					throw new ArgumentException("Unknown tag in RoleSyntax");
				}
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x000253F0 File Offset: 0x000243F0
		public GeneralNames RoleAuthority
		{
			get
			{
				return this.roleAuthority;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00025404 File Offset: 0x00024404
		public GeneralName RoleName
		{
			get
			{
				return this.roleName;
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00025418 File Offset: 0x00024418
		public string GetRoleNameAsString()
		{
			return ((IAsn1String)this.roleName.Name).GetString();
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0002543C File Offset: 0x0002443C
		public string[] GetRoleAuthorityAsString()
		{
			if (this.roleAuthority == null)
			{
				return new string[0];
			}
			GeneralName[] names = this.roleAuthority.GetNames();
			string[] array = new string[names.Length];
			for (int i = 0; i < names.Length; i++)
			{
				Asn1Encodable name = names[i].Name;
				if (name is IAsn1String)
				{
					array[i] = ((IAsn1String)name).GetString();
				}
				else
				{
					array[i] = name.ToString();
				}
			}
			return array;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x000254A8 File Offset: 0x000244A8
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[0]);
			if (this.roleAuthority != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.roleAuthority)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[]
			{
				new DerTaggedObject(true, 1, this.roleName)
			});
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0002550C File Offset: 0x0002450C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("Name: " + this.GetRoleNameAsString() + " - Auth: ");
			if (this.roleAuthority == null || this.roleAuthority.GetNames().Length == 0)
			{
				stringBuilder.Append("N/A");
			}
			else
			{
				string[] roleAuthorityAsString = this.GetRoleAuthorityAsString();
				stringBuilder.Append('[').Append(roleAuthorityAsString[0]);
				for (int i = 1; i < roleAuthorityAsString.Length; i++)
				{
					stringBuilder.Append(", ").Append(roleAuthorityAsString[i]);
				}
				stringBuilder.Append(']');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400062C RID: 1580
		private readonly GeneralNames roleAuthority;

		// Token: 0x0400062D RID: 1581
		private readonly GeneralName roleName;
	}
}
