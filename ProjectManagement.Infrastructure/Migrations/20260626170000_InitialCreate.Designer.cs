using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using ProjectManagement.Infrastructure.Persistence;

#nullable disable

namespace ProjectManagement.Infrastructure.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20260626170000_InitialCreate")]
partial class InitialCreate
{
    protected override void BuildTargetModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "9.0.0")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("ProjectManagement.Domain.Entities.AppUser", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            b.Property<DateTime>("CreatedAt").ValueGeneratedOnAdd().HasColumnType("datetime2").HasDefaultValueSql("GETUTCDATE()");
            b.Property<string>("Email").IsRequired().HasMaxLength(256).HasColumnType("nvarchar(256)");
            b.Property<string>("FullName").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<string>("PasswordHash").IsRequired().HasMaxLength(500).HasColumnType("nvarchar(500)");
            b.Property<string>("Role").IsRequired().HasMaxLength(50).HasColumnType("nvarchar(50)");
            b.HasKey("Id");
            b.HasIndex("Email").IsUnique();
            b.ToTable("Users", (string)null);
        });

        modelBuilder.Entity("ProjectManagement.Domain.Entities.Project", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            b.Property<DateTime>("CreatedAt").ValueGeneratedOnAdd().HasColumnType("datetime2").HasDefaultValueSql("GETUTCDATE()");
            b.Property<string>("Description").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            b.Property<string>("Name").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
            b.HasKey("Id");
            b.HasIndex("UserId");
            b.ToTable("Projects", (string)null);
        });

        modelBuilder.Entity("ProjectManagement.Domain.Entities.ProjectTask", b =>
        {
            b.Property<Guid>("Id").ValueGeneratedOnAdd().HasColumnType("uniqueidentifier");
            b.Property<string>("Description").HasMaxLength(1000).HasColumnType("nvarchar(1000)");
            b.Property<DateTime?>("DueDate").HasColumnType("datetime2");
            b.Property<int>("Priority").HasColumnType("int");
            b.Property<Guid>("ProjectId").HasColumnType("uniqueidentifier");
            b.Property<int>("Status").HasColumnType("int");
            b.Property<string>("Title").IsRequired().HasMaxLength(150).HasColumnType("nvarchar(150)");
            b.Property<Guid>("UserId").HasColumnType("uniqueidentifier");
            b.HasKey("Id");
            b.HasIndex("ProjectId", "UserId");
            b.ToTable("Tasks", (string)null);
        });

        modelBuilder.Entity("ProjectManagement.Domain.Entities.Project", b =>
        {
            b.HasOne("ProjectManagement.Domain.Entities.AppUser", "User")
                .WithMany("Projects")
                .HasForeignKey("UserId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();
            b.Navigation("User");
        });

        modelBuilder.Entity("ProjectManagement.Domain.Entities.ProjectTask", b =>
        {
            b.HasOne("ProjectManagement.Domain.Entities.Project", "Project")
                .WithMany("Tasks")
                .HasForeignKey("ProjectId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            b.Navigation("Project");
        });

        modelBuilder.Entity("ProjectManagement.Domain.Entities.AppUser", b =>
        {
            b.Navigation("Projects");
        });

        modelBuilder.Entity("ProjectManagement.Domain.Entities.Project", b =>
        {
            b.Navigation("Tasks");
        });
#pragma warning restore 612, 618
    }
}
