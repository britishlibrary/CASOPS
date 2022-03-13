using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace BL.ADS.CASOPS.WebApp.Models
{
    public partial class CASContext : DbContext
    {
        public CASContext()
        {
        }

        public CASContext(DbContextOptions<CASContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ExportFile> ExportFiles { get; set; }
        public virtual DbSet<ImportError> ImportErrors { get; set; }
        public virtual DbSet<ImportFile> ImportFiles { get; set; }
        public virtual DbSet<MasterList> MasterLists { get; set; }
        public virtual DbSet<NewEtocFile> NewEtocFiles { get; set; }
        public virtual DbSet<TitleChange> TitleChanges { get; set; }

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            if (!optionsBuilder.IsConfigured)
//            {
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
//                optionsBuilder.UseSqlServer("Server=LTWX205779\\SQLEXPRESS;Database=CAS;Trusted_Connection=True;");
//            }
//        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasAnnotation("Relational:Collation", "Latin1_General_CI_AS");

            modelBuilder.Entity<ExportFile>(entity =>
            {
                entity.ToTable("Export_Files");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.DateExportedRequested).HasColumnType("datetime");

                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Type)
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

           
            modelBuilder.Entity<ImportError>(entity =>
            {
                entity.ToTable("Import_Errors");

                entity.Property(e => e.Id).ValueGeneratedNever();

                entity.Property(e => e.Description)
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<ImportFile>(entity =>
            {
                entity.ToTable("Import_Files");

                entity.Property(e => e.ErrorMsg)
                    .HasMaxLength(250)
                    .IsUnicode(false);

                entity.Property(e => e.ImportDate).HasColumnType("datetime");

                entity.Property(e => e.NumberOfDeletedTitles)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.NumberOfNewTitles)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Status)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.TotalNumberOfTitles)
                    .HasMaxLength(20)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<MasterList>(entity =>
            {
                entity.HasKey(e => e.Shelfmark);

                entity.ToTable("Master_List");

                entity.Property(e => e.Shelfmark)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Added)
                    .HasColumnType("datetime")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.Adonis)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ADONIS")
                    .IsFixedLength(true);

                entity.Property(e => e.Clax)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("CLAX")
                    .IsFixedLength(true);

                entity.Property(e => e.Copy)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Cs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CS");

                entity.Property(e => e.Cty)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CTY")
                    .IsFixedLength(true);

                entity.Property(e => e.Ddc)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("DDC");

                entity.Property(e => e.Freq)
                    .IsRequired()
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREQ")
                    .IsFixedLength(true);

                entity.Property(e => e.Issn)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ISSN")
                    .IsFixedLength(true);

                entity.Property(e => e.Lban)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("LBAN")
                    .IsFixedLength(true);

                entity.Property(e => e.Lc)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LC");

                entity.Property(e => e.Publisher)
                    .HasMaxLength(255)
                    .IsUnicode(false);

                entity.Property(e => e.Removed).HasColumnType("datetime");

                entity.Property(e => e.Rr)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("RR");

                entity.Property(e => e.Sc)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("SC");

                entity.Property(e => e.Status)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Title)
                    .HasMaxLength(400)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<NewEtocFile>(entity =>
            {
                entity.ToTable("New_Etoc_File");

                entity.Property(e => e.Id).HasColumnName("ID");

                entity.Property(e => e.Copies)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Copy)
                    .HasMaxLength(20)
                    .IsUnicode(false);

                entity.Property(e => e.Cs)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("CS");

                entity.Property(e => e.Cty)
                    .HasMaxLength(3)
                    .IsUnicode(false)
                    .HasColumnName("CTY")
                    .IsFixedLength(true);

                entity.Property(e => e.Freq)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("FREQ")
                    .IsFixedLength(true);

                entity.Property(e => e.Issn)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("ISSN")
                    .IsFixedLength(true);

                entity.Property(e => e.Rr)
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("RR");

                entity.Property(e => e.Shelfmark)
                    .IsRequired()
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Status)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .IsFixedLength(true);

                entity.Property(e => e.Title)
                    .HasMaxLength(400)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<TitleChange>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("Title_Changes");

                entity.Property(e => e.Dateofchange)
                    .HasColumnType("datetime")
                    .HasColumnName("dateofchange")
                    .HasDefaultValueSql("(getdate())");

                entity.Property(e => e.LastIssue)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("last_issue")
                    .HasDefaultValueSql("(' ')");

                entity.Property(e => e.NewIssn)
                    .IsRequired()
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("newISSN")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength(true);

                entity.Property(e => e.NewShelfmark)
                    .IsRequired()
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("newShelfmark")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength(true);

                entity.Property(e => e.NewTitle)
                    .IsRequired()
                    .HasMaxLength(160)
                    .IsUnicode(false)
                    .HasColumnName("newTitle")
                    .HasDefaultValueSql("(' ')");

                entity.Property(e => e.OldIssn)
                    .IsRequired()
                    .HasMaxLength(9)
                    .IsUnicode(false)
                    .HasColumnName("oldISSN")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength(true);

                entity.Property(e => e.OldShelfmark)
                    .IsRequired()
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("oldShelfmark")
                    .HasDefaultValueSql("(' ')")
                    .IsFixedLength(true);

                entity.Property(e => e.OldTitle)
                    .IsRequired()
                    .HasMaxLength(160)
                    .IsUnicode(false)
                    .HasDefaultValueSql("(' ')");

                entity.Property(e => e.Reason)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("reason")
                    .HasDefaultValueSql("(' ')");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
