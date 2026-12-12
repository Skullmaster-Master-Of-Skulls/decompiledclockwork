using System;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x0200042E RID: 1070
	public abstract class CipherSuite
	{
		// Token: 0x06001CB3 RID: 7347 RVA: 0x00098A74 File Offset: 0x00097A74
		public static bool IsScsv(int cipherSuite)
		{
			return cipherSuite == 255 || cipherSuite == 22016;
		}

		// Token: 0x04001133 RID: 4403
		public const int TLS_NULL_WITH_NULL_NULL = 0;

		// Token: 0x04001134 RID: 4404
		public const int TLS_RSA_WITH_NULL_MD5 = 1;

		// Token: 0x04001135 RID: 4405
		public const int TLS_RSA_WITH_NULL_SHA = 2;

		// Token: 0x04001136 RID: 4406
		public const int TLS_RSA_EXPORT_WITH_RC4_40_MD5 = 3;

		// Token: 0x04001137 RID: 4407
		public const int TLS_RSA_WITH_RC4_128_MD5 = 4;

		// Token: 0x04001138 RID: 4408
		public const int TLS_RSA_WITH_RC4_128_SHA = 5;

		// Token: 0x04001139 RID: 4409
		public const int TLS_RSA_EXPORT_WITH_RC2_CBC_40_MD5 = 6;

		// Token: 0x0400113A RID: 4410
		public const int TLS_RSA_WITH_IDEA_CBC_SHA = 7;

		// Token: 0x0400113B RID: 4411
		public const int TLS_RSA_EXPORT_WITH_DES40_CBC_SHA = 8;

		// Token: 0x0400113C RID: 4412
		public const int TLS_RSA_WITH_DES_CBC_SHA = 9;

		// Token: 0x0400113D RID: 4413
		public const int TLS_RSA_WITH_3DES_EDE_CBC_SHA = 10;

		// Token: 0x0400113E RID: 4414
		public const int TLS_DH_DSS_EXPORT_WITH_DES40_CBC_SHA = 11;

		// Token: 0x0400113F RID: 4415
		public const int TLS_DH_DSS_WITH_DES_CBC_SHA = 12;

		// Token: 0x04001140 RID: 4416
		public const int TLS_DH_DSS_WITH_3DES_EDE_CBC_SHA = 13;

		// Token: 0x04001141 RID: 4417
		public const int TLS_DH_RSA_EXPORT_WITH_DES40_CBC_SHA = 14;

		// Token: 0x04001142 RID: 4418
		public const int TLS_DH_RSA_WITH_DES_CBC_SHA = 15;

		// Token: 0x04001143 RID: 4419
		public const int TLS_DH_RSA_WITH_3DES_EDE_CBC_SHA = 16;

		// Token: 0x04001144 RID: 4420
		public const int TLS_DHE_DSS_EXPORT_WITH_DES40_CBC_SHA = 17;

		// Token: 0x04001145 RID: 4421
		public const int TLS_DHE_DSS_WITH_DES_CBC_SHA = 18;

		// Token: 0x04001146 RID: 4422
		public const int TLS_DHE_DSS_WITH_3DES_EDE_CBC_SHA = 19;

		// Token: 0x04001147 RID: 4423
		public const int TLS_DHE_RSA_EXPORT_WITH_DES40_CBC_SHA = 20;

		// Token: 0x04001148 RID: 4424
		public const int TLS_DHE_RSA_WITH_DES_CBC_SHA = 21;

		// Token: 0x04001149 RID: 4425
		public const int TLS_DHE_RSA_WITH_3DES_EDE_CBC_SHA = 22;

		// Token: 0x0400114A RID: 4426
		public const int TLS_DH_anon_EXPORT_WITH_RC4_40_MD5 = 23;

		// Token: 0x0400114B RID: 4427
		public const int TLS_DH_anon_WITH_RC4_128_MD5 = 24;

		// Token: 0x0400114C RID: 4428
		public const int TLS_DH_anon_EXPORT_WITH_DES40_CBC_SHA = 25;

		// Token: 0x0400114D RID: 4429
		public const int TLS_DH_anon_WITH_DES_CBC_SHA = 26;

		// Token: 0x0400114E RID: 4430
		public const int TLS_DH_anon_WITH_3DES_EDE_CBC_SHA = 27;

		// Token: 0x0400114F RID: 4431
		public const int TLS_RSA_WITH_AES_128_CBC_SHA = 47;

		// Token: 0x04001150 RID: 4432
		public const int TLS_DH_DSS_WITH_AES_128_CBC_SHA = 48;

		// Token: 0x04001151 RID: 4433
		public const int TLS_DH_RSA_WITH_AES_128_CBC_SHA = 49;

		// Token: 0x04001152 RID: 4434
		public const int TLS_DHE_DSS_WITH_AES_128_CBC_SHA = 50;

		// Token: 0x04001153 RID: 4435
		public const int TLS_DHE_RSA_WITH_AES_128_CBC_SHA = 51;

		// Token: 0x04001154 RID: 4436
		public const int TLS_DH_anon_WITH_AES_128_CBC_SHA = 52;

		// Token: 0x04001155 RID: 4437
		public const int TLS_RSA_WITH_AES_256_CBC_SHA = 53;

		// Token: 0x04001156 RID: 4438
		public const int TLS_DH_DSS_WITH_AES_256_CBC_SHA = 54;

		// Token: 0x04001157 RID: 4439
		public const int TLS_DH_RSA_WITH_AES_256_CBC_SHA = 55;

		// Token: 0x04001158 RID: 4440
		public const int TLS_DHE_DSS_WITH_AES_256_CBC_SHA = 56;

		// Token: 0x04001159 RID: 4441
		public const int TLS_DHE_RSA_WITH_AES_256_CBC_SHA = 57;

		// Token: 0x0400115A RID: 4442
		public const int TLS_DH_anon_WITH_AES_256_CBC_SHA = 58;

		// Token: 0x0400115B RID: 4443
		public const int TLS_RSA_WITH_CAMELLIA_128_CBC_SHA = 65;

		// Token: 0x0400115C RID: 4444
		public const int TLS_DH_DSS_WITH_CAMELLIA_128_CBC_SHA = 66;

		// Token: 0x0400115D RID: 4445
		public const int TLS_DH_RSA_WITH_CAMELLIA_128_CBC_SHA = 67;

		// Token: 0x0400115E RID: 4446
		public const int TLS_DHE_DSS_WITH_CAMELLIA_128_CBC_SHA = 68;

		// Token: 0x0400115F RID: 4447
		public const int TLS_DHE_RSA_WITH_CAMELLIA_128_CBC_SHA = 69;

		// Token: 0x04001160 RID: 4448
		public const int TLS_DH_anon_WITH_CAMELLIA_128_CBC_SHA = 70;

		// Token: 0x04001161 RID: 4449
		public const int TLS_RSA_WITH_CAMELLIA_256_CBC_SHA = 132;

		// Token: 0x04001162 RID: 4450
		public const int TLS_DH_DSS_WITH_CAMELLIA_256_CBC_SHA = 133;

		// Token: 0x04001163 RID: 4451
		public const int TLS_DH_RSA_WITH_CAMELLIA_256_CBC_SHA = 134;

		// Token: 0x04001164 RID: 4452
		public const int TLS_DHE_DSS_WITH_CAMELLIA_256_CBC_SHA = 135;

		// Token: 0x04001165 RID: 4453
		public const int TLS_DHE_RSA_WITH_CAMELLIA_256_CBC_SHA = 136;

		// Token: 0x04001166 RID: 4454
		public const int TLS_DH_anon_WITH_CAMELLIA_256_CBC_SHA = 137;

		// Token: 0x04001167 RID: 4455
		public const int TLS_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 186;

		// Token: 0x04001168 RID: 4456
		public const int TLS_DH_DSS_WITH_CAMELLIA_128_CBC_SHA256 = 187;

		// Token: 0x04001169 RID: 4457
		public const int TLS_DH_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 188;

		// Token: 0x0400116A RID: 4458
		public const int TLS_DHE_DSS_WITH_CAMELLIA_128_CBC_SHA256 = 189;

		// Token: 0x0400116B RID: 4459
		public const int TLS_DHE_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 190;

		// Token: 0x0400116C RID: 4460
		public const int TLS_DH_anon_WITH_CAMELLIA_128_CBC_SHA256 = 191;

		// Token: 0x0400116D RID: 4461
		public const int TLS_RSA_WITH_CAMELLIA_256_CBC_SHA256 = 192;

		// Token: 0x0400116E RID: 4462
		public const int TLS_DH_DSS_WITH_CAMELLIA_256_CBC_SHA256 = 193;

		// Token: 0x0400116F RID: 4463
		public const int TLS_DH_RSA_WITH_CAMELLIA_256_CBC_SHA256 = 194;

		// Token: 0x04001170 RID: 4464
		public const int TLS_DHE_DSS_WITH_CAMELLIA_256_CBC_SHA256 = 195;

		// Token: 0x04001171 RID: 4465
		public const int TLS_DHE_RSA_WITH_CAMELLIA_256_CBC_SHA256 = 196;

		// Token: 0x04001172 RID: 4466
		public const int TLS_DH_anon_WITH_CAMELLIA_256_CBC_SHA256 = 197;

		// Token: 0x04001173 RID: 4467
		public const int TLS_RSA_WITH_SEED_CBC_SHA = 150;

		// Token: 0x04001174 RID: 4468
		public const int TLS_DH_DSS_WITH_SEED_CBC_SHA = 151;

		// Token: 0x04001175 RID: 4469
		public const int TLS_DH_RSA_WITH_SEED_CBC_SHA = 152;

		// Token: 0x04001176 RID: 4470
		public const int TLS_DHE_DSS_WITH_SEED_CBC_SHA = 153;

		// Token: 0x04001177 RID: 4471
		public const int TLS_DHE_RSA_WITH_SEED_CBC_SHA = 154;

		// Token: 0x04001178 RID: 4472
		public const int TLS_DH_anon_WITH_SEED_CBC_SHA = 155;

		// Token: 0x04001179 RID: 4473
		public const int TLS_PSK_WITH_RC4_128_SHA = 138;

		// Token: 0x0400117A RID: 4474
		public const int TLS_PSK_WITH_3DES_EDE_CBC_SHA = 139;

		// Token: 0x0400117B RID: 4475
		public const int TLS_PSK_WITH_AES_128_CBC_SHA = 140;

		// Token: 0x0400117C RID: 4476
		public const int TLS_PSK_WITH_AES_256_CBC_SHA = 141;

		// Token: 0x0400117D RID: 4477
		public const int TLS_DHE_PSK_WITH_RC4_128_SHA = 142;

		// Token: 0x0400117E RID: 4478
		public const int TLS_DHE_PSK_WITH_3DES_EDE_CBC_SHA = 143;

		// Token: 0x0400117F RID: 4479
		public const int TLS_DHE_PSK_WITH_AES_128_CBC_SHA = 144;

		// Token: 0x04001180 RID: 4480
		public const int TLS_DHE_PSK_WITH_AES_256_CBC_SHA = 145;

		// Token: 0x04001181 RID: 4481
		public const int TLS_RSA_PSK_WITH_RC4_128_SHA = 146;

		// Token: 0x04001182 RID: 4482
		public const int TLS_RSA_PSK_WITH_3DES_EDE_CBC_SHA = 147;

		// Token: 0x04001183 RID: 4483
		public const int TLS_RSA_PSK_WITH_AES_128_CBC_SHA = 148;

		// Token: 0x04001184 RID: 4484
		public const int TLS_RSA_PSK_WITH_AES_256_CBC_SHA = 149;

		// Token: 0x04001185 RID: 4485
		public const int TLS_ECDH_ECDSA_WITH_NULL_SHA = 49153;

		// Token: 0x04001186 RID: 4486
		public const int TLS_ECDH_ECDSA_WITH_RC4_128_SHA = 49154;

		// Token: 0x04001187 RID: 4487
		public const int TLS_ECDH_ECDSA_WITH_3DES_EDE_CBC_SHA = 49155;

		// Token: 0x04001188 RID: 4488
		public const int TLS_ECDH_ECDSA_WITH_AES_128_CBC_SHA = 49156;

		// Token: 0x04001189 RID: 4489
		public const int TLS_ECDH_ECDSA_WITH_AES_256_CBC_SHA = 49157;

		// Token: 0x0400118A RID: 4490
		public const int TLS_ECDHE_ECDSA_WITH_NULL_SHA = 49158;

		// Token: 0x0400118B RID: 4491
		public const int TLS_ECDHE_ECDSA_WITH_RC4_128_SHA = 49159;

		// Token: 0x0400118C RID: 4492
		public const int TLS_ECDHE_ECDSA_WITH_3DES_EDE_CBC_SHA = 49160;

		// Token: 0x0400118D RID: 4493
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA = 49161;

		// Token: 0x0400118E RID: 4494
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA = 49162;

		// Token: 0x0400118F RID: 4495
		public const int TLS_ECDH_RSA_WITH_NULL_SHA = 49163;

		// Token: 0x04001190 RID: 4496
		public const int TLS_ECDH_RSA_WITH_RC4_128_SHA = 49164;

		// Token: 0x04001191 RID: 4497
		public const int TLS_ECDH_RSA_WITH_3DES_EDE_CBC_SHA = 49165;

		// Token: 0x04001192 RID: 4498
		public const int TLS_ECDH_RSA_WITH_AES_128_CBC_SHA = 49166;

		// Token: 0x04001193 RID: 4499
		public const int TLS_ECDH_RSA_WITH_AES_256_CBC_SHA = 49167;

		// Token: 0x04001194 RID: 4500
		public const int TLS_ECDHE_RSA_WITH_NULL_SHA = 49168;

		// Token: 0x04001195 RID: 4501
		public const int TLS_ECDHE_RSA_WITH_RC4_128_SHA = 49169;

		// Token: 0x04001196 RID: 4502
		public const int TLS_ECDHE_RSA_WITH_3DES_EDE_CBC_SHA = 49170;

		// Token: 0x04001197 RID: 4503
		public const int TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA = 49171;

		// Token: 0x04001198 RID: 4504
		public const int TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA = 49172;

		// Token: 0x04001199 RID: 4505
		public const int TLS_ECDH_anon_WITH_NULL_SHA = 49173;

		// Token: 0x0400119A RID: 4506
		public const int TLS_ECDH_anon_WITH_RC4_128_SHA = 49174;

		// Token: 0x0400119B RID: 4507
		public const int TLS_ECDH_anon_WITH_3DES_EDE_CBC_SHA = 49175;

		// Token: 0x0400119C RID: 4508
		public const int TLS_ECDH_anon_WITH_AES_128_CBC_SHA = 49176;

		// Token: 0x0400119D RID: 4509
		public const int TLS_ECDH_anon_WITH_AES_256_CBC_SHA = 49177;

		// Token: 0x0400119E RID: 4510
		public const int TLS_PSK_WITH_NULL_SHA = 44;

		// Token: 0x0400119F RID: 4511
		public const int TLS_DHE_PSK_WITH_NULL_SHA = 45;

		// Token: 0x040011A0 RID: 4512
		public const int TLS_RSA_PSK_WITH_NULL_SHA = 46;

		// Token: 0x040011A1 RID: 4513
		public const int TLS_SRP_SHA_WITH_3DES_EDE_CBC_SHA = 49178;

		// Token: 0x040011A2 RID: 4514
		public const int TLS_SRP_SHA_RSA_WITH_3DES_EDE_CBC_SHA = 49179;

		// Token: 0x040011A3 RID: 4515
		public const int TLS_SRP_SHA_DSS_WITH_3DES_EDE_CBC_SHA = 49180;

		// Token: 0x040011A4 RID: 4516
		public const int TLS_SRP_SHA_WITH_AES_128_CBC_SHA = 49181;

		// Token: 0x040011A5 RID: 4517
		public const int TLS_SRP_SHA_RSA_WITH_AES_128_CBC_SHA = 49182;

		// Token: 0x040011A6 RID: 4518
		public const int TLS_SRP_SHA_DSS_WITH_AES_128_CBC_SHA = 49183;

		// Token: 0x040011A7 RID: 4519
		public const int TLS_SRP_SHA_WITH_AES_256_CBC_SHA = 49184;

		// Token: 0x040011A8 RID: 4520
		public const int TLS_SRP_SHA_RSA_WITH_AES_256_CBC_SHA = 49185;

		// Token: 0x040011A9 RID: 4521
		public const int TLS_SRP_SHA_DSS_WITH_AES_256_CBC_SHA = 49186;

		// Token: 0x040011AA RID: 4522
		public const int TLS_RSA_WITH_NULL_SHA256 = 59;

		// Token: 0x040011AB RID: 4523
		public const int TLS_RSA_WITH_AES_128_CBC_SHA256 = 60;

		// Token: 0x040011AC RID: 4524
		public const int TLS_RSA_WITH_AES_256_CBC_SHA256 = 61;

		// Token: 0x040011AD RID: 4525
		public const int TLS_DH_DSS_WITH_AES_128_CBC_SHA256 = 62;

		// Token: 0x040011AE RID: 4526
		public const int TLS_DH_RSA_WITH_AES_128_CBC_SHA256 = 63;

		// Token: 0x040011AF RID: 4527
		public const int TLS_DHE_DSS_WITH_AES_128_CBC_SHA256 = 64;

		// Token: 0x040011B0 RID: 4528
		public const int TLS_DHE_RSA_WITH_AES_128_CBC_SHA256 = 103;

		// Token: 0x040011B1 RID: 4529
		public const int TLS_DH_DSS_WITH_AES_256_CBC_SHA256 = 104;

		// Token: 0x040011B2 RID: 4530
		public const int TLS_DH_RSA_WITH_AES_256_CBC_SHA256 = 105;

		// Token: 0x040011B3 RID: 4531
		public const int TLS_DHE_DSS_WITH_AES_256_CBC_SHA256 = 106;

		// Token: 0x040011B4 RID: 4532
		public const int TLS_DHE_RSA_WITH_AES_256_CBC_SHA256 = 107;

		// Token: 0x040011B5 RID: 4533
		public const int TLS_DH_anon_WITH_AES_128_CBC_SHA256 = 108;

		// Token: 0x040011B6 RID: 4534
		public const int TLS_DH_anon_WITH_AES_256_CBC_SHA256 = 109;

		// Token: 0x040011B7 RID: 4535
		public const int TLS_RSA_WITH_AES_128_GCM_SHA256 = 156;

		// Token: 0x040011B8 RID: 4536
		public const int TLS_RSA_WITH_AES_256_GCM_SHA384 = 157;

		// Token: 0x040011B9 RID: 4537
		public const int TLS_DHE_RSA_WITH_AES_128_GCM_SHA256 = 158;

		// Token: 0x040011BA RID: 4538
		public const int TLS_DHE_RSA_WITH_AES_256_GCM_SHA384 = 159;

		// Token: 0x040011BB RID: 4539
		public const int TLS_DH_RSA_WITH_AES_128_GCM_SHA256 = 160;

		// Token: 0x040011BC RID: 4540
		public const int TLS_DH_RSA_WITH_AES_256_GCM_SHA384 = 161;

		// Token: 0x040011BD RID: 4541
		public const int TLS_DHE_DSS_WITH_AES_128_GCM_SHA256 = 162;

		// Token: 0x040011BE RID: 4542
		public const int TLS_DHE_DSS_WITH_AES_256_GCM_SHA384 = 163;

		// Token: 0x040011BF RID: 4543
		public const int TLS_DH_DSS_WITH_AES_128_GCM_SHA256 = 164;

		// Token: 0x040011C0 RID: 4544
		public const int TLS_DH_DSS_WITH_AES_256_GCM_SHA384 = 165;

		// Token: 0x040011C1 RID: 4545
		public const int TLS_DH_anon_WITH_AES_128_GCM_SHA256 = 166;

		// Token: 0x040011C2 RID: 4546
		public const int TLS_DH_anon_WITH_AES_256_GCM_SHA384 = 167;

		// Token: 0x040011C3 RID: 4547
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CBC_SHA256 = 49187;

		// Token: 0x040011C4 RID: 4548
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CBC_SHA384 = 49188;

		// Token: 0x040011C5 RID: 4549
		public const int TLS_ECDH_ECDSA_WITH_AES_128_CBC_SHA256 = 49189;

		// Token: 0x040011C6 RID: 4550
		public const int TLS_ECDH_ECDSA_WITH_AES_256_CBC_SHA384 = 49190;

		// Token: 0x040011C7 RID: 4551
		public const int TLS_ECDHE_RSA_WITH_AES_128_CBC_SHA256 = 49191;

		// Token: 0x040011C8 RID: 4552
		public const int TLS_ECDHE_RSA_WITH_AES_256_CBC_SHA384 = 49192;

		// Token: 0x040011C9 RID: 4553
		public const int TLS_ECDH_RSA_WITH_AES_128_CBC_SHA256 = 49193;

		// Token: 0x040011CA RID: 4554
		public const int TLS_ECDH_RSA_WITH_AES_256_CBC_SHA384 = 49194;

		// Token: 0x040011CB RID: 4555
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_GCM_SHA256 = 49195;

		// Token: 0x040011CC RID: 4556
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_GCM_SHA384 = 49196;

		// Token: 0x040011CD RID: 4557
		public const int TLS_ECDH_ECDSA_WITH_AES_128_GCM_SHA256 = 49197;

		// Token: 0x040011CE RID: 4558
		public const int TLS_ECDH_ECDSA_WITH_AES_256_GCM_SHA384 = 49198;

		// Token: 0x040011CF RID: 4559
		public const int TLS_ECDHE_RSA_WITH_AES_128_GCM_SHA256 = 49199;

		// Token: 0x040011D0 RID: 4560
		public const int TLS_ECDHE_RSA_WITH_AES_256_GCM_SHA384 = 49200;

		// Token: 0x040011D1 RID: 4561
		public const int TLS_ECDH_RSA_WITH_AES_128_GCM_SHA256 = 49201;

		// Token: 0x040011D2 RID: 4562
		public const int TLS_ECDH_RSA_WITH_AES_256_GCM_SHA384 = 49202;

		// Token: 0x040011D3 RID: 4563
		public const int TLS_PSK_WITH_AES_128_GCM_SHA256 = 168;

		// Token: 0x040011D4 RID: 4564
		public const int TLS_PSK_WITH_AES_256_GCM_SHA384 = 169;

		// Token: 0x040011D5 RID: 4565
		public const int TLS_DHE_PSK_WITH_AES_128_GCM_SHA256 = 170;

		// Token: 0x040011D6 RID: 4566
		public const int TLS_DHE_PSK_WITH_AES_256_GCM_SHA384 = 171;

		// Token: 0x040011D7 RID: 4567
		public const int TLS_RSA_PSK_WITH_AES_128_GCM_SHA256 = 172;

		// Token: 0x040011D8 RID: 4568
		public const int TLS_RSA_PSK_WITH_AES_256_GCM_SHA384 = 173;

		// Token: 0x040011D9 RID: 4569
		public const int TLS_PSK_WITH_AES_128_CBC_SHA256 = 174;

		// Token: 0x040011DA RID: 4570
		public const int TLS_PSK_WITH_AES_256_CBC_SHA384 = 175;

		// Token: 0x040011DB RID: 4571
		public const int TLS_PSK_WITH_NULL_SHA256 = 176;

		// Token: 0x040011DC RID: 4572
		public const int TLS_PSK_WITH_NULL_SHA384 = 177;

		// Token: 0x040011DD RID: 4573
		public const int TLS_DHE_PSK_WITH_AES_128_CBC_SHA256 = 178;

		// Token: 0x040011DE RID: 4574
		public const int TLS_DHE_PSK_WITH_AES_256_CBC_SHA384 = 179;

		// Token: 0x040011DF RID: 4575
		public const int TLS_DHE_PSK_WITH_NULL_SHA256 = 180;

		// Token: 0x040011E0 RID: 4576
		public const int TLS_DHE_PSK_WITH_NULL_SHA384 = 181;

		// Token: 0x040011E1 RID: 4577
		public const int TLS_RSA_PSK_WITH_AES_128_CBC_SHA256 = 182;

		// Token: 0x040011E2 RID: 4578
		public const int TLS_RSA_PSK_WITH_AES_256_CBC_SHA384 = 183;

		// Token: 0x040011E3 RID: 4579
		public const int TLS_RSA_PSK_WITH_NULL_SHA256 = 184;

		// Token: 0x040011E4 RID: 4580
		public const int TLS_RSA_PSK_WITH_NULL_SHA384 = 185;

		// Token: 0x040011E5 RID: 4581
		public const int TLS_ECDHE_PSK_WITH_RC4_128_SHA = 49203;

		// Token: 0x040011E6 RID: 4582
		public const int TLS_ECDHE_PSK_WITH_3DES_EDE_CBC_SHA = 49204;

		// Token: 0x040011E7 RID: 4583
		public const int TLS_ECDHE_PSK_WITH_AES_128_CBC_SHA = 49205;

		// Token: 0x040011E8 RID: 4584
		public const int TLS_ECDHE_PSK_WITH_AES_256_CBC_SHA = 49206;

		// Token: 0x040011E9 RID: 4585
		public const int TLS_ECDHE_PSK_WITH_AES_128_CBC_SHA256 = 49207;

		// Token: 0x040011EA RID: 4586
		public const int TLS_ECDHE_PSK_WITH_AES_256_CBC_SHA384 = 49208;

		// Token: 0x040011EB RID: 4587
		public const int TLS_ECDHE_PSK_WITH_NULL_SHA = 49209;

		// Token: 0x040011EC RID: 4588
		public const int TLS_ECDHE_PSK_WITH_NULL_SHA256 = 49210;

		// Token: 0x040011ED RID: 4589
		public const int TLS_ECDHE_PSK_WITH_NULL_SHA384 = 49211;

		// Token: 0x040011EE RID: 4590
		public const int TLS_EMPTY_RENEGOTIATION_INFO_SCSV = 255;

		// Token: 0x040011EF RID: 4591
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_128_CBC_SHA256 = 49266;

		// Token: 0x040011F0 RID: 4592
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_256_CBC_SHA384 = 49267;

		// Token: 0x040011F1 RID: 4593
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_128_CBC_SHA256 = 49268;

		// Token: 0x040011F2 RID: 4594
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_256_CBC_SHA384 = 49269;

		// Token: 0x040011F3 RID: 4595
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 49270;

		// Token: 0x040011F4 RID: 4596
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_256_CBC_SHA384 = 49271;

		// Token: 0x040011F5 RID: 4597
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_128_CBC_SHA256 = 49272;

		// Token: 0x040011F6 RID: 4598
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_256_CBC_SHA384 = 49273;

		// Token: 0x040011F7 RID: 4599
		public const int TLS_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49274;

		// Token: 0x040011F8 RID: 4600
		public const int TLS_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49275;

		// Token: 0x040011F9 RID: 4601
		public const int TLS_DHE_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49276;

		// Token: 0x040011FA RID: 4602
		public const int TLS_DHE_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49277;

		// Token: 0x040011FB RID: 4603
		public const int TLS_DH_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49278;

		// Token: 0x040011FC RID: 4604
		public const int TLS_DH_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49279;

		// Token: 0x040011FD RID: 4605
		public const int TLS_DHE_DSS_WITH_CAMELLIA_128_GCM_SHA256 = 49280;

		// Token: 0x040011FE RID: 4606
		public const int TLS_DHE_DSS_WITH_CAMELLIA_256_GCM_SHA384 = 49281;

		// Token: 0x040011FF RID: 4607
		public const int TLS_DH_DSS_WITH_CAMELLIA_128_GCM_SHA256 = 49282;

		// Token: 0x04001200 RID: 4608
		public const int TLS_DH_DSS_WITH_CAMELLIA_256_GCM_SHA384 = 49283;

		// Token: 0x04001201 RID: 4609
		public const int TLS_DH_anon_WITH_CAMELLIA_128_GCM_SHA256 = 49284;

		// Token: 0x04001202 RID: 4610
		public const int TLS_DH_anon_WITH_CAMELLIA_256_GCM_SHA384 = 49285;

		// Token: 0x04001203 RID: 4611
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_128_GCM_SHA256 = 49286;

		// Token: 0x04001204 RID: 4612
		public const int TLS_ECDHE_ECDSA_WITH_CAMELLIA_256_GCM_SHA384 = 49287;

		// Token: 0x04001205 RID: 4613
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_128_GCM_SHA256 = 49288;

		// Token: 0x04001206 RID: 4614
		public const int TLS_ECDH_ECDSA_WITH_CAMELLIA_256_GCM_SHA384 = 49289;

		// Token: 0x04001207 RID: 4615
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49290;

		// Token: 0x04001208 RID: 4616
		public const int TLS_ECDHE_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49291;

		// Token: 0x04001209 RID: 4617
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_128_GCM_SHA256 = 49292;

		// Token: 0x0400120A RID: 4618
		public const int TLS_ECDH_RSA_WITH_CAMELLIA_256_GCM_SHA384 = 49293;

		// Token: 0x0400120B RID: 4619
		public const int TLS_PSK_WITH_CAMELLIA_128_GCM_SHA256 = 49294;

		// Token: 0x0400120C RID: 4620
		public const int TLS_PSK_WITH_CAMELLIA_256_GCM_SHA384 = 49295;

		// Token: 0x0400120D RID: 4621
		public const int TLS_DHE_PSK_WITH_CAMELLIA_128_GCM_SHA256 = 49296;

		// Token: 0x0400120E RID: 4622
		public const int TLS_DHE_PSK_WITH_CAMELLIA_256_GCM_SHA384 = 49297;

		// Token: 0x0400120F RID: 4623
		public const int TLS_RSA_PSK_WITH_CAMELLIA_128_GCM_SHA256 = 49298;

		// Token: 0x04001210 RID: 4624
		public const int TLS_RSA_PSK_WITH_CAMELLIA_256_GCM_SHA384 = 49299;

		// Token: 0x04001211 RID: 4625
		public const int TLS_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49300;

		// Token: 0x04001212 RID: 4626
		public const int TLS_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49301;

		// Token: 0x04001213 RID: 4627
		public const int TLS_DHE_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49302;

		// Token: 0x04001214 RID: 4628
		public const int TLS_DHE_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49303;

		// Token: 0x04001215 RID: 4629
		public const int TLS_RSA_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49304;

		// Token: 0x04001216 RID: 4630
		public const int TLS_RSA_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49305;

		// Token: 0x04001217 RID: 4631
		public const int TLS_ECDHE_PSK_WITH_CAMELLIA_128_CBC_SHA256 = 49306;

		// Token: 0x04001218 RID: 4632
		public const int TLS_ECDHE_PSK_WITH_CAMELLIA_256_CBC_SHA384 = 49307;

		// Token: 0x04001219 RID: 4633
		public const int TLS_RSA_WITH_AES_128_CCM = 49308;

		// Token: 0x0400121A RID: 4634
		public const int TLS_RSA_WITH_AES_256_CCM = 49309;

		// Token: 0x0400121B RID: 4635
		public const int TLS_DHE_RSA_WITH_AES_128_CCM = 49310;

		// Token: 0x0400121C RID: 4636
		public const int TLS_DHE_RSA_WITH_AES_256_CCM = 49311;

		// Token: 0x0400121D RID: 4637
		public const int TLS_RSA_WITH_AES_128_CCM_8 = 49312;

		// Token: 0x0400121E RID: 4638
		public const int TLS_RSA_WITH_AES_256_CCM_8 = 49313;

		// Token: 0x0400121F RID: 4639
		public const int TLS_DHE_RSA_WITH_AES_128_CCM_8 = 49314;

		// Token: 0x04001220 RID: 4640
		public const int TLS_DHE_RSA_WITH_AES_256_CCM_8 = 49315;

		// Token: 0x04001221 RID: 4641
		public const int TLS_PSK_WITH_AES_128_CCM = 49316;

		// Token: 0x04001222 RID: 4642
		public const int TLS_PSK_WITH_AES_256_CCM = 49317;

		// Token: 0x04001223 RID: 4643
		public const int TLS_DHE_PSK_WITH_AES_128_CCM = 49318;

		// Token: 0x04001224 RID: 4644
		public const int TLS_DHE_PSK_WITH_AES_256_CCM = 49319;

		// Token: 0x04001225 RID: 4645
		public const int TLS_PSK_WITH_AES_128_CCM_8 = 49320;

		// Token: 0x04001226 RID: 4646
		public const int TLS_PSK_WITH_AES_256_CCM_8 = 49321;

		// Token: 0x04001227 RID: 4647
		public const int TLS_PSK_DHE_WITH_AES_128_CCM_8 = 49322;

		// Token: 0x04001228 RID: 4648
		public const int TLS_PSK_DHE_WITH_AES_256_CCM_8 = 49323;

		// Token: 0x04001229 RID: 4649
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CCM = 49324;

		// Token: 0x0400122A RID: 4650
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CCM = 49325;

		// Token: 0x0400122B RID: 4651
		public const int TLS_ECDHE_ECDSA_WITH_AES_128_CCM_8 = 49326;

		// Token: 0x0400122C RID: 4652
		public const int TLS_ECDHE_ECDSA_WITH_AES_256_CCM_8 = 49327;

		// Token: 0x0400122D RID: 4653
		public const int TLS_ECDHE_RSA_WITH_CHACHA20_POLY1305_SHA256 = 52243;

		// Token: 0x0400122E RID: 4654
		public const int TLS_ECDHE_ECDSA_WITH_CHACHA20_POLY1305_SHA256 = 52244;

		// Token: 0x0400122F RID: 4655
		public const int TLS_DHE_RSA_WITH_CHACHA20_POLY1305_SHA256 = 52245;

		// Token: 0x04001230 RID: 4656
		public const int TLS_RSA_WITH_ESTREAM_SALSA20_SHA1 = 58384;

		// Token: 0x04001231 RID: 4657
		public const int TLS_RSA_WITH_SALSA20_SHA1 = 58385;

		// Token: 0x04001232 RID: 4658
		public const int TLS_ECDHE_RSA_WITH_ESTREAM_SALSA20_SHA1 = 58386;

		// Token: 0x04001233 RID: 4659
		public const int TLS_ECDHE_RSA_WITH_SALSA20_SHA1 = 58387;

		// Token: 0x04001234 RID: 4660
		public const int TLS_ECDHE_ECDSA_WITH_ESTREAM_SALSA20_SHA1 = 58388;

		// Token: 0x04001235 RID: 4661
		public const int TLS_ECDHE_ECDSA_WITH_SALSA20_SHA1 = 58389;

		// Token: 0x04001236 RID: 4662
		public const int TLS_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58390;

		// Token: 0x04001237 RID: 4663
		public const int TLS_PSK_WITH_SALSA20_SHA1 = 58391;

		// Token: 0x04001238 RID: 4664
		public const int TLS_ECDHE_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58392;

		// Token: 0x04001239 RID: 4665
		public const int TLS_ECDHE_PSK_WITH_SALSA20_SHA1 = 58393;

		// Token: 0x0400123A RID: 4666
		public const int TLS_RSA_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58394;

		// Token: 0x0400123B RID: 4667
		public const int TLS_RSA_PSK_WITH_SALSA20_SHA1 = 58395;

		// Token: 0x0400123C RID: 4668
		public const int TLS_DHE_PSK_WITH_ESTREAM_SALSA20_SHA1 = 58396;

		// Token: 0x0400123D RID: 4669
		public const int TLS_DHE_PSK_WITH_SALSA20_SHA1 = 58397;

		// Token: 0x0400123E RID: 4670
		public const int TLS_DHE_RSA_WITH_ESTREAM_SALSA20_SHA1 = 58398;

		// Token: 0x0400123F RID: 4671
		public const int TLS_DHE_RSA_WITH_SALSA20_SHA1 = 58399;

		// Token: 0x04001240 RID: 4672
		public const int TLS_FALLBACK_SCSV = 22016;
	}
}
