using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingService.Migrations
{
    /// <inheritdoc />
    public partial class ConsolidateExercisesTableOwnership : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF OBJECT_ID(N'[Exercises]', N'U') IS NULL
BEGIN
    CREATE TABLE [Exercises] (
        [Id] uniqueidentifier NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [Instructions] nvarchar(2000) NOT NULL,
        [TargetMuscleGroup] nvarchar(max) NOT NULL,
        [TrackingType] nvarchar(max) NOT NULL,
        [IsActive] bit NOT NULL DEFAULT CAST(1 AS bit),
        [CreatedAtUtc] datetime2 NOT NULL,
        [UpdatedAtUtc] datetime2 NULL,
        CONSTRAINT [PK_Exercises] PRIMARY KEY ([Id])
    );
    CREATE INDEX [IX_Exercises_IsActive] ON [Exercises] ([IsActive]);
    CREATE UNIQUE INDEX [IX_Exercises_Name] ON [Exercises] ([Name]);
END");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {

        }
    }
}
