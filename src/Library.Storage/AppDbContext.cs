using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using EntityFramework.Exceptions.PostgreSQL;
using Library.Models;
using Library.Storage.Extensions;
using Microsoft.EntityFrameworkCore;

namespace Library.Storage;

public class multi_string
{
    public string en { get; set; }

    public string? tr { get; set; }
}

public class user
{
    [Key] 
    public int id { get; set; }

    public string first_name { get; set; }

    public string last_name { get; set; }

    public string email { get; set; }

    public string? password { get; set; }

    public DateTimeOffset? password_set_at { get; set; }

    public UserType type { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
}

public class token
{
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    [Key]
    public Guid id { get; set; }

    public string password { get; set; }

    public bool should_dispose { get; set; }

    public int user_id { get; set; }

    public Guid client_id { get; set; }

    public DateTimeOffset created_at { get; set; }

    public virtual user user { get; set; }
}

public class language
{
    [Key] 
    public int id { get; set; }

    public bool enabled { get; set; }

    public int priority { get; set; }

    public string name { get; set; }

    public int? icon_id { get; set; }

    public virtual vfile icon { get; set; }

    public string language_name { get; set; }

    public string language_code { get; set; }

    public int? parent_id { get; set; }

    public virtual language parent { get; set; }

    public int? precompiled_json_id { get; set; }

    public virtual vfile precompiled_json { get; set; }

    public virtual List<language_value> values { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
}

public class language_key
{
    [Key] 
    public string key { get; set; }

    public string? description { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
}

public class language_value
{
    public int language_id { get; set; }

    public virtual language language { get; set; }

    public string key { get; set; }

    public virtual language_key language_key { get; set; }

    public string value { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
}

public class vfile
{
    [Key] 
    public int id { get; set; }

    public string name { get; set; }

    public long size { get; set; }

    public string content_type { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
}

public class mail_template
{
    [Key] 
    public int id { get; set; }

    public bool enabled { get; set; }

    public MailTemplateType type { get; set; }

    public int[]? payment_days { get; set; }

    public string name { get; set; }

    public multi_string subject { get; set; }

    public multi_string body_html { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }

    public virtual List<mail_template_attachment> attachments { get; set; }

    public virtual List<mail_template_user> send_copy_users { get; set; }
}

public class mail_template_attachment
{
    public int mail_template_id { get; set; }

    public virtual mail_template mail_template { get; set; }

    public int file_id { get; set; }

    public virtual vfile file { get; set; }
}

public class mail_template_user
{
    public int mail_template_id { get; set; }

    public virtual mail_template mail_template { get; set; }

    public int user_id { get; set; }

    public virtual user user { get; set; }
}

public class borrow
{
    [Key] 
    public int id { get; set; }

    public DateOnly start { get; set; }

    public DateOnly? end { get; set; }

    public int book_id { get; set; }
    
    public virtual book book { get; set; }
    
    public int member_id { get; set; }

    public virtual member member { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
}

public class book
{
    [Key] 
    public int id { get; set; }

    public string name { get; set; }
    
    public int qty { get; set; }

    public string? author { get; set; }
    
    public string? location { get; set; }
    
    public string? fixture { get; set; }
    
    public string? page_count { get; set; }

    public string? year { get; set; }

    public string? ean { get; set; }

    public string? isbn { get; set; }

    public string? issn { get; set; }

    public string? website { get; set; }
    
    public bool? photocopy { get; set; }
    
    public bool? loan { get; set; }
    
    public bool? vip { get; set; }
    
    public int? barcode_id { get; set; }
    
    public virtual barcode? barcode { get; set; }
    
    public int? category_id { get; set; }
    
    public virtual category? category { get; set; }
    
    public int? publisher_id { get; set; }
    
    public virtual publisher? publisher { get; set; }
    
    public int book_language_id { get; set; }
    
    public virtual book_language book_language { get; set; }

    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
    
    public virtual List<borrow> borrows { get; set; }
}

public class category
{
    [Key]
    public int id { get; set; }
    
    public int priority { get; set; }
    
    public multi_string name { get; set; }
    
    
    public DateTimeOffset created_at { get; set; }
    

    public DateTimeOffset? updated_at { get; set; }
}

public class publisher
{
    [Key]
    public int id { get; set; }
    
    public int priority { get; set; }
    
    public string name { get; set; }
    
    
    public DateTimeOffset created_at { get; set; }
    

    public DateTimeOffset? updated_at { get; set; }
}


public class book_language
{
    [Key]
    public int id { get; set; }
    
    public int priority { get; set; }
    
    public multi_string name { get; set; }
    
    
    public DateTimeOffset created_at { get; set; }
    

    public DateTimeOffset? updated_at { get; set; }
}

public class barcode
{
    [Key]
    public int id { get; set; }
    
    public int priority { get; set; }
    
    public multi_string name { get; set; }
    
    public DateTimeOffset created_at { get; set; }
    

    public DateTimeOffset? updated_at { get; set; }
}

public class member
{
    [Key]
    public int id { get; set; }
    
    public string name { get; set; }

    public string? phone { get; set; }

    public string? email { get; set; }

    public string? address { get; set; }
    
    public DateTimeOffset created_at { get; set; }

    public DateTimeOffset? updated_at { get; set; }
    
