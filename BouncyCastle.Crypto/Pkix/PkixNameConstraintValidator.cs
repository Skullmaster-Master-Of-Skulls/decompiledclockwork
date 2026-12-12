using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E3 RID: 1507
	public class PkixNameConstraintValidator
	{
		// Token: 0x06002F5E RID: 12126 RVA: 0x000FBA28 File Offset: 0x000FAA28
		private static bool WithinDNSubtree(Asn1Sequence dns, Asn1Sequence subtree)
		{
			if (subtree.Count < 1)
			{
				return false;
			}
			if (subtree.Count > dns.Count)
			{
				return false;
			}
			for (int i = subtree.Count - 1; i >= 0; i--)
			{
				if (!subtree[i].Equals(dns[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002F5F RID: 12127 RVA: 0x000FBA7C File Offset: 0x000FAA7C
		public void CheckPermittedDN(Asn1Sequence dns)
		{
			this.CheckPermittedDN(this.permittedSubtreesDN, dns);
		}

		// Token: 0x06002F60 RID: 12128 RVA: 0x000FBA98 File Offset: 0x000FAA98
		public void CheckExcludedDN(Asn1Sequence dns)
		{
			this.CheckExcludedDN(this.excludedSubtreesDN, dns);
		}

		// Token: 0x06002F61 RID: 12129 RVA: 0x000FBAB4 File Offset: 0x000FAAB4
		private void CheckPermittedDN(ISet permitted, Asn1Sequence dns)
		{
			if (permitted == null)
			{
				return;
			}
			if (permitted.Count == 0 && dns.Count == 0)
			{
				return;
			}
			foreach (object obj in permitted)
			{
				Asn1Sequence asn1Sequence = (Asn1Sequence)obj;
				if (PkixNameConstraintValidator.WithinDNSubtree(dns, asn1Sequence))
				{
					return;
				}
			}
			throw new PkixNameConstraintValidatorException("Subject distinguished name is not from a permitted subtree");
		}

		// Token: 0x06002F62 RID: 12130 RVA: 0x000FBB08 File Offset: 0x000FAB08
		private void CheckExcludedDN(ISet excluded, Asn1Sequence dns)
		{
			if (excluded.IsEmpty)
			{
				return;
			}
			foreach (object obj in excluded)
			{
				Asn1Sequence asn1Sequence = (Asn1Sequence)obj;
				if (PkixNameConstraintValidator.WithinDNSubtree(dns, asn1Sequence))
				{
					throw new PkixNameConstraintValidatorException("Subject distinguished name is from an excluded subtree");
				}
			}
		}

		// Token: 0x06002F63 RID: 12131 RVA: 0x000FBB50 File Offset: 0x000FAB50
		private ISet IntersectDN(ISet permitted, ISet dns)
		{
			ISet set = new HashSet();
			foreach (object obj in dns)
			{
				Asn1Sequence instance = Asn1Sequence.GetInstance(((GeneralSubtree)obj).Base.Name.ToAsn1Object());
				if (permitted == null)
				{
					if (instance != null)
					{
						set.Add(instance);
					}
				}
				else
				{
					foreach (object obj2 in permitted)
					{
						Asn1Sequence asn1Sequence = (Asn1Sequence)obj2;
						if (PkixNameConstraintValidator.WithinDNSubtree(instance, asn1Sequence))
						{
							set.Add(instance);
						}
						else if (PkixNameConstraintValidator.WithinDNSubtree(asn1Sequence, instance))
						{
							set.Add(asn1Sequence);
						}
					}
				}
			}
			return set;
		}

		// Token: 0x06002F64 RID: 12132 RVA: 0x000FBBE8 File Offset: 0x000FABE8
		private ISet UnionDN(ISet excluded, Asn1Sequence dn)
		{
			if (!excluded.IsEmpty)
			{
				ISet set = new HashSet();
				foreach (object obj in excluded)
				{
					Asn1Sequence asn1Sequence = (Asn1Sequence)obj;
					if (PkixNameConstraintValidator.WithinDNSubtree(dn, asn1Sequence))
					{
						set.Add(asn1Sequence);
					}
					else if (PkixNameConstraintValidator.WithinDNSubtree(asn1Sequence, dn))
					{
						set.Add(dn);
					}
					else
					{
						set.Add(asn1Sequence);
						set.Add(dn);
					}
				}
				return set;
			}
			if (dn == null)
			{
				return excluded;
			}
			excluded.Add(dn);
			return excluded;
		}

		// Token: 0x06002F65 RID: 12133 RVA: 0x000FBC64 File Offset: 0x000FAC64
		private ISet IntersectEmail(ISet permitted, ISet emails)
		{
			ISet set = new HashSet();
			foreach (object obj in emails)
			{
				string text = this.ExtractNameAsString(((GeneralSubtree)obj).Base);
				if (permitted == null)
				{
					if (text != null)
					{
						set.Add(text);
					}
				}
				else
				{
					foreach (object obj2 in permitted)
					{
						string text2 = (string)obj2;
						this.intersectEmail(text, text2, set);
					}
				}
			}
			return set;
		}

		// Token: 0x06002F66 RID: 12134 RVA: 0x000FBCD8 File Offset: 0x000FACD8
		private ISet UnionEmail(ISet excluded, string email)
		{
			if (!excluded.IsEmpty)
			{
				ISet set = new HashSet();
				foreach (object obj in excluded)
				{
					string text = (string)obj;
					this.unionEmail(text, email, set);
				}
				return set;
			}
			if (email == null)
			{
				return excluded;
			}
			excluded.Add(email);
			return excluded;
		}

		// Token: 0x06002F67 RID: 12135 RVA: 0x000FBD28 File Offset: 0x000FAD28
		private ISet IntersectIP(ISet permitted, ISet ips)
		{
			ISet set = new HashSet();
			foreach (object obj in ips)
			{
				byte[] octets = Asn1OctetString.GetInstance(((GeneralSubtree)obj).Base.Name).GetOctets();
				if (permitted == null)
				{
					if (octets != null)
					{
						set.Add(octets);
					}
				}
				else
				{
					foreach (object obj2 in permitted)
					{
						byte[] array = (byte[])obj2;
						set.AddAll(this.IntersectIPRange(array, octets));
					}
				}
			}
			return set;
		}

		// Token: 0x06002F68 RID: 12136 RVA: 0x000FBDAC File Offset: 0x000FADAC
		private ISet UnionIP(ISet excluded, byte[] ip)
		{
			if (!excluded.IsEmpty)
			{
				ISet set = new HashSet();
				foreach (object obj in excluded)
				{
					byte[] array = (byte[])obj;
					set.AddAll(this.UnionIPRange(array, ip));
				}
				return set;
			}
			if (ip == null)
			{
				return excluded;
			}
			excluded.Add(ip);
			return excluded;
		}

		// Token: 0x06002F69 RID: 12137 RVA: 0x000FBE04 File Offset: 0x000FAE04
		private ISet UnionIPRange(byte[] ipWithSubmask1, byte[] ipWithSubmask2)
		{
			ISet set = new HashSet();
			if (Arrays.AreEqual(ipWithSubmask1, ipWithSubmask2))
			{
				set.Add(ipWithSubmask1);
			}
			else
			{
				set.Add(ipWithSubmask1);
				set.Add(ipWithSubmask2);
			}
			return set;
		}

		// Token: 0x06002F6A RID: 12138 RVA: 0x000FBE38 File Offset: 0x000FAE38
		private ISet IntersectIPRange(byte[] ipWithSubmask1, byte[] ipWithSubmask2)
		{
			if (ipWithSubmask1.Length != ipWithSubmask2.Length)
			{
				return new HashSet();
			}
			byte[][] array = this.ExtractIPsAndSubnetMasks(ipWithSubmask1, ipWithSubmask2);
			byte[] array2 = array[0];
			byte[] array3 = array[1];
			byte[] array4 = array[2];
			byte[] array5 = array[3];
			byte[][] array6 = this.MinMaxIPs(array2, array3, array4, array5);
			byte[] array7 = PkixNameConstraintValidator.Min(array6[1], array6[3]);
			byte[] array8 = PkixNameConstraintValidator.Max(array6[0], array6[2]);
			if (PkixNameConstraintValidator.CompareTo(array8, array7) == 1)
			{
				return new HashSet();
			}
			byte[] array9 = PkixNameConstraintValidator.Or(array6[0], array6[2]);
			byte[] array10 = PkixNameConstraintValidator.Or(array3, array5);
			return new HashSet { this.IpWithSubnetMask(array9, array10) };
		}

		// Token: 0x06002F6B RID: 12139 RVA: 0x000FBEE0 File Offset: 0x000FAEE0
		private byte[] IpWithSubnetMask(byte[] ip, byte[] subnetMask)
		{
			int num = ip.Length;
			byte[] array = new byte[num * 2];
			Array.Copy(ip, 0, array, 0, num);
			Array.Copy(subnetMask, 0, array, num, num);
			return array;
		}

		// Token: 0x06002F6C RID: 12140 RVA: 0x000FBF10 File Offset: 0x000FAF10
		private byte[][] ExtractIPsAndSubnetMasks(byte[] ipWithSubmask1, byte[] ipWithSubmask2)
		{
			int num = ipWithSubmask1.Length / 2;
			byte[] array = new byte[num];
			byte[] array2 = new byte[num];
			Array.Copy(ipWithSubmask1, 0, array, 0, num);
			Array.Copy(ipWithSubmask1, num, array2, 0, num);
			byte[] array3 = new byte[num];
			byte[] array4 = new byte[num];
			Array.Copy(ipWithSubmask2, 0, array3, 0, num);
			Array.Copy(ipWithSubmask2, num, array4, 0, num);
			return new byte[][] { array, array2, array3, array4 };
		}

		// Token: 0x06002F6D RID: 12141 RVA: 0x000FBF88 File Offset: 0x000FAF88
		private byte[][] MinMaxIPs(byte[] ip1, byte[] subnetmask1, byte[] ip2, byte[] subnetmask2)
		{
			int num = ip1.Length;
			byte[] array = new byte[num];
			byte[] array2 = new byte[num];
			byte[] array3 = new byte[num];
			byte[] array4 = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = ip1[i] & subnetmask1[i];
				array2[i] = (ip1[i] & subnetmask1[i]) | ~subnetmask1[i];
				array3[i] = ip2[i] & subnetmask2[i];
				array4[i] = (ip2[i] & subnetmask2[i]) | ~subnetmask2[i];
			}
			return new byte[][] { array, array2, array3, array4 };
		}

		// Token: 0x06002F6E RID: 12142 RVA: 0x000FC030 File Offset: 0x000FB030
		private void CheckPermittedEmail(ISet permitted, string email)
		{
			if (permitted == null)
			{
				return;
			}
			foreach (object obj in permitted)
			{
				string text = (string)obj;
				if (this.EmailIsConstrained(email, text))
				{
					return;
				}
			}
			if (email.Length == 0 && permitted.Count == 0)
			{
				return;
			}
			throw new PkixNameConstraintValidatorException("Subject email address is not from a permitted subtree.");
		}

		// Token: 0x06002F6F RID: 12143 RVA: 0x000FC084 File Offset: 0x000FB084
		private void CheckExcludedEmail(ISet excluded, string email)
		{
			if (excluded.IsEmpty)
			{
				return;
			}
			foreach (object obj in excluded)
			{
				string text = (string)obj;
				if (this.EmailIsConstrained(email, text))
				{
					throw new PkixNameConstraintValidatorException("Email address is from an excluded subtree.");
				}
			}
		}

		// Token: 0x06002F70 RID: 12144 RVA: 0x000FC0CC File Offset: 0x000FB0CC
		private void CheckPermittedIP(ISet permitted, byte[] ip)
		{
			if (permitted == null)
			{
				return;
			}
			foreach (object obj in permitted)
			{
				byte[] array = (byte[])obj;
				if (this.IsIPConstrained(ip, array))
				{
					return;
				}
			}
			if (ip.Length == 0 && permitted.Count == 0)
			{
				return;
			}
			throw new PkixNameConstraintValidatorException("IP is not from a permitted subtree.");
		}

		// Token: 0x06002F71 RID: 12145 RVA: 0x000FC120 File Offset: 0x000FB120
		private void checkExcludedIP(ISet excluded, byte[] ip)
		{
			if (excluded.IsEmpty)
			{
				return;
			}
			foreach (object obj in excluded)
			{
				byte[] array = (byte[])obj;
				if (this.IsIPConstrained(ip, array))
				{
					throw new PkixNameConstraintValidatorException("IP is from an excluded subtree.");
				}
			}
		}

		// Token: 0x06002F72 RID: 12146 RVA: 0x000FC168 File Offset: 0x000FB168
		private bool IsIPConstrained(byte[] ip, byte[] constraint)
		{
			int num = ip.Length;
			if (num != constraint.Length / 2)
			{
				return false;
			}
			byte[] array = new byte[num];
			Array.Copy(constraint, num, array, 0, num);
			byte[] array2 = new byte[num];
			byte[] array3 = new byte[num];
			for (int i = 0; i < num; i++)
			{
				array2[i] = constraint[i] & array[i];
				array3[i] = ip[i] & array[i];
			}
			return Arrays.AreEqual(array2, array3);
		}

		// Token: 0x06002F73 RID: 12147 RVA: 0x000FC1D8 File Offset: 0x000FB1D8
		private bool EmailIsConstrained(string email, string constraint)
		{
			string text = email.Substring(email.IndexOf('@') + 1);
			if (constraint.IndexOf('@') != -1)
			{
				if (Platform.ToUpperInvariant(email).Equals(Platform.ToUpperInvariant(constraint)))
				{
					return true;
				}
			}
			else if (!constraint[0].Equals('.'))
			{
				if (Platform.ToUpperInvariant(text).Equals(Platform.ToUpperInvariant(constraint)))
				{
					return true;
				}
			}
			else if (this.WithinDomain(text, constraint))
			{
				return true;
			}
			return false;
		}

		// Token: 0x06002F74 RID: 12148 RVA: 0x000FC250 File Offset: 0x000FB250
		private bool WithinDomain(string testDomain, string domain)
		{
			string text = domain;
			if (Platform.StartsWith(text, "."))
			{
				text = text.Substring(1);
			}
			string[] array = text.Split(new char[] { '.' });
			string[] array2 = testDomain.Split(new char[] { '.' });
			if (array2.Length <= array.Length)
			{
				return false;
			}
			int num = array2.Length - array.Length;
			for (int i = -1; i < array.Length; i++)
			{
				if (i == -1)
				{
					if (array2[i + num].Equals(""))
					{
						return false;
					}
				}
				else if (!Platform.EqualsIgnoreCase(array2[i + num], array[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002F75 RID: 12149 RVA: 0x000FC2F4 File Offset: 0x000FB2F4
		private void CheckPermittedDNS(ISet permitted, string dns)
		{
			if (permitted == null)
			{
				return;
			}
			foreach (object obj in permitted)
			{
				string text = (string)obj;
				if (this.WithinDomain(dns, text) || Platform.ToUpperInvariant(dns).Equals(Platform.ToUpperInvariant(text)))
				{
					return;
				}
			}
			if (dns.Length == 0 && permitted.Count == 0)
			{
				return;
			}
			throw new PkixNameConstraintValidatorException("DNS is not from a permitted subtree.");
		}

		// Token: 0x06002F76 RID: 12150 RVA: 0x000FC35C File Offset: 0x000FB35C
		private void checkExcludedDNS(ISet excluded, string dns)
		{
			if (excluded.IsEmpty)
			{
				return;
			}
			foreach (object obj in excluded)
			{
				string text = (string)obj;
				if (this.WithinDomain(dns, text) || Platform.EqualsIgnoreCase(dns, text))
				{
					throw new PkixNameConstraintValidatorException("DNS is from an excluded subtree.");
				}
			}
		}

		// Token: 0x06002F77 RID: 12151 RVA: 0x000FC3B0 File Offset: 0x000FB3B0
		private void unionEmail(string email1, string email2, ISet union)
		{
			if (email1.IndexOf('@') != -1)
			{
				string text = email1.Substring(email1.IndexOf('@') + 1);
				if (email2.IndexOf('@') != -1)
				{
					if (Platform.EqualsIgnoreCase(email1, email2))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(text, email2))
					{
						union.Add(email2);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else
				{
					if (Platform.EqualsIgnoreCase(text, email2))
					{
						union.Add(email2);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
			}
			else if (Platform.StartsWith(email1, "."))
			{
				if (email2.IndexOf('@') != -1)
				{
					string text2 = email2.Substring(email1.IndexOf('@') + 1);
					if (this.WithinDomain(text2, email1))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(email1, email2) || Platform.EqualsIgnoreCase(email1, email2))
					{
						union.Add(email2);
						return;
					}
					if (this.WithinDomain(email2, email1))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else
				{
					if (this.WithinDomain(email2, email1))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
			}
			else if (email2.IndexOf('@') != -1)
			{
				string text3 = email2.Substring(email1.IndexOf('@') + 1);
				if (Platform.EqualsIgnoreCase(text3, email1))
				{
					union.Add(email1);
					return;
				}
				union.Add(email1);
				union.Add(email2);
				return;
			}
			else if (Platform.StartsWith(email2, "."))
			{
				if (this.WithinDomain(email1, email2))
				{
					union.Add(email2);
					return;
				}
				union.Add(email1);
				union.Add(email2);
				return;
			}
			else
			{
				if (Platform.EqualsIgnoreCase(email1, email2))
				{
					union.Add(email1);
					return;
				}
				union.Add(email1);
				union.Add(email2);
				return;
			}
		}

		// Token: 0x06002F78 RID: 12152 RVA: 0x000FC598 File Offset: 0x000FB598
		private void unionURI(string email1, string email2, ISet union)
		{
			if (email1.IndexOf('@') != -1)
			{
				string text = email1.Substring(email1.IndexOf('@') + 1);
				if (email2.IndexOf('@') != -1)
				{
					if (Platform.EqualsIgnoreCase(email1, email2))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(text, email2))
					{
						union.Add(email2);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else
				{
					if (Platform.EqualsIgnoreCase(text, email2))
					{
						union.Add(email2);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
			}
			else if (Platform.StartsWith(email1, "."))
			{
				if (email2.IndexOf('@') != -1)
				{
					string text2 = email2.Substring(email1.IndexOf('@') + 1);
					if (this.WithinDomain(text2, email1))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(email1, email2) || Platform.EqualsIgnoreCase(email1, email2))
					{
						union.Add(email2);
						return;
					}
					if (this.WithinDomain(email2, email1))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
				else
				{
					if (this.WithinDomain(email2, email1))
					{
						union.Add(email1);
						return;
					}
					union.Add(email1);
					union.Add(email2);
					return;
				}
			}
			else if (email2.IndexOf('@') != -1)
			{
				string text3 = email2.Substring(email1.IndexOf('@') + 1);
				if (Platform.EqualsIgnoreCase(text3, email1))
				{
					union.Add(email1);
					return;
				}
				union.Add(email1);
				union.Add(email2);
				return;
			}
			else if (Platform.StartsWith(email2, "."))
			{
				if (this.WithinDomain(email1, email2))
				{
					union.Add(email2);
					return;
				}
				union.Add(email1);
				union.Add(email2);
				return;
			}
			else
			{
				if (Platform.EqualsIgnoreCase(email1, email2))
				{
					union.Add(email1);
					return;
				}
				union.Add(email1);
				union.Add(email2);
				return;
			}
		}

		// Token: 0x06002F79 RID: 12153 RVA: 0x000FC780 File Offset: 0x000FB780
		private ISet intersectDNS(ISet permitted, ISet dnss)
		{
			ISet set = new HashSet();
			foreach (object obj in dnss)
			{
				string text = this.ExtractNameAsString(((GeneralSubtree)obj).Base);
				if (permitted == null)
				{
					if (text != null)
					{
						set.Add(text);
					}
				}
				else
				{
					foreach (object obj2 in permitted)
					{
						string text2 = (string)obj2;
						if (this.WithinDomain(text2, text))
						{
							set.Add(text2);
						}
						else if (this.WithinDomain(text, text2))
						{
							set.Add(text);
						}
					}
				}
			}
			return set;
		}

		// Token: 0x06002F7A RID: 12154 RVA: 0x000FC810 File Offset: 0x000FB810
		protected ISet unionDNS(ISet excluded, string dns)
		{
			if (!excluded.IsEmpty)
			{
				ISet set = new HashSet();
				foreach (object obj in excluded)
				{
					string text = (string)obj;
					if (this.WithinDomain(text, dns))
					{
						set.Add(dns);
					}
					else if (this.WithinDomain(dns, text))
					{
						set.Add(text);
					}
					else
					{
						set.Add(text);
						set.Add(dns);
					}
				}
				return set;
			}
			if (dns == null)
			{
				return excluded;
			}
			excluded.Add(dns);
			return excluded;
		}

		// Token: 0x06002F7B RID: 12155 RVA: 0x000FC88C File Offset: 0x000FB88C
		private void intersectEmail(string email1, string email2, ISet intersect)
		{
			if (email1.IndexOf('@') != -1)
			{
				string text = email1.Substring(email1.IndexOf('@') + 1);
				if (email2.IndexOf('@') != -1)
				{
					if (Platform.EqualsIgnoreCase(email1, email2))
					{
						intersect.Add(email1);
						return;
					}
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(text, email2))
					{
						intersect.Add(email1);
						return;
					}
				}
				else if (Platform.EqualsIgnoreCase(text, email2))
				{
					intersect.Add(email1);
					return;
				}
			}
			else if (Platform.StartsWith(email1, "."))
			{
				if (email2.IndexOf('@') != -1)
				{
					string text2 = email2.Substring(email1.IndexOf('@') + 1);
					if (this.WithinDomain(text2, email1))
					{
						intersect.Add(email2);
						return;
					}
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(email1, email2) || Platform.EqualsIgnoreCase(email1, email2))
					{
						intersect.Add(email1);
						return;
					}
					if (this.WithinDomain(email2, email1))
					{
						intersect.Add(email2);
						return;
					}
				}
				else if (this.WithinDomain(email2, email1))
				{
					intersect.Add(email2);
					return;
				}
			}
			else if (email2.IndexOf('@') != -1)
			{
				string text3 = email2.Substring(email2.IndexOf('@') + 1);
				if (Platform.EqualsIgnoreCase(text3, email1))
				{
					intersect.Add(email2);
					return;
				}
			}
			else if (Platform.StartsWith(email2, "."))
			{
				if (this.WithinDomain(email1, email2))
				{
					intersect.Add(email1);
					return;
				}
			}
			else if (Platform.EqualsIgnoreCase(email1, email2))
			{
				intersect.Add(email1);
			}
		}

		// Token: 0x06002F7C RID: 12156 RVA: 0x000FC9F0 File Offset: 0x000FB9F0
		private void checkExcludedURI(ISet excluded, string uri)
		{
			if (excluded.IsEmpty)
			{
				return;
			}
			foreach (object obj in excluded)
			{
				string text = (string)obj;
				if (this.IsUriConstrained(uri, text))
				{
					throw new PkixNameConstraintValidatorException("URI is from an excluded subtree.");
				}
			}
		}

		// Token: 0x06002F7D RID: 12157 RVA: 0x000FCA38 File Offset: 0x000FBA38
		private ISet intersectURI(ISet permitted, ISet uris)
		{
			ISet set = new HashSet();
			foreach (object obj in uris)
			{
				string text = this.ExtractNameAsString(((GeneralSubtree)obj).Base);
				if (permitted == null)
				{
					if (text != null)
					{
						set.Add(text);
					}
				}
				else
				{
					foreach (object obj2 in permitted)
					{
						string text2 = (string)obj2;
						this.intersectURI(text2, text, set);
					}
				}
			}
			return set;
		}

		// Token: 0x06002F7E RID: 12158 RVA: 0x000FCAAC File Offset: 0x000FBAAC
		private ISet unionURI(ISet excluded, string uri)
		{
			if (!excluded.IsEmpty)
			{
				ISet set = new HashSet();
				foreach (object obj in excluded)
				{
					string text = (string)obj;
					this.unionURI(text, uri, set);
				}
				return set;
			}
			if (uri == null)
			{
				return excluded;
			}
			excluded.Add(uri);
			return excluded;
		}

		// Token: 0x06002F7F RID: 12159 RVA: 0x000FCAFC File Offset: 0x000FBAFC
		private void intersectURI(string email1, string email2, ISet intersect)
		{
			if (email1.IndexOf('@') != -1)
			{
				string text = email1.Substring(email1.IndexOf('@') + 1);
				if (email2.IndexOf('@') != -1)
				{
					if (Platform.EqualsIgnoreCase(email1, email2))
					{
						intersect.Add(email1);
						return;
					}
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(text, email2))
					{
						intersect.Add(email1);
						return;
					}
				}
				else if (Platform.EqualsIgnoreCase(text, email2))
				{
					intersect.Add(email1);
					return;
				}
			}
			else if (Platform.StartsWith(email1, "."))
			{
				if (email2.IndexOf('@') != -1)
				{
					string text2 = email2.Substring(email1.IndexOf('@') + 1);
					if (this.WithinDomain(text2, email1))
					{
						intersect.Add(email2);
						return;
					}
				}
				else if (Platform.StartsWith(email2, "."))
				{
					if (this.WithinDomain(email1, email2) || Platform.EqualsIgnoreCase(email1, email2))
					{
						intersect.Add(email1);
						return;
					}
					if (this.WithinDomain(email2, email1))
					{
						intersect.Add(email2);
						return;
					}
				}
				else if (this.WithinDomain(email2, email1))
				{
					intersect.Add(email2);
					return;
				}
			}
			else if (email2.IndexOf('@') != -1)
			{
				string text3 = email2.Substring(email2.IndexOf('@') + 1);
				if (Platform.EqualsIgnoreCase(text3, email1))
				{
					intersect.Add(email2);
					return;
				}
			}
			else if (Platform.StartsWith(email2, "."))
			{
				if (this.WithinDomain(email1, email2))
				{
					intersect.Add(email1);
					return;
				}
			}
			else if (Platform.EqualsIgnoreCase(email1, email2))
			{
				intersect.Add(email1);
			}
		}

		// Token: 0x06002F80 RID: 12160 RVA: 0x000FCC60 File Offset: 0x000FBC60
		private void CheckPermittedURI(ISet permitted, string uri)
		{
			if (permitted == null)
			{
				return;
			}
			foreach (object obj in permitted)
			{
				string text = (string)obj;
				if (this.IsUriConstrained(uri, text))
				{
					return;
				}
			}
			if (uri.Length == 0 && permitted.Count == 0)
			{
				return;
			}
			throw new PkixNameConstraintValidatorException("URI is not from a permitted subtree.");
		}

		// Token: 0x06002F81 RID: 12161 RVA: 0x000FCCB4 File Offset: 0x000FBCB4
		private bool IsUriConstrained(string uri, string constraint)
		{
			string text = PkixNameConstraintValidator.ExtractHostFromURL(uri);
			if (!Platform.StartsWith(constraint, "."))
			{
				if (Platform.EqualsIgnoreCase(text, constraint))
				{
					return true;
				}
			}
			else if (this.WithinDomain(text, constraint))
			{
				return true;
			}
			return false;
		}

		// Token: 0x06002F82 RID: 12162 RVA: 0x000FCCF0 File Offset: 0x000FBCF0
		private static string ExtractHostFromURL(string url)
		{
			string text = url.Substring(url.IndexOf(':') + 1);
			int num = Platform.IndexOf(text, "//");
			if (num != -1)
			{
				text = text.Substring(num + 2);
			}
			if (text.LastIndexOf(':') != -1)
			{
				text = text.Substring(0, text.LastIndexOf(':'));
			}
			text = text.Substring(text.IndexOf(':') + 1);
			text = text.Substring(text.IndexOf('@') + 1);
			if (text.IndexOf('/') != -1)
			{
				text = text.Substring(0, text.IndexOf('/'));
			}
			return text;
		}

		// Token: 0x06002F83 RID: 12163 RVA: 0x000FCD84 File Offset: 0x000FBD84
		public void checkPermitted(GeneralName name)
		{
			switch (name.TagNo)
			{
			case 1:
				this.CheckPermittedEmail(this.permittedSubtreesEmail, this.ExtractNameAsString(name));
				return;
			case 2:
				this.CheckPermittedDNS(this.permittedSubtreesDNS, DerIA5String.GetInstance(name.Name).GetString());
				return;
			case 3:
			case 5:
				break;
			case 4:
				this.CheckPermittedDN(Asn1Sequence.GetInstance(name.Name.ToAsn1Object()));
				return;
			case 6:
				this.CheckPermittedURI(this.permittedSubtreesURI, DerIA5String.GetInstance(name.Name).GetString());
				return;
			case 7:
			{
				byte[] octets = Asn1OctetString.GetInstance(name.Name).GetOctets();
				this.CheckPermittedIP(this.permittedSubtreesIP, octets);
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06002F84 RID: 12164 RVA: 0x000FCE40 File Offset: 0x000FBE40
		public void checkExcluded(GeneralName name)
		{
			switch (name.TagNo)
			{
			case 1:
				this.CheckExcludedEmail(this.excludedSubtreesEmail, this.ExtractNameAsString(name));
				return;
			case 2:
				this.checkExcludedDNS(this.excludedSubtreesDNS, DerIA5String.GetInstance(name.Name).GetString());
				return;
			case 3:
			case 5:
				break;
			case 4:
				this.CheckExcludedDN(Asn1Sequence.GetInstance(name.Name.ToAsn1Object()));
				return;
			case 6:
				this.checkExcludedURI(this.excludedSubtreesURI, DerIA5String.GetInstance(name.Name).GetString());
				return;
			case 7:
			{
				byte[] octets = Asn1OctetString.GetInstance(name.Name).GetOctets();
				this.checkExcludedIP(this.excludedSubtreesIP, octets);
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x06002F85 RID: 12165 RVA: 0x000FCEFC File Offset: 0x000FBEFC
		public void IntersectPermittedSubtree(Asn1Sequence permitted)
		{
			IDictionary dictionary = Platform.CreateHashtable();
			foreach (object obj in permitted)
			{
				GeneralSubtree instance = GeneralSubtree.GetInstance(obj);
				int tagNo = instance.Base.TagNo;
				if (dictionary[tagNo] == null)
				{
					dictionary[tagNo] = new HashSet();
				}
				((ISet)dictionary[tagNo]).Add(instance);
			}
			foreach (object obj2 in dictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				switch ((int)dictionaryEntry.Key)
				{
				case 1:
					this.permittedSubtreesEmail = this.IntersectEmail(this.permittedSubtreesEmail, (ISet)dictionaryEntry.Value);
					break;
				case 2:
					this.permittedSubtreesDNS = this.intersectDNS(this.permittedSubtreesDNS, (ISet)dictionaryEntry.Value);
					break;
				case 4:
					this.permittedSubtreesDN = this.IntersectDN(this.permittedSubtreesDN, (ISet)dictionaryEntry.Value);
					break;
				case 6:
					this.permittedSubtreesURI = this.intersectURI(this.permittedSubtreesURI, (ISet)dictionaryEntry.Value);
					break;
				case 7:
					this.permittedSubtreesIP = this.IntersectIP(this.permittedSubtreesIP, (ISet)dictionaryEntry.Value);
					break;
				}
			}
		}

		// Token: 0x06002F86 RID: 12166 RVA: 0x000FD074 File Offset: 0x000FC074
		private string ExtractNameAsString(GeneralName name)
		{
			return DerIA5String.GetInstance(name.Name).GetString();
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x000FD094 File Offset: 0x000FC094
		public void IntersectEmptyPermittedSubtree(int nameType)
		{
			switch (nameType)
			{
			case 1:
				this.permittedSubtreesEmail = new HashSet();
				return;
			case 2:
				this.permittedSubtreesDNS = new HashSet();
				return;
			case 3:
			case 5:
				break;
			case 4:
				this.permittedSubtreesDN = new HashSet();
				return;
			case 6:
				this.permittedSubtreesURI = new HashSet();
				return;
			case 7:
				this.permittedSubtreesIP = new HashSet();
				break;
			default:
				return;
			}
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x000FD104 File Offset: 0x000FC104
		public void AddExcludedSubtree(GeneralSubtree subtree)
		{
			GeneralName @base = subtree.Base;
			switch (@base.TagNo)
			{
			case 1:
				this.excludedSubtreesEmail = this.UnionEmail(this.excludedSubtreesEmail, this.ExtractNameAsString(@base));
				return;
			case 2:
				this.excludedSubtreesDNS = this.unionDNS(this.excludedSubtreesDNS, this.ExtractNameAsString(@base));
				return;
			case 3:
			case 5:
				break;
			case 4:
				this.excludedSubtreesDN = this.UnionDN(this.excludedSubtreesDN, (Asn1Sequence)@base.Name.ToAsn1Object());
				return;
			case 6:
				this.excludedSubtreesURI = this.unionURI(this.excludedSubtreesURI, this.ExtractNameAsString(@base));
				return;
			case 7:
				this.excludedSubtreesIP = this.UnionIP(this.excludedSubtreesIP, Asn1OctetString.GetInstance(@base.Name).GetOctets());
				break;
			default:
				return;
			}
		}

		// Token: 0x06002F89 RID: 12169 RVA: 0x000FD1D8 File Offset: 0x000FC1D8
		private static byte[] Max(byte[] ip1, byte[] ip2)
		{
			for (int i = 0; i < ip1.Length; i++)
			{
				if (((int)ip1[i] & 65535) > ((int)ip2[i] & 65535))
				{
					return ip1;
				}
			}
			return ip2;
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x000FD20C File Offset: 0x000FC20C
		private static byte[] Min(byte[] ip1, byte[] ip2)
		{
			for (int i = 0; i < ip1.Length; i++)
			{
				if (((int)ip1[i] & 65535) < ((int)ip2[i] & 65535))
				{
					return ip1;
				}
			}
			return ip2;
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x000FD240 File Offset: 0x000FC240
		private static int CompareTo(byte[] ip1, byte[] ip2)
		{
			if (Arrays.AreEqual(ip1, ip2))
			{
				return 0;
			}
			if (Arrays.AreEqual(PkixNameConstraintValidator.Max(ip1, ip2), ip1))
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x000FD26C File Offset: 0x000FC26C
		private static byte[] Or(byte[] ip1, byte[] ip2)
		{
			byte[] array = new byte[ip1.Length];
			for (int i = 0; i < ip1.Length; i++)
			{
				array[i] = ip1[i] | ip2[i];
			}
			return array;
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x000FD29C File Offset: 0x000FC29C
		[Obsolete("Use GetHashCode instead")]
		public int HashCode()
		{
			return this.GetHashCode();
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x000FD2B0 File Offset: 0x000FC2B0
		public override int GetHashCode()
		{
			return this.HashCollection(this.excludedSubtreesDN) + this.HashCollection(this.excludedSubtreesDNS) + this.HashCollection(this.excludedSubtreesEmail) + this.HashCollection(this.excludedSubtreesIP) + this.HashCollection(this.excludedSubtreesURI) + this.HashCollection(this.permittedSubtreesDN) + this.HashCollection(this.permittedSubtreesDNS) + this.HashCollection(this.permittedSubtreesEmail) + this.HashCollection(this.permittedSubtreesIP) + this.HashCollection(this.permittedSubtreesURI);
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000FD340 File Offset: 0x000FC340
		private int HashCollection(ICollection coll)
		{
			if (coll == null)
			{
				return 0;
			}
			int num = 0;
			foreach (object obj in coll)
			{
				if (obj is byte[])
				{
					num += Arrays.GetHashCode((byte[])obj);
				}
				else
				{
					num += obj.GetHashCode();
				}
			}
			return num;
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x000FD390 File Offset: 0x000FC390
		public override bool Equals(object o)
		{
			if (!(o is PkixNameConstraintValidator))
			{
				return false;
			}
			PkixNameConstraintValidator pkixNameConstraintValidator = (PkixNameConstraintValidator)o;
			return this.CollectionsAreEqual(pkixNameConstraintValidator.excludedSubtreesDN, this.excludedSubtreesDN) && this.CollectionsAreEqual(pkixNameConstraintValidator.excludedSubtreesDNS, this.excludedSubtreesDNS) && this.CollectionsAreEqual(pkixNameConstraintValidator.excludedSubtreesEmail, this.excludedSubtreesEmail) && this.CollectionsAreEqual(pkixNameConstraintValidator.excludedSubtreesIP, this.excludedSubtreesIP) && this.CollectionsAreEqual(pkixNameConstraintValidator.excludedSubtreesURI, this.excludedSubtreesURI) && this.CollectionsAreEqual(pkixNameConstraintValidator.permittedSubtreesDN, this.permittedSubtreesDN) && this.CollectionsAreEqual(pkixNameConstraintValidator.permittedSubtreesDNS, this.permittedSubtreesDNS) && this.CollectionsAreEqual(pkixNameConstraintValidator.permittedSubtreesEmail, this.permittedSubtreesEmail) && this.CollectionsAreEqual(pkixNameConstraintValidator.permittedSubtreesIP, this.permittedSubtreesIP) && this.CollectionsAreEqual(pkixNameConstraintValidator.permittedSubtreesURI, this.permittedSubtreesURI);
		}

		// Token: 0x06002F91 RID: 12177 RVA: 0x000FD480 File Offset: 0x000FC480
		private bool CollectionsAreEqual(ICollection coll1, ICollection coll2)
		{
			if (coll1 == coll2)
			{
				return true;
			}
			if (coll1 == null || coll2 == null)
			{
				return false;
			}
			if (coll1.Count != coll2.Count)
			{
				return false;
			}
			foreach (object obj in coll1)
			{
				IEnumerator enumerator2 = coll2.GetEnumerator();
				bool flag = false;
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					if (this.SpecialEquals(obj, obj2))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06002F92 RID: 12178 RVA: 0x000FD4F4 File Offset: 0x000FC4F4
		private bool SpecialEquals(object o1, object o2)
		{
			if (o1 == o2)
			{
				return true;
			}
			if (o1 == null || o2 == null)
			{
				return false;
			}
			if (o1 is byte[] && o2 is byte[])
			{
				return Arrays.AreEqual((byte[])o1, (byte[])o2);
			}
			return o1.Equals(o2);
		}

		// Token: 0x06002F93 RID: 12179 RVA: 0x000FD538 File Offset: 0x000FC538
		private string StringifyIP(byte[] ip)
		{
			string text = "";
			for (int i = 0; i < ip.Length / 2; i++)
			{
				text = text + (int)(ip[i] & byte.MaxValue) + ".";
			}
			text = text.Substring(0, text.Length - 1);
			text += "/";
			for (int j = ip.Length / 2; j < ip.Length; j++)
			{
				text = text + (int)(ip[j] & byte.MaxValue) + ".";
			}
			return text.Substring(0, text.Length - 1);
		}

		// Token: 0x06002F94 RID: 12180 RVA: 0x000FD5D0 File Offset: 0x000FC5D0
		private string StringifyIPCollection(ISet ips)
		{
			string text = "";
			text += "[";
			foreach (object obj in ips)
			{
				text = text + this.StringifyIP((byte[])obj) + ",";
			}
			if (text.Length > 1)
			{
				text = text.Substring(0, text.Length - 1);
			}
			return text + "]";
		}

		// Token: 0x06002F95 RID: 12181 RVA: 0x000FD644 File Offset: 0x000FC644
		public override string ToString()
		{
			string text = "";
			text += "permitted:\n";
			if (this.permittedSubtreesDN != null)
			{
				text += "DN:\n";
				text = text + this.permittedSubtreesDN.ToString() + "\n";
			}
			if (this.permittedSubtreesDNS != null)
			{
				text += "DNS:\n";
				text = text + this.permittedSubtreesDNS.ToString() + "\n";
			}
			if (this.permittedSubtreesEmail != null)
			{
				text += "Email:\n";
				text = text + this.permittedSubtreesEmail.ToString() + "\n";
			}
			if (this.permittedSubtreesURI != null)
			{
				text += "URI:\n";
				text = text + this.permittedSubtreesURI.ToString() + "\n";
			}
			if (this.permittedSubtreesIP != null)
			{
				text += "IP:\n";
				text = text + this.StringifyIPCollection(this.permittedSubtreesIP) + "\n";
			}
			text += "excluded:\n";
			if (!this.excludedSubtreesDN.IsEmpty)
			{
				text += "DN:\n";
				text = text + this.excludedSubtreesDN.ToString() + "\n";
			}
			if (!this.excludedSubtreesDNS.IsEmpty)
			{
				text += "DNS:\n";
				text = text + this.excludedSubtreesDNS.ToString() + "\n";
			}
			if (!this.excludedSubtreesEmail.IsEmpty)
			{
				text += "Email:\n";
				text = text + this.excludedSubtreesEmail.ToString() + "\n";
			}
			if (!this.excludedSubtreesURI.IsEmpty)
			{
				text += "URI:\n";
				text = text + this.excludedSubtreesURI.ToString() + "\n";
			}
			if (!this.excludedSubtreesIP.IsEmpty)
			{
				text += "IP:\n";
				text = text + this.StringifyIPCollection(this.excludedSubtreesIP) + "\n";
			}
			return text;
		}

		// Token: 0x04001748 RID: 5960
		private ISet excludedSubtreesDN = new HashSet();

		// Token: 0x04001749 RID: 5961
		private ISet excludedSubtreesDNS = new HashSet();

		// Token: 0x0400174A RID: 5962
		private ISet excludedSubtreesEmail = new HashSet();

		// Token: 0x0400174B RID: 5963
		private ISet excludedSubtreesURI = new HashSet();

		// Token: 0x0400174C RID: 5964
		private ISet excludedSubtreesIP = new HashSet();

		// Token: 0x0400174D RID: 5965
		private ISet permittedSubtreesDN;

		// Token: 0x0400174E RID: 5966
		private ISet permittedSubtreesDNS;

		// Token: 0x0400174F RID: 5967
		private ISet permittedSubtreesEmail;

		// Token: 0x04001750 RID: 5968
		private ISet permittedSubtreesURI;

		// Token: 0x04001751 RID: 5969
		private ISet permittedSubtreesIP;
	}
}
