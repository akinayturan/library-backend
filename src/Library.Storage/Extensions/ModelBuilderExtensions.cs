using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Library.Storage.Extensions;

public static class ModelBuilderExtensions
{
    public static EntityTypeBuilder<T> HasMultiString<T>(this EntityTypeBuilder<T> model,
        Expression<Func<T, multi_string>> expression, bool max = false, bool index = false, bool uniq = false, bool fullText = false, Func<string, string> generated = null) where T : class
    {
        var builder = model.OwnsOne(expression);

        builder.WithOwner();

        if (generated is not null)
        {
            builder.Property(a => a.en)
                .HasComputedColumnSql(generated("en"));

            builder.Property(a => a.tr)
                .HasComputedColumnSql(generated("tr"));
        }

        if (max)
        {
            builder.Property(a => a.tr)
                .HasMaxLength(int.MaxValue);

            builder.Property(a => a.en)
                .HasMaxLength(int.MaxValue);
        }

        if (uniq || index || fullText)
        {
            var tr = builder
                .HasIndex(a => a.tr)
                .IsUnique(uniq);

            var en = builder
                .HasIndex(a => a.en)
                .IsUnique(uniq);

            if (fullText)
            {
                tr.HasMethod("GIN")
                    .IsTsVectorExpressionIndex("turkish");

                en.HasMethod("GIN")
                    .IsTsVectorExpressionIndex("english");
            }
        }

        return model;
    }

    public static OwnedNavigationBuilder<T, X> HasMultiString<T, X>(this OwnedNavigationBuilder<T, X> model,
        Expression<Func<X, multi_string>> expression, bool max = false, bool index = false, bool uniq = false, bool fullText = false, Func<string, string> generated = null) where T : class where X : class
    {
        var builder = model.OwnsOne(expression);

        builder.WithOwner();

        if (generated is not null)
        {
            builder.Property(a => a.en)
                .HasComputedColumnSql(generated("en"));

            builder.Property(a => a.tr)
                .HasComputedColumnSql(generated("tr"));
        }

        if (max)
        {
            builder.Property(a => a.tr)
                .HasMaxLength(int.MaxValue);

            builder.Property(a => a.en)
                .HasMaxLength(int.MaxValue);
        }

        if (uniq || index || fullText)
        {
            var tr = builder
                .HasIndex(a => a.tr)
                .IsUnique(uniq);

            var en = builder
                .HasIndex(a => a.en)
                .IsUnique(uniq);

            if (fullText)
            {
                tr.HasMethod("GIN")
                    .IsTsVectorExpressionIndex("turkish");

                en.HasMethod("GIN")
                    .IsTsVectorExpressionIndex("english");
            }
        }

        return model;
    }

    public static EntityTypeBuilder<T> HasCustomBroker<T>(this EntityTypeBuilder<T> model,
        Expression<Func<T, custom_broker>> expression) where T : class
    {
        var builder = model.OwnsOne(expression);

        builder.WithOwner();

        return model;
    }

    public static EntityTypeBuilder<T> HasBook<T>(this EntityTypeBuilder<T> model,
        Expression<Func<T, book>> expression) where T : class
    {
        var builder = model.OwnsOne(expression);

        builder.WithOwner();

        return model;
    }
}