    public virtual List<borrow> borrows { get; set; }
}

public class AppDbContext : DbContext
{
    public virtual DbSet<token> tokens { get; set; }

    public virtual DbSet<user> users { get; set; }

    public virtual DbSet<vfile> files { get; set; }

    public virtual DbSet<language> languages { get; set; }

    public virtual DbSet<language_key> language_keys { get; set; }

    public virtual DbSet<language_value> language_values { get; set; }

    public virtual DbSet<mail_template> mail_templates { get; set; }

    public virtual DbSet<mail_template_attachment> mail_template_attachments { get; set; }

    public virtual DbSet<mail_template_user> mail_template_users { get; set; }
  
    public virtual DbSet<book> books { get; set; }

    public virtual DbSet<member> members { get; set; }
    
    public virtual DbSet<borrow> borrows { get; set; }
    public virtual DbSet<barcode> barcodes { get; set; }
    
    public virtual DbSet<category> categories { get; set; }
    
    public virtual DbSet<publisher> publishers { get; set; }

    public virtual DbSet<book_language> book_languages { get; set; }
    
    public virtual IQueryable<language> GetDependentLanguages(int ida)
        => FromExpression(() => GetDependentLanguages(ida));

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    protected override void ConfigureConventions(
        ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<string>()
            .HaveMaxLength(256);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseExceptionProcessor();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<user>(user =>
        {
            user
                .Property(a => a.type)
                .HasConversion<int>();
        });

        modelBuilder.Entity<token>(token =>
        {
            token
                .HasOne(a => a.user)
                .WithMany()
                .HasForeignKey(a => a.user_id)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<language>(language =>
        {
            language.ToTable("languages");

            language.HasOne(a => a.parent)
                .WithMany()
                .HasForeignKey(a => a.parent_id)
                .OnDelete(DeleteBehavior.Cascade);

            language.HasOne(a => a.icon)
                .WithMany()
                .HasForeignKey(a => a.icon_id)
                .OnDelete(DeleteBehavior.Cascade);

            language
                .HasOne(a => a.precompiled_json)
                .WithMany()
                .HasForeignKey(a => a.precompiled_json_id);
        });

        modelBuilder.Entity<language_key>(language_key =>
        {
            language_key
                .Property(a => a.key)
                .IsRequired();

            language_key
                .HasIndex(a => a.key)
                .IsUnique();
        });

        modelBuilder.Entity<language_value>(language_value =>
        {
            language_value
                .HasKey(a => new { a.key, a.language_id });

            language_value
                .HasOne(a => a.language)
                .WithMany(a => a.values)
                .HasForeignKey(a => a.language_id)
                .OnDelete(DeleteBehavior.Cascade);

            language_value
                .HasOne(a => a.language_key)
                .WithMany()
                .HasForeignKey(a => a.key)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder
            .HasDbFunction(() => GetDependentLanguages(default));

        modelBuilder.Entity<mail_template>(mail_template =>
        {
            mail_template.HasMultiString(a => a.subject);
            mail_template.HasMultiString(a => a.body_html, max: true);
        });

        modelBuilder.Entity<mail_template_attachment>(mail_template_attachment =>
        {
            mail_template_attachment.HasKey(a => new { a.file_id, a.mail_template_id });

            mail_template_attachment.HasOne(a => a.file)
                .WithMany()
                .HasForeignKey(a => a.file_id);

            mail_template_attachment.HasOne(a => a.mail_template)
                .WithMany(a => a.attachments)
                .HasForeignKey(a => a.mail_template_id)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<mail_template_user>(mail_template_user =>
        {
            mail_template_user.HasKey(a => new { a.user_id, a.mail_template_id });

            mail_template_user.HasOne(a => a.user)
                .WithMany()
                .HasForeignKey(a => a.user_id);

            mail_template_user.HasOne(a => a.mail_template)
                .WithMany(a => a.send_copy_users)
                .HasForeignKey(a => a.mail_template_id)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<book>(book =>
        {
            book
                .HasOne(a => a.barcode)
                .WithMany()
                .HasForeignKey(a => a.barcode_id);
            
            book
                .HasOne(a => a.category)
                .WithMany()
                .HasForeignKey(a => a.category_id);
            
            book
                .HasOne(a => a.publisher)
                .WithMany()
                .HasForeignKey(a => a.publisher_id);
            
            book
                .HasOne(a => a.book_language)
                .WithMany()
                .HasForeignKey(a => a.book_language_id);
        });
        

        modelBuilder.Entity<member>(member =>
        {
            
        });
        
        modelBuilder.Entity<borrow>(borrow =>
        {
            borrow
                .HasOne(a => a.book)
                .WithMany(a => a.borrows)
                .HasForeignKey(a => a.book_id);
            
            borrow
                .HasOne(a => a.member)
                .WithMany(a => a.borrows)
                .HasForeignKey(a => a.member_id);
        });
        
        modelBuilder.Entity<barcode>(item =>
        {
            item.HasMultiString(a => a.name);
        });
        
        modelBuilder.Entity<category>(item =>
        {
            item.HasMultiString(a => a.name);
        });
        
        modelBuilder.Entity<book_language>(item =>
        {
            item.HasMultiString(a => a.name);
        });
        
    }
}