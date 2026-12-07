using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Data.Migrations;

/// <inheritdoc />
public partial class _20261206220224_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Certifications",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Institute = table.Column<string>(type: "text", nullable: false),
                Level = table.Column<string>(type: "text", nullable: true),
                IssueDate = table.Column<DateOnly>(type: "date", nullable: true),
                ExpirationDate = table.Column<DateOnly>(type: "date", nullable: true),
                CredentialId = table.Column<string>(type: "text", nullable: true),
                CredentialUrl = table.Column<string>(type: "text", nullable: true),
                ImageUrl = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Certifications", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Contacts",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Type = table.Column<int>(type: "integer", nullable: false),
                Value = table.Column<string>(type: "text", nullable: false),
                Url = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Contacts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CustomSections",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Slug = table.Column<string>(type: "text", nullable: false),
                IconUrl = table.Column<string>(type: "text", nullable: true),
                CoverImageUrl = table.Column<string>(type: "text", nullable: true),
                Images = table.Column<List<string>>(type: "text[]", nullable: false),
                ExternalUrl = table.Column<string>(type: "text", nullable: true),
                ShowInDock = table.Column<bool>(type: "boolean", nullable: false),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomSections", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Educations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                StartDate = table.Column<int>(type: "integer", nullable: false),
                EndDate = table.Column<int>(type: "integer", nullable: true),
                Grade = table.Column<string>(type: "text", nullable: true),
                InstituteLogoUrl = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Educations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Languages",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Name = table.Column<string>(type: "text", nullable: false),
                Level = table.Column<int>(type: "integer", nullable: false),
                Certificate = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Languages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Profiles",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                FirstName = table.Column<string>(type: "text", nullable: false),
                LastName = table.Column<string>(type: "text", nullable: false),
                IsAvailable = table.Column<bool>(type: "boolean", nullable: false),
                PhotoUrl = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Profiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Projects",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                GitHubUrl = table.Column<string>(type: "text", nullable: true),
                DemoUrl = table.Column<string>(type: "text", nullable: true),
                WebsiteUrl = table.Column<string>(type: "text", nullable: true),
                CoverImageUrl = table.Column<string>(type: "text", nullable: true),
                Images = table.Column<List<string>>(type: "text[]", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: true),
                EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                Type = table.Column<int>(type: "integer", nullable: false),
                IsFeatured = table.Column<bool>(type: "boolean", nullable: false),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Projects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Researches",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Authors = table.Column<List<string>>(type: "text[]", nullable: false),
                Publisher = table.Column<string>(type: "text", nullable: true),
                ConferenceName = table.Column<string>(type: "text", nullable: true),
                DOI = table.Column<string>(type: "text", nullable: true),
                PublicationUrl = table.Column<string>(type: "text", nullable: true),
                GitHubUrl = table.Column<string>(type: "text", nullable: true),
                PublicationDate = table.Column<DateOnly>(type: "date", nullable: true),
                Status = table.Column<int>(type: "integer", nullable: false),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Researches", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Skills",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ParentId = table.Column<int>(type: "integer", nullable: true),
                Level = table.Column<int>(type: "integer", nullable: true),
                IconUrl = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Skills", x => x.Id);
                table.ForeignKey(
                    name: "FK_Skills_Skills_ParentId",
                    column: x => x.ParentId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SupportedLanguages",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                Code = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                NativeName = table.Column<string>(type: "text", nullable: false),
                IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                IsRtl = table.Column<bool>(type: "boolean", nullable: false),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupportedLanguages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                UserName = table.Column<string>(type: "text", nullable: false),
                HashedPassword = table.Column<string>(type: "text", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "WorkExperiences",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CompanyName = table.Column<string>(type: "text", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: true),
                CompanyLogoUrl = table.Column<string>(type: "text", nullable: true),
                CompanyWebsite = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkExperiences", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "CustomSectionItems",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CustomSectionId = table.Column<int>(type: "integer", nullable: false),
                ImageUrl = table.Column<string>(type: "text", nullable: true),
                Link = table.Column<string>(type: "text", nullable: true),
                DisplayOrder = table.Column<int>(type: "integer", nullable: false),
                IsVisible = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomSectionItems", x => x.Id);
                table.ForeignKey(
                    name: "FK_CustomSectionItems_CustomSections_CustomSectionId",
                    column: x => x.CustomSectionId,
                    principalTable: "CustomSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProjectArchitectureSkills",
            columns: table => new
            {
                ProjectId = table.Column<int>(type: "integer", nullable: false),
                SkillId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectArchitectureSkills", x => new { x.ProjectId, x.SkillId });
                table.ForeignKey(
                    name: "FK_ProjectArchitectureSkills_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProjectArchitectureSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ProjectTechnologySkills",
            columns: table => new
            {
                ProjectId = table.Column<int>(type: "integer", nullable: false),
                SkillId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectTechnologySkills", x => new { x.ProjectId, x.SkillId });
                table.ForeignKey(
                    name: "FK_ProjectTechnologySkills_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProjectTechnologySkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CertificationTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CertificationId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CertificationTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_CertificationTranslations_Certifications_CertificationId",
                    column: x => x.CertificationId,
                    principalTable: "Certifications",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CertificationTranslations_SupportedLanguages_SupportedLangu~",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "CustomSectionTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CustomSectionId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                ShortDescription = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomSectionTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_CustomSectionTranslations_CustomSections_CustomSectionId",
                    column: x => x.CustomSectionId,
                    principalTable: "CustomSections",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CustomSectionTranslations_SupportedLanguages_SupportedLangu~",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "EducationTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                EducationId = table.Column<int>(type: "integer", nullable: false),
                InstituteName = table.Column<string>(type: "text", nullable: false),
                DegreeName = table.Column<string>(type: "text", nullable: false),
                FieldOfStudy = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_EducationTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_EducationTranslations_Educations_EducationId",
                    column: x => x.EducationId,
                    principalTable: "Educations",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_EducationTranslations_SupportedLanguages_SupportedLanguageId",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProfileTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ProfileId = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                AboutMe = table.Column<string>(type: "text", nullable: false),
                Location = table.Column<string>(type: "text", nullable: false),
                Hobbies = table.Column<List<string>>(type: "text[]", nullable: false),
                ResumeUrl = table.Column<string>(type: "text", nullable: true),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProfileTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProfileTranslations_Profiles_ProfileId",
                    column: x => x.ProfileId,
                    principalTable: "Profiles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProfileTranslations_SupportedLanguages_SupportedLanguageId",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ProjectTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ProjectId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                ShortDescription = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Overview = table.Column<string>(type: "text", nullable: false),
                MyResponsibilities = table.Column<string>(type: "text", nullable: true),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProjectTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProjectTranslations_Projects_ProjectId",
                    column: x => x.ProjectId,
                    principalTable: "Projects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ProjectTranslations_SupportedLanguages_SupportedLanguageId",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ResearchTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                ResearchId = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Abstract = table.Column<string>(type: "text", nullable: false),
                Keywords = table.Column<List<string>>(type: "text[]", nullable: false),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ResearchTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_ResearchTranslations_Researches_ResearchId",
                    column: x => x.ResearchId,
                    principalTable: "Researches",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ResearchTranslations_SupportedLanguages_SupportedLanguageId",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SkillTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                SkillId = table.Column<int>(type: "integer", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SkillTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_SkillTranslations_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_SkillTranslations_SupportedLanguages_SupportedLanguageId",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "WorkExperienceSkills",
            columns: table => new
            {
                SkillId = table.Column<int>(type: "integer", nullable: false),
                WorkExperienceId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkExperienceSkills", x => new { x.SkillId, x.WorkExperienceId });
                table.ForeignKey(
                    name: "FK_WorkExperienceSkills_Skills_SkillId",
                    column: x => x.SkillId,
                    principalTable: "Skills",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_WorkExperienceSkills_WorkExperiences_WorkExperienceId",
                    column: x => x.WorkExperienceId,
                    principalTable: "WorkExperiences",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "WorkExperienceTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                WorkExperienceId = table.Column<int>(type: "integer", nullable: false),
                JobTitle = table.Column<string>(type: "text", nullable: false),
                Location = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Responsibilities = table.Column<List<string>>(type: "text[]", nullable: false),
                Achievements = table.Column<List<string>>(type: "text[]", nullable: false),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkExperienceTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_WorkExperienceTranslations_SupportedLanguages_SupportedLang~",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_WorkExperienceTranslations_WorkExperiences_WorkExperienceId",
                    column: x => x.WorkExperienceId,
                    principalTable: "WorkExperiences",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "CustomSectionItemTranslations",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CustomSectionItemId = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                SupportedLanguageId = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_CustomSectionItemTranslations", x => x.Id);
                table.ForeignKey(
                    name: "FK_CustomSectionItemTranslations_CustomSectionItems_CustomSect~",
                    column: x => x.CustomSectionItemId,
                    principalTable: "CustomSectionItems",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_CustomSectionItemTranslations_SupportedLanguages_SupportedL~",
                    column: x => x.SupportedLanguageId,
                    principalTable: "SupportedLanguages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_CertificationTranslations_CertificationId_SupportedLanguage~",
            table: "CertificationTranslations",
            columns: new[] { "CertificationId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CertificationTranslations_SupportedLanguageId",
            table: "CertificationTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomSectionItems_CustomSectionId",
            table: "CustomSectionItems",
            column: "CustomSectionId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomSectionItemTranslations_CustomSectionItemId_Supported~",
            table: "CustomSectionItemTranslations",
            columns: new[] { "CustomSectionItemId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomSectionItemTranslations_SupportedLanguageId",
            table: "CustomSectionItemTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_CustomSections_Slug",
            table: "CustomSections",
            column: "Slug",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomSectionTranslations_CustomSectionId_SupportedLanguage~",
            table: "CustomSectionTranslations",
            columns: new[] { "CustomSectionId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_CustomSectionTranslations_SupportedLanguageId",
            table: "CustomSectionTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_EducationTranslations_EducationId_SupportedLanguageId",
            table: "EducationTranslations",
            columns: new[] { "EducationId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_EducationTranslations_SupportedLanguageId",
            table: "EducationTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_ProfileTranslations_ProfileId_SupportedLanguageId",
            table: "ProfileTranslations",
            columns: new[] { "ProfileId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProfileTranslations_SupportedLanguageId",
            table: "ProfileTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectArchitectureSkills_SkillId",
            table: "ProjectArchitectureSkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectTechnologySkills_SkillId",
            table: "ProjectTechnologySkills",
            column: "SkillId");

        migrationBuilder.CreateIndex(
            name: "IX_ProjectTranslations_ProjectId_SupportedLanguageId",
            table: "ProjectTranslations",
            columns: new[] { "ProjectId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ProjectTranslations_SupportedLanguageId",
            table: "ProjectTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_ResearchTranslations_ResearchId_SupportedLanguageId",
            table: "ResearchTranslations",
            columns: new[] { "ResearchId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_ResearchTranslations_SupportedLanguageId",
            table: "ResearchTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_Skills_ParentId",
            table: "Skills",
            column: "ParentId");

        migrationBuilder.CreateIndex(
            name: "IX_SkillTranslations_SkillId_SupportedLanguageId",
            table: "SkillTranslations",
            columns: new[] { "SkillId", "SupportedLanguageId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SkillTranslations_SupportedLanguageId",
            table: "SkillTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_SupportedLanguages_Code",
            table: "SupportedLanguages",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_SupportedLanguages_IsDefault",
            table: "SupportedLanguages",
            column: "IsDefault",
            unique: true,
            filter: "\"IsDefault\" = TRUE");

        migrationBuilder.CreateIndex(
            name: "IX_Users_UserName",
            table: "Users",
            column: "UserName",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_WorkExperienceSkills_WorkExperienceId",
            table: "WorkExperienceSkills",
            column: "WorkExperienceId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkExperienceTranslations_SupportedLanguageId",
            table: "WorkExperienceTranslations",
            column: "SupportedLanguageId");

        migrationBuilder.CreateIndex(
            name: "IX_WorkExperienceTranslations_WorkExperienceId_SupportedLangua~",
            table: "WorkExperienceTranslations",
            columns: new[] { "WorkExperienceId", "SupportedLanguageId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "CertificationTranslations");

        migrationBuilder.DropTable(
            name: "Contacts");

        migrationBuilder.DropTable(
            name: "CustomSectionItemTranslations");

        migrationBuilder.DropTable(
            name: "CustomSectionTranslations");

        migrationBuilder.DropTable(
            name: "EducationTranslations");

        migrationBuilder.DropTable(
            name: "Languages");

        migrationBuilder.DropTable(
            name: "ProfileTranslations");

        migrationBuilder.DropTable(
            name: "ProjectArchitectureSkills");

        migrationBuilder.DropTable(
            name: "ProjectTechnologySkills");

        migrationBuilder.DropTable(
            name: "ProjectTranslations");

        migrationBuilder.DropTable(
            name: "ResearchTranslations");

        migrationBuilder.DropTable(
            name: "SkillTranslations");

        migrationBuilder.DropTable(
            name: "Users");

        migrationBuilder.DropTable(
            name: "WorkExperienceSkills");

        migrationBuilder.DropTable(
            name: "WorkExperienceTranslations");

        migrationBuilder.DropTable(
            name: "Certifications");

        migrationBuilder.DropTable(
            name: "CustomSectionItems");

        migrationBuilder.DropTable(
            name: "Educations");

        migrationBuilder.DropTable(
            name: "Profiles");

        migrationBuilder.DropTable(
            name: "Projects");

        migrationBuilder.DropTable(
            name: "Researches");

        migrationBuilder.DropTable(
            name: "Skills");

        migrationBuilder.DropTable(
            name: "SupportedLanguages");

        migrationBuilder.DropTable(
            name: "WorkExperiences");

        migrationBuilder.DropTable(
            name: "CustomSections");
    }
}
