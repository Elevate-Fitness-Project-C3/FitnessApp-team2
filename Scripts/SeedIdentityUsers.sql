/*
	FitnessApp Identity demo data
	Run this script in SSMS against the IdentityService database.
	Default local database: gym-idntity

	The demo users intentionally have no PasswordHash. Assign passwords through
	IdentityService registration or PasswordHasher before testing login.
*/

SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRY
	BEGIN TRANSACTION;

	IF OBJECT_ID(N'dbo.AspNetUsers', N'U') IS NULL
		THROW 51000, 'AspNetUsers does not exist. Select the gym-idntity database and apply IdentityService migrations first.', 1;
	IF OBJECT_ID(N'dbo.AspNetRoles', N'U') IS NULL
		THROW 51001, 'AspNetRoles does not exist. Select the gym-idntity database and apply IdentityService migrations first.', 1;
	IF OBJECT_ID(N'dbo.AspNetUserRoles', N'U') IS NULL
		THROW 51002, 'AspNetUserRoles does not exist. Select the gym-idntity database and apply IdentityService migrations first.', 1;

	IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'USER')
	BEGIN
		INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
		VALUES (N'seed-role-user', N'User', N'USER', CONVERT(nvarchar(36), NEWID()));
	END;

	IF NOT EXISTS (SELECT 1 FROM dbo.AspNetRoles WHERE NormalizedName = N'ADMIN')
	BEGIN
		INSERT INTO dbo.AspNetRoles (Id, Name, NormalizedName, ConcurrencyStamp)
		VALUES (N'seed-role-admin', N'Admin', N'ADMIN', CONVERT(nvarchar(36), NEWID()));
	END;

	DECLARE @UserRoleId nvarchar(450) = (SELECT Id FROM dbo.AspNetRoles WHERE NormalizedName = N'USER');
	DECLARE @AdminRoleId nvarchar(450) = (SELECT Id FROM dbo.AspNetRoles WHERE NormalizedName = N'ADMIN');

	IF EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE Id = N'11111111-1111-1111-1111-111111111111')
	BEGIN
		UPDATE dbo.AspNetUsers
		SET FullName = N'Demo Member', IsEnabled = 1, CreatedAtUtc = '2026-01-01T00:00:00',
			UserName = N'demo.member@fitnessapp.local', NormalizedUserName = N'DEMO.MEMBER@FITNESSAPP.LOCAL',
			Email = N'demo.member@fitnessapp.local', NormalizedEmail = N'DEMO.MEMBER@FITNESSAPP.LOCAL',
			EmailConfirmed = 1, PhoneNumberConfirmed = 0, TwoFactorEnabled = 0,
			LockoutEnabled = 0, AccessFailedCount = 0
		WHERE Id = N'11111111-1111-1111-1111-111111111111';
	END
	ELSE
	BEGIN
		INSERT INTO dbo.AspNetUsers
		(Id, FullName, IsEnabled, CreatedAtUtc, UserName, NormalizedUserName, Email, NormalizedEmail,
		 EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed,
		 TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
		VALUES
		(N'11111111-1111-1111-1111-111111111111', N'Demo Member', 1, '2026-01-01T00:00:00',
		 N'demo.member@fitnessapp.local', N'DEMO.MEMBER@FITNESSAPP.LOCAL',
		 N'demo.member@fitnessapp.local', N'DEMO.MEMBER@FITNESSAPP.LOCAL', 1, NULL,
		 N'seed-security-stamp-member', N'seed-concurrency-member', NULL, 0, 0, NULL, 0, 0);
	END;

	IF EXISTS (SELECT 1 FROM dbo.AspNetUsers WHERE Id = N'22222222-2222-2222-2222-222222222222')
	BEGIN
		UPDATE dbo.AspNetUsers
		SET FullName = N'Demo Administrator', IsEnabled = 1, CreatedAtUtc = '2026-01-01T00:00:00',
			UserName = N'demo.admin@fitnessapp.local', NormalizedUserName = N'DEMO.ADMIN@FITNESSAPP.LOCAL',
			Email = N'demo.admin@fitnessapp.local', NormalizedEmail = N'DEMO.ADMIN@FITNESSAPP.LOCAL',
			EmailConfirmed = 1, PhoneNumberConfirmed = 0, TwoFactorEnabled = 0,
			LockoutEnabled = 0, AccessFailedCount = 0
		WHERE Id = N'22222222-2222-2222-2222-222222222222';
	END
	ELSE
	BEGIN
		INSERT INTO dbo.AspNetUsers
		(Id, FullName, IsEnabled, CreatedAtUtc, UserName, NormalizedUserName, Email, NormalizedEmail,
		 EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed,
		 TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount)
		VALUES
		(N'22222222-2222-2222-2222-222222222222', N'Demo Administrator', 1, '2026-01-01T00:00:00',
		 N'demo.admin@fitnessapp.local', N'DEMO.ADMIN@FITNESSAPP.LOCAL',
		 N'demo.admin@fitnessapp.local', N'DEMO.ADMIN@FITNESSAPP.LOCAL', 1, NULL,
		 N'seed-security-stamp-admin', N'seed-concurrency-admin', NULL, 0, 0, NULL, 0, 0);
	END;

	IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles WHERE UserId = N'11111111-1111-1111-1111-111111111111' AND RoleId = @UserRoleId)
		INSERT INTO dbo.AspNetUserRoles (UserId, RoleId) VALUES (N'11111111-1111-1111-1111-111111111111', @UserRoleId);
	IF NOT EXISTS (SELECT 1 FROM dbo.AspNetUserRoles WHERE UserId = N'22222222-2222-2222-2222-222222222222' AND RoleId = @AdminRoleId)
		INSERT INTO dbo.AspNetUserRoles (UserId, RoleId) VALUES (N'22222222-2222-2222-2222-222222222222', @AdminRoleId);

	COMMIT TRANSACTION;
	PRINT 'Identity demo data seeded successfully.';
END TRY
BEGIN CATCH
	IF XACT_STATE() <> 0
		ROLLBACK TRANSACTION;
	THROW;
END CATCH;
