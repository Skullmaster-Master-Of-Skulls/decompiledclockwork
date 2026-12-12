using System;

namespace Microsoft.SqlServer.Server
{
	/// <summary>The <see cref="T:Microsoft.SqlServer.Server.TriggerAction" /> enumeration is used by the <see cref="T:Microsoft.SqlServer.Server.SqlTriggerContext" /> class to indicate what action fired the trigger.</summary>
	// Token: 0x02000075 RID: 117
	public enum TriggerAction
	{
		/// <summary>An invalid trigger action, one that is not exposed to the user, occurred.</summary>
		// Token: 0x04000205 RID: 517
		Invalid,
		/// <summary>An INSERT Transact-SQL statement was executed.</summary>
		// Token: 0x04000206 RID: 518
		Insert,
		/// <summary>An UPDATE Transact-SQL statement was executed.</summary>
		// Token: 0x04000207 RID: 519
		Update,
		/// <summary>A DELETE Transact-SQL statement was executed.</summary>
		// Token: 0x04000208 RID: 520
		Delete,
		/// <summary>A CREATE TABLE Transact-SQL statement was executed.</summary>
		// Token: 0x04000209 RID: 521
		CreateTable = 21,
		/// <summary>An ALTER TABLE Transact-SQL statement was executed.</summary>
		// Token: 0x0400020A RID: 522
		AlterTable,
		/// <summary>A DROP TABLE Transact-SQL statement was executed.</summary>
		// Token: 0x0400020B RID: 523
		DropTable,
		/// <summary>A CREATE INDEX Transact-SQL statement was executed.</summary>
		// Token: 0x0400020C RID: 524
		CreateIndex,
		/// <summary>An ALTER INDEX Transact-SQL statement was executed.</summary>
		// Token: 0x0400020D RID: 525
		AlterIndex,
		/// <summary>A DROP INDEX Transact-SQL statement was executed.</summary>
		// Token: 0x0400020E RID: 526
		DropIndex,
		/// <summary>A CREATE SYNONYM Transact-SQL statement was executed.</summary>
		// Token: 0x0400020F RID: 527
		CreateSynonym = 34,
		/// <summary>A DROP SYNONYM Transact-SQL statement was executed.</summary>
		// Token: 0x04000210 RID: 528
		DropSynonym = 36,
		/// <summary>Not available.</summary>
		// Token: 0x04000211 RID: 529
		CreateSecurityExpression = 31,
		/// <summary>Not available.</summary>
		// Token: 0x04000212 RID: 530
		DropSecurityExpression = 33,
		/// <summary>A CREATE VIEW Transact-SQL statement was executed.</summary>
		// Token: 0x04000213 RID: 531
		CreateView = 41,
		/// <summary>An ALTER VIEW Transact-SQL statement was executed.</summary>
		// Token: 0x04000214 RID: 532
		AlterView,
		/// <summary>A DROP VIEW Transact-SQL statement was executed.</summary>
		// Token: 0x04000215 RID: 533
		DropView,
		/// <summary>A CREATE PROCEDURE Transact-SQL statement was executed.</summary>
		// Token: 0x04000216 RID: 534
		CreateProcedure = 51,
		/// <summary>An ALTER PROCEDURE Transact-SQL statement was executed.</summary>
		// Token: 0x04000217 RID: 535
		AlterProcedure,
		/// <summary>A DROP PROCEDURE Transact-SQL statement was executed.</summary>
		// Token: 0x04000218 RID: 536
		DropProcedure,
		/// <summary>A CREATE FUNCTION Transact-SQL statement was executed.</summary>
		// Token: 0x04000219 RID: 537
		CreateFunction = 61,
		/// <summary>An ALTER FUNCTION Transact-SQL statement was executed.</summary>
		// Token: 0x0400021A RID: 538
		AlterFunction,
		/// <summary>A DROP FUNCTION Transact-SQL statement was executed.</summary>
		// Token: 0x0400021B RID: 539
		DropFunction,
		/// <summary>A CREATE TRIGGER Transact-SQL statement was executed.</summary>
		// Token: 0x0400021C RID: 540
		CreateTrigger = 71,
		/// <summary>An ALTER TRIGGER Transact-SQL statement was executed.</summary>
		// Token: 0x0400021D RID: 541
		AlterTrigger,
		/// <summary>A DROP TRIGGER Transact-SQL statement was executed.</summary>
		// Token: 0x0400021E RID: 542
		DropTrigger,
		/// <summary>A CREATE EVENT NOTIFICATION Transact-SQL statement was executed.</summary>
		// Token: 0x0400021F RID: 543
		CreateEventNotification,
		/// <summary>A DROP EVENT NOTIFICATION Transact-SQL statement was executed.</summary>
		// Token: 0x04000220 RID: 544
		DropEventNotification = 76,
		/// <summary>A CREATE TYPE Transact-SQL statement was executed.</summary>
		// Token: 0x04000221 RID: 545
		CreateType = 91,
		/// <summary>A DROP TYPE Transact-SQL statement was executed.</summary>
		// Token: 0x04000222 RID: 546
		DropType = 93,
		/// <summary>A CREATE ASSEMBLY Transact-SQL statement was executed.</summary>
		// Token: 0x04000223 RID: 547
		CreateAssembly = 101,
		/// <summary>An ALTER ASSEMBLY Transact-SQL statement was executed.</summary>
		// Token: 0x04000224 RID: 548
		AlterAssembly,
		/// <summary>A DROP ASSEMBLY Transact-SQL statement was executed.</summary>
		// Token: 0x04000225 RID: 549
		DropAssembly,
		/// <summary>A CREATE USER Transact-SQL statement was executed.</summary>
		// Token: 0x04000226 RID: 550
		CreateUser = 131,
		/// <summary>An ALTER USER Transact-SQL statement was executed.</summary>
		// Token: 0x04000227 RID: 551
		AlterUser,
		/// <summary>A DROP USER Transact-SQL statement was executed.</summary>
		// Token: 0x04000228 RID: 552
		DropUser,
		/// <summary>A CREATE ROLE Transact-SQL statement was executed.</summary>
		// Token: 0x04000229 RID: 553
		CreateRole,
		/// <summary>An ALTER ROLE Transact-SQL statement was executed.</summary>
		// Token: 0x0400022A RID: 554
		AlterRole,
		/// <summary>A DROP ROLE Transact-SQL statement was executed.</summary>
		// Token: 0x0400022B RID: 555
		DropRole,
		/// <summary>A CREATE APPLICATION ROLE Transact-SQL statement was executed.</summary>
		// Token: 0x0400022C RID: 556
		CreateAppRole,
		/// <summary>An ALTER APPLICATION ROLE Transact-SQL statement was executed.</summary>
		// Token: 0x0400022D RID: 557
		AlterAppRole,
		/// <summary>A DROP APPLICATION ROLE Transact-SQL statement was executed.</summary>
		// Token: 0x0400022E RID: 558
		DropAppRole,
		/// <summary>A CREATE SCHEMA Transact-SQL statement was executed.</summary>
		// Token: 0x0400022F RID: 559
		CreateSchema = 141,
		/// <summary>An ALTER SCHEMA Transact-SQL statement was executed.</summary>
		// Token: 0x04000230 RID: 560
		AlterSchema,
		/// <summary>A DROP SCHEMA Transact-SQL statement was executed.</summary>
		// Token: 0x04000231 RID: 561
		DropSchema,
		/// <summary>A CREATE LOGIN Transact-SQL statement was executed.</summary>
		// Token: 0x04000232 RID: 562
		CreateLogin,
		/// <summary>An ALTER LOGIN Transact-SQL statement was executed.</summary>
		// Token: 0x04000233 RID: 563
		AlterLogin,
		/// <summary>A DROP LOGIN Transact-SQL statement was executed.</summary>
		// Token: 0x04000234 RID: 564
		DropLogin,
		/// <summary>A CREATE MESSAGE TYPE Transact-SQL statement was executed.</summary>
		// Token: 0x04000235 RID: 565
		CreateMsgType = 151,
		/// <summary>A DROP MESSAGE TYPE Transact-SQL statement was executed.</summary>
		// Token: 0x04000236 RID: 566
		DropMsgType = 153,
		/// <summary>A CREATE CONTRACT Transact-SQL statement was executed.</summary>
		// Token: 0x04000237 RID: 567
		CreateContract,
		/// <summary>A DROP CONTRACT Transact-SQL statement was executed.</summary>
		// Token: 0x04000238 RID: 568
		DropContract = 156,
		/// <summary>A CREATE QUEUE Transact-SQL statement was executed.</summary>
		// Token: 0x04000239 RID: 569
		CreateQueue,
		/// <summary>An ALTER QUEUE Transact-SQL statement was executed.</summary>
		// Token: 0x0400023A RID: 570
		AlterQueue,
		/// <summary>A DROP QUEUE Transact-SQL statement was executed.</summary>
		// Token: 0x0400023B RID: 571
		DropQueue,
		/// <summary>A CREATE SERVICE Transact-SQL statement was executed.</summary>
		// Token: 0x0400023C RID: 572
		CreateService = 161,
		/// <summary>An ALTER SERVICE Transact-SQL statement was executed.</summary>
		// Token: 0x0400023D RID: 573
		AlterService,
		/// <summary>A DROP SERVICE Transact-SQL statement was executed.</summary>
		// Token: 0x0400023E RID: 574
		DropService,
		/// <summary>A CREATE ROUTE Transact-SQL statement was executed.</summary>
		// Token: 0x0400023F RID: 575
		CreateRoute,
		/// <summary>An ALTER ROUTE Transact-SQL statement was executed.</summary>
		// Token: 0x04000240 RID: 576
		AlterRoute,
		/// <summary>A DROP ROUTE Transact-SQL statement was executed.</summary>
		// Token: 0x04000241 RID: 577
		DropRoute,
		/// <summary>A GRANT Transact-SQL statement was executed.</summary>
		// Token: 0x04000242 RID: 578
		GrantStatement,
		/// <summary>A DENY Transact-SQL statement was executed.</summary>
		// Token: 0x04000243 RID: 579
		DenyStatement,
		/// <summary>A REVOKE Transact-SQL statement was executed.</summary>
		// Token: 0x04000244 RID: 580
		RevokeStatement,
		/// <summary>A GRANT OBJECT Transact-SQL statement was executed.</summary>
		// Token: 0x04000245 RID: 581
		GrantObject,
		/// <summary>A DENY Object Permissions Transact-SQL statement was executed.</summary>
		// Token: 0x04000246 RID: 582
		DenyObject,
		/// <summary>A REVOKE OBJECT Transact-SQL statement was executed.</summary>
		// Token: 0x04000247 RID: 583
		RevokeObject,
		/// <summary>A CREATE_REMOTE_SERVICE_BINDING event type was specified when an event notification was created on the database or server instance.</summary>
		// Token: 0x04000248 RID: 584
		CreateBinding = 174,
		/// <summary>An ALTER_REMOTE_SERVICE_BINDING event type was specified when an event notification was created on the database or server instance.</summary>
		// Token: 0x04000249 RID: 585
		AlterBinding,
		/// <summary>A DROP_REMOTE_SERVICE_BINDING event type was specified when an event notification was created on the database or server instance.</summary>
		// Token: 0x0400024A RID: 586
		DropBinding,
		/// <summary>A CREATE PARTITION FUNCTION Transact-SQL statement was executed.</summary>
		// Token: 0x0400024B RID: 587
		CreatePartitionFunction = 191,
		/// <summary>An ALTER PARTITION FUNCTION Transact-SQL statement was executed.</summary>
		// Token: 0x0400024C RID: 588
		AlterPartitionFunction,
		/// <summary>A DROP PARTITION FUNCTION Transact-SQL statement was executed.</summary>
		// Token: 0x0400024D RID: 589
		DropPartitionFunction,
		/// <summary>A CREATE PARTITION SCHEME Transact-SQL statement was executed.</summary>
		// Token: 0x0400024E RID: 590
		CreatePartitionScheme,
		/// <summary>An ALTER PARTITION SCHEME Transact-SQL statement was executed.</summary>
		// Token: 0x0400024F RID: 591
		AlterPartitionScheme,
		/// <summary>A DROP PARTITION SCHEME Transact-SQL statement was executed.</summary>
		// Token: 0x04000250 RID: 592
		DropPartitionScheme
	}
}
