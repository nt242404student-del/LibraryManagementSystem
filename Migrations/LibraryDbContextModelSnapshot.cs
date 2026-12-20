using MenaxhimiBibliotekes.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace MenaxhimiBibliotekes.Migrations;

[DbContext(typeof(LibraryDbContext))]
public partial class LibraryDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder
            .HasAnnotation("ProductVersion", "10.0.4")
            .HasAnnotation("Relational:MaxIdentifierLength", 64);

        modelBuilder.Entity("MenaxhimiBibliotekes.Models.Book", entity =>
        {
            entity.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("INTEGER")
                .HasAnnotation("Sqlite:Autoincrement", true);

            entity.Property<string>("Author")
                .IsRequired()
                .HasMaxLength(120)
                .HasColumnType("TEXT");

            entity.Property<string>("Category")
                .IsRequired()
                .HasMaxLength(80)
                .HasColumnType("TEXT");

            entity.Property<string>("ISBN")
                .IsRequired()
                .HasColumnType("TEXT");

            entity.Property<bool>("IsAvailable")
                .HasColumnType("INTEGER");

            entity.Property<int>("PublicationYear")
                .HasColumnType("INTEGER");

            entity.Property<string>("Title")
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("TEXT");

            entity.HasKey("Id");

            entity.HasIndex("ISBN")
                .IsUnique();

            entity.ToTable("Books");
        });
#pragma warning restore 612, 618
    }
}
