using LibraryManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagement.Infrasctructure.Mappings
{
    public class BookLoanMapping : IEntityTypeConfiguration<BookLoan>
    {
        public void Configure(EntityTypeBuilder<BookLoan> builder)
        {
            builder.HasKey(l => l.Id);
            builder.Property(l => l.LoanDate).IsRequired();
            builder.Property(l => l.ReturnDate);
            builder.Property(l => l.Status).IsRequired().HasConversion<int>();

            builder.HasOne<Book>()
                   .WithMany()
                   .HasForeignKey(l => l.BookId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.ToTable("book_loans");
        }
    }
}
