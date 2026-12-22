using Microsoft.EntityFrameworkCore;

namespace BlazorApp.Components.Pages.ChatRoom.Data;

class AttachmentsDbContext : DbContext
{
	public DbSet<AttachmentEntity> Attachments { get; set; } = default!;

	public AttachmentsDbContext(DbContextOptions<AttachmentsDbContext> options)
		: base(options)
	{
	}

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);

		modelBuilder.Entity<AttachmentEntity>().ToTable(nameof(Attachments));
		modelBuilder.Entity<AttachmentEntity>().HasIndex(x => x.Id);
		modelBuilder.Entity<AttachmentEntity>().Property(x => x.Filename).UseCollation("nocase");
	}

	protected override void OnConfiguring(DbContextOptionsBuilder options)
	{
		options.LogTo(Console.WriteLine, LogLevel.Warning)
			.EnableDetailedErrors();
			//.EnableSensitiveDataLogging(true);
	}
}
